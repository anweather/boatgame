// The core's test projects by module (T104): which module each file the tests build on is in (core/GameModules.props, made from tools/work/modules.txt and the files core/World compiles), which test project each test file runs in (core/Tests.props), which modules each project compiles and why (its csproj's BoatModule rows), what a project's own test stands in for (its BoatStandIn rows, R40: a module that fills a face as the game loads, whose face the test fills itself, so the project builds without it), and the check that holds them together.
import { boat, moduleOf, allowed } from '../work/rules/modules.mjs';
import { closure, compiled, linksOnly, isCode, pathRow, projectRefs } from './picked.mjs';

export const propsPath = 'core/GameModules.props';
export const testsProps = 'core/Tests.props';
export const restProject = 'core/Tests/Tests.csproj';
export const isModuleProject = (f) => /^core\/Tests\.(Integration\.)?[A-Za-z]+\/Tests\.(Integration\.)?[A-Za-z]+\.csproj$/.test(f);
export const integration = 'integration.';
export const isIntegration = (key) => typeof key === 'string' && key.startsWith(integration);
const capital = (w) => `${w[0].toUpperCase()}${w.slice(1)}`;
export const projectName = (module) => (isIntegration(module) ? `Tests.Integration.${capital(module.slice(integration.length))}` : `Tests.${capital(module)}`);
const mayUse = (map, key, module) => isIntegration(key) || allowed(map, key, module);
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

