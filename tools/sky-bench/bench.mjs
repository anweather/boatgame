// The sky's pictures drawn without Unity (#1547): Sky.shader's pass and SkyCommon.hlsl as they stand, compiled by dxc to SPIR-V and drawn on a software Vulkan driver (Mesa's lavapipe), with the sky's small table and the tone curve drawn by their own shaders, the inputs from the game's plain code (Inputs/) or from a dump of a running game (dumper/); and a picture set beside a golden view by the golden views' own sums. Usage: tools/sky-bench/README.md.
import { createHash } from 'node:crypto';
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync, readdirSync, statSync, copyFileSync, linkSync, renameSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { countedShader, saidOf } from '../ashore-bench/counting.mjs';
import { capInPixels, capOnScreen, partsName, skyParts, looksOf, passProgram, countedMarch, countedTrace, endedMarch, endedTrace, marchEnds, camera, cameraPush, uniformBlock, toneNumbers, linearToRgb, png, horizonRow, madeWhole, oneAtATime, seenWidely } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const root = resolve(here, '../..');
const shaders = process.env.SKY_BENCH_SHADERS ?? join(root, 'unity/Assets/Boat/Scripts/Sky/Shaders');
const build = process.env.SKY_BENCH_BUILD ?? join(here, 'build');
const made = process.env.SKY_BENCH_INPUTS ?? join(build, 'inputs');
const windows = process.platform === 'win32', sdkHere = process.env.SKY_BENCH_VULKAN ?? '';

function arg(args, name, fallback) {
  const i = args.indexOf(`--${name}`);
  return i >= 0 ? args[i + 1] : fallback;
}

function all(args, name) {
  const out = [];
  args.forEach((a, i) => a === `--${name}` && out.push(args[i + 1]));
  return out;
}

function which(name, guesses) {
  const env = process.env[`SKY_BENCH_${name.toUpperCase().replace('-', '_')}`];
  if (env && existsSync(env)) return env;
  const found = windows ? spawnSync('where', [name], { encoding: 'utf8' }) : spawnSync('sh', ['-c', `command -v ${name}`], { encoding: 'utf8' });
  const onPath = found.status === 0 ? found.stdout.split(/\r?\n/)[0].trim() : '';
  if (onPath) return onPath;
  for (const g of guesses) {
    if (!existsSync(g.dir)) continue;
    for (const d of readdirSync(g.dir).sort().reverse()) {
      const p = join(g.dir, d, g.rest);
      if (existsSync(p)) return p;
    }
  }
  return null;
}

export function tools() {
  const sdk = [{ dir: '/opt/vksdk', rest: 'x86_64/bin/dxc' }];
  const ofSdk = (name) => (sdkHere && existsSync(join(sdkHere, 'Bin', name)) ? join(sdkHere, 'Bin', name) : null);
  const dxc = ofSdk('dxc.exe') ?? which('dxc', sdk);
  const cross = ofSdk('spirv-cross.exe') ?? which('spirv-cross', [{ dir: '/opt/vksdk', rest: 'x86_64/bin/spirv-cross' }]);
  const dotnet = which('dotnet', [{ dir: '/opt', rest: 'dotnet' }]);
  const missing = [];
  if (!dxc) missing.push('dxc (the Vulkan SDK\'s, or SKY_BENCH_DXC)');
  if (!cross) missing.push('spirv-cross (the Vulkan SDK\'s, or SKY_BENCH_SPIRV_CROSS)');
  if (!dotnet) missing.push('dotnet 8');
  if (!existsSync(sdkHere ? join(sdkHere, 'Include/vulkan/vulkan.h') : '/usr/include/vulkan/vulkan.h')) missing.push('the Vulkan headers (libvulkan-dev)');
  if (missing.length) throw new Error(`missing: ${missing.join(', ')}; README.md says how to get them`);
  const lib = join(dirname(dxc), '../lib');
  return { dxc, cross, dotnet, env: { ...process.env, LD_LIBRARY_PATH: [lib, process.env.LD_LIBRARY_PATH].filter(Boolean).join(':') } };
}

export function run(cmd, args, env) {
  const r = spawnSync(cmd, args, { env, encoding: 'utf8', maxBuffer: 64 << 20 });
  if (r.status !== 0) throw new Error(`${cmd} ${args.join(' ')} failed:\n${r.stdout}${r.stderr}`);
  return r.stdout + r.stderr;
}

const programs = [
  ['sky', 'Sky.shader', 0, ['SKY_KEPT']],
  ['sky-rays', 'Sky.shader', 0, ['SKY_KEPT_RAYS']],
  ['sky-stars', 'Sky.shader', 0, ['SKY_KEPT_STARS']],
  ['sky-rays-stars', 'Sky.shader', 0, ['SKY_KEPT_RAYS_STARS']],
  ['skymarch', 'Sky.shader', 0],
  ['skymarch-held', 'Sky.shader', 0, ['SKY_STARS_HELD']],
  ['table', 'SkyTable.shader', 0],
  ['tone', 'ToneCurve.shader', 0],
  ['tone-night', 'ToneCurve.shader', 0, ['NIGHT_EYE']],
  ['trace', 'CloudPass.shader', 0],
  ['trace-flash', 'CloudPass.shader', 0, ['SKY_FLASH']],
  ['trace-aloft', 'CloudPass.shader', 0, ['SKY_STORM_ALOFT']],
  ['trace-aloft-flash', 'CloudPass.shader', 0, ['SKY_STORM_ALOFT', 'SKY_FLASH']],
  ['rays', 'CloudPass.shader', 9],
  ['resolve', 'CloudPass.shader', 1],
  ['resolve-rays', 'CloudPass.shader', 1, ['SKY_RAYS']],
  ['line', 'CloudPass.shader', 3],
  ['line-flash', 'CloudPass.shader', 3, ['SKY_FLASH']],
  ['fields', 'CloudPass.shader', 5],
  ['wander', 'CloudPass.shader', 6],
  ['warp', 'CloudPass.shader', 7],
  ['push', 'CloudPass.shader', 8],
  ['cap', 'PeakCap.shader', 0],
  ['cap-pour', 'PeakCap.shader', 0, ['SKY_POUR']],
];

let partsRule;
export const partsIn = (globals) => (process.env.SKY_BENCH_PARTS === 'all' ? { rays: true, flash: true } : (partsRule ??= skyParts(readFileSync(join(here, '../../unity/Assets/Boat/Scripts/Sky/SkyParts.cs'), 'utf8')))(globals));

export const widths = (stage) => (process.env.SKY_BENCH_HALF === '1' ? ['-enable-16bit-types', '-Vd', '-T', `${stage}_6_2`] : ['-T', `${stage}_6_0`]);

export const drawnWide = (text) => (process.env.SKY_BENCH_HALF === '1' ? text.replace(/\bhalf4(?= \w+\([^)]*\) : SV_Target)/g, 'float4') : text);

