// The city in the cave as the game would draw it (-hollow), without Unity: from its kept file, the meshes the game shows from an eye (core/Islands `hollow-pictured`), its rock by BrokenCliff.shader, its houses, lamps and people by Kit.shader, its lake by StillWater.shader over the hall drawn once more under it, its beam by DarkBeam.shader, all as they stand with DARK_PLACES, the picture by the game's tone curve with its eye opened as far as the game opens it. Usage: node tools/dark-bench/hollow.mjs <hollow.town> <folder> [--only 1,4] [--size 1280x720] [--opens 3] [--views tools/hollow-page/views.json] [--count [--shaders <another checkout's root>]]: draws nothing and says what a dot costs, by the branches truly taken (counted.mjs); --shallow leaves the paving's joints without their depth (_ROCK_PAVED_DEEP)
import { mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Sequence, run, tools } from '../sky-bench/bench.mjs';
import { linearToRgb, passProgram, png, toneNumbers } from '../sky-bench/lib.mjs';
import { basis, materials, painting, seenFrom, seenFromSun } from '../kit-bench/lib.mjs';
import { cylinder, step } from './bench.mjs';
import { count } from './counted.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), boat = join(root, 'unity/Assets/Boat'), other = process.argv.indexOf('--shaders'), scripts = join(other > 0 ? resolve(process.argv[other + 1]) : root, 'unity/Assets/Boat/Scripts'), counts = process.argv.includes('--count'), build = join(here, 'build'), out = join(build, `spv-hollow${counts ? '-counted' : ''}${other > 0 ? '-other' : ''}`);
export const dark = [join(here, 'include'), join(here, '../ashore-bench/include'), join(here, '../sky-bench/include'), join(scripts, 'Air/Shaders')];
export const cityPasses = [
  ['rock', 'Land/Shaders/BrokenCliff.shader', ['DARK_PLACES', '_ROCK_PAVED', ...(process.argv.includes('--shallow') ? [] : ['_ROCK_PAVED_DEEP'])], dark], ['lake', 'Dark/Shaders/StillWater.shader', [], dark], ['beam', 'Dark/Shaders/DarkBeam.shader', [], dark],
  ['kit', 'Materials/Shaders/Kit.shader', ['DARK_PLACES', '_LIGHT_LAYERS'], [join(here, '../kit-bench/include'), join(here, '../sky-bench/include')]],
  ['shadow', 'Materials/Shaders/Kit.shader', [], [join(here, '../kit-bench/include'), join(here, '../sky-bench/include')], 1],
];

export function compiled(t, passes = cityPasses) {
  mkdirSync(out, { recursive: true });
  const reflects = {};
  for (const [name, file, words, include, which] of passes) {
    const p = passProgram(readFileSync(join(scripts, file), 'utf8').replaceAll('#include_with_pragmas', '#include'), which ?? 0), src = join(out, `${name}.hlsl`);
    writeFileSync(src, words.map((w) => `#define ${w} 1\n`).join('') + p.text.replace('half3 under = ', 'clip(RippleReach(i.positionCS.xy / _ScreenParams.xy, -view, -UNITY_MATRIX_V[2].xyz) - length(i.positionWS - _WorldSpaceCameraPos) + 0.01);\n half3 under = '));
    const dxc = (stage, entry, to) => {
      run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-fvk-auto-shift-bindings', '-T', `${stage}_6_0`, '-E', entry, ...[...include, dirname(join(scripts, file))].flatMap((i) => ['-I', i]), src, '-Fo', join(out, to)], t.env);
      return JSON.parse(run(t.cross, [join(out, to), '--reflect'], t.env));
    };
    reflects[name] = { rippled: p.text.includes('RippleReach('), vert: dxc('vs', p.vertex, `${name}.vert.spv`), frag: dxc('ps', p.fragment, `${name}.frag.spv`) };
    if (counts && name !== 'shadow') count(out, name);
  }
  return reflects;
}

const numberIn = (file, name) => Number(readFileSync(join(boat, 'Scripts', file), 'utf8').match(new RegExp(`${name} = ([0-9.]+)f`))[1]);
export const gamesSun = (weighs = numberIn('City/Game/Hollow/HollowLaying.cs', 'SunWeighs')) => [1, 0.897, 0.735].map((c) => c * weighs * numberIn('Sky/Editor/SkyPart.cs', 'sun.intensity'));

