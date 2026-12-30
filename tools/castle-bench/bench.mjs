// The castle island pictured without Unity (#1823), drawn by its own shaders and the game's leaf shader as they stand on a software Vulkan driver, in the game's sky, light and tone curve. Usage: tools/castle-bench/README.md.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Sequence, run, tools } from '../sky-bench/bench.mjs';
import { linearToRgb, passProgram, png, toneNumbers } from '../sky-bench/lib.mjs';
import { basis, seenFrom, seenFromSun } from '../kit-bench/lib.mjs';
import { lightFrom, skyOf } from '../ashore-bench/bench.mjs';
import { shadowBox } from '../ashore-bench/lib.mjs';
import { sampledCut } from '../lib/cut-leaf.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), scripts = process.env.CASTLE_BENCH_SCRIPTS ?? join(root, 'unity/Assets/Boat/Scripts'), build = process.env.CASTLE_BENCH_BUILD ?? join(here, 'build');
const ShadowSize = 4096, ShadowTo = 60, FaceSize = 1280, Lamps = 6, LampReach = 7, LampLight = [1, 0.68, 0.36].map((v) => (v <= 0.04045 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4) * 1.6);
const shown = 'CastleIsle/Shown/Shaders', leafWords = process.env.CASTLE_BENCH_LEAVES ? [process.env.CASTLE_BENCH_LEAVES] : readFileSync(join(scripts, 'Look/Shaders/CutLeaf.shader'), 'utf8').includes('CUT_GARDEN') ? ['CUT_GARDEN'] : ['CUT_STOOD'];
const passes = [
  ['built', `${shown}/CastleBuilt.shader`, 0, []], ['builtshadow', `${shown}/CastleBuilt.shader`, 1, []], ['trod', `${shown}/CastleGround.shader`, 0, []],
  ['cut', 'Look/Shaders/CutLeaf.shader', 0, ['_MAIN_LIGHT_SHADOWS', ...leafWords]], ['cutshadow', 'Look/Shaders/CutLeaf.shader', 1, leafWords], ['tone', 'Sky/Shaders/ToneCurve.shader', 0, []],
];
const own = [['sky', 'SkyVert', 'SkyFrag'], ['sea', 'SeaVert', 'SeaFrag'], ['ground', 'ThingVert', 'GroundFrag'], ['wet', 'WetVert', 'WetFrag']];

function compiled(t) {
  const out = join(build, 'spv'), reflects = {};
  mkdirSync(out, { recursive: true });
  const ways = [join(here, 'include'), join(here, '../ashore-bench/include'), join(here, '../sky-bench/include'), join(scripts, 'Air/Shaders'), join(scripts, 'Sky/Shaders')];
  const dxc = (src, stage, entry, name, include) => {
    run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-fvk-auto-shift-bindings', '-T', `${stage}_6_0`, '-E', entry, ...include.flatMap((i) => ['-I', i]), src, '-Fo', join(out, name)], t.env);
    return JSON.parse(run(t.cross, [join(out, name), '--reflect'], t.env));
  };
  const both = (name, src, v, f, include) => (reflects[name] = { vert: dxc(src, 'vs', v, `${name}.vert.spv`, include), frag: dxc(src, 'ps', f, `${name}.frag.spv`, include) });
  for (const [name, file, index, words] of passes) {
    const src = join(out, `${name}.hlsl`), p = passProgram(readFileSync(join(scripts, file), 'utf8'), index);
    writeFileSync(src, words.map((w) => `#define ${w}\n`).join('') + (name === 'cut' ? sampledCut(p.text) : p.text));
    both(name, src, p.vertex, p.fragment, [...(name === 'tone' ? [join(here, '../sky-bench/include')] : []), dirname(join(scripts, file)), ...ways]);
  }
  for (const [name, v, f] of own) both(name, join(here, 'stands-in.hlsl'), v, f, ways);
  return reflects;
}