const passAlone = { SKY_NO_STRIPES: 'trace', SKY_AT_ONCE: 'resolve' };

export const asUnityReads = ['-HV', '2018'];

export function compile(t, into = build, { defines = [], count = false, more = [] } = {}) {
  mkdirSync(into, { recursive: true });
  const kept = join(into, 'reflects.json');
  const include = join(here, 'include');
  const counting = join(into, 'counted');
  if (count) {
    mkdirSync(counting, { recursive: true });
    writeFileSync(join(counting, 'SkyCommon.hlsl'), (count === 'ends' ? endedMarch : countedMarch)(readFileSync(join(shaders, 'SkyCommon.hlsl'), 'utf8')));
    writeFileSync(join(counting, 'CloudTraced.hlsl'), (count === 'ends' ? endedTrace : countedTrace)(readFileSync(join(shaders, 'CloudTraced.hlsl'), 'utf8')));
  }
  const given = [...defines.filter((d) => !passAlone[d]).flatMap((d) => ['-D', `${d}=1`]), ...(count ? ['-D', 'BENCH_COUNT=1', '-I', counting] : [])];
  const dxc = (src, stage, entry, out, more = []) =>
    run(t.dxc, [...more, ...asUnityReads, '-spirv', '-fspv-entrypoint-name=main', ...widths(stage), '-E', entry, ...given, '-I', include, '-I', shaders, src, '-Fo', out], t.env);
  const reflects = {};
  for (const [name, file, index, parts = []] of [...programs, ...more]) {
    if (index >= readFileSync(join(shaders, file), 'utf8').split('HLSLPROGRAM').length - 1) continue;
    const p = passProgram(readFileSync(join(shaders, file), 'utf8'), index);
    const src = join(into, `${name}-pass.hlsl`);
    writeFileSync(src, count && name.startsWith('trace') ? p.text : drawnWide(name.startsWith('cap') ? capInPixels(p.text) : p.text));
    const own = [...parts, ...defines.filter((d) => passAlone[d] && name.startsWith(passAlone[d]))].flatMap((d) => ['-D', `${d}=1`]);
    dxc(src, 'ps', p.fragment, join(into, `${name}.frag.spv`), own);
    if (name.startsWith('cap')) writeFileSync(src, capOnScreen(p.text));
    if (file !== 'Sky.shader' && name !== 'table') dxc(src, 'vs', p.vertex, join(into, `${name}.vert.spv`));
    reflects[name] = JSON.parse(run(t.cross, [join(into, `${name}.frag.spv`), '--reflect'], t.env));
  }
  dxc(join(here, 'camera.hlsl'), 'vs', 'BenchVert', join(into, 'camera.vert.spv'));
  dxc(join(here, 'over.hlsl'), 'ps', 'BenchOver', join(into, 'over.frag.spv'));
  dxc(join(here, 'landlit.hlsl'), 'ps', 'BenchLandLit', join(into, 'landlit.frag.spv'));
  reflects.landlit = JSON.parse(run(t.cross, [join(into, 'landlit.frag.spv'), '--reflect'], t.env));
  reflects.over = JSON.parse(run(t.cross, [join(into, 'over.frag.spv'), '--reflect'], t.env));
  dxc(join(here, 'watch.hlsl'), 'ps', 'BenchWatch', join(into, 'watch.frag.spv'));
  reflects.watch = JSON.parse(run(t.cross, [join(into, 'watch.frag.spv'), '--reflect'], t.env));
  dxc(join(here, 'cap.hlsl'), 'ps', 'BenchCapOver', join(into, 'capover.frag.spv'));
  reflects.capover = JSON.parse(run(t.cross, [join(into, 'capover.frag.spv'), '--reflect'], t.env));
  hostBuilt(t);
  writeFileSync(kept, JSON.stringify(reflects));
  return reflects;
}

const sources = [here, join(here, 'include'), shaders, join(shaders, '../../Air/Shaders'), join(shaders, '../../World/Shaders'), join(shaders, '../../Light/Shaders')];

function filesUnder(folder) {
  return existsSync(folder) ? readdirSync(folder, { withFileTypes: true }).flatMap((f) => (f.isDirectory() ? (f.name === 'build' ? [] : filesUnder(join(folder, f.name))) : /\.(hlsl|shader|mjs)$/.test(f.name) ? [join(folder, f.name)] : [])).sort() : [];
}

export function compiledOnce(t, { defines = [], count = false, more = [] } = {}) {
  const key = createHash('sha1').update(JSON.stringify(more.length ? [defines, count, more] : [defines, count]));
  for (const f of new Set(sources.flatMap(filesUnder))) key.update(f).update(readFileSync(f));
  const folder = join(build, `spv-${key.digest('hex').slice(0, 16)}`);
  oneAtATime(`${folder}.lock`, () => madeWhole(folder, 'reflects.json', (into) => compile(t, into, { defines, count, more })));
  hostBuilt(t);
  return { folder, reflects: JSON.parse(readFileSync(join(folder, 'reflects.json'), 'utf8')) };
}

export function hostBuilt(t) {
  mkdirSync(build, { recursive: true });
  const host = join(build, windows ? 'host.exe' : 'host'), stale = () => !existsSync(host) || statSync(host).mtimeMs < statSync(join(here, 'host.c')).mtimeMs;
  if (stale()) oneAtATime(`${host}.lock`, () => {
    if (!stale()) return;
    const [cc, ...first] = (process.env.SKY_BENCH_CC ?? 'cc').split('|'), sdk = sdkHere ? ['-I', join(sdkHere, 'Include'), '-L', join(sdkHere, 'Lib'), '-lvulkan-1'] : ['-lvulkan'];
    run(cc, [...first, '-O2', '-o', `${host}.new`, join(here, 'host.c'), ...sdk], t.env);
    renameSync(`${host}.new`, host);
  });
  return host;
}

const newest = (folder) => Math.max(...readdirSync(folder).filter((f) => /\.(cs|csproj)$/.test(f)).map((f) => statSync(join(folder, f)).mtimeMs));

export const nightSaid = () => ['BENCH_MOON_START', 'BENCH_CLOUD_GLOW', 'BENCH_USED_TO_THE_DARK', 'BENCH_NIGHT_EYE', 'BENCH_CLEAR_EVENING', 'BENCH_HIGH_CLOUDS', 'BENCH_FIND_THE_WAY'].map((n) => (process.env[n] ? `-${n.slice(6).toLowerCase()}${process.env[n]}` : '')).join('');

