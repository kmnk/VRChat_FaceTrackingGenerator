using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kmnk.FaceTrackingGenerator;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FaceTrackingSetup
{
    // write <avatar table> <input.json>
    // input: {"prefab": "<prefab path>", "mesh": "<renderer path>", "parts": {"<part>": "<blendshape>", ...},
    //         "thresholds": true}
    // Checks everything first and writes nothing when a check fails. Then replaces only these values in the tables'
    // text: "prefab" and "mesh" of the avatar table when they are not set yet, "parts" with the new parts added (the
    // parts already there are kept), and the "transitions" of the expression table's state machines that the recordings
    // change. After writing, the generator's TableLoader reads the two tables; if it stops, the files are put back.
    public static class Writer
    {
        public static int Write(string project, string table, string inputPath)
        {
            var avatarRel = Program.Rel(project, table);
            var avatarPath = Program.Full(project, avatarRel);
            var exprPath = TableLoader.ExpressionPath(avatarPath);
            var avatar = TableLoader.Read(avatarPath);
            var expression = TableLoader.Read(exprPath);
            var input = JObject.Parse(File.ReadAllText(Path.IsPathRooted(inputPath) ? inputPath : Path.Combine(Environment.CurrentDirectory, inputPath)));
            var problems = new List<string>();
            var assets = new UnityAssets(project);

            // The facts about the table and the input; Rules.Decide says what to keep, write or refuse.
            var tableRef = avatar["prefab"] as JObject;
            var tablePrefabGuid = (string)tableRef?["guid"];
            var tablePrefabPath = (string)tableRef?["path"];
            // As the generator resolves it (AssetRefs.Path): the GUID while it points to an asset, else the path.
            string tablePrefab = null;
            if (!string.IsNullOrEmpty(tablePrefabGuid) && assets.PathByGuid().TryGetValue(tablePrefabGuid, out var byGuid)) tablePrefab = byGuid;
            else if (!string.IsNullOrEmpty(tablePrefabPath) && File.Exists(Program.Full(project, tablePrefabPath))) tablePrefab = tablePrefabPath;
            var inputPrefab = (string)input["prefab"];
            if (!string.IsNullOrEmpty(inputPrefab)) inputPrefab = Program.Rel(project, inputPrefab);
            var tableParts = avatar["parts"] as JObject ?? new JObject();
            var tableMesh = (string)avatar["mesh"];
            var mesh = (string)input["mesh"];
            var newParts = input["parts"] as JObject ?? new JObject();

            var facts = new Rules.Facts
            {
                TablePrefab = tablePrefab != null ? Rules.Prefab.Resolves
                    : string.IsNullOrEmpty(tablePrefabGuid) && string.IsNullOrEmpty(tablePrefabPath) ? Rules.Prefab.Unset : Rules.Prefab.NotFound,
                InputPrefab = !string.IsNullOrEmpty(inputPrefab),
                InputPrefabSame = tablePrefab != null && inputPrefab == tablePrefab,
                TableHasParts = tableParts.Count > 0,
                InputHasParts = newParts.Count > 0,
                InputMesh = !string.IsNullOrEmpty(mesh),
                InputMeshSame = !string.IsNullOrEmpty(mesh) && mesh == tableMesh,
            };
            var prefab = tablePrefab ?? inputPrefab;
            string prefabGuid = null;
            var prefabFound = !string.IsNullOrEmpty(prefab) && File.Exists(Program.Full(project, prefab));
            facts.TableMesh = string.IsNullOrEmpty(tableMesh) ? Rules.Mesh.Unset
                : prefabFound && ShapesOf(project, assets, prefab, tableMesh) != null ? Rules.Mesh.OfPrefab : Rules.Mesh.NotOfPrefab;
            var decision = Rules.Decide(facts);
            foreach (var pr in decision.Problems) problems.Add(Rules.Text(pr, tablePrefab ?? tablePrefabPath, inputPrefab));
            if (decision.Prefab == Rules.Act.Write)
            {
                if (!prefabFound) problems.Add($"prefab {prefab} not found");
                else if ((prefabGuid = assets.GuidOf(prefab)) == null) problems.Add($"prefab {prefab} has no .meta GUID");
            }
            var setMesh = decision.Mesh == Rules.Act.Write;

            if (newParts.Count > 0)
            {
                if (!string.IsNullOrEmpty(mesh) && prefabFound)
                {
                    var shapes = ShapesOf(project, assets, prefab, mesh);
                    if (shapes == null) problems.Add($"mesh {mesh} is not a mesh of {prefab} (see the shapes command)");
                    else
                        foreach (var p in newParts.Properties())
                            if (p.Value.Type != JTokenType.String || !shapes.Contains((string)p.Value))
                                problems.Add($"part {p.Name}: {p.Value} is not a blendshape of {mesh}");
                }
                var used = new HashSet<string>(PartNames.InExpression(expression), StringComparer.Ordinal);
                foreach (var p in newParts.Properties())
                {
                    if (!used.Contains(p.Name)) problems.Add($"part {p.Name} is not used by the expression table");
                    if (tableParts[p.Name] != null) problems.Add($"part {p.Name} is already set in the table; it is kept, not replaced");
                }
            }

            var changes = new List<Thresholds.Change>();
            Dictionary<string, JArray> transitions = null;
            Thresholds th = null;
            if ((bool?)input["thresholds"] == true)
            {
                th = Thresholds.Compute(avatarPath);
                transitions = th.Apply(expression, changes);
            }

            if (problems.Count > 0)
            {
                foreach (var p in problems) Program.Out(new JObject { ["problem"] = p });
                Program.Out(new JObject { ["written"] = false });
                return 1;
            }

            // Text edits.
            var avatarText = File.ReadAllText(avatarPath);
            var exprText = File.ReadAllText(exprPath);
            var newAvatar = avatarText;
            if (decision.Prefab == Rules.Act.Write)
                newAvatar = Jsonc.SetTopLevel(newAvatar, "prefab", $"{{\"guid\": {JsonConvert.ToString(prefabGuid)}, \"path\": {JsonConvert.ToString(prefab)}}}");
            if (setMesh) newAvatar = Jsonc.SetTopLevel(newAvatar, "mesh", JsonConvert.ToString(mesh));
            if (newParts.Count > 0)
            {
                var parts = (JObject)tableParts.DeepClone();
                foreach (var p in newParts.Properties())
                    parts[p.Name] = decision.PartsWithOwnMesh ? new JObject { ["mesh"] = mesh, ["shape"] = p.Value.DeepClone() } : p.Value.DeepClone();
                newAvatar = Jsonc.SetTopLevel(newAvatar, "parts", parts.ToString(Formatting.Indented).Replace("\n", "\n  "));
            }
            var newExpr = exprText;
            if (transitions != null)
                foreach (var kv in transitions) newExpr = SetTransitions(newExpr, kv.Key, kv.Value);

            TableLoader.Parse(newAvatar, avatarPath);
            TableLoader.Parse(newExpr, exprPath);
            File.WriteAllText(avatarPath, newAvatar);
            File.WriteAllText(exprPath, newExpr);
            string after = null;
            try
            {
                TableLoader.Load(avatarPath);
                var written = TableLoader.Read(exprPath);
                if (transitions != null)
                    foreach (var kv in transitions)
                        if (!JToken.DeepEquals(written["stateMachines"]?[kv.Key]?["transitions"], kv.Value))
                            after = $"the transitions of {kv.Key} read back differ from the computed ones";
            }
            catch (TableLoader.TableException e) { after = "the generator cannot read the tables after writing: " + e.Message; }
            if (after != null)
            {
                File.WriteAllText(avatarPath, avatarText);
                File.WriteAllText(exprPath, exprText);
                Program.Out(new JObject { ["problem"] = after + " (the files were put back)" });
                Program.Out(new JObject { ["written"] = false });
                return 1;
            }

            if (decision.Prefab == Rules.Act.Write) Program.Out(new JObject { ["prefab"] = prefab, ["guid"] = prefabGuid });
            if (setMesh) Program.Out(new JObject { ["mesh"] = mesh });
            foreach (var p in newParts.Properties()) Program.Out(new JObject { ["part"] = p.Name, ["shape"] = p.Value });
            foreach (var c in changes)
                Program.Out(new JObject { ["transition"] = $"{c.Machine}: {c.From} -> {c.To}", ["device"] = c.Device, ["before"] = c.Before, ["after"] = c.After });
            if (th != null)
                foreach (var v in th.Values.Where(x => x.Skip != null)) Program.Out(new JObject { ["kept"] = $"{v.Family} ({v.Side})", ["reason"] = v.Skip });
            Program.Out(new JObject { ["written"] = true, ["avatar"] = avatarRel, ["expression"] = Program.Rel(project, exprPath) });
            return 0;
        }

        // The blendshapes of the mesh (as the shapes command names it) of the prefab, or null.
        static HashSet<string> ShapesOf(string project, UnityAssets assets, string prefab, string mesh)
        {
            foreach (var (fbx, prefix) in assets.ModelsOf(prefab))
            {
                if (prefix == null) continue;
                List<Fbx.Mesh> meshes;
                int topLevel;
                try { meshes = Fbx.Read(Program.Full(project, fbx), out topLevel); }
                catch (Program.Failure) { continue; }
                var meta = Program.Full(project, fbx) + ".meta";
                var preserve = File.Exists(meta) && File.ReadAllText(meta).Contains("preserveHierarchy: 1");
                foreach (var m in meshes)
                {
                    var path = m.Path;
                    if (topLevel == 1 && !preserve) { var cut = path.IndexOf('/'); path = cut < 0 ? "" : path.Substring(cut + 1); }
                    if ((prefix == "" ? path : prefix + "/" + path) == mesh) return new HashSet<string>(m.Shapes, StringComparer.Ordinal);
                }
            }
            return null;
        }

        // Replaces the "transitions" of a state machine, one transition per line.
        static string SetTransitions(string t, string machine, JArray list)
        {
            var top = Jsonc.Members(t, Jsonc.Root(t));
            var sms = Jsonc.Find(top, "stateMachines") ?? throw new Program.Failure("the expression table has no stateMachines");
            var sm = Jsonc.Find(Jsonc.Members(t, sms.ValueStart), machine) ?? throw new Program.Failure("no state machine " + machine);
            var tr = Jsonc.Find(Jsonc.Members(t, sm.ValueStart), "transitions") ?? throw new Program.Failure($"state machine {machine} has no transitions");
            var indent = Jsonc.IndentAt(t, tr.KeyStart);
            var lines = list.Select(x => indent + "  " + OneLine(x));
            var value = "[\n" + string.Join(",\n", lines) + "\n" + indent + "]";
            return t.Substring(0, tr.ValueStart) + value + t.Substring(tr.ValueEnd);
        }

        // { "from": "a", "to": "b", "when": [["Key", ">", 0.8]], "duration": 0.2 } as the template writes them.
        static string OneLine(JToken t)
        {
            switch (t)
            {
                case JObject o: return o.Count == 0 ? "{}" : "{ " + string.Join(", ", o.Properties().Select(p => JsonConvert.ToString(p.Name) + ": " + OneLine(p.Value))) + " }";
                case JArray a: return "[" + string.Join(", ", a.Select(OneLine)) + "]";
                default: return t.ToString(Formatting.None);
            }
        }
    }
}
