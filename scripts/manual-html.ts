// Builds the offline HTML of a manual from its Markdown.
//
// Usage: deno run --allow-read --allow-write scripts/manual-html.ts <manual dir> <out dir>
//   <manual dir>  has README.md (the manual) and images/ (PNG files it links to)
//   <out dir>     gets index.html and a copy of images/
//
// The Markdown is the source; GitHub shows it as it is. The HTML has the same text with
// heading ids named as GitHub names them, a table of contents from the h2 and h3 headings,
// bare URLs as links (as GitHub shows them), and its own CSS (no files or network besides images/). Raw HTML in the Markdown is not
// rendered, so GitHub and the HTML show the same thing. The same input gives the same output.
// What a part is for (an example, an exception, ...) is written in the Markdown as a label, and the
// HTML adds a look to each label; see "Roles" below. The words are the same in both.
// Exits 1 when a link to "#..." does not match a heading, 2 on usage or file errors.
//
// The same script is in kmnk/VRChat_FaceTrackingGenerator and kmnk/ft-measure; change both.
import MarkdownIt from "npm:markdown-it@14.1.0";

const [manualDir, outDir] = Deno.args;
if (!manualDir || !outDir) {
  console.error("usage: manual-html.ts <manual dir> <out dir>");
  Deno.exit(2);
}

let source: string;
try {
  source = await Deno.readTextFile(`${manualDir}/README.md`);
} catch (e) {
  console.error(`manual-html: cannot read ${manualDir}/README.md: ${e}`);
  Deno.exit(2);
}

// GitHub's heading ids: lower case, drop what is not a letter, a number, a space, "_" or "-",
// spaces to "-", and "-1", "-2" for the second and later headings of the same id.
function slug(text: string): string {
  return text.trim().toLowerCase().replace(/[^\p{L}\p{M}\p{N}\s_-]/gu, "").replace(/\s/g, "-");
}

const md = new MarkdownIt({ html: false, linkify: true, typographer: false });
const headings: { level: number; id: string; text: string }[] = [];
md.core.ruler.push("heading_ids", (state) => {
  const used = new Map<string, number>();
  const tokens = state.tokens;
  for (let i = 0; i < tokens.length; i++) {
    if (tokens[i].type !== "heading_open") continue;
    const text = tokens[i + 1].children?.filter((t) => t.type === "text" || t.type === "code_inline")
      .map((t) => t.content).join("") ?? tokens[i + 1].content;
    const base = slug(text);
    const n = used.get(base) ?? 0;
    used.set(base, n + 1);
    const id = n === 0 ? base : `${base}-${n}`;
    tokens[i].attrSet("id", id);
    headings.push({ level: Number(tokens[i].tag.slice(1)), id, text });
  }
});

// Roles. The Markdown has only these forms, and GitHub shows them as a quote, a heading or plain text:
//   > **具体例:** ...                a quote that starts with a label
//   #### 具体例: ...                 a heading that starts with a label; its part ends at the next heading
//   1. （...だけ）...            a step or a heading only for some readers
//   a paragraph that starts with 画像 right after an image is its caption
const roles: Record<string, string> = {
  "具体例": "example",
  "例外": "exception",
  "補足": "note",
  "注意": "caution",
  "うまくいかないとき": "trouble",
};
const label = Object.keys(roles).sort((a, b) => b.length - a.length).join("|");
const only = /（(?:(?!）|<\/(?:li|h\d)>).)*だけ）/;