export function inputs(t, view) {
  const key = `seed${view.seed}-w${view.world}-h${view.hour}-x${view.x}-z${view.z}-e${view.eye}${view.weather ? `-${view.weather.replace(/[^a-z0-9.]+/gi, '_')}` : ''}${view.looks ? `-${view.looks}` : ''}${process.env.SKY_BENCH_STARS ? `-s${process.env.SKY_BENCH_STARS.replace(/[^a-z0-9]+/gi, '_')}` : ''}${view.month ? `-m${view.month}` : ''}${process.env.SKY_BENCH_SADDLE ? `-saddle${process.env.SKY_BENCH_SADDLE.replace(/[^a-z0-9.]+/gi, '_')}` : ''}${process.env.SKY_BENCH_FAIR ? `-f${process.env.SKY_BENCH_FAIR}` : ''}` + nightSaid();
  return madeWhole(join(made, key), 'inputs.json', (into) =>
    run(t.dotnet, [plainBuilt(t), into, view.seed, view.world, view.hour, view.x, view.z, view.eye, view.weather ?? '', view.looks ?? '', view.month ?? ''], t.env));
}

export function plainBuilt(t) {
  const plain = join(here, 'build', 'skyinputs'), dll = join(plain, 'skyinputs.dll'), stale = () => !existsSync(dll) || statSync(dll).mtimeMs < Math.max(newest(join(here, 'Inputs')), newest(join(root, 'unity/Assets/Boat/Scripts/Sky')));
  if (stale()) oneAtATime(join(here, 'build', 'skyinputs.lock'), () => stale() && run(t.dotnet, ['build', join(here, 'Inputs'), '-c', 'Release', '-o', plain], t.env));
  return dll;
}

const nothing = { dims: 2, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear' };
const blackOf = (image) => (image.type === 'texture3D' ? 'black3d' : image.type === 'texture2DArray' ? 'blackslices' : 'black');

function laid(from, to) {
  rmSync(to, { force: true });
  try {
    linkSync(from, to);
  } catch {
    copyFileSync(from, to);
  }
}

export class Sequence {
  constructor(folder, compiled = build) {
    this.folder = folder;
    this.compiled = compiled;
    this.lines = [];
    this.unset = new Set();
    this.missing = new Set();
    this.files = 0;
    this.sizes = new Map();
    this.ways = new Map();
    this.counts = new Set();
    this.counted = null;
    mkdirSync(folder, { recursive: true });
  }

  texture(name, tex) {
    const file = `${name.replace(/^_/, '')}.f32`;
    if (tex.data) writeFileSync(join(this.folder, file), Buffer.from(tex.data.buffer, tex.data.byteOffset, tex.data.byteLength));
    else laid(tex.path, join(this.folder, file));
    this.ways.set(name, `${tex.wrap} ${tex.filter === 'aniso' ? 'linear slanted' : tex.filter}`);
    this.lines.push(`tex ${name} ${tex.dims} ${tex.width} ${tex.height} ${tex.depth} ${tex.mips} ${tex.channels} ${tex.wrap} ${tex.filter} ${file}`);
  }

  blacks() {
    this.texture('black', { ...nothing, data: new Float32Array(4) });
    this.texture('black3d', { ...nothing, dims: 3, data: new Float32Array(4) });
    this.texture('blackslices', { ...nothing, dims: 4, depth: 2, data: new Float32Array(8) });
  }

  target(name, width, height, channels = 4, wrap = 'clamp', half = false) {
    const line = `target ${name} ${width} ${height} ${channels} ${wrap} linear${half ? ' half' : ''}`;
    if (!this.lines.includes(line)) this.lines.push(line);
    this.sizes.set(name, { width, height });
  }

  pass(program, reflect, { vert, globals, push, outputs, images }) {
    const n = this.files++, from = this.lines.length;
    const block = uniformBlock(reflect, globals);
    block.unset.forEach((u) => this.unset.add(u));
    writeFileSync(join(this.folder, `ubo${n}.bin`), block.bytes);
    let pushFile = '-';
    if (push) {
      pushFile = `push${n}.bin`;
      writeFileSync(join(this.folder, pushFile), push);
    }
    this.lines.push(`pass ${vert} ${program}.frag.spv ${block.binding} ubo${n}.bin ${pushFile} ${outputs.join(',')}`);
    const samplers = reflect.separate_samplers ?? [], own = (image) => samplers.find((s) => s.name === `sampler${image.name}`);
    for (const s of samplers.filter((s) => !reflect.separate_images.some((i) => own(i) === s))) this.lines.push(`sampler ${s.binding} ${this.ways.get(s.name.slice('sampler'.length)) ?? 'clamp linear'}`);
    for (const image of reflect.separate_images) {
      const name = images[image.name] ?? (this.known.has(image.name) ? image.name : null), sampler = own(image), seen = name ?? blackOf(image);
      if (!name) this.missing.add(image.name);
      this.lines.push(sampler ? `bind ${image.binding} ${sampler.binding} ${seen}` : `image ${image.binding} ${seen}`);
    }
    if (this.counted?.has(program)) this.countedToo(program, outputs, from);
  }

  countedToo(program, outputs, from) {
    const own = this.lines.splice(from), into = outputs.map((_, k) => `sums-${program}-${k}`), { width, height } = this.sizes.get(outputs[0]);
    for (const name of into) this.target(name, width, height);
    this.lines.push(...own.map((l, i) => (i === 0 ? l.replace(`${program}.frag.spv`, `${program}-counted.frag.spv`).replace(/\S+$/, into.join(',')) : l)), ...own);
    this.counts.add(program);
  }

  countsRead(t, skyShare = 1) {
    for (const program of this.counts) this.lines.push(`save sums-${program}-0 sums-${program}.f32`);
    this.run(t);
    return Object.fromEntries([...this.counts].map((program) => {
      const { width, height } = this.sizes.get(`sums-${program}-0`), { share, sums, reads, worst } = saidOf(this.read(`sums-${program}.f32`).subarray(0, width * Math.ceil(height * (program.startsWith('sky') ? skyShare : 1)) * 4), width);
      return [program, { dots: Math.round(share * width * Math.ceil(height * (program.startsWith('sky') ? skyShare : 1))), sums, reads, worst }];
    }));
  }

  run(t) {
    for (const spv of readdirSync(this.compiled).filter((f) => f.endsWith('.spv'))) copyFileSync(join(this.compiled, spv), join(this.folder, spv));
    writeFileSync(join(this.folder, 'manifest.txt'), this.lines.join('\n') + '\n');
    return run(hostBuilt(t), [this.folder], t.env);
  }

  read(file) {
    const out = readFileSync(join(this.folder, file));
    return new Float32Array(out.buffer, out.byteOffset, out.byteLength / 4);
  }
}

export function counted(px) {
  const rays = [];
  for (let i = 0; i < px.length; i += 4) if (px[i] >= 0) rays.push([px[i], px[i + 1], px[i + 2], px[i + 3]]);
  const of = (k) => {
    const v = rays.map((r) => r[k]).sort((a, b) => a - b);
    return { mean: v.reduce((a, b) => a + b, 0) / Math.max(v.length, 1), p99: v[Math.floor(v.length * 0.99)] ?? 0, worst: v[v.length - 1] ?? 0 };
  };
  return { rays: rays.length, steps: of(0), looks: of(1), cloudReads: of(2), reads: of(3) };
}

const endPaint = [[40, 40, 40], [70, 130, 200], [235, 235, 235], [240, 170, 40], [220, 40, 40]];

export function ended(out, px, width, height, light) {
  const across = (n) => Math.ceil(Math.max(16, Math.round(n * cloudScale)) / (light?.sparse ?? 2)), w = across(width), h = across(height), why = Buffer.alloc(w * h * 3), far = Buffer.alloc(w * h * 3);
  const rays = Array.from({ length: w * h }, (_, i) => px.slice(i * 4, i * 4 + 4));
  rays.forEach(([end, t], k) => {
    if (end < 0) return;
    const i = (h - 1 - Math.floor(k / w)) * w + (k % w);
    why.set(endPaint[end], i * 3);
    far.fill(Math.round((255 * Math.log2(1 + Math.min(t, 120000) / 1000)) / Math.log2(121)), i * 3, i * 3 + 3);
  });
  mkdirSync(dirname(out), { recursive: true });
  writeFileSync(out, png(w, h, why));
  writeFileSync(out.replace(/\.png$/, '.far.png'), png(w, h, far));
  const traced = rays.filter(([end]) => end >= 0), tired = traced.filter(([end]) => end >= 3).map(([, t]) => t).sort((a, b) => a - b);
  return { rays: traced.length, ends: Object.fromEntries(marchEnds.map((name, k) => [name, traced.filter(([end]) => end === k).length])), tiredAt: tired.length ? { nearest: tired[0], half: tired[tired.length >> 1], farthest: tired.at(-1) } : null };
}

const turns = [[0, 0], [1, 1], [1, 0], [0, 1]];

export function lightClouds(cloudsLightCs) {
  const number = (name) => Number(new RegExp(`\\b${name} = ([\\d.]+)f?[,;]`).exec(cloudsLightCs)[1]);
  const sparse = number('Sparse'), order = /Order = \{([^}]+)\}/.exec(cloudsLightCs)[1].split(',').map(Number);
  return { sparse, turns: order.map((k) => [k % sparse, Math.floor(k / sparse)]), scale: number('StepScale'), most: number('StepsMost'), blend: number('Blend'), raysBlend: number('RaysBlend'), untraced: number('UntracedShare') };
}
const cloudScale = 0.5, cloudBlend = 0.15, blendKept = (g) => (g._CloudFluff?.[0] > 0 ? Number(/BlendKept = ([\d.]+)f/.exec(readFileSync(join(shaders, '..', 'CloudFluff.cs'), 'utf8'))[1]) : 1), raysBlend = 0.03, quarterRays = 2.5;

