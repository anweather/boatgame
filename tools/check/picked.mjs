#!/usr/bin/env node
// The picked set (T97, T105): the core's test projects a change runs, read from the projects' own module rows (core/Tests.props, core/Tests.<Module>/, core/GameModules.props) and the path rows of tools/work/test-modules.txt, printed and run side by side; a file in no module runs them all; --check every file a project compiles selects that project.
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readMap } from '../work/rules/modules.mjs';
import { readTestMap, survey } from '../lib/picked.mjs';
import { longClasses, hashed, dotnetVersion, readRecord, writeRecord, pending, readTrxFolder, settle, slowest, timesOf, withTrx, recordFile } from '../lib/longpass.mjs';
import { check as checkProjects, checkSelects, layout, pickProjects, intersect, short, classesOf, restProject, isModuleProject } from '../lib/testprojects.mjs';
import { pickLong, longWhere } from '../lib/longreads.mjs';
import { developTip } from '../lib/branches.mjs';
import { longTests, namedBy } from '../lib/longnamed.mjs';

export const CityLook = ['unity/Assets/Boat/Scripts/City/', 'unity/Assets/Boat/Scripts/IslandMaker/City/', 'unity/Assets/Boat/Scenes/Modules/CityWorkbench.unity', 'unity/Assets/Boat/Scenes/Modules/CityTestGround.unity', 'core/Tests.Islandmaker/TestGroundTests.cs', 'core/Tests.Islandmaker/KitMeshTests.cs', 'core/Tests.Islandmaker/CityBuildingsTests.cs', 'core/Tests.Islandmaker/KindPictureTests.cs', 'core/Islands/KindPicture.cs', 'core/Islands/KitRaster.cs', 'tools/measure/city/', 'docs/design/cities/', '.claude/skills/city-kind/'];
export const CityLookProject = 'core/Tests.Islandmaker/Tests.Islandmaker.csproj';
export const isCityLook = (f) => CityLook.some((p) => f.startsWith(p));

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const usage = `node tools/check/picked.mjs [base] [--to <rev>] [--as <path,...>]   the test projects the change since base runs (base:
                                              origin/develop; --to: that commit, not the working tree; --as: as if
                                              only those paths changed), why, and the dotnet test line
  --run            run it (the projects side by side, then the smoke of any past a stop; nothing when none is picked);
                   the tools' tests too when tools/ or docs changed
  --long           the long ones in place of the plain ones (T122): of the picked projects, only the long test classes
                   that read a changed file (tools/lib/longreads.mjs: the files their types reach, a file at a time, and
                   what runs before them); a change to how the tests are built, all of a picked project's; everything,
                   the whole long set; with --run a class picked that runs no test fails the round
  --all            everything, whatever changed (with --long the whole long set, as the nightly runs it)
                   with --long (T128): a long class whose inputs' hash (the files it reads, its project and
                   how the tests are built) already passed on this machine (${recordFile}) is skipped and named;
                   --run records each class's result there
  --fresh          with --long: the record not read, every picked long class run (--all --long --fresh: everything)
  --smoke          also the smoke tests ([Category("Smoke")]) of every project not picked
  --again <old>    after a rebase from <old> onto base: only the projects both this change and the commits old..base pick
  --classes        the test classes of the picked projects, a line each
node tools/check/picked.mjs --check       every file a test project compiles selects that project, and the test projects'
                                              own check (tools/check/test-projects.mjs --check)
node tools/check/picked.mjs --slowest [20] <folder or .trx ...>   the slowest tests of a run's results (T122), a table: the
                                              long set's are in .cache/long-runs/<when>/ after --long --run
node tools/check/picked.mjs --stops <run>/*.trx   the stops one could set (tools/work/test-modules.txt), with the seconds of
                                              tests each cuts, from a run's results (dotnet test core --logger trx)`;
const args = process.argv.slice(2);
const opt = (n) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : undefined; };

export function load(at = root, testMap = path.join(at, 'tools/work/test-modules.txt')) {
  const read = (f) => (existsSync(path.join(at, f)) ? readFileSync(path.join(at, f), 'utf8') : null);
  const tracked = execFileSync('git', ['-C', at, 'ls-files', '--cached', '--others', '--exclude-standard'], { encoding: 'utf8', maxBuffer: 1 << 28 }).split('\n').filter((f) => f && existsSync(path.join(at, f)));
  const map = readMap(read('tools/work/modules.txt'));
  const s = survey({ tracked, read, map });
  const projects = new Set(tracked.filter(isModuleProject).map((p) => p.split('/').pop().replace(/\.csproj$/, '')));
  const tm = readTestMap(readFileSync(testMap, 'utf8'), new Set(map.order), projects);
  return { map, s, tm, tracked, read, exists: (f) => existsSync(path.join(at, f)), now: read };
}

