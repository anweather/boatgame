// A building kind pictured without Unity: its recipe made by the game's plain code (Meshes/), drawn by the kit's own shader (Kit.shader's forward and shadow passes as they stand) on a software Vulkan driver or the machine's own card (tools/bench-card), under the city workbench's sun, sky and camera (WorkbenchPart.cs) and the game's tone curve: four sides, a corner at a person's height and a sheet of its variations; and a picture set beside a kept one. Usage: tools/kit-bench/README.md.
import { spawn } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { filmMade, filmSaid } from '../bench-card/film.mjs';
import { linearToRgb, passProgram, png, toneNumbers } from '../bench-card/lib.mjs';
import { cardTaken, run, tools } from '../bench-card/machine.mjs';
import { Sequence, laid as linked, newest } from '../bench-card/steps.mjs';
import { movedBetween, saidOf, scriptsOf, timeAsked, timesTaken } from '../bench-card/time.mjs';
import { box, capsule, linear, materials, number, painting, readPng, seenFrom, seenFromSun, seenInWater, sides, skyLight, stand, toSun, under, workbench } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const root = resolve(here, '../..');
export const boat = join(root, 'unity/Assets/Boat');
export const build = join(here, 'build');
const ours = { name: 'new', scripts: join(boat, 'Scripts'), spv: join(build, 'spv') };
const ShadowSize = 4096, SceneShadowSize = 8192, Sun = 1, IndoorLayer = 2, Canopies = 40, Lamps = 160, Smokes = 24, Rooms = 16, Panes = 4;
const glowOf = (glows, look) => glows[Object.keys(glows).filter((k) => look.startsWith(k)).sort((a, b) => b.length - a.length)[0]];

export const through = { 'kit.sail': [0.62, 0.54, 0.4, 0.12], 'kit.markred': [0.45, 0.2, 0.14, 0.12], 'kit.markblack': [0.1, 0.09, 0.08, 0.12], 'kit.palmleaf': [0.35, 0.4, 0.15, 0.12], 'kit.dryleaf': [0.35, 0.28, 0.14, 0.12], 'kit.stockfish': [0.4, 0.28, 0.16, 0.12], 'kit.cloth': [0.5, 0.45, 0.35, 0.12], 'kit.seaweed': [0.4, 0.5, 0.15, 0.12], 'kit.shipcanvas': [0.5, 0.44, 0.35, 0.9], 'kit.shipcanvasold': [0.5, 0.44, 0.35, 0.9], 'kit.sunmark': [0.5, 0.26, 0.12, 0.9], 'kit.tansail': [0.5, 0.4, 0.28, 0.9], 'kit.oldsail': [0.55, 0.5, 0.4, 0.9] };

export function compiled(t, { scripts, spv: out } = ours) {
  const kitShaders = join(scripts, 'Materials/Shaders'), stamp = join(out, 'reflects.json');
  const read = [kitShaders, join(scripts, 'World/Shaders'), join(scripts, 'Air/Shaders'), join(scripts, 'Sky/Shaders'), join(here, 'include'), join(here, '../sky-bench/include')];
  const since = Math.max(...read.map((f) => newest(f)), statSync(join(here, 'occlusion.hlsl')).mtimeMs, statSync(join(here, 'water.hlsl')).mtimeMs, statSync(join(here, 'sea.hlsl')).mtimeMs, statSync(join(here, 'skylight.hlsl')).mtimeMs, statSync(fileURLToPath(import.meta.url)).mtimeMs);
  if (existsSync(stamp) && statSync(stamp).mtimeMs > since) return JSON.parse(readFileSync(stamp, 'utf8'));
  mkdirSync(out, { recursive: true });
  const includes = [join(here, 'include'), join(here, '../sky-bench/include'), kitShaders, here].flatMap((i) => ['-I', i]);
  const words = ['_MAIN_LIGHT_SHADOWS', 'MAIN_LIGHT_CALCULATE_SHADOWS', '_SHADOWS_SOFT', '_LIGHT_LAYERS'].flatMap((w) => ['-D', w]);
  const dxc = (src, stage, entry, name) => run(t.dxc, ['-spirv', '-fspv-entrypoint-name=main', '-fvk-bind-globals', '60', '0', '-T', `${stage}_6_0`, '-E', entry, ...words, ...includes, src, '-Fo', join(out, name)], t.env);
  const kit = readFileSync(join(kitShaders, 'Kit.shader'), 'utf8').replaceAll('#include_with_pragmas', '#include');
  const programs = { kit: passProgram(kit, 0), shadow: passProgram(kit, 1), tone: passProgram(readFileSync(join(scripts, 'Sky/Shaders/ToneCurve.shader'), 'utf8'), 0) };
  const reflects = {};
  const source = (name) => {
    const src = join(out, `${name}.hlsl`);
    writeFileSync(src, programs[name].text);
    return src;
  };
  for (const [name, p] of Object.entries(programs)) {
    const src = source(name);
    dxc(src, 'vs', p.vertex, `${name}.vert.spv`);
    dxc(src, 'ps', p.fragment, `${name}.frag.spv`);
  }
  const occlusion = join(here, 'occlusion.hlsl');
  dxc(occlusion, 'vs', 'BenchWhole', 'whole.vert.spv');
  dxc(occlusion, 'vs', 'LitPassVertex', 'facing.vert.spv');
  for (const [name, entry] of [['facing', 'BenchFacing'], ['open', 'Open'], ['smooth', 'Smooth']]) dxc(occlusion, 'ps', entry, `${name}.frag.spv`);
  const water = join(here, 'water.hlsl');
  for (const [name, entry] of [['sky', 'BenchSky'], ['water', 'BenchWater'], ['bloom', 'BenchBloom']]) dxc(water, 'ps', entry, `${name}.frag.spv`);
  const sea = join(here, 'sea.hlsl');
  dxc(sea, 'vs', 'LitPassVertex', 'sea.vert.spv');
  dxc(sea, 'ps', 'SeaFace', 'sea.frag.spv');
  for (const [name, entry] of [['placed', 'BenchPlaced'], ['skyadded', 'SkyAdded']]) dxc(join(here, 'skylight.hlsl'), 'ps', entry, `${name}.frag.spv`);
  for (const name of ['placed', 'skyadded', 'kit', 'sea', 'tone', 'facing', 'open', 'smooth', 'sky', 'water', 'bloom']) reflects[name] = JSON.parse(run(t.cross, [join(out, `${name}.frag.spv`), '--reflect'], t.env));
  reflects.shadow = JSON.parse(run(t.cross, [join(out, 'shadow.vert.spv'), '--reflect'], t.env));
  writeFileSync(stamp, JSON.stringify(reflects));
  return reflects;
}

