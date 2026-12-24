// What the core's picked set (T97, T105) reads: the path rows and stops of tools/work/test-modules.txt, the files a core project compiles, the test classes and the types named in the files the core compiles, and the references between them (survey); tools/lib/testprojects.mjs picks the test projects from these.
import { blanked } from '../work/rules/csharp.mjs';
import { boat, moduleOf, typesIn, membersIn, strictUse, withoutEnumBodies } from '../work/rules/modules.mjs';

const testAttribute = /[\[,]\s*(?:NUnit\.Framework\.)?(?:Test|TestCase|TestCaseSource|Theory|TestFixture|TestFixtureSource)\s*[\](,]/;

const longMark = /^(?:Set)?Category(?:\(\s*|\s*=\s*)"Long"/;

export function readTestMap(text, modules, projects) {
  const none = new Set(), paths = [], problems = [], stops = new Map();
  const kinds = new Set(['nothing', 'everything', 'own']);
  text.split(/\r?\n/).forEach((raw, i) => {
    const l = raw.trim();
    if (!l || l.startsWith('#')) return;
    const [head, ...rest] = l.split(/\s+/);
    const at = `tools/work/test-modules.txt:${i + 1}`;
    if (head === 'path') {
      if (rest.length !== 2 || !kinds.has(rest[1])) problems.push(`${at}: a path row is "path <path> nothing|everything|own"`);
      else paths.push({ at: rest[0], what: rest[1] });
    } else if (head === 'stop') {
      const [m, ...ps] = rest;
      if (!m || !ps.length) problems.push(`${at}: a stop row is "stop <module> <test project>..."`);
      else if (modules && !modules.has(m)) problems.push(`${at}: no such module ${m}`);
      else {
        for (const p of ps) if (projects && !projects.has(p)) problems.push(`${at}: no such test project ${p}`);
        stops.set(m, new Set([...(stops.get(m) ?? []), ...ps]));
      }
    } else problems.push(`${at}: "${head}": the rows are path and stop (a test class's row went in T105: its project, core/Tests.props, says it)`);
  });
  return { none, paths, problems, stops };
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
  for (const one of [...text.matchAll(/<Compile\s+Include="([^"]+)"/g)].flatMap((m) => m[1].split(';')).filter(Boolean)) {
    const at = one.replace(/\\/g, '/').replace('$(Game)', '/' + game);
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

export function topLevel(code) {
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

export function testClasses(text) {
  const code = blanked(text);
  const out = [];
  let last = 0;
  for (const t of topLevel(code)) {
    const long = (from, to) => [...code.slice(from, to).matchAll(/\b(?:Set)?Category\b/g)].some((m) => longMark.test(text.slice(from + m.index, to)));
    const base = (code.slice(t.at, t.start).match(/:\s*([A-Za-z_]\w*)/) ?? [])[1] ?? null;
    out.push({ name: t.name, base, abstract: /\babstract\b/.test(code.slice(last, t.at)), tests: testAttribute.test(code.slice(last, t.end)), longClass: long(last, t.at), longTest: long(t.start, t.end) });
    last = t.end;
  }
  return out;
}

export function inherited(files) {
  const parts = new Map();
  for (const [file, text] of files) for (const c of testClasses(text)) parts.set(c.name, [...(parts.get(c.name) ?? []), { ...c, file }]);
  const lineage = (name, seen = new Set()) => {
    if (!parts.has(name) || seen.has(name)) return [];
    seen.add(name);
    return [...parts.get(name), ...parts.get(name).flatMap((c) => (c.base ? lineage(c.base, seen) : []))];
  };
  const out = [];
  for (const [c, own] of parts) {
    const all = lineage(c);
    if (own.some((x) => x.abstract) || !all.some((x) => x.tests)) continue;
    const file = (own.find((x) => x.longClass || x.longTest) ?? own.find((x) => x.tests) ?? own[0]).file;
    out.push({ c, file, long: all.some((x) => x.longClass || x.longTest) });
  }
  return out;
}

export const longClassesOf = (files) => inherited(files).filter((x) => x.long).map(({ c, file }) => ({ c, file })).sort((a, b) => a.c.localeCompare(b.c));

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

export const foundByReflection = (text) => new Set([...text.matchAll(/typeof\((\w+)\)\.IsAssignableFrom\(/g)].map((m) => m[1]));

export const registersItself = (text) => {
  const plain = blanked(text);
  if (!/\[RuntimeInitializeOnLoadMethod\b/.test(plain)) return new Set();
  return new Set([...plain.matchAll(/\b(?:class|struct)\s+\w+\s*:([^{;]*)\{/g)].flatMap((m) => m[1].split(',').map((n) => n.trim().split(/[\s<]/)[0]).filter(Boolean)));
};

export const implementsIn = (text, name) => new RegExp(`\\b(?:class|struct)\\s+\\w+[^{;]*:[^{;]*\\b${name}\\b`).test(blanked(text));

export function closure(start, edges) {
  const seen = new Set(start);
  const todo = [...start];
  while (todo.length) for (const n of edges.get(todo.pop()) ?? []) if (!seen.has(n)) { seen.add(n); todo.push(n); }
  return seen;
}

export const isPiece = (f) => f.startsWith('packages/');

export function survey({ tracked, read, map }) {
  const projects = tracked.filter((f) => /^core\/[^/]+\/[^/]+\.csproj$/.test(f));
  const byProject = new Map(projects.map((p) => [p, compiled(p, read(p), tracked)]));
  const testProject = projects.find((p) => p === 'core/Tests/Tests.csproj') ?? projects.find((p) => /<IsTestProject>true</.test(read(p)));
  const testRefs = closure([testProject], new Map(projects.map((p) => [p, projectRefs(p, read(p))])));
  const inTests = new Set([...testRefs].flatMap((p) => byProject.get(p) ?? []));
  const testFiles = new Set(byProject.get(testProject) ?? []);
  const helpers = new Map(projects.filter((p) => /<TestModule>/.test(read(p))).flatMap((p) => byProject.get(p)).filter((f) => f.endsWith('.cs') && !inTests.has(f)).map((f) => [f, { file: f, text: read(f), unit: f, game: false, isTest: false, classes: [], defines: typesDefined(read(f)) }]));
  const units = new Map();
  for (const f of inTests) {
    if (/\/UnityMath\//.test(f) || isPiece(f)) continue;
    const text = read(f);
    const isTest = testFiles.has(f);
    const game = f.startsWith(boat) && !isTest;
    units.set(f, { file: f, text, unit: game ? moduleOf(f, map) : f, game, isTest, classes: isTest ? testClassesIn(text) : [], defines: typesDefined(text) });
  }
  for (const { c, file } of inherited([...units.values()].filter((u) => u.isTest).map((u) => [u.file, u.text]))) {
    const u = units.get(file);
    if (!u.classes.includes(c)) u.classes.push(c);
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
  const fileEdges = new Map([...units.values(), ...helpers.values()].map((u) => [u.file, namedTypes(u.text, byFile, u.file)]));
  for (const u of units.values()) {
    for (const i of foundByReflection(u.text)) {
      for (const v of units.values()) {
        if (v === u || !v.game || !implementsIn(v.text, i)) continue;
        fileEdges.get(u.file).add(v.file);
        if (v.unit !== u.unit) edges.get(u.unit).add(v.unit);
      }
    }
  }
  for (const v of units.values()) {
    if (!v.game) continue;
    for (const i of registersItself(v.text)) {
      for (const f of byFile.get(i) ?? []) {
        if (f === v.file) continue;
        fileEdges.get(f).add(v.file);
        const u = units.get(f);
        if (u.unit !== v.unit) edges.get(u.unit).add(v.unit);
      }
    }
  }
  const classes = new Map();
  for (const u of units.values()) for (const c of u.classes) classes.set(c, u.file);
  return { units, helpers, edges, fileEdges, classes, testProject };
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
