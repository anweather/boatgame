// What the slow mode of health makes of its findings (#1789, tools/work/health-slow.mjs): files that change together though nothing joins them, shader numbers of one module read in another, dead switches; how much each finding matters; and the counts by kind, which may not rise.
import { moduleOf } from './modules.mjs';
import { readList } from './switches.mjs';

export const kinds = [
  ['together', 'files of different modules that change together, though neither names the other', false],
  ['circles', 'circles of types inside a module', false],
  ['jobs', 'classes that do several jobs (no field shared between their groups of methods)', true],
  ['hard', 'methods hard to follow, by how often their file changes', false],
  ['copies', 'code copied', false],
  ['garbage', 'made afresh every frame, for the garbage collector', true],
  ['litter', 'thrown away at least once a second while the game is played, by a rule of thumb', true],
  ['lookups', 'looked up or set every frame, though it need not be', true],
  ['shaders', 'numbers one module writes and the shaders of another read', false],
  ['switches', 'switches of experiments that are over', false],
  ['silent', 'tests that assert nothing', true],
];

export function changesIn(commits, most = 25) {
  const times = new Map(), pairs = new Map();
  for (const files of commits) {
    for (const f of files) times.set(f, (times.get(f) ?? 0) + 1);
    if (files.length > most) continue;
    const sorted = [...new Set(files)].sort();
    for (let i = 0; i < sorted.length; i++) for (let j = i + 1; j < sorted.length; j++) { const k = `${sorted[i]}\n${sorted[j]}`; pairs.set(k, (pairs.get(k) ?? 0) + 1); }
  }
  return { times, pairs };
}

const nameOf = (path) => path.split('/').pop().replace(/\.\w+$/, '');

export function togetherOf({ times, pairs }, texts, map, { least = 5, share = 0.3 } = {}) {
  const found = [];
  for (const [k, n] of pairs) {
    if (n < least) continue;
    const [a, b] = k.split('\n'), from = moduleOf(a, map), to = moduleOf(b, map);
    if (!from || !to || from === to || !texts.has(a) || !texts.has(b)) continue;
    const part = n / Math.max(times.get(a), times.get(b));
    if (part < share || new RegExp(`\\b${nameOf(b)}\\b`).test(texts.get(a)) || new RegExp(`\\b${nameOf(a)}\\b`).test(texts.get(b))) continue;
    found.push({ kind: 'together', path: a, line: 1, weight: Math.min(1, n / 10) * (0.6 + part / 2), said: `changed in ${n} commits with ${b.split('/').slice(-2).join('/')} of ${to} (${Math.round(100 * part)}% of the busier one's), and neither names the other: a rule they share is written twice, or lives in neither` });
  }
  return found;
}

export function shadersOf(refs) {
  const by = new Map();
  for (const r of refs) {
    if (r.kind !== 'global' || r.from === r.to || !r.from || !r.to) continue;
    const k = `${r.to}>${r.from}`;
    if (!by.has(k)) by.set(k, { from: r.to, to: r.from, names: new Map() });
    if (!by.get(k).names.has(r.target)) by.get(k).names.set(r.target, r);
  }
  return [...by.values()].map(({ from, to, names }) => { const first = [...names.values()][0], list = [...names.keys()].sort(); return { kind: 'shaders', path: first.path, line: first.line, count: names.size, weight: 0.5 * Math.min(1, names.size / 20), said: `the shaders of ${to} read ${names.size} number${names.size > 1 ? 's' : ''} ${from} writes in C# (${list.slice(0, 4).join(', ')}${list.length > 4 ? ', ...' : ''}): nothing but the name joins them` }; });
}

export function deadSwitches(text, path, stateOf) {
  return readList(text).filter((r) => r.issue && stateOf.get(Number(/\d+/.exec(r.issue)?.[0])) === 'closed').map((r) => ({ kind: 'switches', path, line: r.line, weight: /^off/.test(r.byDefault) ? 0.45 : 0.35, said: `${r.name}'s experiment ${r.issue} is closed and the switch is still here (${r.byDefault.split(/[:;]/)[0].slice(0, 40)}): take the way not chosen out` }));
}