export function shown(rev, at = root) {
  return (f) => { try { return execFileSync('git', ['-C', at, 'show', `${rev}:${f}`], { encoding: 'utf8', maxBuffer: 1 << 28, stdio: ['ignore', 'pipe', 'ignore'] }); } catch { return null; } };
}

export function changedSince(base, to, at = root) {
  const g = (...a) => execFileSync('git', ['-C', at, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
  const diff = to ? g('diff', '--name-only', '--no-renames', base, to) : g('diff', '--name-only', '--no-renames', base) + g('ls-files', '--others', '--exclude-standard');
  return [...new Set(diff.split('\n').filter(Boolean))];
}

export function slnf(projects, name, at = root) {
  mkdirSync(path.join(at, 'core', 'obj'), { recursive: true });
  const file = path.join(at, 'core', 'obj', name);
  writeFileSync(file, JSON.stringify({ solution: { path: '../Boat.Core.sln', projects: projects.map((p) => p.slice('core/'.length)) } }, null, 2) + '\n');
  return path.relative(at, file).replace(/\\/g, '/');
}

export function longLines(lr, all) {
  if (lr.everything) return [['test', 'core', '--settings', 'core/Tests/long.runsettings']];
  const out = [];
  const target = (ps, name) => (ps.length === all.length ? 'core' : ps.length === 1 ? ps[0] : slnf(ps, name));
  if (lr.whole.length) out.push(['test', target(lr.whole, 'long.slnf'), '--settings', 'core/Tests/long.runsettings']);
  const ps = [...new Set(lr.classes.map((x) => x.p))];
  if (ps.length) out.push(['test', target(ps, 'long-classes.slnf'), '--', longWhere(lr.classes.map((x) => x.c))]);
  return out;
}

export function lines(r, all, { long = false, smoke = [] } = {}) {
  const settings = long ? ['--settings', 'core/Tests/long.runsettings'] : [];
  const out = [];
  if (r.projects.length === all.length) out.push(['test', 'core', ...settings]);
  else if (r.projects.length === 1) out.push(['test', r.projects[0], ...settings]);
  else if (r.projects.length) out.push(['test', slnf(r.projects, 'picked.slnf'), ...settings]);
  const past = [...new Set([...r.smoke, ...smoke])].filter((p) => !r.projects.includes(p));
  if (past.length && !long) out.push(['test', past.length === 1 ? past[0] : slnf(past, 'smoke.slnf'), '--filter', 'TestCategory=Smoke&TestCategory!=Long']);
  return out;
}

const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
if (isMain) main();

function main() {
  if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
  const ctx = load();
  const L = layout(ctx);
  const all = [...L.projects.keys(), ...(L.restTests.length ? [restProject] : [])];
  if (args.includes('--check')) {
    const problems = [...ctx.tm.problems, ...checkProjects(ctx), ...checkSelects({ ...ctx, layout: L })];
    for (const p of problems) console.log(p);
    console.log(problems.length ? `${problems.length} problems` : `the test projects hold: ${L.projects.size} projects${L.restTests.length ? ` and the rest (${L.restTests.length} files)` : ''}, every file each compiles selects it, ${ctx.tm.stops.size} stops set`);
    process.exit(problems.length ? 1 : 0);
  }
  if (args.includes('--stops')) { stops(ctx, L); process.exit(0); }
  if (args.includes('--slowest')) { slowestTable(); process.exit(0); }
  const base = args.find((a, i) => !a.startsWith('--') && !['--to', '--as', '--again'].includes(args[i - 1])) ?? developTip;
  const to = opt('--to');
  const as = opt('--as');
  const changed = as ? as.split(',').filter(Boolean) : changedSince(base, to);
  const asked = { ...ctx, layout: L, before: as ? () => null : shown(base), ...(to ? { now: shown(to) } : {}) };
  let r = pickProjects(changed, asked);
  if (args.includes('--all')) r = { everything: '--all', projects: all, smoke: [], why: [...r.why, '--all: everything'] };
  if (!r.everything && changed.length && changed.every(isCityLook)) {
    r = { everything: null, projects: [CityLookProject], smoke: [], why: [...r.why, `all ${changed.length} files are the city's look (T111, the user's rule: ${CityLook.join(', ')}): ${short(CityLookProject)}, the lint and the kind's pictures (tools/measure/city/kit.mjs); not the scripted runs, the two-player runs, the guards or the golden views`] };
  }
  console.log(as ? `as if ${changed.length} files changed` : `since ${base}${to ? ` to ${to}` : ''}: ${changed.length} files changed`);
  for (const w of r.why) console.log(`  ${w}`);
  const old = opt('--again');
  if (old) {
    const came = changedSince(old, base);
    const theirs = pickProjects(came, { ...ctx, layout: L, before: shown(old), now: shown(base) });
    const both = new Set(intersect(r, theirs));
    console.log(`again after ${old}..${base} (${came.length} files): ${theirs.everything ? 'they move everything' : `they run ${[...theirs.projects, ...theirs.smoke].map(short).join(', ') || 'nothing'}`}`);
    r = { everything: null, projects: r.projects.filter((p) => both.has(p)), smoke: r.smoke.filter((p) => both.has(p)), why: r.why };
  }
  if (args.includes('--classes')) { for (const c of classesOf(r.projects, L, ctx.s)) console.log(c); process.exit(0); }
  if (r.everything) console.log(`everything: ${r.everything}`);
  console.log(`test projects: ${r.projects.length} of ${all.length}${r.projects.length && r.projects.length < all.length ? ` (${r.projects.map(short).join(', ')})` : ''}`);
  if (r.smoke.length) console.log(`past a stop, the smoke only: ${r.smoke.map(short).join(', ')}`);
  const extra = args.includes('--smoke') ? all.filter((p) => !r.projects.includes(p)) : [];
  const long = args.includes('--long');
  const lr = long ? pickLong(changed, r, asked) : null;
  if (lr && !lr.everything) {
    for (const w of lr.why) console.log(`  long: ${w}`);
    console.log(`long tests: ${lr.whole.length ? `every one of ${lr.whole.map(short).join(', ')}` : ''}${lr.whole.length && lr.classes.length ? '; and ' : ''}${lr.classes.length ? `${lr.classes.length} classes (${lr.classes.map((x) => x.c).join(', ')})` : ''}${!lr.whole.length && !lr.classes.length ? 'none reads a changed file' : ''}`);
  }
  let runs = long ? longLines(lr, all) : lines(r, all, { smoke: extra });
  let ran = null;
  if (long) {
    const candidates = lr.everything ? longClasses(ctx, L) : [...longClasses(ctx, L, lr.whole), ...lr.classes];
    const fresh = args.includes('--fresh');
    const { run, skipped } = pending(hashed(candidates, ctx, L, asked.now, dotnetVersion()), readRecord(root), fresh);
    ran = run;
    if (skipped.length) {
      console.log(`long: ${skipped.length} of ${candidates.length} classes skipped, each passed on this machine with the same inputs (${recordFile}; --fresh runs them): ${skipped.map((x) => `${x.c} (${x.at.slice(0, 16).replace('T', ' ')})`).join(', ')}`);
      runs = run.length ? longLines({ everything: null, whole: [], classes: run.map(({ c, p }) => ({ c, p })) }, all) : [];
    } else if (candidates.length) console.log(`long: none of the ${candidates.length} classes passed on this machine with these inputs${fresh ? ' (--fresh: the record not read)' : ''}`);
  }
  for (const l of runs) console.log(`run: dotnet ${l.map((a) => (/[|&!~ ]/.test(a) ? `"${a}"` : a)).join(' ')}`);
  if (!runs.length) console.log(long ? 'run: no long class: every one picked passed on this machine with the same inputs, or none reads a changed file (dotnet build core still proves it compiles)' : 'run: no core test (dotnet build core still proves it compiles)');
  const tools = changed.some((f) => f.startsWith('tools/') || f.endsWith('.md'));
  if (tools) console.log('and: node --test "tools/**/*.test.mjs"');
  if (!args.includes('--run')) process.exit(0);
  let failed = 0;
  const dotnet = process.env.DOTNET ?? 'dotnet';
  const trx = path.join(root, '.cache', 'long-runs', new Date().toISOString().replace(/[:.]/g, '-'));
  for (const l of runs) failed |= spawnSync(dotnet, ran ? withTrx(l, trx) : l, { cwd: root, stdio: 'inherit' }).status !== 0;
  if (ran && runs.length) {
    const record = readRecord(root);
    const said = settle(record, ran, readTrxFolder(trx), !failed);
    if (said.empty.length) failed = 1;
    if (!to) writeRecord(root, record);
    console.log(`long: ${to ? 'not recorded (--to)' : `recorded in ${recordFile}`}: ${said.passed.length} passed${said.failed.length ? `, ${said.failed.length} failed (${said.failed.join(', ')})` : ''}${said.unknown.length ? `, ${said.unknown.length} not seen in the results (${said.unknown.join(', ')})` : ''}`);
    if (said.empty.length) console.log(`long: FAILED: ${said.empty.length} picked by a name that ran no test (${said.empty.join(', ')}): the class holds no long test, or its tests carry another name`);
  }
  if (!runs.length) failed |= spawnSync(dotnet, ['build', 'core', '-nologo', '-v', 'q'], { cwd: root, stdio: 'inherit' }).status !== 0;
  if (tools) failed |= spawnSync(process.execPath, ['--test', 'tools/**/*.test.mjs'], { cwd: root, stdio: 'inherit' }).status !== 0;
  if (!long) {
    const named = namedBy(longTests((f) => { try { return readFileSync(path.join(root, f), 'utf8'); } catch { return null; } }), changed);
    console.log(named.length ? `long tests that name the change, not run here: ${named.map((x) => x.c).join(', ')}; node tools/check/long.mjs ${as ? `--as ${as} ` : ''}--run runs them` : 'long tests that name the change: none');
  }
  process.exit(failed ? 1 : 0);
}

function slowestTable() {
  const n = Number(opt('--slowest')) || 20;
  const files = args.filter((a) => a.endsWith('.trx'));
  for (const d of args.filter((a) => !a.startsWith('--') && !a.endsWith('.trx') && a !== String(n) && existsSync(a))) files.push(...readdirSync(d).filter((x) => x.endsWith('.trx')).map((x) => path.join(d, x)));
  const all = files.map((f) => timesOf(readFileSync(f, 'utf8')));
  const total = all.flat().reduce((a, t) => a + t.seconds, 0);
  console.log(`| # | test | seconds | outcome |\n|---|---|---|---|`);
  slowest(all, n).forEach((t, i) => console.log(`| ${i + 1} | ${t.test} | ${t.seconds.toFixed(1)} | ${t.outcome} |`));
  console.log(`${all.flat().length} tests in ${files.length} result files, ${Math.round(total)} s summed (the projects run side by side, so the wall time is less)`);
}

export function secondsOf(files) {
  const out = {};
  for (const f of files) {
    const x = readFileSync(f, 'utf8');
    const dll = (x.match(/storage="[^"]*[\\/]([^\\/"]+)\.dll"/i) ?? [])[1];
    if (!dll) continue;
    const name = dll.toLowerCase() === 'boat.rest.tests' ? 'the rest' : dll.replace(/^tests\.(\w)/i, (_, c) => `Tests.${c.toUpperCase()}`);
    for (const m of x.matchAll(/<UnitTestResult [^>]*duration="(\d+):(\d+):([\d.]+)"/g)) out[name] = (out[name] ?? 0) + +m[1] * 3600 + +m[2] * 60 + +m[3];
  }
  return out;
}

function stops(ctx, L) {
  const seconds = secondsOf(args.filter((a) => a.endsWith('.trx')));
  const { map } = ctx;
  const ring = new Set();
  console.log('a change in   runs (seconds of tests, summed)                 the stop that could be set, what it cuts and risks');
  for (const m of map.order) {
    const using = [...L.projects].filter(([, r]) => r.modules.some((x) => x.module === m));
    if (!using.length) continue;
    const own = using.filter(([, r]) => r.module === m || map.uses.get(r.module)?.has(m) || map.uses.get(r.module)?.has('*'));
    const past = using.filter(([p]) => !own.some(([q]) => q === p));
    const sum = (list) => list.reduce((a, [p]) => a + (seconds[short(p)] ?? 0), 0);
    if (past.length) ring.add(m);
    console.log(`${m.padEnd(12)} ${using.map(([p]) => short(p)).join(' ').slice(0, 46).padEnd(46)} ${Math.round(sum(using))} s`);
    if (past.length) console.log(`${''.padEnd(12)}   stop ${m} ${past.map(([p]) => short(p)).join(' ')}: cuts ${Math.round(sum(past))} s to their smoke; a fault in ${m} only their tests see waits for the whole set after the push`);
  }
}
