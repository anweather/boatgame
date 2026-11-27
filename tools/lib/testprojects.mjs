// The core's test projects by module (T104): which module each file the tests build on is in (core/GameModules.props, made from tools/work/modules.txt and the files core/World compiles), which test project each test file runs in (core/Tests.props), which modules each project compiles and why (its csproj's BoatModule rows), and the check that holds them together.
import { boat, moduleOf, allowed } from '../work/rules/modules.mjs';
import { closure, compiled } from './picked.mjs';

export const propsPath = 'core/GameModules.props';
export const testsProps = 'core/Tests.props';
export const restProject = 'core/Tests/Tests.csproj';
export const isModuleProject = (f) => /^core\/Tests\.[A-Za-z]+\/Tests\.[A-Za-z]+\.csproj$/.test(f);
export const projectName = (module) => `Tests.${module[0].toUpperCase()}${module.slice(1)}`;
export const projectPath = (module) => `core/${projectName(module)}/${projectName(module)}.csproj`;

const roots = [
  ['$(Game)', boat + 'Scripts/'],
  ['$(EditorTests)', boat + 'Editor/Tests/'],
  ['$(CoreTests)', 'core/Tests/'],
  ['$(MSBuildThisFileDirectory)', 'core/'],
];

export function toRepo(at) {
  let p = at.replace(/\\/g, '/');
  for (const [k, v] of roots) if (p.startsWith(k)) { p = v + p.slice(k.length); break; }
  const out = [];
  for (const part of p.split('/')) {
    if (part === '..') out.pop();
    else if (part !== '.' && part !== '') out.push(part);
  }
  return out.join('/');
}

export function toMsbuild(file) {
  if (file.startsWith(boat + 'Scripts/')) return '$(Game)' + file.slice((boat + 'Scripts/').length);
  if (file.startsWith(boat)) return '$(Game)../' + file.slice((boat + 'Scripts/').length - 'Scripts/'.length);
  if (file.startsWith('core/')) return '$(MSBuildThisFileDirectory)' + file.slice('core/'.length);
  return file;
}

const attr = (tag, name) => (tag.match(new RegExp(`\\b${name}="([^"]*)"`)) ?? [])[1];
const items = (text, kind) => [...text.matchAll(new RegExp(`<${kind}\\s[^>]*?/>`, 'g'))].map((m) => m[0]);

export function readGameModules(text) {
  return items(text, 'GameModuleFile').map((t) => ({ file: toRepo(attr(t, 'Include')), module: attr(t, 'Module') }));
}

export function readTests(text) {
  const out = [];
  for (const t of items(text, 'BoatTest')) for (const one of attr(t, 'Include').split(';').filter(Boolean)) out.push({ file: toRepo(one), project: attr(t, 'Project'), why: attr(t, 'Why') ?? null });
  return out;
}

export function readProject(text, at = 'core/Tests.X/Tests.X.csproj') {
  const modules = [];
  for (const t of items(text, 'BoatModule')) for (const m of attr(t, 'Include').split(';').filter(Boolean)) modules.push({ module: m, why: attr(t, 'Why') ?? null });
  const dir = at.split('/').slice(0, -1).join('/');
  const helpers = items(text, 'Compile').map((t) => attr(t, 'Include')).filter(Boolean).map((i) => toRepo(i.startsWith('$(') ? i : `${dir}/${i}`));
  return { module: (text.match(/<TestModule>([^<]+)</) ?? [])[1] ?? null, modules, helpers };
}

function coreModule(file, s, map, known, seen = new Set()) {
  if (known.has(file)) return known.get(file);
  if (seen.has(file)) return 'world';
  seen.add(file);
  const used = new Set();
  for (const t of s.edges.get(file) ?? []) {
    if (map.uses.has(t)) used.add(t);
    else if (s.units.has(t) && !s.units.get(t).classes.length) used.add(coreModule(t, s, map, known, seen));
  }
  const m = map.order.find((c) => [...used].every((u) => allowed(map, c, u))) ?? map.order[map.order.length - 1];
  known.set(file, m);
  return m;
}

export function gameModules({ s, map, tracked, read }) {
  const rows = new Map();
  for (const f of compiled('core/World/World.csproj', read('core/World/World.csproj'), tracked)) {
    if (f.startsWith(boat)) rows.set(f, moduleOf(f, map));
    else if (f.startsWith('core/UnityMath/')) rows.set(f, 'world');
  }
  const tests = [...s.units.values()].filter((u) => u.classes.length).map((u) => u.file);
  const reached = closure(tests, s.fileEdges);
  const known = new Map();
  for (const f of [...reached, ...compiled('core/World/World.csproj', read('core/World/World.csproj'), tracked)].sort()) {
    const u = s.units.get(f);
    if (rows.has(f) || !u || u.game || u.classes.length || f.startsWith('core/Tests/') || f.startsWith(boat)) continue;
    rows.set(f, coreModule(f, s, map, known));
  }
  const own = [...rows.keys()].filter((f) => f.startsWith('core/') && !f.startsWith('core/UnityMath/'));
  for (const f of own) {
    const partners = own.filter((g) => [...s.units.get(g).defines].some((n) => s.units.get(f).defines.has(n)));
    const top = partners.map((g) => rows.get(g)).sort((a, b) => map.order.indexOf(b) - map.order.indexOf(a))[0];
    for (const g of partners) rows.set(g, top);
  }
  const order = new Map(map.order.map((m, i) => [m, i]));
  return [...rows].map(([file, module]) => ({ file, module })).sort((a, b) => order.get(a.module) - order.get(b.module) || (a.file < b.file ? -1 : 1));
}

