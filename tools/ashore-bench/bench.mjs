// A made island pictured from eye height without Unity: raised by the game's own raising steps (Laid/), its ground, rocks, grass, plants and trees drawn by the game's own shaders (Land.shader, Grass.shader, ForestTree.shader as they stand) on a software Vulkan driver through the sky bench's host, under the sky and the light the sky bench makes, with the game's tone curve; and sheets of pictures side by side. Usage: tools/ashore-bench/README.md.
import { sampledCut } from '../lib/cut-leaf.mjs';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Sequence, compile as compileSky, inputs, nightSaid, run, skyBegun, skyPasses, tools } from '../sky-bench/bench.mjs';
import { camera, linearToRgb, passProgram, png, toneNumbers } from '../sky-bench/lib.mjs';
import { basis, seenFrom, seenFromSun } from '../kit-bench/lib.mjs';
import { torchIn } from '../sea-bench/bench.mjs';
import { landingWhole, landingSand } from '../sea-bench/landing-sand.mjs';
import { harmonicsOf, filmOptions, options, shadowBox } from './lib.mjs';
import { blocksOf, byLine, hitsIn, marked, roundsOf } from './lines.mjs';
import { countedShader, saidOf, wholeOf, talliedOf, tallySaid } from './counting.mjs';
import { Empty, blackened, holesIn } from './holes.mjs';
import { Lit, lightSaid, litText } from './lit.mjs';
import { Dam, damPasses } from './dam.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const root = resolve(here, '../..');
const scripts = process.env.ASHORE_BENCH_SCRIPTS ?? join(root, 'unity/Assets/Boat/Scripts');
const build = process.env.ASHORE_BENCH_BUILD ?? join(here, 'build');
const GrassLayers = process.env.BENCH_GRASS_LAYERS?.split(',').map(Number);
const layersOf = (o) => (GrassLayers ?? Array.from({ length: o.few ? 4 : 8 }, (_, k) => k + 1)).filter((s) => !o.grassMap || s % 2 === 0);
const Fine = 2, ShadowSize = 4096, ShadowFrom = 42, ShadowTo = 50, FaceSize = 1280, EyesAtOnce = 10;
const Beast = { _BonesEach: 41, _BarColour: [0.3, 0.29, 0.27, 1], _FleckColour: [1.75, 1.65, 1.35, 1] };
const FacedFrom = { ...Object.fromEntries(['Old', 'Dark', 'Fresh', 'Soft', 'Turf', 'Laid', 'Bedded', 'Parted', 'Lined', 'Watered'].map((k) => [`_Faced${k}`, `_Rock${k}`])), _FacedLow: '_RockFlowsLow', _FacedHigh: '_RockFlowsHigh', _FacedWay: '_RockFlowsWay' };
const shaderFolders = ['Look', 'Land', 'Far', 'Air', 'World', 'Light', 'Faces', 'Paths', 'Sea', 'Sky', 'Legend/Drawn', 'Legend/Shown', 'Materials', 'CastleIsle/Shown', 'DamIsle/Shown'].map((m) => join(scripts, m, 'Shaders'));

const newest = (folder) => readdirSync(folder, { withFileTypes: true }).reduce((most, f) => {
  if (['bin', 'obj', 'build'].includes(f.name)) return most;
  const p = join(folder, f.name);
  return Math.max(most, f.isDirectory() ? newest(p) : statSync(p).mtimeMs);
}, 0);

