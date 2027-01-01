// The sea's pictures drawn without Unity: Sea.shader's own pass, SmallWaves.compute and SeaFoam.compute as they stand, compiled by dxc to SPIR-V and run on a software Vulkan driver (Mesa's lavapipe) through the sky bench's host, over the sky the sky bench draws and mirroring it, the waves and every number the game's plain code gives from Inputs/; and a picture's sea set beside a golden view's. Usage: tools/sea-bench/README.md.
import { createHash } from 'node:crypto';
import { existsSync, linkSync, mkdirSync, readFileSync, readdirSync, renameSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Sequence, bearing, cloudsLaidOver, compile as compileSky, hazeLine, inputs as skyInputs, lookOf, meanOfLooks, run, skyBegun, skyPasses, skyReady, tools, widths, drawnWide } from '../sky-bench/bench.mjs';
import { camera, cameraPush, horizonRow, linearToRgb, looksOf, madeWhole, oneAtATime, passProgram, png, seaKeyword, skyForm, toneNumbers } from '../sky-bench/lib.mjs';
import { seenFromSun } from '../kit-bench/lib.mjs';
import { landingWhole, landingSand } from './landing-sand.mjs';
import { beachIn, beachMade, benchStands, compileBeach, keptIn, standing } from './beach.mjs';
import { sandFilmed, sandIn, sandKept } from './sand.mjs';
import { clothOver } from './cloth.mjs';
import { puffsOver } from './puffs.mjs';
import { countedShader, saidOf } from '../ashore-bench/counting.mjs';
import { blocksOf, byLine, hitsIn, marked, roundsOf } from '../ashore-bench/lines.mjs';
import { craftAsked, craftIn, lampLifted } from '../kit-bench/craft.mjs';
import { carriedAt, drawnLights, lampAtRest, lampOf, lampOnTheCay } from './lights.mjs';
import { cloudsBefore, cloudsToday } from '../peak-bench/before.mjs';
import { FaceSide, ProbeLevels, ProbeSide, ShadowTexels, eyeGlobals, faces, foamShares, halves, laidOf, lightToward, meanColour, shadeKeptBy, shadowOver, shadowRect, shrunk, skyLight, smallWaveStages, sprayFades } from './lib.mjs';

export const material_ = () => material;
const here = dirname(fileURLToPath(import.meta.url));
const root = resolve(here, '../..');
const scripts = join(root, 'unity/Assets/Boat/Scripts');
const build = process.env.SEA_BENCH_BUILD ?? join(here, 'build');
const seaShaders = process.env.SEA_BENCH_SHADERS ?? join(scripts, 'Sea/Shaders'), skyShaders = join(scripts, 'Sky/Shaders');
const material = join(root, 'unity/Assets/Boat/Materials/Sea.mat');

const newest = (folder, kind) => readdirSync(folder, { withFileTypes: true }).reduce((most, f) => {
  if (['bin', 'obj', 'build'].includes(f.name)) return most;
  const p = join(folder, f.name);
  if (f.isDirectory()) return Math.max(most, newest(p, kind));
  return kind.test(f.name) ? Math.max(most, statSync(p).mtimeMs) : most;
}, 0);

const shaderFile = /\.(shader|hlsl|compute|mjs)$/, codeFile = /\.(cs|csproj|props|targets)$/;
const besideRocks = /^(?!SeaRock|SeaGull|RockLight).*\.(shader|hlsl|compute|mjs)$/;
const kernels = [['spectrum', 'SmallWaves.compute', 'Spectrum'], ['stage', 'SmallWaves.compute', 'Step'], ['assemble', 'SmallWaves.compute', 'Assemble'], ['foam', 'SeaFoam.compute', 'Step'], ['torn', 'SeaFoam.compute', 'StepTorn'], ['tornlong', 'SeaFoam.compute', 'TornLongWaves']];

const sprayKinds = { 'spray-round': ['-D', 'AIR_LOOKS=1'], 'spray-torn': ['-D', 'AIR_LOOKS=1', '-D', '_TORN=1'], 'spray-mist': ['-D', 'AIR_LOOKS=1', '-D', '_MIST=1'] };
const airKinds = { 'falls-blown': 'BlownFalls.shader', 'falls-birds': 'CliffBirds.shader' };
const fallsKinds = { 'falls-strands': [], 'falls-mist': ['-D', '_MIST=1'], 'falls-pool': ['-D', '_POOL=1'] };
export const stormSea = process.argv.includes('--storm-sea') || process.env.SEA_BENCH_STORM_SEA === '1';
export const lowHaze = process.argv.includes('--low-haze') || process.env.SEA_BENCH_LOW_HAZE === '1';
export const spvOf = (keyword) => join(build, `spv${keyword ? `-${keyword}` : ''}${stormSea ? '-storm-sea' : ''}${lowHaze ? '-low-haze' : ''}`);

export const compiled = (t, keyword) => oneAtATime(`${spvOf(keyword)}.lock`, () => ({ ...compiledAlone(t, keyword), ...rocksCompiled(t, spvOf(keyword)) }));

function passCompiled(dxc, reflect, out, [name, file, module, more = []]) {
  const from = join(scripts, module, 'Shaders'), made = passProgram(readFileSync(join(from, file), 'utf8'), 0);
  writeFileSync(join(out, `${name}-pass.hlsl`), made.text);
  dxc(join(out, `${name}-pass.hlsl`), 'vs', made.vertex, `${name}.vert.spv`, ['-I', from, ...more]);
  dxc(join(out, `${name}-pass.hlsl`), 'ps', made.fragment, `${name}.frag.spv`, ['-I', from, ...more]);
  return { [name]: reflect(`${name}.vert.spv`), [`${name}Seen`]: reflect(`${name}.frag.spv`) };
}

const oneAtATimeDrawn = ['UNITY_VERTEX_INPUT_INSTANCE_ID=', 'UNITY_SETUP_INSTANCE_ID(x)=', 'UNITY_INSTANCING_BUFFER_START(x)=', 'UNITY_INSTANCING_BUFFER_END(x)=', 'UNITY_DEFINE_INSTANCED_PROP(t,n)=t n;', 'UNITY_ACCESS_INSTANCED_PROP(b,n)=n'].flatMap((d) => ['-D', d]);

function rocksCompiled(t, out) {
  const stamp = join(out, 'rocks-reflects.json'), files = ['SeaRock.shader', 'SeaRockFoam.shader', 'SeaGull.shader', 'RockLight.hlsl'].map((f) => join(scripts, 'Crossing/Shaders', f));
  if (existsSync(stamp) && statSync(stamp).mtimeMs > Math.max(...[...files, join(out, 'reflects.json')].map((f) => statSync(f).mtimeMs))) return JSON.parse(readFileSync(stamp, 'utf8'));
  const dxc = (src, stage, entry, name, more) => seaDxc(t, out, src, stage, entry, name, more), reflect = (name) => JSON.parse(run(t.cross, [join(out, name), '--reflect'], t.env));
  const reflects = [['rock', 'SeaRock.shader', 'Crossing'], ['rockfoam', 'SeaRockFoam.shader', 'Crossing'], ['gull', 'SeaGull.shader', 'Crossing', oneAtATimeDrawn]].reduce((all, one) => ({ ...all, ...passCompiled(dxc, reflect, out, one) }), {});
  writeFileSync(stamp, JSON.stringify(reflects));
  return reflects;
}

