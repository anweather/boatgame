// How long the clouds' shaders take a browser on Windows to make ready, told on Linux: each program written as Direct3D's language with no hints, as a browser writes it, and read by Microsoft's own compiler under Wine. The user's PC took 1.36 times this bench's seconds (203 for 149, 2026-12-24). Usage: node tools/walk-page/fxc.mjs [names ...] (apt-get install wine64 mingw-w64; FXC_DLL names a d3dcompiler_47.dll for 64 bits, as github.com/mozilla/fxc2 has in dll/)
import { execFileSync, spawn } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { homedir, tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Programs, spirvOf } from './clouds.mjs';

const here = dirname(fileURLToPath(import.meta.url)), Abreast = 3, OnThePC = 1.36;

const wine = (prefix) => ({ HOME: homedir(), PATH: process.env.PATH, WINEPREFIX: prefix, WINEDEBUG: '-all' });

function built(work) {
  const dll = process.env.FXC_DLL, prefix = join(homedir(), '.wine-fxc');
  if (!dll || !existsSync(dll)) throw new Error('FXC_DLL names no d3dcompiler_47.dll');
  copyFileSync(dll, join(work, 'd3dcompiler_47_ms.dll'));
  execFileSync('x86_64-w64-mingw32-g++', ['-O1', '-static', join(here, 'fxc.cpp'), '-o', join(work, 'fxc.exe')]);
  mkdirSync(prefix, { recursive: true });
  execFileSync('wine', ['wineboot', '-i'], { env: wine(prefix), stdio: 'ignore' });
  return prefix;
}

const read = (work, prefix, name) => new Promise((done) => {
  const child = spawn('wine', ['fxc.exe', `${name}.d3d.hlsl`], { cwd: work, env: wine(prefix), stdio: ['ignore', 'pipe', 'ignore'] });
  let said = '';
  child.stdout.on('data', (d) => (said += d));
  child.on('exit', (code) => done({ name, seconds: Number(said.split(' ')[0]), bytes: Number(said.split(/\s/)[1]), wrong: code ? said : null }));
});

export async function timed(names) {
  const work = mkdtempSync(join(tmpdir(), 'fxc-')), told = [];
  try {
    const prefix = built(work), { cross, each } = await spirvOf(work, names);
    for (const [name, spv] of each) writeFileSync(join(work, `${name}.d3d.hlsl`), cross([spv, '--hlsl', '--shader-model', '50', '--relax-nan-checks']).replace(/ : register\([^)]*\)/g, '').replace(/\[(branch|loop|unroll|flatten)\]/g, ''));
    const left = each.map(([name]) => name);
    await Promise.all(Array.from({ length: Abreast }, async () => {
      for (let name = left.shift(); name; name = left.shift()) told.push(await read(work, prefix, name));
    }));
  } finally {
    rmSync(work, { recursive: true });
  }
  return told.sort((a, b) => b.seconds - a.seconds);
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const names = process.argv.slice(2);
  for (const { name, seconds, bytes, wrong } of await timed(names.length ? names : Programs.map(([n]) => n))) console.log(wrong ? `${name}: ${wrong.slice(0, 600)}` : `${name}: ${seconds.toFixed(1)} s here, about ${(seconds * OnThePC).toFixed(0)} s on the user's PC, ${bytes} bytes`);
}
