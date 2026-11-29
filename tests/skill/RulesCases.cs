using System;
using System.Linq;
using FaceTrackingSetup;
using P = FaceTrackingSetup.Rules.Prefab;
using M = FaceTrackingSetup.Rules.Mesh;
using A = FaceTrackingSetup.Rules.Act;

// The cases of the skill tool's Rules.Decide (what `write` does with the avatar table's prefab and mesh), one row each,
// and the rule every combination must keep: a value the generator resolves is never replaced, and a table with parts
// never gets another prefab or mesh.
static class RulesCases
{
    // table prefab, input prefab, same, table mesh, input mesh, same, table parts, input parts -> prefab, mesh, own mesh, problems
    static readonly (P tp, bool ip, bool ips, M tm, bool im, bool ims, bool tparts, bool iparts, A prefab, A mesh, bool own, string problems)[] Rows =
    {
        // a new table from the template: placeholder prefab (not found) and mesh "Body"
        (P.NotFound, true, false, M.OfPrefab, true, true, false, true, A.Write, A.Keep, false, ""),
        (P.NotFound, true, false, M.OfPrefab, true, false, false, true, A.Write, A.Keep, true, ""),
        (P.NotFound, true, false, M.NotOfPrefab, true, false, false, true, A.Write, A.Write, false, ""),
        (P.NotFound, false, false, M.NotOfPrefab, true, false, false, true, A.Refuse, A.Write, false, "no-prefab"),
        (P.Unset, true, false, M.Unset, true, false, false, true, A.Write, A.Write, false, ""),
        (P.Unset, false, false, M.Unset, true, false, false, true, A.Refuse, A.Write, false, "no-prefab"),
        // the prefab resolves (by guid or path)
        (P.Resolves, false, false, M.OfPrefab, true, true, true, true, A.Keep, A.Keep, false, ""),
        (P.Resolves, true, true, M.OfPrefab, true, true, true, true, A.Keep, A.Keep, false, ""),
        (P.Resolves, true, false, M.OfPrefab, true, true, true, true, A.Refuse, A.Keep, false, "prefab-differs"),
        (P.Resolves, false, false, M.OfPrefab, true, false, true, true, A.Keep, A.Keep, true, ""),
        // a mesh the user set that the FBX path does not show (renamed in the prefab), with parts: kept
        (P.Resolves, false, false, M.NotOfPrefab, true, false, true, true, A.Keep, A.Keep, true, ""),
        // ... without parts: the input's mesh is written
        (P.Resolves, false, false, M.NotOfPrefab, true, false, false, true, A.Keep, A.Write, false, ""),
        (P.Resolves, false, false, M.Unset, true, false, false, true, A.Keep, A.Write, false, ""),
        // parts but no table mesh: refused
        (P.Resolves, false, false, M.Unset, true, false, true, true, A.Keep, A.Refuse, false, "parts-without-table-mesh"),
        // the table's prefab moved away and is not found, with parts: refused, never replaced
        (P.NotFound, true, false, M.OfPrefab, true, true, true, true, A.Refuse, A.Keep, false, "prefab-not-found-with-parts"),
        // parts without an input mesh
        (P.Resolves, false, false, M.OfPrefab, false, false, false, true, A.Keep, A.Keep, false, "parts-without-input-mesh"),
        // only thresholds: nothing about the avatar is written
        (P.Resolves, false, false, M.OfPrefab, false, false, true, false, A.Keep, A.Keep, false, ""),
    };

    static int Main()
    {
        int failed = 0, n = 0;
        foreach (var r in Rows)
        {
            n++;
            var d = Rules.Decide(new Rules.Facts { TablePrefab = r.tp, InputPrefab = r.ip, InputPrefabSame = r.ips, TableMesh = r.tm, InputMesh = r.im, InputMeshSame = r.ims, TableHasParts = r.tparts, InputHasParts = r.iparts });
            var problems = string.Join(",", d.Problems);
            if (d.Prefab != r.prefab || d.Mesh != r.mesh || d.PartsWithOwnMesh != r.own || problems != r.problems)
            {
                failed++;
                Console.WriteLine($"skill: case {n} differs: prefab={d.Prefab} mesh={d.Mesh} own={d.PartsWithOwnMesh} problems={problems}");
            }
        }
        // Every combination: never replace a resolved prefab or a table mesh the parts depend on.
        foreach (P tp in Enum.GetValues(typeof(P)))
        foreach (M tm in Enum.GetValues(typeof(M)))
        foreach (var b in Enumerable.Range(0, 64))
        {
            var f = new Rules.Facts { TablePrefab = tp, TableMesh = tm, InputPrefab = (b & 1) != 0, InputPrefabSame = (b & 2) != 0, InputMesh = (b & 4) != 0, InputMeshSame = (b & 8) != 0, TableHasParts = (b & 16) != 0, InputHasParts = (b & 32) != 0 };
            var d = Rules.Decide(f);
            n++;
            var bad = (tp == P.Resolves && d.Prefab == A.Write) || (f.TableHasParts && (d.Prefab == A.Write || d.Mesh == A.Write)) || (tm == M.OfPrefab && d.Mesh == A.Write);
            if (bad) { failed++; Console.WriteLine($"skill: rule broken for {tp} {tm} {b}: prefab={d.Prefab} mesh={d.Mesh}"); }
        }
        Console.WriteLine($"skill: cases={n} failed={failed}");
        return failed == 0 ? 0 : 1;
    }
}