function compiledAlone(t, keyword) {
  const out = spvOf(keyword), stamp = join(out, 'reflects.json'), skyStamp = join(out, 'sky-reflects.json');
  const sinceOf = (folders, kind = shaderFile) => Math.max(...folders.map((f) => newest(f, kind)));
  const skySince = sinceOf([skyShaders, join(scripts, 'Air/Shaders'), join(scripts, 'World/Shaders'), join(scripts, 'Light/Shaders'), here, join(here, '../sky-bench')]);
  const landSince = sinceOf(['Land', 'Life', 'Look', 'Paths', 'Crossing'].map((m) => join(scripts, m, 'Shaders')), besideRocks);
  const fresh = (file, since) => existsSync(file) && statSync(file).mtimeMs > since;
  if (fresh(stamp, Math.max(skySince, landSince, sinceOf([seaShaders])))) return JSON.parse(readFileSync(stamp, 'utf8'));
  mkdirSync(out, { recursive: true });
  const reflects = fresh(skyStamp, skySince) ? JSON.parse(readFileSync(skyStamp, 'utf8')) : compileSky(t, out, { defines: [...(keyword ? keyword.split('+') : []), ...(stormSea ? ['SKY_STORM'] : [])], more: [['shadow', 'CloudPass.shader', 2], ['disc', 'CloudPass.shader', 10], ['grade', 'StormGrade.shader', 0]] });
  writeFileSync(skyStamp, JSON.stringify(reflects));
  const dxc = (src, stage, entry, name, more) => seaDxc(t, out, src, stage, entry, name, more);
  const reflect = (name) => JSON.parse(run(t.cross, [join(out, name), '--reflect'], t.env));
  const own = join(here, 'behind.hlsl');
  dxc(own, 'vs', 'Whole', 'whole.vert.spv');
  for (const [name, entry] of [['behind', 'Behind'], ['probe', 'Probe']]) {
    dxc(own, 'ps', entry, `${name}.frag.spv`);
    reflects[name] = reflect(`${name}.frag.spv`);
  }
  const land = join(here, 'land.hlsl');
  dxc(land, 'vs', 'LandVert', 'land.vert.spv');
  dxc(land, 'ps', 'LandFrag', 'land.frag.spv');
  dxc(land, 'vs', 'CastVert', 'landcast.vert.spv');
  dxc(land, 'ps', 'CastFrag', 'landcast.frag.spv');
  reflects.land = reflect('land.frag.spv');
  reflects.landcast = reflect('landcast.vert.spv');
  const near = join(here, 'near.hlsl');
  dxc(near, 'vs', 'Placed', 'near.vert.spv');
  for (const [name, entry] of [['near', 'Lit'], ['bodies', 'Bodies']]) {
    dxc(near, 'ps', entry, `${name}.frag.spv`);
    reflects[name] = reflect(`${name}.frag.spv`);
  }
  const lights = join(here, 'lights.hlsl');
  dxc(lights, 'vs', 'LightVert', 'light.vert.spv');
  dxc(lights, 'ps', 'LightFrag', 'light.frag.spv');
  reflects.light = reflect('light.vert.spv');
  const met = join(here, 'crossing.hlsl');
  dxc(met, 'vs', 'MetVert', 'met.vert.spv');
  dxc(met, 'ps', 'MetFrag', 'met.frag.spv');
  reflects.met = reflect('met.frag.spv');
  for (const one of [['whale', 'Whale.shader', 'Life'], ['spout', 'WhaleSpout.shader', 'Life'], ['sign', 'ShoreSign.shader', 'Crossing']]) Object.assign(reflects, passCompiled(dxc, reflect, out, one));
  const spray = passProgram(readFileSync(join(seaShaders, 'Spray.shader'), 'utf8'), 0);
  writeFileSync(join(out, 'spray-pass.hlsl'), `${spray.text}\n${readFileSync(join(here, 'spray.hlsl'), 'utf8')}`);
  for (const [name, defines] of Object.entries(sprayKinds)) {
    dxc(join(out, 'spray-pass.hlsl'), 'vs', 'BenchVert', `${name}.vert.spv`, defines);
    dxc(join(out, 'spray-pass.hlsl'), 'ps', spray.fragment, `${name}.frag.spv`, defines);
    reflects[name] = reflect(`${name}.vert.spv`);
  }
  const landShaders = join(scripts, 'Land/Shaders'), falls = passProgram(readFileSync(join(landShaders, 'FallingWater.shader'), 'utf8'), 0);
  writeFileSync(join(out, 'falls-pass.hlsl'), `${falls.text}\n${readFileSync(join(here, 'falls.hlsl'), 'utf8')}`);
  for (const [name, defines] of Object.entries(fallsKinds)) {
    dxc(join(out, 'falls-pass.hlsl'), 'vs', 'BenchVert', `${name}.vert.spv`, [...defines, '-I', landShaders]);
    dxc(join(out, 'falls-pass.hlsl'), 'ps', falls.fragment, `${name}.frag.spv`, [...defines, '-I', landShaders]);
    reflects[name] = reflect(`${name}.frag.spv`);
  }
  for (const [name, shader] of Object.entries(airKinds)) {
    const pass = passProgram(readFileSync(join(landShaders, shader), 'utf8'), 0);
    writeFileSync(join(out, `${name}-pass.hlsl`), `${pass.text}\n${readFileSync(join(here, `${name}.hlsl`), 'utf8')}`);
    dxc(join(out, `${name}-pass.hlsl`), 'vs', 'BenchVert', `${name}.vert.spv`, ['-I', landShaders]);
    dxc(join(out, `${name}-pass.hlsl`), 'ps', pass.fragment, `${name}.frag.spv`, ['-I', landShaders]);
    reflects[name] = reflect(`${name}.frag.spv`);
  }
  const running = passProgram(readFileSync(join(landShaders, 'RunOff.shader'), 'utf8'), 0);
  writeFileSync(join(out, 'runoff-pass.hlsl'), `${running.text}\n${readFileSync(join(here, 'runoff.hlsl'), 'utf8')}`);
  dxc(join(out, 'runoff-pass.hlsl'), 'vs', 'BenchVert', 'runoff.vert.spv', ['-I', landShaders]);
  dxc(join(out, 'runoff-pass.hlsl'), 'ps', running.fragment, 'runoff.frag.spv', ['-I', landShaders]);
  for (const stage of ['vert', 'frag']) reflects[`runoff-${stage}`] = reflect(`runoff.${stage}.spv`);
  const wake = passProgram(readFileSync(join(seaShaders, 'Wake.shader'), 'utf8'), 0);
  writeFileSync(join(out, 'wake-pass.hlsl'), wake.text);
  dxc(join(out, 'wake-pass.hlsl'), 'vs', wake.vertex, 'wake.vert.spv');
  dxc(join(out, 'wake-pass.hlsl'), 'ps', wake.fragment, 'wake.frag.spv');
  reflects.wake = reflect('wake.frag.spv');
  for (const [name, file, entry] of kernels) {
    if (!new RegExp(`#pragma kernel ${entry}\\b`).test(readFileSync(join(seaShaders, file), 'utf8'))) continue;
    dxc(join(seaShaders, file), 'cs', entry, `${name}.comp.spv`, file === 'SeaFoam.compute' ? ['-fspv-use-unknown-image-format'] : []);
    reflects[name] = reflect(`${name}.comp.spv`);
  }
  compileBeach({ dxc, reflect, out, here, scripts, seaShaders, reflects });
  writeFileSync(stamp, JSON.stringify(reflects));
  return reflects;
}

