// What a crew meets on a crossing drawn without Unity, from a raft's deck, by the game's own sea and sign shaders: a shore's sign over its far island, or one of the six things half way (Inputs/CrossingLaid.cs), many pictures from a list of views. `node tools/sea-bench/crossing.mjs <views.json> <folder> [--only name,name] [--fine 1|2] [--part 0/4]`: a view { name, hour, weather, looks, yaw, pitch, fov, eye, size, world, crossing: { crossing: '<a sign or a thing>', metres, bearing, turn } }.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { run as ran } from '../sky-bench/bench.mjs';
import { Steps, behindOf, compiled, seaPlainBuilt, material_, options, seaKeywordOf, seaProgram, smallWaves, spvOf, vec4Picture } from './bench.mjs';
import { ProbeLevels, ProbeSide, ShadowTexels, eyeGlobals, shrunk } from './lib.mjs';
import { countedShader, saidOf } from '../ashore-bench/counting.mjs';
import { bearing, inputs as skyInputs, lookOf, tools } from '../sky-bench/bench.mjs';
import { camera, linearToRgb, png, toneNumbers } from '../sky-bench/lib.mjs';

const toneCurve = resolve(dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Boat/Scripts/Sky/ToneCurve.cs');
const both = (a, b) => ({ ...b, ...Object.fromEntries(['separate_images', 'separate_samplers'].map((k) => [k, [...(b[k] ?? []), ...(a[k] ?? []).filter((x) => !(b[k] ?? []).some((y) => y.binding === x.binding))]])) });
const counted = process.argv.includes('--count');
const sides = { vertices: 1, triangles: 1 };

function seen(view, fine) {
  const v = options(['--looks', view.looks ?? 'all', '--hour', String(view.hour ?? 9.5), '--weather', view.weather ?? 'wind=1.6', '--yaw', String(view.yaw), '--pitch', String(view.pitch ?? 0), '--fov', String(view.fov ?? 60),
    '--eye', String(view.eye ?? 1.6), '--x', String(view.x ?? 3000), '--z', String(view.z ?? 3300), '--world', String(view.world ?? 2400), '--size', view.size ?? '960x540', ...(view.month !== undefined ? ['--month', String(view.month)] : [])]);
  return { ...v, fine };
}

export function drawMoments(view, times, folder, fine, tag) {
  const t = tools(), v = seen(view, fine), run = join(folder, `run-${tag}`);
  mkdirSync(run, { recursive: true });
  const seaDll = seaPlainBuilt(t);
  const skyFolder = skyInputs(t, { ...v, weather: v.weather.split(',').filter((p) => p && !/^(wind|loose)=/.test(p)).join(',') });
  const sky = JSON.parse(readFileSync(join(skyFolder, 'inputs.json'), 'utf8')), spv = spvOf(sky.keyword), reflects = compiled(t, sky.keyword);
  v.yaw = bearing(v.yaw, sky.globals);
  const wide = v.width * fine, high = v.height * fine;
  const jobs = times.map((time, i) => ({ time, into: join(run, `m${i}`) }));
  const met = Object.fromEntries(Object.entries(view.crossing).map(([k, x]) => [k === 'crossing' ? k : `crossing-${k}`, x]));
  writeFileSync(join(run, 'many.txt'), jobs.map((j) => [j.into, `sky=${skyFolder}`, `material=${material_()}`, `seed=${v.seed}`, `world=${Number(v.world) + j.time}`, `hour=${v.hour}`, `x=${v.x}`, `z=${v.z}`, `eye=${v.eye}`, `yaw=${v.yaw}`, `pitch=${v.pitch}`, `fov=${v.fov}`,
    `weather=${v.weather}`, 'foam=held', 'foam-seconds=0', ...(view.glow ? ['glow=1'] : []), ...(view.boat === null ? [] : [`boat=${view.boat ?? '-0.55,-0.9,0,0.2'}`, 'aboard=1']), ...Object.entries({ 'crossing-bearing': v.yaw, ...met, 'crossing-pixels': high }).map(([k, x]) => `${k}=${x}`)].join('\t')).join('\n') + '\n');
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
  const facts = [];
  jobs.forEach((j, n) => {
    const sea = seas[n], crossing = read(j.into, 'crossing.json'), eye = sea.globals._WorldSpaceCameraPos;
    facts.push({ time: j.time, met: crossing.met / 3, share: crossing.signs.map((s) => s.share), rocks: (crossing.rocks ?? []).map((r) => r.count / 3), white: (crossing.rocks ?? []).map((r) => r.foam / 3), swell: (crossing.rocks ?? []).map((r) => r.globals._RockTide[0]) });
    for (const name of ['solid', 'lit', 'graded', 'toned']) seq.target(`${name}${n}`, wide, high);
    seq.lines.push(`depth solidDeep${n} ${wide} ${high}`, `depth deep${n} ${wide} ${high}`);
    const sun = sea.globals._BenchSunLight.map((c) => c * behind.globals._CloudShadowHere);
    const g = { ...sky.globals, ...sea.globals, ...behind.globals, _MainLightColor: sun, ...lookOf(cam, eye, wide, high), ...eyeGlobals(cam, eye, wide, high), ...tone, ...v.sets };
    smallWaves(seq, reflects, g, [0, 1, 2]);
    mesh(`sea${n}`, j.into, 'sea');
    for (const name of ['met', 'sign', 'path']) mesh(`${name}${n}`, j.into, name);
    const raft = sea.globals._BenchRaft?.[0] ?? 0;
    if (raft) mesh(`raft${n}`, j.into, 'raft');
    (crossing.rocks ?? []).forEach((r, k) => {
      for (const [name, file] of [[`rock${n}x${k}`, `rock${k}`], [`rockfoam${n}x${k}`, `rock${k}foam`]].slice(0, r.foam ? 2 : 1)) {
        for (const kind of Object.keys(sides)) writeFileSync(join(seq.folder, `${name}-${kind}.bin`), readFileSync(join(j.into, `${file}-${kind}.bin`)));
        seq.lines.push(`mesh ${name} ${name}-vertices.bin ${name}-triangles.bin ${name.startsWith('rockfoam') ? '3,4' : '3,4,4'}`);
      }
      if (r.foam) seq.texture(`plan${n}x${k}`, { dims: 2, width: 48, height: 48, depth: 1, mips: 1, channels: 2, wrap: 'clamp', filter: 'linear', data: new Float32Array(new Uint8Array(readFileSync(join(j.into, `rock${k}-plan.f32`))).buffer) });
    });
    if (crossing.gull) {
      for (const kind of Object.keys(sides)) writeFileSync(join(seq.folder, `gull${n}-${kind}.bin`), readFileSync(join(j.into, `gull-${kind}.bin`)));
      seq.lines.push(`mesh gull${n} gull${n}-vertices.bin gull${n}-triangles.bin 3,3,4`);
    }
    const lit = { _BenchProbe: 'probe', _CloudShadowTex: 'shadows' };
    for (const [into, deep] of [[`solid${n}`, `solidDeep${n}`], [`lit${n}`, `deep${n}`]]) {
      seq.step('whole.vert.spv', 'behind', reflects.behind, { globals: g, outputs: [into], images: { _BenchBehind: 'behind' } });
      seq.step('met.vert.spv', 'met', reflects.met, { globals: g, outputs: [into], depth: deep, draw: { mesh: `met${n}`, count: crossing.met } });
      (crossing.rocks ?? []).forEach((r, k) => seq.step('rock.vert.spv', 'rock', reflects.rockSeen, { globals: { ...g, ...r.globals }, outputs: [into], images: lit, depth: deep, draw: { mesh: `rock${n}x${k}`, count: r.count } }));
      (crossing.gulls ?? []).forEach((globals) => seq.step('gull.vert.spv', 'gull', both(reflects.gull, reflects.gullSeen), { globals: { ...g, _Back: [0.34, 0.38, 0.43, 1], ...globals }, outputs: [into], images: lit, depth: deep, draw: { mesh: `gull${n}`, count: crossing.gull } }));
      if (raft) seq.step('near.vert.spv', 'near', reflects.near, { globals: { ...g, _BenchGround: 0 }, outputs: [into], depth: deep, draw: { mesh: `raft${n}`, count: raft } });
    }
    const drawn = seaProgram(t, spv, seaKeywordOf(g));
    seq.step(drawn.vert, drawn.name, drawn.reflect, {
      globals: g, outputs: [`lit${n}`], depth: `deep${n}`, draw: { mesh: `sea${n}`, count: sea.globals._BenchTriangles[0] },
      images: { ...lit, _SeaSmall0: 'small0', _SeaSmall1: 'small1', _SeaSmall2: 'small2', _CameraOpaqueTexture: `solid${n}`, _CameraDepthTexture: `solidDeep${n}` },
    });
    (crossing.rocks ?? []).forEach((r, k) => r.foam && seq.step('rockfoam.vert.spv', 'rockfoam', both(reflects.rockfoam, reflects.rockfoamSeen), { globals: { ...g, ...r.globals }, outputs: [`lit${n}`], images: { ...lit, _RockPlan: `plan${n}x${k}` }, depth: `deep${n}`, draw: { mesh: `rockfoam${n}x${k}`, count: r.foam }, mix: true }));
    if (counted) for (const [name, said, reads, mesh] of [['rock', reflects.rockSeen, lit, 'count'], ['rockfoam', both(reflects.rockfoam, reflects.rockfoamSeen), { ...lit, _RockPlan: `plan${n}x0` }, 'foam']]) {
      const r = crossing.rocks[0], foam = mesh === 'foam', deep = foam ? `deep${n}` : `countDeep${n}`;
      countedShader(ran, t, spv, name);
      seq.target(`${name}Counts${n}`, wide, high);
      if (!foam) seq.lines.push(`depth ${deep} ${wide} ${high}`);
      seq.step(`${name}.vert.spv`, `${name}-counted`, said, { globals: { ...g, ...r.globals }, outputs: [`${name}Counts${n}`], images: reads, depth: deep, draw: { mesh: `${name}${n}x0`, count: r[mesh] } });
      seq.lines.push(`save ${name}Counts${n} ${name}Counts${n}.f32`);
    }
    for (const s of crossing.signs) seq.step('sign.vert.spv', 'sign', reflects.signSeen, { globals: { ...g, ...s.globals }, outputs: [`lit${n}`], depth: `deep${n}`, draw: s.mesh === 'path' ? { mesh: `path${n}`, count: crossing.path } : { mesh: `sign${n}`, count: crossing.cards }, images: lit, mix: true });
    seq.step('tone.vert.spv', 'tone', reflects.tone, { globals: g, outputs: [`toned${n}`], images: { _BlitTexture: `lit${n}` } });
    seq.lines.push(`save toned${n} toned${n}.f32`);
  });
  seq.run(t);
  const pictures = jobs.map((_, n) => png(v.width, v.height, linearToRgb(shrunk(seq.read(`toned${n}.f32`), wide, high, fine), v.width, v.height)));
  if (counted) facts.forEach((f, n) => Object.assign(f, Object.fromEntries(['rock', 'rockfoam'].map((name) => [name, saidOf(seq.read(`${name}Counts${n}.f32`), wide)]))));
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
      const { pictures, facts } = drawMoments(view, [view.time ?? 0], folder, fine, `${view.name}`);
      writeFileSync(join(folder, `${view.name}.png`), pictures[0]);
      console.log(`${view.name} in ${((Date.now() - began) / 1000).toFixed(0)} s ${JSON.stringify(facts[0])}`);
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
