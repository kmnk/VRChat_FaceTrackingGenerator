using System;
using System.Collections.Generic;

namespace FaceTrackingSetup
{
    // Finds values in the text of a table (JSON with comments) so that a value can be replaced while the comments and
    // the other lines stay, as the generator's TableWriter does.
    public static class Jsonc
    {
        public sealed class Member
        {
            public string Key;
            public int KeyStart, ValueStart, ValueEnd;
        }

        // Index of the next character that is not whitespace or a comment.
        public static int Skip(string t, int i)
        {
            while (i < t.Length)
            {
                if (char.IsWhiteSpace(t[i])) { i++; continue; }
                if (t[i] == '/' && i + 1 < t.Length && t[i + 1] == '/') { while (i < t.Length && t[i] != '\n') i++; continue; }
                if (t[i] == '/' && i + 1 < t.Length && t[i + 1] == '*') { var c = t.IndexOf("*/", i + 2, StringComparison.Ordinal); i = c < 0 ? t.Length : c + 2; continue; }
                break;
            }
            return i;
        }

        static int StringEnd(string t, int i)
        {
            for (int k = i + 1; k < t.Length; k++)
            {
                if (t[k] == '\\') { k++; continue; }
                if (t[k] == '"') return k + 1;
            }
            throw new FormatException("unterminated string");
        }

        // End index (exclusive) of the JSON value that starts at i.
        public static int ValueEnd(string t, int i)
        {
            if (t[i] == '"') return StringEnd(t, i);
            if (t[i] == '{' || t[i] == '[')
            {
                int depth = 0;
                for (int k = i; k < t.Length; k++)
                {
                    var c = t[k];
                    if (c == '"') { k = StringEnd(t, k) - 1; continue; }
                    if (c == '/' && k + 1 < t.Length && (t[k + 1] == '/' || t[k + 1] == '*')) { k = Skip(t, k) - 1; continue; }
                    if (c == '{' || c == '[') depth++;
                    else if ((c == '}' || c == ']') && --depth == 0) return k + 1;
                }
                throw new FormatException("unbalanced value");
            }
            int e = i;
            while (e < t.Length && t[e] != ',' && t[e] != '}' && t[e] != ']' && !char.IsWhiteSpace(t[e]) && t[e] != '/') e++;
            return e;
        }

        // The members of the object that starts at objStart ('{').
        public static List<Member> Members(string t, int objStart)
        {
            var list = new List<Member>();
            var i = Skip(t, objStart + 1);
            while (i < t.Length && t[i] != '}')
            {
                if (t[i] != '"') throw new FormatException($"a key was expected at {i}");
                var keyEnd = StringEnd(t, i);
                var key = Newtonsoft.Json.JsonConvert.DeserializeObject<string>(t.Substring(i, keyEnd - i));
                var colon = Skip(t, keyEnd);
                if (t[colon] != ':') throw new FormatException($"':' was expected at {colon}");
                var vs = Skip(t, colon + 1);
                var ve = ValueEnd(t, vs);
                list.Add(new Member { Key = key, KeyStart = i, ValueStart = vs, ValueEnd = ve });
                i = Skip(t, ve);
                if (i < t.Length && t[i] == ',') i = Skip(t, i + 1);
            }
            return list;
        }

        public static int Root(string t)
        {
            var i = Skip(t, 0);
            if (i >= t.Length || t[i] != '{') throw new FormatException("the top level must be an object");
            return i;
        }

        public static Member Find(List<Member> members, string key) => members.Find(m => m.Key == key);

        // The indentation (spaces) of the line that holds index i.
        public static string IndentAt(string t, int i)
        {
            var start = t.LastIndexOf('\n', Math.Max(0, i - 1)) + 1;
            var e = start;
            while (e < t.Length && (t[e] == ' ' || t[e] == '\t')) e++;
            return t.Substring(start, e - start);
        }

        // Replaces a top-level key's value, or adds the key at the end of the object.
        public static string SetTopLevel(string t, string key, string valueJson)
        {
            var root = Root(t);
            var members = Members(t, root);
            var m = Find(members, key);
            if (m != null) return t.Substring(0, m.ValueStart) + valueJson + t.Substring(m.ValueEnd);
            var close = ValueEnd(t, root) - 1;
            var before = t.Substring(0, close).TrimEnd();
            var sep = members.Count > 0 ? "," : "";
            return before + sep + "\n  " + Newtonsoft.Json.JsonConvert.ToString(key) + ": " + valueJson + "\n" + t.Substring(close);
        }
    }
}
