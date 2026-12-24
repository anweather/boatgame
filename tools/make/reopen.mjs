#!/usr/bin/env node
// Closes, opens or restarts this clone's Unity Editor without the hang on "Recovering Scene Backups" (T26): quits it by its own pid (never by name), sets a stale scene backup aside, starts the project's Editor version detached on the same log, and waits until it answers.
import { execFileSync } from 'node:child_process';
import { unityDir } from '../lib/machine.mjs';
import { answers, ready, stopPlay, tryEvaluate } from '../lib/editor.mjs';
import { alive, asideDir, commandLineOf, editorPid, launch, leftPlay, logFileOf, setAside, staleBackup } from '../lib/reopen.mjs';

const usage = `node tools/make/reopen.mjs close|open|restart [--log <file>] [--seconds <n>] [--with <game flag>]...
    close    leaves Play mode, then quits this clone's Editor (unity close, then SIGTERM, then SIGKILL, each waited on by its pid)
    open     sets a stale Temp/__Backupscenes aside (in ${asideDir()}), starts Unity (the project's version)
             detached, and waits up to --seconds (default 900) until it answers
    restart  close, then open, on the log file the closed Editor had (or --log)
    --with   a game flag the Editor is started with, read by its runs as a build's command line (-people)`;

const args = process.argv.slice(2);
const mode = args[0];
const option = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : undefined; };
if (!['close', 'open', 'restart'].includes(mode)) { console.log(usage); process.exit(mode === '--help' || mode === '-h' ? 0 : 1); }
const seconds = Number(option('--seconds') ?? 900);
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

function status() {
  try {
    return execFileSync('unity', ['status', '--json', '--no-banner', '--project-path', unityDir], { cwd: unityDir, encoding: 'utf8', env: { ...process.env, UNITY_PROJECT_PATH: unityDir }, shell: process.platform === 'win32', timeout: 60000 });
  } catch (e) { return e.stdout?.toString() ?? ''; }
}

async function gone(pid, s) {
  const end = Date.now() + s * 1000;
  while (alive(pid)) { if (Date.now() > end) return false; await wait(1000); }
  return true;
}

async function close() {
  const pid = editorPid(status(), unityDir);
  if (!pid) { console.log('no Editor open on this clone'); return { pid: null, commandLine: '' }; }
  const commandLine = commandLineOf(pid);
  console.log(`closing the Editor, pid ${pid}`);
  const playing = async () => ({ 0: false, 1: true })[await tryEvaluate('return UnityEditor.EditorApplication.isPlaying ? 1 : 0;', { timeoutSeconds: 20 })];
  if (!(await leftPlay({ playing, stop: () => stopPlay().catch(() => { }), rest: () => wait(1000) }))) console.log('it would not leave Play mode');
  try { execFileSync('unity', ['close', unityDir, '--timeout', '120'], { cwd: unityDir, stdio: 'ignore', shell: process.platform === 'win32', timeout: 150000 }); } catch { }
  if (!(await gone(pid, 120))) {
    console.log(`pid ${pid} still up after unity close: SIGTERM`);
    try { process.kill(pid, 'SIGTERM'); } catch { }
    if (!(await gone(pid, 60))) {
      console.log(`pid ${pid} still up after SIGTERM: SIGKILL`);
      try { process.kill(pid, 'SIGKILL'); } catch { }
      if (!(await gone(pid, 30))) throw new Error(`the Editor, pid ${pid}, would not stop`);
    }
  }
  console.log(`closed (pid ${pid} gone)`);
  return { pid, commandLine };
}

async function open(logFile) {
  const running = editorPid(status(), unityDir);
  if (running && alive(running)) { console.log(`an Editor is already open on this clone, pid ${running}`); return; }
  const backup = staleBackup(unityDir, false);
  if (backup) console.log(`a stale scene backup set aside: ${setAside(backup, asideDir())}`);
  const flags = args.flatMap((a, i) => (args[i - 1] === '--with' ? [a] : []));
  const pid = launch(unityDir, logFile, { flags });
  console.log(`started Unity, pid ${pid}${logFile ? `, log ${logFile}` : ''}${flags.length ? `, with ${flags.join(' ')}` : ''}`);
  const started = Date.now();
  await ready({ seconds });
  await answers({ seconds: Math.max(60, seconds - Math.round((Date.now() - started) / 1000)) });
  console.log(`the Editor answers (${Math.round((Date.now() - started) / 1000)} s)`);
}

try {
  let log = option('--log');
  if (mode === 'close' || mode === 'restart') {
    const was = await close();
    log ??= logFileOf(was.commandLine) ?? undefined;
  }
  if (mode === 'open' || mode === 'restart') await open(log ?? process.env.BOAT_EDITOR_LOG);
} catch (e) {
  console.error(e?.message ?? String(e));
  process.exit(1);
}