const seaDxc = (t, out, src, stage, entry, name, more = []) => run(t.dxc, [...more, ...(lowHaze ? ['-D', 'LOW_HAZE=1'] : []), '-spirv', ...(stage === 'ps' ? ['-fvk-use-dx-position-w'] : []), '-HV', '2018', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', ...widths(stage), '-E', entry, '-I', join(here, 'include'), '-I', seaShaders, src, '-Fo', join(out, name)], t.env);

const manyStars = process.argv.includes('--many-stars');

export const seaKeywordOf = (g) => process.env.SEA_BENCH_KEYWORD ?? (manyStars ? (g._SeaLamp?.[3] > 0 ? 'SEA_ALL_STARS_LAMP' : 'SEA_ALL_STARS') : null) ?? seaKeyword(g._SeaBlue?.[0] ?? 0, g._FoamTorn?.[0] ?? 0, g._SeaGlow?.[0] ?? 0, g._MoonSilver?.[0] ?? 0, Math.max(g._BeachLook?.[0] ?? 0, g._UnderClear?.[0] ?? 0, g._AirAloft?.[0] ?? 0), g._DuskSteady?.[0] ?? 0);

const fansGiven = process.argv.includes('--fans') ? process.argv[process.argv.indexOf('--fans') + 1].split('/').map((f) => f.split(',').map(Number)) : null;
const fansLaid = () => (fansGiven ? { _SeaFans: [0, 1, 2, 3].flatMap((k) => { const [x, z, , , reach, strength] = fansGiven[k] ?? [0, 0, 0, 0, 0, 0]; return [x, z, reach, strength]; }), _SeaFanWays: [0, 1, 2, 3].flatMap((k) => { const f = fansGiven[k] ?? [0, 0, 0, 1, 0, 0, 0, 0]; return [f[2], f[3], f[6], f[7]]; }) } : {});

const argOf = (name) => (process.argv.includes(name) ? process.argv[process.argv.indexOf(name) + 1] : null);

function runOffOver(seq, reflects, g, v, span) {
  const folder = argOf('--run-off');
  if (!folder) return;
  const said = JSON.parse(readFileSync(join(folder, 'runoff.json'), 'utf8')), at = argOf('--run-off-at').split(',').map(Number), blown = g._SeaWind;
  for (const file of ['runoff.bin', 'runoff-tris.bin']) linkSync(join(folder, file), join(seq.folder, file));
  seq.lines.push('mesh runoff runoff.bin runoff-tris.bin 3,3,4,4');
  const globals = { ...g, _RunOff: said.moments[(argOf('--since') ?? '0').trim()].rows, _RunOffWind: [blown[0] * blown[3], blown[1] * blown[3], 0, Number(v.world)], _RunOffSpan: span, unity_ObjectToWorld: [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, at[0], 0, at[1], 1] };
  seq.step('runoff.vert.spv', 'runoff', reflects['runoff-frag'].ubos?.length ? reflects['runoff-frag'] : reflects['runoff-vert'], { globals, outputs: ['lit'], depth: 'deep', draw: { mesh: 'runoff', count: said.count }, mix: true });
}

const overDirt = process.argv.includes('--over-dirt');

export function seaProgram(t, out, keyword, shore = false, high = false, met = stormSea, hull = false, walls = false) {
  const name = `${shore ? 'seashore' : 'sea'}${high ? '-high' : ''}${met ? '-met' : ''}${hull ? '-hull' : ''}${walls ? '-walls' : ''}${fansGiven ? '-fans' : ''}${overDirt ? '-dirt' : ''}${keyword ? `-${keyword}` : ''}`, kept = join(out, `${name}-reflect.json`);
  if (existsSync(kept) && statSync(kept).mtimeMs >= statSync(join(out, 'reflects.json')).mtimeMs) return { name, vert: `${name}.vert.spv`, reflect: JSON.parse(readFileSync(kept, 'utf8')) };
  const pass = passProgram(readFileSync(join(seaShaders, 'Sea.shader'), 'utf8'), 0), src = join(out, 'sea-pass.hlsl');
  const given = [...(shore ? ['-D', 'char=charColour', '-D', 'BENCH_SHADOWS'] : []), ...(high ? ['-D', 'SEA_FROM_HIGH=1'] : []), ...(met || fansGiven || overDirt ? ['-D', 'SEA_MET=1'] : []), ...(hull ? ['-D', 'SEA_KEPT_OUT=1'] : []), ...(walls ? ['-D', 'SEA_WALLS=1'] : []), ...(keyword ? ['-D', `${keyword}=1`] : [])];
  writeFileSync(src, drawnWide(pass.text));
  seaDxc(t, out, src, 'vs', pass.vertex, `${name}.vert.spv`, given);
  seaDxc(t, out, src, 'ps', pass.fragment, `${name}.frag.spv`, given);
  const reflect = JSON.parse(run(t.cross, [join(out, `${name}.frag.spv`), '--reflect'], t.env));
  writeFileSync(join(out, `${name}-given.json`), JSON.stringify(given));
  writeFileSync(kept, JSON.stringify(reflect));
  return { name, vert: `${name}.vert.spv`, reflect };
}

const linedPasses = { ground: ['BENCH_SHADOWS', '_SAND_PATCH', 'GROUND_NEW', 'AIR_LOOKS'], soft: ['BENCH_SHADOWS', '_SAND_PATCH', '_SAND_OVERLAY', 'GROUND_NEW', 'AIR_LOOKS'] };

function lined(t, out, name) {
  const land = linedPasses[name], given = land ? ['-D', 'char=charColour', ...land.flatMap((d) => ['-D', d]), '-I', join(scripts, 'Land/Shaders')] : JSON.parse(readFileSync(join(out, `${name}-given.json`), 'utf8'));
  seaDxc(t, out, join(out, land ? `${name}-pass.hlsl` : 'sea-pass.hlsl'), 'ps', 'Frag', `${name}-lined.frag.spv`, ['-fspv-debug=line', ...given]);
  const { text, blocks } = blocksOf(run('spirv-dis', ['--raw-id', join(out, `${name}-lined.frag.spv`)], t.env)), rounds = roundsOf(blocks);
  rounds.forEach((round, i) => {
    writeFileSync(join(out, `${name}-lined${i}.txt`), marked(text, round));
    run('spirv-as', ['--target-env', 'vulkan1.0', join(out, `${name}-lined${i}.txt`), '-o', join(out, `${name}-lined${i}.frag.spv`)], t.env);
  });
  return { blocks, rounds };
}

const samplers = {
  sampler_LinearClamp: 'clamp linear', sampler_PointClamp: 'clamp nearest', sampler_LinearRepeat: 'repeat linear', sampler_SeaBed: 'clamp linear', sampler_CloudShadowTex: 'clamp linear', sampler_GreatShadowTex: 'clamp linear',
  sampler_LinearClampCompare: 'clamp linear compare', sampler_SeaKeptOutHalf: 'clamp linear',
  sampler_LandingSand: 'repeat linear slanted', sampler_SeaDetail: 'repeat linear slanted', sampler_SeaSmall0: 'repeat linear slanted', sampler_BlitTexture: 'clamp linear',
};

export class Steps extends Sequence {
  constructor(folder, spv, textures = {}) {
    super(folder, spv);
    this.known = new Set(Object.keys(textures));
    this.blacks();
  }

  binds(reflect, images) {
    for (const image of reflect.separate_images ?? []) {
      const name = images[image.name] ?? (this.known.has(image.name) ? image.name : null);
      if (!name) this.missing.add(image.name);
      this.lines.push(`image ${image.binding} ${name ?? 'black'}`);
    }
    for (const s of reflect.separate_samplers ?? []) {
      if (!samplers[s.name]) throw new Error(`the shader reads a sampler the bench does not know: ${s.name}`);
      this.lines.push(`sampler ${s.binding} ${samplers[s.name]}`);
    }
    for (const image of reflect.images ?? []) this.lines.push(`store ${image.binding} ${images[image.name]}`);
  }

  step(vert, frag, reflect, { globals, images = {}, outputs, depth, draw, mix }) {
    this.pass(this.countedSea === frag && outputs.includes('counts') ? `${frag}-counted` : this.countedSea === frag && /^round\d+$/.test(outputs[0]) ? `${frag}-lined${outputs[0].slice(5)}` : frag, { ...reflect, separate_images: [] }, { vert, globals, outputs, images: {} });
    this.binds(reflect, images);
    if (mix) this.lines.push('mix');
    if (depth) this.lines.push(`into ${depth}`);
    if (draw) this.lines.push(`draw ${draw.mesh} 0 ${draw.count} 0`);
  }

  compute(program, reflect, { globals, images, groups }) {
    const at = this.lines.length;
    this.pass(program, { ...reflect, separate_images: [] }, { vert: '-', globals, outputs: ['-'], images: {} });
    const [, , , binding, ubo] = this.lines[at].split(' ');
    this.lines[at] = `compute ${program}.comp.spv ${binding} ${ubo} ${groups.join(' ')}`;
    this.binds(reflect, images);
  }
}

export const vec4Picture = (width, height, data) => ({ dims: 2, width, height, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data });

export function seaPlainBuilt(t) {
  const plain = join(here, 'build/seainputs'), dll = join(plain, 'seainputs.dll');
  const since = Math.max(newest(join(here, 'Inputs'), codeFile), newest(join(here, '../sky-bench/Inputs'), codeFile), newest(scripts, codeFile), newest(join(root, 'core/World'), codeFile));
  const stale = () => !existsSync(dll) || statSync(dll).mtimeMs < since;
  if (stale()) oneAtATime(`${plain}.lock`, () => {
    if (!stale()) return;
    run(t.dotnet, ['build', join(here, 'Inputs'), '-c', 'Release', '-o', plain], t.env);
    writeFileSync(dll, readFileSync(dll));
  });
  return dll;
}

function seaInputs(t, v, folder, skyFolder) {
  const dll = seaPlainBuilt(t);
  const given = { sky: skyFolder, material, seed: v.seed, world: v.world, hour: v.hour, x: v.x, z: v.z, eye: v.eye, yaw: v.yaw, pitch: v.pitch, weather: v.weather, foam: v.foam, surf: v.land ? 1 : 0, blue: v.sets?._SeaBlue?.[0] ?? 0, ...v.more, ...(v.beach && { beach: v.beach, afloat: v.afloat, bedded: v.bedded }), ...(v.under && { fov: v.fov, aspect: v.width / v.height }) };
  run(t.dotnet, [dll, folder, ...Object.entries(given).map(([k, x]) => `${k}=${x}`)], t.env);
  return JSON.parse(readFileSync(join(folder, 'sea.json'), 'utf8'));
}

const compiledHash = (spv, files) => files.reduce((h, f) => h.update(readFileSync(join(spv, f))), createHash('sha1')).digest('hex');

const skyPrograms = ['sky', 'sky-rays', 'sky-stars', 'sky-rays-stars', 'skymarch', 'skymarch-held', 'table', 'trace', 'trace-flash', 'rays', 'resolve', 'resolve-rays', 'line', 'line-flash', 'disc', 'shadow', 'over', 'fields', 'wander', 'warp', 'push'];

function setsOfTheSky(reflects, sets) {
  const read = new Set(skyPrograms.filter((p) => reflects[p]).flatMap((p) => (reflects[p].ubos ?? []).flatMap((u) => reflects[p].types[u.type].members.map((m) => m.name))));
  return Object.fromEntries(Object.entries(sets).filter(([name]) => read.has(name)));
}

export function behindOf(t, reflects, spv, v, sky, sea, skyFolder, folder) {
  const sets = setsOfTheSky(reflects, v.sets);
  const skyOnly = Object.fromEntries(['_HazeGrey', '_Air', '_AirAloft', '_FogLook', '_StormMurk', '_RaysFaded', '_WorldShape', '_GreenFlash'].map((k) => [k, sea.globals[k]]));
  const base = { ...sky.globals, ...skyOnly, ...v.mountain?.globals };
  const cam = camera({ yaw: v.yaw, pitch: v.pitch, fov: v.fov, width: v.width, height: v.height });
  const key = createHash('sha1').update(JSON.stringify([base, ...(v.today ? ['its clouds kept'] : []), manyStars, v.probeStars ? 'stars in the probe as the game draws them' : 'stars kept out of the probe by the moon', cam, v.width, v.height, v.frames, v.looks, v.shadeKept, v.darkNights, sets, compiledHash(spv, [...skyPrograms.filter((n) => reflects[n]), 'behind', 'probe'].map((n) => `${n}.frag.spv`))])).digest('hex').slice(0, 16);
  const kept = join(build, 'behind', key), report = join(kept, 'behind.json');
  const read = () => ({ ...JSON.parse(readFileSync(report, 'utf8')), folder: kept });
  if (existsSync(report)) return { ...read(), kept: true };
  const begin = (name) => skyBegun(new Steps(join(folder, name), spv, sky.textures), sky.textures, skyFolder);
  const rect = shadowRect(Number(v.x), Number(v.z));
  const first = begin('air'), firstGlobals = { ...base, ...lookOf(cam, base._WorldSpaceCameraPos, v.width, v.height), ...sets, _CloudStepScale: 1, _CloudShadowRect: rect };
  skyReady(first, reflects, firstGlobals);
  hazeLine(first, reflects, firstGlobals);
  first.target('disc', DiscDots, DiscDots);
  first.pass('disc', reflects.disc, { vert: 'disc.vert.spv', globals: firstGlobals, outputs: ['disc'], images: {} });
  first.target('shadow', ShadowTexels, ShadowTexels);
  first.pass('shadow', reflects.shadow, { vert: 'shadow.vert.spv', globals: firstGlobals, outputs: ['shadow'], images: { _CloudDiscTex: 'disc' } });
  first.lines.push('save shadow shadow.f32');
  first.run(t);
  const line = meanOfLooks(first.read('line.f32')), shadow = first.read('shadow.f32'), mean = meanColour(line);
  const lit = { ...base, _FarHaze: line, unity_FogColor: [...mean, 1] };

  const second = begin('sky');
  const drawnSky = skyPasses(second, reflects, { base: lit, sets, cam, width: v.width, height: v.height, frames: v.frames, direct: false, stars: manyStars }), { g } = drawnSky;
  const [night, stars, seedOfStars, moonGives] = lit._Night ?? [0, 1, 0, 0], asGame = v.darkNights !== undefined, march = v.darkNights ? 'skymarch-held' : 'skymarch', byMoon = v.probeStars || asGame ? 1 : Math.min(Math.max(2 * (1 - stars), 0), 1);
  faces.forEach((face, i) => {
    second.target(`face${i}`, FaceSide, FaceSide);
    second.pass(march, reflects[march], { vert: 'camera.vert.spv', globals: g({ _CloudStepScale: 0.35, _Night: [night, stars * byMoon, seedOfStars, moonGives] }), push: cameraPush(face), outputs: [`face${i}`], images: {} });
    second.lines.push(`save face${i} face${i}.f32`);
  });
  second.target('probe', ProbeSide * ProbeLevels, ProbeSide);
  second.step('whole.vert.spv', 'probe', reflects.probe, { globals: {}, outputs: ['probe'], images: Object.fromEntries(faces.map((_, i) => [`_BenchFace${i}`, `face${i}`])) });
  second.lines.push(`save ${cloudsLaidOver(second, reflects, drawnSky, cam, v.width, v.height)} sky.f32`, 'save probe probe.f32');
  if (v.mountain || v.today) second.lines.push(`save ${drawnSky.clouds._CloudsTex} clouds.f32`);
  second.run(t);
  const light = lightOnThings(faces.map((_, i) => second.read(`face${i}.f32`)), v, sky.globals);
  const made = { globals: { _FarHaze: line, unity_FogColor: [...mean, 1], ...light, _CloudShadowRect: rect, _CloudShadowHere: shadowOver(shadow) }, unset: [...first.unset, ...second.unset], missing: [...first.missing, ...second.missing] };
  madeWhole(kept, 'behind.json', (into) => {
    writeFileSync(join(into, 'sky.f32'), second.read('sky.f32'));
    writeFileSync(join(into, 'probe.f32'), second.read('probe.f32'));
    writeFileSync(join(into, 'shadow.f32'), shadow);
    if (v.mountain || v.today) writeFileSync(join(into, 'clouds.f32'), second.read('clouds.f32'));
    writeFileSync(join(into, 'behind.json'), JSON.stringify(made));
  });
  return read();
}

function lightOnThings(pictures, v, given) {
  if (v.darkNights === undefined) return skyLight(pictures, FaceSide, v.shadeKept);
  const [r, g, b, raised] = given._LandShade, share = v.darkNights ? given._BenchNightKept[0] : 1, light = skyLight(pictures, FaceSide, v.shadeKept || raised);
  ['r', 'g', 'b'].forEach((name, c) => {
    for (const row of [`unity_SHA${name}`, `unity_SHB${name}`]) light[row] = light[row].map((x) => x * [r, g, b][c] * share);
    light.unity_SHC[c] *= [r, g, b][c] * share;
  });
  light._SkyHere = [...given._SkyHere.slice(0, 3), b / r - 1];
  return light;
}

export function torchIn(cam, eye, [aside, up, ahead]) {
  const flat = [cam.forward[0], cam.forward[2]].map((x) => x / Math.hypot(cam.forward[0], cam.forward[2])), at = [eye[0] + flat[0] * ahead + cam.right[0] * aside, eye[1] + up, eye[2] + flat[1] * ahead + cam.right[2] * aside];
  const fires = readFileSync(join(scripts, 'Land/VillageFires.cs'), 'utf8'), number = (text, name) => Number(new RegExp(`\\b${name} = ([\\d.]+)f`).exec(text)[1]);
  const night = process.env.BENCH_NIGHT_EYE === '1', glare = night ? number(fires, 'NightGlare') : 1, soft = night ? number(fires, 'NightWide') ** 2 : 1, reach = number(fires, night ? 'NightReach' : 'TorchReach');
  const colour = /TorchLight = new\(([^)]+)\)/.exec(fires)[1].split(',').map((x) => parseFloat(x) * number(fires, night ? 'NightBright' : 'TorchBright'));
  const far = Math.hypot(...at.map((x, i) => x - eye[i])), felt = reach * number(readFileSync(join(scripts, 'Light/FireLights.cs'), 'utf8'), 'EyeReach');
  const bright = 0.2126 * colour[0] + 0.7152 * colour[1] + 0.0722 * colour[2], atEye = far < felt ? (glare * bright * (1 - (far / felt) ** 2) ** 3) / (far ** 2 + soft) : 0;
  return { dim: 1 / (1 + number(readFileSync(join(scripts, 'Sky/Sky.cs'), 'utf8'), 'FireTakesTheEye') * Math.sqrt(atEye)), globals: { _FireLightAt: [...at, reach], _FireLightOf: [...colour, 1], _FireLightSoft: [soft] } };
}

export function smallWaves(seq, reflects, globals, squares) {
  const groups = [32, 32, 3];
  seq.compute('spectrum', reflects.spectrum, { globals, images: { _Out: 'ping' }, groups });
  let [from, to] = ['ping', 'pong'];
  for (const stage of smallWaveStages()) {
    seq.compute('stage', reflects.stage, { globals: { ...globals, ...stage }, images: { _In: from, _Out: to }, groups });
    [from, to] = [to, from];
  }
  for (const i of squares) {
    seq.compute('assemble', reflects.assemble, { globals: { ...globals, _Cascade: i }, images: { _In: from, _Final: `small${i}` }, groups: [32, 32, 1] });
    seq.lines.push(`mips small${i}`);
  }
}

const ShadowSize = 4096, ShadowNear = 120, DiscDots = 32;

const fireOf = (land, sun) => (land.fire ? [...land.fire.slice(0, 3), land.fire[3] * (sun[1] < 0.12 ? 1.4 : 0.5)] : [0, 0, 0, 0]);

function landOf(seq, v, sun, eye, forward, ownBed = true) {
  const land = JSON.parse(readFileSync(join(v.land, 'land.json'), 'utf8')), [cx, cz] = land.corner;
  for (const file of ['land-vertices.bin', 'land-triangles.bin']) linkSync(join(v.land, file), join(seq.folder, file));
  seq.lines.push('mesh land land-vertices.bin land-triangles.bin');
  const picture = (name, side, mips, file) => {
    seq.texture(name, { dims: 2, width: side, height: side, depth: 1, mips, channels: 4, wrap: 'clamp', filter: 'linear', path: join(v.land, file) });
    seq.known.add(name);
  };
  picture('_LandSoft', land.cells, land.mips, 'soft.f32');
  picture('_LandCover', land.cells, land.mips, 'cover.f32');
  if (ownBed) {
    picture('_SeaBed', land.bed, 1, 'bed.f32');
    picture('_SeaShoreWay', land.bed, 1, 'ways.f32');
    if (land.lies && overDirt) picture('_SeaFloorLies', land.bed, 1, 'lies.f32');
  }
  const near = [eye[0] + forward[0] * ShadowNear * 0.7, eye[1], eye[2] + forward[2] * ShadowNear * 0.7];
  const maps = {
    Near: seenFromSun(sun, near.map((x) => x - ShadowNear), near.map((x) => x + ShadowNear), ShadowSize),
    Far: seenFromSun(sun, [cx + land.side * 0.18, -20, cz + land.side * 0.18], [cx + land.side * 0.82, land.top ?? 340, cz + land.side * 0.82], ShadowSize),
  };
  const globals = {
    _LandCorner: [cx, cz, land.side, (Number(v.world) % 3600) * (land.seaLit ? 1 : -1)], _LandStone: land.stone, _LandStoneDark: land.stoneDark, ...land.rock, _LandFire: fireOf(land, sun), ...land.sea, _LandShadowNearMap: maps.Near.map, _LandShadowFarMap: maps.Far.map,
    _LandShadowTexels: [maps.Near.texel, maps.Far.texel, 1 / ShadowSize, 0], _SeaBedRect: [cx, cz, 1 / land.side, 1], _SeaBedShown: 1,
  };
  const draw = { mesh: 'land', count: land.triangles };
  const cast = (reflects) => {
    for (const [name, seen] of Object.entries(maps)) {
      seq.lines.push(`depth landcast${name} ${ShadowSize} ${ShadowSize}`);
      seq.step('landcast.vert.spv', 'landcast', reflects.landcast, { globals: { _LandCastClip: seen.clip }, outputs: ['-'], depth: `landcast${name}`, draw });
    }
  };
  for (const name of Object.keys(land.falls ?? {})) {
    for (const file of ['vertices', 'triangles']) linkSync(join(v.land, `falls-${name}-${file}.bin`), join(seq.folder, `falls-${name}-${file}.bin`));
    seq.lines.push(`mesh falls-${name} falls-${name}-vertices.bin falls-${name}-triangles.bin 3,3,4,4`);
  }
  const falls = (reflects, g, into, deep) => {
    if (!land.falls) return;
    const blown = g._SeaWind, given = { ...g, _FallsWind: [blown[0] * blown[3], blown[1] * blown[3], 0, Number(v.world)], _FallsFacing: [land.fallsFacing?.[0], land.fallsFacing?.[1], land.fallsShade ? shadedTo(land.fallsShade, sun) : 1, 0], unity_ObjectToWorld: [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1], ...v.sets };
    for (const [name, count] of Object.entries(land.falls ?? {})) seq.step(`falls-${name}.vert.spv`, `falls-${name}`, reflects[`falls-${name}`], { globals: airKinds[`falls-${name}`] ? { ...given, _FallsWind: [blown[0] * blown[3], 0, blown[1] * blown[3], 0], _FallsClock: Number(v.world), _BirdsClock: Number(v.world) % 3600, _BirdsOut: 1, _FallsWet: land.wet ?? 0 } : given, outputs: [into], depth: deep, draw: { mesh: `falls-${name}`, count }, images: { _BenchProbe: 'probe', _CameraDepthTexture: 'solidDeep' }, mix: true });
  };
  const shades = { _BenchShadowNearMap: maps.Near.map, _BenchShadowFarMap: maps.Far.map, _BenchShadowTexels: [0.0004, 0.0008, 1 / ShadowSize, 0] };
  return { globals, shades, draw, cast, falls, images: { _LandShadowNear: 'landcastNear', _LandShadowFar: 'landcastFar' } };
}

export function shadedTo(shade, [x, y, z], ways = 48, slopes = 14, steepest = 1.6) {
  const slope = y / Math.max(Math.hypot(x, z), 1e-3);
  if (slope <= 0) return 1000;
  const w = ((Math.atan2(x, z) / (2 * Math.PI) + 1) % 1) * ways, s = Math.min(Math.sqrt(slope / steepest), 1) * (slopes - 1);
  const w0 = Math.floor(w) % ways, w1 = (w0 + 1) % ways, s0 = Math.min(Math.floor(s), slopes - 2), u = w - Math.floor(w), v = s - s0;
  const at = (k) => shade[k * slopes + s0] * (1 - v) + shade[k * slopes + s0 + 1] * v;
  return at(w0) * (1 - u) + at(w1) * u;
}

function stoodByTheLand(v) {
  const land = JSON.parse(readFileSync(join(v.land, 'land.json'), 'utf8'));
  for (const name of ['x', 'z', 'eye', 'yaw']) v[name] = String(land[name]);
  v.pitch = land.pitch;
}

const toLinear = (c) => (c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4);

function underGlobals(sea, behind) {
  const through = Math.min(Math.max(behind._CloudShadowHere * 1.2 - 0.2, 0), 1), out = { _SeaLevel: sea._SeaLevel };
  out._UnderSun = [...sea._UnderSun.slice(0, 3), sea._UnderSun[3] * through];
  out._UnderGlow = [sea._UnderGlow[0] * (0.35 + 0.65 * through)];
  if (sea._UnderClear) out._UnderClear = [...sea._UnderClear.slice(0, 2), sea._UnderClear[2] * Math.min(Math.max(behind._CloudShadowHere, 0), 1), 0];
  if (sea._SeaUnder[0] !== 1) return out;
  const sky = lightToward(behind, [0, 1, 0]), level = sea._BenchLevel?.slice(0, 3).map((share, c) => share * sky[c] + sea._BenchLevel[c + 3] * sea._BenchSunLight[c] * behind._CloudShadowHere);
  const haze = [...(level ?? sea._UnderColor.slice(0, 3).map(toLinear)), 1];
  return { ...out, unity_FogColor: haze, _FarHaze: Array.from({ length: 256 }, () => haze).flat(), _Air: [sea._BenchHaze[1] ?? 0, sea._BenchHaze[0], 7000, 0] };
}

const placesOf = ['_SeaOrigin', '_SeaBedRect', '_CloudShadowRect', '_WakeRect', '_SeaStormsRect', '_CloudRegionRect'];

export function carriedFar(g, far, looked) {
  const out = { ...g };
  for (const name of placesOf) if (g[name]) out[name] = [Math.fround(g[name][0] + far[0]), Math.fround(g[name][1] + far[1]), ...g[name].slice(2)];
  const m = [...g.unity_ObjectToWorld];
  m[12] = Math.fround(m[12] + far[0]);
  m[14] = Math.fround(m[14] + far[1]);
  const eye = g._WorldSpaceCameraPos;
  return { ...out, unity_ObjectToWorld: m, ...looked([Math.fround(eye[0] + far[0]), eye[1], Math.fround(eye[2] + far[1])]) };
}

export function draw(v) {
  if (v.land && !v.beach) stoodByTheLand(v);
  const began = Date.now(), seconds = {};
  const folder = join(build, `run-${process.pid}`);
  const lap = (name, since) => (seconds[name] = (Date.now() - since) / 1000);
  mkdirSync(folder, { recursive: true });
  try {
    const t = tools();
    let since = Date.now();
    const beach = v.beach && beachMade(run, t, seaPlainBuilt(t), build, v.beach, v.seed, { ...v.stood, stage: v.stage, reefInLife: v.reefInLife });
    if (beach && v.at) v.stood = benchStands[v.at].stood(beach);
    if (beach) Object.assign(v, standing(beach, v.stood), { afloat: beach.globals._BenchAfloat.join(','), bedded: beach.folder });
    if (beach && v.facing !== undefined) v.yaw = v.facing;
    const lampRests = v.craft && lampAtRest(v.craft);
    if (lampRests) process.env.BENCH_USED_TO_THE_DARK = String(Number(process.env.BENCH_USED_TO_THE_DARK ?? 1) * lampRests.used);
    const skyFolder = skyInputs(t, { ...v, ...(v.darkNights !== undefined && { looks: `${v.looks},evening-light` }), ...(v.skyStill && { world: v.skyStill, eye: 1.7 }), weather: v.weather.split(',').filter((p) => p && !/^(wind|loose)=/.test(p)).join(',') });
    const sky = JSON.parse(readFileSync(join(skyFolder, 'inputs.json'), 'utf8')), keywords = [skyForm(sky), v.mountain && 'SKY_MOUNTAIN'].filter(Boolean).join('+'), spv = spvOf(keywords);
    if (v.mountain) {
      sky.textures._MountainGround = { dims: 2, width: v.mountain.side, height: v.mountain.side, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', file: 'mountain-ground.f32' };
      writeFileSync(join(skyFolder, 'mountain-ground.f32'), readFileSync(v.mountain.ground));
    }
    v.yaw = bearing(v.yaw, sky.globals);
    const sea = seaInputs(t, v, join(folder, 'sea'), skyFolder);
    lap('inputs', since);
    since = Date.now();
    const reflects = compiled(t, keywords);
    lap('compile', since);
    since = Date.now();
    const deepUnder = v.under && sea.globals._SeaUnder[0] === 1, seenSky = deepUnder ? { ...v, yaw: 0, pitch: 0, width: 64, height: 36 } : v;
    const behind = behindOf(t, reflects, spv, seenSky, sky, sea, skyFolder, folder);
    lap('sky', since);
    since = Date.now();

    const seq = new Steps(join(folder, 'sea'), spv, { ...sea.textures, _CloudRegion: 1, _CloudRegion2: 1, _StarTable: 1 });
    for (const [name, tex] of Object.entries(sea.textures)) seq.texture(name, { ...tex, data: new Float32Array(readFileSync(join(folder, 'sea', tex.file)).buffer.slice(0)) });
    for (const name of ['_CloudRegion', '_CloudRegion2', '_StarTable']) seq.texture(name, { ...sky.textures[name], path: join(skyFolder, sky.textures[name].file) });
    const kept = (file) => new Float32Array(new Uint8Array(readFileSync(join(behind.folder, file))).buffer);
    seq.texture('behind', vec4Picture(seenSky.width, seenSky.height, kept('sky.f32')));
    seq.texture('probe', vec4Picture(ProbeSide * ProbeLevels, ProbeSide, kept('probe.f32')));
    seq.texture('shadows', vec4Picture(ShadowTexels, ShadowTexels, kept('shadow.f32')));
    const cam = camera({ yaw: v.yaw, pitch: v.pitch, fov: v.fov, width: v.width, height: v.height });
    const sun = sea.globals._BenchSunLight.map((c) => c * behind.globals._CloudShadowHere);
    const wide = v.width * v.fine, high = v.height * v.fine;
    const land = v.land && landOf(seq, v, sea.globals._MainLightPosition.slice(0, 3), sea.globals._WorldSpaceCameraPos, cam.forward, !beach);
    if (beach) {
      const sand = landingSand(run, t, seaPlainBuilt(t), build);
      seq.texture('_LandingSand', sand);
      seq.texture('_LandingWhole', landingWhole(sand));
      seq.known.add('_LandingSand');
      seq.known.add('_LandingWhole');
    }
    const shore = beach && beachIn(seq, beach, { sun: sea.globals._MainLightPosition, eye: sea.globals._WorldSpaceCameraPos, forward: cam.forward, afloat: sea.globals._BenchAfloatHigh?.[0] ?? 0, look: v.sets._BeachLook?.[0] > 0, under: v.under });
    const g = { ...sky.globals, ...v.mountain?.globals, ...sea.globals, ...behind.globals, ...land?.globals, ...(v.landShades && land?.shades), ...shore?.globals, _MainLightColor: sun, ...lookOf(cam, sea.globals._WorldSpaceCameraPos, wide, high), ...eyeGlobals(cam, sea.globals._WorldSpaceCameraPos, wide, high), ...toneNumbers(readFileSync(join(scripts, 'Sky/ToneCurve.cs'), 'utf8')), ...(v.under && underGlobals(sea.globals, behind.globals)), ...v.sets };
    const stoodLamp = v.lampInHand ? carriedAt(sea.globals._WorldSpaceCameraPos, cam) : beach?.globals._BenchCayLamp?.[3] ? beach.globals._BenchCayLamp.slice(0, 3) : null;
    const cayLamp = stoodLamp && lampOnTheCay(stoodLamp, sea.globals._WorldSpaceCameraPos, cam.forward, v.lampInHand || /frame/.test(v.stage));
    const torch = v.torch && torchIn(cam, sea.globals._WorldSpaceCameraPos, v.torch), lamp = v.craft?.lamp && lampOf(v.craft, sea.globals, lampLifted(run, t, v.craft)), dimmed = torch ? torch.dim : lamp ? lamp.dim : cayLamp ? cayLamp.dim : 1;
    if (cayLamp) {
      Object.assign(g, cayLamp.globals);
      v.lights = [...(v.lights ?? []), cayLamp.point];
    }
    if (lamp) Object.assign(g, { _SeaLamp: [...lamp.at, lamp.bright] });
    if (torch) Object.assign(g, torch.globals, { _MainLightColor: g._MainLightColor.map((x) => x * dimmed) });
    const lit = Object.fromEntries(Object.entries(behind.globals).filter(([n]) => /^unity_SH/.test(n)).map(([n, row]) => [n, (g[n] ?? row).map((x) => x * v.ambient * dimmed)]));
    Object.assign(g, lit);

    if (shore && v.sets._BeachLook?.[0] > 0) g._Sand = shore.globals._BenchSandAfter;
    const sand = shore && v.sand && sandIn({ run, t, seq, beach, dll: seaPlainBuilt(t), folder, v, g });
    seq.lines.push('storage ping 256 256 3 1 4 clamp nearest', 'storage pong 256 256 3 1 4 clamp nearest');
    for (const i of [0, 1, 2]) seq.lines.push(`storage small${i} 256 256 1 9 4 repeat linear`);
    const side = sea.foam.side, layer = sea.foam.torn ? 'torn' : 'foam', channels = sea.foam.torn ? 4 : 2;
    const longer = sea.foam.torn && reflects.tornlong, coarse = side / 4;
    if (longer) for (const n of ['longWaves', 'longEvery']) seq.lines.push(`storage ${n} ${coarse} ${coarse} 1 1 4 clamp linear half`);
    const laidBy = (globals, into) => {
      if (longer) seq.compute('tornlong', reflects.tornlong, { globals, images: { _TornLongNext: 'longWaves', _TornLongEveryNext: 'longEvery' }, groups: [coarse / 8, coarse / 8, 1] });
      seq.compute(layer, reflects[layer], { globals, images: { _Prev: now, _TornPrev: now, _Next: into, _TornNext: into, _Small: 'small0', _TornLong: 'longWaves', _TornLongEvery: 'longEvery' }, groups: [side / 8, side / 8, 1] });
    };
    const lay = (globals) => laidBy(globals, next);
    let [now, next] = ['foamA', 'foamB'];
    const foamKey = createHash('sha1').update(JSON.stringify([sea.foam, v.still, Object.fromEntries(Object.entries(v.sets).filter(([n]) => n !== '_BeachLook')), compiledHash(spv, [...kernels.slice(0, 3).map(([n]) => n), layer, ...(sea.foam.torn && reflects.tornlong ? ['tornlong'] : [])].map((n) => `${n}.comp.spv`)), Object.fromEntries((reflects[layer].ubos ?? []).flatMap((u) => reflects[layer].types[u.type].members.map((m) => [m.name, g[m.name]])))])).digest('hex').slice(0, 16);
    const keptFoam = join(build, 'foam', `${foamKey}.f16`), foamKept = existsSync(keptFoam);
    if (foamKept) seq.texture('foamKept', { ...vec4Picture(side, side, Float32Array.from(halves(readFileSync(keptFoam)))), channels });
    else for (const n of ['A', 'B']) seq.lines.push(`storage foam${n} ${side} ${side} 1 1 ${channels} clamp linear half`);
    if (foamKept) {
      now = 'foamKept';
      smallWaves(seq, reflects, sea.foam.played ? { ...g, ...sea.foam.moments.at(-1), ...v.sets } : g, [0, 1, 2]);
    }
    else if (!sea.foam.played) smallWaves(seq, reflects, g, [0, 1, 2]);
    for (let n = 0; n < (foamKept ? 0 : sea.foam.steps); n++) {
      const moment = { ...g, ...sea.foam.moments[n], ...v.sets };
      if (sea.foam.played) smallWaves(seq, reflects, moment, n === sea.foam.steps - 1 ? [0, 1, 2] : [0]);
      lay(moment);
      [now, next] = [next, now];
    }
    const still = { ...g, _SeaWaveCount: 0, _Foaming: [g._Foaming[0], g._Foaming[1], 0, 1], _Fresh: [1, 0, 0, 0], _Drift: [0, 0, 0, 0], ...v.sets };
    for (let n = 0; n < (foamKept ? 0 : v.still); n++) {
      lay(still);
      [now, next] = [next, now];
    }
    if (v.count === 'sea') {
      countedShader(run, t, spv, layer, `${layer}.comp.spv`);
      seq.lines.push(`storage foamCounts ${side} ${side} 1 1 ${channels} clamp linear half`);
      const at = seq.lines.length;
      laidBy(sea.foam.played ? { ...g, ...sea.foam.moments.at(-1), ...v.sets } : g, 'foamCounts');
      for (let i = at; i < seq.lines.length; i++) seq.lines[i] = seq.lines[i].replace(`${layer}.comp.spv`, `${layer}-counted.comp.spv`);
      seq.lines.push('save foamCounts laid.f16');
    }
    let made = null;
    const wet = shore?.wash(reflects, g, sea.washed, (key) => keptIn(join(build, 'wet'), `${key}.f32`));
    if (shore) g._WetSandRect = shore.globals._WetSandRect;
    if (wet?.kept) seq.lines.push(`save ${wet.name} wet.f32`);
    const raft = sea.globals._BenchRaft?.[0] ?? 0, bed = sea.globals._BenchLand?.[0] ?? 0, wakeSide = 1024;
    const wakes = { _WakeTex: 'wake0', _WakeBurst: 'burst0' };
    if (raft) {
      const steps = sea.globals._BenchBoatWay[2];
      const key = createHash('sha1').update(JSON.stringify([v.sets._WakeStep3, compiledHash(spv, ['bodies.frag.spv', 'wake.frag.spv']), ...['_WakeRect', '_WakeStep', '_WakeStep2', '_WakeStep3', '_BenchBoat', '_BenchBoatWay'].map((n) => g[n])])).digest('hex').slice(0, 16);
      const keptWake = join(build, 'wake', key);
      if (existsSync(join(keptWake, 'burst.f32'))) {
        for (const n of ['wake', 'burst']) seq.texture(`${n}Kept`, { ...vec4Picture(wakeSide, wakeSide), path: join(keptWake, `${n}.f32`) });
        Object.assign(wakes, { _WakeTex: 'wakeKept', _WakeBurst: 'burstKept' });
      } else {
        for (const n of ['bodies', 'wake0', 'wake1', 'burst0', 'burst1']) seq.target(n, wakeSide, wakeSide);
        for (let n = 0; n < steps; n++) {
          const from = n % 2, to = 1 - from;
          seq.step('whole.vert.spv', 'bodies', reflects.bodies, { globals: { ...g, _BenchStep: n + 1 }, outputs: ['bodies'] });
          seq.step('wake.vert.spv', 'wake', reflects.wake, { globals: g, outputs: [`wake${to}`, `burst${to}`], images: { _WakePrev: `wake${from}`, _WakeBodies: 'bodies', _WakeBurstPrev: `burst${from}` } });
        }
        wakes._WakeTex = `wake${steps % 2}`;
        wakes._WakeBurst = `burst${steps % 2}`;
        seq.lines.push(`save wake${steps % 2} wake.f32`, `save burst${steps % 2} burst.f32`);
        made = keptWake;
      }
    } else for (const n of Object.keys(wakes)) delete wakes[n];
    seq.lines.push('mesh sea sea-vertices.bin sea-triangles.bin');
    if (raft) seq.lines.push('mesh raft raft-vertices.bin raft-triangles.bin');
    if (bed) seq.lines.push('mesh bed land-vertices.bin land-triangles.bin');
    for (const name of ['lit', 'graded', 'toned']) seq.target(name, wide, high);
    seq.lines.push(`depth deep ${wide} ${high}`);
    const backdrop = (into) => (deepUnder ? seq.step('ball.vert.spv', 'ball', reflects.ball, { globals: g, outputs: [into], images: { _SeaSmall0: 'small0', _SeaSmall1: 'small1' } })
      : seq.step('whole.vert.spv', 'behind', reflects.behind, { globals: g, outputs: [into], images: { _BenchBehind: 'behind' } }));
    const beside = (into, deep) => {
      for (const [mesh, count, ground] of [['raft', raft, 0], ['bed', bed, 1]])
        if (count) seq.step('near.vert.spv', 'near', reflects.near, { globals: { ...g, _BenchGround: ground }, outputs: [into], depth: deep, draw: { mesh, count } });
    };
    const metFile = join(folder, 'sea/crossing.json'), met = existsSync(metFile) ? JSON.parse(readFileSync(metFile, 'utf8')) : null;
    if (met) seq.lines.push('mesh met met-vertices.bin met-triangles.bin');
    const drawnMet = (into, deep) => met && seq.step('met.vert.spv', 'met', reflects.met, { globals: g, outputs: [into], depth: deep, draw: { mesh: 'met', count: met.met } });
    const drawnLand = (into, deep) => land && seq.step('land.vert.spv', 'land', reflects.land, { globals: g, outputs: [into], depth: deep, draw: land.draw, images: { ...land.images, _CloudShadowTex: 'shadows', _BenchProbe: 'probe' } });
    if (land) land.cast(reflects);
    const craft = v.craft && craftIn({ run, t, seq, craft: v.craft, globals: g, behind: { ...behind.globals, ...lit }, sun: sun.map((x) => x * dimmed), lamp, eye: sea.globals._WorldSpaceCameraPos, cam, width: wide, height: high });
    backdrop('lit');
    drawnLand('lit', 'deep');
    drawnMet('lit', 'deep');
    if ((land || v.under || craft || met) && !shore) {
      seq.target('solid', wide, high);
      seq.lines.push(`depth solidDeep ${wide} ${high}`);
      backdrop('solid');
      drawnLand('solid', 'solidDeep');
      drawnMet('solid', 'solidDeep');
      if (craft) craft.draw('solid', 'solidDeep');
      else if (v.under) beside('solid', 'solidDeep');
    }
    craft?.draw('lit', 'deep');
    if (shore) {
      const solid = { _CloudShadowTex: 'shadows', _SeaSmall0: 'small0', _SeaSmall1: 'small1', _WetSandTex: wet.name, _WetSandCells: wet.cells };
      shore.cast(reflects);
      seq.target('solid', wide, high);
      seq.lines.push(`depth solidDeep ${wide} ${high}`);
      backdrop('solid');
      drawnLand('solid', 'solidDeep');
      for (const [into, deep] of [['solid', 'solidDeep'], ['lit', 'deep']]) shore.draw(reflects, g, into, deep, solid, sand?.runs);
      if (!process.env.BENCH_RIVER_LAST) for (const [into, deep] of [['solid', 'solidDeep'], ['lit', 'deep']]) shore.river(reflects, g, into, deep, solid, cam);
      if (sand?.frames.length > 1) sandFilmed({ seq, reflects, shore, sand, g, images: solid, wide, high });
      shore.prints(reflects, g, 'lit', 'deep', 'solid');
      shore.smoke(reflects, g, 'lit', 'deep', 'solid');
    }
    const before = new Set(seq.missing), there = v.far ? carriedFar(g, v.far, (eye) => ({ _WorldSpaceCameraPos: eye, ...lookOf(cam, eye, wide, high), ...eyeGlobals(cam, eye, wide, high) })) : g;
    seq.unset.clear();
    const drawnBy = seaProgram(t, spv, seaKeywordOf(g), Boolean(shore || v.landShades), sea.globals._SeaFromHigh?.[0] > 0, stormSea || g._SeaChalkMilk?.[3] > 0 || g._SeaStreamRun?.[3] > 0, v.craft?.boat === 'ship', Boolean(land?.globals?._SeaWallsAt));
    if (v.count) {
      seq.countedSea = v.count === 'sea' ? drawnBy.name : v.count;
      countedShader(run, t, spv, seq.countedSea);
      seq.target('counts', wide, high);
      seq.lines.push(`depth countsDeep ${wide} ${high}`);
      if (v.lines) v.lined = lined(t, spv, seq.countedSea);
      for (const [i] of v.lined?.rounds.entries() ?? []) {
        seq.target(`round${i}`, wide, high);
        seq.lines.push(`depth round${i}Deep ${wide} ${high}`);
        shore?.draw(reflects, g, `round${i}`, `round${i}Deep`, { _CloudShadowTex: 'shadows', _SeaSmall0: 'small0', _SeaSmall1: 'small1', _WetSandTex: wet.name, _WetSandCells: wet.cells });
      }
      if (shore) shore.draw(reflects, g, 'counts', 'countsDeep', { _CloudShadowTex: 'shadows', _SeaSmall0: 'small0', _SeaSmall1: 'small1', _WetSandTex: wet.name, _WetSandCells: wet.cells });
    }
    if (!v.dry) for (const [frag, into, deep] of [[drawnBy.name, 'lit', 'deep'], ...(v.count === 'sea' ? [[drawnBy.name, 'counts', 'countsDeep'], ...(v.lined?.rounds.map((_, i) => [drawnBy.name, `round${i}`, `round${i}Deep`]) ?? [])] : [])]) seq.step(drawnBy.vert, frag, drawnBy.reflect, {
      globals: { ...there, ...fansLaid() }, outputs: [into], depth: deep, draw: { mesh: 'sea', count: sea.globals._BenchTriangles[0] },
      images: { _BenchProbe: 'probe', _CloudShadowTex: 'shadows', _SeaSmall0: 'small0', _SeaSmall1: 'small1', _SeaSmall2: 'small2', _SeaFoamTex: now, _CameraOpaqueTexture: land || shore || v.under || craft || met ? 'solid' : 'behind', ...wakes, ...craft?.images, ...(shore && shore.shadows), ...(v.landShades && land && { _BenchShadowNear: 'landcastNear', _BenchShadowFar: 'landcastFar' }), ...((land || shore || v.under || craft) && { _CameraDepthTexture: 'solidDeep' }) },
    });
    if (process.env.BENCH_RIVER_LAST) shore?.river(reflects, g, 'lit', 'deep', { _CloudShadowTex: 'shadows' }, cam);
    if (!craft) beside('lit', 'deep');
    land?.falls(reflects, g, 'lit', 'deep');
    runOffOver(seq, reflects, g, v, (2 * Math.tan((v.fov * Math.PI) / 360)) / high);
    if (g._WaterlineLook?.[3]) seq.step('waterline.vert.spv', 'waterline', reflects.waterline, { globals: g, outputs: ['lit'], images: { _BenchProbe: 'probe', _SeaSmall0: 'small0', _SeaSmall1: 'small1', _CameraOpaqueTexture: 'solid', _CameraDepthTexture: 'solidDeep' }, mix: true });
    const cs = readFileSync(join(seaShaders, '../Spray.cs'), 'utf8'), fade = sprayFades(cs, existsSync(join(seaShaders, '../SprayTorn.cs')) ? readFileSync(join(seaShaders, '../SprayTorn.cs'), 'utf8') : '');
    for (const { name, count } of sea.spray ?? []) {
      const kind = { puffs: 'spray-torn', veils: 'spray-torn', mist: 'spray-mist' }[name] ?? 'spray-round';
      seq.lines.push(`mesh ${name} ${name}-vertices.bin ${name}-triangles.bin`);
      seq.step(`${kind}.vert.spv`, kind, reflects[kind], { globals: { ...g, _NearFade: fade[name], unity_ObjectToWorld: [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1] }, outputs: ['lit'], depth: 'deep', draw: { mesh: name, count }, mix: true });
    }
    clothOver({ samplers, run, t, here, scripts, seq, land: v.land, sky, skyFolder, globals: g, into: 'lit', depth: 'deep' });
    if (sea.puffs.length) puffsOver({ run, t, here, scripts, spv, seq, sea, globals: g, into: 'lit', depth: 'deep' });
    if (v.craft?.lights || lamp || v.lights) drawnLights(seq, reflects, g, v.craft ?? { lights: v.lights }, lamp, sea.weather.significant);
    const unset = [...seq.unset].sort(), missing = [...seq.missing].filter((m) => !before.has(m)).sort();
    const seen = v.today ? cloudsToday({ run, t, seq, spv, sky, skyFolder, reflects, globals: g, clouds: join(behind.folder, 'clouds.f32'), wide, high, seen: [v.width, v.height], keyword: sky.keyword }) : v.mountain ? cloudsBefore({ run, t, seq, spv, sky, skyFolder, keywords, reflects, globals: g, cam, frames: v.frames, clouds: join(behind.folder, 'clouds.f32'), wide, high, seen: [v.width, v.height], counting: v.mountain.counting, told: Boolean(v.mountain.after), turning: v.mountain.turning && { ...v.mountain.turning, view: v, solid: (into, deep, camNow) => {
      seq.target(into, wide, high);
      seq.lines.push(`depth ${deep} ${wide} ${high}`);
      seq.step('land.vert.spv', 'land', reflects.land, { globals: { ...g, ...lookOf(camNow, sea.globals._WorldSpaceCameraPos, wide, high), ...eyeGlobals(camNow, sea.globals._WorldSpaceCameraPos, wide, high) }, outputs: [into], depth: deep, draw: land.draw, images: { ...land.images, _CloudShadowTex: 'shadows', _BenchProbe: 'probe' } });
    } } }) : 'lit';
    const graded = g._StormGrade[0] >= 1 / 255;
    if (graded) seq.step('grade.vert.spv', 'grade', reflects.grade, { globals: g, outputs: ['graded'], images: { _BlitTexture: seen } });
    const toned = g._NightEye?.[0] > 0 ? 'tone-night' : 'tone';
    seq.step(`${toned}.vert.spv`, toned, reflects[toned], { globals: g, outputs: ['toned'], images: { _BlitTexture: graded ? 'graded' : seen } });
    seq.lines.push('save toned toned.f32');
    if (v.count) seq.lines.push('save counts counts.f32');
    for (const [i] of v.lined?.rounds.entries() ?? []) seq.lines.push(`save round${i} round${i}.f32`);
    if (!foamKept) seq.lines.push(`save ${now} foam.f16`);
    lap('ready', since);
    since = Date.now();
    seq.run(t);
    lap('sea', since);
    const counts = v.count && saidOf(seq.read('counts.f32'), wide);
    v.mountain?.after?.(seq);
    if (v.count === 'sea') counts.laid = laidOf(halves(readFileSync(join(folder, 'sea/laid.f16'))), channels);
    if (v.lined) {
      const px = seq.read('counts.f32'), isDot = (i) => px[i * 4 + 3] === 1 && px[i * 4 + 2] === 0 && px[i * 4] >= 16, all = new Map();
      let dots = 0;
      v.lined.rounds.forEach((round, i) => {
        const seen = hitsIn(seq.read(`round${i}.f32`), round, isDot);
        dots = seen.dots;
        for (const [id, n] of seen.hits) all.set(id, n);
      });
      counts.lines = byLine(v.lined.blocks, all, dots);
      delete v.lined;
    }
    if (wet?.kept) writeFileSync(wet.kept, readFileSync(join(folder, 'sea/wet.f32')));
    if (made) {
      madeWhole(made, 'burst.f32', (into) => ['wake', 'burst'].forEach((n) => writeFileSync(join(into, `${n}.f32`), readFileSync(join(folder, 'sea', `${n}.f32`)))));
    }
    if (!foamKept) {
      mkdirSync(dirname(keptFoam), { recursive: true });
      writeFileSync(`${keptFoam}.${process.pid}`, readFileSync(join(folder, 'sea/foam.f16')));
      renameSync(`${keptFoam}.${process.pid}`, keptFoam);
    }
    mkdirSync(dirname(v.out), { recursive: true });
    const picture = (lit) => png(v.width, v.height, linearToRgb(shrunk(lit, wide, high, v.fine), v.width, v.height));
    if (sand?.frames.length > 1) sandKept({ seq, sand, v, picture });
    writeFileSync(v.out, picture(seq.read('toned.f32')));
    lap('all', began);
    const { width, height, ...view } = v;
    const report = {
      picture: v.out, ...(counts && { counts }), view: { ...view, size: [width, height] }, horizon: horizonRow(v.pitch, v.fov), weather: sea.weather, foam: { steps: sea.foam.steps, step: sea.foam.step, played: sea.foam.played, still: v.still, ...foamShares(halves(readFileSync(keptFoam)), channels) }, spray: Object.fromEntries((sea.spray ?? []).map(({ name, count }) => [name, count / 6])), skyKept: !!behind.kept, seconds,
      light: { sunWay: sea.globals._MainLightPosition, trueSun: sky.globals._TrueSun, sun, skyUp: lightToward(behind.globals, [0, 1, 0]), haze: behind.globals.unity_FogColor, throughCloud: behind.globals._CloudShadowHere },
      unset, texturesMissing: missing, skyUnset: [...new Set(behind.unset)].sort(),
    };
    writeFileSync(v.out.replace(/\.png$/, '.json'), JSON.stringify(report, null, 1) + '\n');
    return report;
  } finally {
    if (v.keep) console.log(`sea-bench: the run is kept in ${folder}`);
    else rmSync(folder, { recursive: true, force: true });
  }
}

export const looks = {
  noon: { hour: '12', weather: 'wind=2' },
  low: { hour: '17.4', weather: 'humidity=0.3,wind=2', yaw: 'sun' },
  overcast: { hour: '11', weather: 'humidity=0.9,overcast=1,mid=0.8,wind=2.5' },
  gale: { hour: '14', weather: 'humidity=0.9,overcast=0.8,mid=0.4,wind=4' },
};

export function options(args) {
  const rest = [...args], value = (name) => {
    const i = rest.indexOf(`--${name}`);
    if (i < 0) return undefined;
    if (i + 1 >= rest.length) throw new Error(`--${name} needs a value`);
    return rest.splice(i, 2)[1];
  };
  const keep = rest.indexOf('--keep') >= 0 && rest.splice(rest.indexOf('--keep'), 1).length > 0;
  const dry = rest.indexOf('--dry') >= 0 && rest.splice(rest.indexOf('--dry'), 1).length > 0;
  const sandStill = rest.indexOf('--sand-still') >= 0 && rest.splice(rest.indexOf('--sand-still'), 1).length > 0, sand = value('sand');
  const of = rest.indexOf('--count-of') >= 0 ? rest.splice(rest.indexOf('--count-of'), 2)[1] : null;
  const count = of ?? (rest.indexOf('--count') >= 0 && rest.splice(rest.indexOf('--count'), 1).length > 0 && 'sea');
  const lines = rest.indexOf('--lines') >= 0 && rest.splice(rest.indexOf('--lines'), 1).length > 0;
  const name = value('look'), look = name === undefined ? {} : looks[name];
  if (!look) throw new Error(`no look ${name}: one of ${Object.keys(looks).join(', ')}`);
  const sets = {};
  for (let s = value('set'); s; s = value('set')) sets[s.split('=')[0]] = s.split('=')[1].split(',').map(Number);
  const more = {};
  for (const name of ['fans', 'run-off', 'run-off-at', 'since']) value(name);
  for (const n of ['breeze', 'wind-to', 'foam-seconds', 'foam-step', 'torn', 'drifted', 'detail', 'glow', 'thick', 'boat', 'aboard', 'oar', 'bed', 'lee', 'wake-steps', 'spray', 'depth', 'since-up', 'clear', 'teal', 'wet-seconds', 'fog', 'puffs', 'craft-half', 'gust', 'crossing', 'crossing-bearing', 'crossing-metres', 'crossing-turn', 'isles']) {
    const x = value(n);
    if (x !== undefined) more[n] = x;
  }
  const [width, height] = (value('size') ?? '1280x720').split('x').map(Number);
  if (!(width > 0 && height > 0)) throw new Error('--size is <width>x<height>');
  const v = { width, height, keep, dry, count, sets, more };
  for (const [n, otherwise] of Object.entries({ seed: '1', world: '2400', x: '455.7', z: '372.2', eye: '1.7', hour: '12', weather: '', month: '', looks: 'all', yaw: '81', foam: 'played' })) v[n] = value(n) ?? look[n] ?? otherwise;
  for (const [n, otherwise] of Object.entries({ pitch: 0, fov: 60, frames: 48, still: 0, fine: 1, ambient: 1 })) v[n] = Number(value(n) ?? look[n] ?? otherwise);
  if (sand) v.sand = { wind: Number(sand), gusts: Number(value('gusts') ?? 0.286), frames: Number(value('frames-filmed') ?? 1), rate: Number(value('rate') ?? 10), still: sandStill };
  v.under = more.depth !== undefined;
  v.skyStill = value('sky-still');
  v.far = value('far')?.split(',').map(Number);
  v.probeStars = Number(value('probe-stars') ?? 0) > 0;
  const dark = value('dark-nights');
  if (dark !== undefined) v.darkNights = Number(dark) > 0;
  v.torch = value('torch')?.split(',').map(Number);
  v.lampInHand = Number(value('lamp-in-hand') ?? 0) > 0;
  v.beach = value('beach');
  v.stage = value('stage');
  v.lines = lines;
  v.at = value('at');
  if (v.at) {
    if (!benchStands[v.at]) throw new Error(`no place ${v.at}: one of ${Object.keys(benchStands).join(', ')}`);
    Object.assign(v, { beach: 'cay', pitch: benchStands[v.at].pitch, hour: args.includes('--hour') ? v.hour : '10', world: '60', weather: args.includes('--weather') ? v.weather : 'humidity=0.62,overcast=0.27,high=0.5,cirrus=1,storm=18@335:0.75,wind=2' });
    sets._BeachLook ??= [1, 0, 0, 0];
  }
  if (v.beach) {
    if (rest.includes('--yaw') || v.yaw === 'sun') v.facing = v.yaw;
    v.stood = Object.fromEntries(Object.entries({ along: 0, inland: 6, up: 1.6, face: 180 }).map(([n, otherwise]) => [n, Number(value(n) ?? otherwise)]));
    if (v.stood.face !== 180 || !v.facing) delete v.facing;
  }
  const craft = value('craft'), lights = value('lights');
  if (lights) v.lights = JSON.parse(lights);
  if (craft) {
    const [file, name] = craft.split('#'), asked = craftAsked(resolve(file), name), said = asked.craft;
    Object.assign(more, asked.options, said.more);
    Object.assign(v, { craft: said, x: v.x, z: v.z, eye: asked.options.eye, yaw: asked.yaw, pitch: asked.pitch, fov: said.fov ?? v.fov, hour: said.hour ?? v.hour, weather: said.weather ?? v.weather, month: said.month ?? v.month, world: said.world ?? v.world });
    delete more.eye;
  }
  const asked = looksOf(v.looks);
  v.shadeKept = Number(value('shade-kept') ?? shadeKeptBy(v.looks));
  v.looks = asked.sky + (stormSea ? ',storm-on-the-sea' : '');
  if (asked.sea.includes('sea-blue')) sets._SeaBlue ??= [1];
  if (asked.sea.includes('foam-torn')) more.torn ??= '1';
  if (asked.sea.includes('under-clear') && v.under) more.clear ??= '1';
  v.reefInLife = more.clear === undefined ? asked.sea.includes('under-clear') : Number(more.clear) > 0;
  if (v.reefInLife) sets._ReefAsInLife ??= [1];
  if (asked.sea.includes('sea-glow')) more.glow ??= '1';
  const land = value('land');
  if (land) v.land = resolve(land);
  v.out = resolve(value('out') ?? join(build, 'sea.png'));
  if (stormSea) {
    more['storm-sea'] = '1';
    if (rest.includes('--storm-sea')) rest.splice(rest.indexOf('--storm-sea'), 1);
  }
  for (const word of ['--many-stars', '--over-dirt']) if (rest.includes(word)) rest.splice(rest.indexOf(word), 1);
  if (rest.length) throw new Error(`no option ${rest[0]}`);
  return v;
}

const usage = `usage, from the repository's root:
  node tools/sea-bench/bench.mjs draw --out <file.png> [--look noon|low|overcast|gale] [--hour 12] [--weather wind=4 | humidity=0.8,overcast=0.8]
       [--looks all|none|cloud-fluff,sea-blue] [--yaw 81|sun|moon|moon+90] [--month 0.5] [--pitch 0] [--fov 60] [--eye 1.7] [--x 455.7] [--z 372.2] [--seed 1] [--world 2400] [--size 1280x720] [--wind-to 60]
       [--foam played|held] [--foam-seconds 20] [--foam-step 0.1] [--still 0] [--breeze 1] [--shade-kept 0] [--spray 1 (2: as without -foam-torn)] [--puffs smoke|cap|both] [--ambient 1] [--dark-nights 0|1] [--torch 0.35,-0.1,0.6] [--set _Name=a,b,c ...] [--keep]
       [--far 120000,0 (the same sea with the eye and all of it carried so far off, metres east and north)] [--fine 2] [--land <folder made by e1625 land>, which says the eye]
  node tools/sea-bench/bench.mjs compare <ours.png> <golden.jpg> <out.jpg> [--from <share from the top>] [--without left,top,right,bottom ...]`;

export function compare(args) {
  const [ours, golden, out] = args;
  if (!ours || !golden || !out) throw new Error(usage);
  const all = (name) => args.flatMap((a, i) => (a === `--${name}` ? [args[i + 1]] : []));
  mkdirSync(dirname(resolve(out)), { recursive: true });
  return JSON.parse(run('python3', [join(here, 'sea-beside.py'), ours, golden, out, all('from')[0] ?? '0.55', JSON.stringify(all('without').map((b) => b.split(',').map(Number)))], process.env));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, ...rest] = process.argv.slice(2);
  try {
    if (what === 'draw') {
      const r = draw(options(rest)), s = r.seconds;
      console.log(`sea-bench: ${r.picture} in ${s.all.toFixed(1)} s (shaders ${s.compile.toFixed(1)}, inputs ${s.inputs.toFixed(1)}, sky ${s.sky.toFixed(1)}${r.skyKept ? ' kept' : ''}, sea ${(s.ready + s.sea).toFixed(1)})`);
      if (r.counts) console.log(`sea-bench: counted: ${(r.counts.share * 100).toFixed(0)}% of the picture, ${r.counts.sums.toFixed(0)} sums and ${r.counts.reads.toFixed(1)} reads a dot (99 in a hundred under ${r.counts.worst.toFixed(0)})`);
      if (r.counts?.laid) console.log(`sea-bench: laying the foam: ${r.counts.laid.sums.toFixed(0)} sums and ${r.counts.laid.reads.toFixed(1)} reads a texel, ${(r.counts.laid.all / 1e6).toFixed(0)} million sums a step`);
      console.log(`sea-bench: the sea ${JSON.stringify(r.weather)}`);
      console.log(`sea-bench: foam round the eye: thick ${(100 * r.foam.thick).toFixed(1)}%, thin or more ${(100 * r.foam.thin).toFixed(1)}%, mean ${r.foam.mean.toFixed(3)}`);
      console.log(`sea-bench: globals the sea reads and nothing set (left 0): ${r.unset.join(', ') || 'none'}`);
      console.log(`sea-bench: textures the sea reads and nothing made (left black): ${r.texturesMissing.join(', ') || 'none'}`);
    } else if (what === 'compare') console.log(JSON.stringify(compare(rest)));
    else throw new Error(usage);
  } catch (e) {
    console.error(`sea-bench: ${e.message}`);
    process.exit(1);
  }
}
