// The step log (#1542, docs/work/prototype-mode.md): each slow tool run (a compile, a build, a picture take, a merge check) adds one line to an ignored log, unity/Builds/steps.log: when it ended, the tool, its part of the loop (build, measure or check), its seconds, the branch and the commit; tools/work/rounds.mjs sums it.
import { appendFileSync, mkdirSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

export const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..');
export const LogFile = 'unity/Builds/steps.log';
export const parts = ['build', 'measure', 'check'];

export const logPath = (env = process.env) => env.BOAT_STEPS_LOG || join(root, LogFile);

function gitHere(cwd, ...a) {
  try { return execFileSync('git', ['-C', cwd, ...a], { encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim(); } catch { return ''; }
}

export function stepLine({ tool, part, seconds, branch, commit, at = new Date() }) {
  const clean = (s) => String(s ?? '').replace(/[\t\r\n]+/g, ' ');
  return [at.toISOString(), clean(tool), clean(part), Number(seconds).toFixed(1), clean(branch), clean(commit)].join('\t') + '\n';
}

export function logStep({ tool, part, seconds, cwd = root, env = process.env, at = new Date() }) {
  if (!parts.includes(part)) throw new Error(`a step's part is one of ${parts.join(', ')}, not ${part}`);
  if (env.BOAT_STEPS_LOG === 'off') return null;
  const file = logPath(env);
  const line = stepLine({ tool, part, seconds, at, branch: gitHere(cwd, 'rev-parse', '--abbrev-ref', 'HEAD'), commit: gitHere(cwd, 'rev-parse', '--short=9', 'HEAD') });
  try {
    mkdirSync(dirname(file), { recursive: true });
    appendFileSync(file, line);
  } catch { return null; }
  return line;
}

export function timed(tool, part, options = {}) {
  const started = Date.now();
  return () => logStep({ tool, part, seconds: (Date.now() - started) / 1000, ...options });
}

export function onExit(tool, part, options = {}) {
  const done = timed(tool, part, options);
  let logged = false;
  process.on('exit', () => { if (!logged) { logged = true; done(); } });
}