export function meshesBuilt(t) {
  const dll = join(build, 'kitmeshes/kitmeshes.dll');
  const since = Math.max(newest(join(here, 'Meshes')), newest(join(boat, 'Scripts')), newest(join(root, 'core/World')), newest(join(root, 'core/Islands')));
  if (!existsSync(dll) || statSync(dll).mtimeMs < since) {
    run(t.dotnet, ['build', join(here, 'Meshes'), '-c', 'Release', '-o', join(build, 'kitmeshes')], t.env);
    writeFileSync(dll, readFileSync(dll));
  }
  return dll;
}

const sceneCall = (t, o, folder) => [t.dotnet, [meshesBuilt(t), folder, `scene:${o.place}`, `eye=${o.eye.join(',')}`, `at=${o.at.join(',')}`, `reach=${o.reach}`, ...Object.entries(o.asked).map(([k, v]) => `${k}=${v}`), ...o.figures.map((f) => `figure=${f}`)]];

function meshesOf(t, o, folder) {
  const dll = meshesBuilt(t);
  if (o.scene) return void run(...sceneCall(t, o, folder), t.env);
  run(t.dotnet, [dll, folder, o.place, o.kind, o.furniture ? 'furniture' : 'type', o.seed, o.count, o.variants ?? '-'], t.env);
}

export class Pictures extends Sequence {
  constructor(folder, spv = ours.spv) {
    super(folder, spv);
  }

  absent(image) {
    return image.type === 'texture3D' ? 'black3d' : 'white';
  }
}

export function lightOf(o) {
  const w = workbench(readFileSync(join(boat, 'Scripts/Kit/Editor/WorkbenchPart.cs'), 'utf8'));
  return { ...w, ...o.light };
}

function stageOf(thing, sunk) {
  const [w, d] = [thing.hi[0] - thing.lo[0], thing.hi[2] - thing.lo[2]], out = Math.max(60, 4 * Math.max(w, d));
  return { pad: box([thing.lo[0] - out, -0.2, thing.lo[2] - out], [thing.hi[0] + out, sunk, thing.hi[2] + out]), figure: capsule([thing.hi[0] + 0.7, sunk, thing.lo[2] - 0.4], 1.8, 0.45) };
}

export async function draw(o) {
  const folder = join(build, `run-${process.pid}`);
  mkdirSync(folder, { recursive: true });
  try {
    return await drawn(o, folder);
  } finally {
    if (o.keep) console.log(`kit-bench: the run is kept in ${folder}`);
    else rmSync(folder, { recursive: true });
  }
}

export function airOf(o, light, sun) {
  const high = light.high ?? light.behind, low = light.low ?? light.behind, strong = light.sunColour.map((c) => linear(c) * light.sunStrength);
  const [thin = 0, from = 25] = o.haze ?? [];
  return {
    _BenchHaze: [thin, from, ...(o.mist ?? [0, 0])], _BenchHigh: [...high.map(linear), 0], _BenchLow: [...low.map(linear), 0],
    _BenchGlow: [...(light.glow ? light.glow.map(linear) : strong.map((c) => c * 0.3 * Math.max(0.35, 1 - 1.6 * sun[1]))), 0], _BenchClouds: o.clouds ?? [0, 0, 0, 0], _BenchNight: [...(o.stars ?? [0, 0]), 0, 0],
  };
}

export function skiesOf(count, gain, light, sun) {
  const low = (light.low ?? light.behind).map(linear), high = (light.high ?? light.behind).map(linear), strong = light.sunColour.map((c) => linear(c) * light.sunStrength), dim = Math.max(0, Math.min(1, 1 - sun[1] * 1.6));
  return Array.from({ length: count }, (_, k) => {
    const up = (k + 0.5) / count, around = k * 2.399963, across = Math.sqrt(1 - up * up), way = [across * Math.cos(around), up, across * Math.sin(around)];
    const toSun = Math.max(0, way[0] * sun[0] + way[1] * sun[1] + way[2] * sun[2]), t = 1 - (1 - up) ** 3.2;
    return { way, light: low.map((v, c) => ((v + (high[c] - v) * t + strong[c] * 0.3 * dim * toSun ** 5) * 2 * gain) / count) };
  });
}

export const runsOf = (skins) => skins.reduce((runs, s) => {
  const last = runs[runs.length - 1];
  if (last && last.first + last.count === s.first) last.count += s.count;
  else runs.push({ first: s.first, count: s.count });
  return runs;
}, []);

export function roomsOf(rooms, o, shades, kitDrawnCs, cut) {
  const number = (name) => Number(new RegExp(`\\b${name} = ([\\d.]+)f`).exec(kitDrawnCs)[1]), none = [0, 0, 0, 0], [fire, lamp, windows] = o.indoors;
  const four = (list) => (list.length ? list.flat() : none), burning = (at, k) => (at ? [...at, k] : none);
  const all = rooms.slice(0, Rooms), panes = all.flatMap((r) => Array.from({ length: Panes }, (_, k) => (r.panes[k] && windows ? [...r.panes[k].slice(0, 3), r.panes[k][3] * windows] : none)));
  return {
    _KitRooms: all.length, _BenchRooms: all.length, _KitPanes: 1, _KitIndoorShades: cut ? [1, 1, 1, 1] : [...shades, number('DeepestSky')],
    _KitIndoorReach: ['DoorReach', 'FireReach', 'LampReach', 'DoorLight'].map(number), _KitHearthGlow: [...['GlowReach', 'GlowShare', 'GlowMost'].map(number), 0],
    _KitRoomAt: four(all.map((r) => r.at)), _KitRoomSize: four(all.map((r) => r.size)), _BenchRoomAt: four(all.map((r) => r.at)), _BenchRoomSize: four(all.map((r) => r.size)),
    _KitRoomDoor: four(all.map((r) => burning(r.doors[0], 9))), _KitRoomDoorTwo: four(all.map((r) => burning(r.doors[1], 1))), _KitRoomPane: four(panes),
    _KitRoomFire: four(all.map((r) => burning(r.fire, Math.min(r.fireMost, fire)))), _KitRoomLamp: four(all.map((r) => burning(r.lamp, lamp))),
  };
}

function smallLights(rooms, o, light) {
  const day = light.side.map((c, i) => linear(c) + 0.35 * linear(light.sky[i]) + 0.05 * linear(light.sunColour[i]) * light.sunStrength);
  return rooms.slice(0, Rooms).flatMap((r, i) => [
    ...r.skins.map((w) => ({ at: w.at, reach: 3 + 3 * w.size, room: i + 1, colour: w.colour.map((c, k) => (0.7 * linear(c) + 0.12) * day[k] * o.indoors[2] * 24 * w.size) })),
    ...r.small.map((w) => ({ at: w.at, reach: 2 + 5 * w.size, room: i + 1, colour: w.colour.map((c) => (0.8 * linear(c) + 0.08) * o.indoors[3] * w.size * 9) })),
  ]);
}