function addRoles(html: string): string {
  html = html.replace(
    new RegExp(`<blockquote>\\n<p><strong>(${label}):</strong>`, "g"),
    (_, l) => `<blockquote class="role ${roles[l]}">\n<p><strong class="label">${l}<span class="colon">:</span></strong>`,
  );
  // Split at the headings: each piece is a heading and what follows it.
  html = html.split(/(?=<h[1-6][ >])/).map((piece) => {
    const m = piece.match(new RegExp(`^(<h([1-6])[^>]*>)(${label}):`));
    piece = piece.replace(/^<h[2-6].*/, (h) => h.replace(only, '<span class="only">$&</span>'));
    if (!m) return piece;
    const head = `${m[1]}<span class="label">${m[3]}<span class="colon">:</span></span>`;
    return `<section class="role ${roles[m[3]]}">\n${head}${piece.slice(m[0].length)}</section>\n`;
  }).join("");
  // In a numbered step, the first sentence is what to do; the rest is what happens or a remark.
  html = html.replace(/<ol[^>]*>[\s\S]*?<\/ol>/g, (ol) =>
    ol.replace(/<li>(.*)/g, (_, line: string) => {
      const start = line.match(new RegExp(`^${only.source}`))?.[0] ?? "";
      const text = line.slice(start.length);
      const end = text.indexOf("。") + 1;
      const tail = text.endsWith("</li>") ? "</li>" : "";
      const rest = end > 0 ? text.slice(end, text.length - tail.length) : "";
      const first = rest ? text.slice(0, end) : text.slice(0, text.length - tail.length);
      return `<li>${start && `<span class="only">${start}</span>`}${first}` +
        `${rest && `<span class="rest">${rest}</span>`}${tail}`;
    }));
  html = html.replace(/<ol start="(\d+)">/g, (_, n) => `<ol start="${n}" style="--from: ${Number(n) - 1}">`);
  return html.replace(/(<p><img [^>]*><\/p>\n)<p>(?=画像)/g, '$1<p class="caption">');
}

const body = addRoles(md.render(source));
const ids = new Set(headings.map((h) => h.id));

// Links inside the page must match a heading.
const broken: string[] = [];
for (const m of body.matchAll(/href="#([^"]*)"/g)) {
  const id = decodeURIComponent(m[1]);
  if (!ids.has(id)) broken.push(`#${id}`);
}
if (broken.length > 0) {
  console.error(`manual-html: links that match no heading: ${[...new Set(broken)].join(", ")}`);
  Deno.exit(1);
}

const escape = (s: string) =>
  s.replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;").replaceAll('"', "&quot;");
const title = headings.find((h) => h.level === 1)?.text ?? "Manual";
const toc = headings.filter((h) => h.level === 2 || h.level === 3)
  .map((h) => `<li class="toc-${h.level}"><a href="#${encodeURIComponent(h.id)}">${escape(h.text)}</a></li>`)
  .join("\n");

// The table of contents goes before the first h2 (after the title and the opening paragraphs).
const nav = `<nav class="toc" aria-label="目次">\n<strong>目次</strong>\n<ul>\n${toc}\n</ul>\n</nav>\n`;
const firstH2 = body.indexOf("<h2");
const withToc = firstH2 < 0 ? body + nav : body.slice(0, firstH2) + nav + body.slice(firstH2);

