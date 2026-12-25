#!/usr/bin/env node
// The nightly run (T42): unattended on the PC, in its own clone of origin/develop (C:\Users\Andrew\Nightly\boatgame, never a builder's), only when there were changes since the last night (commits touching more than docs/; --force runs it anyway): the clone reset to the tip, its own Editor opened, a build, then the guards, the playthrough of the problem areas filmed, the golden views, the quick scripted run twice (failing if the two differ, B400), every class of the Editor's tests, two players (three at the dock are a guard), the frame rate, the core's plain and long sets, the planted faults and the errors in every game's log, each step with a deadline, then every red check once more alone (#1551); a report folder a night (C:\Users\Andrew\Nightly\<date>\index.html: what failed, what did not run and what failed at random first, each stop's film beside last night's, the views that moved, the numbers against last night's, the commits since) and a line in summary.md. Takes the graphics lock (waiting at most an hour for a builder's work, else the night is skipped and says so) for its stages with Unity in them and lets it go before the hours without (#1669), and leaves nothing running.
import { execFileSync, spawn } from 'node:child_process';
import { appendFileSync, cpSync, existsSync, mkdirSync, mkdtempSync, readFileSync, unlinkSync, writeFileSync } from 'node:fs';
import { homedir, tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { holder, stale, lockFile } from '../lib/lock.mjs';
import { report, summaryLine, nightData, nightOf, gitChanges, benchRows, checksOf, bisectPlan, bisectHtml, listedGuards, editorsOf, lineFault, desktopHolder, desktopLockFile } from '../lib/nightly.mjs';
import { stageList, stepNames, whyNotRun } from '../lib/nightstages.mjs';
import { editorKeeper, flakesDue, lockKeeper, openFlakeIssues, readFlakes, runNight, settle } from '../lib/nightrun.mjs';
import { madeUpNight } from '../lib/madeupnight.mjs';
import { linesFile, loadLines } from '../lib/benchlines.mjs';
import { developBranch } from '../lib/branches.mjs';

const usage = `node tools/make/nightly.mjs [--force] [--home <folder>] [--only ${stepNames(false).join(',')}] [--no-fetch] [--prepare]
node tools/make/nightly.mjs --after-batch [--branch <b>] [--only ${stepNames(true).join(',')}] [--guards a,b] [--force] [--fresh]
node tools/make/nightly.mjs --dry-run [<made-up night.json>] [--out <folder>]
    the nightly run (T42); started by Windows Task Scheduler at 03:00 (node tools/make/nightly-install.mjs).
    --after-batch (T64): the slow set on the tip after a batch's push (the Editor's tests, every class, T96; the core's long set, every guard, the full
    scripted run, the golden views, two and three players, and three rounds of the frame rate only when no other
    clone's tool has held the graphics lock in the last ten minutes; no playthrough films), taking the graphics lock a
    step at a time (a guard at a time) so a builder's tools take their turn; names, for each check that fails, the
    commits since that check last passed here and the bisect command over them. Skipped with a line when one is
    already running. --branch runs another branch's tip (a scratch branch, to try it).
    --prepare only makes the clone (and copies the robot figure into it) and sets it to the tip, so the scheduler
    starts the tip's own nightly.mjs
    --fresh (T128) runs every long core test; without it the long step skips each class that passed in this clone on the
    same inputs (tools/check/picked.mjs --all --long, its record .cache/long-passed.json, which the clone's clean keeps).
    A stage that cannot run in the time or the state it is given is "did not run", with why, never a failure. Each red check
    runs once more, alone, at the end: passing then it is a line in <home>/flakes.txt (three in 14 days open an issue with a
    date); failing again it is red the first night and "known already" after, until it passes (<home>/checks.json); on
    another branch's run it runs once on develop too, and only what passes there is the branch's.
    --dry-run settles a made-up night (tools/lib/fixtures/nightly/made-up.json) and prints its summary line; it runs no check,
    opens no issue and touches nothing of the nightly's.
    --force runs even with no new commits since the last night; --only runs those steps alone (with build among them for a
    new build), for trying it by hand; the report goes in <home>/<date>/ (default C:\\Users\\Andrew\\Nightly)`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const here = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
if (args.includes('--dry-run')) {
  const given = flag('--dry-run');
  const file = given && !given.startsWith('--') ? given : path.join(here, 'tools', 'lib', 'fixtures', 'nightly', 'made-up.json');
  const into = path.resolve(flag('--out', null) ?? mkdtempSync(path.join(tmpdir(), 'nightly-dry-')));
  console.log((await madeUpNight(JSON.parse(readFileSync(file, 'utf8')), into)).said.join('\n'));
  process.exit(0);
}
const home = path.resolve(flag('--home', path.join(homedir(), 'Nightly')));
const clone = path.join(home, 'boatgame');
const branch = flag('--branch', developBranch);
const afterBatch = args.includes('--after-batch');
const only = flag('--only', null)?.split(',');
const wanted = (step) => !only || only.includes(step);
const started = new Date();
const night = flag('--night', null) ?? nightOf(started, (n) => existsSync(path.join(home, n, 'index.html')));
const out = path.join(home, night);
const lastFile = path.join(home, 'last.json');
const summary = path.join(home, 'summary.md');
const runningFile = path.join(home, 'clone.running');
const passesFile = path.join(home, 'passes.json');
const checksFile = path.join(home, 'checks.json');
const flakesFile = path.join(home, 'flakes.txt');
mkdirSync(args.includes('--prepare') ? home : out, { recursive: true });
const logFile = args.includes('--prepare') ? path.join(home, 'prepare.log') : path.join(out, 'nightly.log');
const say = (l) => { const t = `${new Date().toTimeString().slice(0, 8)} ${l}`; console.log(t); appendFileSync(logFile, `${t}\n`); };
const git = (...a) => execFileSync('git', a, { cwd: clone, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] }).trim();
const node = process.execPath;

