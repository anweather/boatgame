// A building kind pictured without Unity: its recipe made by the game's plain code (Meshes/), drawn by the kit's own shader (Kit.shader's forward and shadow passes as they stand) on a software Vulkan driver through the sky bench's host, under the city workbench's sun, sky and camera (WorkbenchPart.cs) and the game's tone curve: four sides, a corner at a person's height and a sheet of its variations; and a picture set beside a kept one. Usage: tools/kit-bench/README.md.
import { createHash } from 'node:crypto';
import { copyFileSync, existsSync, linkSync, mkdirSync, readFileSync, readdirSync, renameSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Sequence, run, tools } from '../sky-bench/bench.mjs';
import { linearToRgb, passProgram, png, toneNumbers } from '../sky-bench/lib.mjs';
import { said, sampledCut } from '../lib/cut-leaf.mjs';
import { box, capsule, linear, materials, number, painting, readPng, seenFrom, seenFromSun, seenInWater, sides, sidesOf, skyLight, stand, toSun, under, workbench } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const root = resolve(here, '../..');
export const boat = join(root, 'unity/Assets/Boat');
export const build = join(here, 'build');
const kitShaders = join(boat, 'Scripts/Materials/Shaders');
const lookShaders = join(boat, 'Scripts/Look/Shaders');
const ShadowSize = 4096, SceneShadowSize = 8192, Sun = 1, IndoorLayer = 2, Canopies = 40, Lamps = 160, Smokes = 24, Rooms = 16, Panes = 4, WetLamps = 24, FallSpeed = 8.5;
const glowOf = (glows, look) => glows[Object.keys(glows).filter((k) => look.startsWith(k)).sort((a, b) => b.length - a.length)[0]];

export const through = { 'kit.sail': [0.62, 0.54, 0.4, 0.12], 'kit.markred': [0.45, 0.2, 0.14, 0.12], 'kit.markblack': [0.1, 0.09, 0.08, 0.12], 'kit.palmleaf': [0.35, 0.4, 0.15, 0.12], 'kit.dryleaf': [0.35, 0.28, 0.14, 0.12], 'kit.stockfish': [0.4, 0.28, 0.16, 0.12], 'kit.cloth': [0.5, 0.45, 0.35, 0.12], 'kit.seaweed': [0.4, 0.5, 0.15, 0.12], 'kit.shipcanvas': [0.5, 0.44, 0.35, 0.9], 'kit.shipcanvasold': [0.5, 0.44, 0.35, 0.9], 'kit.sunmark': [0.5, 0.26, 0.12, 0.9], 'kit.tansail': [0.5, 0.4, 0.28, 0.9], 'kit.oldsail': [0.55, 0.5, 0.4, 0.9] };

const newest = (folder) => readdirSync(folder, { withFileTypes: true }).reduce((most, f) => {
  if (f.name === 'bin' || f.name === 'obj' || f.name === 'build') return most;
  const p = join(folder, f.name);
  return Math.max(most, f.isDirectory() ? newest(p) : statSync(p).mtimeMs);
}, 0);

function benchBlown(program, laid) {
  const own = 'float4 ComputeScreenPos(float4 p) { return float4((p.xy + p.w) * 0.5, p.zw); }\n', from = 'LinearEyeDepth(i.positionCS.z, _ZBufferParams)';
  if (!program.text.includes(from)) throw new Error('a flame or a smoke no longer asks how deep it lies');
  const cut = program.text.indexOf('DeclareDepthTexture.hlsl"') + 'DeclareDepthTexture.hlsl"'.length;
  return { vertex: program.vertex, fragment: 'BenchBlown', text: `#define GROUND_NEW\n#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"\n${program.text.slice(0, cut)}\n${own}${program.text.slice(cut).replaceAll(from, 'dot(i.world - _WorldSpaceCameraPos, _BenchForward.xyz)')}\nhalf4 BenchBlown(Varyings i) : SV_Target { half4 c = ${program.fragment}(i); return half4(${laid}); }\n` };
}

function fireSheets() {
  const kept = join(build, 'fire');
  if (existsSync(join(kept, 'whole'))) return kept;
  mkdirSync(kept, { recursive: true });
  run('python3', ['-c', `import sys, numpy as np
from PIL import Image
Image.MAX_IMAGE_PIXELS = None
for name in ('bonfire', 'torch', 'bonfire motion', 'torch motion'):
    p = np.asarray(Image.open(sys.argv[1] + '/Fire ' + name + '.png').convert('RGB').resize((2048, 2048), Image.BOX), dtype=np.float32) / 255
    np.dstack([p[::-1], np.ones((2048, 2048), dtype=np.float32)]).astype(np.float32).tofile(sys.argv[2] + '/' + name.replace(' ', '-') + '.f32')
open(sys.argv[2] + '/whole', 'w').close()`, join(root, 'unity/Assets/Resources/Fire'), kept], process.env);
  return kept;
}

const leafLight = (up) => {
  const between = (from, to) => Math.min(1, Math.max(0, ((Math.asin(up) * 180) / Math.PI - from) / (to - from))), smooth = (x) => x * x * (3 - 2 * x), dusk = smooth(between(3, -2));
  return [1, 0.7 * dusk, smooth(between(10, 35)), 0.7 * dusk];
};
const cutHere = (program) => ({ ...program, text: '#define LEAF_LIT\n' + said(sampledCut(program.text.replace('#include "CutLight.hlsl"', () => readFileSync(join(lookShaders, 'CutLight.hlsl'), 'utf8'))), [['Aired(lit, p)', 'BenchHazed(lit, p)'], ['SampleSH(n)', '(SampleSH(n) * BenchSkyOpen(p, n))']]) });

const withoutThePeaksCloud = (program) => ({ ...program, text: said(program.text, [['TEXTURE3D(_CloudShape); SAMPLER(sampler_CloudShape);', ''], ['#include "PeakCapForm.hlsl"', 'float4 _PeakCapAt;\nfloat CapBefore(float3 p) { return 0.0; }']]) });

export function compiled(t) {
  const out = join(build, 'spv'), stamp = join(out, 'reflects.json');
  const read = [kitShaders, lookShaders, join(boat, 'Scripts/Land/Shaders'), join(here, '../ashore-bench/include'), join(boat, 'Scripts/World/Shaders'), join(boat, 'Scripts/Light/Shaders'), join(boat, 'Scripts/Faces/Shaders'), join(boat, 'Scripts/Air/Shaders'), join(boat, 'Scripts/Sky/Shaders'), join(here, 'include'), join(here, '../sky-bench/include')];
  const since = Math.max(...read.map(newest), statSync(join(here, 'occlusion.hlsl')).mtimeMs, statSync(join(here, 'water.hlsl')).mtimeMs, statSync(join(here, 'sea.hlsl')).mtimeMs, statSync(join(here, 'skylight.hlsl')).mtimeMs, statSync(join(here, 'rain.hlsl')).mtimeMs, statSync(join(here, 'ground.hlsl')).mtimeMs, newest(join(boat, 'Scripts/Paths/Shaders')), statSync(fileURLToPath(import.meta.url)).mtimeMs);
  if (existsSync(stamp) && statSync(stamp).mtimeMs > since) return JSON.parse(readFileSync(stamp, 'utf8'));
  mkdirSync(out, { recursive: true });
  const includes = [join(here, 'include'), join(here, '../sky-bench/include'), kitShaders, lookShaders, join(boat, 'Scripts/Land/Shaders'), join(boat, 'Scripts/Sky/Shaders'), here].flatMap((i) => ['-I', i]);
  const words = ['_MAIN_LIGHT_SHADOWS', 'MAIN_LIGHT_CALCULATE_SHADOWS', '_SHADOWS_SOFT', '_LIGHT_LAYERS', 'KIT_WET', '_SCREEN_SPACE_OCCLUSION', '_ADDITIONAL_LIGHTS'].flatMap((w) => ['-D', w]);
  const dxc = (src, stage, entry, name, more = []) => run(t.dxc, [...more, '-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-T', `${stage}_6_0`, '-E', entry, ...words, ...more, ...includes, src, '-Fo', join(out, name)], t.env);
  const kit = readFileSync(join(kitShaders, 'Kit.shader'), 'utf8').replaceAll('#include_with_pragmas', '#include');
  const programs = { kit: passProgram(kit, 0), shadow: passProgram(kit, 1), tone: withoutThePeaksCloud(passProgram(readFileSync(join(boat, 'Scripts/Sky/Shaders/ToneCurve.shader'), 'utf8'), 0)), mirror: passProgram(readFileSync(join(kitShaders, 'WetMirror.shader'), 'utf8'), 0) };
  const flame = passProgram(readFileSync(join(boat, 'Scripts/Land/Shaders/Flame.shader'), 'utf8'), 1), smoke = passProgram(readFileSync(join(boat, 'Scripts/Land/Shaders/Smoke.shader'), 'utf8'), 0);
  Object.assign(programs, { flame: benchBlown(flame, 'c.rgb, 1.0 - c.a'), smoke: benchBlown(smoke, 'c.rgb * c.a, 1.0 - c.a') });
  const cutShader = readFileSync(join(lookShaders, 'CutLeaf.shader'), 'utf8');
  Object.assign(programs, { cut: cutHere(passProgram(cutShader, 0)), cutshadow: passProgram(cutShader, 1) });
  const reflects = {};
  const source = (name) => {
    const src = join(out, `${name}.hlsl`);
    writeFileSync(src, programs[name].text);
    return src;
  };
  for (const [name, p] of Object.entries(programs)) {
    const src = source(name);
    dxc(src, 'vs', p.vertex, `${name}.vert.spv`);
    dxc(src, 'ps', p.fragment, `${name}.frag.spv`);
    if (name !== 'kit' && name !== 'tone') continue;
    dxc(src, 'vs', p.vertex, `dark${name}.vert.spv`, ['-D', 'DARK_PLACES=1']);
    dxc(src, 'ps', p.fragment, `dark${name}.frag.spv`, ['-D', 'DARK_PLACES=1']);
  }
  dxc(join(out, 'kit.hlsl'), 'ps', programs.kit.fragment, 'kitlamp.frag.spv', ['-D', 'BENCH_LAMP_CONE']);
  const occlusion = join(here, 'occlusion.hlsl');
  dxc(occlusion, 'vs', 'BenchWhole', 'whole.vert.spv');
  dxc(occlusion, 'vs', 'LitPassVertex', 'facing.vert.spv');
  for (const [name, entry] of [['facing', 'BenchFacing'], ['open', 'Open'], ['smooth', 'Smooth'], ['urpopen', 'UrpOpen'], ['urpblur', 'UrpBlur'], ['urplast', 'UrpLast']]) dxc(occlusion, 'ps', entry, `${name}.frag.spv`);
  const water = join(here, 'water.hlsl');
  for (const [name, entry] of [['sky', 'BenchSky'], ['water', 'BenchWater'], ['bloom', 'BenchBloom']]) dxc(water, 'ps', entry, `${name}.frag.spv`);
  const rain = join(here, 'rain.hlsl');
  for (const [name, entry] of [['falling', 'BenchFalling'], ['drip', 'BenchDrip']]) dxc(rain, 'ps', entry, `${name}.frag.spv`);
  const sea = join(here, 'sea.hlsl');
  dxc(sea, 'vs', 'LitPassVertex', 'sea.vert.spv');
  dxc(sea, 'ps', 'SeaFace', 'sea.frag.spv');
  dxc(join(here, 'ground.hlsl'), 'vs', 'LitPassVertex', 'ground.vert.spv');
  dxc(join(here, 'ground.hlsl'), 'ps', 'GroundFace', 'ground.frag.spv');
  for (const [name, entry] of [['placed', 'BenchPlaced'], ['skyadded', 'SkyAdded']]) dxc(join(here, 'skylight.hlsl'), 'ps', entry, `${name}.frag.spv`);
  const land = join(boat, 'Scripts/Land/Shaders'), rock = passProgram(readFileSync(join(land, 'BrokenCliff.shader'), 'utf8'), 0), rocks = join(out, 'rock.hlsl');
  writeFileSync(rocks, ['_MAIN_LIGHT_SHADOWS', '_ROCK_PEAK'].map((w) => `#define ${w}\n`).join('') + rock.text);
  for (const [stage, entry, name] of [['vs', rock.vertex, 'rock.vert.spv'], ['ps', rock.fragment, 'rock.frag.spv']])
    run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-fvk-auto-shift-bindings', '-T', `${stage}_6_0`, '-E', entry, ...[join(here, '../ashore-bench/include'), land, join(here, '../sky-bench/include')].flatMap((i) => ['-I', i]), rocks, '-Fo', join(out, name)], t.env);
  for (const name of ['rock', 'flame', 'smoke', 'cut', 'cutshadow', 'placed', 'skyadded', 'kit', 'kitlamp', 'darkkit', 'darktone', 'ground', 'sea', 'tone', 'facing', 'open', 'smooth', 'urpopen', 'urpblur', 'urplast', 'sky', 'water', 'bloom', 'mirror', 'falling', 'drip']) reflects[name] = JSON.parse(run(t.cross, [join(out, `${name}.frag.spv`), '--reflect'], t.env));
  reflects.shadow = JSON.parse(run(t.cross, [join(out, 'shadow.vert.spv'), '--reflect'], t.env));
  reflects.cutshadow.ubos = JSON.parse(run(t.cross, [join(out, 'cutshadow.vert.spv'), '--reflect'], t.env)).ubos;
  reflects.cutshadow.types = { ...reflects.cutshadow.types, ...JSON.parse(run(t.cross, [join(out, 'cutshadow.vert.spv'), '--reflect'], t.env)).types };
  writeFileSync(stamp, JSON.stringify(reflects));
  return reflects;
}

