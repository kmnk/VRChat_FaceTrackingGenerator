using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace FaceTrackingParts
{
    // Reads the text (YAML) assets of the project without Unity: .meta GUIDs, prefabs with an Avatar Descriptor, and the
    // prefab instances a prefab is made of.
    public sealed class UnityAssets
    {
        // m_Script of VRCAvatarDescriptor (VRChat Avatars SDK).
        public const string DescriptorScriptGuid = "67cc4cb7839cd3741b63733d5adf0442";

        readonly string project;
        Dictionary<string, string> pathByGuid;

        public UnityAssets(string project) { this.project = project; }

        public sealed class Avatar
        {
            public string Path, Guid, Source;
        }

        static readonly Regex MetaGuid = new Regex(@"^guid:\s*([0-9a-f]{32})", RegexOptions.Multiline);
        static readonly Regex SourcePrefab = new Regex(@"m_SourcePrefab:\s*\{fileID:\s*-?\d+,\s*guid:\s*([0-9a-f]{32})");
        static readonly Regex TransformParent = new Regex(@"m_TransformParent:\s*\{fileID:\s*(-?\d+)");

        // Asset path (relative to the project, forward slashes) by GUID, from the .meta files under Assets/.
        public Dictionary<string, string> PathByGuid()
        {
            if (pathByGuid != null) return pathByGuid;
            pathByGuid = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var meta in Directory.EnumerateFiles(Program.Full(project, "Assets"), "*.meta", SearchOption.AllDirectories))
            {
                string head;
                using (var r = new StreamReader(meta)) { head = r.ReadLine() + "\n" + r.ReadLine() + "\n" + r.ReadLine(); }
                var m = MetaGuid.Match(head);
                if (m.Success) pathByGuid[m.Groups[1].Value] = Program.Rel(project, meta.Substring(0, meta.Length - ".meta".Length));
            }
            return pathByGuid;
        }

        public string GuidOf(string assetRel)
        {
            var meta = Program.Full(project, assetRel) + ".meta";
            if (!File.Exists(meta)) return null;
            var m = MetaGuid.Match(File.ReadAllText(meta));
            return m.Success ? m.Groups[1].Value : null;
        }

        // The prefab instances of a prefab file: (source asset GUID, whether the instance is the prefab's root).
        public static List<(string guid, bool root)> Instances(string prefabText)
        {
            var list = new List<(string, bool)>();
            foreach (var doc in Regex.Split(prefabText, @"\n--- "))
            {
                if (!doc.StartsWith("!u!1001 ", StringComparison.Ordinal)) continue;
                var s = SourcePrefab.Match(doc);
                if (!s.Success) continue;
                var p = TransformParent.Match(doc);
                list.Add((s.Groups[1].Value, p.Success && p.Groups[1].Value == "0"));
            }
            return list;
        }

        // Prefabs under Assets/ (not the generator's output) that have an Avatar Descriptor, and the Prefab Variants made
        // from them (a variant does not write the descriptor's fields, so it is found by its root instance's source).
        public List<Avatar> AvatarPrefabs()
        {
            var prefabs = Directory.EnumerateFiles(Program.Full(project, "Assets"), "*.prefab", SearchOption.AllDirectories)
                .Select(f => Program.Rel(project, f))
                .Where(p => !p.StartsWith(Program.OutputRoot, StringComparison.Ordinal))
                .OrderBy(p => p, StringComparer.Ordinal).ToList();
            var text = prefabs.ToDictionary(p => p, p => File.ReadAllText(Program.Full(project, p)));
            var guid = prefabs.ToDictionary(p => p, p => GuidOf(p));
            var found = new Dictionary<string, Avatar>(StringComparer.Ordinal);
            foreach (var p in prefabs.Where(p => text[p].Contains("guid: " + DescriptorScriptGuid)))
                found[p] = new Avatar { Path = p, Guid = guid[p] };
            for (var changed = true; changed;)
            {
                changed = false;
                var byGuid = found.Values.Where(a => a.Guid != null).ToDictionary(a => a.Guid, a => a.Path);
                foreach (var p in prefabs.Where(p => !found.ContainsKey(p)))
                {
                    var root = Instances(text[p]).FirstOrDefault(i => i.root);
                    if (root.guid != null && byGuid.TryGetValue(root.guid, out var source))
                    {
                        found[p] = new Avatar { Path = p, Guid = guid[p], Source = source };
                        changed = true;
                    }
                }
            }
            return found.Values.OrderBy(a => a.Path, StringComparer.Ordinal).ToList();
        }

        // The FBX models a prefab is made of, following Prefab Variants to the model: (FBX path, prefix of the mesh path
        // from the avatar root). The prefix is "" for a model that is the prefab's root, and null for a model nested under
        // another object (its place in the prefab is not read).
        public List<(string fbx, string prefix)> ModelsOf(string prefabRel)
        {
            var result = new List<(string, string)>();
            Walk(prefabRel, true, new HashSet<string>(StringComparer.Ordinal), result);
            return result;
        }

        void Walk(string prefabRel, bool atRoot, HashSet<string> seen, List<(string, string)> result)
        {
            if (!seen.Add(prefabRel)) return;
            var full = Program.Full(project, prefabRel);
            if (!File.Exists(full)) throw new Program.Failure(prefabRel + " not found");
            foreach (var (g, root) in Instances(File.ReadAllText(full)))
            {
                if (!PathByGuid().TryGetValue(g, out var source)) continue;
                var isRoot = atRoot && root;
                if (source.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase)) result.Add((source, isRoot ? "" : null));
                else if (source.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) Walk(source, isRoot, seen, result);
            }
        }
    }
}