const plural = (n, what) => `${n} ${what}${n === 1 ? '' : 's'}`;
export function fromCompiler(answer, times, relative) {
  const found = [], add = (kind, f, weight, said) => found.push({ kind, path: relative(f.path), line: f.line, weight, said });
  for (const c of answer.circles) add('circles', c, 0.9 * Math.min(1, 0.3 + c.size / 150), `${c.size} types of ${c.module} go round in a circle (${c.types.join(', ')}${c.size > c.types.length ? ', ...' : ''}); the thinnest of its threads, where to begin, is ${c.from} naming ${c.to}, ${plural(c.uses, 'time')}`);
  for (const j of answer.jobs) add('jobs', j, 0.7 * Math.min(1, j.smaller / 8), `${j.name} does ${j.jobs.length} jobs that share no field: ${j.jobs.join('; ')}`);
  for (const h of answer.hard) { const n = times.get(relative(h.path)) ?? 0; add('hard', h, 0.9 * Math.min(1, (h.hard * n) / 2000), `${h.name} is ${h.hard} hard to follow (a branch counts one and one more for each it is inside) over ${h.lines} lines, and its file changed ${plural(n, 'time')} in a month`); }
  for (const c of answer.copies) add('copies', c, Math.min(1, (c.words / 400) * (c.across ? 1.3 : 1)) * 0.8, `${c.lines} lines the same as ${relative(c.other).split('/').slice(-2).join('/')}:${c.otherLine}${c.across ? ', in another module' : ''}`);
  for (const l of answer.litter ?? []) add('litter', l, 0.7 * Math.min(1, (l.often * l.bytes) / 60000), `${l.what}, ${l.bytes} bytes some ${l.often} times a second (${l.way}${l.from.length > 1 ? `, and from ${l.from.length - 1} more` : ''})`);
  const main = answer.frames.filter((f) => f.what === 'Camera.main');
  for (const f of answer.frames) if (f.what !== 'Camera.main') add(f.kind === 'garbage' ? 'garbage' : 'lookups', f, 0.8 - 0.1 * f.deep, `${f.what} every frame (${f.way})`);
  if (main.length) { const f = main.sort((a, b) => (a.path < b.path ? -1 : 1))[0]; found.push({ kind: 'lookups', path: relative(f.path), line: f.line, weight: 0.3, said: `Camera.main is asked for every frame in ${plural(main.length, 'component')}, this one the first: Unity keeps the answer now, so it is cheap, but each finds the camera by itself where one could hand it on` }); }
  for (const t of answer.silent) add('silent', t, 0.6, `${t.name} asserts nothing, so it passes whatever the code does (unless something it calls throws)`);
  return found;
}

export const countsIn = (found) => new Map(kinds.map(([k]) => [k, found.filter((f) => f.kind === k).reduce((n, f) => n + (f.count ?? 1), 0)]));

export function topTen(found, each = 2) {
  const taken = new Map(), seen = new Set(), top = [];
  for (const f of [...found].sort((a, b) => b.weight - a.weight || (a.path < b.path ? -1 : 1) || a.line - b.line)) {
    if ((taken.get(f.kind) ?? 0) >= each || seen.has(f.path)) continue;
    seen.add(f.path);
    taken.set(f.kind, (taken.get(f.kind) ?? 0) + 1);
    if (top.push(f) === 10) break;
  }
  return top;
}

export function readCounts(text) {
  return new Map(text.split(/\r?\n/).filter((l) => l.trim() && !l.startsWith('#')).map((l) => { const [k, n] = l.trim().split(/\s+/); return [k, Number(n)]; }));
}

export const countsText = (counts) => `# What the slow mode of health counts over the whole game (#1789, node tools/work/health.mjs --slow), a kind a line. None may rise; --slow --write lowers them,\n# --slow --accept is the curator's. A circle, a hard method, a copy, a shader number and what the history or GitHub's issues decide are said, not held.\n${kinds.filter(([, , holds]) => holds).map(([k]) => `${k} ${counts.get(k)}`).join('\n')}\n`;

export function risen(counts, known) {
  return kinds.filter(([k, , holds]) => holds && counts.get(k) > (known.get(k) ?? 0)).map(([k, title]) => `health: ${title}: ${counts.get(k)}, over the ${known.get(k) ?? 0} held; node tools/work/health.mjs --slow ${k} lists them`);
}