export function readProject(text, at = 'core/Tests.X/Tests.X.csproj', tracked = null, read = null) {
  const modules = [];
  for (const t of items(text, 'BoatModule')) for (const m of attr(t, 'Include').split(';').filter(Boolean)) modules.push({ module: m, why: attr(t, 'Why') ?? null });
  const standIns = [];
  for (const t of items(text, 'BoatStandIn')) for (const m of attr(t, 'Include').split(';').filter(Boolean)) standIns.push({ module: m, why: attr(t, 'Why') ?? null });
  const dir = at.split('/').slice(0, -1).join('/');
  const helpers = items(text, 'Compile').map((t) => attr(t, 'Include')).filter(Boolean).map((i) => toRepo(i.startsWith('$(') ? i : `${dir}/${i}`));
  if (tracked && read) {
    const refs = closure(projectRefs(at, text), { get: (p) => projectRefs(p, read(p) ?? '') });
    for (const ref of [...refs].sort()) for (const f of compiled(ref, read(ref) ?? '', tracked)) if (!helpers.includes(f)) helpers.push(f);
  }
  return { module: (text.match(/<TestModule>([^<]+)</) ?? [])[1] ?? null, modules, standIns, helpers };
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
    if (rows.has(f) || !u || u.game || u.classes.length || /^core\/Tests[./]/.test(f) || f.startsWith(boat)) continue;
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

export function needs(files, s, map, gm, standIns = new Set()) {
  const modOf = new Map(gm.map((r) => [r.file, r.module]));
  const filesOf = new Map();
  for (const r of gm) filesOf.set(r.module, [...(filesOf.get(r.module) ?? []), r.file]);
  const modules = new Set();
  const why = new Map();
  const seen = new Set(files);
  const todo = [...files];
  const enter = (m, file, by) => {
    if (modules.has(m) || standIns.has(m)) return;
    modules.add(m);
    why.set(m, { file, by });
    for (const g of filesOf.get(m) ?? []) if (!seen.has(g)) { seen.add(g); todo.push(g); }
  };
  enter('world', null, null);
  while (todo.length) {
    const f = todo.shift();
    for (const t of s.fileEdges.get(f) ?? []) {
      const m = modOf.get(t);
      if (standIns.has(m)) continue;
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
  const projects = new Map(tracked.filter(isModuleProject).map((p) => [p, readProject(read(p), p, tracked, read)]));
  const byModule = new Map([...projects].map(([p, r]) => [r.module, p]));
  for (const t of tests) {
    if (seen.has(t.file)) problems.push(`${t.file} is listed for ${seen.get(t.file)} and ${t.project} in ${testsProps}: a test file runs in one project`);
    seen.set(t.file, t.project);
    if (!byModule.has(t.project)) problems.push(`${t.file}: no test project for ${t.project} (${projectPath(t.project)})`);
    if (!exists(t.file)) problems.push(`${t.file} is listed in ${testsProps} and is not there`);
    else if (!rest.has(t.file)) problems.push(`${t.file} is listed in ${testsProps} but not built by the core: an Editor test file the core builds is named in ${restProject} too`);
  }
  for (const [p, r] of projects) {
    if (!r.module || (!map.uses.has(r.module) && !/^integration\.[a-z]+$/.test(r.module))) { problems.push(`${p}: its TestModule ${r.module} is not a module of tools/work/modules.txt, nor integration.<area>`); continue; }
    if (p !== projectPath(r.module)) problems.push(`${p}: the project for ${r.module} is ${projectPath(r.module)}`);
    const files = [...tests.filter((t) => t.project === r.module).map((t) => t.file), ...r.helpers];
    if (isIntegration(r.module)) for (const t of tests.filter((x) => x.project === r.module && !x.why)) problems.push(`${t.file} runs in ${projectName(r.module)}: its row in ${testsProps} says Why, the modules it proves together`);
    if (!files.length) continue;
    const have = new Set(r.modules.map((m) => m.module));
    const need = needs(files, s, map, gm, new Set(r.standIns.map((m) => m.module)));
    for (const m of r.standIns) if (!m.why) problems.push(`${p}: its BoatStandIn ${m.module} says Why, what stands in for it`);
    for (const m of need.modules) if (!have.has(m)) problems.push(`${p} uses ${m} (${reasonFor(need.why.get(m), need.modOf)}) and does not compile it: add <BoatModule Include="${m}"${mayUse(map, r.module, m) ? '' : ' Why="..."'} />`);
    for (const m of r.modules) {
      if (!map.uses.has(m.module)) problems.push(`${p}: no such module ${m.module}`);
      else if (!mayUse(map, r.module, m.module) && !m.why) problems.push(`${p}: ${r.module} may not use ${m.module} (tools/work/modules.txt), so its BoatModule row says Why`);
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
    const r = readProject(read(p), p, tracked, read);
    const files = [...tests.filter((t) => t.project === r.module).map((t) => t.file), ...r.helpers];
    const need = needs(files, s, map, gm, new Set(r.standIns.map((m) => m.module)));
    out.push({ project: p, module: r.module, files: files.length, modules: r.modules, extra: r.modules.filter((m) => !mayUse(map, r.module, m.module)), need, moved: tests.filter((t) => t.project === r.module && t.why) });
  }
  return out;
}

export const short = (p) => (p === restProject ? 'the rest' : p.split('/').pop().replace(/\.csproj$/, ''));

export function layout({ s, map, tracked, read }) {
  const gm = gameModules({ s, map, tracked, read });
  const committed = read(propsPath) == null ? [] : readGameModules(read(propsPath));
  const tests = readTests(read(testsProps));
  const projects = new Map(tracked.filter(isModuleProject).sort().map((p) => [p, readProject(read(p), p, tracked, read)]));
  const restFiles = compiled(restProject, read(restProject), tracked);
  const listed = new Map(tests.map((t) => [t.file, projectPath(t.project)]));
  const restTests = restFiles.filter((f) => s.units.get(f)?.classes.length && !listed.has(f));
  const tools = ['core/World/World.csproj', 'core/Weather/Weather.csproj', 'core/SeaLook/SeaLook.csproj'].flatMap((p) => (read(p) == null ? [] : compiled(p, read(p), tracked)));
  return { gm, committed, tests, projects, restFiles, restTests, listed, tools };
}

export function compiledBy(project, L) {
  if (project === restProject) return [...new Set([...L.restFiles.filter((f) => !L.listed.has(f)), ...L.tools])].sort();
  const r = L.projects.get(project);
  const mods = new Set(r.modules.map((m) => m.module));
  return [...L.tests.filter((t) => projectPath(t.project) === project).map((t) => t.file), ...r.helpers, ...L.committed.filter((g) => mods.has(g.module)).map((g) => g.file)].sort();
}

export function classesOf(projects, L, s) {
  const want = new Set(projects);
  return [...s.classes].filter(([, f]) => want.has(L.listed.get(f) ?? restProject)).map(([c]) => c).sort();
}

function boatTestLines(text) {
  return new Set((text ?? '').split(/\r?\n/).map((l) => l.trim()).filter((l) => l.startsWith('<BoatTest ')));
}

export function pickProjects(changed, ctx) {
  const L = ctx.layout ?? layout(ctx);
  const { map, tm, s, tracked = [] } = ctx;
  const exists = ctx.exists ?? (() => true);
  const before = ctx.before ?? (() => null);
  const now = ctx.now ?? ctx.read;
  const all = [...L.projects.keys(), ...(L.restTests.length ? [restProject] : [])];
  const fresh = new Map(L.gm.map((r) => [r.file, r.module]));
  const committed = new Map(L.committed.map((r) => [r.file, r.module]));
  const full = new Set(), smoke = new Set(), why = [];
  let everything = null;
  const all_ = (f, reason) => { everything ??= `${f}: ${reason}`; why.push(`${f}: ${reason}, so everything`); };
  const take = (f, list, how) => { for (const p of list) full.add(p); why.push(`${f}: ${how}, so ${list.length ? list.map(short).join(', ') : 'no core test project'}`); };
  const rest = () => (L.restTests.length ? [restProject] : []);
  const ofModule = (f, m, how) => {
    const stops = tm.stops?.get(m) ?? new Set();
    const using = [...L.projects].filter(([, r]) => r.modules.some((x) => x.module === m)).map(([p]) => p);
    const cut = using.filter((p) => stops.has(short(p)));
    for (const p of cut) smoke.add(p);
    take(f, [...using.filter((p) => !cut.includes(p)), ...rest()], `${how ?? m}${cut.length ? ` (past its stop: ${cut.map(short).join(', ')} the smoke)` : ''}`);
  };
  let files = [...new Set(changed)];
  for (const f of [...files]) {
    if (f === 'core/World/World.csproj' || f === restProject) {
      const moved = linksOnly(f, before(f), now(f), tracked);
      if (moved) { why.push(`${f}: only its links, so as if ${moved.length ? moved.map((m) => m.split('/').pop()).join(', ') : 'nothing'} changed`); files = files.filter((x) => x !== f).concat(moved); }
    }
  }
  for (const f of [...new Set(files)]) {
    if (f === testsProps) {
      const a = boatTestLines(before(f)), b = boatTestLines(now(f));
      const rest_ = (t) => (t ?? '').split(/\r?\n/).filter((l) => !l.trim().startsWith('<BoatTest ')).join('\n');
      if (before(f) != null && now(f) != null && rest_(before(f)) === rest_(now(f))) {
        const moved = [...a].filter((l) => !b.has(l)).concat([...b].filter((l) => !a.has(l)));
        const named = [...new Set(moved.map((l) => (l.match(/Project="([^"]+)"/) ?? [])[1]).filter(Boolean).map(projectPath))];
        take(f, [...named, ...(L.restFiles.length ? [restProject] : [])].filter((p) => p === restProject || L.projects.has(p)), 'only its BoatTest rows');
      } else all_(f, 'what every test project shares');
      continue;
    }
    if (isModuleProject(f)) { take(f, L.projects.has(f) ? [f] : [], 'the project itself'); continue; }
    if (L.listed.has(f)) { take(f, [L.listed.get(f)], 'a test file'); continue; }
    if (L.restFiles.includes(f) && s.units.get(f)?.classes.length) { take(f, [restProject], 'a test file no row names'); continue; }
    const helpedBy = [...L.projects].filter(([, r]) => r.helpers.includes(f)).map(([p]) => p);
    if (helpedBy.length) { take(f, [...helpedBy, ...rest()], 'a helper'); continue; }
    if (fresh.has(f) && !committed.has(f)) { all_(f, `not in ${propsPath}, so every project compiles every module`); continue; }
    if (f.startsWith(boat)) {
      const m = moduleOf(f, map);
      if (m === '' && !isCode(f) && pathRow(f, tm.paths) !== null) { if (pathRow(f, tm.paths) === 'everything') all_(f, 'its path row'); continue; }
      if (m === '') { all_(f, 'in no row of tools/work/modules.txt'); continue; }
      if (fresh.has(f)) { ofModule(f, m); continue; }
      if (f.endsWith('.cs') && !exists(f)) { ofModule(f, m, `${m}, gone`); continue; }
      why.push(`${f}: ${m}, not compiled by the core`);
      continue;
    }
    if (fresh.has(f)) { ofModule(f, fresh.get(f), `${fresh.get(f)} (${propsPath})`); continue; }
    const what = pathRow(f, tm.paths);
    if (what === null) { all_(f, 'in no module and no path row'); continue; }
    if (what === 'everything') { all_(f, 'its path row'); continue; }
    if (what === 'nothing') continue;
    if (f.endsWith('.cs') && exists(f)) { all_(f, 'core code no test project names'); continue; }
  }
  const readers = new Map();
  for (const f of files) {
    const b = f.split('/').pop();
    if (b.length < 5) continue;
    for (const u of s.units.values()) if (u.classes.length && u.text.includes(b)) readers.set(u.file, f);
  }
  for (const [t, f] of readers) take(f, [L.listed.get(t) ?? restProject], `named by ${t.split('/').pop()}`);
  for (const f of files) if (pathRow(f, tm.paths) === 'own' && !f.endsWith('.cs') && ![...readers.values()].includes(f) && !fresh.has(f) && !L.listed.has(f)) all_(f, 'no test names it');
  if (everything) return { everything, projects: all, smoke: [], why };
  for (const p of full) smoke.delete(p);
  const order = (list) => all.filter((p) => list.has(p));
  return { everything: null, projects: order(full), smoke: order(smoke), why };
}

export function checkSelects(ctx) {
  const L = ctx.layout ?? layout(ctx);
  const problems = [];
  const projects = [...L.projects.keys(), ...(L.restTests.length ? [restProject] : [])];
  const memo = new Map();
  for (const p of projects) for (const f of compiledBy(p, L)) {
    if (f === 'core/TestParallel.cs') continue;
    if (!memo.has(f)) memo.set(f, pickProjects([f], { ...ctx, layout: L, before: () => null }));
    const r = memo.get(f);
    if (!r.everything && !r.projects.includes(p) && !r.smoke.includes(p)) problems.push(`${f} is compiled by ${short(p)}, but a change to it runs ${r.projects.length ? r.projects.map(short).join(', ') : 'no core test project'}: it is in the wrong project (or the wrong module in ${propsPath})`);
  }
  return problems;
}

export function intersect(a, b) {
  if (a.everything && b.everything) return a.projects;
  if (a.everything) return [...b.projects, ...b.smoke];
  if (b.everything) return [...a.projects, ...a.smoke];
  const theirs = new Set([...b.projects, ...b.smoke]);
  return [...a.projects, ...a.smoke].filter((p) => theirs.has(p));
}

const longMark = /Category\(\s*"Long"\s*\)/;
const sharedBuild = /\.(csproj|props|targets|runsettings)$|^core\/(TestParallel|LongSkipped)\.cs$/;

export function longFiles(s) {
  return [...s.units.values()].filter((u) => u.classes.length && longMark.test(u.text)).map((u) => u.file).sort();
}

export function longReads(file, { s, map }) {
  const own = new Set([file]), todo = [file], named = new Set();
  while (todo.length) for (const f of s.fileEdges.get(todo.pop()) ?? []) {
    const u = s.units.get(f);
    if (!u) continue;
    if (u.game && !map.uses.get(u.unit)?.has('*')) named.add(u.unit);
    else if (!own.has(f)) { own.add(f); todo.push(f); }
  }
  const modules = new Set();
  const add = (m) => {
    if (modules.has(m)) return;
    modules.add(m);
    for (const x of map.uses.get(m) ?? []) for (const y of x === '*' ? map.order : [x]) add(y);
  };
  for (const m of named) add(m);
  return { files: own, modules };
}

export function pickLong(changed, r, ctx) {
  const L = ctx.layout ?? layout(ctx);
  const { s, map } = ctx;
  if (r.everything) return { everything: r.everything, whole: [], classes: [], why: [] };
  const picked = new Set(r.projects);
  const why = [], whole = new Set(), classes = new Map();
  for (const f of changed) if (sharedBuild.test(f)) for (const p of picked) if (!whole.has(p)) { whole.add(p); why.push(`${f}: how the tests are built, so every long test of ${short(p)}`); }
  const moduleOfChange = new Map(changed.filter((f) => f.startsWith(boat) && s.units.get(f)?.game).map((f) => [f, moduleOf(f, map)]));
  for (const f of changed) if (!moduleOfChange.has(f) && f.startsWith(boat) && /\.cs$/.test(f) && !s.units.has(f)) { const m = moduleOf(f, map); if (m) moduleOfChange.set(f, m); }
  for (const file of longFiles(s)) {
    const p = L.listed.get(file) ?? restProject;
    if (!picked.has(p) || whole.has(p)) continue;
    const u = s.units.get(file);
    const reads = longReads(file, ctx);
    const hit = changed.find((f) => reads.files.has(f)) ?? changed.find((f) => moduleOfChange.has(f) && reads.modules.has(moduleOfChange.get(f)))
      ?? changed.find((f) => !f.endsWith('.cs') && f.split('/').pop().length >= 5 && [...reads.files].some((t) => s.units.get(t).text.includes(f.split('/').pop())));
    if (!hit) continue;
    for (const c of u.classes) classes.set(c, p);
    why.push(`${file.split('/').pop()}: reads ${moduleOfChange.has(hit) ? `${moduleOfChange.get(hit)} (${hit.split('/').pop()})` : hit}`);
  }
  return { everything: null, whole: [...whole], classes: [...classes].map(([c, p]) => ({ c, p })).sort((a, b) => a.c.localeCompare(b.c)), why };
}

export const longWhere = (classes) => `NUnit.Where=cat == Long && (${classes.map((c) => `class == ${c}`).join(' || ')})`;