function run(label, script, a, options = {}) {
  return runCommand(label, node, [path.join(options.cwd ?? clone, 'tools', script), ...a], `node tools/${script} ${a.join(' ')}`, options);
}

function runCommand(label, exe, a, shown, { timeoutMinutes = 30, log = null, cwd = clone } = {}) {
  return new Promise((resolve) => {
    const t0 = Date.now();
    say(`${label}: ${shown}`);
    const child = spawn(exe, a, { cwd, env: { ...process.env }, windowsHide: true });
    let text = '';
    const keep = (d) => { text += d; if (log) appendFileSync(log, d); };
    child.stdout.on('data', keep);
    child.stderr.on('data', keep);
    const timer = setTimeout(() => { text += `\n(stopped after ${timeoutMinutes} min)`; try { execFileSync('taskkill', ['/PID', String(child.pid), '/T', '/F'], { stdio: 'ignore' }); } catch { child.kill('SIGKILL'); } }, timeoutMinutes * 60000);
    const closed = new Promise((r) => child.on('close', r));
    child.on('exit', async (code) => {
      clearTimeout(timer);
      await Promise.race([closed, new Promise((r) => setTimeout(r, 2000))]);
      const minutes = (Date.now() - t0) / 60000;
      const not = whyNotRun({ code: code ?? 1, text });
      say(`${label}: ${not ? `did not run: ${not}` : `exit ${code}`}, ${minutes.toFixed(1)} min`);
      resolve({ code: code ?? 1, text, minutes });
    });
    child.on('error', (e) => { clearTimeout(timer); say(`${label}: could not start: ${e.message}`); resolve({ code: 1, text: `${text}\n${e.message}`, minutes: 0 }); });
  });
}

function guardsAsked(named = []) {
  if (named.length) return named;
  try { return listedGuards(execFileSync(node, [path.join(clone, 'tools', 'check', 'guards.mjs'), '--list'], { cwd: clone, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] })); } catch { return null; }
}

function readJson(file, d = null) { try { return JSON.parse(readFileSync(file, 'utf8')); } catch { return d; } }