export function quickClouds(cloudsSpreadCs) {
  const side = Number(/Many = (\d+)/.exec(cloudsSpreadCs)[1]), order = /Order = \{([^}]+)\}/.exec(cloudsSpreadCs)[1].split(',').map(Number);
  return { sparse: side, turns: order.map((k) => [k % side, Math.floor(k / side)]), scale: 1, most: 0, blend: cloudBlend, raysBlend: Math.min(1, raysBlend * 0.625 * side * side), untraced: -Number(/Between = ([\d.]+)f/.exec(cloudsSpreadCs)[1]) };
}

export const wallAt = (from, speed, { fov, width, height }, since, rate) => 0.5 + Math.tan(((from + (speed * since) / rate) * Math.PI) / 180) / (2 * Math.tan((fov * Math.PI) / 360) * (width / height));

export function openTiles(share, dotsAcross, dotsDown) {
  const wide = Math.ceil(dotsAcross / openTile), high = Math.ceil(dotsDown / openTile), data = new Float32Array(wide * high * 4);
  for (let i = 0; i < wide * high; i++) data[i * 4] = (i % wide) * openTile < share * dotsAcross ? 1 : 0;
  return { dims: 2, width: wide, height: high, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'point', data };
}

const openTile = 4;

const fromAbove = () => {
  const text = readFileSync(join(shaders, '..', 'CloudSea.cs'), 'utf8'), number = (name) => Number(new RegExp(`${name} = ([\\d.]+)f`).exec(text)?.[1]);
  return number('HeldFromAbove') ? { untraced: number('HeldFromAbove'), blend: number('BlendFromAbove'), struckBlend: number('StruckBlend') || undefined } : {};
};

function parseSets(list) {
  const out = {};
  for (const s of list) {
    const [name, values] = s.split('=');
    out[name] = values.split(',').map(Number);
  }
  return out;
}

const hazeWays = 256, hazeOverTheLine = 0.003, hazeLooks = 4;

export function meanOfLooks(drawn) {
  const row = hazeWays * 4, rows = drawn.length / row;
  return seenWidely(Array.from({ length: row }, (_, i) => Array.from({ length: rows }, (_, r) => drawn[r * row + i]).reduce((sum, v) => sum + v, 0) / rows));
}

export function skyBegun(seq, textures, folder) {
  seq.known = new Set(Object.keys(textures));
  for (const [name, tex] of Object.entries(textures)) seq.texture(name, { ...tex, path: join(folder, tex.file) });
  seq.blacks();
  return seq;
}

export function skyReady(seq, reflects, globals) {
  const fluffed = globals._CloudFluff?.[0] > 0 ? [['_CloudFields', 'fields', 1024], ['_CloudWander', 'wander', 256]] : [];
  for (const [name, pass, side] of [...fluffed, ['_CloudWarp', 'warp', 64], ['_CloudPush', 'push', 64]].filter(([name, pass]) => reflects[pass] && !seq.known.has(name))) {
    seq.target(name, side, side, 4, 'repeat');
    seq.pass(pass, reflects[pass], { vert: `${pass}.vert.spv`, globals, outputs: [name], images: {} });
    seq.known.add(name);
  }
  if (seq.known.has('_SkyTable')) return;
  const [w, h] = globals._SkyTableSize ?? [192, 108];
  seq.target('_SkyTable', w, h);
  seq.pass('table', reflects.table, { vert: 'camera.vert.spv', globals, push: cameraPush(camera({ yaw: 0, pitch: 0, fov: 60, width: w, height: h })), outputs: ['_SkyTable'], images: {} });
  seq.known.add('_SkyTable');
}

export function hazeLine(seq, reflects, globals) {
  const program = partsName('line', { flash: partsIn(globals).flash });
  seq.target('line', hazeWays, readFileSync(join(shaders, 'CloudPass.shader'), 'utf8').includes('int looks') ? 1 : hazeLooks);
  seq.pass(program, reflects[program], {
    vert: 'line.vert.spv', globals: { ...globals, _HazeLine: [hazeWays, hazeOverTheLine, hazeLooks, 0], _HazeGrey: globals._HazeGrey ?? globals._HorizonColor, _CloudStepScale: 1, _CloudStepsMost: 0 }, outputs: ['line'], images: {},
  });
  seq.lines.push('save line line.f32');
}