function shineOf(scene, glows, o, light, sun) {
  const near = [0, 1, 2].map((i) => scene.eye[i] + 0.3 * (scene.at[i] - scene.eye[i])), from = (p) => Math.hypot(...p.map((v, i) => v - near[i]));
  const caps = [...(scene.canopies ?? [])].sort((a, b) => from(a.slice(0, 3)) - a[3] - from(b.slice(0, 3)) + b[3]).slice(0, Canopies);
  const lamps = o.lit ? [...(scene.lamps ?? [])].filter((l) => !glowOf(glows, l.look) || l.size > 0).sort((a, b) => from(a.at) - 6 * Math.min(a.size, 0.45) - from(b.at) + 6 * Math.min(b.size, 0.45)).slice(0, Lamps) : [];
  const smokes = o.smoke ? [...(scene.smokes ?? [])].sort((a, b) => b[3] - a[3]).slice(0, Smokes) : [];
  const small = smallLights(scene.rooms ?? [], o, light).sort((a, b) => from(a.at) - from(b.at)).slice(0, Lamps / 2), out = lamps.slice(0, Lamps - small.length);
  return {
    ...airOf(o, light, sun), _BenchCanopies: caps.flat(), _BenchLamps: [...small.flatMap((l) => [...l.at, l.reach]), ...out.flatMap((l) => [...l.at, 4 + 7 * l.size])],
    _BenchLampColours: [...small.flatMap((l) => [...l.colour, l.room]), ...out.flatMap((l) => [...l.colour.map((c) => (0.65 * linear(c) + 0.2) * o.lit * l.much * (0.35 + 1.5 * l.size) * (glowOf(glows, l.look)?.lights ?? 1.4)), 0])],
    ...(scene.column ? { _BenchColumn: scene.column.slice(0, 4), _BenchColumnForm: [...scene.column.slice(4, 7), scene.column[7] * (0.25 + 0.95 * (o.lamps ? 1 : 0))] } : { _BenchColumnForm: [0, 0, 0, 0] }),
    _BenchSmokes: smokes.flat(), _BenchWind: [...(o.wind ?? [1, 0.25]), o.smoke ?? 0, smokes.length],
    _BenchSnow: o.snow ?? 0,
    _BenchCounts: [caps.length, small.length + out.length, o.shade, o.wet],
  };
}

async function drawn(o, folder) {
  const began = Date.now(), clock = {}, lap = (name, since) => (clock[name] = (Date.now() - since) / 1000);
  const t = tools(), versions = [...(o.beside ? [{ name: 'old', scripts: scriptsOf(o.beside) }] : []), ours].map((v) => ({ spv: join(build, `spv-${createHash('sha1').update(v.scripts).digest('hex').slice(0, 12)}`), ...v }));
  for (const v of versions) v.reflects = compiled(t, v);
  lap('compile', began);
  let since = Date.now();
  const moving = o.movie ? moversStarted(t, o, folder) : null;
  if (moving) await moving.laid;
  else meshesOf(t, o, folder);
  lap('meshes', since);
  since = Date.now();
  const laid = versions.map((v) => laidOut(o, folder, v.name === 'new' && !o.time ? folder : join(folder, v.name), v));
  lap('ready', since);
  since = Date.now();
  const time = o.time ? timesTaken(t, folder, laid.map(({ seq }, i) => ({ name: versions[i].name, seq }))) : null;
  if (o.movie) return filmed(t, o, laid[0], moving, { clock, began });
  if (!time) laid[0].seq.run(t);
  lap('draw', since);
  return written(o, versions, laid, { clock, began, time, lap });
}

function moversStarted(t, o, folder) {
  const [cmd, args] = sceneCall(t, o, folder), p = spawn(cmd, [...args, 'stream=1'], { env: t.env, stdio: ['ignore', 'pipe', 'pipe'] });
  let said = '';
  const laid = new Promise((done, fail) => {
    p.stderr.on('data', (d) => {
      said += d;
      if (said.includes('laid\n')) done();
    });
    p.on('error', fail);
    p.on('close', (code) => (code ? fail(new Error(`the scene's people stopped (${code}):\n${said}`)) : done()));
  });
  return { p, laid };
}

async function filmed(t, o, { seq, width, height, stem, kit }, moving, { clock, began }) {
  const [frames, rate] = o.film, out = `${stem}.mp4`;
  mkdirSync(o.out, { recursive: true });
  seq.lines.push(`again ${frames}`, 'film view-given');
  const film = await filmMade(t, seq, { from: moving.p, width, height, rate, out, encoder: o.encoder });
  clock.all = (Date.now() - began) / 1000;
  const said = filmSaid(film, { rate, before: clock.compile + clock.meshes + clock.ready });
  writeFileSync(`${stem}.json`, JSON.stringify({ place: o.place, film, seconds: clock }, null, 1) + '\n');
  return { place: o.place, pictures: [out], said, seconds: clock, things: kit.things };
}

