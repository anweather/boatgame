// Unity's older shader compiler (d3dcompiler_47.dll), which its builds go through, where unity-compile can have it: Windows' own, or on Linux the one in Microsoft's .NET desktop runtime (nuget.org, MIT licence; kept under .cache, never in the repository) run by Wine through a small program of ours (OlderHost.c).
import { spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import zlib from 'node:zlib';
import { fetched } from './archive.mjs';
import { partOf } from './editor.mjs';

const package_ = { version: '8.0.34', name: 'microsoft.windowsdesktop.app.runtime.win-x64', inside: 'runtimes/win-x64/native/D3DCompiler_47_cor3.dll' };
const from = `https://api.nuget.org/v3-flatcontainer/${package_.name}/${package_.version}/${package_.name}.${package_.version}.nupkg`;
const source = path.join(import.meta.dirname, 'OlderHost.c');
export const howToGetIt = 'apt-get install -y wine64 gcc-mingw-w64-x86-64-win32';

export function fromZip(zip, name) {
  let end = zip.length - 22;
  while (end >= 0 && zip.readUInt32LE(end) !== 0x06054b50) end--;
  if (end < 0) throw new Error('not a zip');
  for (let i = 0, at = zip.readUInt32LE(end + 16); i < zip.readUInt16LE(end + 10); i++) {
    const length = zip.readUInt16LE(at + 28), packed = zip.readUInt32LE(at + 20), start = zip.readUInt32LE(at + 42);
    if (zip.toString('utf8', at + 46, at + 46 + length) === name) {
      const data = start + 30 + zip.readUInt16LE(start + 26) + zip.readUInt16LE(start + 28), body = zip.subarray(data, data + packed);
      return zip.readUInt16LE(at + 10) === 8 ? zlib.inflateRawSync(body) : Buffer.from(body);
    }
    at += 46 + length + zip.readUInt16LE(at + 30) + zip.readUInt16LE(at + 32);
  }
  throw new Error(`no ${name} in the zip`);
}

export function wineAndBuilder(has = existsSync) {
  const wine = ['/usr/lib/wine/wine64', '/usr/bin/wine64', '/usr/local/bin/wine64', '/opt/wine-stable/bin/wine64', '/opt/wine-stable/bin/wine'].find((f) => has(f)), builder = ['/usr/bin/x86_64-w64-mingw32-gcc', '/usr/bin/x86_64-w64-mingw32-gcc-win32'].find((f) => has(f));
  return wine && builder ? { wine, builder } : null;
}

export const plainEnv = (prefix) => ({ HOME: prefix, PATH: '/usr/bin:/bin', WINEPREFIX: prefix, WINEDEBUG: '-all', WINEDLLOVERRIDES: 'mscoree,mshtml=' });

async function throughWine(cache, say) {
  const here = wineAndBuilder();
  if (!here) return null;
  const folder = path.join(cache, 'older'), dll = path.join(folder, `d3dcompiler_47-${package_.version}.dll`), prefix = path.join(folder, 'prefix');
  const host = path.join(folder, `OlderHost-${createHash('sha1').update(readFileSync(source)).digest('hex').slice(0, 12)}.exe`);
  mkdirSync(prefix, { recursive: true });
  if (!existsSync(dll)) {
    say("fetching Unity's older shader compiler (Microsoft's .NET desktop runtime on nuget.org, MIT)");
    const part = `${dll}.${process.pid}`;
    writeFileSync(part, fromZip(await fetched(from), package_.inside));
    renameSync(part, dll);
  }
  if (!existsSync(host)) {
    const part = `${host}.${process.pid}.exe`, made = spawnSync(here.builder, ['-O2', '-o', part, source], { encoding: 'utf8' });
    if (made.status) throw new Error(`OlderHost.c does not build: ${made.stderr}`);
    renameSync(part, host);
  }
  const tried = path.join(folder, 'tried.hlsl'), answer = path.join(folder, `tried.${process.pid}.txt`);
  writeFileSync(tried, 'float4 Tried() : SV_Target { return 1.0; }\n');
  spawnSync(here.wine, [host, dll, tried, 'Tried', 'ps_4_0', '0x9000', answer], { stdio: 'ignore', timeout: 100000, env: plainEnv(prefix) });
  const said = existsSync(answer) ? readFileSync(answer, 'utf8') : 'no answer';
  rmSync(answer, { force: true });
  if (!said.startsWith('1 ')) { say(`the older compiler does not answer under Wine (${said.trim()}): not tried`); return null; }
  return { dll, wine: here.wine, host, prefix };
}

export async function olderCompiler(data, cache, say = () => {}, platform = process.platform, env = process.env) {
  if (platform === 'linux') return throughWine(cache, say);
  if (platform !== 'win32') return null;
  const dll = partOf(data, 'd3dcompiler_47.dll') ?? [path.join(env.SystemRoot ?? 'C:\\Windows', 'System32', 'd3dcompiler_47.dll')].find((f) => existsSync(f));
  return dll ? { dll } : null;
}