export function meshesBuilt(t) {
  const dll = join(build, 'kitmeshes/kitmeshes.dll');
  const since = Math.max(newest(join(here, 'Meshes')), newest(join(boat, 'Scripts')), newest(join(root, 'core/World')), newest(join(root, 'core/Islands')));
  if (!existsSync(dll) || statSync(dll).mtimeMs < since) {
    run(t.dotnet, ['build', join(here, 'Meshes'), '-c', 'Release', '-o', join(build, 'kitmeshes')], t.env);
    writeFileSync(dll, readFileSync(dll));
  }
  return dll;
}

const bonfire = { _FireFps: 25.6, _Cover: 0.9, _FireHot: 0.85, _FireCools: 0.6, _Soot: 0.3, _Torn: 0.08, _DayCools: 0.7 };
const gameFire = [['Body', bonfire], ['Tongue', { ...bonfire, _FireLayer: 1, _FireFps: 34.56 }], ['Smoke', {}], ['Spark', {}]];
const softFire = [['Body', { ...bonfire, _FireHot: 0.76, _DayCools: 0.86, _DayTear: 0.35, _TowardEye: 0.3 }], ['Tongue', { ...bonfire, sheet: 'torch', _FireFps: 51.2, _FireHot: 0.88, _FireCools: 0.65, _Soot: 0.1, _DayCools: 0.86, _DayTear: 0.7, _TowardEye: 0.32 }], ['Smoke', {}], ['Spark', { _Round: 1, _TowardEye: 0.34 }]];
const calm = { _SwayFlap: [0.05, 0.03, 0, 0], _SwayPhase: [1, 2, 0.7, 2.1], _SwayBend: [0, 0, 0, 0] };
const KeptScenes = 24;
const switches = (process.env.BENCH_SWITCHES ?? '').split(' ').filter(Boolean);

function keptScene(t, dll, folder, asked) {
  const name = createHash('sha1').update(JSON.stringify([asked, Object.entries(process.env).filter(([k]) => k.startsWith('BENCH_') && k !== 'BENCH_LIES').sort(), statSync(dll).mtimeMs])).digest('hex').slice(0, 16), kept = join(build, 'scenes', name);
  if (!existsSync(join(kept, 'whole'))) {
    const making = `${kept}-${process.pid}`;
    run(t.dotnet, [dll, making, ...asked], t.env);
    writeFileSync(join(making, 'whole'), '');
    if (existsSync(join(kept, 'whole'))) rmSync(making, { recursive: true });
    else renameSync(making, kept);
    const all = readdirSync(join(build, 'scenes')).map((f) => join(build, 'scenes', f)).filter((f) => existsSync(join(f, 'whole'))).sort((a, b) => statSync(b).mtimeMs - statSync(a).mtimeMs);
    for (const old of all.slice(KeptScenes)) if (Date.now() - statSync(old).mtimeMs > 600000) rmSync(old, { recursive: true });
  }
  mkdirSync(folder, { recursive: true });
  for (const f of readdirSync(kept)) linkSync(join(kept, f), join(folder, f));
}

export function wetAfter(t, rained) {
  return JSON.parse(run(t.dotnet, [meshesBuilt(t), '-', 'wet', ...rained.map(String)], t.env));
}

export function rainOf(o, scene, light, sun, glows, wet) {
  if (!wet) return {};
  const [now = 0, x = 0, z = 0] = o.rain ?? [], long = Math.hypot(x, FallSpeed, z), fall = [x / long, -FallSpeed / long, z / long];
  const near = [0, 1, 2].map((i) => scene.eye[i] + 0.25 * (scene.at[i] - scene.eye[i])), from = (p) => Math.hypot(...p.map((v, i) => v - near[i]));
  const lamps = o.lit ? scene.lamps.filter((l) => (!glowOf(glows, l.look) || l.size > 0) && l.much > 0.5).sort((a, b) => from(a.at) - 8 * Math.min(a.size, 0.6) - from(b.at) + 8 * Math.min(b.size, 0.6)).slice(0, WetLamps) : [];
  const high = light.high ?? light.behind, low = light.low ?? light.behind;
  return {
    _KitWetOn: 1, _KitRainFall: [...fall, 0], _KitWet: [wet.spots, wet.soak, wet.film, wet.pool], _KitWetNow: [now, o.clock, wet.drying ? 1 : 0, Math.min(o.lit, 1.5) * o.wetLamps],
    _KitWetGroundRect: scene.wetGround ? [...scene.wetGround.from, 1 / scene.wetGround.across, 1 / scene.wetGround.across] : [0, 0, 0, 0],
    _KitWetLampAt: lamps.flatMap((l) => [...l.at, Math.max(0.06, l.size * 0.4)]), _KitWetLampColour: lamps.flatMap((l) => [...l.colour.map((c) => (0.8 * linear(c) + 0.15) * 2.6 * Math.min(1, 0.5 / Math.max(l.size, 0.1)) ** 2), 0]), _KitWetLampCount: lamps.length,
    _KitWetSkyHigh: [...high.map(linear), 0], _KitWetSkyLow: [...low.map(linear), 0], _KitWetUnder: [...low.map((c, i) => 0.1 * linear(c) + 0.06 * linear(high[i])), 0], _KitWetMist: o.lampAir, _BenchWetSky: 1, _BenchDrops: [now, x / FallSpeed, z / FallSpeed, 0],
  };
}

function meshesOf(t, o, folder) {
  const dll = meshesBuilt(t);
  if (o.meshes) return void readdirSync(o.meshes).forEach((f) => linkSync(join(o.meshes, f), join(folder, f)));
  if (o.scene) return void keptScene(t, dll, folder, [`scene:${o.place}`, `eye=${o.eye.join(',')}`, `at=${o.at.join(',')}`, `reach=${o.reach}`, ...Object.entries(o.asked).map(([k, v]) => `${k}=${v}`), ...o.figures.map((f) => `figure=${f}`), ...switches]);
  run(t.dotnet, [dll, folder, o.place, o.kind, o.furniture ? 'furniture' : 'type', o.seed, o.count, o.variants ?? '-', ...switches], t.env);
}

const Samplers = {
  sampler_BaseMap: 'repeat linear', sampler_FireRamp: 'clamp linear', sampler_FireSheet: 'clamp linear', sampler_FireMotion: 'clamp linear', sampler_CloudShadowTex: 'repeat linear', sampler_CloudShape: 'repeat linear', sampler_PeakCapGround: 'clamp linear', sampler_CutSheet: 'clamp linear slanted', sampler_PointClamp: 'clamp nearest', sampler_point_clamp: 'clamp nearest',
  sampler_DarkLight: 'clamp linear', sampler_LinearClamp: 'clamp linear', sampler_linear_clamp: 'clamp linear', sampler_LinearClampCompare: 'clamp linear compare',
};

export class Pictures extends Sequence {
  constructor(folder) {
    super(folder, join(build, 'spv'));
    this.known = new Set();
  }

  step(vert, frag, reflect, { globals, images = {}, outputs = [], depth, wipe = [], draw, over }) {
    this.pass(frag, { ...reflect, separate_images: [] }, { vert, globals, outputs: outputs.length ? outputs : ['-'], images: {} });
    for (const image of reflect.separate_images ?? []) this.lines.push(`image ${image.binding} ${images[image.name] ?? (image.type === 'texture3D' ? 'black3d' : 'white')}`);
    for (const s of reflect.separate_samplers ?? []) {
      if (!Samplers[s.name]) throw new Error(`the shader reads a sampler the bench does not know: ${s.name}`);
      this.lines.push(`sampler ${s.binding} ${Samplers[s.name]}`);
    }
    if (depth) this.lines.push(`into ${depth}`);
    if (over) this.lines.push('over');
    for (const [name, colour] of wipe) this.lines.push(`wipe ${name} ${colour.join(' ')}`);
    if (draw) this.lines.push(`draw ${draw.mesh} ${draw.first} ${draw.count} ${draw.cull ? 1 : 0}`);
  }
}

export function lightOf(o) {
  const w = workbench(readFileSync(join(boat, 'Scripts/Kit/Editor/WorkbenchPart.cs'), 'utf8'));
  return { ...w, ...o.light };
}

