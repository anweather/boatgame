// The health of the modules in numbers the text alone gives (#1789): each module's lines and files, whom it uses and who uses it, the single objects (.Instance, .Mine) and the changing statics of others it reaches, pair by pair; the score made of them; and what a change may not raise.
import { blanked, once } from './csharp.mjs';
import { isLong, membersOf } from './inside.mjs';
import { boat, membersIn, moduleOf, strictUse, typesIn, withoutEnumBodies } from './modules.mjs';

export const singles = ['Instance', 'Mine'];
export const watchers = new Set(['measure', 'editor', 'tests']);
export const isGame = (path) => path.startsWith(boat + 'Scripts/') && /\.(cs|shader|hlsl|compute)$/.test(path) && !/\/(Tests|Editor)\//.test(path);

export const factsOf = once((text) => {
  const code = withoutEnumBodies(blanked(text)), own = typesIn(text, true), saidAsMember = membersIn(code), { members } = membersOf(text), names = new Map(), reaches = new Map();
  for (const m of code.matchAll(/(?<![\w.@])[A-Z]\w*/g)) {
    if (own.has(m[0]) || (saidAsMember.has(m[0]) && !strictUse(code, m.index, m[0]))) continue;
    names.set(m[0], (names.get(m[0]) ?? 0) + 1);
    const next = /^\s*\.\s*([A-Za-z_]\w*)/.exec(code.slice(m.index + m[0].length, m.index + m[0].length + 80));
    if (next) { const k = `${m[0]}.${next[1]}`; reaches.set(k, (reaches.get(k) ?? 0) + 1); }
  }
  return { lines: text.split('\n').length - (text.endsWith('\n') ? 1 : 0), defines: [...typesIn(text)], statics: members.filter((m) => m.changes).map((m) => `${m.type}.${m.name}`), long: members.filter(isLong).length, open: members.filter((m) => m.open).map((m) => `${m.type}.${m.name}`), names, reaches };
});

const linesOnly = once((text) => ({ lines: text.split('\n').length - (text.endsWith('\n') ? 1 : 0), defines: [], statics: [], open: [], long: 0, names: new Map(), reaches: new Map() }));

export function healthOf(facts, map) {
  const modules = new Map(), homes = new Map(), changing = new Set(), pairs = new Map();
  const of = (m) => { if (!modules.has(m)) modules.set(m, { files: 0, lines: 0, statics: 0, long: 0, uses: new Set(), usedBy: new Set(), reachesOut: 0, reachedIn: 0 }); return modules.get(m); };
  const mine = [...facts].map(([path, f]) => ({ path, f, module: moduleOf(path, map) })).filter((x) => x.module && !watchers.has(x.module));
  for (const { f, module } of mine) {
    const m = of(module);
    m.files++; m.lines += f.lines; m.statics += f.statics.length; m.long += f.long;
    for (const s of f.open) if (!asked.has(s.split('.')[0])) changing.add(s);
    for (const n of f.defines) homes.set(n, homes.has(n) && homes.get(n) !== module ? null : module);
  }
  for (const { path, f, module } of mine) {
    for (const n of f.names.keys()) { const to = homes.get(n); if (to && to !== module) { of(module).uses.add(to); of(to).usedBy.add(module); } }
    for (const [k, n] of f.reaches) {
      const [type, name] = k.split('.'), to = homes.get(type);
      if (!to || to === module) continue;
      const kind = singles.includes(name) ? 'single' : changing.has(k) ? 'state' : null;
      if (!kind) continue;
      const key = `${module}>${to}`;
      if (!pairs.has(key)) pairs.set(key, { from: module, to, single: 0, state: 0, at: [] });
      const p = pairs.get(key);
      p[kind] += n; p.at.push({ path, kind, what: k, n });
      of(module).reachesOut += n; of(to).reachedIn += n;
    }
  }
  return { modules, pairs };
}

const asked = new Set(['Settings']);
const table = boat + 'Scripts/World/CommandLine.cs';

export const factsIn = (files) => new Map([...files].filter(([p]) => isGame(p) && p !== table).map(([p, t]) => [p, p.endsWith('.cs') ? factsOf(t) : linesOnly(t)]));

export const KnownFile = 'tools/work/health-known.txt';
export const ScoresFile = 'tools/work/health-scores.txt';
export const BaseShare = 0.5;
export const BaseRoom = 0.01;
export const ScoreRoom = 0.2;
export const Good = 7;
export const Poor = 5;

