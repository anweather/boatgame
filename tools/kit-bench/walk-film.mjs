// A walk through a place filmed without Unity, take by take (a walk file's takes, plain cuts between them): each take's part of the place made once (Meshes/Film.cs), its way found and its body checked on the drawn triangles (Meshes/WalkBody.cs), its frames worked out (walk.mjs), what moves by itself made for each frame (Meshes/Moving.cs), all drawn by a few hosts side by side that keep the place in memory (film.c) and joined by ffmpeg. Usage: tools/kit-bench/README.md, "A walk filmed".
import { closeSync, existsSync, mkdirSync, openSync, readFileSync, readSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { spawn } from 'node:child_process';
import { createHash } from 'node:crypto';
import { cpus } from 'node:os';
import { basename, dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { run, tools } from '../sky-bench/bench.mjs';
import { toneNumbers, uniformBlock } from '../sky-bench/lib.mjs';
import { Pictures, airOf, compiled, glowOf, lightOf, meshesBuilt, roomsOf, smallLights, through } from './bench.mjs';
import { linear, materials, painting, readPng, seenFrom, seenFromSun, seenInWater, skyLight, toSun, under } from './lib.mjs';
import { framed, lightAt, mostTurn } from './walk.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), boat = join(root, 'unity/Assets/Boat'), build = join(here, 'build');
const ShadowSize = 8192, MovedShadow = 2048, MovedAcross = 26, Canopies = 40, Lamps = 110, Smokes = 24, Rooms = 16, RoomLit = 15;
const Own = ['_BaseColor', '_Smoothness', '_BenchLayer', '_BenchEmission', '_BenchThrough', '_BenchGlowKind', '_BenchStill'];
const Within = 256 | 2, Lit = 0, Lamp = 1, Burning = 2;

const hashed = (...parts) => parts.reduce((h, p) => h.update(p), createHash('sha1')).digest('hex');
const kept = (file, stamp, make) => {
  if (existsSync(file) && readFileSync(file, 'utf8') === stamp) return;
  make();
  writeFileSync(file, stamp);
};

function hostBuilt(t) {
  const host = join(build, 'film'), from = [join(here, 'film.c'), join(here, '../sky-bench/host.c')];
  if (!existsSync(host) || from.some((f) => statSync(f).mtimeMs > statSync(host).mtimeMs)) run('cc', ['-O2', '-march=native', '-o', host, from[0], '-lvulkan', '-lm'], t.env);
  return host;
}

const place = (p) => (p ? { at: p.at, home: p.home, up: p.up ?? 0, level: p.level ?? false } : null);

export function made(t, walk, k) {
  const take = walk.takes[k], folder = join(build, `film-${walk.name}-${take.name ?? k}`), dll = meshesBuilt(t);
  const ask = JSON.stringify({ key: walk.key, reach: take.reach ?? walk.reach, whole: take.whole ?? walk.whole, without: walk.without ?? [], line: take.places.map(place), takes: [] });
  mkdirSync(folder, { recursive: true });
  const code = ['Boat.World.dll', 'kitmeshes.dll'].map((f) => join(dirname(dll), f)).filter(existsSync).map((f) => (f.endsWith('kitmeshes.dll') ? '' : readFileSync(f)));
  kept(join(folder, 'made.txt'), hashed(ask, ...code, ...['Film.cs', 'Scene.cs', 'Program.cs'].map((f) => readFileSync(join(here, 'Meshes', f)))), () => {
    writeFileSync(join(folder, 'ask.json'), ask);
    run(t.dotnet, [dll, folder, 'film', join(folder, 'ask.json')], t.env);
  });
  return { folder, dll, film: JSON.parse(readFileSync(join(folder, 'film.json'), 'utf8')) };
}

export function planned(t, walk, k, { folder, dll }, fps) {
  const take = walk.takes[k], walkers = take.walkers ?? [];
  const ask = JSON.stringify({ key: walk.key, takes: [{ free: take.free ?? false, places: take.places.map(place), looks: (take.looks ?? []).map((l) => place(l.to)) }, ...walkers.map((w) => ({ free: false, places: w.places.map(place), looks: [] })), { free: true, places: [...(take.folk ?? []), ...(take.birds ?? []).flatMap((b) => [b.home, b.from ?? b.home])].map(place).concat([place(take.places[0])]), looks: [] }] });
  kept(join(folder, 'routed.txt'), hashed(ask, readFileSync(join(folder, 'made.txt')), readFileSync(join(here, 'Meshes/WalkBody.cs'))), () => {
    writeFileSync(join(folder, 'places.json'), ask);
    run(t.dotnet, [dll, folder, 'route', join(folder, 'places.json')], t.env);
  });
  const routes = JSON.parse(readFileSync(join(folder, 'route.json'), 'utf8')), route = routes[0], { frames, seconds, placeTime } = framed(take, route, fps, route.looks);
  return { ...take, route, frames, seconds, placeTime, others: routes.slice(1, 1 + walkers.length), stood: routes.at(-1).stood };
}

export function checked(t, { folder, dll }, take, fps) {
  writeFileSync(join(folder, 'feet.json'), JSON.stringify({ radius: 0.15, tall: take.frames.map(() => (take.stature ?? 1.65) + 0.05), feet: take.frames.map((f) => f.feet) }));
  run(t.dotnet, [dll, folder, 'body', join(folder, 'feet.json')], t.env);
  const said = JSON.parse(readFileSync(join(folder, 'body.json'), 'utf8')), faults = [...take.route.faults], near = [], turn = mostTurn(take.frames, fps);
  take.others.forEach((o, i) => o.faults.forEach((f) => faults.push(`walker ${i}: ${f}`)));
  if (turn > 40.5) faults.push(`the head turns ${turn.toFixed(0)} degrees a second`);
  const grouped = (list, what, of) => {
    let last = null;
    said.forEach((s, n) => {
      const v = of(s), f = take.frames[n];
      if (!v) return (last = null);
      if (last && last.v === v) last.to = f.t;
      else list.push((last = { v, from: f.t, to: f.t, at: f.feet, what }));
    });
  };
  const touching = [], unfloored = [], close = [];
  grouped(touching, 'touches', (s) => s.touch);
  if (!take.free) grouped(unfloored, 'no step under the feet', (s) => (s.under === null ? 'nothing' : Math.abs(s.under) > 0.2 ? `${s.under > 0 ? 'over' : 'under'} it` : null));
  grouped(close, 'close to the eye', (s) => s.close);
  const say = (g) => `${g.from.toFixed(1)} to ${g.to.toFixed(1)} s, at ${g.at.map((v) => v.toFixed(2)).join(',')}: ${g.what}: ${g.v}`;
  return { faults: [...faults, ...[...touching, ...unfloored].map(say)], near: near.concat(close.map(say)) };
}

function moved(t, walk, take, { folder, dll }, wanted) {
  const folk = take.folk ?? [], birds = take.birds ?? [];
  const ask = JSON.stringify({
    key: walk.key, hour: take.hour ?? walk.hour ?? null, clock: take.clock ?? 0,
    walkers: (take.walkers ?? []).map((w, i) => ({ way: take.others[i].way, pace: w.pace ?? 1.15, start: w.start ?? 0, number: w.number ?? 11 + 7 * i, pose: w.pose ?? 'walk', tall: w.tall ?? 0 })),
    folk: folk.map((f, i) => ({ at: take.stood[i], turn: f.turn ?? 0, pose: f.pose ?? 'stand', number: f.number ?? 200 + 13 * i, tall: f.tall ?? 0, old: f.old ?? false })),
    birds: birds.map((b, i) => ({ count: b.count, home: take.stood[folk.length + 2 * i], from: b.from ? take.stood[folk.length + 2 * i + 1] : null, round: b.round, high: b.high ?? 20, size: b.size ?? 1.7 })),
    frames: wanted.map((n) => ({ n, t: take.frames[n].t, eye: take.frames[n].eye, at: take.frames[n].at })),
  });
  let said = '';
  kept(join(folder, 'moved.txt'), hashed(ask, readFileSync(join(here, 'Meshes/Moving.cs')), readFileSync(join(here, 'Meshes/People.cs'))), () => {
    rmSync(join(folder, 'moving'), { recursive: true, force: true });
    writeFileSync(join(folder, 'moving-ask.json'), ask);
    said = run(t.dotnet, [dll, folder, 'moving', join(folder, 'moving-ask.json')], t.env);
  });
  return { ...JSON.parse(readFileSync(join(folder, 'moving.json'), 'utf8')), said: said.trim() };
}

function faded(list, most, score, band) {
  const all = list.map((v) => ({ v, s: score(v) })).sort((a, b) => a.s - b.s), edge = all.length > most ? all[most].s : Infinity;
  return all.slice(0, most).map(({ v, s }) => ({ v, w: edge === Infinity ? 1 : Math.min(1, Math.max(0, (edge - s) / band)) })).filter((k) => k.w > 0);
}

export const kindled = ([x, y, z], share) => {
  const up = Math.min(1, Math.max(0, (y - 9) / 1.5)), when = 0.1 + (0.5 + 0.37 * Math.sin(x * 0.17 + 1.7 * Math.sin(z * 0.1))) * up * up * (3 - 2 * up), t = Math.min(1, Math.max(0, (share * 1.1 - 0.03 - when + 0.03) / 0.06));
  return t * t * (3 - 2 * t);
};

function shineAt(film, eye, at, light, sun, clock, kitDrawnCs) {
  const near = eye.map((v, i) => v + 6 * (at[i] - v)), from = (p) => Math.hypot(...near.map((v, i) => p[i] - v));
  const caps = faded(film.canopies, Canopies, (c) => Math.hypot(c[0] - near[0], c[2] - near[2]) - 2 * c[3], 8);
  const rooms = film.rooms.map((r) => ({ r, d: Math.hypot(Math.max(0, Math.hypot(eye[0] - r.at[0], eye[2] - r.at[2]) - Math.max(r.size[0], r.size[2])), eye[1] - r.at[1] - 1.2) })).sort((a, b) => a.d - b.d).slice(0, Rooms);
  const flick = (p) => 1 + 0.05 * Math.sin(clock * 9.1 + p[0] * 3) + 0.04 * Math.sin(clock * 14.3 + p[2] * 5), o = { indoors: light.indoors, lit: light.lit };
  const inside = rooms.flatMap(({ r, d }, i) => {
    const w = Math.min(1, Math.max(0, (RoomLit - d) / 4));
    return w > 0 ? smallLights([r], o, light).map((l) => ({ ...l, room: i + 1, colour: l.colour.map((c) => c * w) })) : [];
  }).sort((a, b) => from(a.at) - from(b.at)).slice(0, Lamps / 2);
  const lamps = faded(film.lamps.filter((l) => kindled(l.at, light.kindled) > 0), Lamps - inside.length, (l) => from(l.at) - 6 * Math.min(l.size, 0.45), 5);
  return {
    ...airOf({ haze: light.haze, mist: light.mist, clouds: [light.clouds[0], light.clouds[1], light.clouds[2] + clock * 0.003, light.clouds[3] + clock * 0.001], stars: light.stars }, light, sun),
    ...roomsOf(rooms.map(({ r }) => r), o, film.indoorShades, kitDrawnCs, false),
    _BenchCanopies: caps.flatMap(({ v, w }) => [v[0], v[1], v[2], v[3] * w]), _BenchLamps: [...inside.flatMap((l) => [...l.at, l.reach]), ...lamps.flatMap(({ v }) => [...v.at, 4 + 7 * v.size])],
    _BenchLampColours: [...inside.flatMap((l) => [...l.colour, l.room]), ...lamps.flatMap(({ v, w }) => {
      const much = w * light.lit * v.much * (0.35 + 1.5 * v.size) * (glowOf(film.glows, v.look)?.lights ?? 1.4) * kindled(v.at, light.kindled) * flick(v.at);
      return [...v.colour.map((c) => (0.65 * linear(c) + 0.2) * much), 0];
    })],
    _BenchCounts: [caps.length, lamps.length + inside.length, light.shade, light.wet], _BenchGlows: [Math.min(light.lit, 1), light.lamps, 1, light.kindled],
  };
}

export function lightsOf(walk) {
  const plain = { ...lightOf({ light: {} }), haze: [900, 60], mist: [0, 0], clouds: [0, 0, 0, 0], stars: [0, 0], lit: 0.3, lamps: 0, kindled: 1, smoke: 0, shade: 0.22, wet: 0, ripple: 0.6, indoors: [0.9, 0, 1, 0.7] };
  delete plain.pad;
  delete plain.figure;
  return Object.fromEntries(Object.entries(walk.lights).map(([k, v]) => {
    const l = { ...plain, high: plain.behind, low: plain.behind, ...v };
    return [k, { ...l, glow: l.glow ?? l.sunColour.map((c) => 0.3 * c) }];
  }));
}

function manifest(folder, film, moving, [width, height], reflects, take, tone) {
  const fine = 2, seq = new Pictures(folder), laid = materials(boat), [w, h] = [width * fine, height * fine], paintings = {}, spv = join(build, 'spv');
  const texture = (name, p, wrap, filter) => seq.texture(name, { dims: 2, width: p.width, height: p.height, depth: 1, mips: p.mips, channels: 4, wrap, filter, data: p.data });
  texture('white', { width: 1, height: 1, mips: 1, data: new Float32Array([1, 1, 1, 1]) }, 'repeat', 'linear');
  seq.texture('black3d', { dims: 3, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(4) });
  const read = (name, p, mips) => (paintings[name] ??= Object.assign(painting({ ...p, rgb: readFileSync(join(folder, p.file)) }, { firstRowOnTop: false, mips }), { name }));
  const paintingOf = (skin) => {
    if (skin.painting === 'none') return null;
    if (skin.painting) return read(skin.painting, film.paintings[skin.painting], skin.painting !== 'straw' && skin.painting !== 'palette');
    const { picture } = laid[skin.paint] ?? laid.Stone;
    return picture ? (paintings[picture] ??= Object.assign(painting(readPng(readFileSync(picture)), { firstRowOnTop: true }), { name: `painting${Object.keys(paintings).length}` })) : null;
  };
  const skins = film.skins.map((skin) => {
    const gleam = glowOf(film.glows, skin.look), flame = gleam?.burns, lets = through[skin.look], still = glowOf(film.stills, skin.look), material = laid[skin.paint] ?? laid.Stone, painted = paintingOf(skin);
    const own = skin.painting === 'straw' || skin.painting === 'palette' || skin.painting.startsWith('ground') ? skin.colour.map(linear) : under(skin.colour, painted ? painted.mean : [1, 1, 1]);
    const lamp = skin.look.endsWith(' glow') && !skin.look.endsWith('fire glow');
    return {
      runs: [skin.first, skin.count], cull: !lets && !skin.twoSided && material.cull && skin.painting !== 'straw', base: painted?.name ?? 'white', wet: skin.look === 'water' || Boolean(still), lamp,
      globals: {
        _BaseColor: [...(flame ? own.map((c) => c * Math.max(0.06, 1 - gleam.share)) : gleam ? own.map((c) => c * gleam.body) : own), 1], _Smoothness: skin.smoothness >= 0 ? skin.smoothness : material.smoothness, _BenchLayer: skin.layers,
        _BenchThrough: lets ?? [0, 0, 0, 0], _BenchStill: still ? [...still.colour.map(linear), still.deep] : [0, 0, 0, 0], _BenchGlowKind: lamp ? Lamp : gleam && !flame ? Lit : Burning,
        _BenchEmission: [...(skin.look.endsWith('fire glow') ? own.map((c) => c * 0.8) : lamp ? own.map((c) => c * (skin.look === 'lamp glow' ? 1 : 0.07)) : own.map((c) => c * (gleam?.share ?? 0))), 0],
      },
    };
  });
  read('moved', moving.painting, false);
  const mover = { moves: true, cull: false, base: 'moved', globals: { _BaseColor: [1, 1, 1, 1], _Smoothness: 0.15, _BenchLayer: take.within ? Within : 1, _BenchThrough: [0, 0, 0, 0], _BenchStill: [0, 0, 0, 0], _BenchGlowKind: Burning, _BenchEmission: [0, 0, 0, 0] } };
  for (const p of Object.values(paintings)) texture(p.name, p, 'repeat', ['straw', 'palette', 'moved'].includes(p.name) ? 'nearest' : 'linear');
  seq.lines.push('mesh kit vertices.bin triangles.bin', `moving moving ${moving.vertices} ${moving.triangles}`, `runs runs.bin ${((1.3 * Math.tan((30 * Math.PI) / 180)) / height).toFixed(6)}`);
  const of = { mirrored: 'kit', movedShade: 'shadow', skyUnder: 'sky' }, programs = ['shadow', 'movedShade', 'facing', 'open', 'smooth', 'kit', 'sky', 'mirrored', 'skyUnder', 'water', 'bright', 'soft', 'whole'], sized = {};
  for (const p of programs) {
    const r = reflects[of[p] ?? p], [ubo] = r.ubos;
    sized[p] = ['facing', 'kit', 'mirrored', 'water', 'shadow', 'movedShade'].includes(p) ? r.types[ubo.type].members.filter((m) => Own.includes(m.name)).map((m) => [m.offset, m.type === 'float' ? 4 : 16]) : [];
    seq.lines.push(`block ${ubo.block_size}`);
  }
  seq.lines.push(`depth shadow ${ShadowSize} ${ShadowSize}`, `depth moved_shadow ${MovedShadow} ${MovedShadow}`, `depth deep ${w} ${h}`);
  for (const [n, c] of [['lit', 4], ['facing', 4]]) seq.target(n, w, h, c);
  for (const n of ['open', 'smooth']) seq.target(n, width, height, 1);
  seq.target('mirror', w / 2, h / 2);
  seq.lines.push(`depth under ${w / 2} ${h / 2}`);
  seq.target('bright', w / 4, h / 4);
  seq.target('soft', w / 4, h / 4);
  seq.target('whole', width, height);
  seq.target('film', width, height);
  const step = (vert, program, more) => {
    const real = of[program] ?? program;
    seq.step(vert, real, real === 'shadow' ? { ...reflects.shadow, separate_images: [], separate_samplers: [] } : reflects[real], { globals: {}, ...more });
    seq.lines.push(`of ${programs.indexOf(program)} ${program === 'shadow' ? 1 : program === 'mirrored' ? 2 : 0}`);
    if (more.runs) seq.lines.push(`run ${more.runs.join(' ')}`);
    if (more.moves) seq.lines.push('moves');
    if (program === 'kit' || program === 'water') seq.lines.push('lift 2048');
    for (const k of sized[program]) seq.lines.push(`keep ${k.join(' ')}`);
  };
  const draw = (s) => ({ mesh: s.moves ? 'moving' : 'kit', first: 0, count: 0, cull: s.cull }), laidOn = (s) => ({ globals: s.globals, draw: draw(s), runs: s.runs, moves: s.moves });
  const dry = [...skins.filter((s) => !s.wet), mover], wet = skins.filter((s) => s.wet), cast = skins.filter((s) => !s.wet && !s.lamp);
  cast.forEach((s, k) => step('shadow.vert.spv', 'shadow', { ...laidOn(s), depth: 'shadow', wipe: k ? [] : [['shadow', [0, 0, 0, 0]]] }));
  step('shadow.vert.spv', 'movedShade', { ...laidOn(mover), depth: 'moved_shadow', wipe: [['moved_shadow', [0, 0, 0, 0]]] });
  [...dry, ...wet].forEach((s, k) => step('facing.vert.spv', 'facing', { ...laidOn(s), outputs: ['facing'], depth: 'deep', wipe: k ? [] : [['facing', [0, 0, 0, 0]], ['deep', [0, 0, 0, 0]]] }));
  step('whole.vert.spv', 'open', { outputs: ['open'], images: { _BenchFacings: 'facing' } });
  step('whole.vert.spv', 'smooth', { outputs: ['smooth'], images: { _BenchFacings: 'facing', _BenchOpen: 'open' } });
  const shades = { _MainLightShadowmapTexture: 'shadow', _BenchMovedMap: 'moved_shadow' };
  step('whole.vert.spv', 'skyUnder', { outputs: ['mirror'] });
  if (take.mirror) dry.forEach((s, k) => step('kit.vert.spv', 'mirrored', { ...laidOn(s), draw: { ...draw(s), cull: false }, outputs: ['mirror'], depth: 'under', wipe: k ? [] : [['under', [0, 0, 0, 0]]], images: { ...shades, _BaseMap: s.base } }));
  step('whole.vert.spv', 'sky', { outputs: ['lit'] });
  dry.forEach((s) => step('kit.vert.spv', 'kit', { ...laidOn(s), outputs: ['lit'], depth: 'deep', images: { ...shades, _ScreenSpaceOcclusionTexture: 'smooth', _BaseMap: s.base } }));
  wet.forEach((s) => step('facing.vert.spv', 'water', { ...laidOn(s), draw: { ...draw(s), cull: false }, outputs: ['lit'], depth: 'deep', images: { ...shades, _BenchMirror: 'mirror' } }));
  step('whole.vert.spv', 'bright', { outputs: ['bright'], images: { _BenchLit: 'lit' } });
  step('whole.vert.spv', 'soft', { outputs: ['soft'], images: { _BenchBrights: 'bright', _BenchFacings: 'facing' } });
  step('whole.vert.spv', 'whole', { outputs: ['whole'], images: { _BenchLit: 'lit', _BenchSoft: 'soft' } });
  seq.step('tone.vert.spv', 'tone', reflects.tone, { globals: { ...tone, _ScreenParams: [width, height, 1 + 1 / width, 1 + 1 / height] }, outputs: ['film'], images: { _BlitTexture: 'whole' } });
  seq.lines.push('save film film.f32');
  for (const f of readdirSync(spv).filter((n) => n.endsWith('.spv'))) writeFileSync(join(folder, f), readFileSync(join(spv, f)));
  writeFileSync(join(folder, 'manifest.txt'), seq.lines.join('\n') + '\n');
  return { programs, of, size: [w, h] };
}

function frameBlocks(film, walk, take, lights, { programs, of, size: [w, h] }, reflects) {
  const sun = toSun(lights[take.lights[0][1]]), xs = take.frames.map((f) => f.eye), pad = take.pad ?? 55, kitDrawnCs = readFileSync(join(boat, 'Scripts/Kit/Drawn/KitDrawn.cs'), 'utf8');
  const lo = [0, 1, 2].map((i) => Math.min(...xs.map((p) => p[i])) - (i === 1 ? 10 : pad)), hi = [0, 1, 2].map((i) => Math.max(...xs.map((p) => p[i])) + (i === 1 ? 30 : pad));
  const cast = seenFromSun(sun, lo, hi, ShadowSize), castEye = lo.map((v, i) => (v + hi[i]) / 2), wind = walk.wind ?? [1, 0.25];
  const steady = {
    _BaseMap_ST: [1, 1, 0, 0], _Surface: 0, _PatchOn: 0, _PatchCells: [1, 1, 1, 0], _KitGroundOn: 0, _BenchOcclusion: [1, 0.25, 0, 0], _BenchReach: [0.8, 0.4, 0, 0], _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h],
    _BenchSkyLit: [0, 0, 0, 0], _BenchStillIn: film.water, _BenchColumnForm: [0, 0, 0, 0], _BenchSnow: 0, _BenchWater: [0, 0, 0, 0], _MainLightWorldToShadow: cast.map, _BenchSunWay: [...sun, 0], _BenchDeepest: [0.045, 0.065, 0.05, 0], _BenchShallow: [0.12, 0.105, 0.075, 1.3], ...(walk.sea ? { _BenchShallow: [...walk.sea.slice(0, 3).map(linear), walk.sea[6]], _BenchDeepest: [...walk.sea.slice(3, 6).map(linear), 0] } : {}),
  };
  return (n) => {
    const f = take.frames[n], light = lightAt(take.lights, lights, f.share), sky = skyLight(light), seen = { eye: f.eye, at: f.at, fov: take.fov ?? walk.fov ?? 62, width: w, height: h, near: 0.05 }, view = seenFrom(seen), flipped = seenInWater(seen, film.water);
    const half = MovedAcross, near = [0, 1, 2].map((i) => f.eye[i] + (i === 1 ? 0 : (f.at[i] - f.eye[i]) * half * 0.6)), shade = seenFromSun(sun, near.map((v, i) => v - (i === 1 ? 4 : half * 0.6)), near.map((v, i) => v + (i === 1 ? 3 : half * 0.6)), MovedShadow);
    const smokes = light.smoke > 0 ? faded(film.smokes, Smokes, (s) => Math.hypot(s[0] - f.eye[0], s[2] - f.eye[2]) - 12 * s[3], 6) : [];
    const globals = {
      ...steady, ...shineAt(film, f.eye, f.at, light, sun, f.t, kitDrawnCs), _BenchSunLight: [...light.sunColour.map((c) => linear(c) * light.sunStrength), 1], _BenchSkyMean: sky.mean, _BenchSkyRise: sky.rise, _BenchSkyBend: sky.bend,
      unity_MatrixVP: view.clip, _BenchFromClip: view.back, _BenchForward: view.forward, _WorldSpaceCameraPos: f.eye, _BenchFlip: [1, 0, 1, light.ripple], _BenchMoves: [1, f.t + (take.clock ?? 0) % 60, ...wind], _BenchMovedShadow: shade.map.slice(0, 16),
      _BenchSmokes: smokes.flatMap(({ v, w: much }) => [v[0], v[1], v[2], v[3] * much]), _BenchWind: [...wind, light.smoke, smokes.length],
    };
    const own = { mirrored: { unity_MatrixVP: flipped, _BenchOcclusion: [0, 0.25, 0, 0], _ScreenParams: [w / 2, h / 2, 1 + 2 / w, 1 + 2 / h] }, skyUnder: { _BenchFlip: [-1, 0, 0, 0], _ScreenParams: [w / 2, h / 2, 1 + 2 / w, 1 + 2 / h] } };
    own.open = own.smooth = { _ScreenParams: [w / 2, h / 2, 1 + 2 / w, 1 + 2 / h] };
    own.shadow = { unity_MatrixVP: cast.clip, _ShadowBias: [-1.2 * cast.texel, -0.75 * cast.texel, 0, 0] };
    own.movedShade = { unity_MatrixVP: shade.clip, _ShadowBias: [-1.5 * shade.texel, 0, 0, 0] };
    const head = Buffer.alloc(8 + 38 * 4);
    head.writeUInt32LE(n, 0);
    head.writeUInt32LE(1, 4);
    [...view.clip, ...f.eye, ...castEye, ...flipped].forEach((v, i) => head.writeFloatLE(v, 8 + i * 4));
    return Buffer.concat([head, ...programs.map((p) => uniformBlock(reflects[of[p] ?? p], { ...globals, ...own[p] }).bytes)]);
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
      if (Date.now() - said > 30000) {
        said = Date.now();
        log(`${done} of ${count} frames, ${((Date.now() - began) / 1000 / done).toFixed(2)} s each`);
      }
    });
    p.on('close', (c) => (c ? fail(new Error(`a host stopped: ${err}`)) : ok()));
  })));
  return { done, seconds: (Date.now() - began) / 1000 };
}

