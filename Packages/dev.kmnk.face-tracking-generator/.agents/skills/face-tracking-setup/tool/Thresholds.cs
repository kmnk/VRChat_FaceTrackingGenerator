using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kmnk.FaceTrackingGenerator;
using Newtonsoft.Json.Linq;

namespace FaceTrackingSetup
{
    // Transition values from the user's own ft-measure recordings (the avatar table's "measurements"), per device:
    //   R = the larger of the key's largest value in the relaxed face ("neutral") and while reading with a relaxed face
    //       ("read_neutral"), the larger side
    //   P = the key's smallest value in the face's item, the smaller side (an entering transition needs both sides)
    //   entering ('>') = R + (P - R) * 2/3, leaving ('<') = R + (P - R) / 3, two decimals
    // A device where P - R < MinGap cannot tell the face from the relaxed face, and keeps its values.
    public sealed class Thresholds
    {
        public const double MinGap = 0.2;

        // Tracking keys (without Left/Right) whose transitions are set, and the ft-measure item of the face.
        public static readonly (string key, string item)[] Families = { ("MouthCornerPull", "mouth_smile"), ("MouthFrown", "mouth_frown") };

        public sealed class Value
        {
            public string Family, Item, Side, Skip;
            public double R, P, Enter, Exit;
        }

        public readonly List<Value> Values = new List<Value>();
        public readonly List<string> Warnings = new List<string>();

        public Value Of(string family, string side) => Values.FirstOrDefault(v => v.Family == family && v.Side == side && v.Skip == null);

        public static Thresholds Compute(string avatarTablePath)
        {
            var t = new Thresholds();
            var avatar = TableLoader.Read(avatarTablePath);
            var m = Measurements.Load(Path.GetDirectoryName(avatarTablePath), avatar["measurements"], t.Warnings);
            foreach (var side in Measurements.Sides)
            {
                var s = m.Of(side);
                foreach (var (key, item) in Families)
                {
                    var v = new Value { Family = key, Item = item, Side = side };
                    t.Values.Add(v);
                    if (s == null) { v.Skip = "no recordings for this device"; continue; }
                    var face = s.ItemOf(item);
                    if (face == null) { v.Skip = $"the recordings have no item {item}"; continue; }
                    var relaxed = s.ItemOf(Measurements.NeutralId);
                    var reading = s.ItemOf(Measurements.ReadNeutralId);
                    v.R = new[] { "Left", "Right" }.Max(x => Math.Max(relaxed?.Of(key + x).max ?? 0, reading?.Of(key + x).max ?? 0));
                    v.P = new[] { "Left", "Right" }.Min(x => face.Of(key + x).min);
                    if (v.P - v.R < MinGap) { v.Skip = $"{item} ({v.P:0.###}) is not far enough above the relaxed face ({v.R:0.###})"; continue; }
                    v.Enter = Math.Round(v.R + (v.P - v.R) * 2 / 3, 2, MidpointRounding.AwayFromZero);
                    v.Exit = Math.Round(v.R + (v.P - v.R) / 3, 2, MidpointRounding.AwayFromZero);
                }
            }
            return t;
        }

        public IEnumerable<JObject> Lines()
        {
            foreach (var w in Warnings) yield return new JObject { ["warning"] = w };
            foreach (var v in Values)
                yield return v.Skip != null
                    ? new JObject { ["key"] = v.Family, ["item"] = v.Item, ["device"] = v.Side, ["skip"] = v.Skip }
                    : new JObject { ["key"] = v.Family, ["item"] = v.Item, ["device"] = v.Side, ["relaxed"] = Math.Round(v.R, 3), ["face"] = Math.Round(v.P, 3), ["enter"] = v.Enter, ["leave"] = v.Exit };
        }

        // The family of a transition: all its conditions compare keys <family>Left/Right; null otherwise.
        static string FamilyOf(JObject transition)
        {
            var when = transition["when"] as JArray;
            if (when == null || when.Count == 0) return null;
            string family = null;
            foreach (var c in when.OfType<JArray>())
            {
                var key = ((string)c[0] ?? "").Replace("v2/", "");
                var f = Families.Select(x => x.key).FirstOrDefault(x => key == x + "Left" || key == x + "Right");
                if (f == null || (family != null && f != family)) return null;
                family = f;
            }
            return family;
        }

        public sealed class Change
        {
            public string Machine, From, To, Device, Before, After;
        }

        // New "transitions" of each state machine that changes (by name), and the changes made.
        public Dictionary<string, JArray> Apply(JObject expression, List<Change> changes)
        {
            var result = new Dictionary<string, JArray>(StringComparer.Ordinal);
            if (!(expression["stateMachines"] is JObject sms)) return result;
            foreach (var sm in sms.Properties())
            {
                if (!(sm.Value["transitions"] is JArray list)) continue;
                var outList = new JArray();
                var changed = false;
                foreach (var t in list)
                {
                    if (!(t is JObject tr) || FamilyOf(tr) is not string family) { outList.Add(t.DeepClone()); continue; }
                    var device = (string)tr["device"];
                    var sides = device != null ? new[] { device } : Measurements.Sides;
                    var anyValue = sides.Any(s => Of(family, s) != null);
                    if (!anyValue) { outList.Add(t.DeepClone()); continue; }
                    foreach (var side in sides)
                    {
                        var copy = (JObject)tr.DeepClone();
                        if (device == null) copy = WithDevice(copy, side);
                        var v = Of(family, side);
                        if (v != null)
                            foreach (var c in ((JArray)copy["when"]).OfType<JArray>())
                                c[2] = (string)c[1] == ">" ? v.Enter : v.Exit;
                        var before = Conditions(tr);
                        var after = Conditions(copy);
                        // A device without values keeps its condition: splitting it off is not a change of its values.
                        if (before != after || (device == null && v != null))
                        {
                            changed = true;
                            changes.Add(new Change { Machine = sm.Name, From = (string)tr["from"], To = (string)tr["to"], Device = side, Before = before, After = after });
                        }
                        outList.Add(copy);
                    }
                }
                if (changed) result[sm.Name] = outList;
            }
            return result;
        }

        static string Conditions(JObject t) => string.Join(", ", ((JArray)t["when"]).OfType<JArray>().Select(c => $"{c[0]} {c[1]} {c[2]}"));

        // The transition with "device" placed after "to" (the order the template writes).
        static JObject WithDevice(JObject t, string device)
        {
            var o = new JObject();
            foreach (var p in t.Properties())
            {
                o[p.Name] = p.Value;
                if (p.Name == "to") o["device"] = device;
            }
            if (o["device"] == null) o["device"] = device;
            return o;
        }
    }
}
