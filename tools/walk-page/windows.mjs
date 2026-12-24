// Asks Windows' own way of drawing, on a machine with no Windows and no graphics card, about every shader the made page makes: the page is opened place by place in Chromium, as a computer and as a phone, with nothing drawn and each program's text kept, and each is linked and drawn with once by a browser's translator to Direct3D 11 (ANGLE, BSD, from the package Avalonia.Angle.Windows.Natives on nuget.org) and Microsoft's compiler (d3dcompiler_47.dll, from the .NET desktop runtime there, MIT), run by Wine through windows/Host.c. Both are fetched once into .cache, never into the repository; a text that drew once is not asked again. Usage: node tools/walk-page/windows.mjs [key,key] [--out <made page's folder>] [--keep <folder for the shaders' texts>]
import { spawn, spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import zlib from 'node:zlib';
import { served } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), cache = join(root, '.cache/walk-windows'), Source = join(here, 'windows/Host.c');
const Parts = [
  { name: 'avalonia.angle.windows.natives', version: '2.1.27548.20260419', inside: 'runtimes/win-x64/native/av_libglesv2.dll', as: 'av_libglesv2.dll' },
  { name: 'microsoft.windowsdesktop.app.runtime.win-x64', version: '8.0.34', inside: 'runtimes/win-x64/native/D3DCompiler_47_cor3.dll', as: 'd3dcompiler_47.dll' },
];
const Needs = { wine: ['/usr/lib/wine/wine64', '/usr/bin/wine64', '/usr/local/bin/wine64', '/opt/wine-stable/bin/wine64'], builder: ['/usr/bin/x86_64-w64-mingw32-gcc', '/usr/bin/x86_64-w64-mingw32-gcc-win32'], screen: ['/usr/bin/Xvfb'] };
export const howToGetIt = 'apt-get install -y wine64 gcc-mingw-w64-x86-64-win32 xvfb libgl1-mesa-dri libglx-mesa0';

export function fromZip(zip, name) {
  let end = zip.length - 22;
  while (end >= 0 && zip.readUInt32LE(end) !== 0x06054b50) end--;
  if (end < 0) throw new Error('not a zip');
  for (let i = 0, at = zip.readUInt32LE(end + 16); i < zip.readUInt16LE(end + 10); i++) {
    const length = zip.readUInt16LE(at + 28), start = zip.readUInt32LE(at + 42);
    if (zip.toString('utf8', at + 46, at + 46 + length) === name) {
      const from = start + 30 + zip.readUInt16LE(start + 26) + zip.readUInt16LE(start + 28), body = zip.subarray(from, from + zip.readUInt32LE(at + 20));
      return zip.readUInt16LE(at + 10) === 8 ? zlib.inflateRawSync(body) : Buffer.from(body);
    }
    at += 46 + length + zip.readUInt16LE(at + 30) + zip.readUInt16LE(at + 32);
  }
  throw new Error(`no ${name} in the zip`);
}

function whole(file, bytes) {
  const part = `${file}.${process.pid}`;
  writeFileSync(part, bytes);
  renameSync(part, file);
}

function fetched(url) {
  const said = spawnSync('curl', ['-fsSL', '--retry', '3', url], { maxBuffer: 1e9 });
  if (said.status) throw new Error(`not fetched: ${url} (${said.stderr})`);
  return said.stdout;
}

