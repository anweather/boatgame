#!/usr/bin/env node
// The slow checks, all by one command (#625): the core's long test classes whose answer can be another since they last passed here (tools/lib/longran.mjs: by what each ran), cut into parts by their kept times (tools/check/slow-times.txt), a process each side by side on all cores, the likeliest to fail first; it ends with one page of what is red (.cache/slow/page.md) and keeps what passed in the pass record.
import { execFileSync, spawn, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { load, shown, changedSince } from './picked.mjs';
import { layout, pickProjects, restProject } from '../lib/testprojects.mjs';
import { longClasses, hashed, dotnetVersion, readRecord, writeRecord, readTrx, timesOf } from '../lib/longpass.mjs';
import { pickLong } from '../lib/longreads.mjs';
import { keptOf, movedSince, readRan, treeOf, worldOf } from '../lib/longran.mjs';
import { developTip } from '../lib/branches.mjs';
import { timesFile, readTimes, writeTimes, headOf, partsOf, whereOf, inOrder, nextFor, lasting, toRun, limitOf, pageOf, redOf, workByGroup } from '../lib/slowrun.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const usage = `node tools/check/slow.mjs [base]     the long test classes that can come out otherwise since they last passed here, by the
                                     files each ran; of those that never passed here, the ones that read a file changed
                                     since base (origin/develop); run side by side, the likeliest to fail first; ends with
                                     one page of what is red
  --plan         say what would run and how long, run nothing
  --week         also every class that has not passed here for a week
  --all          also every class that has never passed here
  --fresh        those asked for, though they passed with the same files
  --only <a,b>   these classes, whatever changed
  --first-red    stop at the first red
  --cores <n>    how many cores to fill (all of them)
  --most <s>     cut a class longer than this into parts (240)
  --whole        cut no class into parts
  --keep-times   write the times seen into ${timesFile}`;
const args = process.argv.slice(2);
const has = (n) => args.includes(n);
const valued = ['--only', '--cores', '--most'];
const opt = (n) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : undefined; };
if (has('--help') || has('-h')) { console.log(usage); process.exit(0); }

const cores = Number(opt('--cores')) || os.cpus().length;
const most = has('--whole') ? Infinity : Number(opt('--most')) || 240;
const dotnet = process.env.DOTNET ?? 'dotnet';
const base = args.find((a, i) => !a.startsWith('--') && !valued.includes(args[i - 1])) ?? developTip;
const list = (n) => opt(n)?.split(',').filter(Boolean);
const minutes = (s) => `${(s / 60).toFixed(1)} min`;

const folder = path.join(root, '.cache', 'slow');
const ctx = load();
const L = layout(ctx);
const only = list('--only');
const changed = changedSince(base);
const asked = { ...ctx, layout: L, before: shown(base) };
const r = pickProjects(changed, asked);
const lr = pickLong(changed, r, asked);
const timesText = existsSync(path.join(root, timesFile)) ? readFileSync(path.join(root, timesFile), 'utf8') : '';
const times = readTimes(timesText);
const record = readRecord(root);
const classes = hashed(longClasses(ctx, L), ctx, L, ctx.now, dotnetVersion());
const unknown = (only ?? []).filter((c) => !classes.some((x) => x.c === c));
if (unknown.length) { console.log(`no long test class called ${unknown.join(', ')}`); process.exit(2); }
const whole = new Set(lr.whole);
const readsWhy = new Map(lr.classes.map((y) => [y.c, lr.why.find((w) => w.startsWith(`${y.c}: `))?.slice(y.c.length + 2) ?? 'it reads a changed file']));
const picked = new Map((only ?? classes.map((x) => x.c)).map((c) => [c, classes.find((x) => x.c === c)])
  .map(([c, x]) => [c, only ? 'asked for' : lr.everything ?? (whole.has(x.p) ? 'how its tests are built' : readsWhy.get(c))]).filter(([, why]) => why));
const world = worldOf(ctx, L, dotnetVersion());
const trees = new Map();
const treeAt = (id) => { if (!trees.has(id)) { const f = path.join(folder, 'trees', `${id}.json`); trees.set(id, existsSync(f) ? JSON.parse(readFileSync(f, 'utf8')) : null); } return trees.get(id); };
const those = only ? classes.filter((x) => only.includes(x.c)) : classes;
const { run, skipped, due } = toRun({ classes: those, picked, record, moved: (x, kept) => movedSince(x, kept, treeAt(kept.tree), world), all: has('--all'), weekly: has('--week'), fresh: has('--fresh') || !!only });
const whyOf = (c) => run.find((x) => x.c === c)?.why ?? '';
const known = (c) => ({ found: times.get(c)?.found, red: !!record.red?.[c], changedItself: changed.includes(classes.find((x) => x.c === c).file) });
const parts = inOrder(run.flatMap((x) => partsOf(x, times.get(x.c), most)), known);

console.log(`${changed.length} files changed since ${base}; ${classes.length} long classes`);
if (skipped.length) console.log(`${skipped.length} passed here and nothing they ran has changed since: not run again (--fresh runs them)`);
if (due.length) console.log(`${due.length} others have not passed here for a week, or never, about ${minutes(lasting(due.flatMap((x) => partsOf(x, times.get(x.c), most)), cores))}: --week runs them too`);
console.log(`to run: ${run.length} classes in ${parts.length} parts on ${cores} cores, about ${minutes(lasting(parts, cores))}`);
if (has('--plan')) {
  for (const x of parts) console.log(`  ${x.c}${x.only ? ` (${x.only.join(', ')})` : x.but.length ? ' (the rest of it)' : ''}, ${Math.round(x.seconds)} s${whyOf(x.c) ? `: ${whyOf(x.c)}` : ''}`);
  process.exit(0);
}

const results = path.join(folder, 'results');
rmSync(results, { recursive: true, force: true });
mkdirSync(results, { recursive: true });
const pageFile = path.join(folder, 'page.md');
const commit = execFileSync('git', ['-C', root, 'log', '-1', '--format=%h %s'], { encoding: 'utf8' }).trim();
const started = Date.now();
const red = [], green = [], waiting = [...parts], running = [];
let stopped = false;

const dllOf = (p) => {
  const at = path.join(root, path.dirname(p), 'bin', 'Debug', 'net8.0');
  const name = (readFileSync(path.join(root, p), 'utf8').match(/<AssemblyName>([^<]+)</) ?? [])[1] ?? path.basename(p, '.csproj');
  return path.join(at, `${name}.dll`);
};

function build() {
  const projects = [...new Set(run.map((x) => x.p))];
  const inSolution = readFileSync(path.join(root, 'core/Boat.Core.sln'), 'utf8').replace(/\\/g, '/');
  const inside = projects.filter((p) => inSolution.includes(p.slice('core/'.length)));
  const targets = [...(inside.length ? ['core'] : []), ...projects.filter((p) => !inside.includes(p))];
  for (const t of targets) {
    if (spawnSync(dotnet, ['build', t, '-nologo', '-v', 'q', '-clp:ErrorsOnly'], { cwd: root, stdio: 'inherit' }).status !== 0) {
      writeFileSync(pageFile, `# The slow checks on ${commit}\n\n**It does not build**, so nothing was run: \`dotnet build ${t}\`\n`);
      console.log(readFileSync(pageFile, 'utf8'));
      process.exit(1);
    }
  }
}