function farHazeRing(t, given, folder, reflects, globals, run, spv, asked = null) {
  const seq = skyBegun(new Sequence(join(build, `${run}-line`), spv), given.textures, folder);
  seq.counted = asked?.programs ?? null;
  skyReady(seq, reflects, globals);
  hazeLine(seq, reflects, globals);
  if (asked) Object.assign(asked.said, seq.countsRead(t));
  else seq.run(t);
  return meanOfLooks(seq.read('line.f32'));
}

export function lookOf(cam, eye, width, height) {
  const tr = cam.tanRight, tu = cam.tanUp;
  return {
    _CloudViewRight: cam.right, _CloudViewUp: cam.up, _CloudViewForward: cam.forward, _CloudViewTan: [tr, tu],
    _PrevViewRight: cam.right, _PrevViewUp: cam.up, _PrevViewForward: cam.forward, _PrevViewTan: [tr, tu],
    _ScaledScreenParams: [width, height, 1 + 1 / width, 1 + 1 / height],
    unity_MatrixInvVP: [...cam.right.map((v) => v * tr), 0, ...cam.up.map((v) => v * tu), 0, 0, 0, 0, 0, ...cam.forward.map((v, i) => v + eye[i]), 1],
  };
}

const seenBefore = ({ cam, eye }, now) => ({
  _PrevViewRight: cam.right, _PrevViewUp: cam.up, _PrevViewForward: cam.forward, _PrevViewTan: [cam.tanRight, cam.tanUp], _CloudMoved: now.map((v, i) => v - eye[i]),
});

export function wayMoved({ yaw, pitch, fov, width, height }, eye, { turned = 0, tipped = 0, turns = 0, tips = 0, flies = [0, 0, 0], holds = 0 }, settle, rate = 60, frames = Infinity) {
  return (f) => {
    const since = Math.max(Math.min(f, frames - holds - 1) - settle + 1, 0), t = since / rate, on = since > 0 ? 1 : 0;
    return { cam: camera({ yaw: yaw - (1 - on) * turned + turns * t, pitch: pitch - (1 - on) * tipped + tips * t, fov, width, height }), eye: eye.map((v, i) => v + flies[i] * t) };
  };
}

export const stormAloft = (globals) => globals._CloudSea?.[0] > 0 && globals._StormAfarWay?.[3] > 0 && globals._WorldSpaceCameraPos[1] > globals._CloudBase[0];

export function skyPasses(seq, reflects, { base, sets, cam, width, height, frames, direct, light, count, moves, shown, stars = false, watch = false, whole = true, traces = false, each = () => ({}), wall = null }) {
  const viewGlobals = lookOf(cam, base._WorldSpaceCameraPos, width, height);
  const g = (more) => ({ ...base, ...viewGlobals, ...more, ...sets });
  const how = light ?? { sparse: 2, turns, scale: 1, most: 0, blend: cloudBlend, raysBlend: Math.min(1, raysBlend * quarterRays), untraced: 0, ...(base._CloudSea?.[0] > 0 && base._WorldSpaceCameraPos[1] > base._CloudBase[0] ? fromAbove() : {}) };
  skyReady(seq, reflects, g({}));
  const parts = { ...partsIn(g({})), stars }, trace = partsName(stormAloft(g({})) && existsSync(join(shaders, 'StormAloft.hlsl')) ? 'trace-aloft' : 'trace', { flash: parts.flash }), resolved = partsName('resolve', { rays: parts.rays });
  let clouds = {};
  if (!direct) {
    const w = Math.max(16, Math.round(width * cloudScale)), h = Math.max(16, Math.round(height * cloudScale));
    const tw = Math.ceil(w / how.sparse), th = Math.ceil(h / how.sparse);
    for (const k of [0, 1]) {
      seq.target(`kept${k}`, w, h, 4, 'clamp', !whole);
      seq.target(`raysKept${k}`, w, h, whole ? 4 : 2, 'clamp', !whole);
    }
    const texel = [1 / w, 1 / h, w, h];
    let write = 0;
    for (let f = 0; f < frames; f++) {
      const traced = traces ? `traced${f}` : 'traced', raysTraced = traces ? `raysTraced${f}` : 'raysTraced';
      seq.target(traced, tw, th, 4, 'clamp', !whole);
      seq.target(raysTraced, tw, th, whole ? 4 : 2, 'clamp', !whole);
      if (traces) seq.lines.push(`save ${traced} ${traced}.f32`, `save ${raysTraced} ${raysTraced}.f32`);
      const turn = how.turns[f % how.turns.length], now = moves?.(f), before = moves?.(Math.max(f - 1, 0));
      const flickers = base._StarLook ? { _StarLook: [base._StarLook[0], base._StarLook[1], base._StarLook[2] + f / 60, 0] } : {};
      const seen = now ? { ...lookOf(now.cam, now.eye, width, height), _WorldSpaceCameraPos: now.eye, ...seenBefore(before, now.eye), ...flickers } : { _CloudMoved: [0, 0, 0], ...flickers };
      const { struck, ...told } = each(f), now_ = struck ? { ...how, untraced: 1, blend: how.struckBlend ?? cloudBlend } : how;
      const behind = wall ? { _CloudOpen: `open${f}` } : {};
      if (wall) seq.texture(behind._CloudOpen, openTiles(wall(f), tw, th));
      const frame = { ...seen, ...told, ...(wall ? { _CloudOpenAsked: 1 } : {}), _CloudFrame: f % 1024, _CloudSparse: [turn[0], turn[1], how.sparse, now_.untraced], _CloudTexel: texel, _CloudStepScale: how.scale, _CloudStepsMost: how.most };
      const traceNow = told._FlashColor?.[0] > 0 && !parts.flash ? partsName(trace, { flash: true }) : trace;
      seq.pass(traceNow, reflects[traceNow], { vert: 'trace.vert.spv', globals: g(frame), outputs: [traced, raysTraced], images: behind });
      if (parts.rays && reflects.rays) {
        seq.pass('rays', reflects.rays, { vert: 'rays.vert.spv', globals: g(frame), outputs: [traced, raysTraced], images: {} });
        seq.lines.push('mask 0 0', 'mask 1 1');
      }
      if (count) return { g, clouds };
      seq.pass(resolved, reflects[resolved], {
        vert: 'resolve.vert.spv',
        globals: g({ ...frame, _CloudBlend: now_.blend * blendKept(base), _CloudRaysBlend: how.raysBlend, _CloudHistoryValid: f > 0 ? 1 : 0, _CloudFreshSoft: base._CloudFluff?.[0] > 0 ? 1 : 0, _CloudStepScale: 1 }),
        outputs: [`kept${write}`, `raysKept${write}`],
        images: { ...behind, _CloudTraced: traced, _CloudHistory: `kept${1 - write}`, _CloudRaysTraced: raysTraced, _CloudRaysHistory: `raysKept${1 - write}` },
      });
      if (watch) {
        seq.target(`watched${f}`, 1, 1);
        seq.pass('watch', reflects.watch, { vert: 'resolve.vert.spv', globals: g({}), outputs: [`watched${f}`], images: { _WatchTraced: traced, _WatchKept: `kept${write}`, _WatchRaysTraced: raysTraced, _WatchRaysKept: `raysKept${write}` } });
        seq.lines.push(`save watched${f} watched${f}.f32`);
      }
      write = 1 - write;
      shown?.(f, { g: (more) => g({ ...seen, ...more }), clouds: { _CloudsTex: `kept${1 - write}`, _CloudRaysTex: `raysKept${1 - write}` }, parts, cam: now?.cam ?? cam });
    }
    clouds = { _CloudsTex: `kept${1 - write}`, _CloudRaysTex: `raysKept${1 - write}` };
  }
  const last = moves?.(frames - 1), seen = last ? { ...lookOf(last.cam, last.eye, width, height), _WorldSpaceCameraPos: last.eye } : {}, drawn = { g: (more) => g({ ...seen, ...more }), clouds, parts };
  skyWithClouds(seq, reflects, drawn, last?.cam ?? cam, width, height, direct);
  return drawn;
}