function laidOut(o, from, folder, { reflects, spv }) {
  o = { ...o };
  const kit = JSON.parse(readFileSync(join(from, 'kit.json'), 'utf8'));
  if (o.scene) {
    const all = kit.things, { lo, hi } = kit.scene;
    kit.things = [{ ...all[0], what: o.place, lo, hi, triangles: all.reduce((n, a) => n + a.triangles, 0), skins: all.flatMap((a) => a.skins) }];
    [o.eye, o.at, o.views, o.sheet] = [kit.scene.eye, kit.scene.at, ['given'], false];
  }
  const laid = materials(boat), light = lightOf(o), sun = toSun(light), sky = skyLight(light);
  const seq = new Pictures(folder, spv);
  const texture = (name, p, wrap, filter) => seq.texture(name, { dims: 2, width: p.width, height: p.height, depth: 1, mips: p.mips, channels: 4, wrap, filter, data: p.data });
  const one = (v) => ({ width: 1, height: 1, mips: 1, data: new Float32Array(v) });
  texture('white', one([1, 1, 1, 1]), 'repeat', 'linear');
  seq.texture('black3d', { dims: 3, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(4) });
  const paintings = {};
  const paintingOf = (skin) => {
    if (skin.painting === 'none') return null;
    if (skin.painting) {
      const p = kit.paintings[skin.painting];
      return (paintings[skin.painting] ??= Object.assign(painting({ ...p, rgb: readFileSync(join(from, p.file)) }, { firstRowOnTop: false, mips: !['straw', 'people'].includes(skin.painting) }), { name: skin.painting }));
    }
    const { picture } = laid[skin.paint] ?? laid.Stone;
    return picture ? (paintings[picture] ??= Object.assign(painting(readPng(readFileSync(picture)), { firstRowOnTop: true }), { name: `painting${Object.keys(paintings).length}` })) : null;
  };
  const skins = kit.things.map((thing) => thing.skins.map((skin) => {
    const gleam = glowOf(kit.glows, skin.look), flame = gleam?.burns, glow = gleam ? gleam.share * (flame ? 1 : o.asked?.in ? Math.max(Math.min(o.lit, 1), o.indoors[3] * 0.9) : Math.min(o.lit, 1)) : 0;
    const lets = kit.scene && through[skin.look], still = kit.scene && glowOf(kit.stills, skin.look);
    const material = laid[skin.paint] ?? laid.Stone, painted = paintingOf(skin), missing = skin.painting === 'checker';
    const own = ['straw', 'people'].includes(skin.painting) || skin.painting.startsWith('ground') || missing ? skin.colour.map(linear) : under(skin.colour, painted ? painted.mean : [1, 1, 1]);
    return {
      draw: { mesh: skin.moving ? 'people' : 'kit', first: skin.first, count: skin.count, cull: !lets && !skin.twoSided && material.cull && skin.painting !== 'straw' },
      base: painted?.name ?? 'white',
      frame: skin.frame ?? -1,
      wet: skin.look === 'water' || Boolean(still),
      lamp: skin.look.endsWith(' glow') && !skin.look.endsWith('fire glow'),
      globals: { _BaseColor: [...(flame ? own.map((c) => c * Math.max(0.06, 1 - gleam.share)) : gleam ? own.map((c) => c * gleam.body) : own), 1], _Smoothness: missing ? kit.missingGloss : skin.smoothness >= 0 ? skin.smoothness : material.smoothness, _BenchLayer: skin.layers, _BenchThrough: lets || [0, 0, 0, 0], ...(still ? { _BenchStill: [...still.colour.map(linear), still.deep] } : {}), _BenchEmission: missing ? own.map((c) => c * linear(kit.missingGlow)) : skin.look.endsWith('fire glow') ? own.map((c) => c * 0.8) : skin.look.endsWith(' glow') ? own.map((c) => c * o.lamps * (skin.look === 'lamp glow' ? 1 : 0.07)) : own.map((c) => c * glow) },
    };
  }));
  for (const p of Object.values(paintings)) texture(p.name, p, 'repeat', ['straw', 'people'].includes(p.name) ? 'nearest' : 'linear');
  const stages = { vertices: [], triangles: [] };
  const staged = kit.things.map((thing) => {
    const { pad, figure } = stageOf(thing, o.sunk);
    return (kit.scene ? [] : [[pad, light.pad], [figure, light.figure]].slice(0, o.figure ? 2 : 1)).map(([m, colour]) => {
      const at = stages.vertices.length / 8, first = stages.triangles.length;
      for (const v of m.vertices) stages.vertices.push(v);
      for (const i of m.triangles) stages.triangles.push(i + at);
      return { draw: { mesh: 'stage', first, count: m.triangles.length, cull: true }, base: 'white', globals: { _BaseColor: [...colour.map(linear), 1], _Smoothness: 0.3, _BenchLayer: 1 } };
    });
  });
  if (!o.lamps) skins.forEach((all, i) => (skins[i] = all.filter((s) => !s.lamp)));
  writeFileSync(join(folder, 'stage-vertices.bin'), Buffer.from(new Float32Array(stages.vertices).buffer));
  writeFileSync(join(folder, 'stage-triangles.bin'), Buffer.from(new Uint32Array(stages.triangles).buffer));
  if (from !== folder) for (const f of ['vertices.bin', 'triangles.bin']) linked(join(from, f), join(folder, f));
  if (o.movie) seq.lines.push('mesh people moving -');
  seq.lines.push('mesh kit vertices.bin triangles.bin', 'mesh stage stage-vertices.bin stage-triangles.bin');

  const shone = o.scene ? shineOf(kit.scene, kit.glows, o, light, sun) : {};
  const steady = {
    ...shone,
    _BaseMap_ST: [1, 1, 0, 0], _Surface: 0, _PatchOn: 0, _PatchCells: [1, 1, 1, 0], _KitGroundOn: 0, _KitRooms: 0, _KitPanes: 0, _KitIndoorShades: [...kit.indoorShades, 0], ...(kit.scene?.rooms.length ? roomsOf(kit.scene.rooms, o, kit.indoorShades, readFileSync(join(boat, 'Scripts/Kit/Drawn/KitDrawn.cs'), 'utf8'), kit.scene.cut) : {}),
    _BenchSunWay: [...sun, 0], _BenchSunLight: [...light.sunColour.map((c) => linear(c) * light.sunStrength), o.sunIn ? Sun | IndoorLayer : Sun],
    _BenchSkyMean: sky.mean, _BenchSkyRise: sky.rise, _BenchSkyBend: sky.bend, _BenchEmission: [0, 0, 0],
    _BenchOcclusion: [o.occlusion ? 1 : 0, 0.25, 0, 0], _BenchReach: [0.8, 0.4, 0, 0],
    _BenchSkyLit: [o.skies ? 1 : 0, o.skies ? 1 / o.skies[0] : 0, o.skies?.[3] ?? 0, 0], _BenchBounce: o.bounce ?? [0.3, 0.28, 0.27, 0.16], _BenchStill: [0, 0, 0, 0], _BenchStillIn: kit.scene?.water ?? 0, ...o.sets,
  };
  const [skyCount, skyGain = 1, skyReach = 70] = (kit.scene && o.skies) || [0], skies = skyCount ? skiesOf(skyCount, skyGain, light, sun) : [];
  const casting = skies.length ? skins[0].filter((s) => !s.wet && !s.lamp).map((s) => s.draw) : [], solid = [...runsOf(casting.filter((d) => d.mesh === 'kit')).map((r) => ({ mesh: 'kit', ...r, cull: false })), ...casting.filter((d) => d.mesh !== 'kit')];
  const skyLit = (vp, name, w, h) => {
    seq.part('sky-light');
    const g = { ...steady, _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h] };
    solid.forEach((draw, k) => seq.step('facing.vert.spv', 'placed', reflects.placed, { globals: { ...g, unity_MatrixVP: vp }, outputs: [`${name}place`, `${name}faced`], depth: `${name}deep`, wipe: k ? [] : [[`${name}place`, [0, 0, 0, 0]], [`${name}faced`, [0, 0, 0, 0]], [`${name}deep`, [0, 0, 0, 0]]], draw }));
    let from = `${name}sumA`, into = `${name}sumB`;
    skies.forEach((s, k) => {
      if (!s.cast) {
        seq.lines.push(`depth skydeep${k} 2048 2048`);
        for (const draw of solid) seq.step('shadow.vert.spv', 'shadow', { ...reflects.shadow, separate_images: [], separate_samplers: [] }, { globals: { ...steady, unity_MatrixVP: s.seen.clip, _ShadowBias: [0, 0, 0, 0] }, depth: `skydeep${k}`, draw });
        s.cast = true;
      }
      seq.step('whole.vert.spv', 'skyadded', reflects.skyadded, { globals: { ...g, _BenchWay: [...s.way, k], _BenchWayLight: [...s.light, Math.max(0.05, s.seen.texel * 1.2)], _BenchWayMap: s.seen.map }, outputs: [into], wipe: k ? [] : [[from, [0, 0, 0, 0]]], images: { _BenchPlaces: `${name}place`, _BenchFaced: `${name}faced`, _BenchSkySum: from, _BenchSkyMap: `skydeep${k}` } });
      [from, into] = [into, from];
    });
    return from;
  };
  const inFrame = (all, frame) => all.filter((s) => (s.frame ?? -1) < 0 || s.frame === frame);
  const shadows = kit.things.map((thing, i) => {
    const across = kit.scene ? SceneShadowSize : ShadowSize;
    const seen = kit.scene ? seenFromSun(sun, thing.lo, thing.hi, across) : seenFromSun(sun, [thing.lo[0] - 1.5, -0.1, thing.lo[2] - 1.5], [thing.hi[0] + 1.5, Math.max(thing.hi[1], 1.8), thing.hi[2] + 1.5], ShadowSize);
    const soft = seen.texel * 2.5, name = `shadow${i}`;
    let made = null;
    const cast = (frame) => {
      if (made === frame) return;
      if (made === null) seq.lines.push(`depth ${name} ${across} ${across}`);
      made = frame;
      seq.part('shadows');
      [...inFrame(skins[i], frame), ...staged[i].slice(kit.scene ? 0 : 1)].forEach((s, k) => seq.step('shadow.vert.spv', 'shadow', { ...reflects.shadow, separate_images: [], separate_samplers: [] }, { globals: { ...steady, unity_MatrixVP: seen.clip, _ShadowBias: kit.scene || o.smooth ? [-1.2 * o.bias * seen.texel, -0.75 * o.bias * seen.texel, 0, 0] : [0.1 * soft, -0.3 * soft, 0, 0] }, depth: name, wipe: k ? [] : [[name, [0, 0, 0, 0]]], draw: s.draw }));
    };
    return { name, map: seen.map, cast };
  });
  const framed = (thing) => [thing.lo, o.figure ? [thing.hi[0] + 1, Math.max(thing.hi[1], 1.8), thing.hi[2]] : thing.hi];
  const sizes = new Set();
  const scene = (view, i, name, frame = 0) => {
    const [w, h] = [view.width * o.fine, view.height * o.fine], size = `${w}x${h}`;
    if (!sizes.has(size)) {
      sizes.add(size);
      seq.target(`lit${size}`, w, h);
      seq.target(`facing${size}`, w, h);
      seq.target(`open${size}`, w, h, 1);
      seq.target(`smooth${size}`, w, h, 1);
      if (kit.scene) {
        seq.target(`mirror${size}`, w, h);
        seq.target(`bloomed${size}`, w, h);
        seq.lines.push(`depth under${size} ${w} ${h}`);
      }
      seq.lines.push(`depth deep${size} ${w} ${h}`);
      if (skies.length)
        for (const name of ['sky', 'pool']) {
          for (const part of ['place', 'faced', 'sumA', 'sumB']) seq.target(`${name}${part}`, w, h);
          seq.lines.push(`depth ${name}deep ${w} ${h}`);
        }
    }
    if (o.time || o.movie) seq.frame();
    shadows[i].cast(frame);
    const seen = seenFrom(view);
    const eye = { ...steady, unity_MatrixVP: seen.clip, _BenchFromClip: seen.back, _BenchForward: seen.forward, _WorldSpaceCameraPos: view.eye, _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h], _MainLightWorldToShadow: shadows[i].map };
    const all = [...inFrame(skins[i], frame), ...staged[i]], deep = `deep${size}`;
    let skyOver = 'white', skyUnder = 'white';
    if (skies.length) {
      const near = [0, 1, 2].map((c) => view.eye[c] + (kit.scene.at[c] - view.eye[c]) * Math.min(0.5, 25 / Math.hypot(...[0, 1, 2].map((d) => kit.scene.at[d] - view.eye[d]))));
      for (const s of skies) s.seen = seenFromSun(s.way, [near[0] - skyReach, near[1] - 30, near[2] - skyReach], [near[0] + skyReach, near[1] + 40, near[2] + skyReach], 2048);
      skyOver = skyLit(seen.clip, 'sky', w, h);
      skyUnder = skyLit(seenInWater(view, kit.scene.water), 'pool', w, h);
    }
    if (o.occlusion) {
      seq.part('corners');
      all.forEach((s, k) => seq.step('facing.vert.spv', 'facing', reflects.facing, { globals: eye, outputs: [`facing${size}`], depth: deep, wipe: k ? [] : [[`facing${size}`, [0, 0, 0, 0]], [deep, [0, 0, 0, 0]]], draw: s.draw }));
      seq.step('whole.vert.spv', 'open', reflects.open, { globals: eye, outputs: [`open${size}`], images: { _BenchFacings: `facing${size}` } });
      seq.step('whole.vert.spv', 'smooth', reflects.smooth, { globals: eye, outputs: [`smooth${size}`], images: { _BenchFacings: `facing${size}`, _BenchOpen: `open${size}` } });
    }
    const behind = [...light.behind.map(linear), 1], water = { _BenchFlip: [1, o.asked?.in ? 1 : 0, o.lamps ? 1 : 0, o.ripple ?? 0], _BenchShallow: o.sea ? [...o.sea.slice(0, 3).map(linear), o.sea[6]] : [0.12, 0.105, 0.075, 1.3], _BenchDeepest: o.sea ? [...o.sea.slice(3, 6).map(linear), 0] : [0.045, 0.065, 0.05, 0] };
    const lit = (into, depth, things, globals, open, sky = skyOver) => things.forEach((s, k) => seq.step('kit.vert.spv', 'kit', reflects.kit, {
      globals: { ...globals, ...s.globals }, outputs: [into], depth, draw: kit.scene && into !== `lit${size}` ? { ...s.draw, cull: false } : s.draw, wipe: k ? [] : [...(kit.scene ? [] : [[into, behind]]), [depth, [0, 0, 0, 0]]],
      images: { _BaseMap: s.base, _MainLightShadowmapTexture: shadows[i].name, _ScreenSpaceOcclusionTexture: open, _BenchSkyLight: sky },
    }));
    seq.part('kit');
    if (!kit.scene) lit(`lit${size}`, deep, all, eye, `smooth${size}`);
    else {
      const dry = all.filter((s) => !s.wet), wet = all.filter((s) => s.wet), sky = (into, flip) => seq.step('whole.vert.spv', 'sky', reflects.sky, { globals: { ...eye, ...water, _BenchFlip: [flip, 0, 0, 0] }, outputs: [into] });
      seq.part('mirror');
      sky(`mirror${size}`, -1);
      lit(`mirror${size}`, `under${size}`, dry, { ...eye, unity_MatrixVP: seenInWater(view, kit.scene.water), _BenchOcclusion: [0, 0.25, 0, 0] }, 'white', skyUnder);
      seq.part('kit');
      sky(`lit${size}`, 1);
      lit(`lit${size}`, deep, dry, eye, `smooth${size}`);
      seq.part('water');
      for (const s of wet) seq.step('facing.vert.spv', 'water', reflects.water, { globals: { ...eye, ...water, ...(s.globals._BenchStill ? { _BenchStill: s.globals._BenchStill } : {}) }, outputs: [`lit${size}`], depth: deep, draw: { ...s.draw, cull: false }, images: { _BenchMirror: `mirror${size}`, _MainLightShadowmapTexture: shadows[i].name } });
      seq.part('bloom');
      seq.step('whole.vert.spv', 'bloom', reflects.bloom, { globals: { ...eye, ...water }, outputs: [`bloomed${size}`], images: { _BenchLit: `lit${size}`, _BenchFacings: `facing${size}` } });
    }
    seq.part('tone-curve');
    seq.target(name, view.width, view.height);
    seq.step('tone.vert.spv', 'tone', reflects.tone, { globals: toneNumbers(readFileSync(join(boat, 'Scripts/Sky/ToneCurve.cs'), 'utf8')), outputs: [name], images: { _BlitTexture: kit.scene ? `bloomed${size}` : `lit${size}` } });
    if (!o.movie) seq.lines.push(`save ${name} ${name}.f32`);
  };

  const [width, height] = o.size, fov = o.fov ?? light.fov, views = [];
  const first = kit.things[o.which] ?? kit.things[0], firstAt = kit.things.indexOf(first);
  for (const name of o.time ? o.views.slice(0, 1) : o.views) {
    const view = name === 'given' ? { eye: o.eye, at: o.at, fov, width, height, near: o.asked?.in ? 0.05 : 0.1 } : stand(name, ...framed(first), { fov, width, height });
    for (let f = 0; f < (o.movie || o.time ? 1 : o.film?.[0] ?? 1); f++) {
      const title = o.film && !o.movie && !o.time ? `${name}-${String(f).padStart(4, '0')}` : name;
      scene(view, firstAt, `view-${title}`, f);
      views.push({ name: title, view });
    }
  }
  let sheet = null;
  if (o.sheet && !o.time && kit.things.length > 1) {
    const n = kit.things.length, across = Math.ceil(Math.sqrt(n)), down = Math.ceil(n / across), gap = 4;
    const cell = { fov, width: Math.floor((width - gap * (across - 1)) / across), height: Math.floor((height - gap * (down - 1)) / down) };
    const stood = kit.things.map((thing) => stand('corner', ...framed(thing), cell)), away = Math.max(...stood.map((v) => v.away));
    sheet = { across, gap, cell, cells: stood.map((v, i) => {
      const middle = [v.at[0], 0, v.at[2]], tall = Math.max(...kit.things.map((k) => k.hi[1]));
      const view = { ...v, eye: [middle[0] + ((v.eye[0] - middle[0]) * away) / v.away, v.eye[1], middle[2] + ((v.eye[2] - middle[2]) * away) / v.away], at: [middle[0], tall * 0.45, middle[2]] };
      scene(view, i, `cell${i}`);
      return `cell${i}`;
    }) };
  }
  const stem = join(o.out, `${o.place.replace(/[^a-z0-9]+/gi, '-')}-${o.kind.replace(/[^a-z0-9]+/gi, '-')}`.toLowerCase());
  return { seq, kit, views, sheet, light, stem, width, height };
}

