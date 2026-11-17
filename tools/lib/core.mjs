// Runs the weather's tables in the .NET build of the game's pure code (core/, T08), for machines with no Unity: builds it once a run and asks it as tools/weather.mjs asks the Editor.
import { execFileSync, spawnSync } from 'node:child_process';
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

let built = false;

export function build() {
  if (built) return;
  const r = spawnSync(dotnet(), ['build', weatherProject, '-c', 'Release', '-nologo', '-v', 'q'], { encoding: 'utf8', maxBuffer: 1 << 26 });
  if (r.status !== 0) throw new CoreError(`the .NET build failed:\n${(r.stdout + r.stderr).trim()}`);
  built = true;
}

export function ask(args) {
  build();
  try {
    return execFileSync(dotnet(), [weatherDll, ...args], { encoding: 'utf8', maxBuffer: 1 << 28 });
  } catch (e) {
    throw new CoreError(`the .NET build's weather did not answer: ${(e.stderr ?? e.message).toString().trim()}`);
  }
}
