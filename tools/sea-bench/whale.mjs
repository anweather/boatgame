// The whale met on a crossing (#1502) drawn without Unity, from a raft's deck, by the game's own sea, whale and spout shaders: pictures and films from a list of views, many moments in one run of the host. `node tools/sea-bench/whale.mjs <views.json> <folder> [--only name,name] [--fine 1|2] [--every 0.25] [--part 0/1]`: a view { name, hour, weather, looks, yaw, pitch, fov, eye, size, world, whale: { whale, company, far, side, ... }, boat, film: { from, to, every } }; a film's frames go to <folder>/<name>/, those already there kept (`--part 0/4` draws every fourth), to be joined by whale-film.py with the sounds the game gives them.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Steps, behindOf, compiled, material_, options, seaDll, seaKeywordOf, seaPlainBuilt, seaProgram, smallWaves, spvOf, vec4Picture } from './bench.mjs';
import { ProbeLevels, ProbeSide, ShadowTexels, eyeGlobals, shrunk } from './lib.mjs';
import { bearing, inputs as skyInputs, lookOf, tools } from '../sky-bench/bench.mjs';
import { camera, linearToRgb, png, toneNumbers } from '../sky-bench/lib.mjs';

const toneCurve = resolve(dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Boat/Scripts/Sky/ToneCurve.cs');
const sides = { vertices: 1, triangles: 1 };

function seen(view, fine) {
  const v = options(['--looks', view.looks ?? 'all', '--hour', String(view.hour ?? 9.5), '--weather', view.weather ?? 'wind=1.6', '--yaw', String(view.yaw), '--pitch', String(view.pitch ?? 0), '--fov', String(view.fov ?? 60),
    '--eye', String(view.eye ?? 1.6), '--x', String(view.x ?? 3000), '--z', String(view.z ?? 3300), '--world', String(view.world ?? 2400), '--size', view.size ?? '960x540', ...(view.month !== undefined ? ['--month', String(view.month)] : [])]);
  return { ...v, fine };
}

export function drawMoments(view, times, folder, fine, tag) {
  const t = tools(), v = seen(view, fine), run = join(folder, `run-${tag}`);
  mkdirSync(run, { recursive: true });
  seaPlainBuilt(t);
  const skyFolder = skyInputs(t, { ...v, weather: v.weather.split(',').filter((p) => p && !/^(wind|loose)=/.test(p)).join(',') });
  const sky = JSON.parse(readFileSync(join(skyFolder, 'inputs.json'), 'utf8')), spv = spvOf(sky.keyword), reflects = compiled(t, sky.keyword);
  v.yaw = bearing(v.yaw, sky.globals);
  const wide = v.width * fine, high = v.height * fine;
  const jobs = times.map((time, i) => ({ time, into: join(run, `m${i}`) }));
  const whale = Object.fromEntries(Object.entries(view.whale).map(([k, x]) => [k === 'whale' ? k : `whale-${k}`, x]));
  writeFileSync(join(run, 'many.txt'), jobs.map((j) => [j.into, `sky=${skyFolder}`, `material=${material_()}`, `seed=${v.seed}`, `world=${Number(v.world) + j.time}`, `hour=${v.hour}`, `x=${v.x}`, `z=${v.z}`, `eye=${v.eye}`, `yaw=${v.yaw}`, `pitch=${v.pitch}`, `fov=${v.fov}`,
    `weather=${v.weather}`, 'foam=held', 'foam-seconds=0', ...(view.boat === null ? [] : [`boat=${view.boat ?? '-0.55,-0.9,0,0.2'}`, 'aboard=1']), ...Object.entries({ ...whale, 'whale-pixels': high, whale: (view.whale.whale ?? 0) + j.time }).map(([k, x]) => `${k}=${x}`)].join('\t')).join('\n') + '\n');
  execFileSync(t.dotnet, [seaDll, 'many', join(run, 'many.txt')], { env: t.env, stdio: ['ignore', 'ignore', 'inherit'] });
  const read = (into, f) => JSON.parse(readFileSync(join(into, f), 'utf8'));
  const seas = jobs.map((j) => read(j.into, 'sea.json')), behind = behindOf(t, reflects, spv, v, sky, seas[0], skyFolder, run);
  const cam = camera({ yaw: v.yaw, pitch: v.pitch, fov: v.fov, width: v.width, height: v.height }), tone = toneNumbers(readFileSync(toneCurve, 'utf8'));
  const seq = new Steps(join(run, 'draw'), spv, { ...seas[0].textures, _CloudRegion: 1, _CloudRegion2: 1 });
  for (const [name, tex] of Object.entries(seas[0].textures)) seq.texture(name, { ...tex, data: new Float32Array(readFileSync(join(jobs[0].into, tex.file)).buffer.slice(0)) });
  for (const name of ['_CloudRegion', '_CloudRegion2']) seq.texture(name, { ...sky.textures[name], path: join(skyFolder, sky.textures[name].file) });
  const kept = (file) => new Float32Array(new Uint8Array(readFileSync(join(behind.folder, file))).buffer);
  seq.texture('behind', vec4Picture(v.width, v.height, kept('sky.f32')));
  seq.texture('probe', vec4Picture(ProbeSide * ProbeLevels, ProbeSide, kept('probe.f32')));
  seq.texture('shadows', vec4Picture(ShadowTexels, ShadowTexels, kept('shadow.f32')));
  seq.lines.push('storage ping 256 256 3 1 4 clamp nearest', 'storage pong 256 256 3 1 4 clamp nearest');
  for (const i of [0, 1, 2]) seq.lines.push(`storage small${i} 256 256 1 9 4 repeat linear`);
  const mesh = (name, from, file) => {
    for (const kind of Object.keys(sides)) writeFileSync(join(seq.folder, `${name}-${kind}.bin`), readFileSync(join(from, `${file}-${kind}.bin`)));
    seq.lines.push(`mesh ${name} ${name}-vertices.bin ${name}-triangles.bin`);
  };
  for (const name of ['whale', 'spout', 'tail']) mesh(name, jobs[0].into, name);
  const facts = [];
  jobs.forEach((j, n) => {
    const sea = seas[n], whales = read(j.into, 'whales.json'), eye = sea.globals._WorldSpaceCameraPos;
    facts.push({ time: j.time, whales: whales.map(({ into, notch, near }) => ({ into, notch, near })) });
    for (const name of ['solid', 'lit', 'graded', 'toned']) seq.target(`${name}${n}`, wide, high);
    seq.lines.push(`depth solidDeep${n} ${wide} ${high}`, `depth deep${n} ${wide} ${high}`);
    const sun = sea.globals._BenchSunLight.map((c) => c * behind.globals._CloudShadowHere);
    const g = { ...sky.globals, ...sea.globals, ...behind.globals, _MainLightColor: sun, ...lookOf(cam, eye, wide, high), ...eyeGlobals(cam, eye, wide, high), ...tone, ...v.sets };
    smallWaves(seq, reflects, g, [0, 1, 2]);
    mesh(`sea${n}`, j.into, 'sea');
    const raft = sea.globals._BenchRaft?.[0] ?? 0;
    if (raft) mesh(`raft${n}`, j.into, 'raft');
    const lit = { _BenchProbe: 'probe', _CloudShadowTex: 'shadows' };
    for (const [into, deep] of [[`solid${n}`, `solidDeep${n}`], [`lit${n}`, `deep${n}`]]) {
      seq.step('whole.vert.spv', 'behind', reflects.behind, { globals: g, outputs: [into], images: { _BenchBehind: 'behind' } });
      if (!raft) seq.step('near.vert.spv', 'near', reflects.near, { globals: { ...g, _BenchGround: 0, unity_MatrixVP: Array(16).fill(0) }, outputs: [into], depth: deep, draw: { mesh: 'spout', count: 3 } });
      for (const w of whales) seq.step('whale.vert.spv', 'whale', reflects.whaleSeen, { globals: { ...g, ...w.globals }, outputs: [into], depth: deep, draw: { mesh: 'whale', count: sea.globals._Benchwhale[0] }, images: lit });
      if (raft) seq.step('near.vert.spv', 'near', reflects.near, { globals: { ...g, _BenchGround: 0 }, outputs: [into], depth: deep, draw: { mesh: `raft${n}`, count: raft } });
    }
    const drawn = seaProgram(t, spv, seaKeywordOf(g), false, false, true);
    seq.step(drawn.vert, drawn.name, drawn.reflect, {
      globals: g, outputs: [`lit${n}`], depth: `deep${n}`, draw: { mesh: `sea${n}`, count: sea.globals._BenchTriangles[0] },
      images: { ...lit, _SeaSmall0: 'small0', _SeaSmall1: 'small1', _SeaSmall2: 'small2', _CameraOpaqueTexture: `solid${n}`, _CameraDepthTexture: `solidDeep${n}` },
    });
    for (const w of whales)
      for (const s of w.spouts) seq.step('spout.vert.spv', 'spout', reflects.spoutSeen, { globals: { ...g, ...s.globals }, outputs: [`lit${n}`], depth: `deep${n}`, draw: { mesh: s.kind ? 'tail' : 'spout', count: sea.globals[s.kind ? '_Benchtail' : '_Benchspout'][0] }, images: lit, mix: true });
    seq.step('tone.vert.spv', 'tone', reflects.tone, { globals: g, outputs: [`toned${n}`], images: { _BlitTexture: `lit${n}` } });
    seq.lines.push(`save toned${n} toned${n}.f32`);
  });
  seq.run(t);
  const pictures = jobs.map((_, n) => png(v.width, v.height, linearToRgb(shrunk(seq.read(`toned${n}.f32`), wide, high, fine), v.width, v.height)));
  rmSync(run, { recursive: true, force: true });
  return { pictures, facts, yaw: v.yaw };
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), after = (n, otherwise) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : otherwise);
  const list = JSON.parse(readFileSync(args[0], 'utf8')), folder = resolve(args[1]), only = after('only', '').split(',').filter(Boolean), fine = Number(after('fine', 2));
  const [part, parts] = after('part', '0/1').split('/').map(Number);
  mkdirSync(folder, { recursive: true });
  for (const view of list.filter((w) => !only.length || only.includes(w.name))) {
    const began = Date.now();
    if (!view.film) {
      const { pictures, facts } = drawMoments(view, [0], folder, fine, `${view.name}`);
      writeFileSync(join(folder, `${view.name}.png`), pictures[0]);
      console.log(`${view.name} in ${((Date.now() - began) / 1000).toFixed(0)} s ${JSON.stringify(facts[0].whales)}`);
      continue;
    }
    const { from, to } = view.film, every = Number(after('every', view.film.every ?? 0.125)), into = join(folder, view.name), all = [];
    mkdirSync(into, { recursive: true });
    for (let i = 0; from + i * every < to - 1e-6; i++) if (i % parts === part && !existsSync(join(into, `${String(i).padStart(4, '0')}.png`))) all.push(i);
    for (let at = 0; at < all.length; at += 12) {
      const some = all.slice(at, at + 12), { pictures } = drawMoments(view, some.map((i) => from + i * every), folder, fine, `${view.name}-${part}`);
      some.forEach((i, n) => writeFileSync(join(into, `${String(i).padStart(4, '0')}.png`), pictures[n]));
    }
    console.log(`${view.name} part ${part} of ${parts}: ${all.length} frames in ${((Date.now() - began) / 1000).toFixed(0)} s`);
  }
}
