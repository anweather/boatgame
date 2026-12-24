// Whether the files that ran in the browser still can (tools/crossing/crosses.txt), told in seconds and with no number asked: what a change touched is turned by itself, and only when something in it is refused that was not before is the whole list turned, to name each file that fell and the line that stops it. The lint asks it of a branch (tools/work/lint.mjs); tools/crossing/crossing.mjs holds the numbers.
import { spawnSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { dotnet, hasNet } from '../rule-page/dotnet.mjs';
import { turner } from '../walk-code/make.mjs';
import { CrossesFile } from '../work/rules/crossing.mjs';

const scripts = 'unity/Assets/Boat/Scripts/', whole = /^(tools\/walk-code\/Turner\/|core\/UnityMath\/)/;

export function asksWhat(changed, plain) {
  if (changed.some((p) => whole.test(p))) return { ask: true, files: [] };
  const files = changed.filter((p) => plain.has(p)).map((p) => p.slice(scripts.length));
  return { ask: files.length > 0, files };
}

export function fallenOff(root, changed, plain, textBefore, list = join(root, CrossesFile)) {
  const { ask, files } = asksWhat(changed, plain);
  if (!ask) return { errors: [], said: 'no plain file changed' };
  if (!hasNet()) return { errors: [], said: 'not asked: no .NET 8 on this machine' };
  const was = mkdtempSync(join(tmpdir(), 'crossed-'));
  try {
    for (const f of files) {
      const text = textBefore(scripts + f);
      if (text === null) continue;
      mkdirSync(dirname(join(was, f)), { recursive: true });
      writeFileSync(join(was, f), text);
    }
    const ran = spawnSync(dotnet(), [turner(), resolve(root), list, ...files, '--still', '--was', was], { encoding: 'utf8', maxBuffer: 1 << 26 });
    if (ran.status !== 0) return { errors: [`crossing: ${CrossesFile} could not be tried: ${(ran.stderr || ran.stdout).split('\n')[0]}`], said: 'the turner fell over' };
    const told = JSON.parse(ran.stdout);
    return { errors: Object.entries(told.fallen).map(([file, why]) => fallenSaid(file, why)), said: `asked in ${(told.ms / 1000).toFixed(0)} s` };
  } finally {
    rmSync(was, { recursive: true });
  }
}

export const fallenSaid = (file, why) => `crossing: ${file} ran in the browser (${CrossesFile}) and does not any more, stopped at ${why}: write that line another way, teach the turner the call (tools/walk-code/Turner, with a corner in Same/Taught.cs), or part the file; nobody lowers a number for it but the curator`;