const doublings = (n, of) => Math.log2(1 + n / of);
export const costsOf = (m) => ({
  uses: m.uses.size / 8,
  'reached in': 0.5 * doublings(m.reachedIn, 10),
  'reaches out': 0.2 * doublings(m.reachesOut, 10),
  statics: 0.5 * doublings(m.statics, 10),
  'long methods': 0.3 * (1000 * m.long) / Math.max(m.lines, 2000),
  weight: 0.4 * doublings(m.lines * m.usedBy.size, 50000),
});
export const scoreOf = (m) => Math.round(10 * Math.min(10, Math.max(1, 10 - Object.values(costsOf(m)).reduce((a, b) => a + b, 0)))) / 10;

export const isBase = (m, count) => count > 5 && m.usedBy.size > count * BaseShare;

export function kept(text) {
  const modules = new Map(), pairs = new Map();
  for (const raw of text.split(/\r?\n/)) {
    const l = raw.trim();
    if (!l || l.startsWith('#')) continue;
    const words = l.split(/\s+/), numbers = words.slice(2).map(Number);
    if (words[0] === 'module' && numbers.length >= 3 && !numbers.slice(0, 3).some(Number.isNaN)) modules.set(words[1], { score: numbers[0], files: numbers[1], lines: numbers[2], uses: new Set(words.slice(5)) });
    else if (words[0] === 'pair' && numbers.length === 2 && !numbers.some(Number.isNaN)) pairs.set(words[1], { single: numbers[0], state: numbers[1] });
    else throw new Error(`${KnownFile}: not a line of it: ${l}`);
  }
  return { modules, pairs };
}

const sumOf = (pairs, side, name) => { let n = 0; for (const [k, p] of pairs) if (k.split('>')[side] === name) n += p.single + p.state; return n; };
const worst = (at, touched) => [...at].sort((a, b) => touched.has(b.path) - touched.has(a.path) || b.n - a.n).slice(0, 2).map((a) => `${a.what} ${a.n > 1 ? `${a.n} times ` : ''}in ${a.path.split('/').pop()}`).join(', ');

export function healthFindings({ modules, pairs }, known, begins = () => ({ guide: true, face: true, tests: true }), touched = new Set()) {
  const errors = [], better = [];
  const fail = (rule, module, said) => errors.push({ rule, module, said: `health: ${said}` });
  for (const [name, m] of modules) {
    const was = known.modules.get(name), score = scoreOf(m);
    if (!was) {
      const { guide, face, tests } = begins(name, m.usedBy.size), lacks = [!guide && 'a CLAUDE.md', !face && 'a face (an interface, or a type named ...Face or ...Faces)', !tests && `a test in core/Tests.${name[0].toUpperCase()}${name.slice(1)}/`].filter(Boolean);
      if (lacks.length) fail('begins', name, `the new module ${name} begins without ${lacks.join(' and without ')}: add it in this change`);
      if (score < Good) fail('begins', name, `the new module ${name} begins at ${score.toFixed(1)}, under ${Good}: most is lost by ${dearest(m)}; hand it what it needs through a face, or split it`);
      continue;
    }
    for (const to of [...m.uses].filter((u) => !was.uses.has(u) && known.modules.has(u) && !isBase(modules.get(u), modules.size))) fail('uses', name, `${name} now uses ${to}, which it did not: hand it what it needs through a face of a module it uses already (node tools/work/modules.mjs --reaches ${name} ${to}), or the curator takes it in (node tools/work/health.mjs --accept)`);
    if (isBase(m, modules.size)) {
      const most = Math.floor(was.lines * (1 + BaseRoom));
      if (m.lines > most) fail('base', name, `${name}, which ${m.usedBy.size} modules stand on, grew to ${m.lines} lines from ${was.lines} (at most ${most}): put the new rule in the module that asks for it, not in the base`);
      else if (m.lines < was.lines) better.push(`${name} lines ${m.lines}, ${was.lines} held`);
    }
    if (score < was.score - ScoreRoom - 1e-9) fail('score', name, `${name}'s score fell to ${score.toFixed(1)} from ${was.score.toFixed(1)}: most is lost by ${dearest(m)}; take that back in this change`);
    else if (score > was.score) better.push(`${name} score ${score.toFixed(1)}, ${was.score.toFixed(1)} held`);
  }
  for (const [key, p] of pairs) {
    const was = known.pairs.get(key) ?? { single: 0, state: 0 }, { from, to } = p;
    if (p.single <= was.single && p.state <= was.state) { if (p.single + p.state < was.single + was.state) better.push(`${key} ${p.single}+${p.state}, ${was.single}+${was.state} held`); continue; }
    if (sumOf(pairs, 1, to) <= sumOf(known.pairs, 1, to) || sumOf(pairs, 0, from) <= sumOf(known.pairs, 0, from)) continue;
    const kinds = [p.single > was.single && 'single', p.state > was.state && 'state'].filter(Boolean);
    fail('pair', from, `${from} reaches into ${to} by ${kinds.map((k) => `${k === 'single' ? '.Instance' : 'a changing static'} ${p[k]} times, ${was[k]} held`).join(' and by ')} (${worst(p.at.filter((a) => kinds.includes(a.kind)), touched)}): take it as an argument, or ask through ${to}'s face`);
  }
  return { errors, better };
}