async function lockFree(minutes) {
  const end = Date.now() + minutes * 60000;
  for (;;) {
    const h = holder(lockFile());
    const desk = existsSync(desktopLockFile) ? desktopHolder(readFileSync(desktopLockFile, 'utf8')) : null;
    if ((!h || stale(h)) && !desk) return true;
    if (Date.now() > end) return desk ? `the PC was lent all ${minutes} min (desktop-lock.txt: ${desk})` : `${h.folder} (${h.tool}, pid ${h.pid}) held the graphics lock all ${minutes} min`;
    await new Promise((r) => setTimeout(r, 30000));
  }
}

function freshClone() {
  if (!existsSync(path.join(clone, '.git'))) {
    say(`a new clone in ${clone}`);
    const url = execFileSync('git', ['remote', 'get-url', 'origin'], { cwd: here, encoding: 'utf8' }).trim();
    execFileSync('git', ['clone', '--branch', branch, url, clone], { stdio: 'ignore' });
  }
  const starter = path.join(clone, 'unity', 'Assets', 'Starter Assets');
  const from = path.join(here, 'unity', 'Assets', 'Starter Assets');
  if (!existsSync(starter) && existsSync(from) && path.resolve(from) !== path.resolve(starter)) {
    cpSync(from, starter, { recursive: true });
    cpSync(`${from}.meta`, `${starter}.meta`);
    say('the robot figure copied into the clone (it is not in git)');
  }
}

function unityProcesses() {
  if (process.platform !== 'win32') return [];
  try {
    const out = execFileSync('powershell', ['-NoProfile', '-Command', `Get-CimInstance Win32_Process -Filter "Name='Unity.exe'" | ForEach-Object { "$($_.ProcessId)|$($_.CommandLine)" }`], { encoding: 'utf8' });
    return out.split(/\r?\n/).filter(Boolean).map((l) => { const i = l.indexOf('|'); return { pid: Number(l.slice(0, i)), commandLine: l.slice(i + 1) }; });
  } catch { return []; }
}

function shutEditor() {
  const unity = path.join(clone, 'unity');
  let left = editorsOf(unity, unityProcesses());
  for (const pid of left) {
    say(`the Editor of the clone still open after the run (pid ${pid}): shut by its pid`);
    try { execFileSync('taskkill', ['/PID', String(pid), '/T', '/F'], { stdio: 'ignore' }); } catch { }
  }
  if (left.length) left = editorsOf(unity, unityProcesses());
  say(left.length ? `after the run: Unity of the clone STILL running (pid ${left.join(', ')})` : 'after the run: no Unity process of the clone');
  return !left.length;
}

function stopAll() {
  try { execFileSync(node, [path.join(clone, 'tools', 'make', 'reopen.mjs'), 'close'], { cwd: clone, stdio: 'ignore', timeout: 300000 }); } catch { }
  try { execFileSync('powershell', ['-NoProfile', '-Command', `Get-CimInstance Win32_Process -Filter "Name='Boat.exe'" | Where-Object { $_.ExecutablePath -like '${clone.replace(/'/g, "''")}*' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }`], { stdio: 'ignore' }); } catch { }
  return shutEditor();
}