function written(o, versions, laid, { clock, began, time, lap }) {
  const since = Date.now(), { seq, kit, views, sheet, light, stem, width, height } = laid.at(-1);
  mkdirSync(o.out, { recursive: true });
  const pictures = views.map(({ name }) => {
    const file = `${stem}-${name}.png`;
    writeFileSync(file, png(width, height, linearToRgb(seq.read(`view-${name}.f32`), width, height)));
    return file;
  });
  let moved;
  if (laid.length > 1) {
    const [old, now] = laid.map((l) => linearToRgb(l.seq.read(`view-${views[0].name}.f32`), width, height));
    writeFileSync(`${stem}-${views[0].name}-old.png`, png(width, height, old));
    pictures.push(`${stem}-${views[0].name}-old.png`);
    moved = movedBetween(old, now);
  }
  if (sheet) {
    const rgb = Buffer.alloc(width * height * 3, 40), { cell } = sheet;
    sheet.cells.forEach((name, i) => {
      const ox = (i % sheet.across) * (cell.width + sheet.gap), oy = Math.floor(i / sheet.across) * (cell.height + sheet.gap);
      const drawn = linearToRgb(seq.read(`${name}.f32`), cell.width, cell.height);
      for (let y = 0; y < cell.height; y++) drawn.copy(rgb, ((oy + y) * width + ox) * 3, y * cell.width * 3, (y + 1) * cell.width * 3);
      number(rgb, width, ox + 10, oy + 10, i + 1, 4);
    });
    writeFileSync(`${stem}-sheet.png`, png(width, height, rgb));
    pictures.push(`${stem}-sheet.png`);
  }
  lap('write', since);
  clock.all = (Date.now() - began) / 1000;
  const report = { place: o.place, kind: o.kind, pictures, ...(time ? { time, said: saidOf(time, o.beside) } : {}), ...(moved ? { moved } : {}), seconds: clock, light, views, unset: [...seq.unset].sort(),
    things: kit.things.map((thing) => ({ what: thing.what, plot: [thing.frontage, thing.depth], built: thing.hi.map((v, i) => Number((v - thing.lo[i]).toFixed(2))), door: thing.door, triangles: thing.triangles, looks: thing.skins.map((s) => s.look) })) };
  writeFileSync(`${stem}.json`, JSON.stringify(report, null, 1) + '\n');
  return report;
}

