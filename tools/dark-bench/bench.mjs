// The town in the hollow with the light the game lays (Laid/: World/LaidLight, 408 lamps, two bounces, the hole and the beam), its rock drawn by BrokenCliff.shader and its beam by DarkBeam.shader as they stand, with DARK_PLACES, on a software Vulkan driver through the sky bench's host; and what each shader costs with the dark in it and without. Usage: tools/dark-bench/README.md.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Sequence, run, tools } from '../sky-bench/bench.mjs';
import { linearToRgb, passProgram, png, toneNumbers } from '../sky-bench/lib.mjs';
import { basis, seenFrom } from '../kit-bench/lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), scripts = join(root, 'unity/Assets/Boat/Scripts'), build = join(here, 'build'), out = join(build, 'spv');
const includes = [join(here, 'include'), join(here, '../ashore-bench/include'), join(here, '../sky-bench/include'), join(scripts, 'Air/Shaders'), here];
const passes = [
  ['rock', 'Land/Shaders/BrokenCliff.shader', ['DARK_PLACES']], ['beam', 'Air/Shaders/DarkBeam.shader', []], ['tone', 'Sky/Shaders/ToneCurve.shader', ['DARK_PLACES']],
];

function compiled(t) {
  mkdirSync(out, { recursive: true });
  const reflects = {};
  const dxc = (src, stage, entry, name, more) => {
    run(t.dxc, ['-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-fvk-auto-shift-bindings', '-T', `${stage}_6_0`, '-E', entry, ...more.flatMap((i) => ['-I', i]), src, '-Fo', join(out, name)], t.env);
    return JSON.parse(run(t.cross, [join(out, name), '--reflect'], t.env));
  };
  for (const [name, file, words] of passes) {
    const p = passProgram(readFileSync(join(scripts, file), 'utf8'), 0), src = join(out, `${name}.hlsl`), more = [...(name === 'tone' ? [join(here, '../sky-bench/include')] : []), ...includes, dirname(join(scripts, file))];
    writeFileSync(src, words.map((w) => `#define ${w}\n`).join('') + p.text);
    reflects[name] = { vert: dxc(src, 'vs', p.vertex, `${name}.vert.spv`, more), frag: dxc(src, 'ps', p.fragment, `${name}.frag.spv`, more) };
  }
  reflects.town = { vert: dxc(join(here, 'town.hlsl'), 'vs', 'TownVert', 'town.vert.spv', includes), frag: dxc(join(here, 'town.hlsl'), 'ps', 'TownFrag', 'town.frag.spv', includes) };
  return reflects;
}

const floats = (file) => { const b = readFileSync(file); return new Float32Array(b.buffer, b.byteOffset, b.byteLength / 4); };

const add = (a, b, k = 1) => a.map((v, i) => v + b[i] * k);

export function eyesOf(h) {
  const ledge = add(h.ledge, [0, 1.62, 0]), spot = h.spot;
  return {
    ledge: { eye: ledge, at: add(ledge, h.looks, 100), fov: 62, opens: 3.4 }, first: { eye: ledge, at: add(ledge, h.looks, 100), fov: 62, opens: 1 },
    shore: { eye: [-34, 4.8, 26], at: [spot[0], 9, spot[2]], fov: 66, opens: 2.4 }, under: { eye: add(spot, [-13, 1.7, 9]), at: add(spot, [3, 13, -14]), fov: 74, opens: 1.8 },
    dark: { eye: ledge, at: add(ledge, h.looks, 100), fov: 62, opens: 3.4, out: true },
  };
}

export function step(seq, reflects, name, { globals, images = {}, outputs, depth, wipe = [], draw, over }) {
  const r = reflects[name], textures = new Map(), samplers = new Map();
  for (const s of [r.vert, r.frag]) {
    for (const i of s.separate_images ?? []) textures.set(i.binding, i);
    for (const x of s.separate_samplers ?? []) samplers.set(x.binding, x);
  }
  seq.pass(name, { ...(r.frag.ubos?.length ? r.frag : r.vert), separate_images: [] }, { vert: `${name}.vert.spv`, globals, outputs, images: {} });
  for (const [at, i] of textures) seq.lines.push(`image ${at} ${images[i.name] ?? (i.type === 'texture3D' ? 'black3d' : 'white')}`);
  for (const [at, s] of samplers) seq.lines.push(`sampler ${at} ${/compare/i.test(s.name) ? 'clamp linear compare' : s.name.toLowerCase().includes('point') ? 'clamp nearest' : s.name === 'sampler_BaseMap' && images._BaseMap?.startsWith('paint') ? 'repeat linear' : 'clamp linear'}`);
  if (depth) seq.lines.push(`into ${depth}`);
  if (over) seq.lines.push('over');
  for (const [target, colour] of wipe) seq.lines.push(`wipe ${target} ${colour.join(' ')}`);
  if (draw) seq.lines.push(`draw ${draw.mesh} ${draw.first ?? 0} ${draw.count} ${draw.cull ? 1 : 0} 1`);
}

