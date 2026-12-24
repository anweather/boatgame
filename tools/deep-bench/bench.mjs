// The city under the sea pictured without Unity: what the game would hand the card at each of the deep's eyes (core/Islands deep-bench), drawn by the deep's own shaders as they stand (City/Game/Shaders/Deep*) in the sky's own light, on the sky bench's software driver. Usage: node tools/deep-bench/bench.mjs <the-deep.town> <folder> [--eyes 2,34,9] [--size 1280x720] [--hour 12] [--time 12] [--fine 1] [--set _Name=a,b] [--shade 50] [--detail 0]
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';
import { Sequence, run, tools } from '../sky-bench/bench.mjs';
import { linearToRgb, passProgram, png, toneNumbers } from '../sky-bench/lib.mjs';
import { basis, seenFrom, seenFromSun } from '../kit-bench/lib.mjs';
import { harmonicsOf, shadowBox } from '../ashore-bench/lib.mjs';
import { skyOf } from '../ashore-bench/bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), scripts = join(root, 'unity/Assets/Boat/Scripts'), build = join(here, 'build'), own = join(scripts, 'City/Game/Shaders');
const ShadowSize = 4096, FaceSize = 1280, Near = 0.08, Small = join(build, 'small0.f32');
const newest = (folder) => readdirSync(folder, { withFileTypes: true }).reduce((most, f) => Math.max(most, f.isDirectory() ? newest(join(folder, f.name)) : statSync(join(folder, f.name)).mtimeMs), 0);
const passes = [
  ['rock', 'City/Game/Shaders/DeepRock.shader', 0, ['_MAIN_LIGHT_SHADOWS']], ['house', 'City/Game/Shaders/DeepHouse.shader', 0, ['_MAIN_LIGHT_SHADOWS']], ['cloth', 'City/Game/Shaders/DeepHouse.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ALPHATEST_ON']],
  ['growth', 'City/Game/Shaders/DeepGrowth.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'BENCH_MANY']], ['growthshade', 'City/Game/Shaders/DeepGrowth.shader', 1, ['BENCH_MANY']],
  ['folk', 'City/Game/Shaders/DeepFolk.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'BENCH_MANY', 'BENCH_FOLK']], ['folkbeats', 'City/Game/Shaders/DeepFolk.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'BENCH_MANY', 'BENCH_FOLK', '_DEEP_BEATS']], ['folkshade', 'City/Game/Shaders/DeepFolk.shader', 1, ['BENCH_MANY', 'BENCH_FOLK']],
  ['bell', 'City/Game/Shaders/DeepBellWater.shader', 0, []], ['veil', 'City/Game/Shaders/DeepVeil.shader', 0, ['_MAIN_LIGHT_SHADOWS']], ['halo', 'City/Game/Shaders/DeepVeil.shader', 1, []], ['tone', 'Sky/Shaders/ToneCurve.shader', 0, []],
];