async function main() {
  if (args.includes('--prepare')) {
    freshClone();
    git('fetch', '--quiet', 'origin', branch);
    git('checkout', '--quiet', '--force', '-B', branch, `origin/${branch}`);
    say(`the clone ready on ${branch} at ${git('rev-parse', '--short', 'HEAD')}: ${clone}`);
    return 0;
  }
  if (!args.includes('--inside') && afterBatch) return outsideAfterBatch();
  if (!args.includes('--inside')) {
    freshClone();
    if (!args.includes('--no-fetch')) {
      try { git('fetch', '--quiet', 'origin', branch); } catch (e) { say(`could not fetch: ${e.message.split('\n')[0]}`); }
    }
    const last = readJson(lastFile, {});
    const tip = git('rev-parse', `origin/${branch}`);
    const changes = last.commit ? gitChanges(git('log', '--format=%H %s', `${last.commit}..${tip}`, '--', '.', ':(exclude)docs')) : ['(the first night)'];
    const fault = lineFault({ branch, tipTime: git('log', '-1', '--format=%cI', tip) });
    if (fault && !changes.length) {
      appendFileSync(summary, `- ${night}: FAILED: ${fault}\n`);
      say(`FAILED: ${fault}`);
      return 1;
    }
    if (!changes.length && !args.includes('--force')) {
      appendFileSync(summary, `- ${night}: no changes since ${last.commit.slice(0, 7)}, skipped\n`);
      say('no changes since the last night (but in docs/): skipped');
      return 0;
    }
    const other = runningNow();
    if (other) {
      appendFileSync(summary, `- ${night}: skipped: a run is already in the clone (pid ${other.pid}, since ${other.started})\n`);
      say(`skipped: a run is already in the clone (pid ${other.pid}, since ${other.started})`);
      return 0;
    }
    const free = await lockFree(60);
    if (free !== true) {
      appendFileSync(summary, `- ${night}: skipped: ${free}\n`);
      say(`skipped: ${free}`);
      return 0;
    }
    writeFileSync(runningFile, JSON.stringify({ pid: process.pid, started: new Date().toISOString() }));
    stopAll();
    git('checkout', '--quiet', '--force', '-B', branch, tip);
    git('clean', '-ffdxq', '-e', '.cache', '-e', 'unity/Library', '-e', 'unity/Assets/Starter Assets', '-e', 'unity/Assets/Starter Assets.meta', '-e', 'unity/UserSettings', '-e', 'unity/Logs');
    say(`the clone at ${tip.slice(0, 7)}: ${git('log', '-1', '--format=%s', tip).slice(0, 120)}`);
    const inner = spawn(node, [path.join(clone, 'tools', 'make', 'nightly.mjs'), '--inside', '--home', home, '--night', night, '--branch', branch, ...(only ? ['--only', only.join(',')] : [])], { cwd: clone, stdio: 'inherit', windowsHide: true });
    return new Promise((r) => inner.on('exit', (c) => { try { unlinkSync(runningFile); } catch { } r(c ?? 1); }));
  }
  return insideNight();
}

function runningNow() {
  const r = readJson(runningFile, null);
  if (!r) return null;
  try { process.kill(r.pid, 0); return r; } catch (e) { return e.code === 'EPERM' ? r : null; }
}

async function outsideAfterBatch() {
  const other = runningNow();
  if (other) {
    appendFileSync(summary, `- ${night}: after a batch, skipped: a run is already in the clone (pid ${other.pid}, since ${other.started})\n`);
    say(`skipped: a run is already in the clone (pid ${other.pid}, since ${other.started})`);
    return 0;
  }
  writeFileSync(runningFile, JSON.stringify({ pid: process.pid, started: new Date().toISOString() }));
  try {
    freshClone();
    if (!args.includes('--no-fetch')) {
      try { git('fetch', '--quiet', 'origin', branch); } catch (e) { say(`could not fetch: ${e.message.split('\n')[0]}`); }
    }
    const tip = git('rev-parse', `origin/${branch}`);
    const passes = readJson(passesFile, {})[branch] ?? {};
    if (!args.includes('--force') && passes.__run === tip) {
      appendFileSync(summary, `- ${night}: after a batch, ${tip.slice(0, 7)} already run, skipped\n`);
      say(`${tip.slice(0, 7)} already run after a batch: skipped`);
      return 0;
    }
    stopAll();
    git('checkout', '--quiet', '--force', '-B', branch, tip);
    git('clean', '-ffdxq', '-e', '.cache', '-e', 'unity/Library', '-e', 'unity/Assets/Starter Assets', '-e', 'unity/Assets/Starter Assets.meta', '-e', 'unity/UserSettings', '-e', 'unity/Logs');
    say(`after a batch: the clone at ${tip.slice(0, 7)} (${branch}): ${git('log', '-1', '--format=%s', tip).slice(0, 120)}`);
    const pass = ['--home', home, '--night', night, '--branch', branch, ...(only ? ['--only', only.join(',')] : []), ...(flag('--guards', null) ? ['--guards', flag('--guards')] : []), ...(args.includes('--fresh') ? ['--fresh'] : [])];
    const inner = spawn(node, [path.join(clone, 'tools', 'make', 'nightly.mjs'), '--inside', '--after-batch', ...pass], { cwd: clone, stdio: 'inherit', windowsHide: true });
    return await new Promise((r) => inner.on('exit', (c) => r(c ?? 1)));
  } finally {
    try { unlinkSync(runningFile); } catch { }
  }
}

