// The game's own clouds before land (CloudsBefore.shader) in the sea bench: its Trace and Resolve run as CloudsBeforePass does, on the depth of what the bench drew solid, and its Lay mixed over the picture by laid.hlsl.
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { skyReady } from '../sky-bench/bench.mjs';
import { camera, countedMarch, passProgram } from '../sky-bench/lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), shaders = join(here, '../../unity/Assets/Boat/Scripts/Sky/Shaders'), include = join(here, '../sky-bench/include');
export const shader = join(shaders, 'CloudsBefore.shader'), passCs = join(shaders, '../CloudsBeforePass.cs');

export const turnedOver = (text) => text.replace('sampler_CameraDepthTexture, uv, 0)', 'sampler_CameraDepthTexture, float2(uv.x, 1.0 - uv.y), 0)');

export const blendOf = (cs) => Number(/Blend = ([\d.]+)f/.exec(cs)[1]);

const turns = [[0, 0], [1, 1], [1, 0], [0, 1]];

export function compiledBefore({ run, t, spv, keywords }) {
  const given = keywords.split('+').filter((k) => k && k !== 'SKY_MOUNTAIN').flatMap((k) => ['-D', `${k}=1`]), file = readFileSync(shader, 'utf8'), reflects = {};
  const own = readFileSync(join(shaders, 'CloudsBefore.hlsl'), 'utf8');
  if (!turnedOver(own).includes('1.0 - uv.y')) throw new Error('CloudsBefore.hlsl no longer reads the depth where the bench turns it over');
  writeFileSync(join(spv, 'CloudsBefore.hlsl'), turnedOver(own));
  ['before-trace', 'before-resolve', 'before-laid'].forEach((name, index) => {
    const p = passProgram(file, index), src = join(spv, `${name}.hlsl`), laid = name === 'before-laid';
    writeFileSync(src, laid ? `${p.text}\n${readFileSync(join(here, 'laid.hlsl'), 'utf8')}` : p.text);
    const dxc = (stage, entry, out) => run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-T', `${stage}_6_0`, '-E', entry, ...given, '-I', spv, '-I', include, '-I', shaders, src, '-Fo', join(spv, out)], t.env);
    dxc('ps', laid ? 'Laid' : p.fragment, `${name}.frag.spv`);
    dxc('vs', 'Vert', `${name}.vert.spv`);
    reflects[name] = JSON.parse(run(t.cross, [join(spv, `${name}.frag.spv`), '--reflect'], t.env));
  });
  return reflects;
}