const page = () => pageOf({ red, green, left: [...waiting, ...running], skipped, due, took: (Date.now() - started) / 1000, stopped, commit });

function start(part, n) {
  return new Promise((done) => {
    const trx = `${n}.trx`;
    const line = ['test', dllOf(part.p), '--logger', `trx;LogFileName=${trx}`, '--results-directory', results, '--', `NUnit.Where=${whereOf(part)}`];
    const env = { DOTNET_gcServer: '0', ...process.env, BOAT_WHAT_RAN: path.join(results, `${n}.ran`) };
    part.command = `dotnet test ${part.p} -- "NUnit.Where=${whereOf(part)}"`;
    part.why = whyOf(part.c);
    const timed = process.platform !== 'win32';
    const child = timed
      ? spawn('bash', ['-c', 'TIMEFORMAT="work %U %S"; time "$@"', 'bash', dotnet, ...line], { cwd: root, env, detached: true, stdio: ['ignore', 'pipe', 'pipe'] })
      : spawn(dotnet, line, { cwd: root, env, stdio: ['ignore', 'pipe', 'pipe'] });
    const from = Date.now();
    let said = '', late = false;
    const hear = (d) => { said = (said + d).slice(-20000); };
    child.stdout.on('data', hear);
    child.stderr.on('data', hear);
    part.group = child.pid;
    part.seen = 0;
    part.stop = () => { try { timed ? process.kill(-child.pid, 'SIGKILL') : child.kill(); } catch { return; } };
    const alarm = setTimeout(() => { late = true; part.stop(); }, limitOf(part) * 1000);
    child.on('close', (status) => {
      clearTimeout(alarm);
      const file = path.join(results, trx);
      const text = existsSync(file) ? readFileSync(file, 'utf8') : '';
      const work = said.match(/work ([\d.]+) ([\d.]+)/);
      part.wall = (Date.now() - from) / 1000;
      part.work = work ? Math.max(+work[1] + +work[2], part.seen) : part.wall;
      part.tests = text ? redOf(text) : [];
      part.count = [...readTrx(text).values()].reduce((a, x) => a + x.passed + x.failed + x.skipped, 0);
      part.times = timesOf(text);
      part.ran = existsSync(env.BOAT_WHAT_RAN) ? readRan(readFileSync(env.BOAT_WHAT_RAN, 'utf8')) : null;
      part.ok = status === 0 && part.count > 0 && !part.tests.length;
      part.said = late ? `Stopped after ${minutes(part.wall)}; it is known to take ${minutes(part.seconds)}.`
        : status === 0 && !part.count ? 'It ran no test: the class holds no long test, or its tests carry another name.' : said.trim().split('\n').slice(-12).join('\n');
      done(part);
    });
  });
}