const CornerShade = { strength: 0.4, reach: 0.8 }, cornersShown = (o) => process.env.BENCH_NO_CORNERS !== '1' && !o.count && !o.light && !o.tally;
const farOf = '\nfloat4 FarFrag(Varyings input) : SV_Target { return float4(distance(input.positionWS, _WorldSpaceCameraPos), 0.0, 0.0, 1.0); }\n';
const passes = [
  ['land', 'Land/Shaders/Land.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['landworn', 'Land/Shaders/Land.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'ROCK_WORN']],
  ['landfoot', 'Land/Shaders/Land.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'GROUND_UNDERFOOT']],
  ['landstream', 'Land/Shaders/Land.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'GROUND_UNDERFOOT', 'GRAVEL_STREAMS']],
  ['landstreamwas', 'Land/Shaders/Land.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'GROUND_UNDERFOOT']],
  ['landleft', 'Land/Shaders/Land.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'GROUND_UNDERFOOT', 'LAND_LEFT']],
  ['landfaced', 'Land/Shaders/Land.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'LAND_FACED']],
  ['landfacedfoot', 'Land/Shaders/Land.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'GROUND_UNDERFOOT', 'LAND_FACED']],
  ['landaway', 'Land/Shaders/Land.shader', 0, ['_MAIN_LIGHT_SHADOWS'], farOf],
  ['landshadow', 'Land/Shaders/Land.shader', 1, []],
  ['tree', 'Look/Shaders/ForestTree.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['treeshadow', 'Look/Shaders/ForestTree.shader', 1, []],
  ['cut', 'Look/Shaders/CutLeaf.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'CUT_STOOD', 'LEAF_LIT']],
  ['palm', 'Look/Shaders/CutLeaf.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'CUT_PALM', 'LEAF_LIT']],
  ['palmshadow', 'Look/Shaders/CutLeaf.shader', 1, ['CUT_PALM']],
  ['cutshadow', 'Look/Shaders/CutLeaf.shader', 1, ['CUT_STOOD']],
  ['paving', 'Materials/Shaders/Paving.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_PAVING_DEEP']],
  ['pavingflat', 'Materials/Shaders/Paving.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['pavingcut', 'Materials/Shaders/Paving.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_PAVING_DEEP', '_PAVING_COURSED']],
  ['grass', 'Look/Shaders/Grass.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['grassstream', 'Look/Shaders/Grass.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'GROUND_UNDERFOOT', 'GRAVEL_STREAMS']],
  ['grassfoot', 'Look/Shaders/Grass.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'GROUND_UNDERFOOT']],
  ['grassmapped', 'Look/Shaders/Grass.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'GROUND_UNDERFOOT', 'GRASS_MAPPED']],
  ['grassplainmapped', 'Look/Shaders/Grass.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'GRASS_MAPPED']],
  ['grassground', 'Look/Shaders/Grass.shader', 1, ['GROUND_UNDERFOOT']],
  ['grassstreamground', 'Look/Shaders/Grass.shader', 1, ['GROUND_UNDERFOOT', 'GRAVEL_STREAMS']],
  ['grassplainground', 'Look/Shaders/Grass.shader', 1, []],
  ['grassfar', 'Look/Shaders/Grass.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'GROUND_UNDERFOOT'], farOf],
  ['ashore', 'Look/Shaders/Ashore.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['ashoreshadow', 'Look/Shaders/Ashore.shader', 1, []],
  ['beast', 'Legend/Drawn/Shaders/Beast.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['beastshadow', 'Legend/Drawn/Shaders/Beast.shader', 1, []],
  ['marks', 'Legend/Shown/Shaders/GroundMarks.shader', 0, []],
  ['gorge', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_GORGE']],
  ['cliff', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['clifflayers', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_LAYERS']],
  ['cliffcalm', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_CALM']],
  ['cliffmasses', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_MASSES']],
  ['gorgemasses', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_GMASSES']],
  ['clifflayersgrit', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_LAYERS', '_HEAP_GRIT']],
  ['cliffmassesgrit', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_MASSES', '_HEAP_GRIT']],
  ['cliffflowsgrit', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_FLOWS', '_HEAP_GRIT']],
  ['cliffcalmgrit', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_CALM', '_HEAP_GRIT']],
  ['cliffgrit', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_HEAP_GRIT']],
  ['cliffflows', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_FLOWS']],
  ['clifffeet', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_FEET']],
  ['clifflayersfeet', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_FEET_LAYERS']],
  ['gorgeshadow', 'Land/Shaders/BrokenCliff.shader', 1, []],
  ['things', 'Land/Shaders/GorgeThings.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['thingsshadow', 'Land/Shaders/GorgeThings.shader', 1, []],
  ['gorgewater', 'Land/Shaders/GorgeWater.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['falls', 'Land/Shaders/GorgeFalls.shader', 0, []],
  ['fallswater', 'Land/Shaders/FallsWater.shader', 0, []],
  ['fallsmist', 'Land/Shaders/FallsMist.shader', 0, []],
  ['plankthings', 'Land/Shaders/PlankThings.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['plankthingsshadow', 'Land/Shaders/PlankThings.shader', 1, []],
  ['riverthings', 'Land/Shaders/RiverThings.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['riversprayed', 'Land/Shaders/RiverThings.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_RIVER_SPRAYED']],
  ['pathsteps', 'Land/Shaders/PathSteps.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['pathstepsshadow', 'Land/Shaders/PathSteps.shader', 1, []],
  ['riverthingsshadow', 'Land/Shaders/RiverThings.shader', 1, []],
  ['riverwater', 'Land/Shaders/RiverWater.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['riverfall', 'Land/Shaders/RiverWater.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_RIVER_FALL']],
  ['lakewater', 'Land/Shaders/LakeWater.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['rivertorn', 'Land/Shaders/RiverWater.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_RIVER_TORN']],
  ['riverbrown', 'Land/Shaders/RiverWater.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_RIVER_BROWN']],
  ['rivergreat', 'Land/Shaders/RiverWater.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_RIVER_GREAT']],
  ['riverhollowed', 'Land/Shaders/RiverThings.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_RIVER_HOLLOWED']],
  ['riverpool', 'Land/Shaders/RiverWater.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_RIVER_POOL']],
  ['runoff', 'Land/Shaders/RunOff.shader', 0, []],
  ['fallrock', 'Land/Shaders/FallRock.shader', 0, ['_MAIN_LIGHT_SHADOWS']],
  ['fallbed', 'Land/Shaders/FallRock.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_BED']],
  ['fallsheet', 'Land/Shaders/GorgeFalls.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_HOME_FALL']],
  ['fallwater', 'Land/Shaders/GorgeWater.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_HOME_FALL']],
  ['oldfall', 'Land/Shaders/FallsWater.shader', 0, []],
  ['oldmist', 'Land/Shaders/FallsMist.shader', 0, []],
  ['fallmist', 'Land/Shaders/FallsMist.shader', 0, ['_HOME_FALL']],
  ['farisland', 'Far/Shaders/FarIsland.shader', 0, []],
  ['tone', 'Sky/Shaders/ToneCurve.shader', 0, []],
  ['tone-night', 'Sky/Shaders/ToneCurve.shader', 0, ['NIGHT_EYE']],
  ['darkgorge', 'Land/Shaders/BrokenCliff.shader', 0, ['_MAIN_LIGHT_SHADOWS', '_ROCK_GORGE', 'DARK_PLACES']],
  ['darkthings', 'Land/Shaders/GorgeThings.shader', 0, ['_MAIN_LIGHT_SHADOWS', 'DARK_PLACES']],
  ['darktone', 'Sky/Shaders/ToneCurve.shader', 0, ['DARK_PLACES']],
  ...damPasses,
];

export function compiled(t) {
  const out = join(build, 'spv'), stamp = join(out, 'reflects.json');
  const since = Math.max(...shaderFolders.map(newest), newest(join(here, 'include')), statSync(join(here, 'around.hlsl')).mtimeMs, statSync(join(here, 'lamps.hlsl')).mtimeMs, statSync(join(here, 'lit.mjs')).mtimeMs, statSync(fileURLToPath(import.meta.url)).mtimeMs);
  if (existsSync(stamp) && statSync(stamp).mtimeMs > since) return JSON.parse(readFileSync(stamp, 'utf8'));
  mkdirSync(out, { recursive: true });
  const only = process.env.BENCH_ONLY && existsSync(stamp) ? new RegExp(process.env.BENCH_ONLY) : null, reflects = only ? JSON.parse(readFileSync(stamp, 'utf8')) : {};
  const dxc = (src, stage, entry, name, include) => {
    run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-fvk-auto-shift-bindings', ...(/^dam/.test(name) ? ['-fvk-use-dx-position-w'] : []), '-T', `${stage}_6_0`, '-E', entry, ...include.flatMap((i) => ['-I', i]), src, '-Fo', join(out, name)], t.env);
    return JSON.parse(run(t.cross, [join(out, name), '--reflect'], t.env));
  };
  for (const [name, file, index, words, more = ''] of passes.filter((p) => !only || only.test(p[0]))) {
    const folder = dirname(join(scripts, file)), src = join(out, `${name}.hlsl`);
    const p = passProgram(readFileSync(join(scripts, file), 'utf8'), index);
    writeFileSync(src, [...words, ...(/^(land|grass)/.test(name) && !more && words.includes('_MAIN_LIGHT_SHADOWS') ? ['_SCREEN_SPACE_OCCLUSION'] : [])].map((w) => `#define ${w}\n`).join('') + (['cut', 'palm', 'damcut'].includes(name) ? sampledCut(p.text) : p.text) + more);
    const include = [...(/^dam/.test(name) ? [join(here, 'include-dam')] : []), /tone/.test(name) ? join(here, '../sky-bench/include') : join(here, 'include'), folder, join(here, '../sky-bench/include')];
    reflects[name] = { vert: dxc(src, 'vs', p.vertex, `${name}.vert.spv`, include), frag: dxc(src, 'ps', more ? 'FarFrag' : p.fragment, `${name}.frag.spv`, include) };
    if (!Lit[name]) continue;
    writeFileSync(join(out, `${name}-lit.hlsl`), litText(name, readFileSync(src, 'utf8')));
    reflects[name].lit = { vert: dxc(join(out, `${name}-lit.hlsl`), 'vs', p.vertex, `${name}-lit.vert.spv`, include), frag: dxc(join(out, `${name}-lit.hlsl`), 'ps', p.fragment, `${name}-lit.frag.spv`, include) };
  }
  if (only) {
    writeFileSync(stamp, JSON.stringify(reflects));
    return reflects;
  }
  const around = join(here, 'around.hlsl'), include = [join(here, 'include'), join(scripts, 'Air/Shaders')];
  for (const [name, vert, frag] of [['sky', 'SkyVert', 'SkyFrag'], ['sea', 'SeaVert', 'SeaFrag'], ['thing', 'ThingVert', 'ThingFrag'], ['taken', 'TakenVert', 'TakenFrag']])
    reflects[name] = { vert: dxc(around, 'vs', vert, `${name}.vert.spv`, include), frag: dxc(around, 'ps', frag, `${name}.frag.spv`, include) };
  for (const [name, vert, frag] of [['lampthing', 'LampThingVert', 'LampFrag'], ['lamppaving', 'LampPavingVert', 'LampFrag'], ['lampglow', 'LampGlowVert', 'LampGlowFrag'], ['stuff', 'StuffVert', 'StuffFrag'], ['stuffshadow', 'StuffShadowVert', 'StuffShadowFrag']])
    reflects[name] = { vert: dxc(join(here, 'lamps.hlsl'), 'vs', vert, `${name}.vert.spv`, include), frag: dxc(join(here, 'lamps.hlsl'), 'ps', frag, `${name}.frag.spv`, include) };
  writeFileSync(stamp, JSON.stringify(reflects));
  return reflects;
}

const saidPlayed = (p) => {
  const all = Object.entries(p.played), sum = (k) => all.reduce((s, [, v]) => s + v[k], 0);
  return `as the game draws it, ${p.eye}: plants ${(sum(0) / 1000).toFixed(0)} thousand triangles in ${sum(1)} draws, ${sum(2)} trees as pictures; the cliffs ${(p.rock[0] / 1000).toFixed(0)} thousand in ${p.rock[1]}; ${all.slice(0, 14).map(([k, v]) => `${k} ${(v[0] / 1000).toFixed(1)}/${v[1]}`).join(', ')}`;
};

const lights = new Map();
export function lightFrom(sky) {
  if (lights.has(sky.file)) return lights.get(sky.file);
  const bytes = readFileSync(sky.file), px = new Float32Array(bytes.buffer, bytes.byteOffset, bytes.length / 4);
  const toward = ([x, y, z]) => {
    const [ax, az] = [Math.abs(x), Math.abs(z)];
    const [face, u, v] = y > Math.max(ax, az) ? [4, x / y, -z / y] : az >= ax ? [z > 0 ? 0 : 2, x / z, y / az] : [x > 0 ? 1 : 3, -z / x, y / ax];
    const at = (t) => Math.min(FaceSize - 1, Math.max(0, Math.floor((t * 0.5 + 0.5) * FaceSize))), i = (at(-v) * FaceSize * 5 + face * FaceSize + at(u)) * 4;
    return [px[i], px[i + 1], px[i + 2]];
  };
  const made = harmonicsOf(toward, { shade: sky.landShade, kept: (sky.landKept.length ? sky.landKept[0] : sky.landKept) > 0.5 });
  lights.set(sky.file, made);
  return made;
}

export function dllOf(t) {
  const dll = join(build, 'laid/ashorelaid.dll');
  const since = Math.max(newest(join(here, 'Laid')), newest(scripts), newest(join(root, 'core/UnityMath')));
  if (!existsSync(dll) || statSync(dll).mtimeMs < since) {
    run(t.dotnet, ['build', join(here, 'Laid'), '-c', 'Release', '-o', join(build, 'laid')], t.env);
    writeFileSync(dll, readFileSync(dll));
  }
  return dll;
}

function linesSaid(seq, t, name, e, px) {
  const spv = join(build, 'spv'), [, file, , words] = passes.find((p) => p[0] === name), include = [join(here, 'include'), dirname(join(scripts, file)), join(here, '../sky-bench/include')], lined = join(spv, `${name}-lined.frag.spv`);
  const entry = passProgram(readFileSync(join(scripts, file), 'utf8'), passes.find((p) => p[0] === name)[2]).fragment;
  run(t.dxc, ['-HV', '2018', '-spirv', '-fspv-debug=line', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-fvk-auto-shift-bindings', '-T', 'ps_6_0', '-E', entry, ...include.flatMap((i) => ['-I', i]), join(spv, `${name}.hlsl`), '-Fo', lined], t.env);
  const { text, blocks } = blocksOf(run('spirv-dis', ['--raw-id', lined], t.env)), rounds = roundsOf(blocks), isDot = (i) => px[i * 4 + 3] === 1 && px[i * 4 + 2] === 0 && px[i * 4] >= 16, all = new Map();
  let dots = 0;
  for (const round of rounds) {
    writeFileSync(join(spv, `${name}-round.txt`), marked(text, round).replace(/^\s*OpDemoteToHelperInvocation\w*$/gm, ''));
    run('spirv-as', ['--target-env', 'vulkan1.0', join(spv, `${name}-round.txt`), '-o', join(spv, `${name}-counted.frag.spv`)], t.env);
    seq.run(t);
    const seen = hitsIn(seq.read(`${e.shown}.f32`), round, isDot);
    dots = seen.dots;
    for (const [id, n] of seen.hits) all.set(id, n);
  }
  return byLine(blocks, all, dots).slice(0, 400).map((l) => `LINE ${l.at} ${l.sums.toFixed(1)} ${l.reads.toFixed(2)} ${l.run.toFixed(2)} ${words.length}`).join('\n');
}

function laidIsland(t, o, folder) {
  const kept = o.laid && existsSync(join(folder, 'scene.json')), whole = () => JSON.parse(readFileSync(join(folder, 'scene.json'), 'utf8'));
  if (kept && !o.refar && !o.dam) return whole();
  const dll = dllOf(t);
  if (kept && o.dam) {
    run(t.dotnet, [dll, 'dam-again', folder, whole().eyes.map((e) => e.name).join(','), String(o.fov), String(o.size[0] / o.size[1]), o.dam], t.env);
    return whole();
  }
  if (kept) {
    console.log(run(t.dotnet, [dll, 'far', folder, String(o.seed), String(o.key), '0', ...(o.plants ? ['--plants'] : [])], t.env).trim());
    return whole();
  }
  const told = run(t.dotnet, [dll, o.shot ? 'film' : 'lay', folder, o.seed, o.key, o.shot ?? o.eyes.join(','), ...(o.shot ? ['--from', o.from, '--frames', o.frames, '--passing', o.passing] : []), '--fov', o.fov, '--aspect', o.size[0] / o.size[1], '--wind', o.wind, '--clock', o.clock, '--hour', o.hour, '--animals', o.animals || 'none', '--beasts', o.beasts || 'none', '--look', o.look || 'none', '--dam', o.dam || 'none', '--paving', o.paving || 'none', '--dials', o.dials || 'none', '--city', o.city || 'none', '--recipe', o.recipe || 'none', ...(o.city ? ['-town-nights'] : []), ...(['lived', 'paved'].includes(o.city) && !process.env.BENCH_RIBBONS ? ['-paved-streets'] : []), ...(o.houses ? ['-chalk-houses', '-city-houses-whole'] : []), ...(o.clothes ? ['-city-clothes'] : []), ...(o.cityRains ? ['-city-rains'] : []), ...(o.landFirst ? ['-land-first'] : []), ...(o.oldLand ? ['-old-land'] : []), ...(o.layers ? ['--layers'] : []), ...(o.feet ? ['-cliff-feet'] : []), ...(o.torn ? ['-torn-falls'] : []), ...(o.great ? ['-great-fall'] : []), ...(o.cityRock ? ['-city-rock'] : []), ...(o.onItsHill ? ['-city-on-its-hill'] : []), ...(o.heaps ? ['-real-heaps'] : []), ...(o.planks ? ['--planks'] : []), ...(o.pathSteps ? ['--path-steps'] : []), ...(o.ledgesPass ? ['-ledges-pass'] : []), ...(o.noColumns || o.somewhere ? ['-no-columns', ...(o.somewhere ? ['somewhere'] : [])] : []), ...(o.again ? ['--again'] : []), ...(o.lifeFirst ? ['-life-first'] : []), ...(o.valleyRock ? [`-valley-rock-${o.valleyRock}`] : []), ...(o.gravelStreams ? ['-gravel-streams'] : []), '--day', o.day, '--rate', o.rate, '--leaf', o.leaf, ...(o.rained ? ['--rained', o.rained, '--rained-side', o.rainedSide] : []), '--sun-up', o.sun[1], '--sun-x', o.sun[0], '--sun-z', o.sun[2], '--film', o.film || '1', '--crew', o.crew || 'none', ...(o.plants ? ['--plants'] : []), ...(o.cut ? ['--cut-leaves'] : []), ...(o.fall ? ['--home-fall'] : []), ...(o.truly ? ['-true-size'] : []), ...(o.was ? ['--was'] : []), ...(o.whole ? ['--whole'] : []), ...(o.gorge ? ['--gorge'] : []), ...(o.river ? ['--river'] : []), ...(o.worn ? ['--worn'] : []), ...(o.layers ? ['--layers'] : []), ...(o.dark ? ['--dark'] : []), ...(o.cliffs ? ['--cliffs'] : []), ...(o.shown ? ['--shown'] : []), ...(o.trodden ? ['--trodden'] : []), ...(o.underfoot ? ['--underfoot'] : [])].map(String), t.env);
  if (process.env.BENCH_FEET_COUNT === '1') console.log(told.split('\n').filter((l) => /^(feet|foot|surf|fall)/.test(l)).join('\n'));
  if (String(o.key).startsWith('dirt') || o.beasts || o.gorge || o.city || o.paving || String(o.key).startsWith('hulks')) console.log(told.trim());
  return JSON.parse(readFileSync(join(folder, 'scene.json'), 'utf8'));
}

export function skyOf(t, o) {
  const [x, z] = (o.spot ?? '0,0').split(','), when = o.world && o.world !== '2400' ? `w${o.world}-${x}_${z}-` : '';
  const name = `${process.env.BENCH_AS_PLAYED === '1' ? 'played-' : ''}${nightSaid()}${when}h${o.hour}-${(o.weather || 'own').replace(/[^a-z0-9.]+/gi, '_')}${o.looks ? `-${o.looks.replace(/[^a-z0-9]+/gi, '_')}` : ''}${o.month ? `-m${o.month}` : ''}`, kept = join(build, 'skies', name);
  if (existsSync(join(kept, 'light.json'))) return { file: join(kept, 'faces.f32'), ...JSON.parse(readFileSync(join(kept, 'light.json'), 'utf8')) };
  mkdirSync(kept, { recursive: true });
  const folder = inputs(t, { seed: String(o.seed ?? 1), world: o.world ?? '2400', hour: o.hour, x, z, eye: '1.7', weather: o.weather, looks: o.looks, month: o.month ?? '' });
  const given = JSON.parse(readFileSync(join(folder, 'inputs.json'), 'utf8'));
  const reflects = compileSky(t);
  const seq = skyBegun(new Sequence(join(kept, 'run'), join(here, '../sky-bench/build')), given.textures, folder);
  const base = { ...given.globals, ...toneNumbers(readFileSync(join(scripts, 'Sky/ToneCurve.cs'), 'utf8')) };
  const faces = [[0, 0], [90, 0], [180, 0], [270, 0], [0, 90]];
  const all = new Float32Array(FaceSize * 5 * FaceSize * 4);
  faces.forEach(([yaw, pitch], i) => {
    const cam = camera({ yaw, pitch, fov: 90, width: FaceSize, height: FaceSize });
    const one = i ? skyBegun(new Sequence(join(kept, 'run'), join(here, '../sky-bench/build')), given.textures, folder) : seq;
    skyPasses(one, reflects, { base, sets: {}, cam, width: FaceSize, height: FaceSize, frames: 24, direct: false });
    one.lines.push('save sky sky.f32');
    one.run(t);
    const px = one.read('sky.f32');
    for (let y = 0; y < FaceSize; y++) all.set(px.subarray(y * FaceSize * 4, (y + 1) * FaceSize * 4), (y * FaceSize * 5 + i * FaceSize) * 4);
  });
  const g = given.globals;
  const light = { sun: g._SunDirection, sunLight: g._SunColor, top: g._AmbientTop, bottom: g._AmbientBottom, haze: g._FarHaze, fog: g.unity_FogColor, dim: g._SunDim, landSun: g._LandSun, lowSun: g._LowSun, landShade: g._LandShade, landKept: g._LandShadeKept, trueSun: g._TrueSun, ...(process.env.BENCH_NIGHT_EYE === '1' && { nightEye: g._NightEye, nightKept: g._BenchNightKept[0] }) };
  writeFileSync(join(kept, 'faces.f32'), Buffer.from(all.buffer));
  writeFileSync(join(kept, 'light.json'), JSON.stringify(light));
  rmSync(join(kept, 'run'), { recursive: true });
  return { file: join(kept, 'faces.f32'), ...light };
}

class Pictures extends Sequence {
  constructor(folder) {
    super(folder, join(build, 'spv'));
    this.counts = null;
    this.known = new Set();
    this.counts = undefined;
  }

  step(name, reflects, { globals, images = {}, places, outputs = [], depth, wipe = [], draw, over, mix }) {
    const counted = this.countedPass === name;
    if (this.countedPass && !counted && outputs.includes('lit') && name !== 'sky') return null;
    if (this.measured && (over || mix)) return null;
    const measured = this.measured && reflects[name].lit;
    if (measured) globals = { ...globals, _BenchKind: Lit[name].kind };
    const from = counted ? `${name}-counted` : measured ? `${name}-lit` : name, onto = (target) => ((this.countedPass || this.measured || this.apart) && target === 'lit' ? this.lit : target);
    const r = measured || reflects[name], seen = new Map(), textures = new Map(), samplers = new Map(), lists = new Map();
    for (const stage of [r.vert, r.frag]) {
      for (const i of stage.separate_images ?? []) textures.set(i.binding, i);
      for (const s of stage.separate_samplers ?? []) samplers.set(s.binding, s);
      for (const s of stage.ssbos ?? []) lists.set(s.binding, s);
    }
    const holds = r.frag.ubos?.length ? r.frag : r.vert;
    this.pass(from, { ...holds, separate_images: [] }, { vert: `${measured ? from : name}.vert.spv`, globals, outputs: outputs.length ? outputs.map(onto) : ['-'], images: {} });
    for (const [at, i] of textures) this.lines.push(`image ${at} ${images[i.name] ?? (i.type === 'texture3D' ? 'black3d' : 'black')}`);
    for (const [at, s] of samplers) this.lines.push(`sampler ${at} ${s.name === 'sampler_BenchCompare' ? 'clamp linear compare' : s.name === 'sampler_TornPicture' ? 'repeat linear' : ['sampler_BenchRepeat', 'sampler_LandingSand'].includes(s.name) ? 'repeat linear slanted' : s.name.toLowerCase().includes('point') ? 'clamp nearest' : 'clamp linear'}`);
    for (const at of lists.keys()) this.lines.push(`buffer ${at} ${places}`);
    if (depth) this.lines.push(`into ${depth}`);
    if (over) this.lines.push('over');
    if (mix) this.lines.push('mix');
    for (const [target, colour] of wipe) this.lines.push(`wipe ${onto(target)} ${colour.join(' ')}`);
    if (draw) this.lines.push(`draw ${draw.mesh} ${draw.first ?? 0} ${draw.count} ${draw.cull ? 1 : 0} ${draw.instances ?? 1}`);
    return seen;
  }
}

export function draw(o) {
  const folder = o.laid ?? join(build, `run-${process.pid}-${o.key}`);
  mkdirSync(folder, { recursive: true });
  try {
    return drawn(o, folder);
  } finally {
    if (o.keep || o.laid) console.log(`ashore-bench: the run is kept in ${folder}`);
    else rmSync(folder, { recursive: true });
  }
}

function drawn(o, folder) {
  const began = Date.now(), t = tools(), reflects = compiled(t), sky = skyOf(t, o), scene = laidIsland(t, { ...o, sun: sky.trueSun }, folder), laid = Date.now();
  mkdirSync(o.out, { recursive: true });
  if (o.only) scene.eyes = scene.eyes.filter((e) => o.only.includes(e.name));
  const unset = new Set(), pictures = [];
  for (let from = 0; from < scene.eyes.length; from += EyesAtOnce) pictures.push(...eyesDrawn(o, folder, t, reflects, sky, { ...scene, eyes: scene.eyes.slice(from, from + EyesAtOnce) }, unset));
  const report = { biome: scene.biome, said: scene.said, seed: o.seed, key: o.key, plants: o.plants, stands: scene.stands, pictures, unset: [...unset].sort(), seconds: { laid: (laid - began) / 1000, all: (Date.now() - began) / 1000, made: scene.made } };
  writeFileSync(join(o.out, `${o.name ?? scene.biome}.json`), JSON.stringify(report, null, 1) + '\n');
  return report;
}

const lampFaces = (at) => [[1, 0, 0], [-1, 0, 0], [0, 1, 0], [0, -1, 0], [0, 0, 1], [0, 0, -1]].map((w) => seenFrom({ eye: at, at: at.map((v, i) => v + w[i]), fov: 90, width: 1, height: 1, near: 0.05 }));
function placesCarried(folder, name, [east, north]) {
  const bytes = new Uint8Array(readFileSync(join(folder, `${name}.places`))), at = new Float32Array(bytes.buffer);
  for (let i = 0; i < at.length; i += 16) {
    at[i + 12] += east;
    at[i + 14] += north;
  }
  writeFileSync(join(folder, `${name}-carried.places`), bytes);
  return `${name}-carried.places`;
}

const grassPass = (o) => (o.grassMap ? (o.underfoot ? 'grassmapped' : 'grassplainmapped') : o.underfoot ? 'grassfoot' : 'grass'), GroundHalf = 36, GroundWide = 2048;

function grassGround(seq, reflects, pass, { eye, images, e }) {
  const name = `ground-${e.shown}`, texel = (2 * GroundHalf) / GroundWide;
  const rect = [...[0, 2].map((k) => Math.floor((e.eye[k] - (eye._BenchFar?.[k] ?? 0) - GroundHalf) / texel) * texel), 0.5 / GroundHalf, 0.5 / GroundHalf];
  seq.target(name, GroundWide, GroundWide, 4, 'clamp', true);
  seq.step(pass, reflects, { globals: { ...eye, _GrassMapRect: rect }, images, outputs: [name], wipe: [[name, [0, 0, 1, 1]]], draw: { mesh: `${e.id}grass`, count: e.grass } });
  images._GrassMap = name;
  return { _GrassMapRect: rect };
}

function grassTallied(seq, reflects, grass, shell, name, w, h) {
  for (const [kind, pass] of [['tally', grass], ['off', 'grassfar']]) {
    seq.target(`${kind}-${name}`, w, h);
    const from = seq.lines.length;
    seq.step(pass, reflects, { ...shell, outputs: [`${kind}-${name}`], over: true, wipe: [[`${kind}-${name}`, [0, 0, 0, 0]]] });
    if (kind === 'tally') seq.lines[from] = seq.lines[from].replace(`${pass}.frag.spv`, `${pass}-counted.frag.spv`);
    seq.lines.push(`save ${kind}-${name} ${kind}-${name}.f32`);
  }
}

function eyesDrawn(o, folder, t, reflects, sky, scene, unset) {
  const seq = new Pictures(folder);
  seq.measured = o.light;
  seq.apart = o.holes;
  if (o.count) {
    countedShader(run, t, join(build, 'spv'), o.count);
    seq.countedPass = o.count;
  }
  if (o.tally) countedShader(run, t, join(build, 'spv'), grassPass(o), undefined, { left: true, marked: true });
  const texture = (name, width, height, filter, more) => seq.texture(name, { dims: 2, width, height, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter, ...more });
  texture('black', 1, 1, 'nearest', { data: new Float32Array(4) });
  seq.texture('black3d', { dims: 3, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'nearest', data: new Float32Array(4) });
  texture('white', 1, 1, 'nearest', { data: new Float32Array([1, 1, 1, 1]) });
  texture('_BenchSky', FaceSize * 5, FaceSize, 'linear', { path: sky.file });
  const sheets = o.cut ? [...new Set(scene.shapes.filter((s) => s.cut).map((s) => s.sheet))] : [];
  for (const k of sheets) seq.texture(`_CutSheet${k}`, { dims: 2, width: 2048, height: 1024, depth: 1, mips: 8, channels: 4, wrap: 'clamp', filter: 'linear', path: join(folder, `sprays${k}.f32`) });
  for (const m of scene.maps) texture(m.name, m.width, m.height, m.filter, { path: join(folder, `${m.name}.map`) });
  const sand = landingSand(run, t, dllOf(t), build);
  seq.texture('_LandingSand', sand);
  seq.texture('_LandingWhole', landingWhole(sand));
  const maps = { ...Object.fromEntries(scene.maps.map((m) => [m.name, m.name])), _LandingSand: '_LandingSand', _LandingWhole: '_LandingWhole', _BenchSky: '_BenchSky', _CloudShadowTex: 'white', _SkyOpen: 'white' };
  if (existsSync(join(folder, 'torn.f32'))) {
    seq.texture('_TornPicture', { dims: 2, width: 256, height: 256, depth: 1, mips: 9, channels: 4, wrap: 'repeat', filter: 'linear', path: join(folder, 'torn.f32') });
    maps._TornPicture = '_TornPicture';
  }
  if (!maps._PathNear) maps._PathNear = 'white';
  if (!maps._VillageGround) maps._VillageGround = 'black';
  if (!maps._TroddenMap) maps._TroddenMap = 'black';
  seq.lines.push('mesh ground ground.bin ground-tris.bin 3,3,4,4,4,4');
  for (const s of scene.shapes) seq.lines.push(`mesh shape${s.id} shape-${s.id}.bin shape-${s.id}-tris.bin 3,3,4,4,4`);
  for (const b of scene.beasts) seq.lines.push(`mesh beast${b} beast-${b}.bin beast-${b}-tris.bin 3,3,4,4,4,4`);
  if (scene.pathSteps) seq.lines.push('mesh path-steps path-steps.bin path-steps-tris.bin 3,3,4,4,2');
  if (scene.marksCount) seq.lines.push('mesh marks marks.bin marks-tris.bin 3,3,4,2,2,3');
  const dam = Dam.in(folder);
  const chunks = new Map(scene.eyes.flatMap((e) => (e.gorge ?? []).map((g) => [g.id, g])));
  for (const g of chunks.values()) {
    if (g.rock && o.dark) {
      const bytes = readFileSync(join(folder, `${g.id}.bin`)), plain = new Float32Array(bytes.buffer, bytes.byteOffset, bytes.byteLength / 4), wide = new Float32Array((plain.length / 11) * 27);
      for (let i = 0; i < plain.length / 11; i++) wide.set(plain.subarray(i * 11, i * 11 + 11), i * 27);
      writeFileSync(join(folder, `${g.id}-dark.bin`), Buffer.from(wide.buffer));
    }
    if (g.rock) seq.lines.push(o.dark ? `mesh ${g.id} ${g.id}-dark.bin ${g.id}-tris.bin 3,4,4,4,4,4,4` : `mesh ${g.id} ${g.id}.bin ${g.id}-tris.bin 3,4,4`);
    if (g.turf) seq.lines.push(`mesh ${g.id}t ${g.id}t.bin ${g.id}t-tris.bin 3,3,4,4,4,4`);
  }
  const gust = Math.min(1, Math.max(0, (o.wind - 1.5) / 10.5)), planks = { _PlankBeams: Array(64).fill(0), _PlankPressed: Array(24).fill(0), _PlankAt: [0, 0, 0, 0], _PlankWind: [0.8, 0.6, gust, o.clock], _PlankRock: scene.gorgeLook?._RockOld ?? [0.3, 0.27, 0.22, 1] };
  if (scene.gorge) for (const name of ['sheet', 'stream', 'mist', 'things']) seq.lines.push(`mesh gorge-${name} gorge-${name}.bin gorge-${name}-tris.bin ${name === 'mist' ? '3,4,2,4' : '3,3,4,2,4'}`);
  if (scene.river) for (const [name, layout] of [['water', o.torn ? '3,4,4,4,4' : '3,4,4,4'], ['falls', '3,4,4,4'], ['things', '3,3,4,4'], ...(scene.river.lake ? [['lake', '3,4']] : [])]) seq.lines.push(`mesh river-${name} river-${name}.bin river-${name}-tris.bin ${layout}`);
  if (scene.fall) for (const name of scene.fall.old ? ['sheet', 'pool', 'stream', 'mist'] : ['sheet', 'stream', 'mist', 'wall', 'wallfar', 'steps', 'bed']) seq.lines.push(`mesh fall-${name} fall-${name}.bin fall-${name}-tris.bin ${name === 'mist' ? '3,4,2,4' : '3,3,4,2,4'}`);
  const farCount = existsSync(join(folder, 'far.json')) ? JSON.parse(readFileSync(join(folder, 'far.json'), 'utf8')) : { count: 0 };
  if (farCount.count) seq.lines.push('mesh far far.bin far-tris.bin 3,3,4,4,3,2');
  if (scene.runoff) seq.lines.push('mesh runoff runoff.bin runoff-tris.bin 3,3,4,4');
  for (const s of scene.stuffs ?? []) {
    seq.lines.push(`mesh stuff${s.id} stuff-${s.id}.bin stuff-${s.id}-tris.bin 3,3,2`);
    seq.texture(`stuff${s.id}`, { dims: 2, width: s.width, height: s.height, depth: 1, mips: s.mips, channels: 4, wrap: 'repeat', filter: 'linear', path: s.file });
  }
  if (scene.lamps?.glows) seq.lines.push('mesh glows glows.bin glows-tris.bin 3,3,4');
  if (scene.falls) for (const name of ['sheet', 'pool', 'stream']) seq.lines.push(`mesh falls-${name} falls-${name}.bin falls-${name}-tris.bin 3,3,4,2,4`);
  for (const r of scene.paving ?? []) {
    seq.lines.push(`mesh paving${r.id} paving-${r.id}.bin paving-${r.id}-tris.bin 3,3,4,4`);
    texture(`paving${r.id}`, r.map[0], r.map[1], 'nearest', { path: join(folder, `paving-${r.id}.map`) });
    if (r.near) texture(`paving${r.id}near`, r.near[0], r.near[1], 'linear', { path: join(folder, `paving-${r.id}-near.map`) });
  }
  const shapes = Object.fromEntries(scene.shapes.map((s) => [s.id, s]));
  const [w, h] = o.size.map((v) => v * (o.fine ?? (o.holes || o.count || o.light || o.tally ? 1 : Fine)));
  seq.target('lit', w, h);
  seq.lines.push(`depth deep ${w} ${h}`, `depth deepaway ${w} ${h}`, `depth shadow ${ShadowSize} ${ShadowSize}`);
  dam?.begin(seq, w, h);
  const tone = toneNumbers(readFileSync(join(scripts, 'Sky/ToneCurve.cs'), 'utf8'));
  const nightly = sky.nightEye?.[0] > 0 ? 'tone-night' : 'tone', harmonics = lightFrom(sky).map((c) => c.map((x) => x * (sky.nightKept ?? 1)));
  if (sky.nightEye) tone._NightEye = sky.nightEye;
  const steady = {
    ...scene.globals, _Air: [1 / 40000, 0, 0, 0], _FarHaze: sky.haze, unity_FogColor: sky.fog, _WorldShape: [0, 0, 0, 0], _GroundShade: 0, _SeaLevel: 0, _SeaUnder: 0, _SeaGusts: 0,
    _WetSandLook: [1, 1, 0, 0], _BenchSunWay: [...sky.sun, 0], _BenchSunLight: [...sky.landSun, 1], _BenchHarmonics: harmonics.flat(), _BenchSkyMean: harmonics[0], _LowSun: sky.lowSun, _Porous: 1, _BeachLook: [1, 0, 0, 0], ...o.sets,
  };
  if (o.dark) {
    const box = JSON.parse(readFileSync(join(folder, 'dark.json'), 'utf8')), over = (k) => 1 / box.size[k], [width, height, depth] = box.cells;
    for (const [name, file] of [['_DarkLight', 'light'], ['_DarkWay', 'way']]) {
      const bytes = readFileSync(join(folder, `dark-${file}.bin`));
      seq.texture(name, { dims: 3, width, height, depth, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(bytes.buffer, bytes.byteOffset, bytes.byteLength / 4) });
      maps[name] = name;
    }
    const lamp = Array(32).fill(0), of = Array(32).fill(0);
    if (o.torch) [lamp, of].forEach((a, k) => a.splice(0, 4, ...(k ? [2.6, 1.45, 0.57, 1] : [...o.torch, 16])));
    if (o.torch) Object.assign(steady, { _AdditionalLightsPosition: [...o.torch, 1], _BenchLampTo: lampFaces(o.torch).flatMap((f) => f.clip) });
    Object.assign(steady, { _DarkToBox: [over(0), 0, 0, 0, 0, over(1), 0, 0, 0, 0, over(2), 0, ...box.low.map((v, k) => -v * over(k)), 1], _DarkCell: [...box.size.map((v, k) => (0.8 * v) / box.cells[k]), 1], _DarkGroups: Array(128).fill(1), _DarkEye: [0.05, 0, 0, 0], _HandLampAt: lamp, _HandLampOf: of, _HandLamps: o.torch ? 1 : 0, ...o.sets });
  }
  const pass = (name) => (o.dark ? `dark${name}` : name);
  if (o.dusk) scene.eyes = scene.eyes.flatMap((e) => Object.entries(o.dusk).map(([word, lit]) => ({ ...e, name: `${e.name}-${word}`, shown: `${e.id}${word}`, lit })));
  if (o.beside) scene.eyes = scene.eyes.flatMap((e) => [{ ...e, name: `${e.name}-was`, shown: `${e.id}was`, lit: { _LeafLight: [0, 0, 0, 0] } }, { ...e, name: `${e.name}-now`, shown: `${e.id}now` }]);
  if (o.rockTold) scene.eyes = scene.eyes.flatMap((e) => [e, { ...e, name: `${e.name}-rock`, shown: `${e.id}rock`, told: Object.fromEntries(['_RockOld', '_RockDark', '_RockFresh', '_RockSoft'].map((k) => [k, [4, 0, 4, 1]])) }]);
  const far = o.far ?? [0, 0], carried = ([x, y, z]) => [Math.fround(x + far[0]), y, Math.fround(z + far[1])];
  steady._BenchFar = [far[0], 0, far[1], 0];
  const begun = new Set();
  if (o.holes) Object.assign(scene, { stuffs: null, lamps: null, falls: null, paving: null, marksCount: 0 });
  for (const e of scene.eyes) {
    e.shown ??= e.id;
    if (o.holes) Object.assign(e, { things: 0, ashore: 0, drawn: [], beasts: [] });
    if (o.far) Object.assign(e, { eye: carried(e.eye), at: carried(e.at) });
    if (o.count || o.light || o.holes) {
      seq.lit = `lit-${e.shown}`;
      seq.target(seq.lit, w, h);
    }
    const view = { eye: e.eye, at: e.at, fov: o.fov, width: w, height: h, near: 0.08 }, seen = seenFrom(view), { forward, right, up } = basis(e.eye, e.at);
    const [lo, hi] = shadowBox(e.eye, forward, o.shade), sun = seenFromSun(sky.sun, lo, hi, ShadowSize);
    const tall = Math.tan((o.fov * Math.PI) / 360), wide = (tall * w) / h;
    const eye = {
      ...steady, ...e.lit, unity_MatrixVP: seen.clip, _WorldSpaceCameraPos: e.eye, _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h], _BenchToShadow: sun.map, _BenchShadowTo: [o.shade * ShadowFrom / ShadowTo, o.shade, 1 / ShadowSize, 1.5 * sun.texel / (hi[0] - lo[0])],
      ...e.globals, _MarkEyeSpan: (2 * tall) / h, _BenchForward: [...forward, 0], _BenchRight: [...right.map((v) => v * wide), 0], _BenchUp: [...up.map((v) => v * tall), 0],
    };
    if (o.lamp) {
      const [ahead, aside, over] = o.lamp, at = e.eye.map((v, i) => v + forward[i] * ahead + right[i] * aside + (i === 1 ? over - forward[1] * ahead : 0));
      Object.assign(eye, { _FireLightAt: [...at, 9.8, ...Array(28).fill(0)], _FireLightOf: [1.92, 0.79, 0.2, 0, ...Array(28).fill(0)], _FireLightSoft: Array(8).fill(1) });
    }
    if (o.torch) {
      const held = torchIn({ forward, right }, e.eye, o.torch);
      Object.assign(eye, held.globals, { _EffectTime: 1.3, _BenchHarmonics: eye._BenchHarmonics.map((x) => x * held.dim), _BenchSkyMean: eye._BenchSkyMean.map((x) => x * held.dim) });
    }
    const cast = { ...eye, unity_MatrixVP: sun.clip, _LightDirection: sky.sun };
    const footed = e.feet && process.env.BENCH_NO_FEET !== '1';
    const images = { ...maps, _BenchShadow: 'shadow', ...(footed && { _StoneFeet: e.feet.map }) };
    eye._StoneFeetRect = footed ? e.feet.rect : [0, 0, 0, 0];
    const road = scene.paving?.[Number(e.id.slice(3)) % scene.paving.length];
    if (road) {
      Object.assign(images, { _PavingStones: `paving${road.id}` }, road.near && { _PathNear: `paving${road.id}near` });
      Object.assign(eye, road.numbers, road.near && { _PathNearRect: road.nearRect }, o.sets);
    }
    if (e.tread) {
      texture(`${e.id}-tread`, e.tread, e.tread, 'linear', { path: join(folder, `${e.id}.tread`) });
      images._TreadTex = `${e.id}-tread`;
    }
    const first = !begun.has(e.id);
    begun.add(e.id);
    if (first) seq.lines.push(`mesh ${e.id}sea ${e.id}-sea.bin ${e.id}-sea-tris.bin 3,1,3`);
    if (first && e.ashore) seq.lines.push(`mesh ${e.id}ashore ${e.id}-ashore.bin ${e.id}-ashore-tris.bin 3,3,4`);
    if (first && e.grass) seq.lines.push(`mesh ${e.id}grass ${e.id}-grass.bin ${e.id}-grass-tris.bin 3,3,4,4`);
    if (first && e.things) seq.lines.push(`mesh ${e.id}things ${e.id}-things.bin ${e.id}-things-tris.bin 3,3,4`);
    for (const d of first ? e.drawn : []) seq.lines.push(`places ${e.id}-${d.shape} ${o.far ? placesCarried(folder, `${e.id}-${d.shape}`, far) : `${e.id}-${d.shape}.places`}`);
    if (first) for (const b of e.beasts) seq.lines.push(`places ${e.id}-${b.shape} ${e.id}-${b.shape}.places`);
    const beasts = e.beasts.map((b) => ({ draw: { mesh: `beast${b.shape}`, count: b.tris, instances: b.count }, places: `${e.id}-${b.shape}`, own: { _BonesEach: b.rows } }));
    if (o.without.includes('ground')) Object.assign(scene, { groundCount: 0, stonesCount: 0, fall: null });
    const things = (o.without.includes('plants') ? [] : e.drawn).flatMap((d) => {
      const s = shapes[d.shape], part = (cut, first, count) => ({ s: { ...s, cut }, draw: { mesh: `shape${d.shape}`, first, count, instances: d.count }, places: `${e.id}-${d.shape}` });
      return [part(false, 0, s.cutFrom), part(true, s.cutFrom, s.tris - s.cutFrom)].filter((x) => x.draw.count > 0);
    });
    if (!e.far) seq.step('landshadow', reflects, { globals: cast, images, depth: 'shadow', wipe: [['shadow', [0, 0, 0, 0]]], draw: { mesh: 'ground', count: scene.groundCount } });
    if (scene.pathSteps && !e.far) seq.step('pathstepsshadow', reflects, { globals: cast, images, depth: 'shadow', draw: { mesh: 'path-steps', count: scene.pathSteps } });
    if (dam && !e.far) dam.shadows(seq, reflects, { cast, images, e, fine: o.fine ?? Fine });
    if (scene.river && !e.far) seq.step('riverthingsshadow', reflects, { globals: cast, images, depth: 'shadow', draw: { mesh: 'river-things', count: scene.river.things } });
    const rocks = e.far ? [] : e.gorge ?? [];
    if (e.planks) {
      seq.lines.push(`mesh ${e.id}planks ${e.id}-planks.bin ${e.id}-planks-tris.bin 3,3,4,4,4`);
      seq.step('plankthingsshadow', reflects, { globals: { ...cast, ...planks }, images, depth: 'shadow', draw: { mesh: `${e.id}planks`, count: e.planks } });
    }
    if (scene.gorge && !e.far) seq.step('thingsshadow', reflects, { globals: { ...cast, ...scene.gorgeLook }, images, depth: 'shadow', draw: { mesh: 'gorge-things', count: scene.gorge.things } });
    for (const g of rocks) {
      if (g.rock && !g.core) seq.step('gorgeshadow', reflects, { globals: { ...cast, ...scene.gorgeLook }, images, depth: 'shadow', draw: { mesh: g.id, count: g.rock } });
      if (g.turf) seq.step('landshadow', reflects, { globals: cast, images, depth: 'shadow', draw: { mesh: `${g.id}t`, count: g.turf } });
    }
    if (o.dark && o.torch) lampFaces(o.torch).forEach((face, k) => {
      const lamp = { ...eye, ...scene.gorgeLook, unity_MatrixVP: face.clip, _LightDirection: [0, 1, 0] };
      seq.lines.push(`depth ${e.id}lamp${k} 1024 1024`);
      images[`_BenchLamp${k}`] = `${e.id}lamp${k}`;
      seq.step('thingsshadow', reflects, { globals: lamp, images: maps, depth: `${e.id}lamp${k}`, wipe: [[`${e.id}lamp${k}`, [0, 0, 0, 0]]], draw: { mesh: 'gorge-things', count: scene.gorge.things } });
      for (const g of rocks) if (g.rock) seq.step('gorgeshadow', reflects, { globals: lamp, images: maps, depth: `${e.id}lamp${k}`, draw: { mesh: g.id, count: g.rock } });
    });
    for (const x of things) if (x.s.shadow) seq.step(x.s.cut ? (x.s.palm ? 'palmshadow' : 'cutshadow') : 'treeshadow', reflects, { globals: { ...cast, _LeafLets: x.s.lets, _LeafCrown: x.s.crown, _CutAloneFrom: x.s.aloneFrom, _PalmCrown: x.s.palm ?? [0, 0, 0, 0] }, images: { ...images, _CutSheet: `_CutSheet${x.s.sheet}` }, places: x.places, depth: 'shadow', draw: x.draw });
    for (const s of scene.stuffs ?? []) seq.step('stuffshadow', reflects, { globals: cast, images, depth: 'shadow', draw: { mesh: `stuff${s.id}`, count: s.count } });
    if (e.ashore) seq.step('ashoreshadow', reflects, { globals: cast, images, depth: 'shadow', draw: { mesh: `${e.id}ashore`, count: e.ashore } });
    for (const b of beasts) seq.step('beastshadow', reflects, { globals: { ...cast, ...Beast, ...b.own }, images, places: b.places, depth: 'shadow', draw: b.draw });
    seq.step('sky', reflects, { globals: eye, images, outputs: ['lit'], depth: 'deep', wipe: [['lit', o.holes ? [Empty, Empty, Empty, 1] : [0, 0, 0, 1]], ['deep', [0, 0, 0, 0]]], ...(o.holes && { draw: { mesh: 'ground', count: 0 } }) });
    const sea = () => process.env.BENCH_NO_SEA !== '1' && !o.holes && seq.step('sea', reflects, { globals: eye, images, outputs: ['lit'], depth: 'deep', draw: { mesh: `${e.id}sea`, count: e.sea } });
    if (!scene.river || e.far) sea();
    if (e.far && !e.bare) seq.step('farisland', reflects, { globals: { ...eye, _FarLeft: 1 }, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'far', count: e.name.endsWith('~farground') ? farCount.ground : farCount.count } });
    const faced = o.cityRock && scene.gorgeLook;
    if (faced) for (const [name, from] of Object.entries(FacedFrom)) eye[name] = scene.gorgeLook[from];
    if (cornersShown(o) && !e.far) {
      seq.target(`away-${e.shown}`, w, h);
      seq.step('landaway', reflects, { globals: eye, images, outputs: [`away-${e.shown}`], depth: 'deepaway', wipe: [[`away-${e.shown}`, [0, 0, 0, 0]], ['deepaway', [0, 0, 0, 0]]], draw: { mesh: 'ground', cull: true, count: scene.groundCount } });
      Object.assign(images, { _BenchAway: `away-${e.shown}` });
      Object.assign(eye, { _BenchCorners: [CornerShade.strength, CornerShade.reach, 0, 0], _GroundShade: 1 });
    }
    const nearGround = o.underfoot ? scene.nearCount : 0;
    const byStreams = scene.streamCount ?? 0;
    if (byStreams && !e.far) seq.step(o.count === 'landstreamwas' ? o.count : 'landstream', reflects, { globals: eye, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'ground', cull: true, count: byStreams } });
    if (nearGround > byStreams && !e.far) seq.step(scene.left ? 'landleft' : faced ? 'landfacedfoot' : 'landfoot', reflects, { globals: eye, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'ground', cull: true, first: byStreams, count: nearGround - byStreams } });
    const landFrom = process.env.BENCH_ONLY_ROCKS === '1' ? scene.groundCount - scene.rocks * 3 : nearGround;
    const rocksFrom = process.env.BENCH_PLAIN_EDGES === '1' ? scene.groundCount : scene.groundCount - scene.rocks * 3;
    if (landFrom < rocksFrom && !e.far) seq.step(faced ? 'landfaced' : 'land', reflects, { globals: eye, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'ground', cull: true, first: landFrom, count: rocksFrom - landFrom } });
    if (rocksFrom < scene.groundCount && !e.far) seq.step('landworn', reflects, { globals: eye, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'ground', cull: true, first: rocksFrom, count: scene.groundCount - rocksFrom } });
    if (road && !e.far) seq.step(o.shallow ? 'pavingflat' : road.cut ? 'pavingcut' : 'paving', reflects, { globals: eye, images, outputs: ['lit'], depth: 'deep', draw: { mesh: `paving${road.id}`, count: road.count } });
    if (e.planks) seq.step('plankthings', reflects, { globals: { ...eye, ...planks }, images, outputs: ['lit'], depth: 'deep', draw: { mesh: `${e.id}planks`, count: e.planks } });
    if (scene.gorge && !e.far) seq.step(pass('things'), reflects, { globals: { ...eye, ...scene.gorgeLook }, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'gorge-things', count: scene.gorge.things } });
    if (scene.river && !e.far) seq.step(o.great ? 'riverhollowed' : o.torn ? 'riversprayed' : 'riverthings', reflects, { globals: { ...eye, _RiverClock: o.clock }, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'river-things', count: scene.river.things } });
    for (const g of rocks) {
      if (g.rock) seq.step(pass(scene.gorge ? (scene.gorgeLook._BenchMasses ? 'gorgemasses' : 'gorge') : scene.gorgeLook._BenchGrit ? (scene.gorgeLook._BenchMasses ? 'cliffmassesgrit' : scene.gorgeLook._RockFlowsLow ? 'cliffflowsgrit' : scene.gorgeLook._BenchCalm ? 'cliffcalmgrit' : scene.gorgeLook._RockLaid ? 'clifflayersgrit' : 'cliffgrit') : scene.gorgeLook._BenchMasses ? 'cliffmasses' : scene.gorgeLook._RockFlowsLow ? 'cliffflows' : scene.gorgeLook._BenchCalm ? 'cliffcalm' : `cliff${scene.gorgeLook._RockLaid ? 'layers' : ''}${o.feet ? 'feet' : ''}`), reflects, { globals: { ...eye, ...scene.gorgeLook, ...e.told }, images, outputs: ['lit'], depth: 'deep', draw: { mesh: g.id, count: g.rock } });
      if (g.turf) seq.step(faced ? 'landfaced' : 'land', reflects, { globals: eye, images, outputs: ['lit'], depth: 'deep', draw: { mesh: `${g.id}t`, count: g.turf } });
    }
    if (scene.pathSteps && !e.far) seq.step('pathsteps', reflects, { globals: { ...eye, _TroddenWet: o.sets?._TroddenWet ?? [0, 0, 0, 0] }, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'path-steps', count: scene.pathSteps } });
    if (scene.stonesCount && !e.far) seq.step('land', reflects, { globals: { ...eye, _MadeLook: 0, _PathStonesHere: 1 }, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'ground', cull: true, first: scene.groundCount, count: scene.stonesCount } });
    const wet = scene.fall && { ...eye, _FallsClock: o.clock, _FallFlow: o.flow, _FallsFoot: [scene.fall.foot[0], scene.fall.foot[2], 0, scene.fall.foot[1]], _SunDirection: [...sky.sun, 0], unity_MatrixV: [0, 1, 2].flatMap((c) => [right[c], up[c], -forward[c], 0]).concat([0, 0, 0, 1]), _Night: [0, 1, 0, 0] };
    const fallOff = scene.fall && Math.hypot(e.eye[0] - scene.fall.foot[0], e.eye[2] - scene.fall.foot[2]), wall = fallOff < 260 ? 'wall' : 'wallfar';
    if (scene.fall && !scene.fall.old && !e.far) seq.step('fallrock', reflects, { globals: wet, images, outputs: ['lit'], depth: 'deep', draw: { mesh: `fall-${wall}`, count: scene.fall[wall] } });
    if (scene.fall?.steps && !e.far) seq.step('fallrock', reflects, { globals: wet, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'fall-steps', count: scene.fall.steps } });
    if (scene.fall?.bed && !e.far) seq.step('fallbed', reflects, { globals: wet, images, outputs: ['lit'], depth: 'deep', draw: { mesh: 'fall-bed', count: scene.fall.bed } });
    for (const x of things) seq.step(x.s.cut ? (x.s.palm ? 'palm' : 'cut') : 'tree', reflects, { globals: { ...eye, _AlphaToMaskAvailable: (o.fine ?? (o.light ? 1 : Fine)) > 1 ? 1 : 0, _BenchFine: o.fine ?? Fine, _BenchSamples: (o.fine ?? (o.light ? 1 : Fine)) > 1 ? 1 : 0, _FootLight: x.s.foot, _Tint: x.s.tint, _Undersides: x.s.undersides, _LitAlike: x.s.alike, _Barked: x.s.barked, _LeafLets: x.s.lets, _LeafCrown: x.s.crown, _CutAloneFrom: x.s.aloneFrom, _PalmCrown: x.s.palm ?? [0, 0, 0, 0] }, images: { ...images, _CutSheet: `_CutSheet${x.s.sheet}` }, places: x.places, outputs: ['lit'], depth: 'deep', draw: x.draw });
    const lampsNear = scene.lamps ? scene.lamps.at.map((v) => ({ v, off: Math.hypot(...v.map((x, k) => x - e.eye[k])) })).filter((x) => x.off < scene.lamps.within).sort((a, b) => a.off - b.off).slice(0, 4).map((x) => [...x.v, scene.lamps.reach]) : [];
    const lamplit = { ...eye, _BenchLamps: [...lampsNear, ...Array(4 - lampsNear.length).fill([0, -9999, 0, 1])].flat(), _BenchLampLight: scene.lamps?.light ?? [0, 0, 0, 0], _BenchLampOn: [0.45, 0.41, 0.34, 1] };
    if (!e.far) for (const s of scene.stuffs ?? []) seq.step('stuff', reflects, { globals: lamplit, images: { ...images, _StuffMap: `stuff${s.id}` }, outputs: ['lit'], depth: 'deep', draw: { mesh: `stuff${s.id}`, count: s.count } });
    if (scene.lamps && !e.far) {
      const by = lampsNear, lamp = lamplit;
      if (by.length) for (const x of things) seq.step('lampthing', reflects, { globals: lamp, images, places: x.places, outputs: ['lit'], depth: 'deep', over: true, draw: x.draw });
      if (by.length && road) seq.step('lamppaving', reflects, { globals: lamp, images, outputs: ['lit'], depth: 'deep', over: true, draw: { mesh: `paving${road.id}`, count: road.count } });
      if (scene.lamps.glows) seq.step('lampglow', reflects, { globals: lamp, images, outputs: ['lit'], depth: 'deep', over: true, draw: { mesh: 'glows', count: scene.lamps.glows } });
    }
    if (e.ashore) seq.step('ashore', reflects, { globals: { ...eye, _Shines: 7 }, images, outputs: ['lit'], depth: 'deep', draw: { mesh: `${e.id}ashore`, count: e.ashore } });
    for (const b of beasts) seq.step('beast', reflects, { globals: { ...eye, ...Beast, ...b.own }, images, places: b.places, outputs: ['lit'], depth: 'deep', draw: b.draw });
    if (e.grass && !o.holes && !e.far && o.grassMap) Object.assign(eye, grassGround(seq, reflects, scene.streams ? 'grassstreamground' : o.underfoot ? 'grassground' : 'grassplainground', { eye, images, e }));
    if (e.grass && !o.holes && !e.far) for (const s of layersOf(o).reverse()) {
      const shell = { globals: { ...eye, _GrassShell: s / (o.few ? 4 : 8), _GrassSlab: o.few ? 1 / 4 : 1 / 8, ...(o.few && { _GrassSway: [eye._GrassSway[0], eye._GrassSway[1], 8, 16] }) }, images, depth: 'deep', draw: { mesh: `${e.id}grass`, count: e.grass } }, grass = scene.streams && !o.grassMap ? 'grassstream' : grassPass(o);
      if (o.tally) grassTallied(seq, reflects, grass, shell, `${e.shown}-${s}`, w, h);
      seq.step(grass, reflects, { ...shell, outputs: ['lit'], over: o.count, wipe: o.count && s === layersOf(o).at(-1) ? [['lit', [0, 0, 0, 1]]] : [] });
    }
    if (e.things) seq.step('thing', reflects, { globals: eye, images, outputs: ['lit'], depth: 'deep', draw: { mesh: `${e.id}things`, count: e.things } });
    if (scene.marksCount) seq.step('marks', reflects, { globals: eye, images, outputs: ['lit'], depth: 'deep', over: true, draw: { mesh: 'marks', count: scene.marksCount } });
    if (dam && !e.far && !o.holes) dam.draw(seq, reflects, { eye, images, e, fine: o.fine ?? Fine, clock: o.clock, wind: o.wind, sun: sky.sun, matrixV: [0, 1, 2].flatMap((c) => [right[c], up[c], -forward[c], 0]).concat([0, 0, 0, 1]), w, h });
    if (scene.falls && !e.far) ['sheet', 'pool', 'stream'].forEach((name, kind) => {
      const running = { ...eye, _FallsClock: o.clock, _SunDirection: [...sky.sun, 0], _FallsFoot: scene.falls.foot, _Kind: kind === 2 && scene.stuffs ? 3 : kind };
      seq.step('fallswater', reflects, { globals: running, images, outputs: ['lit'], depth: 'deep', mix: true, draw: { mesh: `falls-${name}`, count: scene.falls[name] } });
    });
    if (scene.river && !e.far) {
      const wet = { ...eye, _RiverClock: o.clock, unity_MatrixV: [0, 1, 2].flatMap((c) => [right[c], up[c], -forward[c], 0]).concat([0, 0, 0, 1]), _GlintLess: scene.river.glintLess ?? 0, _SunDirection: [...sky.sun, 0] };
      if (o.great) {
        seq.target('beyond', w, h);
        seq.step('taken', reflects, { globals: wet, images: { _BlitTexture: 'lit' }, outputs: ['beyond'] });
      }
      const water = (pass, name) => seq.step(pass, reflects, { globals: { ...wet, _ScaledScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h] }, images: o.great ? { ...images, _CameraOpaqueTexture: 'beyond' } : images, outputs: ['lit'], depth: 'deep', mix: !o.count, over: !!o.count, wipe: o.count === pass ? [['lit', [0, 0, 0, 1]]] : [], draw: { mesh: `river-${name}`, count: scene.river[name] } });
      water(o.great ? 'riverbrown' : o.torn ? 'riverpool' : 'riverwater', 'water');
      sea();
      for (const [pass, name] of [...(scene.river.lake ? [['lakewater', 'lake']] : []), [o.great ? 'rivergreat' : o.torn ? 'rivertorn' : 'riverfall', 'falls']]) water(pass, name);
    }
    if (scene.gorge && !e.far) {
      const wet = { ...eye, ...scene.gorgeLook, _FallsClock: o.clock, _SunDirection: [...sky.sun, 0], unity_MatrixV: [0, 1, 2].flatMap((c) => [right[c], up[c], -forward[c], 0]).concat([0, 0, 0, 1]), _Night: [0, 1, 0, 0] };
      seq.step('gorgewater', reflects, { globals: wet, images, outputs: ['lit'], depth: 'deep', mix: true, draw: { mesh: 'gorge-stream', count: scene.gorge.stream } });
      seq.step('falls', reflects, { globals: wet, images, outputs: ['lit'], depth: 'deep', mix: true, draw: { mesh: 'gorge-sheet', count: scene.gorge.sheet } });
      seq.step('fallsmist', reflects, { globals: wet, images, outputs: ['lit'], depth: 'deep', mix: true, draw: { mesh: 'gorge-mist', count: scene.gorge.mist } });
    }
    if (e.left > 0) seq.step('farisland', reflects, { globals: { ...eye, _FarLeft: e.left, _Pull: 0.02 }, images, outputs: ['lit'], depth: 'deep', mix: true, draw: { mesh: 'far', count: farCount.count } });
    if (scene.runoff && !e.bare && o.since !== '-1000') seq.step('runoff', reflects, { globals: { ...eye, _RunOff: scene.runoff.moments[o.since].rows, _RunOffWind: [...(o.blows ?? [o.wind * 0.8, o.wind * 0.6]), 0, o.clock], _RunOffSpan: (2 * tall) / h, _SunDirection: [...sky.sun, 0] }, images, outputs: ['lit'], depth: 'deep', mix: true, draw: { mesh: 'runoff', count: scene.runoff.count } });
    if (scene.fall && !e.bare) {
      const drops = scene.fall.old ? [['oldfall', 'stream', 4000, 2], ['oldfall', 'pool', 4000, 1], ['oldfall', 'sheet', 4000, 0], ['oldmist', 'mist', 4000]] : [['fallwater', 'stream', 1400], ['fallsheet', 'sheet', 6500], ['fallmist', 'mist', 1800]];
      for (const [pass, name, to, kind] of drops) if (fallOff < to && (!e.far || name === 'sheet' && !scene.fall.old)) seq.step(pass, reflects, { globals: { ...wet, _Kind: kind ?? 0, _FallsFoot: scene.fall.old ? [scene.fall.foot[0], scene.fall.foot[2], 2.2, scene.fall.foot[1]] : wet._FallsFoot }, images, outputs: ['lit'], depth: 'deep', mix: true, draw: { mesh: `fall-${name}`, count: scene.fall[name] } });
    }
    if (o.holes) {
      seq.lines.push(`save ${seq.lit} ${e.shown}.f32`);
      continue;
    }
    if (o.count || o.light) {
      seq.lines.push(`save ${seq.lit} ${e.shown}.f32`);
      continue;
    }
    seq.target(`out-${e.shown}`, ...o.size);
    seq.step(o.dark ? 'darktone' : nightly, reflects, { globals: { ...tone, _EyeOpens: o.opens }, images: { _BlitTexture: 'lit' }, outputs: [`out-${e.shown}`] });
    seq.lines.push(`save out-${e.shown} ${e.shown}.f32`);
  }
  seq.run(t);
  seq.unset.forEach((u) => unset.add(u));
  if (o.holes) return scene.eyes.map((e) => {
    const px = seq.read(`${e.shown}.f32`), { holes, wrong, dots } = holesIn(px, w, h), file = join(o.out, `${o.name ?? scene.biome}-${e.name.replace(/[^a-z0-9.]+/gi, '_')}-holes.png`);
    writeFileSync(file, png(w, h, linearToRgb(blackened(px, dots, w), w, h)));
    return { eye: e.name, file, holes, wrong, dots: dots.slice(0, 4000) };
  });
  if (o.light) return scene.eyes.map((e) => ({ eye: e.name, light: lightSaid(seq.read(`${e.shown}.f32`), harmonics) }));
  if (o.count) return scene.eyes.map((e) => {
    const px = seq.read(`${e.shown}.f32`);
    if (process.env.BENCH_LINES === '1') console.log(linesSaid(seq, t, o.count, e, px));
    return { eye: e.name, count: saidOf(px, w), grouped: saidOf(px, w, 8), whole: wholeOf(px) };
  });
  return scene.eyes.map((e) => {
    const file = join(o.out, `${o.name ?? scene.biome}-${e.name.replace(/[^a-z0-9.]+/gi, '_')}.png`);
    writeFileSync(file, png(...o.size, linearToRgb(seq.read(`${e.shown}.f32`), ...o.size)));
    return { eye: e.name, file, ...(o.tally && e.grass && { tally: talliedOf(layersOf(o).map((s) => ({ layer: s, counts: seq.read(`tally-${e.shown}-${s}.f32`), off: seq.read(`off-${e.shown}-${s}.f32`) })), w) }), stands: e.eye.map((v) => Number(v.toFixed(1))), pitch: Number(((Math.atan2(e.at[1] - e.eye[1], Math.hypot(e.at[0] - e.eye[0], e.at[2] - e.eye[2])) * 180) / Math.PI).toFixed(2)), triangles: { near: e.triangles[0], middle: e.triangles[1], far: e.triangles[2] }, dear: e.dear, draws: e.draws, dots: e.dots, played: e.played, rock: (e.gorge ?? []).reduce((all, g) => [all[0] + (g.rock + g.turf) / 3, all[1] + (g.rock ? 1 : 0) + (g.turf ? 1 : 0)], [0, 0]) };
  });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, ...args] = process.argv.slice(2);
  try {
    if (what === 'sheet') {
      const r = spawnSync('python3', [join(here, 'sheet.py'), ...args], { stdio: 'inherit' });
      process.exit(r.status ?? 1);
    }
    if (what === 'film') {
      const o = filmOptions(args), r = draw(o);
      console.log(`ashore-bench: ${r.said}`);
      if (o.frames > 1) run('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(o.rate), '-i', join(o.out, `${o.name}-%04d.png`), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '20', join(o.out, `${o.name}.mp4`)], tools().env);
      console.log(`ashore-bench: ${r.pictures.length} frames in ${r.seconds.all.toFixed(1)} s (the island laid ${r.seconds.laid.toFixed(1)}): ${join(o.out, o.name)}`);
      process.exit(0);
    }
    if (what !== 'draw') throw new Error('usage, from the repository\'s root: node tools/ashore-bench/bench.mjs draw <seed> <island key> <folder> [--eyes landing,in100,wood,top,far] [--plants] and more: tools/ashore-bench/README.md');
    const o = options(args), r = draw(o);
    for (const p of r.pictures) if (p.light) console.log(`ashore-bench: light at ${p.eye}: ${JSON.stringify(p.light)}`);
    else if (p.holes !== undefined) console.log(`ashore-bench: ${p.file}: ${p.holes} dots seen through the land, ${p.wrong} not a number`);
    else if (p.count) console.log(`ashore-bench: counted at ${p.eye}: ${(p.count.share * 100).toFixed(0)}% of the picture, ${p.count.sums.toFixed(0)} sums and ${p.count.reads.toFixed(1)} reads a dot (99 in a hundred under ${p.count.worst.toFixed(0)}; the dearest dot of each 8 by 8, ${p.grouped.sums.toFixed(0)})${String(o.count).startsWith('river') ? `; laid over each other, ${p.whole.sums.toFixed(1)} sums and ${p.whole.reads.toFixed(2)} reads for every dot of the picture, ${(p.whole.share * 100).toFixed(1)}% of it` : ''}`);
    else if (process.argv.includes('--played')) console.log(saidPlayed(p));
    else console.log(`ashore-bench: ${p.file}; triangles near ${p.triangles.near}, middle ${p.triangles.middle}, far ${p.triangles.far}, ${p.draws} draws, ${(p.dots / 1000).toFixed(0)}k dots at 1080 lines: ${Object.entries(p.dear).map(([k, v]) => `${k} ${v.map((n) => (n / 1000).toFixed(1)).join('/')}`).join(', ')}`);
    for (const p of r.pictures) if (p.tally) console.log(tallySaid(p.eye, p.tally));
    console.log(`ashore-bench: ${r.pictures.length} pictures in ${r.seconds.all.toFixed(1)} s (the island laid ${r.seconds.laid.toFixed(1)})`);
  } catch (e) {
    console.error(`ashore-bench: ${e.message}`);
    process.exit(1);
  }
}