export const dearest = (m) => { const [[what, cost]] = Object.entries(costsOf(m)).sort((a, b) => b[1] - a[1]); return `${what} (${cost.toFixed(1)})`; };

export function keptOf(now, known = null) {
  const modules = new Map(), pairs = new Map([...now.pairs].map(([k, p]) => [k, { single: p.single, state: p.state }]));
  for (const [name, m] of now.modules) {
    const was = known?.modules.get(name), base = isBase(m, now.modules.size), score = scoreOf(m);
    modules.set(name, { score: was ? Math.max(score, was.score) : score, files: m.files, lines: base && was ? Math.min(m.lines, was.lines) : m.lines, uses: m.uses });
  }
  return { modules, pairs };
}

export function beginsIn(paths, texts, map) {
  const lower = paths.filter((p) => p.startsWith('core/Tests.')).map((p) => p.toLowerCase());
  return (name, usedBy = 0) => {
    const mine = [...texts].filter(([p]) => isGame(p) && p.endsWith('.cs') && moduleOf(p, map) === name), folders = new Set(mine.map(([p]) => p.split('/').slice(0, 5).join('/')));
    return {
      guide: paths.some((p) => p.endsWith('/CLAUDE.md') && [...folders].some((f) => p.startsWith(f + '/'))),
      face: usedBy === 0 || mine.some(([, t]) => /\binterface\s+I[A-Z]|\b(?:class|struct)\s+\w+Faces?\b/.test(blanked(t))),
      tests: lower.some((p) => p.startsWith(`core/tests.${name}/`) && p.endsWith('tests.cs')),
    };
  };
}

export const knownText = ({ modules, pairs }) => `# The health of the modules (#1789, tools/work/rules/health.mjs), what a change may not make worse. Written by node tools/work/health.mjs --write
# after a merge (tools/work/merge.mjs does it), never raising the score's or the base's line; --accept is the curator's, and takes today's numbers.
#   module <name> <score> <files> <lines> <the modules it uses>
#   pair <from>><to> <.Instance and .Mine of the other's objects> <changing statics of the other's>
${[...modules].sort(([a], [b]) => a.localeCompare(b)).map(([n, m]) => `module ${n} ${m.score.toFixed(1)} ${m.files} ${m.lines}${[...m.uses].sort().map((u) => ' ' + u).join('')}`).join('\n')}
${[...pairs].filter(([, p]) => p.single + p.state > 0).sort(([a], [b]) => a.localeCompare(b)).map(([k, p]) => `pair ${k} ${p.single} ${p.state}`).join('\n')}
`;

export function readScores(text) {
  const rows = [], at = new Map();
  for (const l of text.split(/\r?\n/)) {
    if (!l.trim() || l.startsWith('#')) continue;
    const m = /^(\d{4}-\d\d-\d\d) (.*?): (.*)$/.exec(l);
    if (!m) throw new Error(`${ScoresFile}: not a line of it: ${l}`);
    for (const w of m[3].split(/,\s*/)) { const s = /^(\S+) ([\d.]+|gone)$/.exec(w); if (s) { if (s[2] === 'gone') at.delete(s[1]); else at.set(s[1], Number(s[2])); } }
    rows.push({ day: m[1], name: m[2], scores: new Map(at) });
  }
  return rows;
}

export function scoreLine(day, name, scores, before) {
  const moved = [...scores].filter(([m, s]) => before?.get(m) !== s).map(([m, s]) => `${m} ${s.toFixed(1)}`), gone = [...(before?.keys() ?? [])].filter((m) => !scores.has(m)).map((m) => `${m} gone`);
  return `${day} ${name.replace(/[:\s]+/g, ' ').trim()}: ${[...moved, ...gone].join(', ') || 'no score moved'}`;
}

const days = (a, b) => (Date.parse(b) - Date.parse(a)) / 86400000;
export function overdue(rows, scores, today, month = 30) {
  const found = [];
  for (const [name, score] of scores) {
    if (score >= Poor) continue;
    const then = rows.filter((r) => days(r.day, today) >= month).at(-1)?.scores.get(name);
    if (then !== undefined && then < Poor && score <= then) found.push(`${name} ${score.toFixed(1)}, ${then.toFixed(1)} a month ago`);
  }
  return found;
}

export const scoresOf = ({ modules }) => new Map([...modules].sort(([a], [b]) => a.localeCompare(b)).map(([n, m]) => [n, scoreOf(m)]));