function stageOf(thing, sunk) {
  const [w, d] = [thing.hi[0] - thing.lo[0], thing.hi[2] - thing.lo[2]], out = Math.max(60, 4 * Math.max(w, d));
  return { pad: box([thing.lo[0] - out, -0.2, thing.lo[2] - out], [thing.hi[0] + out, sunk, thing.hi[2] + out]), figure: capsule([thing.hi[0] + 0.7, sunk, thing.lo[2] - 0.4], 1.8, 0.45) };
}

export function draw(o) {
  const folder = join(build, `run-${process.pid}`);
  mkdirSync(folder, { recursive: true });
  try {
    return drawn(o, folder);
  } finally {
    if (o.keep) console.log(`kit-bench: the run is kept in ${folder}`);
    else rmSync(folder, { recursive: true });
  }
}

function behindIt(rgb, sky, stood, width, height, fine) {
  if (sky.width !== width || sky.height !== height) throw new Error(`the picture behind is ${sky.width}x${sky.height}, not ${width}x${height}`);
  const each = sky.rgb.length / (width * height);
  for (let y = 0; y < height; y++)
    for (let x = 0; x < width; x++) {
      let open = 0;
      for (let j = 0; j < fine; j++) for (let i = 0; i < fine; i++) { const k = ((y * fine + j) * width * fine + x * fine + i) * 4; open += stood[k] || stood[k + 1] || stood[k + 2] ? 0 : 1; }
      const share = open / (fine * fine), at = y * width + x;
      if (share) for (let c = 0; c < 3; c++) rgb[at * 3 + c] = Math.round(rgb[at * 3 + c] * (1 - share) + sky.rgb[at * each + c] * share);
    }
}

export function airOf(o, light, sun) {
  const high = light.high ?? light.behind, low = light.low ?? light.behind, strong = light.sunColour.map((c) => linear(c) * light.sunStrength);
  const [thin = 0, from = 25] = o.haze ?? [];
  return {
    _BenchHaze: [thin, from, ...(o.mist ?? [0, 0])], _BenchHigh: [...high.map(linear), 0], _BenchLow: [...low.map(linear), 0],
    _BenchGlow: [...(light.glow ? light.glow.map(linear) : strong.map((c) => c * 0.3 * Math.max(0.35, 1 - 1.6 * sun[1]))), 0], _BenchClouds: o.clouds ?? [0, 0, 0, 0], _BenchNight: [...(o.stars ?? [0, 0]), 0, 0],
  };
}

export function skiesOf(count, gain, light, sun) {
  const low = (light.low ?? light.behind).map(linear), high = (light.high ?? light.behind).map(linear), strong = light.sunColour.map((c) => linear(c) * light.sunStrength), dim = Math.max(0, Math.min(1, 1 - sun[1] * 1.6));
  return Array.from({ length: count }, (_, k) => {
    const up = (k + 0.5) / count, around = k * 2.399963, across = Math.sqrt(1 - up * up), way = [across * Math.cos(around), up, across * Math.sin(around)];
    const toSun = Math.max(0, way[0] * sun[0] + way[1] * sun[1] + way[2] * sun[2]), t = 1 - (1 - up) ** 3.2;
    return { way, light: low.map((v, c) => ((v + (high[c] - v) * t + strong[c] * 0.3 * dim * toSun ** 5) * 2 * gain) / count) };
  });
}

export const runsOf = (skins) => skins.reduce((runs, s) => {
  const last = runs[runs.length - 1];
  if (last && last.first + last.count === s.first) last.count += s.count;
  else runs.push({ first: s.first, count: s.count });
  return runs;
}, []);

export function roomsOf(rooms, o, shades, kitDrawnCs, cut) {
  const number = (name) => Number(new RegExp(`\\b${name} = ([\\d.]+)f`).exec(kitDrawnCs)[1]), none = [0, 0, 0, 0], [fire, lamp, windows] = o.indoors;
  const four = (list) => (list.length ? list.flat() : none), burning = (at, k) => (at ? [...at, k] : none);
  const all = rooms.slice(0, Rooms), panes = all.flatMap((r) => Array.from({ length: Panes }, (_, k) => (r.panes[k] && windows ? [...r.panes[k].slice(0, 3), r.panes[k][3] * windows] : none)));
  return {
    _KitRooms: all.length, _BenchRooms: all.length, _KitPanes: 1, _KitIndoorShades: cut ? [1, 1, 1, 1] : [...shades, number('DeepestSky')],
    _KitIndoorReach: ['DoorReach', 'FireReach', 'LampReach', 'DoorLight'].map(number), _KitHearthGlow: [...['GlowReach', 'GlowShare', 'GlowMost'].map(number), 0],
    _KitRoomAt: four(all.map((r) => r.at)), _KitRoomSize: four(all.map((r) => r.size)), _BenchRoomAt: four(all.map((r) => r.at)), _BenchRoomSize: four(all.map((r) => r.size)),
    _KitRoomDoor: four(all.map((r) => burning(r.doors[0], 9))), _KitRoomDoorTwo: four(all.map((r) => burning(r.doors[1], 1))), _KitRoomPane: four(panes),
    _KitRoomFire: four(all.map((r) => burning(r.fire, Math.min(r.fireMost, fire)))), _KitRoomLamp: four(all.map((r) => burning(r.lamp, lamp))),
  };
}

function smallLights(rooms, o, light) {
  const day = light.side.map((c, i) => linear(c) + 0.35 * linear(light.sky[i]) + 0.05 * linear(light.sunColour[i]) * light.sunStrength);
  return rooms.slice(0, Rooms).flatMap((r, i) => [
    ...r.skins.map((w) => ({ at: w.at, reach: 3 + 3 * w.size, room: i + 1, colour: w.colour.map((c, k) => (0.7 * linear(c) + 0.12) * day[k] * o.indoors[2] * 24 * w.size) })),
    ...r.small.map((w) => ({ at: w.at, reach: 2 + 5 * w.size, room: i + 1, colour: w.colour.map((c) => (0.8 * linear(c) + 0.08) * o.indoors[3] * w.size * 9) })),
  ]);
}

function steamOf(scene, wet, from) {
  if (!wet || wet.steam < 0.05) return [];
  return (scene.canopies ?? []).filter((c) => c[3] > 1.2 && c[3] < 9).sort((a, b) => from(a) - from(b)).slice(0, 10).map(([x, y, z, reach]) => [x, y + 0.45 * reach, z, 1.2 * wet.steam]);
}

function shineOf(scene, glows, o, light, sun, wet) {
  const near = [0, 1, 2].map((i) => scene.eye[i] + 0.3 * (scene.at[i] - scene.eye[i])), from = (p) => Math.hypot(...p.map((v, i) => v - near[i]));
  const caps = [...(scene.canopies ?? [])].sort((a, b) => from(a.slice(0, 3)) - a[3] - from(b.slice(0, 3)) + b[3]).slice(0, Canopies);
  const lamps = o.lit ? [...(scene.lamps ?? [])].filter((l) => !glowOf(glows, l.look) || l.size > 0).sort((a, b) => from(a.at) - 6 * Math.min(a.size, 0.45) - from(b.at) + 6 * Math.min(b.size, 0.45)).slice(0, Lamps) : [];
  const steam = o.place.startsWith('cap') ? [] : steamOf(scene, wet, from), smokes = [...steam, ...(o.smoke ? [...(scene.smokes ?? [])].sort((a, b) => b[3] - a[3]) : [])].slice(0, Smokes);
  const small = smallLights(scene.rooms ?? [], o, light).sort((a, b) => from(a.at) - from(b.at)).slice(0, Lamps / 2), out = lamps.slice(0, Lamps - small.length);
  return {
    ...airOf(o, light, sun), _BenchCanopies: caps.flat(), _BenchLamps: [...small.flatMap((l) => [...l.at, l.reach]), ...out.flatMap((l) => [...l.at, 4 + 7 * l.size])],
    _BenchLampColours: [...small.flatMap((l) => [...l.colour, l.room]), ...out.flatMap((l) => [...l.colour.map((c) => (0.65 * linear(c) + 0.2) * o.lit * l.much * (0.35 + 1.5 * l.size) * (glowOf(glows, l.look)?.lights ?? 1.4)), 0])],
    ...(scene.column ? { _BenchColumn: scene.column.slice(0, 4), _BenchColumnForm: [...scene.column.slice(4, 7), scene.column[7] * (0.25 + 0.95 * (o.lamps ? 1 : 0))] } : { _BenchColumnForm: [0, 0, 0, 0] }),
    _BenchSmokes: smokes.flat(), _BenchWind: [...(o.wind ?? [1, 0.25]), o.smoke ?? 0, smokes.length],
    _BenchSnow: o.snow ?? 0,
    _BenchCounts: [caps.length, small.length + out.length, o.shade, o.wet],
  };
}