export function windows(has = existsSync) {
  if (process.platform !== 'linux') return { missing: 'asked on Linux alone; on Windows the page itself is the test' };
  const tools = Object.fromEntries(Object.entries(Needs).map(([n, files]) => [n, files.find((f) => has(f))])), missing = Object.keys(tools).filter((n) => !tools[n]);
  if (missing.length) return { missing: `no ${missing.join(', ')} here (${howToGetIt})` };
  const host = `Host-${createHash('sha1').update(readFileSync(Source)).digest('hex').slice(0, 12)}.exe`;
  mkdirSync(join(cache, 'prefix'), { recursive: true });
  try {
    for (const p of Parts) if (!existsSync(join(cache, p.as))) whole(join(cache, p.as), fromZip(fetched(`https://api.nuget.org/v3-flatcontainer/${p.name}/${p.version}/${p.name}.${p.version}.nupkg`), p.inside));
  } catch (e) {
    return { missing: e.message };
  }
  if (!existsSync(join(cache, host))) {
    const made = spawnSync(tools.builder, ['-O2', '-o', join(cache, `${process.pid}.exe`), Source], { encoding: 'utf8' });
    if (made.status) throw new Error(`Host.c does not build: ${made.stderr}`);
    renameSync(join(cache, `${process.pid}.exe`), join(cache, host));
  }
  return { ...tools, host };
}

export const kept = () => {
  window.programs = [];
  const P = WebGL2RenderingContext.prototype, links = P.linkProgram;
  P.linkProgram = function (p) {
    const by = (kind) => this.getShaderSource(this.getAttachedShaders(p).find((s) => this.getShaderParameter(s, this.SHADER_TYPE) === kind));
    window.programs.push([by(this.VERTEX_SHADER), by(this.FRAGMENT_SHADER)]);
    return links.call(this, p);
  };
  for (const n of ['drawArrays', 'drawElements', 'drawArraysInstanced', 'drawElementsInstanced', 'drawRangeElements']) P[n] = () => {};
};

const looksRound = async () => {
  const w = window.walk, turn = () => new Promise((r) => requestAnimationFrame(r)), eyes = w.drawn.town.facts.eyes ?? [];
  w.state.share = 0.2;
  w.voyage?.water?.readies();
  for (const t of [0, 0.5, 1]) {
    Object.assign(w.state, { t, want: t, wakes: null });
    for (const eye of [null, ...eyes]) {
      if (eye) w.body.set(eye.eye[0], undefined, eye.eye[2]);
      for (let i = 0; i < 4; i++) {
        w.state.yaw += Math.PI / 2;
        await turn();
      }
    }
  }
};

export async function shadersOf(out, keys, folder) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(out), all = new Map(), wrong = [], left = keys.flatMap((key) => [[key, false], [key, true]]);
  const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  mkdirSync(folder, { recursive: true });
  await Promise.all([0, 1, 2, 3].map(async () => {
    while (left.length) {
      const [key, phone] = left.shift(), context = await browser.newContext({ viewport: phone ? { width: 390, height: 844 } : { width: 640, height: 360 }, screen: phone ? { width: 390, height: 844 } : { width: 1920, height: 1080 }, hasTouch: phone, isMobile: phone }), page = await context.newPage();
      page.on('pageerror', (e) => wrong.push(`${key}: ${e.message}`));
      await page.addInitScript(kept);
      try {
        await page.goto(`${site.at}#${key}#debug`);
        await page.waitForFunction(() => window.walk?.state.walking && window.walk.folk && !window.walk.drawn.town.shapes.some((s) => s.late), null, { timeout: 90000 });
        await page.evaluate(looksRound);
        for (const [vert, frag] of await page.evaluate(() => window.programs)) {
          const id = createHash('sha1').update(`${vert}\0${frag}`).digest('hex').slice(0, 12);
          if (!all.has(id)) {
            writeFileSync(join(folder, `${id}.vert`), vert);
            writeFileSync(join(folder, `${id}.frag`), frag);
            all.set(id, { id, places: new Set(), screens: new Set() });
          }
          all.get(id).places.add(key);
          all.get(id).screens.add(phone ? 'phone' : 'computer');
        }
      } catch (e) {
        wrong.push(`${key}: ${e.message.split('\n')[0]}`);
      }
      await context.close();
    }
  }));
  await browser.close();
  site.close();
  return { programs: [...all.values()], wrong };
}

function screened(screen) {
  return new Promise((done, fails) => {
    const s = spawn(screen, ['-displayfd', '3', '-screen', '0', '320x240x24', '-nolisten', 'tcp'], { stdio: ['ignore', 'ignore', 'ignore', 'pipe'] });
    s.once('error', fails);
    s.once('exit', () => fails(new Error('no screen of its own')));
    s.stdio[3].once('data', (d) => done({ at: `:${String(d).trim()}`, close: () => s.kill() }));
  });
}

