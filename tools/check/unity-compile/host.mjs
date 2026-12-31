// The two small C# programs of unity-compile (Scripts.cs, Shaders.cs), built with Unity's own compiler, run on Unity's own .NET, and asked a line at a time.
import { spawn, spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { createInterface } from 'node:readline';
import { partOf } from './editor.mjs';

const runtimeOf = (data) => { const shared = path.join(partOf(data, 'NetCoreRuntime'), 'shared', 'Microsoft.NETCore.App'); return path.join(shared, readdirSync(shared).find((d) => /^\d/.test(d))); };

const partsOf = { Health: ['Health', 'Litter'] };

export function built(name, data, cache) {
  const sources = (partsOf[name] ?? [name]).map((n) => path.join(import.meta.dirname, `${n}.cs`)), roslyn = partOf(data, 'DotNetSdkRoslyn'), runtime = runtimeOf(data);
  const folder = path.join(cache, 'hosts', sources.reduce((h, s) => h.update(readFileSync(s)), createHash('sha1')).update(runtime).digest('hex').slice(0, 16)), dll = path.join(folder, `${name}.dll`);
  const dotnet = path.join(partOf(data, 'NetCoreRuntime'), process.platform === 'win32' ? 'dotnet.exe' : 'dotnet');
  if (!existsSync(dll)) {
    mkdirSync(folder, { recursive: true });
    const uses = [...readdirSync(runtime).filter((f) => /^(System|Microsoft|netstandard|mscorlib).*\.dll$/.test(f) && !/\.Native\./.test(f)).map((f) => path.join(runtime, f)), path.join(roslyn, 'Microsoft.CodeAnalysis.dll'), path.join(roslyn, 'Microsoft.CodeAnalysis.CSharp.dll')];
    writeFileSync(path.join(folder, 'call.rsp'), ['-nologo', '-nostdlib', '-langversion:latest', '-unsafe', '-optimize', '-target:exe', `-out:"${dll}"`, ...uses.map((f) => `-r:"${f}"`), ...sources.map((s) => `"${s}"`)].join('\n'));
    writeFileSync(path.join(folder, `${name}.runtimeconfig.json`), JSON.stringify({ runtimeOptions: { tfm: 'net6.0', framework: { name: 'Microsoft.NETCore.App', version: path.basename(runtime) }, configProperties: { 'System.GC.Server': true, 'System.GC.Concurrent': false, 'System.Runtime.TieredPGO': false, 'System.Globalization.Invariant': true } } }));
    const made = spawnSync(dotnet, ['exec', path.join(roslyn, 'csc.dll'), '/noconfig', `@${path.join(folder, 'call.rsp')}`], { encoding: 'utf8', env: { ...process.env, DOTNET_CLI_UI_LANGUAGE: 'en' } });
    if (made.status) throw new Error(`${name}.cs does not build with Unity's compiler: ${made.stdout}${made.stderr}`);
  }
  return { dotnet, dll, roslyn };
}

export function opened(name, data, cache, args = []) {
  const { dotnet, dll, roslyn } = built(name, data, cache);
  const child = spawn(dotnet, ['exec', dll, ...args], { env: { ...process.env, BOAT_ROSLYN: roslyn }, stdio: ['pipe', 'pipe', 'pipe'] });
  const waiting = new Map();
  let said = '', over = null;
  child.stderr.on('data', (d) => (said += d));
  createInterface({ input: child.stdout }).on('line', (line) => {
    const answer = JSON.parse(line), key = answer.call;
    waiting.get(key)?.done(answer);
    waiting.delete(key);
  });
  const closed = new Promise((done) => child.on('close', (code) => {
    over = new Error(`${name} stopped (${code}): ${said.trim().slice(0, 1500)}`);
    for (const w of waiting.values()) w.failed(over);
    done();
  }));
  child.stdin.on('error', () => {});
  return {
    ask: (key, line = key) => new Promise((done, failed) => {
      if (over) { failed(over); return; }
      waiting.set(key, { done, failed });
      child.stdin.write(`${line}\n`);
    }),
    close: () => { child.stdin.end(); return closed; },
  };
}
