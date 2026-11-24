#!/usr/bin/env node
// A batch of tasks stacked on the tip, checked once and bisected on a regression (T21; docs/work/how-we-work.md, "Unity tasks in a batch too"): lists the commits since a base, and runs one check at a commit (bisecting between the base and the head to the first commit where it fails). Moving between commits closes this clone's Editor first and opens it after, as the files under unity/ change (unity/CLAUDE.md, top gotchas); a check that needs it waits for it to be ready and compiles.
import { execFileSync, spawnSync } from 'node:child_process';
import path from 'node:path';
import { root, unityDir } from '../lib/machine.mjs';
import { firstFailing } from '../lib/stack.mjs';
import { asideDir, setAside, staleBackup } from '../lib/reopen.mjs';

const usage = `node tools/work/stack.mjs list <base>
    the commits from <base> (not included) to HEAD, oldest first, one line each
node tools/work/stack.mjs bisect <base> [--unity] -- <check command...>
    runs the check at HEAD; if it fails, at the commits between, halving, until the first commit where it fails
    (the base is taken to pass); prints each commit tried and its answer, and ends with the first that fails
    (or "all pass"). --unity: close this clone's Editor before each checkout, open it after, wait for it, compile.
    The work tree must be clean; HEAD's branch is checked out again at the end.
  e.g. node tools/work/stack.mjs bisect origin/u1-sailing-test --unity -- node tools/check/tour.mjs quick`;

const args = process.argv.slice(2);
const mode = args[0];
if (!mode || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(mode ? 0 : 1); }

const git = (...a) => execFileSync('git', a, { cwd: root, encoding: 'utf8' }).trim();
const commits = (base) => git('rev-list', '--reverse', '--first-parent', `${base}..HEAD`).split('\n').filter(Boolean);
const title = (c) => git('log', '-1', '--format=%h %s', c).slice(0, 110);

function unity(...a) {
  return spawnSync('unity', a, { cwd: root, env: { ...process.env, UNITY_PROJECT_PATH: unityDir }, encoding: 'utf8', shell: process.platform === 'win32' });
}

const pause = (ms) => Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, ms);

function editorPid() {
  const r = unity('status', '--json', '--project-path', unityDir);
  try {
    const found = (JSON.parse(r.stdout).data?.instances ?? []).find((e) => path.resolve(e.projectPath ?? e.project ?? '') === path.resolve(unityDir));
    return found?.pid ?? null;
  } catch { return null; }
}

function kill(pid) {
  if (process.platform === 'win32') spawnSync('taskkill', ['/PID', String(pid), '/F'], { stdio: 'ignore' });
  else spawnSync('kill', ['-9', String(pid)], { stdio: 'ignore' });
}

function closeEditor() {
  const pid = editorPid();
  if (pid == null) return;
  unity('close', unityDir, '--timeout', '120', '--force');
  for (let i = 0; i < 60 && editorPid() != null; i++) pause(2000);
  const left = editorPid();
  if (left != null) { console.log(`the Editor (pid ${left}) did not close: killed`); kill(left); pause(5000); }
  if (editorPid() != null) throw new Error('the Editor will not close: stopped before a checkout under it');
  console.log(`the Editor (pid ${pid}) closed`);
}

function openEditor() {
  const backup = staleBackup(unityDir, false);
  if (backup) setAside(backup, asideDir());
  unity('open', unityDir);
  const r = unity('status', '--until-ready', '--timeout', '900', '--project-path', unityDir);
  const pid = editorPid();
  if (r.status !== 0 || pid == null) throw new Error('the Editor did not open ready after the checkout');
  console.log(`the Editor (pid ${pid}) open and ready at ${git('rev-parse', '--short', 'HEAD')}`);
}

function checkout(commit, withUnity) {
  if (withUnity) closeEditor();
  git('checkout', '-q', commit);
  if (withUnity) {
    openEditor();
    const c = spawnSync('node', [path.join(root, 'tools', 'make', 'compile.mjs')], { cwd: root, stdio: 'inherit' });
    if (c.status !== 0) return false;
  }
  return true;
}

function passes(commit, check, withUnity) {
  if (!checkout(commit, withUnity)) { console.log(`${title(commit)}: did not compile`); return false; }
  const r = spawnSync(check[0], check.slice(1), { cwd: root, stdio: 'inherit', shell: process.platform === 'win32' });
  console.log(`${title(commit)}: ${r.status === 0 ? 'passes' : `fails (exit ${r.status})`}`);
  return r.status === 0;
}

if (mode === 'list') {
  for (const c of commits(args[1])) console.log(title(c));
} else if (mode === 'bisect') {
  const base = args[1];
  const dash = args.indexOf('--');
  const check = dash >= 0 ? args.slice(dash + 1) : [];
  const withUnity = args.slice(0, dash >= 0 ? dash : args.length).includes('--unity');
  if (!base || check.length === 0) { console.log(usage); process.exit(1); }
  if (git('status', '--porcelain')) { console.log('the work tree is not clean: commit or put aside first'); process.exit(1); }
  const branch = git('rev-parse', '--abbrev-ref', 'HEAD');
  const head = git('rev-parse', 'HEAD');
  const list = commits(base);
  try {
    const at = firstFailing(list.length, (i) => passes(list[i], check, withUnity));
    console.log(at < 0 ? 'all pass' : `the first that fails: ${title(list[at])}`);
    process.exitCode = at < 0 ? 0 : 1;
  } finally {
    checkout(branch === 'HEAD' ? head : branch, withUnity);
  }
} else { console.log(usage); process.exit(1); }