export function countedBefore(pass) {
  const none = pass.replace('o.clouds = float4(0.0, 0.0, 0.0, 1.0);', 'o.clouds = -1.0;').replace('if (km >= LandBeyondAll) return o;', 'if (km >= LandBeyondAll) { o.clouds = float4(0.0, 0.0, BenchReads, 1.0); return o; }');
  const ended = none.replace(/(o\.met = float4\(km, rain\.a[^;]+;\s*)return o;/, '$1o.clouds = float4(BenchSteps, BenchLooks, BenchReads, 1.0) + StillAsked(o.clouds); return o;');
  if (none === pass || ended === none) throw new Error('the bench no longer finds what it counts in CloudsBefore.shader');
  return ended;
}

function countedOnce({ run, t, spv, keywords, seq, w, h, globals, wide, high }) {
  const folder = join(spv, 'counted'), src = join(folder, 'before-count.hlsl'), given = keywords.split('+').filter((k) => k && k !== 'SKY_MOUNTAIN').flatMap((k) => ['-D', `${k}=1`]);
  mkdirSync(folder, { recursive: true });
  writeFileSync(join(folder, 'SkyCommon.hlsl'), countedMarch(readFileSync(join(shaders, 'SkyCommon.hlsl'), 'utf8')));
  writeFileSync(src, countedBefore(passProgram(readFileSync(shader, 'utf8'), 0).text));
  run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-T', 'ps_6_0', '-E', 'Trace', '-D', 'BENCH_COUNT=1', ...given, '-I', folder, '-I', spv, '-I', include, '-I', shaders, src, '-Fo', join(spv, 'before-count.frag.spv')], t.env);
  const reflect = JSON.parse(run(t.cross, [join(spv, 'before-count.frag.spv'), '--reflect'], t.env)), tw = Math.ceil(w / 2), th = Math.ceil(h / 2);
  for (const name of ['counted', 'countedMet']) seq.target(name, tw, th);
  seq.pass('before-count', reflect, { vert: 'before-trace.vert.spv', globals: { ...sized({ globals, w, h, wide, high }), _CloudFrame: 1, _CloudSparse: [0, 0, 2, 0], _CloudHistoryValid: 0, _CloudBlend: 1 }, outputs: ['counted', 'countedMet'], images: { _CameraDepthTexture: 'solidDeep' } });
  seq.lines.push('save counted counted.f32');
}

const sized = ({ globals, w, h, wide, high }) => ({ ...globals, _CloudTexel: [1 / w, 1 / h, w, h], _CloudSolidSize: [wide, high, 1 / wide, 1 / high], _CloudStepScale: 1, _CloudStepsMost: 0, _CloudMoved: [0, 0, 0] });

function framesKept({ name, w, h, wide, high, mine, seq, globals, looks }) {
  const tw = Math.ceil(w / 2), th = Math.ceil(h / 2), g = sized({ globals, w, h, wide, high }), blend = blendOf(readFileSync(passCs, 'utf8'));
  for (const part of ['traced', 'tracedMet']) seq.target(`${name}-${part}`, tw, th);
  for (const k of [0, 1]) for (const part of ['kept', 'met']) seq.target(`${name}-${part}${k}`, w, h);
  let write = 0;
  looks.forEach(({ deep, seen = {}, steady = true }, f) => {
    const depth = { _CameraDepthTexture: deep }, frame = { ...g, ...seen, _CloudFrame: f, _CloudSparse: [...turns[f % 4], 2, 0], _CloudHistoryValid: f > 0 ? 1 : 0, _CloudBlend: steady ? Math.max(blend, 1 / (Math.floor(f / 4) + 1)) : blend };
    seq.pass('before-trace', mine['before-trace'], { vert: 'before-trace.vert.spv', globals: frame, outputs: [`${name}-traced`, `${name}-tracedMet`], images: depth });
    seq.pass('before-resolve', mine['before-resolve'], {
      vert: 'before-resolve.vert.spv', globals: frame, outputs: [`${name}-kept${write}`, `${name}-met${write}`],
      images: { ...depth, _CloudTraced: `${name}-traced`, _CloudMetTraced: `${name}-tracedMet`, _CloudHistory: `${name}-kept${1 - write}`, _CloudMetHistory: `${name}-met${1 - write}` },
    });
    write = 1 - write;
  });
  return write;
}

const looksBy = (c) => ({ _CloudViewRight: c.right, _CloudViewUp: c.up, _CloudViewForward: c.forward, _CloudViewTan: [c.tanRight, c.tanUp] });
const lookedBy = (c) => ({ _PrevViewRight: c.right, _PrevViewUp: c.up, _PrevViewForward: c.forward, _PrevViewTan: [c.tanRight, c.tanUp] });

function turned({ view, degrees, frames, solid, cam, ...kept }) {
  const { seq, mine } = kept, at = (f) => camera({ yaw: Number(view.yaw) - degrees * (frames - 1 - f), pitch: view.pitch, fov: view.fov, width: view.width, height: view.height });
  const looks = Array.from({ length: frames }, (_, f) => {
    const now = at(f), before = at(Math.max(f - 1, 0)), deep = `turnDeep${f}`;
    solid('turnLit', deep, now);
    return { deep, seen: { ...looksBy(now), ...lookedBy(before) }, steady: false };
  });
  const truth = { ...kept, name: 'truth', w: kept.wide, h: kept.high };
  for (const [name, own, seen] of [['turned', { ...kept, name: 'turning' }, looks], ['truth', truth, Array.from({ length: 48 }, () => ({ deep: 'solidDeep', seen: { ...looksBy(cam), ...lookedBy(cam) } }))]]) {
    const write = framesKept({ ...own, looks: seen });
    seq.target(name, kept.wide, kept.high);
    seq.pass('before-laid', mine['before-laid'], { vert: 'before-laid.vert.spv', globals: { ...sized(own), _BenchPlain: [1, 0, 0, 0] }, outputs: [name], images: { _CameraDepthTexture: 'solidDeep', _BenchLit: 'lit', _BenchDeep: 'solidDeep', _BenchClouds: 'sky-clouds', _CloudsTex: 'sky-clouds', _CloudsBefore: `${own.name}-kept${1 - write}`, _CloudsBeforeMet: `${own.name}-met${1 - write}` } });
    seq.lines.push(`save ${name} ${name}.f32`);
  }
}

function skyIn({ seq, sky, skyFolder, reflects, globals, clouds, w, h }) {
  for (const [name, tex] of Object.entries(sky.textures)) {
    if (seq.known.has(name)) continue;
    seq.texture(name, { ...tex, path: join(skyFolder, tex.file) });
    seq.known.add(name);
  }
  skyReady(seq, reflects, globals);
  if (existsSync(clouds)) seq.texture('sky-clouds', { dims: 2, width: w, height: h, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', path: clouds });
}

export function cloudsToday({ run, t, seq, spv, sky, skyFolder, reflects, globals, clouds, wide, high, seen, keyword }) {
  const [w, h] = seen.map((side) => Math.round(side / 2)), out = join(spv, 'today.frag.spv'), src = join(here, 'today.hlsl');
  run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-T', 'ps_6_0', '-E', 'Today', ...(keyword ? ['-D', `${keyword}=1`] : []), '-I', include, '-I', shaders, src, '-Fo', out], t.env);
  skyIn({ seq, sky, skyFolder, reflects, globals, clouds, w, h });
  seq.target('today', wide, high);
  seq.pass('today', JSON.parse(run(t.cross, [out, '--reflect'], t.env)), { vert: 'whole.vert.spv', globals: sized({ globals, w, h, wide, high }), outputs: ['today'], images: { _BenchLit: 'lit', _BenchDeep: 'deep', _BenchClouds: 'sky-clouds' } });
  return 'today';
}

export function cloudsBefore({ run, t, seq, spv, sky, skyFolder, keywords, reflects, globals, cam, frames, clouds, wide, high, seen, turning, counting, told }) {
  const mine = compiledBefore({ run, t, spv, keywords }), w = Math.round(seen[0] / 2), h = Math.round(seen[1] / 2);
  skyIn({ seq, sky, skyFolder, reflects, globals, clouds, w, h });
  seq.target('before', wide, high);
  const kept = { name: 'before', w, h, wide, high, mine, seq, globals }, write = framesKept({ ...kept, looks: Array.from({ length: frames }, () => ({ deep: 'solidDeep' })) });
  if (told) seq.lines.push(`save before-kept${1 - write} told.f32`, `save before-met${1 - write} toldMet.f32`);
  if (counting) countedOnce({ ...kept, run, t, spv, keywords });
  if (turning) turned({ ...kept, ...turning, cam });
  seq.pass('before-laid', mine['before-laid'], { vert: 'before-laid.vert.spv', globals: sized(kept), outputs: ['before'], images: { _CameraDepthTexture: 'solidDeep', _BenchLit: 'lit', _BenchDeep: 'deep', _BenchClouds: 'sky-clouds', _CloudsTex: 'sky-clouds', _CloudsBefore: `before-kept${1 - write}`, _CloudsBeforeMet: `before-met${1 - write}` } });
  return 'before';
}