function drawn(o, folder) {
  const began = Date.now(), clock = {};
  const lap = (name, since) => (clock[name] = (Date.now() - since) / 1000);
  const t = tools();
  const reflects = compiled(t);
  let since = Date.now();
  lap('compile', began);
  meshesOf(t, o, folder);
  const kit = JSON.parse(readFileSync(join(folder, 'kit.json'), 'utf8'));
  if (o.scene) {
    const all = kit.things, { lo, hi } = kit.scene;
    kit.things = [{ ...all[0], what: o.place, lo, hi, triangles: all.reduce((n, a) => n + a.triangles, 0), skins: all.flatMap((a) => a.skins) }];
    [o.eye, o.at, o.views, o.sheet] = [kit.scene.eye, kit.scene.at, ['given'], false];
  }
  lap('meshes', since);
  since = Date.now();
  const laid = materials(boat), light = lightOf(o), sun = toSun(light), sky = skyLight(light);
  const seq = new Pictures(folder);
  const texture = (name, p, wrap, filter) => seq.texture(name, { dims: 2, width: p.width, height: p.height, depth: 1, mips: p.mips, channels: 4, wrap, filter, data: p.data });
  const one = (v) => ({ width: 1, height: 1, mips: 1, data: new Float32Array(v) });
  texture('white', one([1, 1, 1, 1]), 'repeat', 'linear');
  seq.texture('black3d', { dims: 3, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(4) });
  const paintings = {};
  const paintingOf = (skin) => {
    if (skin.painting === 'none') return null;
    if (skin.painting) {
      const p = kit.paintings[skin.painting];
      return (paintings[skin.painting] ??= Object.assign(painting({ ...p, rgb: readFileSync(join(folder, p.file)) }, { firstRowOnTop: false, mips: !['straw', 'people', 'tones'].includes(skin.painting) }), { name: skin.painting }));
    }
    const { picture } = laid[skin.paint] ?? laid.Stone;
    return picture ? (paintings[picture] ??= Object.assign(painting(readPng(readFileSync(picture)), { firstRowOnTop: true }), { name: `painting${Object.keys(paintings).length}` })) : null;
  };
  const cutOf = (look) => kit.cutSheets?.find((s) => s.look === look);
  const skins = kit.things.map((thing) => thing.skins.map((skin) => {
    const gleam = glowOf(kit.glows, skin.look), flame = gleam?.burns, glow = gleam ? gleam.share * (flame ? 1 : o.asked?.in ? Math.max(Math.min(o.lit, 1), o.indoors[3] * 0.9) : Math.min(o.lit, 1)) : 0;
    const lets = kit.scene && through[skin.look], still = kit.scene && glowOf(kit.stills, skin.look);
    const material = laid[skin.paint] ?? laid.Stone, painted = paintingOf(skin), missing = skin.painting === 'checker';
    const burning = flame && painted;
    const coal = skin.look.startsWith('kit.ember') && process.env.BENCH_EMBERS !== 'painted', cold = skin.look.startsWith('kit.ember') && !coal;
    const own = ['straw', 'people', 'sheet', 'tones', 'afarsheet'].includes(skin.painting) || skin.painting.startsWith('ground') || missing ? skin.colour.map(linear) : under(skin.colour, painted ? painted.mean : [1, 1, 1]);
    return {
      draw: { mesh: 'kit', first: skin.first, count: skin.count, cull: !lets && !skin.twoSided && !cutOf(skin.look) && material.cull && skin.painting !== 'straw' },
      base: painted?.name ?? 'white',
      frame: skin.frame ?? -1, caster: skin.caster || skin.look === "the rock's shade", uncast: skin.uncast, fire: skin.fire,
      cut: cutOf(skin.look),
      wet: skin.look === 'water' || Boolean(still), ground: /^ground \d/.test(skin.look),
      drips: skin.look === 'rim drip',
      lamp: skin.look.endsWith(' glow') && !skin.look.endsWith('fire glow'),
      globals: { _BaseColor: [...(coal || cold ? own : flame && !burning ? own.map((c) => c * Math.max(0.06, 1 - gleam.share)) : gleam ? own.map((c) => c * gleam.body) : own), coal ? 0 : 1], _DetailAlbedoMapScale: coal ? 2 : 1, _KitEmbers: [0.25 * Math.max(0, 1 - o.lit), 0, 0, 0], _Smoothness: missing ? kit.missingGloss : skin.smoothness >= 0 ? skin.smoothness : material.smoothness, _BenchLayer: skin.layers, _BenchThrough: lets || [0, 0, 0, 0], _ClearCoatMask: skin.porous ?? 0, _ClearCoatSmoothness: skin.shine ?? 0, _DetailNormalMapScale: 1 + (skin.lets ?? 0), ...(still ? { _BenchStill: [...still.colour.map(linear), still.deep] } : {}), ...(burning ? { _KitGlow: [0, gleam.share / 10, 0, 0] } : {}), _BenchEmission: burning || coal || cold ? [0, 0, 0] : missing ? own.map((c) => c * linear(kit.missingGlow)) : skin.look.endsWith('fire glow') ? own.map((c) => c * 0.8) : skin.look.endsWith(' glow') ? own.map((c) => c * o.lamps * (skin.look === 'lamp glow' ? 1 : 0.07)) : own.map((c) => c * glow) },
    };
  }));
  const flames = kit.scene?.flames?.layers.filter((l) => l.count) ?? [];
  if (flames.length) {
    const kept = fireSheets(), sheet = { dims: 2, width: 2048, height: 2048, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear' };
    for (const name of ['bonfire', 'torch', 'bonfire-motion', 'torch-motion']) seq.texture(`fire-${name}`, { ...sheet, path: join(kept, `${name}.f32`) });
    linkSync(join(folder, 'fireramp.f32'), join(folder, 'fireramp-given.f32'));
    seq.texture('fire-ramp', { ...sheet, width: 256, height: 1, path: join(folder, 'fireramp-given.f32') });
    for (const l of flames) seq.lines.push(`mesh ${l.name} ${l.name}.bin ${l.name}-tris.bin 3,4,4`);
  }
  for (const { sheet, width, height, mips } of kit.cutSheets ?? []) seq.texture(`cutsheet${sheet}`, { dims: 2, width, height, mips, depth: 1, channels: 4, wrap: 'clamp', filter: 'aniso', path: join(folder, `sprays${sheet}.f32`) });
  for (const p of Object.values(paintings)) texture(p.name, p, 'repeat', ['straw', 'people'].includes(p.name) ? 'nearest' : 'linear');
  const stages = { vertices: [], triangles: [] };
  const staged = kit.things.map((thing) => {
    const { pad, figure } = stageOf(thing, o.sunk);
    return (kit.scene ? [] : [[pad, light.pad], [figure, light.figure]].slice(0, o.figure ? 2 : 1)).map(([m, colour]) => {
      const at = stages.vertices.length / 8, first = stages.triangles.length;
      for (const v of m.vertices) stages.vertices.push(v);
      for (const i of m.triangles) stages.triangles.push(i + at);
      return { draw: { mesh: 'stage', first, count: m.triangles.length, cull: true }, base: 'white', globals: { _BaseColor: [...colour.map(linear), 1], _Smoothness: 0.3, _BenchLayer: 1 } };
    });
  });
  if (!o.lamps) skins.forEach((all, i) => (skins[i] = all.filter((s) => !s.lamp)));
  writeFileSync(join(folder, 'stage-vertices.bin'), Buffer.from(new Float32Array(stages.vertices).buffer));
  writeFileSync(join(folder, 'stage-triangles.bin'), Buffer.from(new Uint32Array(stages.triangles).buffer));
  if (kit.scene?.rock) {
    const { lamps, cells } = kit.scene.rock, picture = (name, p) => seq.texture(name, { dims: 2, width: p.width, height: p.height, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'nearest', data: Float32Array.from(p.data) });
    picture('rocklamps', lamps);
    picture('rockcells', cells);
  }
  if (kit.scene?.rock) seq.lines.push('mesh rock rock.bin rock-triangles.bin 3,4,4');
  if (o.dark) {
    const bytes = readFileSync(join(folder, 'vertices.bin')), plain = new Float32Array(bytes.buffer, bytes.byteOffset, bytes.byteLength / 4), wide = new Float32Array(plain.length * 3);
    for (let i = 0; i < plain.length / 8; i++) wide.set(plain.subarray(i * 8, i * 8 + 8), i * 24);
    writeFileSync(join(folder, 'dark-vertices.bin'), Buffer.from(wide.buffer));
  }
  seq.lines.push(o.dark ? 'mesh kit dark-vertices.bin triangles.bin 3,3,2,4,4,4,4' : 'mesh kit vertices.bin triangles.bin', 'mesh stage stage-vertices.bin stage-triangles.bin');

  const wetNow = o.rained || o.rain ? wetAfter(t, o.rained ?? [0, 0]) : null, shone = o.scene ? shineOf(kit.scene, kit.glows, o, light, sun, wetNow) : {};
  if (kit.scene?.wetGround) {
    const bytes = readFileSync(join(folder, 'wetground.bin'));
    seq.texture('wetground', { dims: 2, width: kit.scene.wetGround.size, height: kit.scene.wetGround.size, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(bytes.buffer, bytes.byteOffset, bytes.byteLength / 4) });
  }
  if (o.dark) {
    const holds = ({ at, size }, [x, y, z] = [0, 1, 2].map((i) => kit.scene.eye[i] - at[i])) => y > -0.3 && y < size[1] && Math.abs(x * at[3] + z * size[3]) < size[0] && Math.abs(z * at[3] - x * size[3]) < size[2];
    const home = o.dark === 'ship' ? null : kit.scene.rooms.find((r) => holds(r)) ?? kit.scene.rooms[0];
    const eyeAt = [...kit.scene.eye, o.lamplight], asked = home ? ['room', eyeAt, home.at, home.size, ...home.doors.map((d) => [d[0], d[2], 1, 0, 1.9]), ...home.panes.map((p) => [p[0], p[2], 0.9, p[1] - home.at[1] - 0.4, p[1] - home.at[1] + 0.4])].map(String) : ['ship', String(eyeAt)];
    const box = JSON.parse(run(t.dotnet, [meshesBuilt(t), folder, 'dark', ...asked], t.env)), [width, height, depth] = box.cells;
    for (const name of ['light', 'way']) {
      const bytes = readFileSync(join(folder, `dark-${name}.bin`));
      seq.texture(`dark${name}`, { dims: 3, width, height, depth, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(bytes.buffer, bytes.byteOffset, bytes.byteLength / 4) });
    }
    o.opens ||= box.opens;
    console.log(`kit-bench: at the eye ${(100 * box.sky).toFixed(1)}% of the sky, the eye open ${o.opens} times; the dark laid in ${box.seconds} s, ${width} x ${height} x ${depth} cells, ${(width * height * depth * 12) / 1024 | 0} KB`);
    const over = (k) => 1 / box.size[k];
    o.sets = { _DarkToBox: [over(0), 0, 0, 0, 0, over(1), 0, 0, 0, 0, over(2), 0, ...box.low.map((v, k) => -v * over(k)), 1], _DarkCell: [...box.size.map((v, k) => (0.8 * v) / box.cells[k]), 1], _DarkGroups: Array(128).fill(1), _DarkEye: [0, 0, 0, 0], ...o.sets };
  }
  const byFire = skins.flat().filter((s) => s.fire), fireAt = byFire[0]?.fire;
  skins.forEach((all, i) => (skins[i] = all.filter((s) => !s.fire)));
  const casters = skins.map((all) => all.filter((s) => s.caster));
  skins.forEach((all, i) => (skins[i] = all.filter((s) => !s.caster)));
  const drips = skins.flat().filter((s) => s.drips);
  skins.forEach((all, i) => (skins[i] = all.filter((s) => !s.drips)));
  const trodden = kit.scene?.trodden;
  if (trodden) texture('trodden', { width: trodden.width, height: trodden.height, mips: 1, data: Float32Array.from(readFileSync(join(folder, 'trodden.rgba')), (v) => v / 255) }, 'clamp', 'linear');
  const ground = {
    _BenchGround: [trodden ? 1 : 0, kit.scene?.water ?? 0, kit.scene?.gleams ? 1 : 0, o.asked?.underfoot ? 1 : 0], _TroddenRect: trodden?.rect ?? [0, 0, 1, 1], _TroddenWet: wetNow?.ground ? [...wetNow.ground, trodden ? 1 : 0] : [o.wet, o.wet, o.wet ? 0.35 : 0, trodden ? 1 : 0],
    ...Object.fromEntries(['earth', 'sand', 'stone'].map((n) => [`_Trodden${n[0].toUpperCase()}${n.slice(1)}`, [...(trodden?.[n] ?? [0, 0, 0]).map(linear), 1]])),
  };
  const steady = {
    _AlphaToMaskAvailable: o.fine > 1 ? 1 : 0, _BenchFine: o.fine, _BenchSamples: o.fine > 1 ? 1 : 0, ...calm,
    ...shone, _KitWetOn: 0, _BenchWetSky: 0, ...rainOf(o, kit.scene, light, sun, kit.glows, wetNow), ...ground,
    _BaseMap_ST: [1, 1, 0, 0], _Surface: 0, _PatchOn: 0, _PatchCells: [1, 1, 1, 0], _KitGroundOn: 0, _KitRooms: 0, _KitPanes: 0, _KitIndoorShades: [...kit.indoorShades, 0], ...(kit.scene?.rooms.length ? roomsOf(kit.scene.rooms, o, kit.indoorShades, readFileSync(join(boat, 'Scripts/Kit/Drawn/KitDrawn.cs'), 'utf8'), kit.scene.cut) : {}),
    _BenchSunWay: [...sun, 0], _BenchSunLight: [...light.sunColour.map((c) => linear(c) * light.sunStrength), o.sunIn ? Sun | IndoorLayer : Sun],
    _BenchSkyMean: sky.mean, _BenchSkyRise: sky.rise, _BenchSkyBend: sky.bend, _BenchEmission: [0, 0, 0],
    _BenchOcclusion: [o.occlusion ? 1 : 0, 0.25, 0, 0], _BenchReach: [0.8, 0.4, 0, 0],
    _BenchSkyLit: [o.skies ? 1 : 0, o.skies ? 1 / o.skies[0] : 0, o.skies?.[3] ?? 0, 0], _BenchBounce: o.bounce ?? [0.3, 0.28, 0.27, 0.16], _BenchStill: [0, 0, 0, 0], _BenchStillIn: kit.scene?.water ?? 0, ...o.sets,
  };
  const [skyCount, skyGain = 1, skyReach = 70] = (kit.scene && o.skies) || [0], skies = skyCount ? skiesOf(skyCount, skyGain, light, sun) : [];
  const solid = skies.length ? runsOf(skins[0].filter((s) => !s.wet && !s.lamp).map((s) => s.draw)).map((r) => ({ mesh: 'kit', ...r, cull: false })) : [];
  const skyLit = (vp, name, w, h) => {
    const g = { ...steady, _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h] };
    solid.forEach((draw, k) => seq.step('facing.vert.spv', 'placed', reflects.placed, { globals: { ...g, unity_MatrixVP: vp }, outputs: [`${name}place`, `${name}faced`], depth: `${name}deep`, wipe: k ? [] : [[`${name}place`, [0, 0, 0, 0]], [`${name}faced`, [0, 0, 0, 0]], [`${name}deep`, [0, 0, 0, 0]]], draw }));
    let from = `${name}sumA`, into = `${name}sumB`;
    skies.forEach((s, k) => {
      if (!s.cast) {
        seq.lines.push(`depth skydeep${k} 2048 2048`);
        for (const draw of solid) seq.step('shadow.vert.spv', 'shadow', { ...reflects.shadow, separate_images: [], separate_samplers: [] }, { globals: { ...steady, unity_MatrixVP: s.seen.clip, _ShadowBias: [0, 0, 0, 0] }, depth: `skydeep${k}`, draw });
        s.cast = true;
      }
      seq.step('whole.vert.spv', 'skyadded', reflects.skyadded, { globals: { ...g, _BenchWay: [...s.way, k], _BenchWayLight: [...s.light, Math.max(0.05, s.seen.texel * 1.2)], _BenchWayMap: s.seen.map }, outputs: [into], wipe: k ? [] : [[from, [0, 0, 0, 0]]], images: { _BenchPlaces: `${name}place`, _BenchFaced: `${name}faced`, _BenchSkySum: from, _BenchSkyMap: `skydeep${k}` } });
      [from, into] = [into, from];
    });
    return from;
  };
  const inFrame = (all, frame) => all.filter((s) => (s.frame ?? -1) < 0 || s.frame === frame);
  const shadows = kit.things.map((thing, i) => {
    const across = kit.scene ? SceneShadowSize : ShadowSize;
    const seen = kit.scene ? seenFromSun(sun, thing.lo, thing.hi, across) : seenFromSun(sun, [thing.lo[0] - 1.5, -0.1, thing.lo[2] - 1.5], [thing.hi[0] + 1.5, Math.max(thing.hi[1], 1.8), thing.hi[2] + 1.5], ShadowSize);
    const soft = seen.texel * 2.5, name = `shadow${i}`;
    let made = null;
    const cast = (frame) => {
      if (made === frame) return;
      if (made === null) seq.lines.push(`depth ${name} ${across} ${across}`);
      made = frame;
      [...inFrame(skins[i], frame).filter((s) => !s.uncast), ...casters[i], ...staged[i].slice(kit.scene ? 0 : 1)].forEach((s, k) => seq.step(s.cut ? 'cutshadow.vert.spv' : 'shadow.vert.spv', s.cut ? 'cutshadow' : 'shadow', s.cut ? reflects.cutshadow : { ...reflects.shadow, separate_images: [], separate_samplers: [] }, { images: { _CutSheet: `cutsheet${s.cut?.sheet}` }, globals: { ...steady, _CutAloneFrom: s.cut?.aloneFrom ?? 0, _LightDirection: sun, unity_MatrixVP: seen.clip, _ShadowBias: kit.scene || o.smooth ? [-1.2 * o.bias * seen.texel, -0.75 * o.bias * seen.texel, 0, 0] : [0.1 * soft, -0.3 * soft, 0, 0] }, depth: name, wipe: k ? [] : [[name, [0, 0, 0, 0]]], draw: s.draw }));
    };
    return { name, map: seen.map, cast };
  });
  const fireSides = fireAt ? sidesOf(fireAt, 0.2) : [];
  if (fireAt) {
    Object.assign(steady, { _BenchPlayAt: fireAt, _BenchPlayOf: [29, 29 * linear(0.48), 29 * linear(0.185), 0], _BenchPlayHow: [1, 1, 1, 0], _BenchFireTo: fireSides.flatMap((f) => f.map) });
    fireSides.forEach((side, k) => {
      seq.lines.push(`depth fireside${k} 512 512`);
      [...skins[0].filter((s) => !s.uncast && !s.wet && !s.lamp && !s.cut && !s.globals._BenchEmission?.some((v) => v > 0)), ...byFire].forEach((s, n) => seq.step('shadow.vert.spv', 'shadow', { ...reflects.shadow, separate_images: [], separate_samplers: [] }, { globals: { ...steady, unity_MatrixVP: side.clip, _ShadowBias: [0, 0, 0, 0] }, depth: `fireside${k}`, wipe: n ? [] : [[`fireside${k}`, [0, 0, 0, 0]]], draw: s.draw }));
    });
  }
  const fireRead = Object.fromEntries([0, 1, 2, 3, 4, 5].map((k) => [`_BenchFireSide${k}`, fireAt ? `fireside${k}` : 'white']));
  let roofed = false;
  const roof = () => {
    if (roofed || !wetNow) return;
    roofed = true;
    const thing = kit.things[0], [x, y, z] = steady._KitRainFall, seen = seenFromSun([-x, -y, -z], thing.lo, thing.hi, ShadowSize);
    steady._KitRainRoofFrom = seen.map;
    seq.lines.push(`depth rainroof ${ShadowSize} ${ShadowSize}`);
    for (const s of skins[0].filter((s) => !s.wet)) seq.step('shadow.vert.spv', 'shadow', { ...reflects.shadow, separate_images: [], separate_samplers: [] }, { globals: { ...steady, unity_MatrixVP: seen.clip, _ShadowBias: [0, 0, 0, 0] }, depth: 'rainroof', draw: { ...s.draw, cull: false } });
  };
  const stood = () => {
    seq.lines.push('depth unshaded 16 16');
    const out = `seen`, sizes = new Set();
    for (const { name, thing, view, sun: way } of o.stands) {
      const w = view.width * o.fine, h = view.height * o.fine, deep = `deep${w}x${h}`;
      if (!sizes.has(deep)) seq.lines.push(`depth ${deep} ${w} ${h}`);
      sizes.add(deep);
      seq.target(`${out}-${name}`, w, h);
      const seen = seenFrom(view), globals = { ...steady, _BenchSunWay: [...way, 0], unity_MatrixVP: seen.clip, _BenchFromClip: seen.back, _BenchForward: seen.forward, _WorldSpaceCameraPos: view.eye, _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h], _MainLightWorldToShadow: shadows[thing].map };
      skins[thing].forEach((s, k) => seq.step('kit.vert.spv', 'kit', reflects.kit, {
        globals: { ...globals, ...s.globals }, outputs: [`${out}-${name}`], depth: deep, draw: s.draw, wipe: k ? [] : [[`${out}-${name}`, [0, 0, 0, 0]], [deep, [0, 0, 0, 0]], ['unshaded', [0, 0, 0, 0]]],
        images: { _BaseMap: s.base, _MainLightShadowmapTexture: 'unshaded', _ScreenSpaceOcclusionTexture: 'white', _BenchSkyLight: 'white', ...fireRead, _TroddenMap: 'white' },
      }));
      seq.lines.push(`save ${out}-${name} ${out}-${name}.f32`);
    }
    seq.run(t);
    mkdirSync(o.out, { recursive: true });
    for (const { name } of o.stands) writeFileSync(join(o.out, `${name}.f32`), readFileSync(join(folder, `${out}-${name}.f32`)));
    lap('all', began);
    return { seconds: clock, tone: toneNumbers(readFileSync(join(boat, 'Scripts/Sky/ToneCurve.cs'), 'utf8')) };
  };
  const framed = (thing) => [thing.lo, o.figure ? [thing.hi[0] + 1, Math.max(thing.hi[1], 1.8), thing.hi[2]] : thing.hi];
  const sizes = new Set();
  const rock = (into, depth, view, eye) => {
    const { rise, mean, bend } = sky, haze = (light.low ?? light.behind).map(linear), flat = [mean, rise, bend].map((v) => v.slice(0, 3)), none = [0, 0, 0, 0];
    const harmonics = [[...flat[0].map((v, c) => v - 0.5 * flat[2][c]), 0], [...flat[1], 0], none, none, none, none, none, none, none].flat();
    const compared = (reflects.rock.separate_samplers ?? []).map((s) => `sampler ${s.binding} ${s.name === 'sampler_BenchCompare' ? 'clamp linear compare' : s.name.toLowerCase().includes('point') ? 'clamp nearest' : 'clamp linear'}`), { separate_samplers: _, ...plain } = reflects.rock;
    seq.step('rock.vert.spv', 'rock', plain, {
      globals: { ...steady, ...eye, ...kit.scene.rock.look, _CanopyShade: [0, 1, 0.4, 0.2], _CanopyBurns: [o.lit > 1 ? 1.5 : o.lit, 0.42, 0, kit.scene.rock.lampsPerCell], _CanopyGrid: kit.scene.rock.grid, _BenchHarmonics: harmonics, _BenchShadowTo: [900, 1000, 1 / SceneShadowSize, 0.0004], _BenchToShadow: eye._MainLightWorldToShadow, _Air: [1 / (o.haze?.[0] || 40000), 0, 0, 0], _FarHaze: Array.from({ length: 256 }, () => [...haze, 1]).flat(), unity_FogColor: [...haze, 1], _WorldShape: [0, 0, 1, 0], _RockBand: [0, 1, 0, 0], _RockPlace: [0, 0, 0, 0], _SeaLevel: 0, _SeaUnder: 0 },
      outputs: [into], depth, images: { _BenchShadow: shadows[0].name, _BenchSky: 'white', _CloudShadowTex: 'white', _SkyOpen: 'white', _CanopyCells: 'rockcells', _CanopyLamps: 'rocklamps' }, draw: { mesh: 'rock', first: 0, count: kit.scene.rock.count, cull: true },
    });
    seq.lines.splice(-1, 0, ...compared);
  };
  const scene = (view, i, name, frame = 0, moment = null, again = false) => {
    const [w, h] = [view.width * o.fine, view.height * o.fine], size = `${w}x${h}`;
    if (!sizes.has(size)) {
      sizes.add(size);
      seq.target(`lit${size}`, w, h);
      seq.target(`facing${size}`, w, h);
      seq.target(`open${size}`, w, h, 1);
      seq.target(`smooth${size}`, w, h, 1);
      if (kit.scene) {
        seq.target(`mirror${size}`, w, h);
        seq.target(`bloomed${size}`, w, h);
        if (wetNow) {
          seq.target(`mirrored${size}`, w, h);
          seq.target(`rained${size}`, w, h);
        }
        seq.lines.push(`depth under${size} ${w} ${h}`);
      }
      seq.lines.push(`depth deep${size} ${w} ${h}`);
      if (skies.length)
        for (const name of ['sky', 'pool']) {
          for (const part of ['place', 'faced', 'sumA', 'sumB']) seq.target(`${name}${part}`, w, h);
          seq.lines.push(`depth ${name}deep ${w} ${h}`);
        }
    }
    shadows[i].cast(frame);
    roof();
    const seen = seenFrom(view);
    const eye = { ...steady, ...moment, unity_MatrixVP: seen.clip, _BenchFromClip: seen.back, _BenchForward: seen.forward, _WorldSpaceCameraPos: view.eye, _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h], _MainLightWorldToShadow: shadows[i].map };
    const all = [...inFrame(skins[i], frame), ...staged[i]], deep = `deep${size}`;
    let skyOver = 'white', skyUnder = 'white';
    if (skies.length) {
      const near = [0, 1, 2].map((c) => view.eye[c] + (kit.scene.at[c] - view.eye[c]) * Math.min(0.5, 25 / Math.hypot(...[0, 1, 2].map((d) => kit.scene.at[d] - view.eye[d]))));
      for (const s of skies) s.seen = seenFromSun(s.way, [near[0] - skyReach, near[1] - 30, near[2] - skyReach], [near[0] + skyReach, near[1] + 40, near[2] + skyReach], 2048);
      skyOver = skyLit(seen.clip, 'sky', w, h);
      skyUnder = skyLit(seenInWater(view, kit.scene.water), 'pool', w, h);
    }
    if (o.occlusion && !again) {
      [...all, ...(kit.scene?.rock ? casters[i] : [])].filter((s) => !s.cut).forEach((s, k) => seq.step('facing.vert.spv', 'facing', reflects.facing, { globals: eye, outputs: [`facing${size}`], depth: deep, wipe: k ? [] : [[`facing${size}`, [0, 0, 0, 0]], [deep, [0, 0, 0, 0]]], draw: s.draw }));
      seq.step('whole.vert.spv', 'open', reflects.open, { globals: eye, outputs: [`open${size}`], images: { _BenchFacings: `facing${size}` } });
      seq.step('whole.vert.spv', 'smooth', reflects.smooth, { globals: eye, outputs: [`smooth${size}`], images: { _BenchFacings: `facing${size}`, _BenchOpen: `open${size}` } });
      const urp = { full: 1, half: 0.5 }[process.env.BENCH_OCCLUSION];
      if (urp) {
        const given = (down = 0) => ({ globals: { ...eye, _BenchUrp: [urp, down, 1 / w, 1 / h] } }), small = ['urpa', 'urpb'].map((name) => `${name}${size}`);
        for (const name of small) seq.target(name, Math.ceil(w * urp), Math.ceil(h * urp));
        seq.step('whole.vert.spv', 'urpopen', reflects.urpopen, { ...given(), outputs: [small[0]], images: { _BenchFacings: `facing${size}` } });
        seq.step('whole.vert.spv', 'urpblur', reflects.urpblur, { ...given(0), outputs: [small[1]], images: { _BenchOpen: small[0] } });
        seq.step('whole.vert.spv', 'urpblur', reflects.urpblur, { ...given(1), outputs: [small[0]], images: { _BenchOpen: small[1] } });
        seq.step('whole.vert.spv', 'urplast', reflects.urplast, { ...given(), outputs: [`smooth${size}`], images: { _BenchOpen: small[0] } });
      }
    }
    const behind = [...light.behind.map(linear), 1], water = { _BenchFlip: [1, o.asked?.in ? 1 : 0, o.lamps ? 1 : 0, o.ripple ?? 0], _BenchShallow: o.sea ? [...o.sea.slice(0, 3).map(linear), o.sea[6]] : [0.12, 0.105, 0.075, 1.3], _BenchDeepest: o.sea ? [...o.sea.slice(3, 6).map(linear), 0] : [0.045, 0.065, 0.05, 0] };
    const rainRead = wetNow ? { _KitRainRoof: 'rainroof', _KitWetGround: 'wetground' } : {};
    const kitLook = o.dark ? 'darkkit' : 'kit', lit = (into, depth, things, globals, open, sky = skyOver) => things.forEach((s, k) => seq.step(s.cut ? 'cut.vert.spv' : s.ground ? 'ground.vert.spv' : `${kitLook}.vert.spv`, s.cut ? 'cut' : s.ground ? 'ground' : kitLook, s.cut ? reflects.cut : s.ground ? reflects.ground : reflects[kitLook], {
      globals: { _CutAloneFrom: s.cut?.aloneFrom ?? 0, ...(s.cut ? { _LeafLight: leafLight(sun[1]) } : {}), ...globals, ...s.globals }, outputs: [into], depth, draw: kit.scene && into !== `lit${size}` ? { ...s.draw, cull: false } : s.draw, wipe: k ? [] : [...(kit.scene ? [] : [[into, behind]]), [depth, [0, 0, 0, 0]]],
      images: { ...(o.dark ? { _DarkLight: 'darklight', _DarkWay: 'darkway' } : {}), _CutSheet: `cutsheet${s.cut?.sheet}`, _BaseMap: s.base, _MainLightShadowmapTexture: shadows[i].name, _ScreenSpaceOcclusionTexture: open, _BenchSkyLight: sky, ...fireRead, ...rainRead, _TroddenMap: trodden ? 'trodden' : 'white' },
    }));
    if (!kit.scene) lit(`lit${size}`, deep, all, eye, `smooth${size}`);
    else {
      const dry = all.filter((s) => !s.wet), wet = all.filter((s) => s.wet), sky = (into, flip) => seq.step('whole.vert.spv', 'sky', reflects.sky, { globals: { ...eye, ...water, _BenchFlip: [flip, 0, 0, 0] }, outputs: [into] });
      if (!again) sky(`mirror${size}`, -1);
      if (!again) lit(`mirror${size}`, `under${size}`, dry, { ...eye, unity_MatrixVP: seenInWater(view, kit.scene.water), _BenchOcclusion: [0, 0.25, 0, 0] }, 'white', skyUnder);
      sky(`lit${size}`, 1);
      lit(`lit${size}`, deep, dry, eye, `smooth${size}`);
      if (kit.scene.rock) rock(`lit${size}`, deep, view, eye);
      for (const s of wet) seq.step('facing.vert.spv', 'water', reflects.water, { globals: { ...eye, ...water, ...(s.globals._BenchStill ? { _BenchStill: s.globals._BenchStill } : {}) }, outputs: [`lit${size}`], depth: deep, draw: { ...s.draw, cull: false }, images: { _BenchMirror: `mirror${size}`, _MainLightShadowmapTexture: shadows[i].name } });
      const shone = Object.fromEntries((kit.scene.flames?.soft ? softFire : gameFire).map(([kind, set]) => [kind, set]));
      for (const l of flames) seq.step(l.kind === 'Smoke' ? 'smoke.vert.spv' : 'flame.vert.spv', l.kind === 'Smoke' ? 'smoke' : 'flame', l.kind === 'Smoke' ? reflects.smoke : reflects.flame, {
        globals: { ...eye, _FogLook: [0, 0, 0, 0], _Tint: [1, 1, 1, 1], _EffectTime: kit.scene.flames.t, ...shone[l.kind] }, outputs: [`lit${size}`], depth: deep, over: true, draw: { mesh: l.name, first: 0, count: l.count, cull: false },
        images: { _BenchFacings: `facing${size}`, _MainLightShadowmapTexture: shadows[i].name, _FireRamp: 'fire-ramp', _FireSheet: `fire-${shone[l.kind].sheet ?? 'bonfire'}`, _FireMotion: `fire-${shone[l.kind].sheet ?? 'bonfire'}-motion` },
      });
      if (wetNow) {
        const over = { ...eye, ...water, _ZBufferParams: [0, 0, 0, 0] };
        for (const s of drips) seq.step('facing.vert.spv', 'drip', reflects.drip, { globals: over, outputs: [`lit${size}`], depth: deep, draw: { ...s.draw, cull: false }, images: rainRead });
        seq.step('mirror.vert.spv', 'mirror', reflects.mirror, { globals: over, outputs: [`mirrored${size}`], images: { _BenchLit: `lit${size}`, _BenchFacings: `facing${size}`, ...rainRead } });
        seq.step('whole.vert.spv', 'falling', reflects.falling, { globals: { ...over, _BenchDrops: [...eye._BenchDrops.slice(0, 3), 1 / Math.tan((view.fov * Math.PI) / 360)] }, outputs: [`rained${size}`], images: { _BenchLit: `lit${size}`, _BenchFacings: `facing${size}`, _BenchWetOverlay: `mirrored${size}`, ...rainRead } });
      }
      seq.step('whole.vert.spv', 'bloom', reflects.bloom, { globals: { ...eye, ...water }, outputs: [`bloomed${size}`], images: { _BenchLit: `${wetNow ? 'rained' : 'lit'}${size}`, _BenchFacings: `facing${size}` } });
    }
    seq.target(name, view.width, view.height);
    seq.step(o.dark ? 'darktone.vert.spv' : 'tone.vert.spv', o.dark ? 'darktone' : 'tone', o.dark ? reflects.darktone : reflects.tone, { globals: { ...toneNumbers(readFileSync(join(boat, 'Scripts/Sky/ToneCurve.cs'), 'utf8')), _EyeOpens: o.opens }, outputs: [name], images: { _BlitTexture: kit.scene ? `bloomed${size}` : `lit${size}` } });
    seq.lines.push(`save ${name} ${name}.f32`);
    if (o.behind) seq.lines.push(`save facing${size} stood.f32`);
  };

  if (o.stands) return stood();

  const [width, height] = o.size, fov = o.fov ?? light.fov, views = [];
  const first = kit.things[o.which] ?? kit.things[0], firstAt = kit.things.indexOf(first);
  if (o.moments) {
    const view = { eye: o.eye, at: o.at, fov, width, height, near: 0.1 };
    o.moments.forEach((m, k) => {
      const then = { ...o, ...m }, wet = m.wet;
      scene(view, firstAt, `view-${m.name}`, 0, { ...shineOf(kit.scene, kit.glows, then, light, sun, wet), ...rainOf(then, kit.scene, light, sun, kit.glows, wet), ...m.sets }, k > 0);
      views.push({ name: m.name, view });
    });
  } else for (const name of o.views) {
    const view = name === 'given' ? { eye: o.eye, at: o.at, fov, width, height, near: o.asked?.in ? 0.05 : 0.1 } : stand(name, ...framed(first), { fov, width, height });
    for (let f = 0; f < (o.film?.[0] ?? 1); f++) {
      const title = o.film ? `${name}-${String(f).padStart(4, '0')}` : name;
      const own = o.film && kit.scene?.lamps?.some((l) => l.frame >= 0) ? shineOf({ ...kit.scene, lamps: kit.scene.lamps.filter((l) => !(l.frame >= 0) || l.frame === f) }, kit.glows, o, light, sun, null) : null;
      scene(view, firstAt, `view-${title}`, f, own);
      views.push({ name: title, view });
    }
  }
  let sheet = null;
  if (o.sheet && kit.things.length > 1) {
    const n = kit.things.length, across = Math.ceil(Math.sqrt(n)), down = Math.ceil(n / across), gap = 4;
    const cell = { fov, width: Math.floor((width - gap * (across - 1)) / across), height: Math.floor((height - gap * (down - 1)) / down) };
    const stood = kit.things.map((thing) => stand('corner', ...framed(thing), cell)), away = Math.max(...stood.map((v) => v.away));
    sheet = { across, gap, cell, cells: stood.map((v, i) => {
      const middle = [v.at[0], 0, v.at[2]], tall = Math.max(...kit.things.map((k) => k.hi[1]));
      const view = { ...v, eye: [middle[0] + ((v.eye[0] - middle[0]) * away) / v.away, v.eye[1], middle[2] + ((v.eye[2] - middle[2]) * away) / v.away], at: [middle[0], tall * 0.45, middle[2]] };
      scene(view, i, `cell${i}`);
      return `cell${i}`;
    }) };
  }
  lap('ready', since);
  since = Date.now();
  seq.run(t);
  lap('draw', since);
  since = Date.now();

  mkdirSync(o.out, { recursive: true });
  const stem = join(o.out, `${o.place.replace(/[^a-z0-9]+/gi, '-')}-${o.kind.replace(/[^a-z0-9]+/gi, '-')}`.toLowerCase());
  const pictures = views.map(({ name }) => {
    const file = `${stem}-${name}.png`, rgb = linearToRgb(seq.read(`view-${name}.f32`), width, height);
    if (o.behind) behindIt(rgb, readPng(readFileSync(o.behind)), seq.read('stood.f32'), width, height, o.fine);
    writeFileSync(file, png(width, height, rgb));
    return file;
  });
  if (sheet) {
    const rgb = Buffer.alloc(width * height * 3, 40), { cell } = sheet;
    sheet.cells.forEach((name, i) => {
      const ox = (i % sheet.across) * (cell.width + sheet.gap), oy = Math.floor(i / sheet.across) * (cell.height + sheet.gap);
      const drawn = linearToRgb(seq.read(`${name}.f32`), cell.width, cell.height);
      for (let y = 0; y < cell.height; y++) drawn.copy(rgb, ((oy + y) * width + ox) * 3, y * cell.width * 3, (y + 1) * cell.width * 3);
      number(rgb, width, ox + 10, oy + 10, i + 1, 4);
    });
    writeFileSync(`${stem}-sheet.png`, png(width, height, rgb));
    pictures.push(`${stem}-sheet.png`);
  }
  lap('write', since);
  clock.all = (Date.now() - began) / 1000;
  const report = { place: o.place, kind: o.kind, pictures, seconds: clock, light, views, unset: [...seq.unset].sort(),
    things: kit.things.map((thing) => ({ what: thing.what, plot: [thing.frontage, thing.depth], built: thing.hi.map((v, i) => Number((v - thing.lo[i]).toFixed(2))), door: thing.door, triangles: thing.triangles, looks: thing.skins.map((s) => s.look) })) };
  writeFileSync(`${stem}.json`, JSON.stringify(report, null, 1) + '\n');
  return report;
}

