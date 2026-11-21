// The Unity Editors open beside a frame-rate run (T09): which are open, which are playing, and what to say of them, since an Editor in Play mode halves the numbers and an idle one costs the sea views about 8%.
import { execFileSync } from 'node:child_process';

export function openEditors(statusJson) {
  try { return (JSON.parse(statusJson).data?.instances ?? []).map((i) => ({ project: i.projectPath ?? i.project, pid: i.pid, state: i.state })); } catch { return []; }
}

export function playingFrom(evalOut) {
  return /\btrue\b/i.test(String(evalOut ?? ''));
}

export const waitLine = (e) => `bench: waiting while the Editor on ${e.project} (pid ${e.pid}) is in Play mode`;

export const idleLine = (e) => `bench: an Editor is open beside it, on ${e.project} (pid ${e.pid}): an idle Editor costs the sea views about 8%; close it for a number to set beside another`;

const shell = process.platform === 'win32';

export function editorsNow() {
  try { return openEditors(execFileSync('unity', ['status', '--json', '--no-banner'], { encoding: 'utf8', shell, timeout: 60000 })); } catch (e) { return openEditors(e.stdout?.toString()); }
}

export function playing(e) {
  try { return playingFrom(execFileSync('unity', ['command', 'eval', 'return UnityEngine.Application.isPlaying;', '--result-only', '--project-path', e.project], { encoding: 'utf8', shell, timeout: 60000 })); } catch { return false; }
}

export async function waitForEditors({ minutes = 30, every = 10, log = console.log } = {}) {
  const end = Date.now() + minutes * 60000;
  for (;;) {
    const busy = editorsNow().filter(playing);
    if (busy.length === 0 || Date.now() > end) break;
    for (const e of busy) log(waitLine(e));
    await new Promise((r) => setTimeout(r, every * 1000));
  }
  for (const e of editorsNow()) log(idleLine(e));
}
