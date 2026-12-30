// The shaders' forms the game has recorded (unity/docs/first-met.md): the lists read, which forms a scene's shaders can ask for that are in none of them, which listed ones the shaders no longer have, and what a run's log says of its stops and its start.
import { createHash } from 'node:crypto';

export const keptFolder = 'unity/Assets/StreamingAssets/FirstMet';
export const recordedChapters = ['home', 'walk', 'weather', 'city', 'cities', 'places'];
export const newSwitches = ['-land-first', '-paved-streets', '-squares-lived-in', '-chalk-houses', '-city-houses-whole', '-high-clouds', '-clear-evening', '-life-first'];
export const sceneCities = ['stilt:26', 'bone:26', 'grid:8', 'caps:12'];
export const kinds = { Windows: 'WindowsPlayer-Direct3D11', Mac: 'OSXPlayer-Metal' };

const passOf = (said) => said.toUpperCase().replace(/^<UNNAMED PASS (\d+)>$/, (_, n) => `PASS ${Number(n) + 1}`);
const keyOf = (shader, pass, keywords) => `${shader} | ${pass.toUpperCase()} | ${[...new Set(keywords)].sort().join(' ') || '-'}`;

export function readForms(text) {
  const forms = [];
  for (const line of text.split(/\r?\n/)) {
    if (!line || line.startsWith('#')) continue;
    const [shader, pass, keywords, how] = line.split(' | ');
    if (how === undefined) throw new Error(`not a form: ${line}`);
    const on = keywords === '-' ? [] : keywords.split(' ');
    forms.push({ shader, pass: passOf(pass), on, kept: how.trim() === 'kept', key: keyOf(shader, passOf(pass), on) });
  }
  return forms;
}

export const nameOf = (text) => /^\s*Shader\s+"([^"]+)"/m.exec(text)?.[1] ?? null;

export function askedBy(start, { text, byGuid, shaderNames }) {
  const seen = new Set(), shaders = new Set(), open = [...start];
  while (open.length) {
    const file = open.pop();
    if (seen.has(file)) continue;
    seen.add(file);
    if (file.endsWith('.shader')) { shaders.add(file); continue; }
    if (!/\.(unity|prefab|mat|asset)$/.test(file)) continue;
    for (const m of text(file).matchAll(/guid: ([0-9a-f]{32})/g)) if (byGuid.has(m[1])) open.push(byGuid.get(m[1]));
  }
  for (const f of shaderNames) shaders.add(f);
  return [...shaders].sort();
}

export const neverDrawn = new Set(['META', 'GBUFFER', 'UNIVERSAL2D', 'SCENESELECTIONPASS', 'PICKING']);

export function compared(shader, variants, forms, words = new Set(variants.flatMap((v) => v.declared))) {
  const mine = forms.filter((f) => f.shader === shader), passes = new Map();
  for (const v of variants) {
    const pass = v.pass.toUpperCase();
    if (neverDrawn.has(pass)) continue;
    if (!passes.has(pass)) passes.set(pass, { declared: new Set(), asked: new Map(), whole: true });
    const p = passes.get(pass);
    v.declared.forEach((w) => p.declared.add(w));
    p.whole &&= v.whole;
    p.asked.set(keyOf(shader, pass, v.on), v.on);
  }
  const sure = (f) => passes.size > 0 && !/^PASS \d+$/.test(f.pass);
  const lacking = [], stale = mine.filter((f) => (sure(f) && !passes.has(f.pass)) || f.on.some((w) => !words.has(w)));
  for (const [pass, p] of passes) {
    const here = mine.filter((f) => f.pass === pass), kept = here.filter((f) => f.kept), known = new Set(kept.map((f) => f.key)), on = new Set(kept.flatMap((f) => f.on));
    const heard = here.filter((f) => !f.kept).length;
    if (!kept.length) { lacking.push({ pass, never: true, heard, asked: p.asked.size, whole: p.whole, words: [], forms: [...p.asked.keys()] }); continue; }
    const words = [...new Set([...p.asked.values()].flat())].filter((w) => !on.has(w)).sort(), missing = [...p.asked.keys()].filter((k) => !known.has(k)).sort();
    if (missing.length || heard) lacking.push({ pass, never: false, heard, asked: p.asked.size, whole: p.whole, words, forms: missing });
  }
  return { shader, met: mine.length > 0, lacking, stale };
}

export function told(c, whole = false) {
  const lines = [];
  if (!c.met) lines.push(`${c.shader}: in no list (${c.lacking.reduce((n, l) => n + l.forms.length, 0)} forms can be asked for)`);
  else for (const l of c.lacking) {
    const how = l.whole ? '' : ', tried in pairs of keywords';
    lines.push(`${c.shader}, ${l.pass}: ${l.never ? 'recorded in no form' : `${l.forms.length} of ${l.asked} forms not recorded${how}`}${l.words.length ? `; never on: ${l.words.join(' ')}` : ''}${l.heard ? `; ${l.heard} drawn in the recording but not kept by Unity` : ''}`);
  }
  if (c.met && whole) for (const l of c.lacking) lines.push(...l.forms.map((f) => `    ${f}`));
  for (const s of c.stale) lines.push(`${c.shader}: listed but the shader has it no more, record again: ${s.key}`);
  return lines;
}

export function stopsIn(log) {
  const stops = [...log.matchAll(/^STOP (\d+) ms, (\d+) s after the start, (.*)$/gm)].map((m) => ({ ms: Number(m[1]), at: Number(m[2]), did: m[3] }));
  return { stops, count: stops.length, all: stops.reduce((n, s) => n + s.ms, 0), longest: Math.max(0, ...stops.map((s) => s.ms)) };
}

export function saidWhen(said) {
  return [...said.matchAll(/^([\d.]+) s, [^:]*?: (.*)$/gm)].map((m) => ({ at: Number(m[1]), words: m[2] }));
}

export function visitIn(log, { marks = /^(?:PASSAGE|CITY VISIT SAIL IN|CITY SAIL IN) (.*)$/, said = [] } = {}) {
  const stops = [];
  let moves = null, mark = '';
  for (const line of log.split(/\r?\n/)) {
    if (moves === null && startIn(line) !== null) moves = startIn(line);
    const at = marks.exec(line);
    if (at) mark = at[1];
    const m = /^STOP (\d+) ms, (\d+) s after the start, at \(([^)]*)\).*?\{([^}]*)\}; (.*)$/.exec(line);
    if (!m) continue;
    const when = Number(m[2]), told = said.filter((s) => s.at <= when).at(-1)?.words;
    stops.push({ ms: Number(m[1]), at: when, where: m[3], render: Number(/render:([\d.]+)/.exec(m[4])?.[1] ?? 0), did: m[4], fresh: m[5], during: said.length ? told ?? 'before it began' : mark || 'before it began', one: moves !== null });
  }
  return { moves, stops };
}

export const startIn = (log) => { const m = /START one can move ([\d.]+) s after the click/.exec(log); return m ? Number(m[1]) : null; };

export const metaFor = (file) => `fileFormatVersion: 2\nguid: ${createHash('md5').update(file).digest('hex')}\n${/\.[a-z]+$/.test(file) ? '' : 'folderAsset: yes\n'}${file.endsWith('.txt') ? 'TextScriptImporter' : 'DefaultImporter'}:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`;
