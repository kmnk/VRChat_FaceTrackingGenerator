using System.Collections.Generic;

namespace FaceTrackingSetup
{
    // What `write` does with the avatar table's prefab and mesh, decided in one place from facts about the table and
    // the input. The rule for every case: a value the generator can already resolve is never replaced, and a table
    // that has parts never gets another prefab or mesh (string parts depend on the table's mesh, and all parts on its
    // avatar), so such a write is refused instead.
    public static class Rules
    {
        public enum Prefab { Unset, Resolves, NotFound }   // the table's prefab: no path or guid / found (by guid, else path) / given but not found
        public enum Mesh { Unset, OfPrefab, NotOfPrefab }  // the table's mesh: empty / a mesh of the prefab / not one
        public enum Act { Keep, Write, Refuse }

        public sealed class Facts
        {
            public Prefab TablePrefab;
            public bool InputPrefab;          // the input gives a prefab
            public bool InputPrefabSame;      // ... and it is the table's (when the table's resolves)
            public Mesh TableMesh;            // against the prefab that will be used
            public bool InputMesh;            // the input gives a mesh
            public bool InputMeshSame;        // ... and it is the table's mesh
            public bool TableHasParts;
            public bool InputHasParts;
        }

        public sealed class Decision
        {
            public Act Prefab, Mesh;
            public bool PartsWithOwnMesh;     // new parts are written as {"mesh", "shape"} (input mesh differs from the kept one)
            public readonly List<string> Problems = new List<string>();
        }

        public static Decision Decide(Facts f)
        {
            var d = new Decision();
            // prefab
            if (f.TablePrefab == Prefab.Resolves)
            {
                d.Prefab = Act.Keep;
                if (f.InputPrefab && !f.InputPrefabSame) { d.Prefab = Act.Refuse; d.Problems.Add("prefab-differs"); }
            }
            else if (f.TableHasParts) { d.Prefab = Act.Refuse; d.Problems.Add("prefab-not-found-with-parts"); }
            else if (f.InputPrefab) d.Prefab = Act.Write;
            else { d.Prefab = Act.Refuse; d.Problems.Add("no-prefab"); }

            // mesh
            if (f.TableHasParts)
            {
                d.Mesh = Act.Keep;
                if (f.TableMesh == Mesh.Unset && f.InputHasParts) { d.Mesh = Act.Refuse; d.Problems.Add("parts-without-table-mesh"); }
            }
            else if (f.TableMesh == Mesh.OfPrefab) d.Mesh = Act.Keep;
            else if (f.InputMesh) d.Mesh = f.InputMeshSame ? Act.Keep : Act.Write;
            else d.Mesh = Act.Keep;

            if (f.InputHasParts && !f.InputMesh) d.Problems.Add("parts-without-input-mesh");
            d.PartsWithOwnMesh = f.InputHasParts && f.InputMesh && d.Mesh == Act.Keep && !f.InputMeshSame;
            return d;
        }

        public static string Text(string problem, string tablePrefab, string inputPrefab) => problem switch
        {
            "prefab-differs" => $"the table's prefab is {tablePrefab}, not {inputPrefab}",
            "prefab-not-found-with-parts" => $"the table's prefab ({tablePrefab}) is not in the project and the table has parts: set the prefab in the Avatar tab first",
            "no-prefab" => "no prefab: the table has none and the input gives none",
            "parts-without-table-mesh" => "the table has parts but no \"mesh\": set the face mesh in the Avatar tab first",
            "parts-without-input-mesh" => "parts are given without \"mesh\"",
            _ => problem,
        };
    }
}
