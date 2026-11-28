using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace FaceTrackingParts
{
    // Reads the blendshape channel names of a binary FBX per mesh, without Unity. A blendshape channel (Deformer of class
    // BlendShapeChannel) is connected to a BlendShape deformer, that to the Geometry, and that to the mesh's Model; the
    // Model's parents give the path from the model's root, as Unity names the objects of an imported model.
    public static class Fbx
    {
        public sealed class Mesh
        {
            public string Path;
            public readonly List<string> Shapes = new List<string>();
        }

        sealed class Obj
        {
            public string Node, Class, Name;
        }

        // topLevel: how many Models hang from the scene root. Unity drops the root node of a model that has exactly one
        // (unless the import setting Preserve Hierarchy is on), so the caller strips it from the paths then.
        public static List<Mesh> Read(string path, out int topLevel)
        {
            var d = File.ReadAllBytes(path);
            var magic = Encoding.ASCII.GetBytes("Kaydara FBX Binary  ");
            if (d.Length < 27 || !d.Take(magic.Length).SequenceEqual(magic))
                throw new Program.Failure(Path.GetFileName(path) + " is not a binary FBX (an ASCII FBX is not read)");
            var version = BitConverter.ToUInt32(d, 23);
            var objs = new Dictionary<long, Obj>();
            var parents = new Dictionary<long, List<long>>();
            Walk(d, 27, d.Length, version >= 7500, null, objs, parents);

            long? Up(long id, string node, string cls)
            {
                var seen = new HashSet<long>();
                var todo = new Stack<long>();
                todo.Push(id);
                while (todo.Count > 0)
                {
                    var x = todo.Pop();
                    if (!parents.TryGetValue(x, out var ps)) continue;
                    foreach (var y in ps)
                    {
                        if (!seen.Add(y) || !objs.TryGetValue(y, out var o)) continue;
                        if (o.Node == node && (cls == null || o.Class == cls)) return y;
                        todo.Push(y);
                    }
                }
                return null;
            }

            string ModelPath(long model)
            {
                var names = new List<string>();
                for (long? m = model; m != null;)
                {
                    names.Add(objs[m.Value].Name);
                    // The parent Model of a Model (the scene root, id 0, is not an object).
                    m = parents.TryGetValue(m.Value, out var ps) ? ps.Where(p => objs.TryGetValue(p, out var o) && o.Node == "Model").Cast<long?>().FirstOrDefault() : null;
                    if (names.Count > 64) break;
                }
                names.Reverse();
                return string.Join("/", names);
            }

            topLevel = objs.Count(o => o.Value.Node == "Model" && !(parents.TryGetValue(o.Key, out var ps) && ps.Any(x => objs.TryGetValue(x, out var po) && po.Node == "Model")));
            var meshes = new Dictionary<long, Mesh>();
            var order = new List<long>();
            foreach (var kv in objs)
            {
                if (kv.Value.Node != "Deformer" || kv.Value.Class != "BlendShapeChannel") continue;
                var model = Up(kv.Key, "Model", "Mesh");
                if (model == null) continue;
                if (!meshes.TryGetValue(model.Value, out var mesh))
                {
                    meshes[model.Value] = mesh = new Mesh { Path = ModelPath(model.Value) };
                    order.Add(model.Value);
                }
                if (!mesh.Shapes.Contains(kv.Value.Name)) mesh.Shapes.Add(kv.Value.Name);
            }
            return order.Select(m => meshes[m]).ToList();
        }

        static void Walk(byte[] d, long p, long end, bool v64, string parent, Dictionary<long, Obj> objs, Dictionary<long, List<long>> parents)
        {
            while (p < end)
            {
                long eo, n, pl;
                if (v64) { eo = (long)BitConverter.ToUInt64(d, (int)p); n = (long)BitConverter.ToUInt64(d, (int)p + 8); pl = (long)BitConverter.ToUInt64(d, (int)p + 16); p += 24; }
                else { eo = BitConverter.ToUInt32(d, (int)p); n = BitConverter.ToUInt32(d, (int)p + 4); pl = BitConverter.ToUInt32(d, (int)p + 8); p += 12; }
                int nl = d[p]; p += 1;
                if (eo == 0) return;
                var name = Encoding.ASCII.GetString(d, (int)p, nl); p += nl;
                var props = Props(d, p, n);
                p += pl;
                if (parent == "Objects" && props.Count >= 3 && props[0] is long id && props[1] is byte[] full && props[2] is byte[] cls)
                    objs[id] = new Obj { Node = name, Class = Encoding.UTF8.GetString(cls), Name = NameOf(full) };
                if (parent == "Connections" && name == "C" && props.Count >= 3 && props[0] is byte[] kind && Encoding.ASCII.GetString(kind) == "OO" && props[1] is long child && props[2] is long par)
                {
                    if (!parents.TryGetValue(child, out var l)) parents[child] = l = new List<long>();
                    l.Add(par);
                }
                if (p < eo) Walk(d, p, eo, v64, name, objs, parents);
                p = eo;
            }
        }

        // "Name\0\1Class" -> Name
        static string NameOf(byte[] full)
        {
            var i = 0;
            while (i + 1 < full.Length && !(full[i] == 0 && full[i + 1] == 1)) i++;
            return Encoding.UTF8.GetString(full, 0, i + 1 < full.Length ? i : full.Length);
        }

        static List<object> Props(byte[] d, long p, long n)
        {
            var list = new List<object>();
            for (long k = 0; k < n; k++)
            {
                var t = (char)d[p]; p += 1;
                switch (t)
                {
                    case 'S':
                    case 'R':
                        var len = BitConverter.ToUInt32(d, (int)p); p += 4;
                        var b = new byte[len]; Array.Copy(d, p, b, 0, len); p += len;
                        list.Add(b);
                        break;
                    case 'L': list.Add(BitConverter.ToInt64(d, (int)p)); p += 8; break;
                    case 'Y': p += 2; list.Add(null); break;
                    case 'C': p += 1; list.Add(null); break;
                    case 'I': case 'F': p += 4; list.Add(null); break;
                    case 'D': p += 8; list.Add(null); break;
                    default:
                        // Arrays: count, encoding, compressed length, then the data (not read).
                        var clen = BitConverter.ToUInt32(d, (int)p + 8);
                        p += 12 + clen;
                        list.Add(null);
                        break;
                }
            }
            return list;
        }
    }
}
