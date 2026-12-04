// A substance defined outside the material library (M01; docs/design/studies/materials/, section 2, "The lint rule"; the user, 2026-12-03: "change the look of wood in the world ... in one place"): in game code (unity/Assets/Boat/Scripts/ and Editor/, not a Tests/ folder) outside the library (Scripts/Materials/), the kit's shader found by name (Shader.Find("Boat/Kit")), a material made from the kit's, Lit or a kit look's, a colour written to a material (its _BaseColor, its .color, a scene part's Mat(..., Kit() or Lit(), new Color(...))) and a static readonly Color named for a substance (Bark, Straw, Stone, Bone, Skin, Flame ...). The effects that are no substance (the sea, the sky, the air and the fog, the far view, the chart) are NoSubstance's folders. Each is a warning while it is listed in tools/work/materials-known.txt, a file and its count, which may only fall (a new file or a grown count is an error; --materials-known writes it, the curator's); the study's rounds take them out, and round 6 makes every one an error.
import { blanked } from './csharp.mjs';

export const Library = 'unity/Assets/Boat/Scripts/Materials/';
export const KnownFile = 'tools/work/materials-known.txt';
const boat = 'unity/Assets/Boat/';
export const NoSubstance = ['Scripts/Sea/', 'Scripts/Sky/', 'Scripts/Air/', 'Scripts/Far/', 'Scripts/Chart/', 'Scripts/Play/ChartSheet.cs'];
const substanceName = /(Bark|Wood|Plank|Timber|Log|Straw|Thatch|Reed|Rope|Cloth|Sail|Stone|Rock|Flint|Chalk|Bone|Shell|Earth|Sand|Mud|Resin|Tar|Leaf|Leaves|Frond|Skin|Flame|Fire|Ember)/;

const rules = [
  { what: 'the kit\'s shader found by name', re: /\bShader\s*\.\s*Find\s*\(\s*"Boat\/Kit"\s*\)/g },
  { what: 'a material made from the kit\'s, Lit or a kit look\'s', re: /\bnew\s+Material\s*\(([^;{]*)/g, when: (m) => /Kit\(\)|Lit\(\)|"Boat\/Kit"|\/Lit"|BuildingKit|KitLook|\.looks\s*\[|\bpainted\b/.test(m[1]) },
  { what: 'a colour written to a material\'s _BaseColor', re: /\bSetColor\s*\(\s*"_BaseColor"/g },
  { what: 'a colour written to a material\'s .color', re: /\b(?:\w*[Mm]aterials?\w*(?:\[[^\]]*\])?|mat|m)\s*\.\s*color\s*=(?!=)/g },
  { what: 'a colour given to a new material', re: /\bnew\s+Material\s*\([^;{]*\)\s*\{[^}]*\bcolor\s*=(?!=)/g },
  { what: 'a scene part\'s colour on a kit or Lit material', re: /\bMat\s*\(\s*"[^"\n]*"\s*,\s*(?:Kit|Lit)\s*\(\s*\)\s*,\s*new\s+Color\s*\(/g },
  { what: 'a colour named for a substance', re: /\bstatic\s+readonly\s+Color\s+([^;]*);/g, names: true },
];

export const inScope = (path) => path.endsWith('.cs') && path.startsWith(boat) && (path.startsWith(boat + 'Scripts/') || path.startsWith(boat + 'Editor/'))
  && !path.startsWith(Library) && !/\/Tests\//.test(path) && !NoSubstance.some((f) => path.startsWith(boat + f));

export function materialFindings(files) {
  const findings = [];
  const lineOf = (text, at) => text.slice(0, at).split('\n').length;
  for (const [path, text] of files) {
    if (!inScope(path)) continue;
    const code = blanked(text);
    for (const rule of rules) {
      for (const m of text.matchAll(rule.re)) {
        if (code[m.index] === ' ' || code[m.index] !== text[m.index]) continue;
        if (rule.when && !rule.when(m)) continue;
        if (rule.names) {
          for (const d of blanked(m[1]).split(',')) {
            const name = /^\s*(\w+)/.exec(d)?.[1];
            if (name && substanceName.test(name)) findings.push({ path, line: lineOf(text, m.index), what: `${rule.what} (${name})` });
          }
          continue;
        }
        findings.push({ path, line: lineOf(text, m.index), what: rule.what });
      }
    }
  }
  findings.sort((a, b) => a.path.localeCompare(b.path) || a.line - b.line);
  return findings;
}

export function readKnown(text) {
  const known = new Map();
  for (const row of text.split('\n')) {
    const m = /^([^#\s]\S*)\s+(\d+)\s*$/.exec(row);
    if (m) known.set(m[1], Number(m[2]));
  }
  return known;
}

export function materialRule(files, knownText = '') {
  const findings = materialFindings(files);
  const uses = new Map();
  for (const f of findings) uses.set(f.path, (uses.get(f.path) ?? 0) + 1);
  const known = readKnown(knownText);
  const errors = [], warnings = [], fewer = [];
  for (const [path, n] of uses) {
    const kept = known.get(path.slice(boat.length));
    if (kept == null) errors.push(...findings.filter((f) => f.path === path).map((f) => `${f.path}:${f.line}: material: ${f.what} outside the material library (${Library}): ask the library for the substance's swatch (KitPalette.SwatchOf, Swatches.Of; M01), or ask the curator (${KnownFile})`));
    else if (n > kept) errors.push(`${path}: material: ${n} substances defined outside the library, ${kept} listed in ${KnownFile}: no new one (M01)`);
    else {
      warnings.push(`${path}: ${n} substance(s) defined outside the material library`);
      if (n < kept) fewer.push(`${path.slice(boat.length)} ${n} (${kept} listed)`);
    }
  }
  for (const [path, kept] of known) if (!uses.has(boat + path)) fewer.push(`${path} 0 (${kept} listed)`);
  return { findings, uses, errors, warnings, fewer, known: known.size };
}

export function knownText(uses) {
  const rows = [...uses].map(([p, n]) => `${p.slice(boat.length)} ${n}`).sort();
  return [
    '# A substance defined outside the material library (M01, tools/work/rules/materials.mjs): a file and how many times it finds the kit\'s shader by name,',
    '# makes a material from the kit\'s or Lit, writes a colour to a material or names a static colour for a substance, outside Scripts/Materials/. The lint',
    '# warns on these and fails a file not listed or a count grown; one that falls is a note. The study docs/design/studies/materials/ takes them out round',
    '# by round. Written by the lint\'s --materials-known.',
    ...rows,
  ].join('\n') + '\n';
}
