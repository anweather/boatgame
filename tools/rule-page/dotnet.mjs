// Where .NET 8 is on this machine: on the path, or where dotnet-install.sh leaves it in one's home folder.
import { spawnSync } from 'node:child_process';
import { existsSync } from 'node:fs';
import { homedir } from 'node:os';
import { delimiter, dirname, join } from 'node:path';

let at;
export function dotnet() {
  if (at === undefined) at = ['dotnet', join(homedir(), '.dotnet', process.platform === 'win32' ? 'dotnet.exe' : 'dotnet')].find((d) => (d === 'dotnet' || existsSync(d)) && /^8\./m.test(spawnSync(d, ['--list-sdks'], { encoding: 'utf8' }).stdout ?? '')) ?? null;
  if (!at) throw new Error('.NET 8 is not on this machine: dotnet-install.sh --channel 8.0 puts it in your home folder');
  if (at !== 'dotnet' && !process.env.PATH.split(delimiter).includes(dirname(at))) process.env.PATH = dirname(at) + delimiter + process.env.PATH;
  return at;
}
export const hasNet = () => { try { return !!dotnet(); } catch { return false; } };
