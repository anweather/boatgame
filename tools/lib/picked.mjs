// The picked set (T97): which of the core's test classes a change can move, from the module map (tools/work/modules.txt), the test map beside it (tools/work/test-modules.txt) and the references between the files the core compiles; and the test map's check.
import { blanked } from '../work/rules/csharp.mjs';
import { boat, moduleOf, typesIn, membersIn, strictUse, withoutEnumBodies } from '../work/rules/modules.mjs';

const testAttribute = /[\[,]\s*(?:NUnit\.Framework\.)?(?:Test|TestCase|TestCaseSource|Theory|TestFixture|TestFixtureSource)\s*[\](,]/;

export function readTestMap(text, modules) {
  const classes = new Map(), none = new Set(), paths = [], problems = [];
  const kinds = new Set(['nothing', 'everything', 'own']);
  text.split(/\r?\n/).forEach((raw, i) => {
    const l = raw.trim();
    if (!l || l.startsWith('#')) return;
    const [head, ...rest] = l.split(/\s+/);
    const at = `tools/work/test-modules.txt:${i + 1}`;
    if (head === 'none') {
      for (const m of rest) {
        if (modules && !modules.has(m)) problems.push(`${at}: no such module ${m}`);
        none.add(m);
      }
    } else if (head === 'path') {
      if (rest.length !== 2 || !kinds.has(rest[1])) problems.push(`${at}: a path row is "path <path> nothing|everything|own"`);
      else paths.push({ at: rest[0], what: rest[1] });
    } else {
      if (rest.length === 0) problems.push(`${at}: ${head} is in no module`);
      if (classes.has(head)) problems.push(`${at}: ${head} named twice`);
      for (const m of rest) if (modules && !modules.has(m)) problems.push(`${at}: ${head}: no such module ${m}`);
      classes.set(head, rest);
    }
  });
  return { classes, none, paths, problems };
}

const pathPattern = (at) => new RegExp('^' + at.split(/(\*\*|\*)/).map((p) => (p === '**' ? '.*' : p === '*' ? '[^/]*' : p.replace(/[.+?^${}()|[\]\\]/g, '\\$&'))).join('') + (at.endsWith('/') ? '' : '$'));

export function pathRow(file, paths) {
  let best = null;
  for (const r of paths) {
    r.re ??= pathPattern(r.at);
    if (r.re.test(file) && (!best || r.at.length > best.at.length)) best = r;
  }
  return best ? best.what : null;
}

const normal = (p) => {
  const out = [];
  for (const part of p.split('/')) {
    if (part === '..') out.pop();
    else if (part !== '.' && part !== '') out.push(part);
  }
  return out.join('/');
};

export function compiled(csprojPath, text, tracked, game = boat + 'Scripts/') {
  const dir = csprojPath.split('/').slice(0, -1).join('/');
  const out = new Set();
  for (const own of tracked) if (own.startsWith(dir + '/') && own.endsWith('.cs') && !/\/(bin|obj)\//.test(own.slice(dir.length))) out.add(own);
  for (const m of text.matchAll(/<Compile\s+Include="([^"]+)"/g)) {
    const at = m[1].replace(/\\/g, '/').replace('$(Game)', '/' + game);
    const full = normal(at.startsWith('/') ? at : dir + '/' + at);
    const re = pathPattern(full);
    for (const f of tracked) if (re.test(f)) out.add(f);
  }
  return [...out].sort();
}

export function projectRefs(csprojPath, text) {
  const dir = csprojPath.split('/').slice(0, -1).join('/');
  return [...text.matchAll(/<ProjectReference\s+Include="([^"]+)"/g)].map((m) => normal(dir + '/' + m[1].replace(/\\/g, '/')));
}

function topLevel(code) {
  const found = [];
  let depth = 0;
  const re = /[{}]|\b(?:class|struct|interface|enum|record)\s+([A-Za-z_]\w*)/g;
  let open = null;
  for (let m; (m = re.exec(code));) {
    if (m[0] === '{') { depth++; if (open && depth === 1) { open.start = m.index; } continue; }
    if (m[0] === '}') { depth = Math.max(0, depth - 1); if (open && depth === 0 && open.start != null) { open.end = m.index; found.push(open); open = null; } continue; }
    if (depth === 0) { if (open && open.start == null) continue; open = { name: m[1], at: m.index, start: null, end: null }; }
  }
  return found;
}

export function testClassesIn(text) {
  const code = blanked(text);
  const names = [];
  let last = 0;
  for (const t of topLevel(code)) {
    if (testAttribute.test(code.slice(last, t.end))) names.push(t.name);
    last = t.end;
  }
  return names;
}

export function typesDefined(text) {
  const code = blanked(text);
  const names = new Set(topLevel(code).map((t) => t.name));
  for (const m of code.matchAll(/\bdelegate\s+[\w<>\[\],.?\s]+?\s+([A-Za-z_]\w*)\s*[<(]/g)) names.add(m[1]);
  for (const m of code.matchAll(/\bstatic\s+[\w<>\[\],.?\s]+?\s+([A-Za-z_]\w*)\s*(?:<[^>]*>)?\s*\(\s*this\b/g)) names.add(m[1]);
  return names;
}

export function namedTypes(text, where, own) {
  const code = withoutEnumBodies(blanked(text));
  const nested = typesIn(text, true);
  const members = membersIn(code);
  const out = new Set();
  for (const m of code.matchAll(/(?<![\w.@])[A-Za-z_]\w*/g)) {
    const defs = where.get(m[0]);
    if (!defs || nested.has(m[0]) || defs.has(own)) continue;
    if (members.has(m[0]) && !strictUse(code, m.index, m[0])) continue;
    for (const d of defs) out.add(d);
  }
  return out;
}

export function closure(start, edges) {
  const seen = new Set(start);
  const todo = [...start];
  while (todo.length) for (const n of edges.get(todo.pop()) ?? []) if (!seen.has(n)) { seen.add(n); todo.push(n); }
  return seen;
}

export function survey({ tracked, read, map }) {
  const projects = tracked.filter((f) => /^core\/[^/]+\/[^/]+\.csproj$/.test(f));
  const byProject = new Map(projects.map((p) => [p, compiled(p, read(p), tracked)]));
  const testProject = projects.find((p) => /<IsTestProject>true</.test(read(p)));
  const testRefs = closure([testProject], new Map(projects.map((p) => [p, projectRefs(p, read(p))])));
  const inTests = new Set([...testRefs].flatMap((p) => byProject.get(p) ?? []));
  const testFiles = new Set(byProject.get(testProject) ?? []);
  const units = new Map();
  for (const f of inTests) {
    if (/\/UnityMath\//.test(f)) continue;
    const text = read(f);
    const isTest = testFiles.has(f);
    const game = f.startsWith(boat) && !isTest;
    units.set(f, { file: f, text, unit: game ? moduleOf(f, map) : f, game, classes: isTest ? testClassesIn(text) : [], defines: typesDefined(text) });
  }
  const where = new Map();
  for (const u of units.values()) for (const n of u.defines) {
    if (!where.has(n)) where.set(n, new Set());
    where.get(n).add(u.unit);
  }
  const edges = new Map();
  for (const u of units.values()) {
    const to = namedTypes(u.text, where, u.unit);
    if (!edges.has(u.unit)) edges.set(u.unit, new Set());
    for (const t of to) edges.get(u.unit).add(t);
  }
  const byFile = new Map();
  for (const u of units.values()) for (const n of u.defines) {
    if (!byFile.has(n)) byFile.set(n, new Set());
    byFile.get(n).add(u.file);
  }
  const fileEdges = new Map([...units.values()].map((u) => [u.file, namedTypes(u.text, byFile, u.file)]));
  const classes = new Map();
  for (const u of units.values()) for (const c of u.classes) classes.set(c, u.file);
  return { units, edges, fileEdges, classes, testProject, inTests, testFiles };
}

export function modulesUsed(file, s) {
  const reach = closure([s.units.get(file).unit], s.edges);
  return new Set([...reach].filter((n) => !s.units.has(n)));
}

export function filesUsing(file, s) {
  const back = new Map();
  for (const [from, to] of s.edges) for (const t of to) {
    if (!back.has(t)) back.set(t, new Set());
    back.get(t).add(from);
  }
  return closure([s.units.get(file)?.unit ?? file], back);
}

export function checkMap(tm, s, moduleNames) {
  const problems = [...tm.problems];
  for (const [c, file] of s.classes) if (!tm.classes.has(c)) problems.push(`${c} (${file}) is in no module: give it a row in tools/work/test-modules.txt`);
  for (const c of tm.classes.keys()) if (!s.classes.has(c)) problems.push(`${c} has a row but the core has no such test class`);
  const homes = new Set([...tm.classes.values()].flat());
  for (const m of moduleNames) {
    if (homes.has(m) && tm.none.has(m)) problems.push(`${m} has test classes and is marked none`);
    if (!homes.has(m) && !tm.none.has(m)) problems.push(`${m} has no test class and is not marked none`);
  }
  for (const [c, file] of s.classes) {
    const row = tm.classes.get(c);
    if (!row) continue;
    const covered = closure(row, s.edges);
    const missed = [...modulesUsed(file, s)].filter((m) => !covered.has(m));
    if (missed.length) problems.push(`${c} uses ${missed.join(', ')}, which its row's modules (${row.join(', ')}) do not reach: add them to its row`);
  }
  return problems;
}

export function proposeRow(file, s) {
  const counts = new Map();
  const u = s.units.get(file);
  const where = new Map();
  for (const v of s.units.values()) if (v.game) for (const n of v.defines) where.set(n, v.unit);
  for (const m of blanked(u.text).match(/[A-Za-z_]\w*/g) ?? []) {
    const mod = where.get(m);
    if (mod) counts.set(mod, (counts.get(mod) ?? 0) + 1);
  }
  const used = modulesUsed(file, s);
  const ranked = [...counts].filter(([m]) => used.has(m)).sort((a, b) => (a[0] === 'world') - (b[0] === 'world') || b[1] - a[1]);
  const row = [];
  for (const [m] of ranked) {
    const covered = closure(row, s.edges);
    if (!covered.has(m)) row.push(m);
  }
  for (const m of used) if (!closure(row, s.edges).has(m)) row.push(m);
  return row.length ? row : ['world'];
}

export const isCode = (f) => /\.(cs|shader|hlsl|compute|cginc)$/.test(f);

export function linksOnly(csproj, before, after, tracked) {
  if (before == null || after == null) return null;
  const lines = (t) => t.split(/\r?\n/).map((l) => l.trim()).filter(Boolean);
  const a = lines(before), b = lines(after);
  const gone = a.filter((l) => !b.includes(l)), come = b.filter((l) => !a.includes(l));
  const link = /^<Compile\s+Include="[^"]+"[^>]*\/>$/;
  if (![...gone, ...come].every((l) => link.test(l))) return null;
  const was = new Set(compiled(csproj, before, tracked)), now = new Set(compiled(csproj, after, tracked));
  return [...new Set([...was].filter((f) => !now.has(f)).concat([...now].filter((f) => !was.has(f))))];
}

export function pick(changed, { s, tm, map, exists = () => true, before = () => null, now = () => null, tracked = [], byFile = false }) {
  const why = [];
  const linked = [];
  for (const f of changed) if (/\.csproj$/.test(f)) {
    const moved = linksOnly(f, before(f), now(f), tracked);
    if (moved) { linked.push(f); why.push(`${f}: only its links, so as if ${moved.length ? moved.map((m) => m.split('/').pop()).join(', ') : 'nothing'} changed`); changed = [...changed, ...moved]; }
  }
  changed = [...new Set(changed)].filter((f) => !linked.includes(f));
  const touched = new Set();
  const own = new Set();
  const touchedFiles = new Set();
  const gone = new Set();
  let everything = null;
  for (const f of changed) {
    if (f.startsWith(boat)) {
      const m = moduleOf(f, map);
      if (m === '' && !isCode(f) && pathRow(f, tm.paths) !== null) { if (pathRow(f, tm.paths) === 'everything') everything ??= `${f} moves every test`; continue; }
      if (m === '') { everything ??= `${f} is in no module`; why.push(`${f}: in no row of tools/work/modules.txt, so everything`); continue; }
      const u = s.units.get(f);
      if (u && u.game) { touched.add(m); touchedFiles.add(f); continue; }
      if (u) { own.add(f); continue; }
      if (f.endsWith('.cs') && !exists(f)) { touched.add(m); gone.add(m); why.push(`${f}: ${m}, gone, so counted as touched`); continue; }
      why.push(`${f}: ${m}, not compiled by the core`);
      continue;
    }
    if (s.units.has(f)) { own.add(f); continue; }
    const what = pathRow(f, tm.paths);
    if (what === null) { everything ??= `${f} is in no module and no path row`; why.push(`${f}: in no module and no path row, so everything`); continue; }
    if (what === 'everything') { everything ??= `${f} moves every test`; why.push(`${f}: everything`); continue; }
    if (what === 'nothing') continue;
    if (s.units.has(f)) { own.add(f); continue; }
    if (f.endsWith('.cs')) { if (exists(f)) { everything ??= `${f} is core code the test project does not compile`; } continue; }
  }
  const base = (f) => f.split('/').pop();
  const readers = new Map();
  for (const f of changed) {
    const b = base(f);
    if (b.length < 5) continue;
    for (const u of s.units.values()) if (u.classes.length && u.text.includes(b)) {
      if (!readers.has(f)) readers.set(f, new Set());
      readers.get(f).add(u.file);
    }
  }
  for (const f of changed) {
    if (pathRow(f, tm.paths) === 'own' && !f.endsWith('.cs') && !readers.has(f)) everything ??= `${f}: no test names it`;
  }
  const all = [...s.classes.keys()].sort();
  if (everything) return { everything, classes: all, touched: [...touched], dependents: [], why };
  const dependents = new Set();
  const picked = new Set();
  for (const [c, file] of s.classes) {
    if (byFile) {
      const reach = closure([file], s.fileEdges);
      const covered = closure(tm.classes.get(c) ?? [...modulesUsed(file, s)], s.edges);
      if ([...touchedFiles].some((f) => reach.has(f)) || [...gone].some((m) => covered.has(m))) picked.add(c);
      continue;
    }
    const row = tm.classes.get(c) ?? [...modulesUsed(file, s)];
    const covered = closure(row, s.edges);
    for (const m of touched) if (covered.has(m)) { picked.add(c); for (const r of row) if (!touched.has(r)) dependents.add(r); }
  }
  for (const f of own) for (const user of filesUsing(f, s)) {
    const u = [...s.units.values()].find((v) => v.unit === user);
    if (u) for (const c of u.classes) picked.add(c);
  }
  for (const files of readers.values()) for (const f of files) for (const c of s.units.get(f).classes) picked.add(c);
  return { everything: null, classes: all.filter((c) => picked.has(c)), touched: [...touched].sort(), dependents: [...dependents].sort(), why };
}

export function filter(classes, all, long = false) {
  const clause = (c) => [`FullyQualifiedName~${c}.`, ...all.filter((o) => o !== c && o.endsWith(c)).map((o) => `FullyQualifiedName!~${o}.`)].join('&');
  const any = classes.map((c) => (classes.length > 1 && clause(c).includes('&') ? `(${clause(c)})` : clause(c))).join('|');
  return `(${any})&TestCategory${long ? '=' : '!='}Long`;
}
