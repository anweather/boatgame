// One tool driving this clone's Editor at a time (T37): compile.mjs and build.mjs write their pid to unity/Temp/boat-driver.json; a run that finds another's file whose node process still runs ends it and what it started (by its pid, never by name), so a stopped shell's tool no longer holds the Editor; and a build's stray unity/Assets/Resources/PerformanceTestRunInfo.json, left by an interrupted build, is removed before a build and after it however it ends.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { root } from './machine.mjs';

export const driverFile = (unity = path.join(root, 'unity')) => path.join(unity, 'Temp', 'boat-driver.json');
export const runInfo = (unity = path.join(root, 'unity')) => path.join(unity, 'Assets', 'Resources', 'PerformanceTestRunInfo.json');
export const OldAfterHours = 12;

export function alive(pid) {
  if (!pid) return false;
  try { process.kill(pid, 0); return true; } catch (e) { return e.code === 'EPERM'; }
}

export function isNode(pid, platform = process.platform) {
  try {
    if (platform === 'win32') return /^"node(\.exe)?"/i.test(execFileSync('tasklist', ['/FI', `PID eq ${pid}`, '/FO', 'CSV', '/NH'], { encoding: 'utf8' }).trim());
    return /\bnode\b/.test(execFileSync('ps', ['-o', 'command=', '-p', String(pid)], { encoding: 'utf8' }));
  } catch { return false; }
}

export function endTree(pid, platform = process.platform) {
  try {
    if (platform === 'win32') execFileSync('taskkill', ['/PID', String(pid), '/T', '/F'], { stdio: 'ignore' });
    else process.kill(pid, 'SIGTERM');
    return true;
  } catch { return false; }
}

export function stale(prior, { me = process.pid, now = Date.now(), isAlive = alive, isOurs = isNode } = {}) {
  if (!prior || !prior.pid || prior.pid === me) return false;
  if (now - (prior.started ?? 0) > OldAfterHours * 3600e3) return false;
  return isAlive(prior.pid) && isOurs(prior.pid);
}

export function claim(tool, { file = driverFile(), me = process.pid, now = Date.now(), isAlive = alive, isOurs = isNode, end = endTree, say = console.log } = {}) {
  let prior = null;
  try { prior = JSON.parse(readFileSync(file, 'utf8')); } catch { prior = null; }
  if (stale(prior, { me, now, isAlive, isOurs })) {
    say(`ending ${prior.tool} (pid ${prior.pid}), left driving the Editor since ${new Date(prior.started).toISOString()}`);
    end(prior.pid);
  }
  mkdirSync(path.dirname(file), { recursive: true });
  writeFileSync(file, JSON.stringify({ tool, pid: me, started: now }));
  const release = () => {
    try {
      const held = JSON.parse(readFileSync(file, 'utf8'));
      if (held.pid === me) rmSync(file, { force: true });
    } catch { }
  };
  process.on('exit', release);
  return release;
}

export function clearRunInfo(file = runInfo()) {
  let removed = false;
  for (const f of [file, `${file}.meta`]) if (existsSync(f)) { rmSync(f, { force: true }); removed = true; }
  const folder = path.dirname(file);
  if (removed && existsSync(folder) && readdirSync(folder).length === 0) {
    rmSync(folder, { recursive: true, force: true });
    rmSync(`${folder}.meta`, { force: true });
  }
  return removed;
}