export const hours = { dawn: 7.3, noon: 12, dusk: 19 };
export const poses = ['stand', 'walk', 'carry', 'sit', 'floor', 'squat', 'work', 'reach', 'wave', 'play', 'pole', 'give', 'child', 'run', 'swing', 'swim', 'mend', 'sack', 'splash'];

const usage = `usage, from the repository's root:
  node tools/kit-bench/bench.mjs draw <city | village:<key>> "<type>" <folder>
       [--furniture] [--count 4] [--variants a,b,c] [--seed 13] [--which 1] [--sunk metres]
       [--views street,right,back,left,corner] [--no-sheet] [--no-figure] [--no-occlusion] [--size 1280x720] [--fov 40] [--smooth (grown skins: more shadow bias)]
       [--eye x,y,z --at x,y,z] [--sun high,from] [--sun-strength 1.6] [--sun-colour r,g,b] [--sky r,g,b] [--side r,g,b]
       [--ground r,g,b] [--behind r,g,b] [--set _Name=a,b,c] [--keep]
  node tools/kit-bench/bench.mjs scene <place's key> <name> <folder> --eye x,up,z --at x,up,z [--reach 400 (metres)] [--whole 75 (metres drawn whole)] [--plain 520 (metres drawn plain, far shapes past that)] [--fine 1 (a draft)] [--bias 1 (the shadow's, more for thin cloth)]
       (a whole place on its ground: x, z the ground's metres, up from the ground, the water or a boardwalk)
       (the new village as it rises: the key new-village:<seed>:<days since the landing>[:<crew>], an eye 14 m up or more taken as looking from above)
       [--figure x,z[,up[,turn[,pose]]] ...] [--hour dawn|noon|dusk|18.6 (the place's own people at that hour of the clock)] [--film frames,a second,from (them moving, so many pictures from so many seconds after the hour)]
       [--high r,g,b --low r,g,b --glow r,g,b (the sky overhead, at its edge, round the sun)] [--clouds share,size,x,z] [--stars much,moon] [--haze metres[,from]] [--mist high,metres (lying low)]
       [--lit 1 (its lamps' light, and what glows)] [--lamps brightness (the flames themselves, with a bloom)] [--shade 0.22 (the least of the sky under a cap)]
       [--in "a building's name" (eye, at and figures in its own frame: x along its front, up from its floor, z back; several, joined by +, stand side by side cut open)] [--cut metres (nothing higher over each floor)]
       [--indoors fire,lamp,windows,small (how bright each burns in a room: by day 0.9,0,1,0.7; at night 2.4,3.6,0,1)] [--sun-in (the sun on indoor faces, which the game keeps off them)] [--rock degrees (what floats)] [--afar (what the place says lies past its own sea)] [--time seconds (the place at that moment of its own clock, where it moves by itself)] [--hovers (the eye does not ride what moves)] [--thin (the town as it is laid light for play)] [--smoke 1 (how thick its hearths smoke, 0 for none)] [--wind x,z (which way and how hard the smoke is drawn)]
       [--skies 48[,gain[,metres[,share]]] (the sky's light by that many shadows: a court, a lane, a doorway as dark as they are; the share of it given to rooms, 0 without, for a white hall; the game has none of it)] [--bounce r,g,b,share (what the ground throws back, and its share where no sky is seen)]
       [--rain now[,x,z] (0 to 1 falling at this moment, and the wind that slants it in m/s)] [--rained seconds,rain[,dry seconds[,sun,wind]] (what it has rained before: WetWeather says how wet all is)] [--clock seconds (the drops' moment)] [--lamp-air 0.05 (soft balls of light round the lamps)] [--wet-lamps 1 (how strong the lamps shine in what is wet)]
       [--storm since[,lasts] (the home village so many seconds from a storm's first gust, before it as -300, and how long it blows)]
       [--weather shower,20 | fog | dry (the home village's people living that weather, -village-weather: so many seconds since it rains in earnest, before it as shower,-15; its mats and washing as they then are)]
       [--trodden (the ground as -trodden-ground draws it: Paths/Shaders/TroddenGround.hlsl over the painting, and what lies loose)] [--underfoot (what lies on the ground near the eye: Look/Shaders/Underfoot.hlsl)]
       [--rope 4-she-slips (hold the rope at that moment, its people, ropes and one's own hands, from its own eye: RopePictured.cs; --eye and --at are then only there to be given)]
       [--brought rack:156.8/4.04/93.1/180:3+hands:156.5/4.04/91.7/0:fish,fish (what a crew brought to a far town, each thing at x/up/z/turn, and a player's own hands with a thing in each: core/Islands/FarTowns/BroughtPictured.cs)]
       [--trade asked+sold (a board and a stall in use: asked, paid, sold, gull, joined by +)]
       [--wet 0.8 (after rain, the older look: the whole ground alike)] [--snow 0.8 (falling, and lying where the sun, set overhead, falls)] [--ripple 1 (small waves on water laid flat)] [--sea r,g,b,r,g,b,metres (shallow, deep, how far down it clears)] [--size] [--fov] [--sun] and the rest of the light
       [--beasts 1 (the home village's animals by the hour, with its people; or words joined by +: sail, known, rain<hour>, wind<hour>, fish:u:v, hold, pet<hands>, alone)]
  node tools/kit-bench/bench.mjs beside <ours.png> <kept picture> <out.png> [--part left,top,right,bottom] [--kept-part left,top,right,bottom]
       (the parts as shares of each picture, 0 to 1)`;