function medianBench(files, into) {
  const rounds = files.filter(existsSync).map((f) => benchRows(readFileSync(f, 'utf8')));
  if (!rounds.length) return;
  const views = [...new Set(rounds.flatMap((r) => Object.keys(r)))];
  const mid = (xs) => { const s = [...xs].sort((a, b) => a - b); return s.length % 2 ? s[(s.length - 1) / 2] : (s[s.length / 2 - 1] + s[s.length / 2]) / 2; };
  writeFileSync(into, `view,fps\n${views.map((v) => `${v},${mid(rounds.map((r) => r[v]).filter((x) => x !== undefined)).toFixed(1)}`).join('\n')}\n`);
}

const gameFile = () => path.join(clone, 'unity', 'Builds', 'Windows', 'Boat.exe');

async function step(s) {
  mkdirSync(s.out, { recursive: true });
  const options = { timeoutMinutes: Math.round(s.minutes * 10) / 10, log: s.log };
  const r = s.exe ? await runCommand(s.label, s.exe, s.args, `${s.exe} ${s.args.join(' ')}`, options) : await run(s.label, s.script, s.args, options);
  if (s.key === 'bench' && s.args.includes('--rounds')) medianBench([1, 2, 3].map((i) => path.join(s.out, `bench-${i}.csv`)), path.join(s.out, 'bench.csv'));
  const gameBench = path.join(clone, 'unity', 'Builds', 'bench.log');
  if (s.key === 'bench' && existsSync(gameBench)) cpSync(gameBench, path.join(s.out, 'game-bench.log'));
  return r;
}

