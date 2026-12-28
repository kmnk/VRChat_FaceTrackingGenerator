using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Kmnk.FaceTrackingGenerator
{
    public static partial class TableEditorChecks
    {
        // The line under each face movement of the Avatar tab for -ftTable, from the same code as the tab.
        //   -ftHelp en|ja|off   the language (default ja)
        //   -ftExpect <jsonl>   {"part", "tag": <bool>, "text": <string or null>} per line: exit 1 when a line differs
        // Prints [FTG] usage-line <movement>: tag=<bool> text=<text|none> and
        // [FTG] usage-lines: movements=<n> tags=<n> template=<n> tip="<tooltip>" expected=<n> failed=<n>
        public static void UsageLines() => Cli.Run(() =>
        {
            var help = CliArgs.Get("-ftHelp");
            EditorText.Override = help == "en" ? EditorText.Language.English : help == "off" ? EditorText.Language.Off : EditorText.Language.Japanese;
            var doc = TableDocument.Open(CliArgs.Require("-ftTable"));
            var usage = PartUsage.WithUnset(doc.Model());
            var perfectSync = PerfectSync.In(doc.Json(TableDocument.Expression));
            string Text(string part) => usage.TryGetValue(part, out var u) ? PartUsage.Text(u) : null;
            var all = PartNames.Used(doc.Json(TableDocument.Avatar), doc.Json(TableDocument.Expression));
            foreach (var p in all) Debug.Log($"[FTG] usage-line {p}: tag={perfectSync.Contains(p).ToString().ToLower()} text={Text(p) ?? "none"}");
            int expected = 0, failed = 0;
            var file = CliArgs.Get("-ftExpect");
            foreach (var line in file == null ? Enumerable.Empty<string>() : File.ReadAllLines(file).Where(l => l.Trim() != ""))
            {
                var e = JObject.Parse(line);
                var part = (string)e["part"];
                expected++;
                if (all.Contains(part) && (bool)e["tag"] == perfectSync.Contains(part) && (string)e["text"] == Text(part)) continue;
                failed++;
                Debug.Log($"[FTG] usage-line failed {part}: listed={all.Contains(part).ToString().ToLower()} expected tag={e["tag"]} text={(string)e["text"] ?? "none"}");
            }
            Debug.Log($"[FTG] usage-lines: movements={all.Count} tags={perfectSync.Count} template={PerfectSync.Template.Count} tip=\"{EditorText.Get("tip.perfectSync")}\" expected={expected} failed={failed}");
            return failed == 0 ? 0 : 1;
        });
    }
}