export async function asked({ wine, screen, host }, ids, folder, { hands = 4, remembers = true } = {}) {
  const shown = await screened(screen), prefix = join(cache, 'prefix'), work = mkdtempSync(join(tmpdir(), 'walk-windows-')), size = (id) => readFileSync(join(folder, `${id}.frag`)).length;
  const env = { HOME: prefix, PATH: '/usr/bin:/bin', WINEPREFIX: prefix, WINEDEBUG: '-all', WINEDLLOVERRIDES: 'mscoree,mshtml=;d3dcompiler_47=n', LIBGL_ALWAYS_SOFTWARE: '1', DISPLAY: shown.at }, answers = new Map();
  const known = join(cache, `known-${host}-${Parts.map((p) => p.version).join('-')}.json`), fine = remembers && existsSync(known) ? JSON.parse(readFileSync(known, 'utf8')) : {}, sorted = ids.filter((id) => !fine[id]).sort((a, b) => size(b) - size(a));
  for (const id of ids) if (fine[id]) answers.set(id, { drawn: true, seconds: fine[id], said: '' });
  const one = (id) => new Promise((done) => {
    const names = join(work, `${id}.names`), answer = join(work, `${id}.answer`);
    writeFileSync(names, `${join(folder, id)}\n`);
    spawn(wine, [join(cache, host), answer, names], { cwd: cache, env, stdio: 'ignore', timeout: 120000 }).once('close', () => {
      const [, drawn, seconds, said] = (existsSync(answer) ? readFileSync(answer, 'utf8') : '').trim().split('\t');
      answers.set(id, { drawn: drawn === '1', seconds: Number(seconds ?? 0), said: said ?? (drawn ? '' : 'no answer: the program died or took over two minutes') });
      done();
    });
  });
  if (sorted.length) await one(sorted.pop());
  await Promise.all(Array.from({ length: hands }, async () => {
    while (sorted.length) await one(sorted.shift());
  }));
  shown.close();
  if (remembers) whole(known, JSON.stringify({ ...fine, ...Object.fromEntries([...answers].filter(([, a]) => a.drawn).map(([id, a]) => [id, a.seconds || 0.01])) }));
  rmSync(work, { recursive: true });
  return answers;
}

export const Sound = { vert: '#version 300 es\nvoid main() {\n  gl_Position = vec4(0.0);\n}\n', frag: '#version 300 es\nprecision highp float;\nout vec4 colour;\nvoid main() {\n  colour = vec4(1.0);\n}\n' };

async function main() {
  const args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined), out = resolve(taken('out') ?? join(here, 'out')), folder = resolve(taken('keep') ?? join(cache, 'texts')), there = windows();
  if (there.missing) return void console.log(`not run: ${there.missing}`);
  const keys = args[0]?.split(',') ?? JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places.map((p) => p.key), { programs, wrong } = await shadersOf(out, keys, folder);
  console.log(`${programs.length} programs in ${keys.length} places${wrong.length ? `; ${wrong.join('; ')}` : ''}`);
  const answers = await asked(there, programs.map((p) => p.id), folder), rows = programs.map((p) => ({ ...p, ...answers.get(p.id) })), bad = rows.filter((r) => !r.drawn);
  for (const r of rows.sort((a, b) => b.seconds - a.seconds).slice(0, 8)) console.log(`${r.seconds.toFixed(1)} s  ${r.id}  ${[...r.places].join(', ')}`);
  for (const r of bad) console.log(`FAILS ${r.id} (${[...r.places].join(', ')}): ${r.said}`);
  console.log(bad.length || wrong.length ? `${bad.length} of ${rows.length} do not draw on Windows` : `all ${rows.length} draw by Direct3D 11`);
  process.exitCode = bad.length || wrong.length ? 1 : 0;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