function compiled(t) {
  const out = join(build, 'spv'), stamp = join(out, 'reflects.json'), since = Math.max(...['City/Game', 'Sea', 'Land', 'Air', 'World', 'Sky'].map((m) => newest(join(scripts, m, 'Shaders'))), newest(join(here, 'include')), statSync(join(here, 'around.hlsl')).mtimeMs, statSync(fileURLToPath(import.meta.url)).mtimeMs);
  if (existsSync(stamp) && statSync(stamp).mtimeMs > since) return JSON.parse(readFileSync(stamp, 'utf8'));
  mkdirSync(out, { recursive: true });
  const reflects = {}, dxc = (src, stage, entry, name, include) => {
    run(t.dxc, ['-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-fvk-auto-shift-bindings', '-HV', '2018', '-T', `${stage}_6_0`, '-E', entry, ...include.flatMap((i) => ['-I', i]), src, '-Fo', join(out, name)], t.env);
    return JSON.parse(run(t.cross, [join(out, name), '--reflect'], t.env));
  };
  for (const [name, file, index, words] of passes) {
    const src = join(out, `${name}.hlsl`), p = passProgram(readFileSync(join(scripts, file), 'utf8'), index), include = [name === 'tone' ? join(here, '../sky-bench/include') : join(here, 'include'), dirname(join(scripts, file)), join(here, '../sky-bench/include')];
    let text = p.text;
    if (name.startsWith('growth')) text = text.replace(/(\w+) Vert\(Attributes input\)/, '$1 Vert(Attributes input, uint benchId : SV_InstanceID)').replace(/UNITY_SETUP_INSTANCE_ID\(input\);/, 'benchOne = benchId;').replace(/(half4 tint : COLOR;\s*)UNITY_VERTEX_INPUT_INSTANCE_ID/, '$1');
    if (name.startsWith('folk')) text = text.replace(/(\w+) Vert\(FolkCorner input\)/, '$1 Vert(FolkCorner input, uint benchId : SV_InstanceID)').replace(/UNITY_SETUP_INSTANCE_ID\(input\);/, 'benchOne = benchId;');
    if (name === 'halo') text = text.replace('_DeepGain.rgb, 0.0)', '_DeepGain.rgb, 1.0)');
    if (name === 'veil') text = text.replace('Varyings Vert(float3 positionOS : POSITION)', 'float4 _BenchForward, _BenchRight, _BenchUp;\nVaryings Vert(uint corner : SV_VertexID)').replace('o.world = TransformObjectToWorld(positionOS);', 'float2 on = float2((corner << 1) & 2, corner & 2) * 2.0 - 1.0; o.world = _WorldSpaceCameraPos + _BenchForward.xyz + _BenchRight.xyz * on.x - _BenchUp.xyz * on.y;').replace('o.positionCS = TransformWorldToHClip(WorldBent(o.world));', 'o.positionCS = float4(on, 0.0, 1.0);');
    writeFileSync(src, words.map((w) => `#define ${w}\n`).join('') + text);
    reflects[name] = { vert: dxc(src, 'vs', p.vertex, `${name}.vert.spv`, include), frag: dxc(src, 'ps', p.fragment, `${name}.frag.spv`, include) };
  }
  for (const [name, vert, frag] of [['shade', 'ShadeVert', 'ShadeFrag'], ['plain', 'PlainVert', 'PlainFrag']]) reflects[name] = { vert: dxc(join(here, 'around.hlsl'), 'vs', vert, `${name}.vert.spv`, [join(here, 'include')]), frag: dxc(join(here, 'around.hlsl'), 'ps', frag, `${name}.frag.spv`, [join(here, 'include')]) };
  writeFileSync(stamp, JSON.stringify(reflects));
  return reflects;
}

class Pictures extends Sequence {
  constructor(folder) {
    super(folder, join(build, 'spv'));
    this.known = new Set();
  }

  step(name, reflects, { globals, images = {}, places, outputs = [], depth, wipe = [], draw, over, mix }) {
    const r = reflects[name], textures = new Map(), samplers = new Map(), lists = new Map();
    for (const stage of [r.vert, r.frag]) {
      for (const i of stage.separate_images ?? []) textures.set(i.binding, i);
      for (const s of stage.separate_samplers ?? []) samplers.set(s.binding, s);
      for (const s of stage.ssbos ?? []) lists.set(s.binding, s);
    }
    const holds = r.frag.ubos?.length ? r.frag : r.vert;
    this.pass(name, { ...holds, separate_images: [] }, { vert: `${name}.vert.spv`, globals, outputs: outputs.length ? outputs : ['-'], images: {} });
    for (const [at, i] of textures) this.lines.push(`image ${at} ${images[i.name] ?? (i.type === 'texture3D' ? 'black3d' : 'black')}`);
    for (const [at, s] of samplers) this.lines.push(`sampler ${at} ${s.name === 'sampler_BenchCompare' ? 'clamp linear compare' : s.name.includes('Small') ? 'repeat linear' : s.name.toLowerCase().includes('point') ? 'clamp nearest' : 'clamp linear'}`);
    for (const at of lists.keys()) this.lines.push(`buffer ${at} ${places}`);
    if (depth) this.lines.push(`into ${depth}`);
    if (over) this.lines.push('over');
    if (mix) this.lines.push('mix');
    for (const [target, colour] of wipe) this.lines.push(`wipe ${target} ${colour.join(' ')}`);
    if (draw) this.lines.push(`draw ${draw.mesh} 0 ${draw.count} 0 ${draw.instances ?? 1}`);
  }
}