export function gameModulesText(rows) {
  const head = `<Project>
  <!-- Which module (tools/work/modules.txt) each file the core's test projects build on is in: the game's files core/World compiles,
       core/UnityMath, and the core's own files the tests reach (each in the lowest module allowed to use all it uses).
       Made by tools/check/test-projects.mjs (write), whose check fails when it is stale. While a file core/World compiles
       is not here, every module's test project compiles every module (Tests.props), with a warning. -->
  <ItemGroup>
`;
  const width = Math.max(...rows.map((r) => toMsbuild(r.file).length)) + 2;
  return head + rows.map((r) => `    <GameModuleFile Include="${toMsbuild(r.file)}"${' '.repeat(width - toMsbuild(r.file).length)}Module="${r.module}" />`).join('\n') + '\n  </ItemGroup>\n</Project>\n';
}

export function needs(files, s, map, gm) {
  const modOf = new Map(gm.map((r) => [r.file, r.module]));
  const filesOf = new Map();
  for (const r of gm) filesOf.set(r.module, [...(filesOf.get(r.module) ?? []), r.file]);
  const modules = new Set();
  const why = new Map();
  const seen = new Set(files);
  const todo = [...files];
  const enter = (m, file, by) => {
    if (modules.has(m)) return;
    modules.add(m);
    why.set(m, { file, by });
    for (const g of filesOf.get(m) ?? []) if (!seen.has(g)) { seen.add(g); todo.push(g); }
  };
  enter('world', null, null);
  while (todo.length) {
    const f = todo.shift();
    for (const t of s.fileEdges.get(f) ?? []) {
      const m = modOf.get(t);
      if (m) enter(m, t, f);
      if (!seen.has(t)) { seen.add(t); todo.push(t); }
    }
  }
  return { modules: [...modules].sort((a, b) => map.order.indexOf(a) - map.order.indexOf(b)), why, modOf };
}

export function reasonFor(p, modOf) {
  const name = (f) => f.split('/').pop();
  if (!p || !p.by) return 'every project compiles it (core/UnityMath)';
  const byModule = modOf.get(p.by);
  if (!byModule) return `${p.by.startsWith('core/Tests/') && !/Tests\.cs$/.test(p.by) ? 'the helper' : 'the test file'} ${name(p.by)} uses ${name(p.file)}`;
  return `${byModule}'s ${name(p.by)} uses ${name(p.file)}`;
}

export function check({ s, map, tracked, read, exists }) {
  const problems = [];
  const gm = gameModules({ s, map, tracked, read });
  if (!exists(propsPath)) problems.push(`${propsPath} is missing: node tools/check/test-projects.mjs --write`);
  else if (read(propsPath) !== gameModulesText(gm)) problems.push(`${propsPath} is stale (a file core/World compiles, or its module, changed): node tools/check/test-projects.mjs --write`);
  const tests = readTests(read(testsProps));
  const rest = new Set(compiled(restProject, read(restProject), tracked).filter((f) => s.units.get(f)?.classes.length));
  const seen = new Map();
  const projects = new Map(tracked.filter(isModuleProject).map((p) => [p, readProject(read(p), p)]));
  const byModule = new Map([...projects].map(([p, r]) => [r.module, p]));
  for (const t of tests) {
    if (seen.has(t.file)) problems.push(`${t.file} is listed for ${seen.get(t.file)} and ${t.project} in ${testsProps}: a test file runs in one project`);
    seen.set(t.file, t.project);
    if (!byModule.has(t.project)) problems.push(`${t.file}: no test project for ${t.project} (${projectPath(t.project)})`);
    if (!exists(t.file)) problems.push(`${t.file} is listed in ${testsProps} and is not there`);
    else if (!rest.has(t.file)) problems.push(`${t.file} is listed in ${testsProps} but not built by the core: an Editor test file the core builds is named in ${restProject} too`);
  }
  for (const [p, r] of projects) {
    if (!r.module || !map.uses.has(r.module)) { problems.push(`${p}: its TestModule ${r.module} is not a module of tools/work/modules.txt`); continue; }
    if (p !== projectPath(r.module)) problems.push(`${p}: the project for ${r.module} is ${projectPath(r.module)}`);
    const files = [...tests.filter((t) => t.project === r.module).map((t) => t.file), ...r.helpers];
    if (!files.length) continue;
    const have = new Set(r.modules.map((m) => m.module));
    const need = needs(files, s, map, gm);
    for (const m of need.modules) if (!have.has(m)) problems.push(`${p} uses ${m} (${reasonFor(need.why.get(m), need.modOf)}) and does not compile it: add <BoatModule Include="${m}"${allowed(map, r.module, m) ? '' : ' Why="..."'} />`);
    for (const m of r.modules) {
      if (!map.uses.has(m.module)) problems.push(`${p}: no such module ${m.module}`);
      else if (!allowed(map, r.module, m.module) && !m.why) problems.push(`${p}: ${r.module} may not use ${m.module} (tools/work/modules.txt), so its BoatModule row says Why`);
      else if (!need.modules.includes(m.module)) problems.push(`${p} compiles ${m.module} and none of its files uses it: drop that row`);
    }
  }
  return problems;
}

export function extras({ s, map, tracked, read }) {
  const gm = gameModules({ s, map, tracked, read });
  const tests = readTests(read(testsProps));
  const out = [];
  for (const p of tracked.filter(isModuleProject).sort()) {
    const r = readProject(read(p), p);
    const files = [...tests.filter((t) => t.project === r.module).map((t) => t.file), ...r.helpers];
    const need = needs(files, s, map, gm);
    out.push({ project: p, module: r.module, files: files.length, modules: r.modules, extra: r.modules.filter((m) => !allowed(map, r.module, m.module)), need, moved: tests.filter((t) => t.project === r.module && t.why) });
  }
  return out;
}