export function cylinder(folder) {
  const at = [], tris = [], n = 32;
  for (let y = 0; y < 2; y++) for (let k = 0; k < n; k++) at.push(Math.cos((k * 2 * Math.PI) / n), y, Math.sin((k * 2 * Math.PI) / n));
  for (let k = 0; k < n; k++) tris.push(k, (k + 1) % n, n + k, (k + 1) % n, n + ((k + 1) % n), n + k);
  writeFileSync(join(folder, 'beam.bin'), Buffer.from(new Float32Array(at).buffer));
  writeFileSync(join(folder, 'beam-tris.bin'), Buffer.from(new Uint32Array(tris).buffer));
  return tris.length;
}

export function draw(folder, names, [width, height], sets = {}) {
  const t = tools(), reflects = compiled(t), laid = join(build, 'hollow');
  if (!existsSync(join(laid, 'hollow.json'))) throw new Error('lay it first: dotnet tools/dark-bench/build/laid/darklaid.dll tools/dark-bench/build/hollow --rays 32');
  const h = JSON.parse(readFileSync(join(laid, 'hollow.json'), 'utf8')), work = join(build, `run-${process.pid}`), seq = new Sequence(work, out);
  seq.known = new Set();
  try {
    const one = (name, v, dims = 2) => seq.texture(name, { dims, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(v) });
    one('white', [1, 1, 1, 1]);
    one('black3d', [0, 0, 0, 0], 3);
    const [w, tall, deep] = h.box.cells, light = floats(join(laid, 'box-light.bin')), air = [0, 0, 0];
    for (let i = 0; i < light.length; i += 4) for (let c = 0; c < 3; c++) air[c] += (light[i + c] ** 2 * 6 * 4) / light.length;
    for (const name of ['light', 'way', 'thrown']) seq.texture(`box${name}`, { dims: 3, width: w, height: tall, depth: deep, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: floats(join(laid, `box-${name}.bin`)) });
    for (const f of ['corners.bin', 'tris.bin']) writeFileSync(join(work, f), readFileSync(join(laid, f)));
    const beam = cylinder(work), W = width * 2, H = height * 2, over = (k) => 1 / h.box.size[k], sun = [3.4, 3.05, 2.5];
    seq.lines.push('mesh hollow corners.bin tris.bin 3,4,4,4,4,4,4', 'mesh beam beam.bin beam-tris.bin 3', `depth deep ${W} ${H}`);
    const tone = toneNumbers(readFileSync(join(scripts, 'Sky/ToneCurve.cs'), 'utf8')), eyes = eyesOf(h);
    for (const name of names) {
      const e = eyes[name], seen = seenFrom({ eye: e.eye, at: e.at, fov: e.fov, width: W, height: H, near: 0.1 }), { forward, right, up } = basis(e.eye, e.at);
      const dimmed = Array.from({ length: 128 }, (_, g) => (!e.out ? 1 : g === 0 ? 0.5 : g !== 1 && g % 7 > 2 ? 0 : 1));
      const g = {
        unity_MatrixVP: seen.clip, unity_MatrixV: [0, 1, 2].flatMap((c) => [right[c], up[c], -forward[c], 0]).concat([0, 0, 0, 1]), _WorldSpaceCameraPos: e.eye, _ScreenParams: [W, H, 1 + 1 / W, 1 + 1 / H],
        _BenchSunWay: [...h.toSun, 0], _BenchSunLight: [...sun, 1], _BenchHarmonics: [0.55, 0.75, 1, 0, ...Array(32).fill(0)], _BenchShadowTo: [0, 0, 0, 0], _Air: [1 / 5000, 0, 0, 0], _FarHaze: Array(1024).fill(0.6), unity_FogColor: [0.6, 0.7, 0.8, 1], _WorldShape: [0, 0, 1, 0],
        _RockOld: [0.36, 0.335, 0.3, 1], _RockDark: [0.15, 0.135, 0.12, 1], _RockFresh: [0.62, 0.58, 0.5, 1], _RockSoft: [0.4, 0.33, 0.25, 1], _RockTurf: [0.1, 0.1, 0.07, 1], _RockBand: [0, 1, 0, 0], _RockPlace: [0, 0, 0, 0], _SeaLevel: -30, _SeaUnder: 0, _EffectTime: 3,
        _DarkToBox: [over(0), 0, 0, 0, 0, over(1), 0, 0, 0, 0, over(2), 0, ...h.box.low.map((v, k) => -v * over(k)), 1], _DarkCell: [...h.box.size.map((v, k) => (0.8 * v) / h.box.cells[k]), 1], _DarkGroups: dimmed, _DarkEye: [0.005, 0, 0, 0], _DarkHaze: [...air, 0], _DarkMoments: h.weights,
        _DarkMouth: [...h.mouth, h.radius], _DarkToSun: [...h.toSun, 1], _BeamDust: [0.0032, 220, 0.06, 0.5], _HandLamps: 0, ...sets,
      };
      const images = { _DarkLight: 'boxlight', _DarkWay: 'boxway', _DarkThrown: 'boxthrown', _BenchDeep: 'deep' };
      seq.target(`${name}lit`, W, H);
      step(seq, reflects, 'rock', { globals: g, images, outputs: [`${name}lit`], depth: 'deep', wipe: [[`${name}lit`, [0.004, 0.006, 0.009, 1]], ['deep', [0, 0, 0, 0]]], draw: { mesh: 'hollow', count: h.rock } });
      step(seq, reflects, 'town', { globals: g, images, outputs: [`${name}lit`], depth: 'deep', draw: { mesh: 'hollow', first: h.rock, count: h.town } });
      seq.target(`${name}beamed`, W, H);
      step(seq, reflects, 'beam', { globals: g, images, outputs: [`${name}beamed`], wipe: [[`${name}beamed`, [0, 0, 0, 0]]], draw: { mesh: 'beam', count: beam } });
      seq.lines.push(`save ${name}lit ${name}-lit.f32`, `save ${name}beamed ${name}-beam.f32`);
    }
    seq.run(t);
    mkdirSync(folder, { recursive: true });
    for (const name of names) {
      const lit = seq.read(`${name}-lit.f32`), beamed = seq.read(`${name}-beam.f32`), small = new Float32Array(width * height * 4), { opens } = eyes[name], knee = tone._ToneKnee ?? 0.75, spread = tone._ToneWhiteSpread ?? 0.6;
      for (let y = 0; y < height; y++) for (let x = 0; x < width; x++) for (let c = 0; c < 3; c++) {
        let sum = 0;
        for (const [i, j] of [[0, 0], [1, 0], [0, 1], [1, 1]]) sum += lit[((y * 2 + j) * W + x * 2 + i) * 4 + c] + beamed[((y * 2 + j) * W + x * 2 + i) * 4 + c];
        small[(y * width + x) * 4 + c] = (sum / 4) * opens;
      }
      for (let i = 0; i < small.length; i += 4) {
        const m = Math.max(small[i], small[i + 1], small[i + 2]), held = m <= knee ? m : knee + (1 - knee) * (1 - Math.exp(-(m - knee) / (1 - knee))), white = m <= 1 ? 0 : 1 - Math.exp(-(m - 1) / spread);
        for (let c = 0; c < 3; c++) small[i + c] = m > 1e-5 ? (small[i + c] * held / m) * (1 - white) + held * white : 0;
      }
      writeFileSync(join(folder, `hollow-${name}.png`), png(width, height, linearToRgb(small, width, height)));
      console.log(`dark-bench: ${join(folder, `hollow-${name}.png`)}`);
    }
    if (seq.unset.size) console.log(`dark-bench: left at nought: ${[...seq.unset].join(', ')}`);
  } finally {
    rmSync(work, { recursive: true, force: true });
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, folder, names = 'ledge,shore,under', size = '960x540'] = process.argv.slice(2);
  if (what !== 'draw' || !folder) {
    console.error('usage: node tools/dark-bench/bench.mjs draw <folder> [ledge,first,shore,under,dark] [960x540]');
    process.exit(2);
  }
  draw(folder, names.split(','), size.split('x').map(Number));
}
