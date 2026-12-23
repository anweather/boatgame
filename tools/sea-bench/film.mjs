// A film from a raft's deck, drawn without Unity by the sea bench's own passes: the sky at keys along a day (each a whole sky of the sky bench: clouds kept over many frames, probe, haze, shadows) laid one into the next, and the sea, its waves and the raft drawn anew each frame at its own moment. `node film.mjs <plan.json> <folder> keys|frames <part> <parts>`: plan { width, height, seed, x, z, yaw, pitch, fov, weather, looks, more, sets, cloudFrames, keys: [{ world, hour }], frames: [{ world, key }] }, key a number between two of the keys.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { Steps, behindOf, compiled, material_, seaDll, smallWaves, spvOf, vec4Picture } from './bench.mjs';
import { inputs as skyInputs, lookOf, tools } from '../sky-bench/bench.mjs';
import { camera, linearToRgb, png, toneNumbers } from '../sky-bench/lib.mjs';
import { ProbeLevels, ProbeSide, ShadowTexels, eyeGlobals } from './lib.mjs';

const [planFile, folderAsked, what, part = '0', parts = '1'] = process.argv.slice(2);
const plan = JSON.parse(readFileSync(planFile, 'utf8')), folder = resolve(folderAsked), t = tools();
const mine = (list) => list.map((v, i) => ({ ...v, i })).filter((v) => v.i % Number(parts) === Number(part));
const skyWeather = plan.weather.split(',').filter((p) => p && !/^(wind|loose)=/.test(p)).join(',');
const skyOf = (k) => skyInputs(t, { seed: plan.seed, world: k.world.toFixed(2), hour: k.hour.toFixed(4), x: plan.x, z: plan.z, eye: '1.7', weather: skyWeather, looks: plan.looks, month: plan.month ?? '' });
const cam = camera({ yaw: plan.yaw, pitch: plan.pitch, fov: plan.fov, width: plan.width, height: plan.height });

function seaMany(jobs, tag) {
  const lines = jobs.map((j) => [j.into, `sky=${j.sky}`, `material=${material_()}`, `seed=${plan.seed}`, `world=${j.world}`, `hour=${j.hour}`, `x=${plan.x}`, `z=${plan.z}`, 'eye=1.7', `yaw=${plan.yaw}`, `weather=${plan.weather}`, 'foam=held', 'foam-seconds=0', ...Object.entries(plan.more).map(([k, v]) => `${k}=${v}`)].join('\t'));
  const list = join(folder, `many-${tag}.txt`);
  writeFileSync(list, lines.join('\n') + '\n');
  execFileSync(t.dotnet, [seaDll, 'many', list], { env: t.env, stdio: ['ignore', 'ignore', 'inherit'] });
}