export function sceneOptions(args) {
  const figures = [], asked = {}, rest = [...args];
  const taken = (name) => {
    const i = rest.indexOf(`--${name}`);
    return i < 0 ? undefined : String(rest.splice(i, 2)[1]);
  };
  const numbers = (name, usual, ...counts) => {
    const said = taken(name), v = said?.split(',').map(Number);
    if (v && (!counts.includes(v.length) || v.some((n) => !Number.isFinite(n)))) throw new Error(`--${name} needs ${counts.join(' or ')} numbers\n${usage}`);
    return v ?? usual;
  };
  for (let f = taken('figure'); f; f = taken('figure')) {
    const [x, z, up = 0, turn = 0, pose = 'stand'] = f.split(',');
    if ([x, z, up, turn].some((n) => !Number.isFinite(n === '' ? NaN : Number(n))) || !poses.includes(pose)) throw new Error(`a figure is x,z[,up[,turn[,pose]]], the pose one of ${poses.join(' ')}: not ${f}\n${usage}`);
    figures.push(f);
  }
  const [reach] = numbers('reach', [400], 1), [lamps] = numbers('lamps', [0], 1), [wet] = numbers('wet', [0], 1), [whole] = numbers('whole', [75], 1), [plain] = numbers('plain', [520], 1);
  const haze = numbers('haze', null, 1, 2), mist = numbers('mist', null, 2), sea = numbers('sea', null, 7), clouds = numbers('clouds', null, 4), stars = numbers('stars', null, 2), film = numbers('film', null, 3), said = taken('hour'), hour = hours[said] ?? Number(said);
  if (said !== undefined && !(hour >= 0 && hour <= 24)) throw new Error(`--hour is one of ${Object.keys(hours).join(', ')}, or an hour of the clock such as 18.6\n${usage}`);
  if (film && !(Number.isInteger(film[0]) && film[0] > 0 && film[1] > 0)) throw new Error(`--film is how many frames, how many a second and from which second\n${usage}`);
  if (!(reach > 0) || !(whole >= 0) || !(plain >= 0) || !(lamps >= 0) || !(wet >= 0) || rest.length < 3) throw new Error(usage);
  if (film && said === undefined) throw new Error('--film needs an --hour to start from');
  if (said !== undefined) asked.hour = hour;
  if (film) asked.film = film.join(',');
  const rain = numbers('rain', null, 1, 3), rained = numbers('rained', null, 2, 3, 5), [clock] = numbers('clock', [3.3], 1), [lampAir] = numbers('lamp-air', [0], 1), [wetLamps] = numbers('wet-lamps', [1], 1);
  if (rain || rained) asked.rain = [rain?.[0] ? 1 : 0, rain?.[1] ?? 0, rain?.[2] ?? 0].join(',');
  const within = taken('in'), cut = numbers('cut', null, 1), rock = numbers('rock', null, 1), indoors = numbers('indoors', [0.9, 0, 1, 0.7], 4), smoke = numbers('smoke', [1], 1), wind = numbers('wind', [1, 0.25], 2), [ripple] = numbers('ripple', [0], 1), [snow] = numbers('snow', [0], 1), time = numbers('time', null, 1), skies = numbers('skies', null, 1, 2, 3, 4), bounce = numbers('bounce', null, 4), sunIn = rest.indexOf('--sun-in');
  if (sunIn >= 0) rest.splice(sunIn, 1);
  const sprays = rest.indexOf('--cut-leaves');
  if (sprays >= 0) asked['cut-leaves'] = rest.splice(sprays, 1).length;
  const flames = taken('flames');
  if (flames !== undefined && !/^(soft|game),[\d.]+$/.test(flames)) throw new Error(`--flames is soft,<seconds> or game,<seconds>\n${usage}`);
  if (flames) asked.flames = flames;
  const at = rest.indexOf('--behind'), behind = at >= 0 && !/^[-\d.,]+$/.test(rest[at + 1]) ? taken('behind') : undefined, trade = taken('trade');
  if (trade) asked.trade = trade;
  const brought = taken('brought');
  if (brought) asked.brought = brought;
  const rope = taken('rope');
  if (rope) asked.rope = rope;
  const storm = numbers('storm', null, 1, 2);
  if (storm) asked.storm = storm.join(',');
  const weather = taken('weather');
  if (weather !== undefined && (!/^(shower,-?[\d.]+|fog|dry)$/.test(weather) || said === undefined)) throw new Error(`--weather is shower,<seconds since it rains in earnest>, fog or dry, with an --hour\n${usage}`);
  if (weather) asked.weather = weather;
  const beasts = taken('beasts');
  if (beasts) asked.beasts = beasts;
  if (within) asked.in = within;
  if (cut) asked.cut = cut[0];
  if (rock) asked.rock = rock[0];
  if (time) asked.time = time[0];
  const dark = taken('dark'), [opens] = numbers('opens', [0], 1), [lamplight] = numbers('lamplight', [0], 1);
  const hovers = rest.indexOf('--hovers');
  if (hovers >= 0) asked.hovers = rest.splice(hovers, 1).length;
  const afar = rest.indexOf('--afar');
  if (afar >= 0) asked.afar = rest.splice(afar, 1).length;
  const underfoot = rest.indexOf('--underfoot');
  if (underfoot >= 0) asked.underfoot = rest.splice(underfoot, 1).length;
  const trodden = rest.indexOf('--trodden');
  if (trodden >= 0) asked.trodden = rest.splice(trodden, 1).length;
  const shade = rest.indexOf('--shade-light');
  if (shade >= 0) asked.shade = rest.splice(shade, 1).length;
  const thin = rest.indexOf('--thin');
  if (thin >= 0) asked.thin = rest.splice(thin, 1).length;
  if (thin >= 0 && (within || time)) throw new Error(`--thin is a whole town at rest, seen from outside its rooms: not with --in or --time\n${usage}`);
  asked.whole = whole;
  asked.plain = plain;
  const o = options(rest);
  if (!o.eye) throw new Error('a scene needs --eye x,up,z and --at x,up,z (up from the ground or the water)');
  return { ...o, dark, opens, lamplight, scene: true, figures, asked, film, reach, haze, lamps, wet, sea, mist, clouds, stars, indoors, sunIn: sunIn >= 0, smoke: smoke[0], wind, ripple, snow, skies, bounce, rain, rained, clock, lampAir, wetLamps, behind };
}

