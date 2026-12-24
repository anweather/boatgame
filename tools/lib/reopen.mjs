// Closing and opening this clone's Editor without a hang (T26): a scene backup left in Temp by an Editor that did not quit cleanly is set aside (never deleted) before the next Editor starts, or it waits on "Recovering Scene Backups" with nothing in its log; the Editor is started detached, on its own log, and waited on until it answers.
import { execFileSync, spawn } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readFileSync, renameSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';

export const backupOf = (unity) => path.join(unity, 'Temp', '__Backupscenes');

export function staleBackup(unity, editorRunning) {
  const backup = backupOf(unity);
  return !editorRunning && existsSync(backup) ? backup : null;
}

export const stamp = (date) => date.toISOString().replace(/[-:]/g, '').replace(/\.\d+Z$/, 'Z');

export function setAside(backup, into, date = new Date()) {
  mkdirSync(into, { recursive: true });
  let to = path.join(into, `__Backupscenes-${stamp(date)}`);
  for (let n = 2; existsSync(to); n++) to = path.join(into, `__Backupscenes-${stamp(date)}-${n}`);
  try {
    renameSync(backup, to);
  } catch (e) {
    if (e.code !== 'EXDEV') throw e;
    cpSync(backup, to, { recursive: true });
    rmSync(backup, { recursive: true, force: true });
  }
  return to;
}

export const asideDir = () => path.join(tmpdir(), 'boatgame-scene-backups');

export function versionOf(unity) {
  const m = /m_EditorVersion:\s*(\S+)/.exec(readFileSync(path.join(unity, 'ProjectSettings', 'ProjectVersion.txt'), 'utf8'));
  if (!m) throw new Error('no m_EditorVersion in ProjectSettings/ProjectVersion.txt');
  return m[1];
}

export function editorPath(version, platform = process.platform) {
  if (platform === 'darwin') return `/Applications/Unity/Hub/Editor/${version}/Unity.app/Contents/MacOS/Unity`;
  if (platform === 'win32') return `C:\\Program Files\\Unity\\Hub\\Editor\\${version}\\Editor\\Unity.exe`;
  return `${process.env.HOME ?? ''}/Unity/Hub/Editor/${version}/Editor/Unity`;
}

export function logFileOf(commandLine) {
  const m = /(?:^|\s)-logFile\s+("([^"]+)"|(\S+))/.exec(commandLine ?? '');
  return m ? (m[2] ?? m[3]) : null;
}

export function launchArgs(unity, logFile, flags = []) {
  return ['-projectPath', unity, ...(logFile ? ['-logFile', logFile] : []), ...flags];
}

export function editorPid(statusJson, unity) {
  try {
    const want = path.resolve(unity).toLowerCase();
    const found = (JSON.parse(statusJson).data?.instances ?? []).find((i) => path.resolve(i.project ?? '').toLowerCase() === want);
    return found?.pid ?? null;
  } catch {
    return null;
  }
}

export function alive(pid) {
  if (!pid) return false;
  try { process.kill(pid, 0); return true; } catch (e) { return e.code === 'EPERM'; }
}

export function commandLineOf(pid) {
  if (!pid || process.platform === 'win32') return '';
  try { return execFileSync('ps', ['-o', 'command=', '-p', String(pid)], { encoding: 'utf8' }).trim(); } catch { return ''; }
}

export function launch(unity, logFile, { editor = editorPath(versionOf(unity)), flags = [] } = {}) {
  if (!existsSync(editor)) throw new Error(`no Unity ${versionOf(unity)} at ${editor}`);
  if (logFile) mkdirSync(path.dirname(logFile), { recursive: true });
  const child = spawn(editor, launchArgs(unity, logFile, flags), { detached: true, stdio: 'ignore', windowsHide: false });
  child.unref();
  return child.pid;
}

export async function leftPlay({ playing, stop, rest, tries = 40 }) {
  for (let k = 0; k < tries; k++) {
    const now = await playing();
    if (now === false) return true;
    if (now === true) await stop();
    await rest();
  }
  return false;
}
