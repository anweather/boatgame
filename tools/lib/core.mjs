// Runs the .NET build of the game's pure code (core/, T08), for machines with no Unity: the weather's tables, asked as tools/measure/weather/weather.mjs asks the Editor, and sailing's quick run (T16, tools/check/sailing.mjs); each project built once a run.
import { execFileSync, spawn, spawnSync } from 'node:child_process';
import { availableParallelism } from 'node:os';
import { existsSync } from 'node:fs';
import { homedir } from 'node:os';
import path from 'node:path';
import { root } from './machine.mjs';

export class CoreError extends Error { }

export const weatherProject = path.join(root, 'core', 'Weather', 'Weather.csproj');
export const weatherDll = path.join(root, 'core', 'Weather', 'bin', 'Release', 'net8.0', 'weather.dll');

export function dotnet(env = process.env, home = homedir(), exists = existsSync) {
  if (env.DOTNET) return env.DOTNET;
  const exe = process.platform === 'win32' ? 'dotnet.exe' : 'dotnet';
  for (const dir of (env.PATH ?? '').split(path.delimiter)) if (dir && exists(path.join(dir, exe))) return path.join(dir, exe);
  for (const dir of [path.join(home, '.dotnet'), '/usr/local/share/dotnet', '/usr/share/dotnet', 'C:\\Program Files\\dotnet']) if (exists(path.join(dir, exe))) return path.join(dir, exe);
  throw new CoreError('no dotnet found (.NET 8 or later): put it on the PATH or name it in DOTNET');
}

export const sailingProject = path.join(root, 'core', 'Sailing', 'Sailing.csproj');
export const sailingDll = path.join(root, 'core', 'Sailing', 'bin', 'Release', 'net8.0', 'sailing.dll');

const built = new Set();

export function build(project = weatherProject) {
  if (built.has(project)) return;
  const r = spawnSync(dotnet(), ['build', project, '-c', 'Release', '-nologo', '-v', 'q'], { encoding: 'utf8', maxBuffer: 1 << 26 });
  if (r.status !== 0) throw new CoreError(`the .NET build failed:\n${(r.stdout + r.stderr).trim()}`);
  built.add(project);
}

export function ask(args) {
  build();
  try {
    return execFileSync(dotnet(), [weatherDll, ...args], { encoding: 'utf8', maxBuffer: 1 << 28 });
  } catch (e) {
    throw new CoreError(`the .NET build's weather did not answer: ${(e.stderr ?? e.message).toString().trim()}`);
  }
}

export function sail(args) {
  build(sailingProject);
  try {
    return execFileSync(dotnet(), [sailingDll, ...args], { encoding: 'utf8', maxBuffer: 1 << 26 });
  } catch (e) {
    throw new CoreError(`the .NET build's quick run did not answer: ${(e.stderr ?? e.message).toString().trim()}`);
  }
}

export const crossPairs = () => ['sailed', 'paddled', 'raft'].flatMap((craft) => [1, 2, 3].map((seed) => ['leg', String(seed), 'home', craft]));

export function sailOne(args) {
  build(sailingProject);
  return new Promise((resolve, reject) => {
    const p = spawn(dotnet(), [sailingDll, ...args], { stdio: ['ignore', 'pipe', 'pipe'] });
    let out = '', err = '';
    p.stdout.on('data', (d) => { out += d; });
    p.stderr.on('data', (d) => { err += d; });
    p.on('error', reject);
    p.on('close', (code) => (code === 0 ? resolve(out) : reject(new CoreError(`the .NET build's quick run did not answer (${args.join(' ')}): ${err.trim()}`))));
  });
}

export async function sailSideBySide(jobs, most = availableParallelism(), run = sailOne) {
  const out = new Array(jobs.length);
  let next = 0;
  const worker = async () => {
    while (next < jobs.length) {
      const i = next++;
      out[i] = await run(jobs[i]);
    }
  };
  await Promise.all(Array.from({ length: Math.max(1, Math.min(most, jobs.length)) }, worker));
  return out.map((t) => t.trimEnd()).join('\n') + '\n';
}