export function options(args) {
  const rest = [...args], flag = (name) => {
    const i = rest.indexOf(`--${name}`);
    return i >= 0 && rest.splice(i, 1).length > 0;
  };
  const value = (name) => {
    const i = rest.indexOf(`--${name}`);
    if (i < 0) return undefined;
    if (i + 1 >= rest.length) throw new Error(`--${name} needs a value`);
    return rest.splice(i, 2)[1];
  };
  const numbers = (name, count) => {
    const v = value(name)?.split(',').map(Number);
    if (v && (v.length !== count || v.some((n) => !Number.isFinite(n)))) throw new Error(`--${name} needs ${count} number${count > 1 ? 's, with commas' : ''}`);
    return v;
  };
  const light = {};
  const sun = numbers('sun', 2);
  if (sun) [light.sunHigh, light.sunFrom] = sun;
  for (const [name, key] of [['sun-colour', 'sunColour'], ['sky', 'sky'], ['side', 'side'], ['ground', 'ground'], ['behind', 'behind'], ['high', 'high'], ['low', 'low'], ['glow', 'glow']]) {
    const v = numbers(name, 3);
    if (v) light[key] = v;
  }
  const strength = numbers('sun-strength', 1);
  if (strength) [light.sunStrength] = strength;
  const eye = numbers('eye', 3), at = numbers('at', 3);
  if (!eye !== !at) throw new Error('--eye and --at go together');
  const lit = numbers('lit', 1)?.[0] ?? 0, shade = numbers('shade', 1)?.[0] ?? 0.22, fine = numbers('fine', 1)?.[0] ?? 2, bias = numbers('bias', 1)?.[0] ?? 1;
  const sets = {};
  for (let s = value('set'); s; s = value('set')) sets[s.split('=')[0]] = s.split('=')[1].split(',').map(Number);
  const o = {
    furniture: flag('furniture'), sheet: !flag('no-sheet'), figure: !flag('no-figure'), occlusion: !flag('no-occlusion'), keep: flag('keep'),
    count: numbers('count', 1)?.[0] ?? 4, variants: value('variants'), seed: numbers('seed', 1)?.[0] ?? 13, sunk: numbers('sunk', 1)?.[0] ?? 0, which: (numbers('which', 1)?.[0] ?? 1) - 1,
    views: value('views')?.split(',') ?? (eye ? ['given'] : [...sides, 'corner']), size: value('size')?.split('x').map(Number) ?? [1280, 720], fov: numbers('fov', 1)?.[0], eye, at, light, sets, lit, shade, fine, bias, lamps: 0, indoors: [0.9, 0, 1, 0.7], wet: 0, smooth: flag('smooth'),
  };
  if (o.size.length !== 2 || o.size.some((n) => !(n > 0))) throw new Error('--size is <width>x<height>');
  const unknown = rest.find((r) => r.startsWith('--'));
  if (unknown || rest.length !== 3) throw new Error(unknown ? `no option ${unknown}\n${usage}` : usage);
  [o.place, o.kind, o.out] = rest;
  o.out = resolve(o.out);
  return o;
}

