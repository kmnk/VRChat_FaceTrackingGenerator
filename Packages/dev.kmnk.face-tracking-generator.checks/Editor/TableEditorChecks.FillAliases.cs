using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;

namespace Kmnk.FaceTrackingGenerator
{
    public static partial class TableEditorChecks
    {
        const string FillAliasesDir = "Assets/FTGCheckFillAliases";

        // What "Fill from Prefab" puts into the templates' parts for an avatar whose face mesh has only the blendshapes
        // -ftShapes "<name>,...": a Prefab Variant of -ftAvatar whose viseme mesh is a small generated mesh with those
        // names, and whose other meshes have no mesh (so that the avatar's own blendshapes are not found).
        // Prints [FTG] fill-aliases <part>=<shape|mesh/shape|NotSet> for every part of the templates, then a log line.
        // The Variant and the mesh are deleted at the end.
        public static void FillAliases() => Cli.Run(() =>
        {
            var basePath = CliArgs.Require("-ftAvatar");
            var names = CliArgs.Require("-ftShapes").Split(',').Select(s => s.Trim()).Where(s => s != "").ToArray();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(basePath) ?? throw new TableLoader.TableException("prefab not found: " + basePath);
            AssetDatabase.DeleteAsset(FillAliasesDir);
            AssetDatabase.CreateFolder("Assets", FillAliasesDir.Substring("Assets/".Length));
            try
            {
                var mesh = new Mesh { name = "FillAliasesFace" };
                var v = new[] { new Vector3(0, 1.5f, 0.1f), new Vector3(0.1f, 1.5f, 0.1f), new Vector3(0, 1.6f, 0.1f), new Vector3(0.1f, 1.6f, 0.1f) };
                mesh.vertices = v;
                mesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
                for (int i = 0; i < names.Length; i++)
                {
                    var d = new Vector3[v.Length];
                    d[i % v.Length] = new Vector3(0, 0, 0.001f * (i + 1));
                    mesh.AddBlendShapeFrame(names[i], 100, d, null, null);
                }
                var meshPath = FillAliasesDir + "/FillAliasesFace.asset";
                AssetDatabase.CreateAsset(mesh, meshPath);

                var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                string variantPath;
                try
                {
                    foreach (var r in inst.GetComponentsInChildren<SkinnedMeshRenderer>(true)) r.sharedMesh = null;
                    var faceGo = new GameObject("FillAliasesFace");
                    faceGo.transform.SetParent(inst.transform, false);
                    var smr = faceGo.AddComponent<SkinnedMeshRenderer>();
                    smr.sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
                    inst.GetComponent<VRCAvatarDescriptor>().VisemeSkinnedMesh = smr;
                    variantPath = FillAliasesDir + "/FillAliasesAvatar.prefab";
                    PrefabUtility.SaveAsPrefabAsset(inst, variantPath);
                }
                finally { Object.DestroyImmediate(inst); }

                var avatarTable = TableLoader.Read($"{Paths.Templates}/avatar.template.jsonc");
                var exprTable = TableLoader.Read($"{Paths.Templates}/expression.template.jsonc");
                var r2 = AvatarSetup.Fill(avatarTable, exprTable, AssetDatabase.LoadAssetAtPath<GameObject>(variantPath));
                foreach (var part in PartNames.Used(avatarTable, exprTable).Where(PartNames.IsForm))
                {
                    var t = r2.Parts[part];
                    var shown = t == null || t.Type == Newtonsoft.Json.Linq.JTokenType.Null ? "NotSet"
                        : t.Type == Newtonsoft.Json.Linq.JTokenType.String ? (string)t : $"{t["mesh"]}/{t["shape"]}";
                    Debug.Log($"[FTG] fill-aliases {part}={shown}");
                }
                foreach (var line in r2.Log.Where(l => l.StartsWith("parts:"))) Debug.Log("[FTG] fill-aliases log " + line);
                return 0;
            }
            finally { AssetDatabase.DeleteAsset(FillAliasesDir); }
        });
    }
}
