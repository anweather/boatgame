#!/usr/bin/env node
// The nightly run (T42): unattended on the PC, in its own clone of origin/u1-sailing-test (C:\Users\Andrew\Nightly\boatgame, never a builder's), only when there were changes since the last night (commits touching more than docs/; --force runs it anyway): the clone reset to the tip, its own Editor opened, a build, then the guards, the playthrough of the problem areas filmed, the golden views, two players (three at the dock are a guard), the frame rate and the errors in every game's log, each step with a deadline; a report folder a night (C:\Users\Andrew\Nightly\<date>\index.html: what failed first, each stop's film beside last night's, the views that moved, the numbers against last night's, the commits since) and a line in summary.md. Takes the graphics lock (waiting at most an hour for a builder's work, else the night is skipped and says so) and leaves nothing running.
import { execFileSync, spawn } from 'node:child_process';
import { appendFileSync, cpSync, existsSync, mkdirSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { homedir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { holder, stale, lockFile } from './lib/lock.mjs';
import { report, summaryLine, nightOf, gitChanges } from './lib/nightly.mjs';
import { linesFile, loadLines } from './lib/benchlines.mjs';

const usage = `node tools/nightly.mjs [--force] [--home <folder>] [--only build,guards,playthrough,golden,net,bench] [--no-fetch] [--prepare]
    the nightly run (T42); started by Windows Task Scheduler at 03:00 (node tools/nightly-install.mjs).
    --prepare only makes the clone (and copies the robot figure into it) and sets it to the tip, so the scheduler
    starts the tip's own nightly.mjs
    --force runs even with no new commits since the last night; --only runs those steps alone (with build among them for a
    new build), for trying it by hand; the report goes in <home>/<date>/ (default C:\\Users\\Andrew\\Nightly)`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const here = path.join(path.dirname(fileURLToPath(import.meta.url)), '..');
const home = path.resolve(flag('--home', path.join(homedir(), 'Nightly')));
const clone = path.join(home, 'boatgame');
const branch = 'u1-sailing-test';
const only = flag('--only', null)?.split(',');
const wanted = (step) => !only || only.includes(step);
const started = new Date();
const night = flag('--night', null) ?? nightOf(started, (n) => existsSync(path.join(home, n, 'index.html')));
const out = path.join(home, night);
const lastFile = path.join(home, 'last.json');
const summary = path.join(home, 'summary.md');
mkdirSync(args.includes('--prepare') ? home : out, { recursive: true });
const logFile = args.includes('--prepare') ? path.join(home, 'prepare.log') : path.join(out, 'nightly.log');
const say = (l) => { const t = `${new Date().toTimeString().slice(0, 8)} ${l}`; console.log(t); appendFileSync(logFile, `${t}\n`); };
const git = (...a) => execFileSync('git', a, { cwd: clone, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'] }).trim();
const node = process.execPath;

function run(label, script, a, { timeoutMinutes = 30, log = null, cwd = clone } = {}) {
  return new Promise((resolve) => {
    const t0 = Date.now();
    say(`${label}: node tools/${script} ${a.join(' ')}`);
    const child = spawn(node, [path.join(cwd, 'tools', script), ...a], { cwd, env: { ...process.env }, windowsHide: true });
    let text = '';
    const keep = (d) => { text += d; if (log) appendFileSync(log, d); };
    child.stdout.on('data', keep);
    child.stderr.on('data', keep);
    const timer = setTimeout(() => { text += `\n(stopped after ${timeoutMinutes} min)`; try { execFileSync('taskkill', ['/PID', String(child.pid), '/T', '/F'], { stdio: 'ignore' }); } catch { child.kill('SIGKILL'); } }, timeoutMinutes * 60000);
    child.on('exit', (code) => {
      clearTimeout(timer);
      const minutes = (Date.now() - t0) / 60000;
      say(`${label}: exit ${code}, ${minutes.toFixed(1)} min`);
      resolve({ code: code ?? 1, text, minutes });
    });
  });
}

function readJson(file, d = null) { try { return JSON.parse(readFileSync(file, 'utf8')); } catch { return d; } }

async function lockFree(minutes) {
  const end = Date.now() + minutes * 60000;
  for (;;) {
    const h = holder(lockFile());
    if (!h || stale(h)) return true;
    if (Date.now() > end) return `${h.folder} (${h.tool}, pid ${h.pid}) held the graphics lock all ${minutes} min`;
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

function stopAll() {
  try { execFileSync(node, [path.join(clone, 'tools', 'reopen.mjs'), 'close'], { cwd: clone, stdio: 'ignore', timeout: 300000 }); } catch { }
  try { execFileSync('powershell', ['-NoProfile', '-Command', `Get-CimInstance Win32_Process -Filter "Name='Boat.exe'" | Where-Object { $_.ExecutablePath -like '${clone.replace(/'/g, "''")}*' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }`], { stdio: 'ignore' }); } catch { }
}

async function main() {
  if (args.includes('--prepare')) {
    freshClone();
    git('fetch', '--quiet', 'origin', branch);
    git('reset', '--hard', '--quiet', `origin/${branch}`);
    say(`the clone ready at ${git('rev-parse', '--short', 'HEAD')}: ${clone}`);
    return 0;
  }
  if (!args.includes('--inside')) {
    freshClone();
    if (!args.includes('--no-fetch')) {
      try { git('fetch', '--quiet', 'origin', branch); } catch (e) { say(`could not fetch: ${e.message.split('\n')[0]}`); }
    }
    const last = readJson(lastFile, {});
    const tip = git('rev-parse', `origin/${branch}`);
    const changes = last.commit ? gitChanges(git('log', '--format=%H %s', `${last.commit}..${tip}`, '--', '.', ':(exclude)docs')) : ['(the first night)'];
    if (!changes.length && !args.includes('--force')) {
      appendFileSync(summary, `- ${night}: no changes since ${last.commit.slice(0, 7)}, skipped\n`);
      say('no changes since the last night (but in docs/): skipped');
      return 0;
    }
    const free = await lockFree(60);
    if (free !== true) {
      appendFileSync(summary, `- ${night}: skipped: ${free}\n`);
      say(`skipped: ${free}`);
      return 0;
    }
    stopAll();
    git('reset', '--hard', tip);
    git('clean', '-ffdxq', '-e', 'unity/Library', '-e', 'unity/Assets/Starter Assets', '-e', 'unity/Assets/Starter Assets.meta', '-e', 'unity/UserSettings', '-e', 'unity/Logs');
    say(`the clone at ${tip.slice(0, 7)}: ${git('log', '-1', '--format=%s', tip).slice(0, 120)}`);
    const inner = spawn(node, [path.join(clone, 'tools', 'nightly.mjs'), '--inside', '--home', home, '--night', night, ...(only ? ['--only', only.join(',')] : [])], { cwd: clone, stdio: 'inherit', windowsHide: true });
    return new Promise((r) => inner.on('exit', (c) => r(c ?? 1)));
  }
  return inside();
}

async function inside() {
  const t0 = Date.now();
  const last = readJson(lastFile, {});
  const tip = git('rev-parse', 'HEAD');
  const steps = {};
  const { take, release } = await import('./lib/lock.mjs');
  await take('nightly.mjs');
  try {
    steps.open = await run('the Editor', 'reopen.mjs', ['open'], { timeoutMinutes: 60 });
    if (wanted('build')) steps.build = await run('the build', 'build.mjs', [], { timeoutMinutes: 40, log: path.join(out, 'build.log') });
    const built = existsSync(path.join(clone, 'unity', 'Builds', 'Windows', 'Boat.exe'));
    if (wanted('guards')) steps.guards = await run('the guards', 'guards.mjs', ['--out', path.join(out, 'guards')], { timeoutMinutes: 50, log: path.join(out, 'guards.log') });
    if (wanted('playthrough')) steps.playthrough = await run('the playthrough', 'playthrough.mjs', [path.join(out, 'films')], { timeoutMinutes: 30, log: path.join(out, 'playthrough.log') });
    if (wanted('golden')) {
      steps.goldenTake = await run('the golden views', 'golden.mjs', ['take', path.join(out, 'golden')], { timeoutMinutes: 25, log: path.join(out, 'golden.log') });
      steps.golden = await run('the golden views compared', 'golden.mjs', ['compare', path.join(out, 'golden'), '--out', path.join(out, 'golden', 'compare')], { timeoutMinutes: 5, log: path.join(out, 'golden.log') });
    }
    await run('the Editor closed', 'reopen.mjs', ['close'], { timeoutMinutes: 5 });
    if (wanted('net') && built) {
      for (const [mode, secs] of [['plain', 40], ['hands', 120]]) {
        steps[`net-${mode}`] = await run(`two players, ${mode}`, 'net.mjs', [path.join(out, 'net', mode), String(secs), 'local', ...(mode === 'plain' ? [] : [mode])], { timeoutMinutes: 8, log: path.join(out, `net-${mode}.log`) });
      }
    }
    if (wanted('bench') && built) steps.bench = await run('the frame rate', 'bench.mjs', ['2560', '1440', path.join(out, 'bench.csv')], { timeoutMinutes: 15, log: path.join(out, 'bench.log') });
    const gameBench = path.join(clone, 'unity', 'Builds', 'bench.log');
    if (steps.bench && existsSync(gameBench)) cpSync(gameBench, path.join(out, 'game-bench.log'));
  } finally {
    stopAll();
    release();
  }
  const minutes = (Date.now() - t0) / 60000;
  const before = last.folder && existsSync(last.folder) ? last.folder : null;
  const commits = last.commit ? git('log', '--format=%h %s', `${last.commit}..${tip}`) : git('log', '-10', '--format=%h %s');
  const r = report({ out, before, night, tip, commits, steps, minutes, clone, lines: loadLines(linesFile(clone)) });
  writeFileSync(path.join(out, 'index.html'), r.html);
  writeFileSync(path.join(out, 'night.json'), JSON.stringify(r.night, null, 1));
  appendFileSync(summary, `${summaryLine(r.night, out)}\n`);
  writeFileSync(lastFile, JSON.stringify({ commit: tip, night, folder: out, minutes: Math.round(minutes) }, null, 1));
  say(`done in ${minutes.toFixed(0)} min: ${path.join(out, 'index.html')}`);
  return 0;
}

process.exit(await main().catch((e) => { say(`the nightly failed: ${e?.stack ?? e}`); appendFileSync(summary, `- ${night}: the nightly itself failed: ${String(e?.message ?? e).split('\n')[0]}\n`); stopAll(); return 1; }));