function waves() {
  const b = gunzipSync(readFileSync(join(here, 'waves.gz'))), d = new Int16Array(b.buffer, b.byteOffset, b.length / 2), n = d.length / 4, all = new Float32Array(d.length);
  for (let c = 0; c < 4; c++) for (let i = 0, was = 0; i < n; i++) all[i * 4 + c] = (was = ((was + d[c * n + i]) << 16) >> 16) / 2048;
  return all;
}

function harmonics(sky) {
  const bytes = readFileSync(sky.file), px = new Float32Array(bytes.buffer, bytes.byteOffset, bytes.length / 4), at = (t) => Math.min(FaceSize - 1, Math.max(0, Math.floor((t * 0.5 + 0.5) * FaceSize)));
  return harmonicsOf(([x, y, z]) => {
    const [ax, az] = [Math.abs(x), Math.abs(z)], [face, u, v] = y > Math.max(ax, az) ? [4, x / y, -z / y] : az >= ax ? [z > 0 ? 0 : 2, x / z, y / az] : [x > 0 ? 1 : 3, -z / x, y / ax], i = (at(-v) * FaceSize * 5 + face * FaceSize + at(u)) * 4;
    return [px[i], px[i + 1], px[i + 2]];
  }, { shade: sky.landShade, kept: (sky.landKept.length ? sky.landKept[0] : sky.landKept) > 0.5 });
}

