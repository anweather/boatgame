// Microsoft's older shader compiler, the one Unity itself uses (d3dcompiler_47.dll): on Windows a part of it or of the Editor; on Linux, when asked for by name (--older-only), the one in Microsoft's .NET desktop runtime (MIT, from nuget.org, fetched once into .cache), run by Wine through Older.c.
import { spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, renameSync, rmSync } from 'node:fs';
import path from 'node:path';
import { partOf } from './editor.mjs';

const runtime = { name: 'microsoft.windowsdesktop.app.runtime.win-x64', version: '8.0.34', inside: 'runtimes/win-x64/native/D3DCompiler_47_cor3.dll', sha1: 'b1567bada7a27ab78e65da440f21809f50b9d34c' };
const wines = ['/usr/lib/wine/wine64', '/usr/bin/wine64', '/usr/local/bin/wine64', '/opt/wine-stable/bin/wine64'], builders = ['/usr/bin/x86_64-w64-mingw32-gcc', '/usr/bin/x86_64-w64-mingw32-gcc-win32'];
export const howToGetIt = 'apt-get install -y wine64 gcc-mingw-w64-x86-64-win32 unzip';

export function olderCompiler(data, platform = process.platform, env = process.env) {
  if (platform !== 'win32') return null;
  return partOf(data, 'd3dcompiler_47.dll') ?? [path.join(env.SystemRoot ?? 'C:\\Windows', 'System32', 'd3dcompiler_47.dll')].find((f) => existsSync(f)) ?? null;
}

const ran = (what, args) => {
  const said = spawnSync(what, args, { encoding: 'utf8' });
  if (said.status !== 0) throw new Error(`${path.basename(what)} did not go through: ${said.error?.message ?? said.stderr}`);
};

function fetched(folder) {
  const dll = path.join(folder, 'd3dcompiler_47.dll'), pack = path.join(folder, 'runtime.nupkg');
  if (existsSync(dll)) return dll;
  ran('curl', ['-fsSL', '--retry', '3', '-o', pack, `https://api.nuget.org/v3-flatcontainer/${runtime.name}/${runtime.version}/${runtime.name}.${runtime.version}.nupkg`]);
  ran('unzip', ['-qjo', pack, runtime.inside, '-d', folder]);
  rmSync(pack);
  const got = path.join(folder, path.basename(runtime.inside));
  if (createHash('sha1').update(readFileSync(got)).digest('hex') !== runtime.sha1) throw new Error('the older compiler fetched is not the one expected');
  renameSync(got, dll);
  return dll;
}

export function olderUnderWine(cache, platform = process.platform, has = existsSync) {
  if (platform !== 'linux') return null;
  const wine = wines.find((f) => has(f)), builder = builders.find((f) => has(f));
  if (!wine || !builder) throw new Error(`the older compiler is asked under Wine here, and there is no ${wine ? 'builder for it' : 'Wine'} (${howToGetIt})`);
  const source = path.join(import.meta.dirname, 'Older.c'), folder = path.join(cache, 'older'), asker = path.join(folder, `Older-${createHash('sha1').update(readFileSync(source)).digest('hex').slice(0, 12)}.exe`), prefix = path.join(folder, 'prefix');
  mkdirSync(prefix, { recursive: true });
  const dll = fetched(folder);
  if (!existsSync(asker)) {
    ran(builder, ['-O2', '-o', `${asker}.part`, source]);
    renameSync(`${asker}.part`, asker);
  }
  if (!existsSync(path.join(prefix, 'system.reg'))) spawnSync('/usr/bin/env', ['-i', `HOME=${prefix}`, 'PATH=/usr/bin:/bin', `WINEPREFIX=${prefix}`, 'WINEDEBUG=-all', 'WINEDLLOVERRIDES=mscoree,mshtml=', wine, asker], { stdio: 'ignore' });
  return { dll, wine, asker, prefix };
}
