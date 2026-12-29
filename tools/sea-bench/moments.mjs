// Many moments of the sea at once, for the film (film.mjs) and the steadiness of a dusk (steady.mjs): the sea's inputs of a list of moments made in one go, the skies behind many moments of one weather (skiesBehind), and their pictures drawn in one run of the host, each with its own sky, waves and raft. One run, since nearly all of a small picture's time is the driver making its programs.
import { execFileSync } from 'node:child_process';
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Steps, compiled, material_, seaPlainBuilt, seaKeywordOf, seaProgram, smallWaves, spvOf, vec4Picture } from './bench.mjs';
import { cloudsLaidOver, hazeLine, lookOf, meanOfLooks, skyBegun, skyPasses, skyReady } from '../sky-bench/bench.mjs';
import { camera, cameraPush, skyForm, toneNumbers } from '../sky-bench/lib.mjs';
import { ProbeLevels, ProbeSide, ShadowTexels, eyeGlobals, faces, meanColour, shadowOver, shadowRect, skyLight } from './lib.mjs';

const toneCurve = resolve(dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Boat/Scripts/Sky/ToneCurve.cs');

export function seasMade(t, plan, jobs, list) {
  const more = Object.entries(plan.more).map(([k, v]) => `${k}=${v}`);
  const lines = jobs.map((j) => [j.into, `sky=${j.sky}`, `material=${material_()}`, `seed=${plan.seed}`, `world=${j.world}`, `hour=${j.hour}`, `x=${plan.x}`, `z=${plan.z}`, 'eye=1.7', `yaw=${plan.yaw}`, `weather=${j.weather ?? plan.weather}`, 'foam=held', 'foam-seconds=0', ...more].join('\t'));
  writeFileSync(list, lines.join('\n') + '\n');
  execFileSync(t.dotnet, [seaPlainBuilt(t), 'many', list], { env: t.env, stdio: ['ignore', 'ignore', 'inherit'] });
}

export function drawn(t, plan, run, moments) {
  const { width, height } = plan, keyword = moments[0].keyword, reflects = compiled(t, keyword);
  const cam = camera({ yaw: plan.yaw, pitch: plan.pitch, fov: plan.fov, width, height }), tone = toneNumbers(readFileSync(toneCurve, 'utf8'));
  const seas = moments.map((m) => JSON.parse(readFileSync(join(m.into, 'sea.json'), 'utf8')));
  const seq = new Steps(run, spvOf(keyword), { ...seas[0].textures, _CloudRegion: 1, _CloudRegion2: 1 });
  for (const [name, tex] of Object.entries(seas[0].textures)) seq.texture(name, { ...tex, data: new Float32Array(readFileSync(join(moments[0].into, tex.file)).buffer.slice(0)) });
  for (const name of ['_CloudRegion', '_CloudRegion2']) seq.texture(name, { ...moments[0].regions[name], path: join(moments[0].regionsIn, moments[0].regions[name].file) });
  seq.lines.push('storage ping 256 256 3 1 4 clamp nearest', 'storage pong 256 256 3 1 4 clamp nearest');
  for (const i of [0, 1, 2]) seq.lines.push(`storage small${i} 256 256 1 9 4 repeat linear`);
  moments.forEach((m, n) => {
    for (const name of ['lit', 'toned']) seq.target(`${name}${n}`, width, height);
    seq.lines.push(`depth deep${n} ${width} ${height}`);
  });
  moments.forEach((m, n) => {
    const sea = seas[n], eye = sea.globals._WorldSpaceCameraPos;
    seq.texture(`behind${n}`, vec4Picture(width, height, m.pictures.behind));
    seq.texture(`probe${n}`, vec4Picture(ProbeSide * ProbeLevels, ProbeSide, m.pictures.probe));
    seq.texture(`shadows${n}`, vec4Picture(ShadowTexels, ShadowTexels, m.pictures.shadows));
    const sun = sea.globals._BenchSunLight.map((c) => c * m.seen._CloudShadowHere);
    const g = { ...m.globals, ...sea.globals, ...m.seen, _MainLightColor: sun, ...lookOf(cam, eye, width, height), ...eyeGlobals(cam, eye, width, height), ...tone, ...plan.sets };
    smallWaves(seq, reflects, g, [0, 1, 2]);
    for (const mesh of ['sea', 'raft']) {
      for (const kind of ['vertices', 'triangles']) writeFileSync(join(run, `${mesh}${n}-${kind}.bin`), readFileSync(join(m.into, `${mesh}-${kind}.bin`)));
      seq.lines.push(`mesh ${mesh}${n} ${mesh}${n}-vertices.bin ${mesh}${n}-triangles.bin`);
    }
    seq.step('whole.vert.spv', 'behind', reflects.behind, { globals: g, outputs: [`lit${n}`], images: { _BenchBehind: `behind${n}` } });
    const drawnBy = seaProgram(t, spvOf(keyword), seaKeywordOf(g));
    seq.step(drawnBy.vert, drawnBy.name, drawnBy.reflect, {
      globals: g, outputs: [`lit${n}`], depth: `deep${n}`, draw: { mesh: `sea${n}`, count: sea.globals._BenchTriangles[0] },
      images: { _BenchProbe: `probe${n}`, _CloudShadowTex: `shadows${n}`, _SeaSmall0: 'small0', _SeaSmall1: 'small1', _SeaSmall2: 'small2', _CameraOpaqueTexture: `behind${n}` },
    });
    seq.step('near.vert.spv', 'near', reflects.near, { globals: { ...g, _BenchGround: 0 }, outputs: [`lit${n}`], depth: `deep${n}`, draw: { mesh: `raft${n}`, count: sea.globals._BenchRaft[0] } });
    seq.step('tone.vert.spv', 'tone', reflects.tone, { globals: g, outputs: [`toned${n}`], images: { _BlitTexture: `lit${n}` } });
    seq.lines.push(`save toned${n} toned${n}.f32`);
  });
  seq.run(t);
  return moments.map((_, n) => seq.read(`toned${n}.f32`));
}

const fromTheSea = ['_HazeGrey', '_Air', '_AirAloft', '_FogLook', '_StormMurk', '_RaysFaded', '_WorldShape', '_GreenFlash'];

function namedApart(seq, tag, lay) {
  const before = seq.lines, known = seq.known, targets = new Set();
  seq.lines = [];
  seq.known = new Set(known);
  lay();
  for (const line of seq.lines) if (line.startsWith('target ')) targets.add(line.split(' ')[1]);
  for (const line of seq.lines) before.push(line.split(/([ ,])/).map((word) => (targets.has(word) || (line.startsWith('save ') && word.endsWith('.f32')) ? `${tag}-${word}` : word)).join(''));
  seq.lines = before;
  seq.known = known;
}

export function skiesBehind(t, plan, folder, moments) {
  const { width, height } = plan, keyword = skyForm(moments[0].sky), reflects = compiled(t, keyword), spv = spvOf(keyword), side = plan.faceSide;
  const cam = camera({ yaw: plan.yaw, pitch: plan.pitch, fov: plan.fov, width, height }), rect = shadowRect(Number(plan.x), Number(plan.z)), sets = plan.sets;
  const bases = moments.map((m) => ({ ...m.sky.globals, ...Object.fromEntries(fromTheSea.map((k) => [k, m.sea.globals[k]])) }));
  const begun = (name) => skyBegun(new Steps(join(folder, name), spv, moments[0].sky.textures), moments[0].sky.textures, moments[0].skyFolder);
  const seen = (base) => ({ ...base, ...lookOf(cam, base._WorldSpaceCameraPos, width, height), ...sets, _CloudStepScale: 1, _CloudShadowRect: rect });
  const once = (seq) => {
    skyReady(seq, reflects, seen(bases[0]));
    seq.known.delete('_SkyTable');
    const table = seq.lines.findIndex((l) => l.startsWith('target _SkyTable '));
    seq.lines.length = table;
  };
  const first = begun('air');
  once(first);
  bases.forEach((base, n) => namedApart(first, n, () => {
    const g = seen(base);
    skyReady(first, reflects, g);
    hazeLine(first, reflects, g);
    first.target('shadow', ShadowTexels, ShadowTexels);
    first.pass('shadow', reflects.shadow, { vert: 'shadow.vert.spv', globals: g, outputs: ['shadow'], images: {} });
    first.lines.push('save shadow shadow.f32');
  }));
  first.run(t);
  const airs = bases.map((_, n) => {
    const line = meanOfLooks(first.read(`${n}-line.f32`));
    return { line, mean: meanColour(line), shadow: first.read(`${n}-shadow.f32`) };
  });
  const second = begun('sky');
  once(second);
  bases.forEach((base, n) => namedApart(second, n, () => {
    const lit = { ...base, _FarHaze: airs[n].line, unity_FogColor: [...airs[n].mean, 1] };
    const drawnSky = skyPasses(second, reflects, { base: lit, sets, cam, width, height, frames: plan.frames, direct: false }), { g } = drawnSky;
    const [night, stars, seedOfStars] = lit._Night, byMoon = Math.min(Math.max(2 * (1 - stars), 0), 1);
    faces.forEach((face, i) => {
      second.target(`face${i}`, side, side);
      second.pass('skymarch', reflects.skymarch, { vert: 'camera.vert.spv', globals: g({ _CloudStepScale: 0.35, _Night: [night, stars * byMoon, seedOfStars, 0] }), push: cameraPush(face), outputs: [`face${i}`], images: {} });
      second.lines.push(`save face${i} face${i}.f32`);
    });
    second.target('probe', ProbeSide * ProbeLevels, ProbeSide);
    second.step('whole.vert.spv', 'probe', reflects.probe, { globals: {}, outputs: ['probe'], images: Object.fromEntries(faces.map((_, i) => [`_BenchFace${i}`, `face${i}`])) });
    second.lines.push(`save ${cloudsLaidOver(second, reflects, drawnSky, cam, width, height)} sky.f32`, 'save probe probe.f32');
  }));
  second.run(t);
  return moments.map((_, n) => ({
    globals: { _FarHaze: airs[n].line, unity_FogColor: [...airs[n].mean, 1], ...skyLight(faces.map((_f, i) => second.read(`${n}-face${i}.f32`)), side, plan.shadeKept), _CloudShadowRect: rect, _CloudShadowHere: shadowOver(airs[n].shadow) },
    pictures: { behind: second.read(`${n}-sky.f32`), probe: second.read(`${n}-probe.f32`), shadows: airs[n].shadow },
  }));
}