function step(seq, reflects, name, { globals, images = {}, places, outputs = [], depth, wipe = [], draw }) {
  const r = reflects[name], textures = new Map(), samplers = new Map(), lists = new Set();
  for (const stage of [r.vert, r.frag]) {
    for (const i of stage.separate_images ?? []) textures.set(i.binding, i);
    for (const s of stage.separate_samplers ?? []) samplers.set(s.binding, s);
    for (const s of stage.ssbos ?? []) lists.add(s.binding);
  }
  seq.pass(name, { ...(r.frag.ubos?.length ? r.frag : r.vert), separate_images: [] }, { vert: `${name}.vert.spv`, globals, outputs: outputs.length ? outputs : ['-'], images: {} });
  for (const [at, i] of textures) seq.lines.push(`image ${at} ${images[i.name] ?? (i.type === 'texture3D' ? 'black3d' : 'black')}`);
  for (const [at, s] of samplers) seq.lines.push(`sampler ${at} ${s.name === 'sampler_BenchCompare' ? 'clamp linear compare' : s.name.toLowerCase().includes('point') ? 'clamp nearest' : 'clamp linear'}`);
  for (const at of lists) seq.lines.push(`buffer ${at} ${places}`);
  if (depth) seq.lines.push(`into ${depth}`);
  for (const [target, colour] of wipe) seq.lines.push(`wipe ${target} ${colour.join(' ')}`);
  if (draw) seq.lines.push(`draw ${draw.mesh} 0 ${draw.count} ${draw.cull ? 1 : 0} ${draw.instances ?? 1}`);
}

const off = (m, [x, y, z]) => Math.hypot(...[x, y, z].map((v, i) => Math.max(m.low[i] - v, 0, v - m.high[i])));