const args = process.argv.slice(2), taken = (n, or) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : or), sets = {};
for (let s = taken('set'); s; s = taken('set')) sets[s.split('=')[0]] = s.split('=')[1].split(',').map(Number);
const low = taken('detail', '1') === '0', eyes = taken('eyes'), size = taken('size', '1280x720').split('x').map(Number), hour = taken('hour', '12'), time = Number(taken('time', 12)), fine = Number(taken('fine', 1)), reach = Number(taken('shade', 50)), weather = taken('weather', 'humidity=0.45'), [town, out] = args;
const folder = join(build, `run-${process.pid}`), t = tools(), began = Date.now();
mkdirSync(out, { recursive: true });
mkdirSync(build, { recursive: true });
if (!existsSync(Small)) writeFileSync(Small, waves());
try {
  run(t.dotnet, [join(root, 'core/Islands/bin/Release/net8.0/islands.dll'), 'deep-bench', resolve(town), folder, eyes ?? '', hour, ...(low ? ['low'] : [])], t.env);
  const reflects = compiled(t), sky = skyOf(t, { seed: 1, hour, weather, looks: '' }), scene = JSON.parse(readFileSync(join(folder, 'scene.json'), 'utf8')), sh = harmonics(sky), numbers = JSON.parse(run(t.dotnet, [join(root, 'core/Islands/bin/Release/net8.0/islands.dll'), 'deep-lights', resolve(town), hour, JSON.stringify(sh.map((c) => c.slice(0, 3)).flat()), sky.landSun.join(','), eyes ?? '', sky.sun.join(','), join(folder, 'sunreach.f32')], t.env).split('\n').find((l) => l.startsWith('[')));
  const seq = new Pictures(folder), [w, h] = size.map((v) => v * fine), texture = (name, width, height, filter, more) => seq.texture(name, { dims: 2, width, height, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter, ...more });
  texture('black', 1, 1, 'nearest', { data: new Float32Array(4) });
  seq.texture('black3d', { dims: 3, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'nearest', data: new Float32Array(4) });
  seq.texture('deepair', { dims: 3, width: scene.airs[0], height: scene.airs[1], depth: scene.airs[2], mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', path: join(folder, 'air.f32') });
  texture('reach', 600, 368, 'linear', { path: join(folder, 'sunreach.f32') });
  const wide = 256;
  texture('small0', wide, wide, 'linear', { wrap: 'repeat', mips: 9, path: Small });
  for (const s of scene.shapes) seq.lines.push(`mesh ${s} ${s}.bin ${s}-tris.bin 3,3,4`);
  seq.lines.push('mesh lamps lamps.bin lamps-tris.bin 3,4,2');
  scene.bells.forEach((_, i) => seq.lines.push(`mesh bell${i} disc.bin disc${i}-tris.bin 3,2`));
  if (scene.looks) texture('folklooks', ...scene.looks, 'nearest', { path: join(folder, 'looks.f32') });
  for (const b of scene.folks ?? []) {
    texture(`acts-${b.name}`, b.wide, b.rows, 'nearest', { path: join(folder, `${b.name}-bones.f32`) });
    for (const k of b.levels) seq.lines.push(`mesh ${b.name}-${k} ${b.name}-${k}.bin ${b.name}-${k}-tris.bin 4,4,4,4,4,4`);
  }
  seq.target('lit', w, h);
  seq.lines.push(`depth deep ${w} ${h}`, `depth shadow ${ShadowSize} ${ShadowSize}`);
  const tone = toneNumbers(readFileSync(join(scripts, 'Sky/ToneCurve.cs'), 'utf8')), images = { _SeaSmall0: 'small0', _DeepAir: 'deepair', _DeepReach: 'reach', _BenchShadow: 'shadow', _CameraDepthTexture: 'deep' };
  const down = Math.sqrt(1 - (sky.sun[0] ** 2 + sky.sun[2] ** 2) / 1.333 ** 2);
  for (const [n, e] of scene.eyes.entries()) {
    const view = { eye: e.eye, at: e.at, fov: 74, width: w, height: h, near: Near }, seen = seenFrom(view), { forward, right, up } = basis(e.eye, e.at), [lo, hi] = shadowBox(e.eye, forward, reach), sun = seenFromSun(sky.sun, lo, hi, ShadowSize), tall = Math.tan((74 * Math.PI) / 360), across = (tall * w) / h, l = numbers[n];
    const globals = {
      _Air: [1 / 40000, 0, 0, 0], _WorldShape: [0, 0, 0, 0], unity_FogColor: sky.fog, _SeaLevel: 0, _SeaUnder: 1, _BenchSunWay: [...sky.sun, 0], _BenchSunLight: [...sky.landSun, 1], _BenchHarmonics: sh.flat(), unity_MatrixVP: seen.clip, _WorldSpaceCameraPos: e.eye, _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h],
      _BenchToShadow: sun.map, _BenchShadowTo: [reach * 0.84, reach, 1 / ShadowSize, (1.5 * sun.texel) / (hi[0] - lo[0])], _Time: [time / 20, time, time * 2, time * 3], _EffectTime: time, _UnderClear: [1, -e.eye[1], 1, 0], _UnderBed: [100, 0, 0, 0], _DeepGain: l.gain, _DeepFed: l.fed, _DeepPlace: [0, 0, 0, -1], _DeepAirLo: [...scene.airLo, 0], _DeepAirSize: [...scene.airSize, 0],
      _DeepAirPocket: [0, e.bell, 0, e.dry ? 1 : 0], _DeepSteps: low ? 10 : 14, _DeepReachWay: [-sky.sun[0] / 1.333 / down, -sky.sun[2] / 1.333 / down, 0, 0], _DeepReachLies: [-158, -92, 1 / 300, 1 / 184], _ZBufferParams: [Near, 0, 0, 0], _BenchForward: [...forward, 0], _BenchRight: [...right.map((v) => v * across), 0], _BenchUp: [...up.map((v) => v * tall), 0], _RockBand: [0, 1, 0, 0], unity_MatrixV: [0, 1, 2].flatMap((c) => [right[c], up[c], -forward[c], 0]).concat([0, 0, 0, 1]), ...sets,
    };
    const cast = { ...globals, unity_MatrixVP: sun.clip, _LightDirection: sky.sun };
    seq.lines.push(`mesh ${e.id}rock ${e.id}-rock.bin ${e.id}-rock-tris.bin 3,4,4,4,4`, `mesh ${e.id}house ${e.id}-house.bin ${e.id}-house-tris.bin 3,3,4,4,4`, `mesh ${e.id}cloth ${e.id}-cloth.bin ${e.id}-cloth-tris.bin 3,3,4,4,4`, `mesh ${e.id}shade ${e.id}-shade.bin ${e.id}-shade-tris.bin 3`);
    for (const x of e.lots) seq.lines.push(`places ${e.id}-${x.shape} ${e.id}-${x.shape}.places`);
    seq.step('shade', reflects, { globals: cast, depth: 'shadow', wipe: [['shadow', [0, 0, 0, 0]]], draw: { mesh: `${e.id}shade`, count: e.counts.shade } });
    const how = (x) => ({ _DeepKind: x.kind, _DeepForm: x.form }), draw = (x) => ({ mesh: x.shape, count: x.tris, instances: x.many });
    for (const x of e.lots) if (x.shades) seq.step('growthshade', reflects, { globals: { ...cast, ...how(x) }, images, places: `${e.id}-${x.shape}`, depth: 'shadow', draw: draw(x) });
    const neck = (x) => ({ _FolkNeck: scene.folks.find((b) => b.name === x.build).neck }), worn = (x) => ({ ...images, _FolkBones: `acts-${x.build}`, _FolkLooks: 'folklooks' });
    for (const x of e.folk) seq.lines.push(`places ${x.name} ${x.name}.places`);
    for (const x of e.folk) if (x.shades) seq.step('folkshade', reflects, { globals: { ...cast, ...neck(x) }, images: worn(x), places: x.name, depth: 'shadow', draw: draw(x) });
    seq.step('plain', reflects, { globals, images, outputs: ['lit'], depth: 'deep', wipe: [['lit', [0, 0, 0, 1]], ['deep', [0, 0, 0, 0]]] });
    for (const k of ['rock', 'house', 'cloth']) if (e.counts[k]) seq.step(k, reflects, { globals, images, outputs: ['lit'], depth: 'deep', draw: { mesh: `${e.id}${k}`, count: e.counts[k] } });
    for (const x of e.lots) seq.step('growth', reflects, { globals: { ...globals, ...how(x) }, images, places: `${e.id}-${x.shape}`, outputs: ['lit'], depth: 'deep', draw: draw(x) });
    for (const x of e.folk) seq.step(x.beats ? 'folkbeats' : 'folk', reflects, { globals: { ...globals, ...neck(x) }, images: worn(x), places: x.name, outputs: ['lit'], depth: 'deep', draw: draw(x) });
    scene.bells.forEach((b, i) => seq.step('bell', reflects, { globals: { ...globals, _DeepLampHere: b.lamp, _DeepSkyHere: b.sky }, images, outputs: ['lit'], depth: 'deep', mix: true, draw: { mesh: `bell${i}`, count: 120 } }));
    seq.step('halo', reflects, { globals, images, outputs: ['lit'], depth: 'deep', over: true, draw: { mesh: 'lamps', count: scene.lamps } });
    seq.step('veil', reflects, { globals, images, outputs: ['lit'], over: true });
    seq.target(`out-${e.id}`, ...size);
    seq.step('tone', reflects, { globals: tone, images: { _BlitTexture: 'lit' }, outputs: [`out-${e.id}`] });
    seq.lines.push(`save out-${e.id} ${e.id}.f32`);
  }
  seq.run(t);
  for (const e of scene.eyes) writeFileSync(join(out, `${e.name}.png`), png(...size, linearToRgb(seq.read(`${e.id}.f32`), ...size)));
  console.log(`the sun ${(Math.asin(sky.sun[1]) * 180 / Math.PI).toFixed(0)} degrees up, its light ${sky.landSun.map((v) => v.toFixed(2))}, the sky's ${[0, 1, 2].map((c) => (sh[0][c] + sh[1][c] - sh[6][c] - sh[8][c]).toFixed(2))}`);
  console.log(`deep-bench: ${scene.eyes.length} pictures in ${((Date.now() - began) / 1000).toFixed(0)} s; unset: ${[...seq.unset].sort().join(', ')}`);
} finally {
  if (process.env.DEEP_BENCH_KEEP) console.log(`deep-bench: the run is kept in ${folder}`);
  else rmSync(folder, { recursive: true, force: true });
}