function skyWithClouds(seq, reflects, { g, clouds, parts }, cam, width, height, direct) {
  seq.target('sky', width, height);
  const skybox = direct ? 'skymarch' : partsName('sky', { rays: parts.rays, stars: parts.stars });
  seq.pass(skybox, reflects[skybox], {
    vert: 'camera.vert.spv', globals: g({ _CloudStepScale: direct ? 0.35 : 1 }),
    push: cameraPush(cam), outputs: ['sky'], images: clouds,
  });
}

export function cloudsLaidOver(seq, reflects, { g, clouds }, cam, width, height, under = 'sky') {
  if (!clouds._CloudsTex || !(g({})._CloudSea?.[0] > 0)) return under;
  seq.target('laid', width, height);
  seq.pass('over', reflects.over, { vert: 'camera.vert.spv', globals: g({}), push: cameraPush(cam), outputs: ['laid'], images: { _BenchSky: under, _BenchClouds: clouds._CloudsTex } });
  return 'laid';
}

export function landLaidOver(seq, reflects, { g, clouds }, cam, width, height, under) {
  if (!clouds._CloudsTex || !(g({})._LandLitHigh?.[0] > 0)) return under;
  seq.target('landlit', width, height);
  seq.pass('landlit', reflects.landlit, { vert: 'camera.vert.spv', globals: g({}), push: cameraPush(cam), outputs: ['landlit'], images: { _BenchSky: under, _BenchClouds: clouds._CloudsTex, _BenchSeen: 'raysTraced' } });
  return 'landlit';
}

export function capLaidOver(seq, reflects, g, cam, width, height, under) {
  if (!(g({})._CloudFluff?.[0] > 0) || !g({})._PeakCap || !reflects.cap) return under;
  seq.target('cap', width, height);
  seq.target('capBegins', width, height);
  const cap = g({})._BenchPour?.[0] > 0 && reflects['cap-pour'] ? 'cap-pour' : 'cap';
  seq.pass(cap, reflects[cap], { vert: 'cap.vert.spv', globals: g({}), outputs: ['cap', 'capBegins'], images: {} });
  seq.target('capped', width, height);
  seq.pass('capover', reflects.capover, { vert: 'camera.vert.spv', globals: g({}), push: cameraPush(cam), outputs: ['capped'], images: { _BenchSky: under, _BenchCap: 'cap', _BenchCapBegins: 'capBegins' } });
  return 'capped';
}

function facing(view, given, fromDump) {
  if (fromDump) {
    const [fx, fy, fz] = given.made.forward;
    return { yaw: (Math.atan2(fx, fz) * 180) / Math.PI, pitch: (Math.asin(fy) * 180) / Math.PI, fov: given.made.fov };
  }
  return { yaw: bearing(view.yaw, given.globals), pitch: view.pitch, fov: view.fov };
}

export function bearing(yaw, globals) {
  const body = /^(sun|moon)([+-].*)?$/.exec(yaw);
  if (!body) return Number(yaw);
  const [x, , z] = body[1] === 'sun' ? globals._TrueSun : globals._MoonDir;
  return (Math.atan2(x, z) * 180) / Math.PI + Number(body[2] ?? 0);
}

function maskWritten(out, kept, width, height) {
  const w = Math.max(16, Math.round(width * cloudScale)), h = Math.max(16, Math.round(height * cloudScale)), grey = Buffer.alloc(w * h * 3);
  for (let i = 0; i < w * h; i++) grey.fill(Math.round(Math.min(Math.max(1 - kept[i * 4 + 3], 0), 1) * 255), i * 3, i * 3 + 3);
  writeFileSync(out.replace(/\.png$/, '.mask.png'), png(w, h, grey));
}

export function draw(args) {
  try {
    return drawn(args);
  } finally {
    for (const of of ['', '-line']) rmSync(join(build, `run-${process.pid}${of}`), { recursive: true, force: true });
  }
}