mkdirSync(folder, { recursive: true });
const keyJson = (i) => join(folder, 'keys', `${i}.json`);
if (what === 'keys') {
  mkdirSync(join(folder, 'keys'), { recursive: true });
  const todo = mine(plan.keys).filter((k) => !existsSync(keyJson(k.i)));
  for (const k of todo) {
    const began = Date.now(), skyFolder = skyOf(k), into = join(folder, `k${k.i}`);
    seaMany([{ into, sky: skyFolder, world: k.world, hour: k.hour }], `k${part}`);
    const sky = JSON.parse(readFileSync(join(skyFolder, 'inputs.json'), 'utf8')), sea = JSON.parse(readFileSync(join(into, 'sea.json'), 'utf8'));
    const reflects = compiled(t, sky.keyword);
    const v = { ...plan, frames: plan.cloudFrames, sets: plan.sets };
    const b = behindOf(t, reflects, spvOf(sky.keyword), v, sky, sea, skyFolder, join(folder, `run${part}`));
    const { textures, ...rest } = sky;
    writeFileSync(keyJson(k.i), JSON.stringify({ folder: b.folder, globals: b.globals, skyFolder, keyword: sky.keyword }));
    rmSync(into, { recursive: true, force: true });
    console.log(`key ${k.i} hour ${k.hour.toFixed(3)} in ${((Date.now() - began) / 1000).toFixed(1)} s`);
  }
} else {
  const png0 = (i) => join(folder, 'frames', `${String(i).padStart(5, '0')}.png`);
  mkdirSync(join(folder, 'frames'), { recursive: true });
  const all = mine(plan.frames).filter((f) => !existsSync(png0(f.i)));
  const keys = new Map(), key = (i) => {
    if (!keys.has(i)) {
      if (keys.size > 6) keys.delete(keys.keys().next().value);
      const k = JSON.parse(readFileSync(keyJson(i), 'utf8')), f32 = (n) => new Float32Array(new Uint8Array(readFileSync(join(k.folder, n))).buffer);
      keys.set(i, { ...k, sky: JSON.parse(readFileSync(join(k.skyFolder, 'inputs.json'), 'utf8')), pictures: { behind: f32('sky.f32'), probe: f32('probe.f32'), shadows: f32('shadow.f32') } });
    }
    return keys.get(i);
  };
  const lerp = (a, b, s) => (typeof a === 'number' && typeof b === 'number' ? a + (b - a) * s : Array.isArray(a) && Array.isArray(b) && a.length === b.length ? a.map((x, i) => lerp(x, b[i], s)) : a);
  const mixed = (a, b, s) => Object.fromEntries(Object.keys(a).map((n) => [n, n in b ? lerp(a[n], b[n], s) : a[n]]));
  const picture = (a, b, s) => (s === 0 ? a : a.map((x, i) => x + (b[i] - x) * s));
  const batch = plan.batch ?? 12;
  for (let at = 0; at < all.length; at += batch) {
    const began = Date.now(), now = all.slice(at, at + batch), run = join(folder, `run${part}`);
    const jobs = now.map((f) => {
      const a = Math.min(Math.floor(f.key), plan.keys.length - 2), s = f.key - a, ka = plan.keys[a], kb = plan.keys[a + 1];
      return { ...f, a, s, hour: ka.hour + (kb.hour - ka.hour) * s, sky: key(a).skyFolder, into: join(folder, `f${part}-${f.i}`) };
    });
    seaMany(jobs, `f${part}`);
    const made = (Date.now() - began) / 1000;
    const spv = spvOf(key(jobs[0].a).keyword), reflects = compiled(t, key(jobs[0].a).keyword);
    const seas = jobs.map((j) => JSON.parse(readFileSync(join(j.into, 'sea.json'), 'utf8')));
    const seq = new Steps(run, spv, { ...seas[0].textures, _CloudRegion: 1, _CloudRegion2: 1 });
    for (const [name, tex] of Object.entries(seas[0].textures)) seq.texture(name, { ...tex, data: new Float32Array(readFileSync(join(jobs[0].into, tex.file)).buffer.slice(0)) });
    const k0 = key(jobs[0].a);
    for (const name of ['_CloudRegion', '_CloudRegion2']) seq.texture(name, { ...k0.sky.textures[name], path: join(k0.skyFolder, k0.sky.textures[name].file) });
    seq.lines.push('storage ping 256 256 3 1 4 clamp nearest', 'storage pong 256 256 3 1 4 clamp nearest');
    for (const i of [0, 1, 2]) seq.lines.push(`storage small${i} 256 256 1 9 4 repeat linear`);
    for (let n = 0; n < jobs.length; n++) {
      for (const name of ['lit', 'toned']) seq.target(`${name}${n}`, plan.width, plan.height);
      seq.lines.push(`depth deep${n} ${plan.width} ${plan.height}`);
    }
    jobs.forEach((j, n) => {
      const a = key(j.a), b = key(j.a + 1), sea = seas[n];
      seq.texture(`behind${n}`, vec4Picture(plan.width, plan.height, picture(a.pictures.behind, b.pictures.behind, j.s)));
      seq.texture(`probe${n}`, vec4Picture(ProbeSide * ProbeLevels, ProbeSide, picture(a.pictures.probe, b.pictures.probe, j.s)));
      seq.texture(`shadows${n}`, vec4Picture(ShadowTexels, ShadowTexels, picture(a.pictures.shadows, b.pictures.shadows, j.s)));
      const behind = mixed(a.globals, b.globals, j.s), sky = mixed(a.sky.globals, b.sky.globals, j.s), eye = sea.globals._WorldSpaceCameraPos;
      const sun = sea.globals._BenchSunLight.map((c) => c * behind._CloudShadowHere);
      const g = { ...sky, ...sea.globals, ...behind, _MainLightColor: sun, ...lookOf(cam, eye, plan.width, plan.height), ...eyeGlobals(cam, eye, plan.width, plan.height), ...toneNumbers(readFileSync(resolve(t.root ?? '.', 'unity/Assets/Boat/Scripts/Sky/ToneCurve.cs'), 'utf8')), ...plan.sets };
      smallWaves(seq, reflects, g, [0, 1, 2]);
      for (const m of ['sea', 'raft']) for (const kind of ['vertices', 'triangles']) writeFileSync(join(run, `${m}${n}-${kind}.bin`), readFileSync(join(j.into, `${m}-${kind}.bin`)));
      seq.lines.push(`mesh sea${n} sea${n}-vertices.bin sea${n}-triangles.bin`, `mesh raft${n} raft${n}-vertices.bin raft${n}-triangles.bin`);
      seq.step('whole.vert.spv', 'behind', reflects.behind, { globals: g, outputs: [`lit${n}`], images: { _BenchBehind: `behind${n}` } });
      seq.step('sea.vert.spv', 'sea', reflects.sea, {
        globals: g, outputs: [`lit${n}`], depth: `deep${n}`, draw: { mesh: `sea${n}`, count: sea.globals._BenchTriangles[0] },
        images: { _BenchProbe: `probe${n}`, _CloudShadowTex: `shadows${n}`, _SeaSmall0: 'small0', _SeaSmall1: 'small1', _SeaSmall2: 'small2', _CameraOpaqueTexture: `behind${n}` },
      });
      seq.step('near.vert.spv', 'near', reflects.near, { globals: { ...g, _BenchGround: 0 }, outputs: [`lit${n}`], depth: `deep${n}`, draw: { mesh: `raft${n}`, count: sea.globals._BenchRaft[0] } });
      seq.step('tone.vert.spv', 'tone', reflects.tone, { globals: g, outputs: [`toned${n}`], images: { _BlitTexture: `lit${n}` } });
      seq.lines.push(`save toned${n} toned${n}.f32`);
    });
    seq.run(t);
    jobs.forEach((j, n) => {
      writeFileSync(png0(j.i), png(plan.width, plan.height, linearToRgb(seq.read(`toned${n}.f32`), plan.width, plan.height)));
      rmSync(j.into, { recursive: true, force: true });
    });
    console.log(`frames ${jobs[0].i} to ${jobs.at(-1).i} in ${((Date.now() - began) / 1000).toFixed(1)} s (inputs ${made.toFixed(1)})`);
  }
}