const ShadowSide = 3072, ShadowReach = 26;

export const floats = (file) => { const b = readFileSync(file); return new Float32Array(b.buffer.slice(b.byteOffset, b.byteOffset + b.byteLength)); };

export function linesOf(set, only) {
  const views = set.views.filter((v) => !only || only.some((o) => v.name === o || v.name.split('-')[0] === o));
  return views.map((v) => [v.name, ...(v.eye ?? [0, 0, 0]), ...(v.at ?? [0, 0, 1]), v.fov ?? 62, v.moment ? 'chair' : v.hour, ...(v.brought ? [v.brought] : [])].join(' '));
}

function overlaid(lit, laked) {
  if (laked) for (let i = 0; i < lit.length; i += 4) if (laked[i + 3] > 0.5) for (let c = 0; c < 3; c++) lit[i + c] = laked[i + c];
  return lit;
}

function told(v, seq) {
  const lit = seq.read(`${v.name}-lit.f32`), laked = v.lake ? seq.read(`${v.name}-laked.f32`) : null, beamed = v.open > 0 ? seq.read(`${v.name}-beam.f32`) : null, n = lit.length / 4;
  let sums = 0, reads = 0, lake = 0, wet = 0, most = 0;
  for (let i = 0; i < lit.length; i += 4) {
    const water = laked && laked[i + 3] > 0.5 ? laked[i] : 0, own = lit[i] + water + (beamed ? beamed[i] : 0);
    sums += own;
    reads += lit[i + 1] + (water ? laked[i + 1] : 0) + (beamed ? beamed[i + 1] : 0);
    lake += water;
    wet += water ? 1 : 0;
    most = Math.max(most, own);
  }
  console.log(`${v.name}: ${Math.round(sums / n)} instructions and ${(reads / n).toFixed(1)} texture reads a dot, ${most} at the dearest; the lake ${wet ? Math.round(lake / wet) : 0} on each of its own dots, ${((100 * wet) / n).toFixed(0)}% of the picture`);
}

export function bloomed(px, w, h) {
  const down = 4, sw = Math.floor(w / down), sh = Math.floor(h / down), small = new Float32Array(sw * sh * 3);
  for (let y = 0; y < sh * down; y++) for (let x = 0; x < sw * down; x++) for (let c = 0; c < 3; c++) small[(Math.floor(y / down) * sw + Math.floor(x / down)) * 3 + c] += Math.max(0, Math.min(px[(y * w + x) * 4 + c], 6) - 1) / (down * down);
  const blur = (from, dx, dy, r) => {
    const to = new Float32Array(from.length);
    for (let y = 0; y < sh; y++) for (let x = 0; x < sw; x++) {
      let all = 0;
      for (let k = -r; k <= r; k++) {
        const u = x + k * dx, v = y + k * dy, g = Math.exp((-3 * k * k) / (r * r));
        all += g;
        if (u < 0 || v < 0 || u >= sw || v >= sh) continue;
        for (let c = 0; c < 3; c++) to[(y * sw + x) * 3 + c] += from[(v * sw + u) * 3 + c] * g;
      }
      for (let c = 0; c < 3; c++) to[(y * sw + x) * 3 + c] /= all;
    }
    return to;
  };
  const soft = blur(blur(small, 1, 0, 9), 0, 1, 9);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) for (let c = 0; c < 3; c++) px[(y * w + x) * 4 + c] += 0.35 * soft[(Math.min(sh - 1, Math.floor(y / down)) * sw + Math.min(sw - 1, Math.floor(x / down))) * 3 + c];
}