function drawn(args) {
  const began = Date.now();
  const [width, height] = arg(args, 'size', '1280x720').split('x').map(Number);
  const view = {
    seed: arg(args, 'seed', '1'), world: arg(args, 'world', '2400'), hour: arg(args, 'hour', '12'),
    x: arg(args, 'x', '0'), z: arg(args, 'z', '0'), eye: arg(args, 'eye', '1.7'), weather: arg(args, 'weather', ''), looks: looksOf(arg(args, 'looks', 'all')).sky, month: arg(args, 'month', ''),
    yaw: arg(args, 'yaw', '0'), pitch: Number(arg(args, 'pitch', '10')), fov: Number(arg(args, 'fov', '60')),
  };
  const count = args.includes('--ends') ? 'ends' : args.includes('--count'), direct = args.includes('--direct'), runNamed = arg(args, 'run', ''), runName = runNamed || `run-${process.pid}`;
  const frames = count ? 1 : Number(arg(args, 'frames', '48'));
  const out = resolve(arg(args, 'out', join(build, 'sky.png')));
  const t = tools();
  const folder = resolve(arg(args, 'inputs', '') || inputs(t, view));
  const given = JSON.parse(readFileSync(join(folder, 'inputs.json'), 'utf8'));
  const summed = args.includes('--sums');
  const compiling = Date.now();
  const { folder: spv, reflects } = compiledOnce(t, { defines: [...all(args, 'define'), given.keyword ?? '', ...(given.asked ?? [])].filter(Boolean), count, more: summed ? shadedOver : [] });
  const asked = summed ? countersFor(t, spv, reflects) : null;
  const compiled = (Date.now() - compiling) / 1000;
  const sets = parseSets(all(args, 'set'));
  const base = { ...given.globals, ...toneNumbers(readFileSync(join(shaders, '..', 'ToneCurve.cs'), 'utf8')) };
  const fromDump = given.made?.forward && !args.includes('--yaw');
  Object.assign(view, facing(view, given, fromDump));
  const cam = camera({ yaw: view.yaw, pitch: view.pitch, fov: view.fov, width, height });
  const report = { view, frames: direct ? 0 : frames, path: direct ? 'the skybox marching the clouds itself' : 'the cloud pass traced and kept, the skybox laying it in', inputs: folder, made: given.made, here: given.here, camera: fromDump ? 'the dump\'s' : 'given', seconds: { compile: compiled } };

  if (!fromDump && !count && !args.includes('--flat-haze')) {
    base._FarHaze = farHazeRing(t, given, folder, reflects, { ...base, ...lookOf(cam, base._WorldSpaceCameraPos, width, height), ...sets }, runName, spv, asked);
    base.unity_FogColor = [0, 1, 2, 3].map((c) => c === 3 ? 1 : base._FarHaze.reduce((sum, v, i) => sum + (i % 4 === c ? v : 0), 0) / hazeWays);
  }
  if (args.includes('--line')) return { ways: Array.from({ length: hazeWays }, (_, i) => base._FarHaze.slice(i * 4, i * 4 + 3)) };
  const seq = skyBegun(new Sequence(join(build, runName), spv), given.textures, folder);
  const light = args.includes('--light') ? lightClouds(readFileSync(join(shaders, '..', 'CloudsLight.cs'), 'utf8')) : null;
  seq.counted = asked?.programs ?? null;
  const rate = Number(arg(args, 'at', '60')), spreadCs = readFileSync(join(shaders, '..', 'CloudsSpread.cs'), 'utf8'), quick = !light && rate > Number(/Quick = 1f \/ (\d+)f/.exec(spreadCs)[1]) ? quickClouds(spreadCs) : null;
  const film = Number(arg(args, 'film', '0')), only = arg(args, 'shows', '').split(',').filter(Boolean).map(Number), every = Number(arg(args, 'every', '1')), of = (name) => Number(arg(args, name, '0'));
  const moved = { turned: of('turned'), tipped: of('tipped'), turns: of('turns'), tips: of('tips'), flies: arg(args, 'flies', '0,0,0').split(',').map(Number), holds: of('holds') };
  report.moved = moved;
  const settled = frames - moved.holds - Math.max(of('moving') || film, 1);
  const moves = Object.values(moved).flat().some((v) => v !== 0) ? wayMoved({ yaw: view.yaw, pitch: view.pitch, fov: view.fov, width, height }, base._WorldSpaceCameraPos, moved, settled, rate, frames) : undefined;
  const wallSaid = arg(args, 'wall', ''), [wallFrom, wallSpeed] = wallSaid.split(',').map(Number), wall = wallSaid ? (f) => wallAt(wallFrom, wallSpeed, { fov: view.fov, width, height }, Math.max(Math.min(f, frames - moved.holds - 1) - settled + 1, 0), rate) : null;
  const toned = (made, camNow, into) => {
    const seen = capLaidOver(seq, reflects, made.g, camNow, width, height, landLaidOver(seq, reflects, made, camNow, width, height, cloudsLaidOver(seq, reflects, made, camNow, width, height)));
    seq.target(into, width, height);
    seq.pass('tone', reflects.tone, { vert: 'tone.vert.spv', globals: made.g({}), outputs: [into], images: { _BlitTexture: seen } });
    seq.lines.push(`save ${into} ${into}.f32`);
  };
  const told = arg(args, 'each', ''), frameTold = told ? JSON.parse(readFileSync(resolve(told), 'utf8')) : [], each = (f) => frameTold[Math.max(f - frames + film, 0)] ?? {};
  const shown = film > 0 ? (f, made) => {
    if (f < frames - film || (only.length ? !only.includes(f - frames + film) : (f - frames + film) % every)) return;
    skyWithClouds(seq, reflects, made, made.cam, width, height, direct);
    toned(made, made.cam, `film${f - frames + film}`);
  } : undefined;
  const drawnSky = skyPasses(seq, reflects, { base, sets, cam, width, height, frames, direct, light: light ?? quick, count, moves, shown, stars: args.includes('--many-stars'), watch: args.includes('--watch'), whole: !args.includes('--as-kept'), traces: args.includes('--traces'), each, wall });
  if (count) {
    seq.lines.push('save traced counted.f32');
    seq.run(t);
    if (count === 'ends') return { ...ended(out, seq.read('counted.f32'), width, height, light), here: given.here };
    return { ...counted(seq.read('counted.f32')), here: given.here };
  }
  const { clouds } = drawnSky;
  if (summed) {
    shadeCounted(seq, reflects, drawnSky.g({}), base._WorldSpaceCameraPos);
    capLaidOver(seq, reflects, drawnSky.g, cam, width, height, 'sky');
    return { ...aPicture({ ...asked.said, ...seq.countsRead(t, Math.min(Math.max(horizonRow(view.pitch, view.fov), 0), 1)) }, width * height), here: given.here, form: given.keyword ?? '' };
  }
  toned(drawnSky, moves?.(frames - 1).cam ?? cam, 'toned');
  const masked = args.includes('--mask') && clouds._CloudsTex;
  if (masked) seq.lines.push(`save ${clouds._CloudsTex} clouds.f32`);
  const drawn = Date.now();
  seq.run(t);
  report.seconds.draw = (Date.now() - drawn) / 1000;
  if (args.includes('--watch')) report.watched = Array.from({ length: frames }, (_, f) => [...seq.read(`watched${f}.f32`)]);
  report.unset = [...seq.unset].sort();
  report.texturesMissing = [...seq.missing].sort();
  mkdirSync(dirname(out), { recursive: true });
  writeFileSync(out, png(width, height, linearToRgb(seq.read('toned.f32'), width, height)));
  for (const n of only.length ? only : Array.from({ length: Math.ceil(film / every) }, (_, k) => k * every)) {
    writeFileSync(out.replace(/\.png$/, `-${String(n).padStart(3, '0')}.png`), png(width, height, linearToRgb(seq.read(`film${n}.f32`), width, height)));
    rmSync(join(seq.folder, `film${n}.f32`));
  }
  if (masked) maskWritten(out, seq.read('clouds.f32'), width, height);
  report.picture = out;
  report.horizon = horizonRow(view.pitch, view.fov);
  report.seconds.all = (Date.now() - began) / 1000;
  writeFileSync(out.replace(/\.png$/, '.json'), JSON.stringify(report, null, 1) + '\n');
  return report;
}

export function watchedInShort(watched) {
  const born = watched.findIndex(([bad]) => bad > 0), most = (k) => Math.max(...watched.map((w) => w[k]));
  return { frames: watched.length, bornIn: born, tracedBad: most(0), keptBad: most(2), keptBadAtLast: watched.at(-1)[2], greatestTraced: most(1), greatestKept: most(3) };
}

