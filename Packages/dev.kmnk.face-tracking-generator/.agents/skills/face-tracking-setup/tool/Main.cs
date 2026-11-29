using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kmnk.FaceTrackingGenerator;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FaceTrackingSetup
{
    // The skill's tool. It runs outside Unity (with the mono that comes with Unity) on the files of an avatar project:
    //   settings [--create <name>]      the settings in Assets/Kmnk/FaceTrackingGenerator/Settings/
    //   avatars                         prefabs with an Avatar Descriptor, and their Prefab Variants
    //   shapes <prefab>                 the blendshapes of each mesh of the prefab's FBX
    //   parts <avatar table>            the parts the expression table uses, and the parts already set
    //   thresholds <avatar table>       transition values computed from the ft-measure recordings
    //   write <avatar table> <input>    writes prefab, mesh, parts and transition values, after checking them
    // The first argument is the project root. Output: one JSON object per line. Exit 0 on success, 1 when a check
    // fails, 2 on errors.
    public static class Program
    {
        public const string SettingsRoot = "Assets/Kmnk/FaceTrackingGenerator/Settings";
        public const string OutputRoot = "Assets/FaceTrackingGeneratorOutput/";
        public const string PackageRoot = "Packages/dev.kmnk.face-tracking-generator";

        public static int Main(string[] args)
        {
            try
            {
                if (args.Length < 2) return Usage();
                var project = Path.GetFullPath(args[0]);
                if (!Directory.Exists(Path.Combine(project, "Assets"))) throw new Failure($"{project} is not a Unity project (no Assets folder)");
                var rest = args.Skip(2).ToArray();
                switch (args[1])
                {
                    case "settings": return Settings(project, rest);
                    case "avatars": return Avatars(project);
                    case "shapes": return Shapes(project, Arg(rest, 0, "prefab"));
                    case "parts": return Parts(project, Arg(rest, 0, "avatar table"));
                    case "thresholds": return ThresholdsCommand(project, Arg(rest, 0, "avatar table"));
                    case "write": return Writer.Write(project, Arg(rest, 0, "avatar table"), Arg(rest, 1, "input"));
                    default: return Usage();
                }
            }
            catch (Failure f) { Out(new JObject { ["error"] = f.Message }); return 1; }
            catch (TableLoader.TableException e) { Out(new JObject { ["error"] = e.Message }); return 1; }
            catch (Exception e) { Out(new JObject { ["error"] = e.GetType().Name + ": " + e.Message }); return 2; }
        }

        public sealed class Failure : Exception { public Failure(string m) : base(m) { } }

        static int Usage()
        {
            Console.Error.WriteLine("usage: <project> settings [--create <name>] | avatars | shapes <prefab> | parts <avatar table> | thresholds <avatar table> | write <avatar table> <input.json>");
            return 2;
        }

        static string Arg(string[] a, int i, string what) => i < a.Length ? a[i] : throw new Failure("missing argument: " + what);

        public static void Out(JObject o) => Console.WriteLine(o.ToString(Formatting.None));

        // A path relative to the project root, with forward slashes, from a path given relative to the project or absolute.
        public static string Rel(string project, string path)
        {
            var full = Path.IsPathRooted(path) ? Path.GetFullPath(path) : Path.GetFullPath(Path.Combine(project, path));
            var root = project.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!full.StartsWith(root, StringComparison.Ordinal)) throw new Failure(path + " is not in the project");
            return full.Substring(root.Length).Replace('\\', '/');
        }

        public static string Full(string project, string rel) => Path.Combine(project, rel.Replace('/', Path.DirectorySeparatorChar));

        // ---- settings

        static int Settings(string project, string[] rest)
        {
            if (rest.Length >= 2 && rest[0] == "--create")
            {
                var path = CreateSettings(project, rest[1]);
                Out(new JObject { ["created"] = path });
                return 0;
            }
            var root = Full(project, SettingsRoot);
            if (!Directory.Exists(root)) return 0;
            foreach (var dir in Directory.GetDirectories(root).OrderBy(x => x, StringComparer.Ordinal))
            {
                var table = Path.Combine(dir, "avatar.jsonc");
                if (!File.Exists(table)) continue;
                var o = new JObject { ["table"] = Rel(project, table) };
                try
                {
                    var a = TableLoader.Read(table);
                    o["name"] = a["name"];
                    o["prefab"] = a["prefab"]?["path"];
                    o["mesh"] = a["mesh"];
                    o["parts"] = (a["parts"] as JObject)?.Count ?? 0;
                    o["measurements"] = (a["measurements"] as JArray)?.Count ?? 0;
                }
                catch (TableLoader.TableException e) { o["error"] = e.Message; }
                Out(o);
            }
            return 0;
        }

        // Copies the two templates to Settings/<name>/, as the generator window does (TableWriter.CreateFromTemplates).
        static string CreateSettings(string project, string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) throw new Failure("invalid name: " + name);
            var dir = Full(project, $"{SettingsRoot}/{name}");
            if (Directory.Exists(dir)) throw new Failure($"{SettingsRoot}/{name} already exists");
            var templates = Full(project, PackageRoot + "/Templates");
            Directory.CreateDirectory(dir);
            foreach (var t in new[] { "expression", "avatar" })
            {
                var text = File.ReadAllText(Path.Combine(templates, t + ".template.jsonc"));
                if (t == "avatar") text = text.Replace("\"name\": \"MyAvatar\"", "\"name\": " + JsonConvert.ToString(name));
                File.WriteAllText(Path.Combine(dir, t + ".jsonc"), text);
            }
            return $"{SettingsRoot}/{name}/avatar.jsonc";
        }

        // ---- avatars

        static int Avatars(string project)
        {
            var assets = new UnityAssets(project);
            foreach (var a in assets.AvatarPrefabs())
                Out(new JObject { ["path"] = a.Path, ["guid"] = a.Guid, ["source"] = a.Source });
            return 0;
        }

        // ---- shapes

        static int Shapes(string project, string prefab)
        {
            var assets = new UnityAssets(project);
            var rel = Rel(project, prefab);
            var models = assets.ModelsOf(rel);
            if (models.Count == 0) throw new Failure($"{rel}: no FBX model found through its prefab instances");
            var any = false;
            foreach (var (fbx, prefix) in models)
            {
                List<Fbx.Mesh> meshes;
                int topLevel;
                try { meshes = Fbx.Read(Full(project, fbx), out topLevel); }
                catch (Failure f) { Out(new JObject { ["fbx"] = fbx, ["error"] = f.Message }); continue; }
                var meta = Full(project, fbx) + ".meta";
                var preserve = File.Exists(meta) && File.ReadAllText(meta).Contains("preserveHierarchy: 1");
                foreach (var m in meshes)
                {
                    if (topLevel == 1 && !preserve)
                    {
                        var cut = m.Path.IndexOf('/');
                        m.Path = cut < 0 ? "" : m.Path.Substring(cut + 1);
                    }
                    any = true;
                    Out(new JObject
                    {
                        ["fbx"] = fbx,
                        ["mesh"] = prefix == null ? null : (prefix == "" ? m.Path : prefix + "/" + m.Path),
                        ["meshInFbx"] = m.Path,
                        ["count"] = m.Shapes.Count,
                        ["shapes"] = new JArray(m.Shapes),
                    });
                }
            }
            if (!any) throw new Failure($"{rel}: the FBX has no mesh with blendshapes");
            return 0;
        }

        // ---- parts

        static int Parts(string project, string table)
        {
            var (avatar, expression) = ReadTables(project, table);
            var set = (avatar["parts"] as JObject)?.Properties().Select(p => p.Name).ToList() ?? new List<string>();
            foreach (var part in PartNames.InExpression(expression).Distinct().OrderBy(x => x, StringComparer.Ordinal))
                Out(new JObject { ["part"] = part, ["set"] = set.Contains(part) });
            return 0;
        }

        public static (JObject avatar, JObject expression) ReadTables(string project, string table)
        {
            var path = Full(project, Rel(project, table));
            var avatar = TableLoader.Read(path);
            var expression = TableLoader.Read(TableLoader.ExpressionPath(path));
            return (avatar, expression);
        }

        // ---- thresholds

        static int ThresholdsCommand(string project, string table)
        {
            var path = Full(project, Rel(project, table));
            var result = Thresholds.Compute(path);
            foreach (var o in result.Lines()) Out(o);
            return 0;
        }
    }
}