export function toned(lit, beamed, width, height, opens, tone, blackness = 0) {
  const small = new Float32Array(width * height * 4), W = width * 2, knee = tone._ToneKnee ?? 0.75, spread = tone._ToneWhiteSpread ?? 0.6;
  for (let y = 0; y < height; y++) for (let x = 0; x < width; x++) for (let c = 0; c < 3; c++) {
    let sum = 0;
    for (const [i, j] of [[0, 0], [1, 0], [0, 1], [1, 1]]) { const at = ((y * 2 + j) * W + x * 2 + i) * 4 + c; sum += Math.min(lit[at] + (beamed ? beamed[at] : 0), 12); }
    small[(y * width + x) * 4 + c] = (sum / 4) * opens;
  }
  if (blackness > 0) for (let i = 0; i < small.length; i += 4) {
    const dim = Math.max(small[i], small[i + 1], small[i + 2]), sunk = dim / Math.max(dim + blackness, 1e-5);
    for (let c = 0; c < 3; c++) small[i + c] *= sunk;
  }
  bloomed(small, width, height);
  for (let i = 0; i < small.length; i += 4) {
    const m = Math.max(small[i], small[i + 1], small[i + 2]), held = m <= knee ? m : knee + (1 - knee) * (1 - Math.exp(-(m - knee) / (1 - knee))), white = m <= 1 ? 0 : 1 - Math.exp(-(m - 1) / spread);
    for (let c = 0; c < 3; c++) small[i + c] = m > 1e-5 ? (small[i + c] * held / m) * (1 - white) + held * white : 0;
  }
  return small;
}

