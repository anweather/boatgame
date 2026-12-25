// Which EditMode test classes tools/check/tests.mjs runs (T21): by default only those the core does not build (core/Tests/Tests.csproj names the Editor's test files it builds, a class a file), so a file moved into the core leaves the Editor's run by itself; --all every class; --only the classes named; which run their long tests (--all leaves out the long tests of the classes longLeftOutOn names for this machine's platform: on macOS FogTests', HomeWindTests' and WorldWrapTests', past the Editor's 600 s on a loaded Mac, Andrew 2026-12-07; the PC runs them). And how long the Editor has been up, from its pid.
import { execFileSync } from 'node:child_process';

export function coreClasses(csproj) {
  const names = new Set();
  for (const m of csproj.matchAll(/[\\/]Tests[\\/]([A-Za-z0-9_]+)\.cs/g)) names.add(m[1]);
  return names;
}

export function chosen(classes, core, { all = false, only = [] } = {}) {
  if (only.length > 0) {
    const missing = only.filter((n) => !classes.includes(n));
    if (missing.length > 0) throw new Error(`no test class called ${missing.join(', ')}`);
    return classes.filter((n) => only.includes(n));
  }
  return all ? [...classes] : classes.filter((n) => !core.has(n));
}

export const longLeftOutOn = { darwin: ['FogTests', 'HomeWindTests', 'WorldWrapTests'] };

export function longToo(name, { all = false, only = [], platform = process.platform } = {}) {
  if (only.length > 0) return true;
  return all && !(longLeftOutOn[platform] ?? []).includes(name);
}

export function pidOf(statusText, unityDir) {
  const want = unityDir.replace(/\\/g, '/').toLowerCase();
  for (const line of statusText.split('\n')) {
    const cols = line.trim().split('\t');
    if (cols.length < 5) continue;
    if (cols[2].replace(/\\/g, '/').toLowerCase() === want && /^\d+$/.test(cols[4])) return Number(cols[4]);
  }
  return null;
}

export function startedAt(pid, platform = process.platform) {
  try {
    if (platform === 'win32') {
      const out = execFileSync('powershell', ['-NoProfile', '-Command', `(Get-Process -Id ${pid}).StartTime.ToUniversalTime().ToString('o')`], { encoding: 'utf8' }).trim();
      return new Date(out);
    }
    const out = execFileSync('ps', ['-o', 'lstart=', '-p', String(pid)], { encoding: 'utf8' }).trim();
    return out ? new Date(out) : null;
  } catch { return null; }
}

export function hoursUp(started, now = new Date()) {
  return started && !Number.isNaN(started.getTime()) ? (now - started) / 3600000 : null;
}