export function draw(o) {
  const t = tools(), stops = JSON.parse(readFileSync(join(here, '../castle-page/stops.json'), 'utf8'));
  const reflects = compiled(t), sky = skyOf(t, { hour: o.hour, weather: o.weather, looks: o.looks, seed: 1 }), folder = join(build, `run-${o.hour}-${o.name}`), aspect = o.size[0] / o.size[1];
  mkdirSync(folder, { recursive: true });
  mkdirSync(o.out, { recursive: true });
  const asked = o.eyes.map((e) => JSON.stringify({ ...(e.startsWith('{') ? JSON.parse(e) : stops.find((s) => s.key === e) ?? (() => { throw new Error(`no place ${e}`); })()), aspect }));
  if (!o.laid || !existsSync(join(folder, 'isle.json'))) {
    run(t.dotnet, ['build', join(root, 'core/Experiments/E1823'), '-c', 'Release', '-v', 'q'], t.env);
    run(t.dotnet, [join(root, 'core/Experiments/E1823/bin/Release/net8.0/e1823.dll'), 'bench', folder, String(sky.trueSun[1]), ...asked], { ...t.env, cwd: root });
  }
  const isle = JSON.parse(readFileSync(join(folder, 'isle.json'), 'utf8')), seq = new Sequence(folder, join(build, 'spv'));
  seq.known = new Set();
  const plain = (name, v) => seq.texture(name, { dims: 2, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'nearest', data: new Float32Array(v) });
  plain('black', [0, 0, 0, 0]);
  plain('white', [1, 1, 1, 1]);
  seq.texture('black3d', { dims: 3, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'nearest', data: new Float32Array(4) });
  seq.texture('_BenchSky', { dims: 2, width: FaceSize * 5, height: FaceSize, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', path: sky.file });
  seq.texture('_CutSheet', { dims: 2, width: isle.sheet[0], height: isle.sheet[1], depth: 1, mips: isle.sheet[2], channels: 4, wrap: 'clamp', filter: 'linear', path: join(folder, 'sheet.f32') });
  const laid = { built: '3,3,4,3', trod: '3,3,4,3', water: '3,3,2,4', ground: '3,3,4' };
  for (const m of isle.meshes) seq.lines.push(`mesh ${m.file} ${m.file}.bin ${m.file}-tris.bin ${laid[m.kind]}`);
  for (const k of isle.kinds) seq.lines.push(`mesh ${k.file} ${k.file}.bin ${k.file}-tris.bin 3,3,4,4,4`);
  const wide = 6000;
  writeFileSync(join(folder, 'sea.bin'), Buffer.from(new Float32Array([[-wide, -wide], [wide, -wide], [-wide, wide], [wide, wide]].flatMap(([x, z]) => [x, 0, z, 6])).buffer));
  writeFileSync(join(folder, 'sea-tris.bin'), Buffer.from(new Int32Array([0, 2, 1, 1, 2, 3]).buffer));
  seq.lines.push('mesh sea sea.bin sea-tris.bin 3,1');
  const fine = o.fine, [w, h] = o.size.map((v) => v * fine), harmonics = lightFrom(sky), tone = toneNumbers(readFileSync(join(scripts, 'Sky/ToneCurve.cs'), 'utf8'));
  seq.target('lit', w, h);
  seq.lines.push(`depth deep ${w} ${h}`, `depth shadow ${ShadowSize} ${ShadowSize}`);
  const steady = {
    _Air: [1 / 40000, 0, 0, 0], _FarHaze: sky.haze, unity_FogColor: sky.fog, _WorldShape: [0, 0, 0, 0], _BenchSunWay: [...sky.sun, 0], _BenchSunLight: [...sky.landSun, 1], _BenchHarmonics: harmonics.flat(), _BenchSkyMean: harmonics[0], _LowSun: sky.lowSun, _LeafLight: isle.leaf, _LeafDusk: isle.dusk, _FireLightSoft: Array(8).fill(1), _BenchFar: [0, 0, 0, 0],
    _CutAloneFrom: 6, _AlphaToMaskAvailable: fine > 1 ? 1 : 0, _BenchFine: fine, _BenchSamples: fine > 1 ? 1 : 0, _EffectTime: 12, _CastleNight: dark(Number(o.hour)), _GardenNight: dark(Number(o.hour)), _GardenLamps: isle.lamps.flatMap((v) => [...v, 1]).concat(Array(512).fill(0)).slice(0, 512), ...o.sets,
  };
  const images = { _BenchSky: '_BenchSky', _CloudShadowTex: 'white', _CutSheet: '_CutSheet', _BenchShadow: 'shadow' };
  isle.eyes.forEach((e, n) => {
    const { forward, right, up } = basis(e.eye, e.at), seen = seenFrom({ eye: e.eye, at: e.at, fov: e.fov, width: w, height: h, near: 0.08 }), [lo, hi] = shadowBox(e.eye, forward, ShadowTo), sun = seenFromSun(sky.sun, lo, hi, ShadowSize), tall = Math.tan((e.fov * Math.PI) / 360), broad = (tall * w) / h;
    const near = dark(Number(o.hour)) > 0.3 ? isle.lamps.map((v) => ({ v, far: Math.hypot(...v.map((x, k) => x - e.eye[k])) })).sort((a, b) => a.far - b.far).slice(0, Lamps + 1) : [];
    const lamps = Array.from({ length: Lamps }, (_, k) => (near[k] ? [near[k].v[0], near[k].v[1] - 0.25, near[k].v[2], Math.min(1, 3 * Math.max(0, 1 - near[k].far / Math.min(60, near[Lamps]?.far ?? 60)))] : [0, -9999, 0, 0]));
    const slots = Array.from({ length: 8 }, (_, k) => lamps[k] ?? [0, -9999, 0, 0]);
    const eye = { ...steady, unity_MatrixVP: seen.clip, _WorldSpaceCameraPos: e.eye, _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h], _BenchToShadow: sun.map, _BenchShadowTo: [ShadowTo * 0.85, ShadowTo, 1 / ShadowSize, (1.5 * sun.texel) / (hi[0] - lo[0])], _BenchForward: [...forward, 0], _BenchRight: [...right.map((v) => v * broad), 0], _BenchUp: [...up.map((v) => v * tall), 0], _BenchLamps: lamps.flat(), _FireLightAt: slots.flatMap((v) => [v[0], v[1], v[2], v[3] > 0 ? LampReach * 1.4 : 0]), _FireLightOf: slots.flatMap((v, k) => [...LampLight.map((c) => c * 1.2 * v[3]), k]), _BenchLampLight: [...LampLight, LampReach] };
    const cast = { ...eye, unity_MatrixVP: sun.clip, _LightDirection: sky.sun }, there = isle.meshes.filter((m) => off(m, e.eye) >= m.from && off(m, e.eye) < m.to);
    for (const [k] of e.plants) seq.lines.push(`places e${n}-${k} e${n}-${k}.places`);
    const plants = e.plants.map(([k, many]) => ({ k: isle.kinds[k], places: `e${n}-${k}`, draw: { mesh: isle.kinds[k].file, count: isle.kinds[k].count, instances: many } }));
    const built = there.filter((m) => m.kind === 'built'), asDrawn = (m, cull) => ({ mesh: m.file, count: m.count, cull });
    step(seq, reflects, 'builtshadow', { globals: cast, images, depth: 'shadow', wipe: [['shadow', [0, 0, 0, 0]]], draw: asDrawn(built[0], true) });
    for (const m of built.slice(1)) if (off(m, e.eye) < ShadowTo * 1.5) step(seq, reflects, 'builtshadow', { globals: cast, images, depth: 'shadow', draw: asDrawn(m, true) });
    for (const p of plants) if (p.k.shades) step(seq, reflects, 'cutshadow', { globals: cast, images, places: p.places, depth: 'shadow', draw: p.draw });
    step(seq, reflects, 'sky', { globals: eye, images, outputs: ['lit'], depth: 'deep', wipe: [['lit', [0, 0, 0, 1]], ['deep', [0, 0, 0, 0]]] });
    step(seq, reflects, 'sea', { globals: eye, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'sea', count: 6 } });
    for (const [kind, pass, cull] of [['ground', 'ground', true], ['built', 'built', true], ['trod', 'trod', true], ['water', 'wet', false]]) for (const m of there.filter((x) => x.kind === kind)) step(seq, reflects, pass, { globals: eye, images, outputs: ['lit'], depth: 'deep', draw: asDrawn(m, cull) });
    for (const p of plants) step(seq, reflects, 'cut', { globals: eye, images, places: p.places, outputs: ['lit'], depth: 'deep', draw: p.draw });
    seq.target(`out${n}`, ...o.size);
    step(seq, reflects, 'tone', { globals: { ...tone, _EyeOpens: 1 }, images: { _BlitTexture: 'lit' }, outputs: [`out${n}`] });
    seq.lines.push(`save out${n} out${n}.f32`);
  });
  seq.run(t);
  isle.eyes.forEach((e, n) => {
    const file = join(o.out, `${o.name}-${e.name}.png`);
    writeFileSync(file, png(...o.size, linearToRgb(seq.read(`out${n}.f32`), ...o.size)));
    console.log(`castle-bench: ${file}`);
  });
  console.log(`castle-bench: nothing set ${[...seq.unset].sort().join(', ')}`);
  if (!o.laid) rmSync(folder, { recursive: true });
}

const eased = (t) => { const s = Math.min(1, Math.max(0, t)); return s * s * (3 - 2 * s); };
const dark = (hour) => (hour > 12 ? eased((hour - 17.3) / 1) : 1 - eased((hour - 5.8) / 1));

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), take = (n, d) => (args.includes(n) ? args.splice(args.indexOf(n), 2)[1] : d), laid = args.includes('--laid'), sets = {};
  for (let s = take('--set'); s; s = take('--set')) sets[s.split('=')[0]] = s.split('=')[1].split(',').map(Number);
  const o = { hour: take('--hour', '12.4'), size: take('--size', '960x540').split('x').map(Number), fine: Number(take('--fine', '2')), weather: take('--weather', 'humidity=0.45'), looks: take('--looks', 'all'), name: take('--name', 'castle'), laid, sets };
  const [out, ...eyes] = args.filter((a) => a !== '--laid');
  const clock = Date.now();
  draw({ ...o, out: resolve(out), eyes: eyes.flatMap((e) => (e.startsWith('{') ? [e] : e.split(','))) });
  console.log(`castle-bench: ${((Date.now() - clock) / 1000).toFixed(0)} s`);
}
