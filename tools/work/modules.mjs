#!/usr/bin/env node
// The module map's report (R01, D22; tools/work/modules.txt, tools/work/rules/modules.mjs): module by module what each uses of the others and what uses it, the cycles, the worst reaches by count and by what they cost in changes (git's history), the functions that commits for many modules edit, the globals with several writers; with a base, the modules a branch touches.
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readMap, moduleOf, references, reaches, readKnown, cycles, allowed, boat } from './rules/modules.mjs';
import { readRows, sorted } from './rules/layers.mjs';
import { readPlan, planReport, planText } from './rules/assembly-plan.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const usage = `node tools/work/modules.mjs                the report: each module's uses and users, the cycles, the worst reaches by count and by cost, the
                                      functions many modules' commits edit, the globals with several writers
node tools/work/modules.mjs <base>         the modules (and layers) the branch's changes touch since base
node tools/work/modules.mjs --known        the reaches the map does not allow today, as tools/work/modules-known.txt holds them (the curator's)
node tools/work/modules.mjs --reaches <from> [to]   every reach out of a module (into one), with file and lines
node tools/work/modules.mjs --assemblies [<plan>] [--crossings <assembly>|moves] [--into <assembly>]   a plan of assemblies over the map (T118; tools/work/modules.txt's own assembly rows when none is named, R17): each one's files, references,
                                      upward crossings, files to move, packages and what recompiles with it; with --crossings every crossing out of one (moves: the files
                                      that change folder), with --into every type named in one from the others
  --since <date>   count the history (churn, cost) from this date (git's --since), default all of it`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const allSaid = () => new Promise((done) => process.stdout.write('', done));
const opt = (n) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : undefined; };
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
const map = readMap(readFileSync(path.join(root, 'tools', 'work', 'modules.txt'), 'utf8'));
const codeFile = (f) => /\.(cs|shader|hlsl|compute)$/.test(f) && f.startsWith(boat) && !f.startsWith(boat + 'Scenes/');
const list = git('ls-files', boat + 'Scripts', boat + 'Editor', boat + 'Shaders').split('\n').filter(codeFile);
const files = new Map(list.map((f) => [f, readFileSync(path.join(root, f), 'utf8')]));
const { refs, ambiguous, shadowed, globals, unmapped } = references(files, map);
const now = reaches(refs, map);
const name = (p) => p.split('/').pop();
const pad = (s, n) => String(s).padEnd(n);
const lpad = (s, n) => String(s).padStart(n);

if (args[0] === '--known') {
  console.log('# The reaches across tools/work/modules.txt that were in the code when R01 measured them: a line a file and what it reaches,\n# with its uses and the two modules. The lint fails a reach not listed here, or one used more times than its line holds (R20); one taken out of the code lowers the count\n# the lint prints. Moved only by the curator\'s commit (R01, D22). Made by node tools/work/modules.mjs --known.');
  for (const r of [...now.values()].sort((a, b) => a.key.localeCompare(b.key))) console.log(`${r.key}  ${r.uses}  ${r.from}>${r.to}`);
  await allSaid();
  process.exit(0);
}

if (args[0] === '--reaches') {
  const [, from, to] = args;
  for (const r of [...now.values()].filter((x) => x.from === from && (!to || x.to === to)).sort((a, b) => b.uses - a.uses)) console.log(`${pad(r.from + '>' + r.to, 16)} ${lpad(r.uses, 4)}  ${r.path.slice(boat.length)}:${r.lines.slice(0, 8).join(',')} ${r.kind} ${r.target}`);
  await allSaid();
  process.exit(0);
}

if (args[0] === '--assemblies') {
  const plan = readPlan(readFileSync(args[1] && !args[1].startsWith('--') ? path.resolve(args[1]) : path.join(root, 'tools', 'work', 'modules.txt'), 'utf8'), map);
  console.log(planText(planReport(files, map, plan), { crossingsOf: opt('--crossings'), into: opt('--into') }));
  await allSaid();
  process.exit(0);
}

if (args[0] && !args[0].startsWith('--')) {
  const base = args[0];
  const changed = [...new Set([...git('diff', '--name-only', base).split('\n'), ...git('ls-files', '--others', '--exclude-standard').split('\n')].filter(Boolean))];
  const by = new Map();
  for (const f of changed) {
    const m = moduleOf(f, map);
    if (m === null) continue;
    const k = m || '(in no row)';
    if (!by.has(k)) by.set(k, []);
    by.get(k).push(name(f));
  }
  console.log(`since ${/^[0-9a-f]{40}$/.test(base) ? base.slice(0, 10) : base}: ${changed.length} files changed`);
  for (const m of [...map.order, '(in no row)']) if (by.has(m)) console.log(`${pad(m + ':', 10)} ${by.get(m).length} (${by.get(m).slice(0, 8).join(', ')}${by.get(m).length > 8 ? ', ...' : ''})`);
  const touched = map.order.filter((m) => by.has(m));
  console.log(`modules touched: ${touched.join(', ') || 'none'}`);
  const layers = sorted(changed, readRows(readFileSync(path.join(root, 'tools', 'work', 'layers.txt'), 'utf8')));
  console.log(`layers touched: ${layers.touched.join(', ') || 'none'} (node tools/work/layers.mjs ${base} for their checks)`);
  await allSaid();
  process.exit(0);
}

const since = opt('--since');
const history = git('log', '--format=%x01%h %s', '--name-only', '--no-renames', ...(since ? [`--since=${since}`] : []), '--', boat + 'Scripts', boat + 'Editor', boat + 'Shaders');
const commits = [];
for (const block of history.split('\x01').slice(1)) {
  const [head, ...rest] = block.split('\n');
  const touched = rest.filter(codeFile);
  if (touched.length) commits.push({ head, files: touched });
}
const wide = 40;
const narrow = commits.filter((c) => c.files.length <= wide);
const churn = new Map();
for (const c of narrow) for (const f of c.files) churn.set(f, (churn.get(f) ?? 0) + 1);
const filesOfCommit = narrow.map((c) => new Set(c.files));
const together = (a, b) => filesOfCommit.reduce((n, s) => n + (s.has(a) && s.has(b) ? 1 : 0), 0);

const modulesOfCommit = narrow.map((c) => new Set(c.files.map((f) => moduleOf(f, map)).filter(Boolean)));
const game = (m) => !['tests', 'measure', 'editor'].includes(m);
const many = modulesOfCommit.filter((s) => [...s].filter(game).length > 1).length;

const lines = (p) => files.get(p).split('\n').length;
const mods = map.order;
const stat = new Map(mods.map((m) => [m, { files: 0, lines: 0, uses: new Map(), usedBy: new Map(), out: 0, outUses: 0, in: 0, inUses: 0, churn: 0 }]));
for (const [p] of files) { const m = moduleOf(p, map); if (!stat.has(m)) continue; stat.get(m).files++; stat.get(m).lines += lines(p); stat.get(m).churn += churn.get(p) ?? 0; }
const pairKeys = new Map();
for (const r of refs) {
  const k = `${r.path}|${r.kind}:${r.target}`;
  const pk = `${r.from}>${r.to}`;
  if (!pairKeys.has(pk)) pairKeys.set(pk, new Set());
  pairKeys.get(pk).add(k);
}
for (const [pk, set] of pairKeys) {
  const [a, b] = pk.split('>');
  stat.get(a).uses.set(b, set.size);
  stat.get(b).usedBy.set(a, set.size);
}
for (const r of now.values()) { stat.get(r.from).out++; stat.get(r.from).outUses += r.uses; stat.get(r.to).in++; stat.get(r.to).inUses += r.uses; }

console.log(`R01 module map: ${files.size} files (C# under Scripts and Editor, shaders), ${refs.length} references between modules, ${now.size} reaches the map does not allow (${[...now.values()].reduce((n, r) => n + r.uses, 0)} uses)`);
console.log(`history: ${commits.length} commits touching game code${since ? ' since ' + since : ''}; ${commits.length - narrow.length} touching over ${wide} files left out of churn and cost; of the rest, ${many} (${Math.round(100 * many / narrow.length)}%) touched more than one game module (not counting tests, measurers, the builder)`);
const known = readKnown(readFileSync(path.join(root, 'tools', 'work', 'modules-known.txt'), 'utf8'));
console.log(`listed in tools/work/modules-known.txt: ${known.size}; in the code and listed: ${[...now.keys()].filter((k) => known.has(k)).length}; new: ${[...now.keys()].filter((k) => !known.has(k)).length}`);
if (unmapped.length) console.log(`in no row of tools/work/modules.txt: ${unmapped.join(', ')}`);

console.log('\n## Each module: files, lines, commits that touched it; what it uses (distinct file and name pairs, ! where the map does not allow it); reaches out and in');
for (const m of mods) {
  const s = stat.get(m);
  const uses = [...s.uses].sort((a, b) => b[1] - a[1]).map(([t, n]) => `${allowed(map, m, t) ? '' : '!'}${t} ${n}`).join(', ');
  const by = [...s.usedBy].sort((a, b) => b[1] - a[1]).map(([t, n]) => `${allowed(map, t, m) ? '' : '!'}${t} ${n}`).join(', ');
  console.log(`${pad(m, 8)} ${lpad(s.files, 3)} files ${lpad(s.lines, 6)} lines ${lpad(s.churn, 4)} file-commits | reaches out ${s.out} (${s.outUses} uses), in ${s.in} (${s.inUses} uses)`);
  console.log(`           uses: ${uses || 'nothing'}`);
  console.log(`           used by: ${by || 'nobody'}`);
}

const edges = new Map(mods.map((m) => [m, new Set()]));
for (const pk of pairKeys.keys()) { const [a, b] = pk.split('>'); edges.get(a).add(b); }
console.log('\n## Cycles (modules that reach each other round a loop, every reference counted)');
for (const c of cycles(edges, mods)) console.log(`  ${c.length} modules in one knot: ${c.join(', ')}`);
console.log('  two-way pairs (distinct file and name pairs each way; the side the map does not allow marked !):');
const two = [];
for (let i = 0; i < mods.length; i++) for (let j = i + 1; j < mods.length; j++) {
  const a = mods[i], b = mods[j];
  const ab = pairKeys.get(`${a}>${b}`)?.size ?? 0, ba = pairKeys.get(`${b}>${a}`)?.size ?? 0;
  if (ab && ba) two.push(`    ${allowed(map, a, b) ? '' : '!'}${a}>${b} ${ab}, ${allowed(map, b, a) ? '' : '!'}${b}>${a} ${ba}`);
}
console.log(two.join('\n'));
const allowedEdges = new Map(mods.map((m) => [m, new Set([...edges.get(m)].filter((t) => allowed(map, m, t)))]));
const left = cycles(allowedEdges, mods);
console.log(`  cycles left with the reaches cut: ${left.length ? left.map((c) => c.join(', ')).join('; ') : 'none (the map is one way)'}`);

const costOf = (r) => (churn.get(r.path) ?? 0) + (churn.get(r.defined) ?? 0);
const show = (r) => `${pad(r.from + '>' + r.to, 15)} ${lpad(r.uses, 4)} uses  ${r.path.slice(boat.length)}:${r.lines.slice(0, 6).join(',')}${r.lines.length > 6 ? ',...' : ''}  ${r.kind} ${r.target} (${name(r.defined)})`;
console.log('\n## The twenty worst reaches by count (uses in the file)');
for (const r of [...now.values()].sort((a, b) => b.uses - a.uses).slice(0, 20)) console.log('  ' + show(r));
console.log('\n## The twenty worst reaches by cost (commits touching the reaching file plus the reached one; together: commits touching both)');
for (const r of [...now.values()].sort((a, b) => costOf(b) - costOf(a) || b.uses - a.uses).slice(0, 20)) console.log(`  ${lpad(costOf(r), 4)} (together ${lpad(together(r.path, r.defined), 3)})  ${show(r)}`);

console.log('\n## Module pairs by cost: reaches the map does not allow, grouped (reaches, uses; commits touching a reaching file; commits touching a reaching file and a reached one together)');
const pairs = new Map();
for (const r of now.values()) {
  const k = `${r.from}>${r.to}`;
  if (!pairs.has(k)) pairs.set(k, { reaches: 0, uses: 0, from: new Set(), to: new Set() });
  const p = pairs.get(k);
  p.reaches++; p.uses += r.uses; p.from.add(r.path); p.to.add(r.defined);
}
const pairRows = [...pairs].map(([k, p]) => {
  let touched = 0, both = 0;
  for (const s of filesOfCommit) {
    const a = [...p.from].some((f) => s.has(f));
    if (a) touched++;
    if (a && [...p.to].some((f) => s.has(f))) both++;
  }
  return { k, ...p, touched, both };
}).sort((a, b) => b.both - a.both || b.touched - a.touched);
for (const p of pairRows) console.log(`  ${pad(p.k, 16)} ${lpad(p.reaches, 3)} reaches ${lpad(p.uses, 4)} uses ${lpad(p.touched, 4)} commits ${lpad(p.both, 4)} together  (${[...p.from].map(name).slice(0, 4).join(', ')}${p.from.size > 4 ? ', ...' : ''} -> ${[...p.to].map(name).slice(0, 4).join(', ')}${p.to.size > 4 ? ', ...' : ''})`);

console.log('\n## Commits that touched two modules together (game code; the pairs most often changed in one commit)');
const co = new Map();
for (const s of modulesOfCommit) { const g = [...s].filter((m) => m !== 'tests').sort(); for (let i = 0; i < g.length; i++) for (let j = i + 1; j < g.length; j++) { const k = `${g[i]}+${g[j]}`; co.set(k, (co.get(k) ?? 0) + 1); } }
console.log('  ' + [...co].sort((a, b) => b[1] - a[1]).slice(0, 24).map(([k, n]) => `${k} ${n}`).join(', '));

const dir = mkdtempSync(path.join(tmpdir(), 'modules-'));
const attributes = path.join(dir, 'attributes');
writeFileSync(attributes, '*.cs diff=csharp\n*.shader diff=cpp\n*.hlsl diff=cpp\n*.compute diff=cpp\n');
let patch;
try { patch = git('-c', `core.attributesFile=${attributes}`, 'log', '--format=%x01%h %s', '-p', '-U0', '--no-renames', ...(since ? [`--since=${since}`] : []), '--', boat + 'Scripts', boat + 'Editor', boat + 'Shaders'); }
finally { rmSync(dir, { recursive: true, force: true }); }
const funcs = new Map();
const byHead = new Map(narrow.map((c, i) => [c.head, modulesOfCommit[i]]));
let head = null, file = null;
for (const row of patch.split('\n')) {
  if (row.startsWith('\x01')) { head = row.slice(1); file = null; continue; }
  if (row.startsWith('+++ ')) { file = row === '+++ /dev/null' ? null : row.slice(6); continue; }
  if (!row.startsWith('@@') || !file || !codeFile(file) || !byHead.has(head)) continue;
  const ctx = row.replace(/^@@[^@]*@@\s?/, '');
  const fn = /([A-Za-z_]\w*)\s*\(/.exec(ctx.replace(/^\s*(?:if|for|foreach|while|switch|return|new)\b.*$/, ''))?.[1] ?? (/\b(?:class|struct)\s+(\w+)/.exec(ctx)?.[1] ? `(${/\b(?:class|struct)\s+(\w+)/.exec(ctx)[1]} body)` : null);
  if (!fn || ['if', 'for', 'foreach', 'while', 'switch', 'return', 'new', 'catch', 'using', 'lock'].includes(fn)) continue;
  const k = `${file.slice(boat.length)} ${fn}`;
  if (!funcs.has(k)) funcs.set(k, { file, fn, commits: new Set(), tasks: new Set(), modules: new Map() });
  const e = funcs.get(k);
  if (e.commits.has(head)) continue;
  e.commits.add(head);
  for (const t of head.match(/\b[A-Z]{1,2}\d{2,3}\b/g) ?? []) e.tasks.add(t);
  for (const m of byHead.get(head)) if (m !== moduleOf(file, map) && m !== 'tests') e.modules.set(m, (e.modules.get(m) ?? 0) + 1);
}
console.log('\n## The functions most tasks edit (tasks named by the commits that changed it, commits; the other modules changed in a third or more of those commits; attributed by git\'s hunk headers, so approximate)');
for (const e of [...funcs.values()].sort((a, b) => b.tasks.size - a.tasks.size || b.commits.size - a.commits.size).slice(0, 20)) {
  const often = [...e.modules].filter(([, n]) => n * 3 >= e.commits.size).sort((a, b) => b[1] - a[1]).map(([m, n]) => `${m} ${n}`);
  console.log(`  ${lpad(e.tasks.size, 3)} tasks ${lpad(e.commits.size, 3)} commits  ${pad(e.file.slice(boat.length) + ' ' + e.fn, 52)} with: ${often.join(', ') || 'none that often'}`);
}

console.log('\n## Globals with several writers');
console.log('  shader globals written by two or more C# files:');
for (const [g, who] of [...globals].filter(([, w]) => w.size > 1).sort()) console.log(`    ${g}: ${[...who.keys()].map((p) => `${name(p)} (${moduleOf(p, map)})`).join(', ')}`);
console.log('  shader globals written in one module and read by shaders of others (global: writer module -> reader modules):');
const readers = new Map();
for (const r of refs) if (r.kind === 'global') { if (!readers.has(r.target)) readers.set(r.target, new Set()); readers.get(r.target).add(r.from); }
const wide2 = [...readers].filter(([, s]) => s.size >= 2).sort((a, b) => b[1].size - a[1].size);
console.log('    ' + wide2.map(([g, s]) => `${g} (${[...new Set([...globals.get(g).keys()].map((p) => moduleOf(p, map)))].join('/')} -> ${[...s].join(', ')})`).join('; '));
const settingWrites = new Map(), fieldWrites = new Map();
const { blanked } = await import('./rules/csharp.mjs');
const typeHome = new Map();
for (const [p, t] of files) if (p.endsWith('.cs')) for (const m of blanked(t).matchAll(/^(?:public |internal |static |sealed |abstract |partial )*(?:class|struct)\s+(\w+)/gm)) if (!typeHome.has(m[1])) typeHome.set(m[1], p);
for (const [p, t] of files) {
  if (!p.endsWith('.cs')) continue;
  const code = blanked(t);
  for (const m of code.matchAll(/\b(RenderSettings|QualitySettings|Physics|Application|Time)\.(\w+)\s*(?:[*/]?=(?![=>]))/g)) {
    const k = `${m[1]}.${m[2]}`;
    if (!settingWrites.has(k)) settingWrites.set(k, new Set());
    settingWrites.get(k).add(p);
  }
  for (const m of code.matchAll(/(?<![\w.])([A-Z]\w*)(?:\.(?:Instance|Mine))?\.([A-Za-z_]\w*)\s*(?:[+\-*/|&]?=(?![=>])|\+\+|--)/g)) {
    const home = typeHome.get(m[1]);
    if (!home || home === p) continue;
    const k = `${m[1]}.${m[2]}`;
    if (!fieldWrites.has(k)) fieldWrites.set(k, { home, by: new Set() });
    fieldWrites.get(k).by.add(p);
  }
}
console.log('  Unity\'s own settings written by our code (setting: files):');
for (const [k, s] of [...settingWrites].sort((a, b) => b[1].size - a[1].size)) console.log(`    ${k}: ${[...s].map((p) => `${name(p)} (${moduleOf(p, map)})`).join(', ')}`);
console.log('  a type\'s fields written from other modules\' files (field: owner module <- writing modules, files), two or more writing files:');
const fw = [...fieldWrites].map(([k, v]) => ({ k, home: moduleOf(v.home, map), by: [...v.by].filter((p) => moduleOf(p, map) !== moduleOf(v.home, map)) })).filter((x) => x.by.length >= 2);
for (const x of fw.sort((a, b) => b.by.length - a.by.length).slice(0, 30)) console.log(`    ${x.k}: ${x.home} <- ${[...new Set(x.by.map((p) => moduleOf(p, map)))].join(', ')} (${x.by.map(name).join(', ')})`);

console.log('\n## What the method does not see');
console.log(`  names defined in two modules and so not followed: ${[...ambiguous].map(([n, m]) => `${n} (${[...m].join('/')})`).join(', ') || 'none'}`);
console.log(`  uses dropped because the file has a member of that name and the use is not plainly a type: ${shadowed}`);
console.log('  not seen: extension methods (called as a member), reflection and GameObject.Find by a string, a component got by a base type or interface, materials and compute shaders found by a serialized field or Resources, a value passed through Unity\'s scene (a serialized reference set by the builder)');