const css = `
:root { color-scheme: light dark; --fg: #1f2328; --bg: #ffffff; --muted: #59636e; --line: #d1d9e0; --code: #f6f8fa; --link: #0969da; --main: #0b5cad; --rest: #4d5661; --soft: #f1f4f8; --warn: #b3400a; --on: #ffffff; }
@media (prefers-color-scheme: dark) { :root { --fg: #e6edf3; --bg: #0d1117; --muted: #9198a1; --line: #3d444d; --code: #151b23; --link: #4493f8; --main: #6cb0ff; --rest: #aab4bf; --soft: #1b222c; --warn: #ff9a62; --on: #0d1117; } }
* { box-sizing: border-box; }
body { margin: 0; background: var(--bg); color: var(--fg); font: 16px/1.8 system-ui, -apple-system, "Segoe UI", "Hiragino Sans", "Yu Gothic UI", "Meiryo", sans-serif; }
/* No maximum width: only the width of the window decides where the lines wrap. */
.page { padding: 24px 32px 64px; }
p:has(> img) { margin: 1.6em 0; }
p { margin: 1em 0; }
ul, ol { padding-left: 1.8em; margin: 1.1em 0; }
li { margin: 0.45em 0; }
li > p { margin: 0.35em 0; }
li > ul, li > ol { margin: 0.35em 0; }
a { color: var(--link); }
h1, h2, h3, h4 { line-height: 1.4; margin: 2em 0 0.6em; }
h1 { margin-top: 0.5em; font-size: 1.9em; }
h2 { font-size: 1.5em; padding-bottom: 0.3em; border-bottom: 1px solid var(--line); }
h2 { margin-top: 3em; }
h3 { font-size: 1.25em; margin-top: 2.6em; padding-left: 0.6em; border-left: 5px solid var(--main); }
h4 { font-size: 1.08em; }
h5 { font-size: 1em; line-height: 1.4; margin: 1.8em 0 0.6em; }
nav.toc { border: 1px solid var(--line); border-radius: 8px; padding: 12px 20px; margin: 24px 0; }
nav.toc ul { margin: 0; padding-left: 1.2em; }
nav.toc li { margin: 0; }
nav.toc .toc-3 { margin-left: 1.2em; font-size: 0.95em; }
img { max-width: 100%; height: auto; border: 1px solid var(--line); border-radius: 4px; }
table { border-collapse: collapse; display: block; overflow-x: auto; margin: 1em 0; }
th, td { border: 1px solid var(--line); padding: 8px 14px; text-align: left; vertical-align: top; line-height: 1.7; min-width: 8em; }
th { background: var(--code); }
code { background: var(--code); border-radius: 4px; padding: 0.1em 0.35em; font-size: 0.9em; }
pre { background: var(--code); border-radius: 6px; padding: 12px 16px; overflow-x: auto; }
pre code { padding: 0; }
blockquote { margin: 1em 0; padding: 0 1em; color: var(--muted); border-left: 4px solid var(--line); }
/* Steps: a round number; the action in the text color, the rest of the step lighter. */
main ol { list-style: none; padding-left: 0; counter-reset: step var(--from, 0); }
main ol > li { counter-increment: step; position: relative; padding-left: 2.6em; margin: 0.8em 0; }
main ol > li::before { content: counter(step); position: absolute; left: 0; top: 0.1em; width: 1.75em; height: 1.75em; line-height: 1.75em; border-radius: 50%; background: var(--main); color: var(--on); text-align: center; font-weight: 700; font-size: 0.92em; }
.rest { color: var(--rest); }
.only { color: var(--main); font-weight: 700; }
.caption { margin-top: -1em; color: var(--rest); font-size: 0.93em; }
/* Roles: each has its own shape, so they differ without color too. Plain text has none. */
.role { color: var(--fg); margin: 1.4em 0; }
.role .label { margin-right: 0.7em; }
.colon { position: absolute; opacity: 0; }
blockquote.role > p { margin: 0; }
.example { border: 0; border-radius: 8px; background: var(--soft); padding: 12px 18px; }
.example .label { border-radius: 4px; background: var(--rest); color: var(--on); padding: 0.1em 0.7em; font-size: 0.9em; }
.exception { border: 0; border-top: 2px solid var(--main); border-bottom: 2px solid var(--main); padding: 10px 6px; }
.exception .label { color: var(--main); }
.note { border: 0; border-left: 1px solid var(--muted); padding: 2px 0 2px 18px; color: var(--rest); }
.note .label { color: var(--fg); }
.caution { border: 2px solid var(--warn); border-radius: 8px; padding: 10px 16px; }
.caution .label { color: var(--warn); }
.caution .label::before { content: "⚠\\FE0E "; }
.trouble { border: 1px dashed var(--muted); border-radius: 8px; padding: 12px 18px; }
.trouble .label { border: 1px solid var(--rest); border-radius: 4px; padding: 0.05em 0.6em; font-size: 0.9em; }
section.role > :is(h3, h4, h5) { margin-top: 0.2em; }
section.role > :last-child { margin-bottom: 0.2em; }
`;

const html = `<!doctype html>
<html lang="ja">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>${escape(title)}</title>
<style>${css}</style>
</head>
<body>
<div class="page">
<main>
${withToc}</main>
</div>
</body>
</html>
`;

await Deno.mkdir(outDir, { recursive: true });
await Deno.writeTextFile(`${outDir}/index.html`, html);

// Copy images/ (sorted, so the copy does not depend on the directory order).
async function copyDir(from: string, to: string) {
  const entries: Deno.DirEntry[] = [];
  try {
    for await (const e of Deno.readDir(from)) entries.push(e);
  } catch (e) {
    if (e instanceof Deno.errors.NotFound) return;
    throw e;
  }
  entries.sort((a, b) => a.name < b.name ? -1 : 1);
  await Deno.mkdir(to, { recursive: true });
  for (const e of entries) {
    if (e.name.startsWith(".")) continue;
    if (e.isDirectory) await copyDir(`${from}/${e.name}`, `${to}/${e.name}`);
    else if (e.isFile) await Deno.copyFile(`${from}/${e.name}`, `${to}/${e.name}`);
  }
}
await copyDir(`${manualDir}/images`, `${outDir}/images`);
console.log(`manual-html: ${outDir}/index.html (${headings.length} headings)`);