export function names() {
  const t = tools();
  const reflects = compile(t, build, { defines: ['SKY_MIXED'] });
  const globals = new Map(), images = new Map();
  for (const r of Object.values(reflects)) {
    const ubo = r.ubos?.[0];
    if (ubo) for (const m of r.types[ubo.type].members) globals.set(m.name, `global ${m.name} ${m.type} ${m.array ? m.array[0] : 1}`);
    for (const i of r.separate_images) images.set(i.name, `texture ${i.name} ${i.type === 'texture3D' ? '3d' : '2d'}`);
  }
  return [...[...globals.keys()].sort().map((k) => globals.get(k)), ...[...images.keys()].sort().map((k) => images.get(k))].join('\n') + '\n';
}

export function compare(args) {
  const [ours, golden, outFolder] = args;
  const name = arg(args, 'name', 'view');
  const horizon = Number(arg(args, 'horizon', 'NaN'));
  const taken = join(outFolder, 'taken');
  mkdirSync(taken, { recursive: true });
  const py = `from PIL import Image; Image.open(${JSON.stringify(ours)}).convert('RGB').resize((640, 360), Image.LANCZOS).save(${JSON.stringify(join(taken, name + '.jpg'))}, quality=92)`;
  execFileSync('python3', ['-c', py]);
  const goldenFolder = join(outFolder, 'golden');
  mkdirSync(goldenFolder, { recursive: true });
  copyFileSync(golden, join(goldenFolder, name + '.jpg'));
  const views = join(outFolder, 'views.json');
  writeFileSync(views, JSON.stringify([{ name, horizon: Number.isFinite(horizon) ? horizon : null }]));
  const res = execFileSync('python3', [join(root, 'tools/check/golden.py'), 'compare', taken, goldenFolder, outFolder, views], { encoding: 'utf8' });
  return JSON.parse(res)[0];
}

const shadedOver = [['shadow', 'CloudPass.shader', 2], ['disc', 'CloudPass.shader', 10]];
const shadowSpan = 9000, shadowTexels = 256, discDots = 32, shadowEach = 2;

function countersFor(t, spv, reflects) {
  const env = { ...t.env, PATH: `${dirname(t.cross)}:${process.env.PATH}` };
  const programs = new Set(Object.keys(reflects).filter((name) => /^(sky|trace|rays|resolve|line|shadow|disc|cap$)/.test(name) && name !== 'skymarch'));
  oneAtATime(`${spv}.counted.lock`, () => {
    for (const name of programs) if (!existsSync(join(spv, `${name}-counted.frag.spv`))) countedShader(run, { ...t, env }, spv, name);
  });
  return { programs, said: {} };
}

function shadeCounted(seq, reflects, globals, eye) {
  const corner = (v) => Math.floor((v - shadowSpan / 2) / (shadowSpan / shadowTexels)) * (shadowSpan / shadowTexels), given = { ...globals, _CloudShadowRect: [corner(eye[0]), corner(eye[2]), 1 / shadowSpan, shadowTexels] };
  seq.target('disc', discDots, discDots);
  seq.target('shadow', shadowTexels, shadowTexels);
  if (globals._CloudFluff?.[0] > 0) seq.pass('disc', reflects.disc, { vert: 'disc.vert.spv', globals: given, outputs: ['disc'], images: {} });
  seq.pass('shadow', reflects.shadow, { vert: 'shadow.vert.spv', globals: given, outputs: ['shadow'], images: { _CloudDiscTex: 'disc' } });
}

export function aPicture(said, dots, screen = 1920 * 1080) {
  const own = /^(line|shadow|disc)/, each = (name) => (own.test(name) ? 1 / screen : 1 / dots) / (/^(shadow|disc)/.test(name) ? shadowEach : 1);
  return Object.fromEntries(Object.entries(said).map(([name, c]) => [name.replace(/-(rays|flash|stars)/g, ''), { share: c.dots * each(name), sums: c.sums, reads: c.reads, worst: c.worst, sumsADot: c.sums * c.dots * each(name), readsADot: c.reads * c.dots * each(name) }]));
}

const usage = `usage:
  node tools/sky-bench/bench.mjs draw --out <file.png> [--hour 12] [--yaw 0|sun|moon|moon+90] [--pitch 10] [--fov 60] [--size 1280x720]
       [--seed 1] [--world 2400] [--x 0] [--z 0] [--eye 1.7] [--weather humidity=0.5,overcast=0.6] [--looks all|none|cloud-fluff,afterglow] [--set _Name=a,b,c ...] [--inputs <a dump's folder>]
       [--month 0.03] [--define NAME ...] [--count] [--ends] [--sums] [--line] [--light] [--flat-haze] [--many-stars] [--as-kept] [--watch] [--frames 48] [--direct] [--run <folder's name>] [--mask] [--each <file>]   (--each: a JSON list, for each frame of a --film the globals it is drawn by, struck for a flash; --run keeps the run's folder under that name; --mask writes how much of the view the clouds hide beside it; --as-kept keeps the clouds in the game's 16-bit pictures; --watch says of every frame how many dots are no number, traced and kept, and the greatest)
  node tools/sky-bench/bench.mjs names   (the globals and textures the passes read, for the dumper)
  node tools/sky-bench/bench.mjs compare <ours.png> <golden.jpg> <out folder> [--name <view>] [--horizon <share from the top>]`;

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, ...rest] = process.argv.slice(2);
  try {
    if (what === 'draw') {
      const r = draw(rest);
      if (rest.includes('--count') || rest.includes('--ends') || rest.includes('--line') || rest.includes('--sums')) {
        console.log(JSON.stringify(r));
        process.exit(0);
      }
      console.log(`sky-bench: ${r.picture} in ${r.seconds.all.toFixed(1)} s (compile ${r.seconds.compile.toFixed(1)}, draw ${r.seconds.draw.toFixed(1)}; ${r.path}${r.frames ? `, ${r.frames} frames` : ''})`);
      if (r.watched) console.log(`sky-bench: watched ${JSON.stringify(watchedInShort(r.watched))}`);
      console.log(`sky-bench: the weather here ${JSON.stringify(r.here)}`);
      console.log(`sky-bench: globals the shader reads and nothing set (left 0): ${r.unset.join(', ') || 'none'}`);
      if (r.texturesMissing.length) console.log(`sky-bench: textures the shader reads and nothing made (left black): ${r.texturesMissing.join(', ')}`);
    } else if (what === 'names') {
      writeFileSync(join(here, 'dumper', 'names.txt'), names());
      console.log('sky-bench: wrote tools/sky-bench/dumper/names.txt');
    } else if (what === 'compare') {
      console.log(JSON.stringify(compare(rest)));
    } else {
      console.log(usage);
      process.exit(what ? 2 : 0);
    }
  } catch (e) {
    console.error(`sky-bench: ${e.message}`);
    process.exit(1);
  }
}