export const hours = { dawn: 7.3, noon: 12, dusk: 19 };
export const poses = ['stand', 'walk', 'carry', 'sit', 'floor', 'squat', 'work', 'reach', 'wave', 'play', 'pole', 'give', 'child', 'run', 'swing', 'swim', 'mend'];

const usage = `usage, from the repository's root:
  node tools/kit-bench/bench.mjs draw <city | village:<key>> "<type>" <folder>
       [--furniture] [--count 4] [--variants a,b,c] [--seed 13] [--which 1] [--sunk metres]
       [--views street,right,back,left,corner] [--no-sheet] [--no-figure] [--no-occlusion] [--size 1280x720] [--fov 40] [--smooth (grown skins: more shadow bias)]
       [--eye x,y,z --at x,y,z] [--sun high,from] [--sun-strength 1.6] [--sun-colour r,g,b] [--sky r,g,b] [--side r,g,b]
       [--ground r,g,b] [--behind r,g,b] [--set _Name=a,b,c] [--keep]
       [--card (the machine's own graphics card)] [--time (what each part of a frame takes; with a number after it, a scene's moment)] [--beside <commit or folder> (the same, by turns with its shaders)]
  node tools/kit-bench/bench.mjs scene <place's key> <name> <folder> --eye x,up,z --at x,up,z [--reach 400 (metres)] [--whole 75 (metres drawn whole)] [--plain 520 (metres drawn plain, far shapes past that)] [--fine 1 (a draft)] [--bias 1 (the shadow's, more for thin cloth)]
       (a whole place on its ground: x, z the ground's metres, up from the ground, the water or a boardwalk)
       (the new village as it rises: the key new-village:<seed>:<days since the landing>[:<crew>], an eye 14 m up or more taken as looking from above)
       [--figure x,z[,up[,turn[,pose]]] ...] [--hour dawn|noon|dusk|18.6 (the place's own people at that hour of the clock)] [--film frames,a second,from (them moving, so many pictures from so many seconds after the hour)] [--movie (the film straight into an .mp4, no pictures between)] [--encoder libx264 (or a card's own, h264_nvenc, h264_videotoolbox)]
       [--high r,g,b --low r,g,b --glow r,g,b (the sky overhead, at its edge, round the sun)] [--clouds share,size,x,z] [--stars much,moon] [--haze metres[,from]] [--mist high,metres (lying low)]
       [--lit 1 (its lamps' light, and what glows)] [--lamps brightness (the flames themselves, with a bloom)] [--shade 0.22 (the least of the sky under a cap)]
       [--in "a building's name" (eye, at and figures in its own frame: x along its front, up from its floor, z back; several, joined by +, stand side by side cut open)] [--cut metres (nothing higher over each floor)]
       [--indoors fire,lamp,windows,small (how bright each burns in a room: by day 0.9,0,1,0.7; at night 2.4,3.6,0,1)] [--sun-in (the sun on indoor faces, which the game keeps off them)] [--rock degrees (what floats)] [--time seconds (the place at that moment of its own clock, where it moves by itself)] [--hovers (the eye does not ride what moves)] [--thin (the town as it is laid light for play)] [--smoke 1 (how thick its hearths smoke, 0 for none)] [--wind x,z (which way and how hard the smoke is drawn)]
       [--skies 48[,gain[,metres[,share]]] (the sky's light by that many shadows: a court, a lane, a doorway as dark as they are; the share of it given to rooms, 0 without, for a white hall; the game has none of it)] [--bounce r,g,b,share (what the ground throws back, and its share where no sky is seen)]
       [--wet 0.8 (after rain)] [--snow 0.8 (falling, and lying where the sun, set overhead, falls)] [--ripple 1 (small waves on water laid flat)] [--sea r,g,b,r,g,b,metres (shallow, deep, how far down it clears)] [--size] [--fov] [--sun] and the rest of the light
  node tools/kit-bench/bench.mjs beside <ours.png> <kept picture> <out.png> [--part left,top,right,bottom] [--kept-part left,top,right,bottom]
       (the parts as shares of each picture, 0 to 1)`;