async function insideNight() {
  const t0 = Date.now();
  const last = readJson(lastFile, {});
  const tip = git('rev-parse', 'HEAD');
  const { take, release, heldBesides } = await import('../lib/lock.mjs');
  const guardsNamed = flag('--guards', null)?.split(',').filter(Boolean) ?? [];
  const before = last.folder && existsSync(last.folder) ? last.folder : null;
  const lines = loadLines(linesFile(clone));
  const asked = guardsAsked(guardsNamed);
  const minutesNow = () => (Date.now() - t0) / 60000;
  let opened = null;
  const editor = editorKeeper({
    open: async () => { const r = await run('the Editor', 'make/reopen.mjs', ['open'], { timeoutMinutes: 60 }); opened ??= r; return r; },
    close: () => run('the Editor closed', 'make/reopen.mjs', ['close'], { timeoutMinutes: 5 }),
  });
  const list = ({ guards = guardsNamed, ...o }) => stageList({ afterBatch, fresh: args.includes('--fresh'), guards, ...o, benchBusy: () => { const busy = afterBatch ? heldBesides(clone, 10) : null; return busy ? `a builder's tool in the last ten minutes: ${busy}` : null; } });
  const judge = (folder, steps) => nightData({ out: folder, before: folder === out ? before : null, night, tip, steps, minutes: minutesNow(), lines, asked });
  const develop = branch === developBranch ? null : {
    go: () => { git('fetch', '--quiet', 'origin', developBranch); git('checkout', '--quiet', '--force', '--detach', `origin/${developBranch}`); say(`red twice: the same checks once on ${developBranch} at ${git('rev-parse', '--short', 'HEAD')}`); },
    back: () => { try { git('checkout', '--quiet', '--force', branch); } catch (e) { say(`the clone could not go back to ${branch}: ${e.message.split('\n')[0]}`); } },
  };
  const lock = afterBatch ? null : lockKeeper({ take: (mostMinutes) => take('nightly.mjs', { mostMinutes, say }), release });
  let ran, shut;
  try {
    ran = await runNight({ out, list, wanted, step, editor, lock, hasBuild: () => existsSync(gameFile()), judge, develop });
    if (ran.developFault) say(`the checks could not be run on ${developBranch}: ${ran.developFault}`);
  } finally {
    shut = { code: stopAll() ? 0 : 1, minutes: 0 };
    lock?.free();
  }
  const steps = { ...(opened ? { open: opened } : {}), ...ran.steps, shut };
  const first = judge(out, steps);
  const settled = settle({ first, second: ran.second, third: ran.third, state: readJson(checksFile, {}), night, commit: tip, branch, develop: developBranch });
  for (const l of settled.flakes) appendFileSync(flakesFile, `${l}\n`);
  const issues = await askForFlakes(settled.state);
  writeFileSync(checksFile, JSON.stringify(issues.state, null, 1));
  for (const l of issues.said) say(l);
  const minutes = minutesNow();
  const commits = last.commit ? git('log', '--format=%h %s', `${last.commit}..${tip}`) : git('log', '-10', '--format=%h %s');
  const r = report({ out, before, first, verdicts: settled.verdicts, flakeIssues: issues.said, night: `${night}${afterBatch ? ' (after a batch)' : ''}`, minutes, commits, branch, lock: lock?.spans ?? null });
  const allPasses = readJson(passesFile, {});
  const plan = bisectPlan(checksOf(r.night), allPasses[branch] ?? {}, tip);
  const count = (base) => { if (!base) return 'all'; try { return `${git('rev-list', '--count', `${base}..${tip}`)} (${base.slice(0, 7)}..${tip.slice(0, 7)})`; } catch { return `${base.slice(0, 7)}..${tip.slice(0, 7)}`; } };
  for (const p of plan.plans) say(`failed: ${p.check}; since its last pass here: ${count(p.base)}${p.command ? `; bisect: ${p.command}` : '; it has not passed here before: nothing to bisect from'}`);
  const html = r.html.replace('<h2>Commits since last night</h2>', () => `<h2>To bisect (since each check last passed here)</h2>\n${bisectHtml(plan.plans, count)}\n<h2>Commits since the last run</h2>`);
  writeFileSync(path.join(out, 'index.html'), html);
  writeFileSync(path.join(out, 'night.json'), JSON.stringify({ ...r.night, ...(afterBatch ? { afterBatch: true } : {}), bisects: plan.plans }, null, 1));
  const top = plan.plans[0];
  appendFileSync(summary, `${summaryLine(r.night, out)}${top ? `; first failed ${top.check}, since its last pass ${count(top.base)}${top.command ? `: ${top.command}` : ''}` : ''}\n`);
  allPasses[branch] = { ...plan.passes, ...(afterBatch ? { __run: tip } : {}) };
  writeFileSync(passesFile, JSON.stringify(allPasses, null, 1));
  if (branch === developBranch) writeFileSync(lastFile, JSON.stringify({ commit: tip, night, folder: out, minutes: Math.round(minutes), ...(afterBatch ? { afterBatch: true } : {}) }, null, 1));
  say(`done in ${minutes.toFixed(0)} min: ${path.join(out, 'index.html')}`);
  return 0;
}

async function askForFlakes(state) {
  const flakes = readFlakes(existsSync(flakesFile) ? readFileSync(flakesFile, 'utf8') : '');
  const today = night.slice(0, 10);
  if (!flakesDue(flakes, { today, issues: state.issues }).length) return { state, said: [] };
  const post = async (issue, title) => {
    const { api, repo } = await import('../lib/tasks.mjs');
    const open = () => api('GET', `repos/${repo()}/issues?state=open&labels=idea&per_page=100`).find((i) => i.title.startsWith(title));
    return (open() ?? api('POST', `repos/${repo()}/issues`, issue, { made: open })).number;
  };
  return openFlakeIssues({ flakes, state, today, post });
}

process.exit(await main().catch((e) => { say(`the nightly failed: ${e?.stack ?? e}`); appendFileSync(summary, `- ${night}: the nightly itself failed: ${String(e?.message ?? e).split('\n')[0]}\n`); stopAll(); return 1; }));
