using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;

namespace Kmnk.FaceTrackingGenerator
{
    public static partial class TableEditorChecks
    {
        const string AvatarFindingsDir = "Assets/FTGCheckAvatarFindings";

        // The Check findings about the avatar (StaticChecker: no Expressions Menu, own Face Tracking values kept) for the
        // prefab of -ftTable and for two Prefab Variants of it made here: without an Expressions Menu ("no-menu"), and
        // with a Blendshapes Set of its own ("own-face-tracking", checked with overwriteFaceTracking false and true).
        // -ftHelp en|ja chooses the language of the texts. Prints [FTG] avatar-findings <case>: <finding> per finding
        // and [FTG] avatar-findings <case>: findings=<n> (the avatar findings only). The Variants are deleted at the end.
        public static void AvatarFindings() => Cli.Run(() =>
        {
            var help = CliArgs.Get("-ftHelp");
            if (help != null) EditorText.Override = help == "ja" ? EditorText.Language.Japanese : EditorText.Language.English;
            var model = TableLoader.Load(CliArgs.Require("-ftTable"));
            var prefabPath = AssetRefs.Path(model.Prefab, "prefab") ?? throw new TableLoader.TableException("the table has no prefab");
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            AssetDatabase.DeleteAsset(AvatarFindingsDir);
            AssetDatabase.CreateFolder("Assets", AvatarFindingsDir.Substring("Assets/".Length));
            try
            {
                string Make(string name, System.Action<VRCAvatarDescriptor> change)
                {
                    var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                    try
                    {
                        change(inst.GetComponent<VRCAvatarDescriptor>());
                        var path = $"{AvatarFindingsDir}/{name}.prefab";
                        PrefabUtility.SaveAsPrefabAsset(inst, path);
                        return path;
                    }
                    finally { Object.DestroyImmediate(inst); }
                }
                var noMenu = Make("NoMenu", d => d.expressionsMenu = null);
                var ownFt = Make("OwnFaceTracking", d =>
                {
                    var n = NativeKeys.Count;
                    var keys = new string[n];
                    var mesh = d.VisemeSkinnedMesh != null ? d.VisemeSkinnedMesh : d.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r => r.sharedMesh != null && r.sharedMesh.blendShapeCount > 0);
                    keys[NativeKeys.Index("JawOpen")] = mesh.sharedMesh.GetBlendShapeName(0);
                    d.enableFaceTracking = true;
                    d.faceTrackingBlendshapesSetList = new List<VRCAvatarDescriptor.FaceTrackingBlendshapesSet>
                    {
                        new VRCAvatarDescriptor.FaceTrackingBlendshapesSet
                        {
                            setName = "own", setWeight = 1,
                            faceTrackingBlendshapeNames = keys, faceTrackingBlendshapeMultipliers = Enumerable.Repeat(1f, n).ToArray(),
                        },
                    };
                    d.faceTrackingMeshes = new List<SkinnedMeshRenderer> { mesh };
                });

                void Run(string label, string path, bool overwrite)
                {
                    var keepPrefab = model.Prefab;
                    var keepOverwrite = model.OverwriteFaceTracking;
                    model.Prefab = new AssetRef { Guid = AssetDatabase.AssetPathToGUID(path), Path = path };
                    model.OverwriteFaceTracking = overwrite;
                    try
                    {
                        var found = StaticChecker.Check(model, null).Where(x => x.StartsWith("avatar: ") && !x.Contains("no face movement")).ToList();
                        foreach (var x in found) Debug.Log($"[FTG] avatar-findings {label}: {x}");
                        Debug.Log($"[FTG] avatar-findings {label}: findings={found.Count}");
                    }
                    finally { model.Prefab = keepPrefab; model.OverwriteFaceTracking = keepOverwrite; }
                }
                Run("prefab", prefabPath, model.OverwriteFaceTracking);
                Run("no-menu", noMenu, false);
                Run("own-face-tracking", ownFt, false);
                Run("own-face-tracking-overwrite", ownFt, true);
                return 0;
            }
            finally { AssetDatabase.DeleteAsset(AvatarFindingsDir); }
        });
    }
}