export function sceneOptions(given) {
  const { rest: kept, time: clocked, beside } = timeAsked(given), args = kept.filter((a) => a !== '--movie'), movie = args.length < kept.length;
  const figures = [], asked = {}, rest = [...args];
  const taken = (name) => {
    const i = rest.indexOf(`--${name}`);
    return i < 0 ? undefined : String(rest.splice(i, 2)[1]);
  };
  const numbers = (name, usual, ...counts) => {
    const said = taken(name), v = said?.split(',').map(Number);
    if (v && (!counts.includes(v.length) || v.some((n) => !Number.isFinite(n)))) throw new Error(`--${name} needs ${counts.join(' or ')} numbers\n${usage}`);
    return v ?? usual;
  };
  for (let f = taken('figure'); f; f = taken('figure')) {
    const [x, z, up = 0, turn = 0, pose = 'stand'] = f.split(',');
    if ([x, z, up, turn].some((n) => !Number.isFinite(n === '' ? NaN : Number(n))) || !poses.includes(pose)) throw new Error(`a figure is x,z[,up[,turn[,pose]]], the pose one of ${poses.join(' ')}: not ${f}\n${usage}`);
    figures.push(f);
  }
  const [reach] = numbers('reach', [400], 1), [lamps] = numbers('lamps', [0], 1), [wet] = numbers('wet', [0], 1), [whole] = numbers('whole', [75], 1), [plain] = numbers('plain', [520], 1);
  const haze = numbers('haze', null, 1, 2), mist = numbers('mist', null, 2), sea = numbers('sea', null, 7), clouds = numbers('clouds', null, 4), stars = numbers('stars', null, 2), film = numbers('film', null, 3), said = taken('hour'), hour = hours[said] ?? Number(said);
  if (said !== undefined && !(hour >= 0 && hour <= 24)) throw new Error(`--hour is one of ${Object.keys(hours).join(', ')}, or an hour of the clock such as 18.6\n${usage}`);
  if (film && !(Number.isInteger(film[0]) && film[0] > 0 && film[1] > 0)) throw new Error(`--film is how many frames, how many a second and from which second\n${usage}`);
  if (!(reach > 0) || !(whole >= 0) || !(plain >= 0) || !(lamps >= 0) || !(wet >= 0) || rest.length < 3) throw new Error(usage);
  if (film && said === undefined) throw new Error('--film needs an --hour to start from');
  if (movie && !film) throw new Error('--movie needs a --film to make');
  if (said !== undefined) asked.hour = hour;
  if (film) asked.film = film.join(',');
  const encoder = taken('encoder') ?? 'libx264', within = taken('in'), cut = numbers('cut', null, 1), rock = numbers('rock', null, 1), indoors = numbers('indoors', [0.9, 0, 1, 0.7], 4), smoke = numbers('smoke', [1], 1), wind = numbers('wind', [1, 0.25], 2), [ripple] = numbers('ripple', [0], 1), [snow] = numbers('snow', [0], 1), time = numbers('time', null, 1), skies = numbers('skies', null, 1, 2, 3, 4), bounce = numbers('bounce', null, 4), sunIn = rest.indexOf('--sun-in');
  if (sunIn >= 0) rest.splice(sunIn, 1);
  if (within) asked.in = within;
  if (cut) asked.cut = cut[0];
  if (rock) asked.rock = rock[0];
  if (time) asked.time = time[0];
  const hovers = rest.indexOf('--hovers');
  if (hovers >= 0) asked.hovers = rest.splice(hovers, 1).length;
  const thin = rest.indexOf('--thin');
  if (thin >= 0) asked.thin = rest.splice(thin, 1).length;
  if (thin >= 0 && (within || time)) throw new Error(`--thin is a whole town at rest, seen from outside its rooms: not with --in or --time\n${usage}`);
  asked.whole = whole;
  asked.plain = plain;
  const o = options(rest);
  if (!o.eye) throw new Error('a scene needs --eye x,up,z and --at x,up,z (up from the ground or the water)');
  if (movie && clocked) throw new Error('--movie films; --time and --beside time one frame: one or the other');
  return { ...o, scene: true, time: clocked, beside, figures, asked, film, movie, encoder, reach, haze, lamps, wet, sea, mist, clouds, stars, indoors, sunIn: sunIn >= 0, smoke: smoke[0], wind, ripple, snow, skies, bounce };
}

