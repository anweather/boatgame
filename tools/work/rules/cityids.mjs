// A city's id written in the code (C102; the user, 2026-12-03, "A city kind composes seven parts"; docs/design/studies/city-kind/): a great city is told apart by its kind's parts, never by checking its id, so a city's id (a kind's id or its kit's, hinterland's, people's or voice's, read from the catalog Scripts/CityKinds/CityKinds.cs) compared, switched on, used as a key or a lone argument, or given a name of its own by a const, is allowed only in the catalog and in that city's own kit (its files named for the kit, BoneKit.cs, BoneWall.cs, or a folder named for it). Game code only (Scripts/, not its Tests/). A warning until C103 takes the checks out; then Fails is true and each is an error.
import { blanked } from './csharp.mjs';

export const Catalog = 'unity/Assets/Boat/Scripts/CityKinds/';
export const CatalogFile = Catalog + 'CityKinds.cs';
export const Fails = false;

const scripts = 'unity/Assets/Boat/Scripts/';
const wordChecks = /\b(Contains|StartsWith|EndsWith|IndexOf|LastIndexOf|Replace|Split|Trim)\s*\(\s*$/;

export function readKinds(catalogText) {
  const kinds = [];
  for (const row of catalogText.split('\n')) {
    const m = /new\s+CityKind\(\s*"([^"]+)"/.exec(row);
    if (!m) continue;
    const part = (name) => (new RegExp(`\\b${name}:\\s*"([^"]+)"`).exec(row) ?? [])[1];
    kinds.push({ id: m[1], kit: part('kit'), hinterland: part('hinterland'), people: part('people'), voice: part('voice') });
  }
  return kinds;
}

export function idsOf(kinds) {
  const ids = new Map();
  for (const k of kinds)
    for (const id of [k.id, k.kit, k.hinterland, k.people, k.voice])
      if (id) { if (!ids.has(id)) ids.set(id, new Set()); ids.get(id).add(k); }
  return ids;
}

const capital = (s) => s[0].toUpperCase() + s.slice(1);

export function ownKit(path, kit) {
  if (!kit) return false;
  const names = [capital(kit), capital(kit.replace(/s$/, ''))];
  const file = path.split('/').pop();
  const folders = path.split('/').slice(0, -1);
  return names.some((n) => folders.includes(n) || folders.includes(n + 'Kit') || new RegExp(`^${n}[A-Z]\\w*\\.cs$`).test(file));
}

function checked(code, at, length, literal) {
  const before = code.slice(Math.max(0, at - 24), at);
  const after = code.slice(at + length, at + length + 12);
  if (/(==|!=)\s*$/.test(before) || /^\s*(==|!=)/.test(after)) return 'compared';
  if (/\bcase\s+$/.test(before)) return 'a case';
  if (literal && /^\s*=>/.test(after)) return 'a switch arm';
  if (/\[\s*$/.test(before) && /^\s*\]/.test(after)) return 'a key';
  if (/\w\s*\(\s*$/.test(before) && /^\s*\)/.test(after) && !wordChecks.test(before)) return 'a lone argument';
  if (/\.Equals\s*\(\s*$/.test(before)) return 'compared';
  return null;
}

export function cityIdFindings(files, catalogText) {
  const kinds = readKinds(catalogText);
  const ids = idsOf(kinds);
  const game = [...files].filter(([p]) => p.endsWith('.cs') && p.startsWith(scripts) && !/\/Tests\//.test(p));
  const allowed = (path, id) => path.startsWith(Catalog) || [...ids.get(id)].some((k) => ownKit(path, k.kit));
  const aliases = new Map();
  const findings = [];
  const lineOf = (text, at) => text.slice(0, at).split('\n').length;
  for (const [path, text] of game) {
    const code = blanked(text);
    for (const m of text.matchAll(/\bconst\s+string\s+([^;]+);/g)) {
      if (code.slice(m.index, m.index + 5) !== 'const') continue;
      for (const d of m[1].matchAll(/(\w+)\s*=\s*"([^"]*)"/g)) {
        if (!ids.has(d[2]) || /Biome$/.test(d[1])) continue;
        const owner = [...code.slice(0, m.index).matchAll(/\bclass\s+(\w+)/g)].pop()?.[1];
        aliases.set(`${owner}.${d[1]}`, { id: d[2], name: d[1], owner, path });
        if (!allowed(path, d[2])) findings.push({ path, line: lineOf(text, m.index), id: d[2], how: `named ${d[1]}` });
      }
    }
  }
  for (const [path, text] of game) {
    const code = blanked(text);
    for (const m of text.matchAll(/"([^"\n]*)"/g)) {
      if (!ids.has(m[1]) || code[m.index] !== '"' || allowed(path, m[1])) continue;
      const how = checked(code, m.index, m[0].length, true);
      if (how) findings.push({ path, line: lineOf(text, m.index), id: m[1], how });
    }
    for (const a of aliases.values()) {
      if (allowed(path, a.id)) continue;
      const use = new RegExp(a.path === path ? String.raw`(?:\b${a.owner}\s*\.\s*|(?<![\w.]\s*))\b${a.name}\b` : String.raw`\b${a.owner}\s*\.\s*${a.name}\b`, 'g');
      for (const m of code.matchAll(use)) {
        const how = checked(code, m.index, m[0].length, false);
        if (how) findings.push({ path, line: lineOf(text, m.index), id: a.id, how: `${how} as ${a.owner}.${a.name}` });
      }
    }
  }
  findings.sort((a, b) => a.path.localeCompare(b.path) || a.line - b.line);
  const said = findings.map((f) => `${f.path}:${f.line}: city id: "${f.id}" ${f.how}, outside the catalog (${CatalogFile}) and its own kit: ask the city's kind for the part instead (C102, C103)`);
  return { kinds: kinds.length, ids: ids.size, findings, said, errors: Fails ? said : [], warnings: Fails ? [] : said };
}