export function draw(file, folder, lines, [width, height], given, black, low = false) {
  const t = tools(), reflects = compiled(t), work = join(build, `run-${process.pid}`), seq = new Sequence(work, out), said = join(work, 'eyes.txt'), laid = materials(boat);
  seq.known = new Set();
  try {
    writeFileSync(said, lines.join('\n'));
    console.log(run(t.dotnet, [join(root, 'core/Islands/bin/Release/net8.0/islands.dll'), 'hollow-pictured', resolve(file), work, said, ...(low ? ['--low'] : [])], t.env).trim());
    const h = JSON.parse(readFileSync(join(work, 'hollow.json'), 'utf8')), W = width * 2, H = height * 2, over = (k) => 1 / h.box.size[k], tone = toneNumbers(readFileSync(join(scripts, 'Sky/ToneCurve.cs'), 'utf8'));
    const one = (name, v, dims = 2) => seq.texture(name, { dims, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(v) });
    one('white', [1, 1, 1, 1]);
    one('black3d', [0, 0, 0, 0], 3);
    const flat = (name, from) => { const data = floats(join(work, from)); seq.texture(name, { dims: 2, width: data.length / 4, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'nearest', data }); };
    flat('palette', 'palette.f32');
    const [w, tall, deep] = h.box.cells, light = floats(join(work, 'box-light.bin')), air = [0, 0, 0];
    for (let i = 0; i < light.length; i += 4) for (let c = 0; c < 3; c++) air[c] += (light[i + c] ** 2 * 6 * 4) / light.length;
    for (const name of ['light', 'way', 'thrown']) seq.texture(`box${name}`, { dims: 3, width: w, height: tall, depth: deep, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: floats(join(work, `box-${name}.bin`)) });
    const painted = new Map();
    for (const d of h.views.flatMap((v) => v.town)) {
      if (d.paint.includes('|') || d.paint === 'folk' || d.paint === 'chair' || painted.has(d.paint)) continue;
      const b = readFileSync(join(work, `${d.paint}.rgb`)), p = painting({ width: b.readInt32LE(0), height: b.readInt32LE(4), rgb: b.subarray(8) }, { firstRowOnTop: false });
      painted.set(d.paint, `paint${painted.size}`);
      seq.texture(painted.get(d.paint), { dims: 2, width: p.width, height: p.height, depth: 1, mips: p.mips, channels: 4, wrap: 'repeat', filter: 'linear', data: p.data });
    }
    writeFileSync(join(work, 'lake.bin'), Buffer.from(new Float32Array([-164, 0, -190, -164, 0, 62, 172, 0, 62, 172, 0, -190]).buffer));
    writeFileSync(join(work, 'lake-tris.bin'), Buffer.from(new Uint32Array([0, 1, 2, 0, 2, 3]).buffer));
    const beam = cylinder(work);
    seq.lines.push('mesh lake lake.bin lake-tris.bin 3', 'mesh beam beam.bin beam-tris.bin 3', `depth deep ${W} ${H}`, `depth shade ${ShadowSide} ${ShadowSide}`);
    for (const v of h.views) {
      flat(`folk${v.name}`, `${v.name}-folk.f32`);
      if (v.town.some((d) => d.paint === 'chair')) flat(`chair${v.name}`, `${v.name}-chair.f32`);
      seq.lines.push(`mesh rock${v.name} ${v.name}-rock.bin ${v.name}-rock-tris.bin 3,4,4,4,4,4,4`, `mesh town${v.name} ${v.name}-town.bin ${v.name}-town-tris.bin 3,3,2,4,4,4,4`);
      const seen = seenFrom({ eye: v.eye, at: v.at, fov: v.fov, width: W, height: H, near: 0.1 }), { forward, right, up } = basis(v.eye, v.at), sun = gamesSun();
      const g = {
        unity_MatrixVP: seen.clip, unity_MatrixV: [0, 1, 2].flatMap((c) => [right[c], up[c], -forward[c], 0]).concat([0, 0, 0, 1]), _WorldSpaceCameraPos: v.eye, _ScreenParams: [W, H, 1 + 1 / W, 1 + 1 / H],
        _BenchSunWay: [...v.toSun, 0], _BenchSunLight: [...sun, 1], _BenchHarmonics: [0.55, 0.75, 1, 0, ...Array(32).fill(0)], _BenchSkyMean: [0.55, 0.75, 1, 0], _BenchShadowTo: [0, 0, 0, 0], _Air: [1 / 5000, 0, 0, 0], _FarHaze: Array(1024).fill(0.6), unity_FogColor: [0.6, 0.7, 0.8, 1], _WorldShape: [0, 0, 1, 0],
        _RockOld: h.rock.old, _RockDark: h.rock.dark, _RockFresh: h.rock.fresh, _RockSoft: h.rock.soft, _RockTurf: h.rock.turf, _RockBand: [0, 1, 0, 0], _RockPlace: [0, 0, 0, 0], _SeaLevel: -60, _SeaUnder: 0, _EffectTime: 3, _EffectLoop: 600, _ZBufferParams: [0, 0, 0, 0],
        _DarkToBox: [over(0), 0, 0, 0, 0, over(1), 0, 0, 0, 0, over(2), 0, ...h.box.low.map((q, k) => -q * over(k)), 1], _DarkCell: [...h.box.size.map((q, k) => (0.8 * q) / h.box.cells[k]), 1], _DarkGroups: Array(128).fill(v.burn), _DarkEye: [v.sky, 0, 0, 0], _DarkHaze: [...air, 0], _DarkMoments: v.weights,
        _DarkMouth: [...v.mouth, v.radius], _DarkToSun: [...v.toSun, v.open], _BeamDust: [0.0032, 220, 0.06, 0.5], _HandLamps: 0, _BaseMap_ST: [1, 1, 0, 0], _BaseColor: [1, 1, 1, 1], _CanopyBurns: [v.burn, 0, 0, 0], _MainLightWorldToShadow: Array(80).fill(0), _BenchOcclusion: [0, 0.25, 0, 0], _BenchLayer: 1, _DetailNormalMapScale: 1, _BenchHaze: [0, 0, 0, 0],
      };
      const shades = v.town.some((d) => d.paint === 'chair') && v.open > 0, round = v.eye.map((e, k) => e + forward[k] * (k === 1 ? 0 : 7)), shade = seenFromSun(v.toSun, round.map((p, k) => p - (k === 1 ? 4 : 13)), round.map((p, k) => p + (k === 1 ? 5 : 13)), ShadowSide);
      if (shades) Object.assign(g, { _BenchToShadow: shade.map, _BenchShadowTo: [ShadowReach * 0.8, ShadowReach, 1 / ShadowSide, 0.0012], _MainLightWorldToShadow: [...shade.map, ...Array(64).fill(0)] });
      const images = { _DarkLight: 'boxlight', _DarkWay: 'boxway', _DarkThrown: 'boxthrown', _BenchDeep: 'deep', ...(shades ? { _BenchShadow: 'shade', _MainLightShadowmapTexture: 'shade' } : {}) }, lit = `${v.name}lit`;
      seq.target(lit, W, H);
      if (shades) v.town.filter((d) => d.count && !d.glows && d.throws !== false).forEach((d, k) => step(seq, reflects, 'shadow', { globals: { ...g, unity_MatrixVP: shade.clip, _ShadowBias: [-0.012, -0.012, 0, 0] }, depth: 'shade', wipe: k ? [] : [['shade', [0, 0, 0, 0]]], draw: { mesh: `town${v.name}`, first: d.first, count: d.count } }));
      const rocks = v.rock.reduce((n, d) => n + d.count, 0);
      step(seq, reflects, 'rock', { globals: g, images, outputs: [lit], depth: 'deep', wipe: [[lit, counts ? [0, 0, 0, 1] : [0.55, 0.75, 1, 1]], ['deep', [0, 0, 0, 0]]], draw: { mesh: `rock${v.name}`, count: rocks } });
      for (const d of v.town) {
        if (!d.count) continue;
        const base = d.paint === 'folk' || d.paint === 'chair' ? `${d.paint}${v.name}` : d.paint.includes('|') ? 'palette' : painted.get(d.paint);
        step(seq, reflects, 'kit', { globals: { ...g, _Smoothness: laid[d.smooth].smoothness, _KitGlow: [d.glows, 0, 0, 0] }, images: { ...images, _BaseMap: base }, outputs: [lit], depth: 'deep', draw: { mesh: `town${v.name}`, first: d.first, count: d.count, cull: true } });
      }
      seq.target(`${v.name}laked`, W, H);
      if (v.lake) step(seq, reflects, 'lake', { globals: g, images: { ...images, _CameraOpaqueTexture: lit }, outputs: [`${v.name}laked`], ...(reflects.lake.rippled ? {} : { depth: 'deep' }), wipe: [[`${v.name}laked`, [0, 0, 0, 0]]], draw: { mesh: 'lake', count: 6 } });
      seq.target(`${v.name}beamed`, W, H);
      if (v.open > 0) step(seq, reflects, 'beam', { globals: g, images, outputs: [`${v.name}beamed`], wipe: [[`${v.name}beamed`, [0, 0, 0, 0]]], draw: { mesh: 'beam', count: beam } });
      seq.lines.push(`save ${lit} ${v.name}-lit.f32`);
      if (v.lake) seq.lines.push(`save ${v.name}laked ${v.name}-laked.f32`);
      if (v.open > 0) seq.lines.push(`save ${v.name}beamed ${v.name}-beam.f32`);
    }
    seq.run(t);
    if (counts) return h.views.map((v) => told(v, seq));
    mkdirSync(folder, { recursive: true });
    for (const v of h.views) {
      const lit = overlaid(seq.read(`${v.name}-lit.f32`), v.lake ? seq.read(`${v.name}-laked.f32`) : null), small = toned(lit, v.open > 0 ? seq.read(`${v.name}-beam.f32`) : null, width, height, given ?? v.opens, tone, black ?? h.blackness);
      writeFileSync(join(folder, `${v.name}.png`), png(width, height, linearToRgb(small, width, height)));
    }
    if (seq.unset.size) console.log(`dark-bench: left at nought: ${[...seq.unset].join(', ')}`);
  } finally {
    rmSync(work, { recursive: true, force: true });
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2).filter((a, i, all) => a !== '--count' && a !== '--shallow' && a !== '--shaders' && all[i - 1] !== '--shaders'), value = (name, usual) => { const i = args.indexOf(`--${name}`); return i < 0 ? usual : args.splice(i, 2)[1]; };
  const only = value('only')?.split(','), size = value('size', '960x540').split('x').map(Number), opens = value('opens'), black = value('blackness'), low = value('detail') === '0', views = value('views', join(here, 'hollow-views.json')), [file, folder] = args;
  if (!file || (!folder && !counts)) {
    console.error('usage: node tools/dark-bench/hollow.mjs <hollow.town> <folder> [--only 1,4] [--size 1280x720] [--opens 3] [--detail 0] [--views file]');
    process.exit(2);
  }
  draw(file, folder ?? '', linesOf(JSON.parse(readFileSync(views, 'utf8')), only), size, opens ? Number(opens) : null, black ? Number(black) : null, low);
}