export function options(args) {
  const { rest, time, beside } = timeAsked(args), flag = (name) => {
    const i = rest.indexOf(`--${name}`);
    return i >= 0 && rest.splice(i, 1).length > 0;
  };
  const value = (name) => {
    const i = rest.indexOf(`--${name}`);
    if (i < 0) return undefined;
    if (i + 1 >= rest.length) throw new Error(`--${name} needs a value`);
    return rest.splice(i, 2)[1];
  };
  const numbers = (name, count) => {
    const v = value(name)?.split(',').map(Number);
    if (v && (v.length !== count || v.some((n) => !Number.isFinite(n)))) throw new Error(`--${name} needs ${count} number${count > 1 ? 's, with commas' : ''}`);
    return v;
  };
  const light = {};
  const sun = numbers('sun', 2);
  if (sun) [light.sunHigh, light.sunFrom] = sun;
  for (const [name, key] of [['sun-colour', 'sunColour'], ['sky', 'sky'], ['side', 'side'], ['ground', 'ground'], ['behind', 'behind'], ['high', 'high'], ['low', 'low'], ['glow', 'glow']]) {
    const v = numbers(name, 3);
    if (v) light[key] = v;
  }
  const strength = numbers('sun-strength', 1);
  if (strength) [light.sunStrength] = strength;
  const eye = numbers('eye', 3), at = numbers('at', 3);
  if (!eye !== !at) throw new Error('--eye and --at go together');
  const lit = numbers('lit', 1)?.[0] ?? 0, shade = numbers('shade', 1)?.[0] ?? 0.22, fine = numbers('fine', 1)?.[0] ?? 2, bias = numbers('bias', 1)?.[0] ?? 1;
  const sets = {};
  for (let s = value('set'); s; s = value('set')) sets[s.split('=')[0]] = s.split('=')[1].split(',').map(Number);
  const o = {
    furniture: flag('furniture'), sheet: !flag('no-sheet'), figure: !flag('no-figure'), occlusion: !flag('no-occlusion'), keep: flag('keep'),
    count: numbers('count', 1)?.[0] ?? 4, variants: value('variants'), seed: numbers('seed', 1)?.[0] ?? 13, sunk: numbers('sunk', 1)?.[0] ?? 0, which: (numbers('which', 1)?.[0] ?? 1) - 1,
    views: value('views')?.split(',') ?? (eye ? ['given'] : [...sides, 'corner']), size: value('size')?.split('x').map(Number) ?? [1280, 720], fov: numbers('fov', 1)?.[0], eye, at, light, sets, lit, shade, fine, bias, lamps: 0, indoors: [0.9, 0, 1, 0.7], wet: 0, smooth: flag('smooth'), time, beside,
  };
  if (o.size.length !== 2 || o.size.some((n) => !(n > 0))) throw new Error('--size is <width>x<height>');
  const unknown = rest.find((r) => r.startsWith('--'));
  if (unknown || rest.length !== 3) throw new Error(unknown ? `no option ${unknown}\n${usage}` : usage);
  [o.place, o.kind, o.out] = rest;
  o.out = resolve(o.out);
  return o;
}

export function beside(args) {
  const [ours, kept, out] = args;
  if (!ours || !kept || !out) throw new Error(usage);
  const part = (name) => {
    const i = args.indexOf(`--${name}`);
    const v = i < 0 ? [0, 0, 1, 1] : (args[i + 1] ?? '').split(',').map(Number);
    if (v.length !== 4 || v.some((n) => !(n >= 0 && n <= 1)) || v[0] >= v[2] || v[1] >= v[3]) throw new Error(`--${name} needs four shares from 0 to 1: left,top,right,bottom`);
    return v;
  };
  mkdirSync(dirname(resolve(out)), { recursive: true });
  return JSON.parse(run('python3', [join(here, 'beside.py'), ours, kept, out, JSON.stringify(part('part')), JSON.stringify(part('kept-part'))], process.env));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [what, ...args] = process.argv.slice(2);
  try {
    if (what === 'beside') {
      const r = beside(args);
      console.log(`kit-bench: ${r.picture}: the kept picture, ours, and ours half laid over it`);
      process.exit(0);
    }
    if (what !== 'draw' && what !== 'scene') throw new Error(usage);
    const asked = await cardTaken(args, 'kit-bench'), r = await draw(what === 'scene' ? sceneOptions(asked) : options(asked)), s = r.seconds;
    if (r.said) {
      console.log(`kit-bench: ${r.said}`);
      if (r.moved) console.log(`kit-bench: old and new pictures differ by at most ${r.moved.most} of 255, on ${(100 * r.moved.share).toFixed(2)}% of their numbers`);
      for (const p of r.pictures) console.log(`kit-bench: ${p}`);
      process.exit(0);
    }
    r.things.forEach((v, i) => console.log(`kit-bench: ${i + 1}: ${v.what}; built ${v.built[0]} by ${v.built[2]} m, ${v.built[1]} m high; door ${v.door || 'none said'}; ${v.triangles} triangles`));
    for (const p of r.pictures) console.log(`kit-bench: ${p}`);
    console.log(`kit-bench: ${r.pictures.length} pictures in ${s.all.toFixed(1)} s, ${(s.all / r.pictures.length).toFixed(1)} s each (shaders ${s.compile.toFixed(1)}, recipe ${s.meshes.toFixed(1)}, made ready ${s.ready.toFixed(1)}, drawn ${s.draw.toFixed(1)}, written ${s.write.toFixed(1)})`);
  } catch (e) {
    console.error(`kit-bench: ${e.message}`);
    process.exit(1);
  }
}
