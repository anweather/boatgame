// A walk through a town filmed without Unity: the town made once (Meshes/Film.cs), its way found and its body checked on the drawn triangles (Meshes/Body.cs), its frames worked out (walk.mjs), drawn by a few hosts side by side that keep the town in memory (film.c) and joined by ffmpeg. Usage: tools/kit-bench/README.md.
import { closeSync, existsSync, mkdirSync, openSync, readFileSync, readSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { spawn, spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { cpus } from 'node:os';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { run, tools } from '../sky-bench/bench.mjs';
import { toneNumbers, uniformBlock } from '../sky-bench/lib.mjs';
import { Glows, Pictures, compiled, indoorsOf, lightOf, meshesBuilt } from './bench.mjs';
import { box, linear, materials, painting, readPng, seenFrom, seenFromSun, seenInWater, skyLight, toSun, under } from './lib.mjs';
import { framed, joined, lightAt, mostTurn } from './walk.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), boat = join(root, 'unity/Assets/Boat'), build = join(here, 'build');
const ShadowSize = 8192, Canopies = 40, Lamps = 72, Rooms = 12, RoomLit = 13;
const Own = ['_BenchCarried', '_BaseColor', '_Smoothness', '_BenchLayer', '_BenchEmission'];

function hostBuilt(t) {
  const host = join(build, 'film'), from = [join(here, 'film.c'), join(here, '../sky-bench/host.c')];
  if (!existsSync(host) || from.some((f) => statSync(f).mtimeMs > statSync(host).mtimeMs)) run('cc', ['-O2', '-march=native', '-o', host, from[0], '-lvulkan', '-lm'], t.env);
  return host;
}

export function filmFolder(walk) {
  return join(build, `film-${walk.name}`);
}

export function made(t, walk) {
  const folder = filmFolder(walk), dll = meshesBuilt(t), ask = JSON.stringify({ key: walk.key, hour: walk.hour ?? 0, about: walk.about, takes: [], folk: walk.folk ?? [], canoe: walk.canoe ?? false });
  const stamp = createHash('sha1').update(ask).update(readFileSync(join(dirname(dll), 'Boat.World.dll'))).update(readFileSync(join(here, 'Meshes/Film.cs'))).update(readFileSync(join(here, 'Meshes/Scene.cs'))).update(readFileSync(join(here, 'Meshes/Program.cs'))).digest('hex');
  mkdirSync(folder, { recursive: true });
  const kept = join(folder, 'made.txt');
  if (!existsSync(kept) || readFileSync(kept, 'utf8') !== stamp) {
    writeFileSync(join(folder, 'ask.json'), ask);
    run(t.dotnet, [dll, folder, 'film', join(folder, 'ask.json')], t.env);
    writeFileSync(kept, stamp);
  }
  return { folder, dll, film: JSON.parse(readFileSync(join(folder, 'film.json'), 'utf8')) };
}

const place = (p) => (p ? { at: p.at, home: p.home, up: p.up ?? 0, level: p.level ?? false } : null);

export function planned(t, walk, { folder, dll }, fps) {
  const ask = JSON.stringify({ key: walk.key, about: walk.about, takes: walk.takes.map((k) => ({ free: k.free ?? false, places: k.places.map(place), looks: (k.looks ?? []).map((l) => place(l.to)) })) });
  const stamp = createHash('sha1').update(ask).update(readFileSync(join(folder, 'made.txt'))).update(readFileSync(join(here, 'Meshes/Body.cs'))).digest('hex'), kept = join(folder, 'routed.txt');
  if (!existsSync(kept) || readFileSync(kept, 'utf8') !== stamp) {
    writeFileSync(join(folder, 'places.json'), ask);
    run(t.dotnet, [dll, folder, 'route', join(folder, 'places.json')], t.env);
    writeFileSync(kept, stamp);
  }
  let first = 0;
  return JSON.parse(readFileSync(join(folder, 'route.json'), 'utf8')).map((route, k) => {
    const take = walk.takes[k], { frames, seconds, placeTime } = framed(take, route, fps, route.looks), out = { ...take, route, frames, seconds, placeTime, first };
    first += frames.length;
    return out;
  });
}

export function checked(t, { folder, dll }, takes, fps) {
  const frames = takes.flatMap((k, i) => k.frames.map((f) => ({ ...f, take: i })));
  writeFileSync(join(folder, 'feet.json'), JSON.stringify({ radius: 0.15, tall: frames.map((f) => (takes[f.take].stature ?? 1.65) + 0.05), feet: frames.map((f) => f.feet) }));
  run(t.dotnet, [dll, folder, 'body', join(folder, 'feet.json')], t.env);
  const said = JSON.parse(readFileSync(join(folder, 'body.json'), 'utf8')), faults = [], near = [];
  takes.forEach((k, i) => {
    k.route.faults.forEach((f) => faults.push(`take ${i}: ${f}`));
    const turn = mostTurn(k.frames, fps);
    if (turn > 40.5) faults.push(`take ${i}: the head turns ${turn.toFixed(0)} degrees a second`);
  });
  const grouped = (list, what, of) => {
    let last = null;
    said.forEach((s, n) => {
      const v = of(s, frames[n]), f = frames[n];
      if (!v) return (last = null);
      if (last && last.v === v && last.take === f.take) last.to = f.t;
      else list.push((last = { v, take: f.take, from: f.t, to: f.t, at: f.feet, what }));
    });
  };
  const touching = [], unfloored = [], close = [];
  grouped(touching, 'touches', (s) => s.touch);
  grouped(unfloored, 'no step under the feet', (s, f) => (takes[f.take].free ? null : s.under === null ? 'nothing' : Math.abs(s.under) > 0.2 ? `${s.under > 0 ? 'over' : 'under'} it` : null));
  grouped(close, 'close to the eye', (s) => s.close);
  const say = (g) => `take ${g.take}, ${g.from.toFixed(1)} to ${g.to.toFixed(1)} s, at ${g.at.map((v) => v.toFixed(2)).join(',')}: ${g.what}: ${g.v}`;
  faults.push(...[...touching, ...unfloored].map(say));
  near.push(...close.map(say));
  return { faults, near };
}

function faded(list, most, score, band) {
  const all = list.map((v) => ({ v, s: score(v) })).sort((a, b) => a.s - b.s), edge = all.length > most ? all[most].s : Infinity;
  return all.slice(0, most).map(({ v, s }) => ({ v, w: edge === Infinity ? 1 : Math.min(1, Math.max(0, (edge - s) / band)) })).filter((k) => k.w > 0);
}

export function shineAt(film, eye, at, light) {
  const near = eye.map((v, i) => v + 5 * (at[i] - v)), from = (p) => Math.hypot(...near.map((v, i) => p[i] - v)), four = (list) => (list.length ? list.flat() : [0, 0, 0, 0]);
  const caps = faded(film.canopies, Canopies, (c) => Math.hypot(c[0] - near[0], c[2] - near[2]) - 2 * c[3], 8);
  const rooms = film.rooms.map((r) => ({ r, d: Math.hypot(...eye.map((v, i) => r.at[i] + (i === 1 ? 1 : 0) - v)) })).sort((a, b) => a.d - b.d).slice(0, Rooms);
  const inside = rooms.flatMap(({ r, d }, i) => {
    const w = Math.min(1, Math.max(0, (RoomLit - d) / 3));
    return w > 0 ? indoorsOf([r], light, light).map((l) => ({ ...l, room: i + 1, colour: l.colour.map((c) => c * w) })) : [];
  }).slice(0, 40);
  const lamps = light.lit > 0 ? faded(film.lamps.filter((l) => !(l.look in Glows) || l.size > 0), Lamps, (l) => from(l.at) - 6 * l.size, 5) : [];
  const door = (r, i) => (r.doors[i] ? [...r.doors[i], i ? 1 : 9] : [0, 0, 0, 0]), burning = (p, k) => (p ? [...p, k] : [0, 0, 0, 0]), high = light.high ?? light.behind, low = light.low ?? light.behind;
  return {
    _KitRoomAt: four(rooms.map(({ r }) => r.at)), _KitRoomSize: four(rooms.map(({ r }) => r.size)), _KitRoomDoor: four(rooms.map(({ r }) => door(r, 0))), _KitRoomDoorTwo: four(rooms.map(({ r }) => door(r, 1))),
    _KitRoomFire: four(rooms.map(({ r }) => burning(r.fire, light.indoors[0]))), _KitRoomLamp: four(rooms.map(({ r }) => burning(r.lamp, light.indoors[1]))), _KitRooms: rooms.length,
    _BenchRoomAt: four(rooms.map(({ r }) => r.at)), _BenchRoomSize: four(rooms.map(({ r }) => r.size)),
    _BenchCanopies: caps.flatMap(({ v, w }) => [v[0], v[1], v[2], v[3] * w]), _BenchLamps: [...inside.flatMap((l) => [...l.at, l.reach]), ...lamps.flatMap(({ v }) => [...v.at, 4 + 7 * v.size])],
    _BenchLampColours: [...inside.flatMap((l) => [...l.colour, l.room]), ...lamps.flatMap(({ v, w }) => [...v.colour.map((c) => (0.65 * linear(c) + 0.2) * w * light.lit * (0.35 + 1.5 * v.size) * (v.look === 'cap.glowmoss' ? 0.55 : 1.4)), 0])],
    _BenchCounts: [caps.length, lamps.length + inside.length, light.shade, rooms.length], _BenchHaze: [...light.haze, 0, 0], _BenchGlowNow: Math.max(light.lit, 0.12),
    _BenchHigh: [...high.map(linear), 0], _BenchLow: [...low.map(linear), 0], _BenchGlow: [...light.glow.map(linear), 0],
  };
}

export function lightsOf(walk) {
  const plain = { ...lightOf({ light: {} }), glow: [0, 0, 0], haze: [900, 60], lit: 0.3, shade: 0.22, deepest: 0.025, indoors: [0.9, 0.8, 1, 0.7] };
  delete plain.pad;
  delete plain.figure;
  return Object.fromEntries(Object.entries(walk.lights).map(([k, v]) => [k, { ...plain, high: plain.behind, low: plain.behind, ...v }]));
}

function manifest(folder, film, [width, height], fine, reflects, wet) {
  const seq = new Pictures(folder), laid = materials(boat), [w, h] = [width * fine, height * fine], paintings = {}, spv = join(build, 'spv');
  const texture = (name, p, wrap, filter) => seq.texture(name, { dims: 2, width: p.width, height: p.height, depth: 1, mips: p.mips, channels: 4, wrap, filter, data: p.data });
  texture('white', { width: 1, height: 1, mips: 1, data: new Float32Array([1, 1, 1, 1]) }, 'repeat', 'linear');
  seq.texture('black3d', { dims: 3, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(4) });
  const paintingOf = (skin) => {
    if (skin.painting === 'none') return null;
    if (skin.painting) return (paintings[skin.painting] ??= Object.assign(painting({ ...film.paintings[skin.painting], rgb: readFileSync(join(folder, film.paintings[skin.painting].file)) }, { firstRowOnTop: false, mips: skin.painting !== 'straw' && skin.painting !== 'palette' }), { name: skin.painting }));
    const { picture } = laid[skin.paint] ?? laid.Stone;
    return picture ? (paintings[picture] ??= Object.assign(painting(readPng(readFileSync(picture)), { firstRowOnTop: true }), { name: `painting${Object.keys(paintings).length}` })) : null;
  };
  const skins = film.skins.map((skin) => {
    const glows = Object.keys(Glows).find((k) => skin.look.startsWith(k)), material = laid[skin.paint] ?? laid.Stone, painted = paintingOf(skin), missing = skin.painting === 'checker';
    const own = skin.painting === 'palette' || skin.painting === 'earth' ? [1, 1, 1] : skin.painting === 'straw' || missing ? skin.colour.map(linear) : under(skin.colour, painted ? painted.mean : [1, 1, 1]);
    return {
      runs: [skin.first, skin.count], cull: !skin.twoSided && material.cull && skin.painting !== 'straw', base: painted?.name ?? 'white',
      globals: { _BaseColor: [...own, 1], _Smoothness: missing ? film.shades.missingGloss : skin.smoothness >= 0 ? skin.smoothness : material.smoothness, _BenchLayer: skin.layers, _BenchCarried: skin.look.startsWith('carried ') ? 1 : 0, _BenchEmission: [...own.map((c) => c * (glows ? Glows[glows] : missing ? linear(film.shades.missingGlow) : 0)), 0] },
    };
  });
  for (const p of Object.values(paintings)) texture(p.name, p, 'repeat', p.name === 'straw' ? 'nearest' : 'linear');
  const sky = box([-1500, -900, -1500], [2100, 1500, 2100]);
  writeFileSync(join(folder, 'sky-vertices.bin'), Buffer.from(new Float32Array(sky.vertices).buffer));
  writeFileSync(join(folder, 'sky-triangles.bin'), Buffer.from(new Uint32Array(sky.triangles).buffer));
  seq.lines.push('mesh kit vertices.bin triangles.bin', 'mesh sky sky-vertices.bin sky-triangles.bin', `runs runs.bin ${((1.6 * Math.tan((30 * Math.PI) / 180)) / height).toFixed(6)}`);
  const programs = ['shadow', 'facing', 'open', 'smooth', 'kit', 'tone', ...(wet ? ['mirror', 'water'] : [])], sized = {}, of = (p) => (p === 'mirror' ? 'kit' : p);
  for (const p of programs) {
    const { ubos } = reflects[of(p)];
    sized[p] = { size: ubos[0].block_size, keeps: p !== 'open' && p !== 'smooth' && p !== 'tone' ? reflects[of(p)].types[ubos[0].type].members.filter((m) => Own.includes(m.name)).map((m) => [m.offset, m.type === 'float' ? 4 : 16]) : [] };
    seq.lines.push(`block ${ubos[0].block_size}`);
  }
  seq.lines.push(`depth shadow ${ShadowSize} ${ShadowSize}`, `depth deep ${w} ${h}`);
  for (const [n, c] of [['lit', 4], ['facing', 4], ['open', 1], ['smooth', 1]]) seq.target(n, w, h, c);
  seq.target('film', width, height);
  const step = (vert, program, more) => {
    seq.step(vert, of(program), program === 'shadow' ? { ...reflects.shadow, separate_images: [], separate_samplers: [] } : reflects[of(program)], { globals: {}, ...more });
    seq.lines.push(`of ${programs.indexOf(program)} ${program === 'shadow' ? 1 : program === 'mirror' ? 2 : 0}`);
    if (more.runs) seq.lines.push(`run ${more.runs.join(' ')}`);
    if (program === 'kit' || program === 'water') seq.lines.push('lift 2048');
    for (const k of sized[program].keeps) seq.lines.push(`keep ${k.join(' ')}`);
  };
  const draw = (s) => ({ mesh: 'kit', first: 0, count: 0, cull: s.cull });
  const solid = skins.filter((_, i) => film.skins[i].look !== 'water'), water = skins.filter((_, i) => film.skins[i].look === 'water');
  solid.forEach((s, k) => step('shadow.vert.spv', 'shadow', { depth: 'shadow', globals: s.globals, wipe: k ? [] : [['shadow', [0, 0, 0, 0]]], draw: draw(s), runs: s.runs }));
  skins.forEach((s, k) => step('facing.vert.spv', 'facing', { outputs: ['facing'], depth: 'deep', globals: s.globals, wipe: k ? [] : [['facing', [0, 0, 0, 0]], ['deep', [0, 0, 0, 0]]], draw: draw(s), runs: s.runs }));
  step('whole.vert.spv', 'open', { outputs: ['open'], images: { _BenchFacings: 'facing' } });
  step('whole.vert.spv', 'smooth', { outputs: ['smooth'], images: { _BenchFacings: 'facing', _BenchOpen: 'open' } });
  const lit = { outputs: ['lit'], depth: 'deep' }, images = { _MainLightShadowmapTexture: 'shadow', _ScreenSpaceOcclusionTexture: 'smooth' };
  if (wet) {
    seq.lines.push(`depth under ${w / 2} ${h / 2}`);
    seq.target('mirror', w / 2, h / 2);
    step('kit.vert.spv', 'mirror', { outputs: ['mirror'], wipe: [['mirror', [0, 0, 0, 1]], ['under', [0, 0, 0, 0]]], globals: { _BaseColor: [0, 0, 0, 1], _Smoothness: 0, _BenchLayer: 0, _BenchCarried: 0, _BenchEmission: [0, 0, 0, 1] }, draw: { mesh: 'sky', first: 0, count: 36, cull: false }, images: { ...images, _ScreenSpaceOcclusionTexture: 'white', _BaseMap: 'white' } });
    solid.forEach((s) => step('kit.vert.spv', 'mirror', { outputs: ['mirror'], depth: 'under', globals: s.globals, draw: { ...draw(s), cull: false }, runs: s.runs, images: { ...images, _ScreenSpaceOcclusionTexture: 'white', _BaseMap: s.base } }));
  }
  step('kit.vert.spv', 'kit', { outputs: ['lit'], wipe: [['lit', [0, 0, 0, 1]]], globals: { _BaseColor: [0, 0, 0, 1], _Smoothness: 0, _BenchLayer: 0, _BenchEmission: [0, 0, 0, 1] }, draw: { mesh: 'sky', first: 0, count: 36, cull: false }, images: { ...images, _BaseMap: 'white' } });
  (wet ? solid : skins).forEach((s) => step('kit.vert.spv', 'kit', { ...lit, globals: s.globals, draw: draw(s), runs: s.runs, images: { ...images, _BaseMap: s.base } }));
  if (wet) water.forEach((s) => step('facing.vert.spv', 'water', { ...lit, globals: s.globals, draw: draw(s), runs: s.runs, images: { _BenchMirror: 'mirror' } }));
  step('tone.vert.spv', 'tone', { outputs: ['film'], images: { _BlitTexture: 'lit' } });
  seq.lines.push('save film film.f32');
  for (const f of readdirSync(spv).filter((n) => n.endsWith('.spv'))) writeFileSync(join(folder, f), readFileSync(join(spv, f)));
  writeFileSync(join(folder, 'manifest.txt'), seq.lines.join('\n') + '\n');
  return { programs, of, size: [w, h] };
}

function frameBlocks(film, walk, takes, lights, { programs, of, size: [w, h] }, reflects, tone, fps) {
  const casts = takes.map((k) => {
    const sun = toSun(lights[k.lights[0][1]]), xs = k.frames.map((f) => f.eye), pad = k.reach ?? 55;
    const lo = [0, 1, 2].map((i) => Math.min(...xs.map((p) => p[i])) - (i === 1 ? 8 : pad)), hi = [0, 1, 2].map((i) => Math.max(...xs.map((p) => p[i])) + (i === 1 ? 24 : pad));
    return { sun, seen: seenFromSun(sun, lo, hi, ShadowSize), eye: lo.map((v, i) => (v + hi[i]) / 2) };
  });
  const s = film.shades;
  const steady = {
    _BaseMap_ST: [1, 1, 0, 0], _Surface: 0, _PatchOn: 0, _PatchCells: [1, 1, 1, 0], _KitGroundOn: 0, _KitIndoorReach: s.indoorReach, _KitHearthGlow: s.hearthGlow,
    _BenchOcclusion: [1, 0.25, 0, 0], _BenchReach: [0.8, 0.4, 0, 0], _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h], ...tone,
  };
  return (n) => {
    const k = takes.findIndex((t) => n >= t.first && n < t.first + t.frames.length), take = takes[k], f = take.frames[n - take.first], { sun, seen: cast, eye: castEye } = casts[k];
    const light = lightAt(take.lights, lights, f.share), sky = skyLight(light), seen = { eye: f.eye, at: f.at, fov: take.fov ?? walk.fov ?? 62, width: w, height: h, near: 0.05 }, view = seenFrom(seen), flipped = seenInWater(seen, film.water), way = (f.way * Math.PI) / 180;
    const globals = {
      ...steady, ...shineAt(film, f.eye, f.at, light), _BenchSunWay: [...sun, 0], _BenchSunLight: [...light.sunColour.map((c) => linear(c) * light.sunStrength), 3], _BenchSkyMean: sky.mean, _BenchSkyRise: sky.rise, _BenchSkyBend: sky.bend,
      unity_MatrixVP: view.clip, _BenchFromClip: view.back, _BenchForward: view.forward, _WorldSpaceCameraPos: f.eye, _MainLightWorldToShadow: cast.map,
      _BenchCarry: walk.canoe && take.free ? [f.feet[0], f.feet[1] + (f.eye[1] - f.feet[1] - (take.stature ?? 1.65)), f.feet[2], way] : [0, -500, 0, 0], _BenchShallow: [0.1, 0.115, 0.07, 0], _BenchDeep: [0.018, 0.035, 0.036, 0], _BenchClock: n / fps, _KitIndoorShades: [...s.indoorShades, light.deepest],
    };
    const head = Buffer.alloc(8 + 38 * 4);
    head.writeUInt32LE(n, 0);
    head.writeUInt32LE(k + 1, 4);
    [...view.clip, ...f.eye, ...castEye, ...flipped].forEach((v, i) => head.writeFloatLE(v, 8 + i * 4));
    return Buffer.concat([head, ...programs.map((p) => uniformBlock(reflects[of(p)], p === 'mirror' ? { ...globals, unity_MatrixVP: flipped, _BenchOcclusion: [0, 0.25, 0, 0], _ScreenParams: [w / 2, h / 2, 1 + 2 / w, 1 + 2 / h] } : p === 'shadow' ? { ...globals, unity_MatrixVP: cast.clip, _ShadowBias: [-1.2 * Math.max(cast.texel, 0.03), -0.75 * Math.max(cast.texel, 0.03), 0, 0] } : globals).bytes)]);
  };
}

async function drawnFrames(t, folder, count, workers, log) {
  const host = hostBuilt(t), began = Date.now();
  let done = 0, said = Date.now();
  await Promise.all(Array.from({ length: workers }, (_, i) => new Promise((ok, fail) => {
    const p = spawn(host, [folder, join(folder, 'frames.bin'), String(i), String(workers)], { env: { ...t.env, LP_NUM_THREADS: String(Math.max(1, Math.floor(cpus().length / workers))) } });
    let err = '';
    p.stderr.on('data', (d) => (err += d));
    p.stdout.on('data', (d) => {
      done += String(d).split('\n').length - 1;
      if (Date.now() - said > 20000) {
        said = Date.now();
        log(`${done} of ${count} frames, ${((Date.now() - began) / 1000 / done).toFixed(2)} s each`);
      }
    });
    p.on('close', (c) => (c ? fail(new Error(`a host stopped: ${err}`)) : ok()));
  })));
  return { done, seconds: (Date.now() - began) / 1000 };
}

const rawOf = (folder, n, bytes) => {
  const f = openSync(join(folder, 'frames', `${String(n).padStart(6, '0')}.rgb`), 'r');
  try {
    readSync(f, bytes, 0, bytes.length, 0);
  } finally {
    closeSync(f);
  }
  return bytes;
};

export async function encoded(folder, film, [width, height], fps, out, { crf = 21 } = {}) {
  mkdirSync(dirname(resolve(out)), { recursive: true });
  const p = spawn('ffmpeg', ['-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', `${width}x${height}`, '-r', String(fps), '-i', '-', '-c:v', 'libx264', '-preset', 'slow', '-crf', String(crf), '-pix_fmt', 'yuv420p', '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'bt709', '-movflags', '+faststart', out], { stdio: ['pipe', 'inherit', 'inherit'] });
  const ended = new Promise((ok, fail) => p.on('close', (c) => (c ? fail(new Error('ffmpeg failed')) : ok())));
  const a = Buffer.alloc(width * height * 3), b = Buffer.alloc(a.length);
  for (const f of film) {
    rawOf(folder, f.a, a);
    if (f.b !== undefined) {
      rawOf(folder, f.b, b);
      for (let i = 0; i < a.length; i++) a[i] = Math.round(a[i] + (b[i] - a[i]) * f.share);
    }
    if (!p.stdin.write(Buffer.from(a))) await new Promise((ok) => p.stdin.once('drain', ok));
  }
  p.stdin.end();
  await ended;
  return statSync(out).size;
}

export async function filmed(walkFile, out, { size = [1280, 720], fps = 24, fine = 2, check = true, only, from, to, workers = cpus().length, crf, draw = true, stills, log = console.log, again = true } = {}) {
  const walk = JSON.parse(readFileSync(walkFile, 'utf8')), t = tools(), reflects = compiled(t), town = made(t, walk), takes = planned(t, walk, town, fps), { folder, film } = town;
  log(`${walk.name}: ${film.triangles} triangles in ${film.runs} runs of ${film.skins.length} looks; ${takes.map((k, i) => `take ${i} ${k.seconds.toFixed(1)} s (places at ${k.placeTime.map((v) => v.toFixed(1)).join(', ')})`).join('; ')}`);
  const reel = joined(takes, fps);
  log(`${reel.length} frames, ${(reel.length / fps).toFixed(1)} s`);
  if (check) {
    const { faults, near } = checked(t, town, takes, fps);
    faults.forEach((f) => log(`FAULT ${f}`));
    near.forEach((f) => log(`near: ${f}`));
    log(faults.length ? `${faults.length} faults` : 'the body touches nothing at any frame');
  }
  if (!draw) return {};
  const lights = lightsOf(walk), laid = manifest(folder, film, size, fine, reflects, walk.mirror ?? false), tone = toneNumbers(readFileSync(join(boat, 'Scripts/Sky/ToneCurve.cs'), 'utf8')), block = frameBlocks(film, walk, takes, lights, laid, reflects, tone, fps);
  let part = reel;
  if (from !== undefined || to !== undefined) part = reel.slice(Math.round((from ?? 0) * fps), Math.round((to ?? 1e6) * fps));
  if (only !== undefined) part = takes[only].frames.map((_, i) => ({ a: takes[only].first + i }));
  if (stills) part = stills.map((s) => reel[Math.min(reel.length - 1, Math.round(s * fps))]);
  const wanted = [...new Set(part.flatMap((f) => (f.b === undefined ? [f.a] : [f.a, f.b])))].sort((a, b) => a - b);
  if (again) rmSync(join(folder, 'frames'), { recursive: true, force: true });
  mkdirSync(join(folder, 'frames'), { recursive: true });
  const file = openSync(join(folder, 'frames.bin'), 'w');
  for (const n of wanted) writeFileSync(file, block(n));
  closeSync(file);
  const { seconds, done } = await drawnFrames(t, folder, wanted.length, Math.min(workers, wanted.length), log);
  log(`${done} frames in ${seconds.toFixed(0)} s, ${(seconds / Math.max(1, done)).toFixed(2)} s a frame`);
  const bytes = await encoded(folder, part, size, stills ? 2 : fps, out, { crf });
  log(`${out}: ${(bytes / 1e6).toFixed(1)} MB, ${(part.length / fps).toFixed(1)} s`);
  return { seconds: seconds / Math.max(1, done), bytes };
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), value = (name) => {
    const i = args.indexOf(`--${name}`);
    return i < 0 ? undefined : args.splice(i, 2)[1];
  }, flag = (name) => {
    const i = args.indexOf(`--${name}`);
    return i >= 0 && args.splice(i, 1).length > 0;
  };
  const number = (name) => {
    const v = value(name);
    return v === undefined ? undefined : Number(v);
  };
  const o = { size: value('size')?.split('x').map(Number), fps: number('fps'), fine: number('fine'), only: number('take'), from: number('from'), to: number('to'), workers: number('workers'), crf: number('crf'), stills: value('stills')?.split(',').map(Number) };
  if (flag('check')) Object.assign(o, { draw: false });
  if (flag('go-on')) o.again = false;
  for (const k of Object.keys(o)) if (o[k] === undefined) delete o[k];
  if (args.length < 1 || args.some((a) => a.startsWith('--'))) {
    console.error('usage: node tools/kit-bench/film.mjs <walk.json> [out.mp4] [--check] [--size 1280x720] [--fps 24] [--fine 2] [--from s] [--to s] [--take n] [--stills s,s,...] [--crf 21] [--workers 4] [--go-on]');
    process.exit(2);
  }
  await filmed(args[0], args[1] ?? join(build, `${basename(args[0], '.json')}.mp4`), o);
}