export function beside(args) {
  const [ours, kept, out] = args;
  if (!ours || !kept || !out) throw new Error(usage);
  const part = (name) => {
    const i = args.indexOf(`--${name}`);
    const v = i < 0 ? [0, 0, 1, 1] : (args[i + 1] ?? '').split(',').map(Number);
    if (v.length !== 4 || v.some((n) => !(n >= 0 && n <= 1)) || v[0] >= v[2] || v[1] >= v[3]) throw new Error(`--${name} needs four shares from 0 to 1: left,top,right,bottom`);
    return v;
  };
  mkdirSync(dirname(resolve(out)), { recursive: true });
  return JSON.parse(run('python3', [join(here, 'beside.py'), ours, kept, out, JSON.stringify(part('part')), JSON.stringify(part('kept-part'))], process.env));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, ...args] = process.argv.slice(2);
  try {
    if (what === 'beside') {
      const r = beside(args);
      console.log(`kit-bench: ${r.picture}: the kept picture, ours, and ours half laid over it`);
      process.exit(0);
    }
    if (what !== 'draw' && what !== 'scene') throw new Error(usage);
    const r = draw(what === 'scene' ? sceneOptions(args) : options(args)), s = r.seconds;
    r.things.forEach((v, i) => console.log(`kit-bench: ${i + 1}: ${v.what}; built ${v.built[0]} by ${v.built[2]} m, ${v.built[1]} m high; door ${v.door || 'none said'}; ${v.triangles} triangles`));
    for (const p of r.pictures) console.log(`kit-bench: ${p}`);
    console.log(`kit-bench: ${r.pictures.length} pictures in ${s.all.toFixed(1)} s, ${(s.all / r.pictures.length).toFixed(1)} s each (shaders ${s.compile.toFixed(1)}, recipe ${s.meshes.toFixed(1)}, made ready ${s.ready.toFixed(1)}, drawn ${s.draw.toFixed(1)}, written ${s.write.toFixed(1)})`);
  } catch (e) {
    console.error(`kit-bench: ${e.message}`);
    process.exit(1);
  }
}