function keep(x) {
  const mine = parts.filter((y) => y.c === x.c);
  if (!mine.every((y) => 'ok' in y)) return;
  record.red ??= {};
  if (mine.every((y) => y.ok)) {
    const ran = mine.every((y) => y.ran) ? keptOf(classes.find((y) => y.c === x.c), [...new Set(mine.flatMap((y) => y.ran))], world, tree) : {};
    record.classes[x.c] = { hash: classes.find((y) => y.c === x.c).hash, at: new Date().toISOString(), project: x.p, tests: mine.reduce((a, y) => a + y.count, 0), ...ran };
    delete record.red[x.c];
  } else {
    delete record.classes[x.c];
    record.red[x.c] = new Date().toISOString();
  }
  writeRecord(root, record);
}

function keepTimes(x) {
  const mine = parts.filter((y) => y.c === x.c);
  if (!mine.every((y) => 'ok' in y) || mine.some((y) => !y.count)) return;
  const was = times.get(x.c);
  const methods = new Map();
  for (const t of mine.flatMap((y) => y.times)) {
    const m = t.test.split('.')[1]?.match(/^\w+/)?.[0];
    if (m) methods.set(m, (methods.get(m) ?? 0) + t.seconds);
  }
  const sum = (k) => mine.reduce((a, y) => a + y[k], 0);
  times.set(x.c, { wall: sum('wall'), work: sum('work'), found: was?.found ?? 0, together: was?.together ?? false, why: was?.why ?? '', methods });
  writeFileSync(path.join(root, timesFile), writeTimes(headOf(timesText), times));
}

function look() {
  if (process.platform === 'win32') return;
  const groups = workByGroup(execFileSync('ps', ['-axo', 'pgid=,time='], { encoding: 'utf8' }));
  for (const x of running) x.seen = Math.max(x.seen, groups.get(x.group) ?? 0);
}

build();
const tree = treeOf(world);
mkdirSync(path.join(folder, 'trees'), { recursive: true });
writeFileSync(path.join(folder, 'trees', `${tree.id}.json`), JSON.stringify(tree.files));
setInterval(look, 2000).unref();
let n = 0;
while (waiting.length || running.length) {
  for (let x = stopped ? null : nextFor(waiting, running, cores); x; x = nextFor(waiting, running, cores)) {
    waiting.splice(waiting.indexOf(x), 1);
    running.push(x);
    x.done = start(x, n++);
  }
  if (!running.length) break;
  const x = await Promise.race(running.map((y) => y.done));
  running.splice(running.indexOf(x), 1);
  (x.ok ? green : red).push(x);
  keep(x);
  if (has('--keep-times')) keepTimes(x);
  if (!x.ok && has('--first-red')) { stopped = true; for (const y of running.splice(0)) { y.stop(); waiting.push(y); } }
  console.log(`${x.ok ? 'green' : 'RED  '} ${x.c}${x.only ? ` (${x.only.length} of its tests)` : x.but.length ? ' (the rest)' : ''} ${Math.round(x.wall)} s, ${Math.round(x.work)} s of work, ${x.count} tests${x.ok ? '' : `: ${x.tests.map((t) => t.test).join(', ') || 'did not finish'}`}`);
  writeFileSync(pageFile, page());
}
const wanted = new Set(Object.values(record.classes).map((k) => `${k.tree}.json`));
for (const f of readdirSync(path.join(folder, 'trees'))) if (!wanted.has(f)) rmSync(path.join(folder, 'trees', f));
writeFileSync(pageFile, page());
console.log(`\n${page()}\nThis page: ${path.relative(root, pageFile)}`);
process.exit(red.length ? 1 : 0);