export async function encoded(film, [width, height], fps, out, { crf = 21 } = {}) {
  mkdirSync(dirname(resolve(out)), { recursive: true });
  const p = spawn('ffmpeg', ['-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgb24', '-s', `${width}x${height}`, '-r', String(fps), '-i', '-', '-vf', 'scale=out_color_matrix=bt709:out_range=tv', '-c:v', 'libx264', '-preset', 'slow', '-crf', String(crf), '-pix_fmt', 'yuv420p', '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'bt709', '-color_range', 'tv', '-movflags', '+faststart', out], { stdio: ['pipe', 'inherit', 'inherit'] });
  const ended = new Promise((ok, fail) => p.on('close', (c) => (c ? fail(new Error('ffmpeg failed')) : ok())));
  for (const { folder, n } of film) {
    const bytes = Buffer.alloc(width * height * 3), f = openSync(join(folder, 'frames', `${String(n).padStart(6, '0')}.rgb`), 'r');
    readSync(f, bytes, 0, bytes.length, 0);
    closeSync(f);
    if (!p.stdin.write(bytes)) await new Promise((ok) => p.stdin.once('drain', ok));
  }
  p.stdin.end();
  await ended;
  return statSync(out).size;
}

export async function filmed(walkFile, out, { size = [1280, 720], fps = 24, only, workers = cpus().length, crf, draw = true, check = true, every = 1, stills, log = console.log, again = true } = {}) {
  const walk = JSON.parse(readFileSync(walkFile, 'utf8')), t = tools(), reflects = compiled(t), lights = lightsOf(walk), tone = toneNumbers(readFileSync(join(boat, 'Scripts/Sky/ToneCurve.cs'), 'utf8')), film = [];
  let begins = 0, all = 0;
  for (let k = 0; k < walk.takes.length; k++) {
    if (only && !only.includes(k)) continue;
    const place = made(t, walk, k), take = planned(t, walk, k, place, fps), { folder } = place;
    log(`take ${k}, ${take.name ?? ''}: from ${begins.toFixed(1)} s, ${take.seconds.toFixed(1)} s, ${take.route.metres.toFixed(0)} m; at its places at ${take.placeTime.map((v) => v.toFixed(1)).join(', ')}; ${place.film.triangles} triangles in ${place.film.runs} runs of ${place.film.skins.length} looks`);
    begins += take.seconds;
    if (check) {
      const { faults, near } = checked(t, place, take, fps);
      faults.forEach((f) => log(`FAULT ${f}`));
      near.forEach((f) => log(`near: ${f}`));
    }
    if (!draw) continue;
    let wanted = take.frames.map((_, n) => n).filter((n) => n % every === 0);
    if (stills) wanted = [...new Set(stills.map((s) => Math.min(take.frames.length - 1, Math.round(s * fps))))];
    const moving = moved(t, walk, take, place, wanted);
    if (moving.said) log(moving.said);
    const block = frameBlocks(place.film, walk, take, lights, manifest(folder, place.film, moving, size, reflects, take, tone), reflects);
    if (again) rmSync(join(folder, 'frames'), { recursive: true, force: true });
    mkdirSync(join(folder, 'frames'), { recursive: true });
    const file = openSync(join(folder, 'frames.bin'), 'w');
    for (const n of wanted) writeFileSync(file, block(n));
    closeSync(file);
    const { seconds, done } = await drawnFrames(t, folder, wanted.length, Math.min(workers, wanted.length), log);
    all += seconds;
    log(`${done} frames in ${seconds.toFixed(0)} s, ${(seconds / Math.max(1, done)).toFixed(2)} s a frame`);
    film.push(...wanted.map((n) => ({ folder, n })));
  }
  log(`${begins.toFixed(1)} s of film`);
  if (!draw) return;
  const bytes = await encoded(film, size, stills ? 1 : fps / every, out, { crf });
  log(`${out}: ${(bytes / 1e6).toFixed(1)} MB, drawn in ${(all / 60).toFixed(0)} minutes`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), value = (name) => {
    const i = args.indexOf(`--${name}`);
    return i < 0 ? undefined : args.splice(i, 2)[1];
  }, flag = (name) => {
    const i = args.indexOf(`--${name}`);
    return i >= 0 && args.splice(i, 1).length > 0;
  };
  const list = (v) => v?.split(',').map(Number), number = (v) => (v === undefined ? undefined : Number(v));
  const o = { size: value('size')?.split('x').map(Number), fps: number(value('fps')), only: list(value('takes')), workers: number(value('workers')), crf: number(value('crf')), every: number(value('every')), stills: list(value('stills')) };
  if (flag('check')) o.draw = false;
  if (flag('unchecked')) o.check = false;
  if (flag('go-on')) o.again = false;
  for (const k of Object.keys(o)) if (o[k] === undefined) delete o[k];
  if (args.length < 1 || args.some((a) => a.startsWith('--'))) {
    console.error('usage: node tools/kit-bench/walk-film.mjs <walk.json> [out.mp4] [--check] [--unchecked] [--takes 0,2] [--stills s,s,... (of the take)] [--size 1280x720] [--fps 24] [--every 4 (one frame in four)] [--crf 21] [--workers 4] [--go-on]');
    process.exit(2);
  }
  await filmed(args[0], args[1] ?? join(build, `${basename(args[0], '.json')}.mp4`), o);
}
