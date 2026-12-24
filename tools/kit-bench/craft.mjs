// The crew's own raft or ship on the sea bench's sea (#1709, --craft <file.json>): her mesh by the kit bench's meshes program, in her own frame with the water at nought, laid on the waves by the pose Inputs/Program.cs worked out (_BenchCraftPose), drawn by the kit's own shader under this picture's sun and sky, into the solid picture the sea is seen through as well as the one shown; her corners' shade by the kit bench's occlusion, her lamp by its own sum. Usage: tools/sea-bench/README.md.
import { copyFileSync, readFileSync, statSync, writeFileSync } from 'node:fs';
import { createHash } from 'node:crypto';
import { join } from 'node:path';
import { boat, build as kitBuild, compiled, meshesBuilt, through } from './bench.mjs';
import { basis, columns, linear, materials, painting, readPng, seenFromSun, under } from './lib.mjs';
import { madeWhole } from '../sky-bench/lib.mjs';
import { lightToward } from '../sea-bench/lib.mjs';
import { lampLight, swungBy } from '../sea-bench/lights.mjs';

const Shadow = 4096, Kept = join(kitBuild, 'crafts');
const samplers = { sampler_BaseMap: 'repeat linear slanted', sampler_PointClamp: 'clamp nearest', sampler_point_clamp: 'clamp nearest', sampler_LinearClamp: 'clamp linear', sampler_linear_clamp: 'clamp linear', sampler_LinearClampCompare: 'clamp linear compare' };
const notHers = /^(water|isle|foam|wake)/;
const forms = { raft: { half: [1.2, 2.0], taper: 0, reach: [3.4, 7, 3.6] }, ship: { half: [2.9, 13.6], taper: 1, reach: [14, 23, 22] } };
const waterOf = (c) => (c.boat === 'ship' ? Number(/float Waterline = (-?[\d.]+)f/.exec(readFileSync(join(boat, 'Scripts/BoatPlan/ShipPlan.cs'), 'utf8'))[1]) : 0);

export function craftAsked(file, name) {
  const all = JSON.parse(readFileSync(file, 'utf8')), view = all.views?.[name] ?? all;
  const c = { ...all.base, ...view, raft: { ...all.base?.raft, ...view.raft } };
  const [dx, dy, dz] = c.at.map((v, i) => v - c.eye[i]), heading = c.heading ?? 81;
  return {
    craft: c,
    options: {
      boat: `${c.eye[0]},${c.eye[2]},${heading},${c.speed ?? 2.2}`, aboard: 1, eye: String(c.eye[1] - waterOf(c)), 'craft-half': forms[c.boat].half.join(','), 'craft-taper': forms[c.boat].taper,
    },
    yaw: String(heading + (Math.atan2(dx, dz) * 180) / Math.PI), pitch: (Math.atan2(dy, Math.hypot(dx, dz)) * 180) / Math.PI,
  };
}

function meshOf(run, t, c) {
  const dll = meshesBuilt(t), key = createHash('sha1').update(JSON.stringify([c.boat, c.raft, c.swing, c.people, c.dress, c.boat === 'ship' ? [c.eye, c.at] : 0, statSync(dll).mtimeMs])).digest('hex').slice(0, 16), folder = join(Kept, key);
  madeWhole(folder, 'whole', (into) => {
    if (c.boat === 'raft') {
      writeFileSync(join(into, 'spec.json'), JSON.stringify({ eye: c.eye, at: c.at, waves: [], raft: { ...c.raft, lampHangs: swungBy(c.swing) }, people: c.people ?? [], fish: 0, isle: -1, noSea: true }));
      run(t.dotnet, [dll, into, 'raft', join(into, 'spec.json')], t.env);
    } else run(t.dotnet, [dll, into, `scene:ship-${c.dress}`, `eye=${c.eye.join(',')}`, `at=${c.at.join(',')}`, 'reach=260'], t.env);
    writeFileSync(join(into, 'whole'), '');
  });
  const made = JSON.parse(readFileSync(join(folder, c.boat === 'raft' ? 'raft.json' : 'kit.json'), 'utf8'));
  const skins = c.boat === 'raft' ? made.skins : made.things.flatMap((a) => a.skins);
  return { folder, made, skins: skins.filter((s) => !notHers.test(s.look)), water: c.boat === 'raft' ? 0 : made.scene.water, lamps: c.boat === 'raft' ? (made.lamp ? [{ at: made.lamp, much: 1.9, reach: 14, colour: [1, 0.62, 0.28] }] : []) : made.scene.lamps.map((l) => ({ at: l.at, much: 0.5 + 2 * l.size, reach: 4 + 7 * l.size, colour: [1, 0.62, 0.28] })) };
}

export const lampLifted = (run, t, c) => (c.lamp ? meshOf(run, t, c).made.lamp[1] - lampLight().rests : 0);

function laidOnTheSea(from, to, pose, water) {
  const v = new Float32Array(new Uint8Array(readFileSync(from)).buffer), [sx, sy, sz, ux, uy, uz, fx, fy, fz, cx, cy, cz] = pose;
  const turn = (x, y, z) => [sx * x + ux * y + fx * z, sy * x + uy * y + fy * z, sz * x + uz * y + fz * z];
  for (let i = 0; i < v.length; i += 8) {
    const p = turn(v[i], v[i + 1] - water, v[i + 2]), n = turn(v[i + 3], v[i + 4], v[i + 5]);
    [v[i], v[i + 1], v[i + 2], v[i + 3], v[i + 4], v[i + 5]] = [p[0] + cx, p[1] + cy, p[2] + cz, ...n];
  }
  writeFileSync(to, Buffer.from(v.buffer));
  return ([x, y, z]) => turn(x, y - water, z).map((q, i) => q + pose[9 + i]);
}

function seenFromLamp(lamp, size) {
  const { forward, right, up } = basis([0, 0, 0], lamp.aimed), tan = Math.tan((lamp.wide * Math.PI) / 360), row = (a, k) => [...a.map((x) => x * k), -a.reduce((s, x, i) => s + x * lamp.at[i], 0) * k];
  const across = row(right, 1 / tan), down = row(up, -1 / tan), away = row(forward, 1), near = [0, 0, 0, lamp.near], half = (r) => r.map((x, i) => 0.5 * x + 0.5 * away[i]);
  return { clip: columns([across, down, near, away]), map: columns([half(across), half(down), near, away]), texel: 4 / size };
}

export function craftIn({ run, t, seq, craft: c, globals: g, behind, sun, lamp, eye, cam, width, height }) {
  const reflects = compiled(t), spv = join(kitBuild, 'spv'), pose = g._BenchCraftPose, { folder, made, skins, water, lamps } = meshOf(run, t, c);
  for (const f of ['kit.vert', 'kit.frag', 'kitlamp.frag', 'shadow.vert', 'shadow.frag', 'facing.vert', 'facing.frag', 'whole.vert', 'open.frag', 'smooth.frag']) copyFileSync(join(spv, `${f}.spv`), join(seq.folder, `craft-${f}.spv`));
  const world = laidOnTheSea(join(folder, 'vertices.bin'), join(seq.folder, 'craft-vertices.bin'), pose, water);
  copyFileSync(join(folder, 'triangles.bin'), join(seq.folder, 'craft-triangles.bin'));
  seq.lines.push('mesh craft craft-vertices.bin craft-triangles.bin');
  const laid = materials(boat), paintings = {};
  const paintingOf = (skin) => {
    if (skin.painting === 'none') return null;
    const own = made.paintings?.[skin.painting] ?? (skin.painting === 'plait' ? { ...made.plait, file: 'plait.rgb' } : null), file = own ? skin.painting : (laid[skin.paint] ?? laid.Stone).picture;
    if (!file) return null;
    return (paintings[file] ??= Object.assign(own ? painting({ ...own, rgb: readFileSync(join(folder, own.file)) }, { firstRowOnTop: false }) : painting(readPng(readFileSync(file)), { firstRowOnTop: true }), { name: `craftpainting${Object.keys(paintings).length}` }));
  };
  const up = lightToward(behind, [0, 1, 0]), low = lightToward(behind, [0, -1, 0]), sides = [[1, 0, 0], [-1, 0, 0], [0, 0, 1], [0, 0, -1]].map((w) => lightToward(behind, w)), side = up.map((_, i) => sides.reduce((s, v) => s + v[i], 0) / 4);
  const lit = c.lit ?? 0, solid = skins.map((s) => {
    const p = paintingOf(s), own = p ? under(s.colour, p.mean) : s.colour.map(linear), material = laid[s.paint] ?? laid.Stone, glow = /lampglass|pane|ember|fireglass/.test(s.look) ? (lamp ? 6 : 0.85 * lit) : s.look === 'kit.caprim' ? 0.3 * lit : 0;
    return { look: s.look, first: s.first, count: s.count, base: p?.name ?? 'craftwhite', globals: { _BaseColor: [...own, 1], _Smoothness: s.smoothness >= 0 ? s.smoothness : material.smoothness, _BenchLayer: s.layers ?? 1, _BenchThrough: through[s.look] ?? [0, 0, 0, 0.01], _BenchEmission: [...own.map((v, i) => v * glow * [1, 0.6, 0.22][i]), 0] } };
  });
  seq.texture('craftwhite', { dims: 2, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'repeat', filter: 'linear', data: new Float32Array([1, 1, 1, 1]) });
  for (const p of Object.values(paintings)) seq.texture(p.name, { dims: 2, width: p.width, height: p.height, depth: 1, mips: p.mips, channels: 4, wrap: 'repeat', filter: 'linear', data: p.data });
  const [rx, ry, rz] = forms[c.boat].reach, r = Math.max(rx, rz), at = pose.slice(9), seen = seenFromSun(g._MainLightPosition.slice(0, 3), [at[0] - r, at[1] - (c.boat === 'raft' ? 1.2 : 4), at[2] - r], [at[0] + r, at[1] + ry, at[2] + r], Shadow);
  const near = lamps.map((l) => ({ ...l, at: world(l.at) })).sort((a, b) => Math.hypot(...a.at.map((v, i) => v - eye[i])) - Math.hypot(...b.at.map((v, i) => v - eye[i]))).slice(0, 40), n = g._ZBufferParams[2];
  const fromLamp = lamp && seenFromLamp(lamp, Shadow), held = lamp ? /lampglass|bronze/ : /^$/;
  const steady = {
    ...g, _BaseMap_ST: [1, 1, 0, 0], _Surface: 0, _PatchOn: 0, _PatchCells: [1, 1, 1, 0], _KitGroundOn: 0, _KitWetOn: 0, _KitRooms: 0, _KitIndoorShades: [1, 1, 1, 0], _BenchSunWay: g._MainLightPosition, _BenchSunLight: [...sun.slice(0, 3), 1],
    _BenchSkyMean: side.map((v, i) => v + (up[i] + low[i] - 2 * v) / 6), _BenchSkyRise: up.map((v, i) => (v - low[i]) / 2), _BenchSkyBend: side.map((v, i) => (up[i] + low[i] - 2 * v) / 3), _BenchEmission: [0, 0, 0, 0],
    _BenchOcclusion: [1, 0.25, 0, 0], _BenchReach: [0.45, 0.55, 0, 0], _BenchHaze: [0, 0, 0, 0], _BenchCounts: [0, lit ? near.length : 0, 1, 0], _BenchSkyLit: [0, 0, 0, 0],
    _BenchLamps: near.flatMap((l) => [...l.at, l.reach]), _BenchLampColours: near.flatMap((l) => [...l.colour.map((v) => v * lit * l.much), 0]), _MainLightWorldToShadow: seen.map, _BenchForward: [...cam.forward, 0],
    ...(lamp && { _BenchLampToShadow: fromLamp.map, _BenchLampCone: [...lamp.at, lamp.reach], _BenchLampAim: [...lamp.aimed, Math.cos((lamp.wide * Math.PI) / 360)], _BenchLampWarm: [...lamp.warm.map((x) => x * lamp.bright), 1 / (Math.cos((lamp.whole * Math.PI) / 360) - Math.cos((lamp.wide * Math.PI) / 360))] }),
    _BenchFromClip: [...cam.right.map((v) => v * cam.tanRight), 0, ...cam.up.map((v) => -v * cam.tanUp), 0, ...eye.map((v) => v * n), n, ...cam.forward, 0],
  };
  const step = (vert, frag, reflect, { globals, images = {}, into, depth, wipe = [], draw }) => {
    seq.pass(`craft-${frag}`, { ...reflect, separate_images: [] }, { vert: `craft-${vert}.vert.spv`, globals, outputs: [into ?? '-'], images: {} });
    for (const image of reflect.separate_images ?? []) seq.lines.push(`image ${image.binding} ${images[image.name] ?? (image.type === 'texture3D' ? 'black3d' : 'craftwhite')}`);
    for (const s of reflect.separate_samplers ?? []) seq.lines.push(`sampler ${s.binding} ${samplers[s.name]}`);
    if (depth) seq.lines.push(`into ${depth}`);
    for (const [name, colour] of wipe) seq.lines.push(`wipe ${name} ${colour.join(' ')}`);
    if (draw) seq.lines.push(`draw craft ${draw.first} ${draw.count} 0`);
  };
  const hull = made.scene?.hull;
  if (hull) {
    seq.texture('crafthull', { dims: 2, width: hull.wide, height: hull.high, depth: 1, mips: 1, channels: 1, wrap: 'clamp', filter: 'linear', path: join(folder, 'halves.f32') });
    const row = (k) => [...pose.slice(3 * k, 3 * k + 3), -[0, 1, 2].reduce((s, i) => s + pose[3 * k + i] * pose[9 + i], 0) + (k === 1 ? water : 0)], rows = [row(0), row(1), row(2), [0, 0, 0, 1]];
    Object.assign(g, { _SeaKeptOutToLocal: [0, 1, 2, 3].flatMap((c2) => rows.map((r2) => r2[c2])), _SeaKeptOutSize: hull.size, _SeaKeptOutHalfMost: hull.most });
  }
  const unset = new Set(seq.unset);
  seq.lines.push(`depth craftshadow ${Shadow} ${Shadow}`, `depth craftdeep ${width} ${height}`);
  for (const s of solid) step('shadow', 'shadow', { ...reflects.shadow, separate_images: [], separate_samplers: [] }, { globals: { ...steady, unity_MatrixVP: seen.clip, _ShadowBias: [-1.5 * seen.texel, -1.2 * seen.texel, 0, 0] }, depth: 'craftshadow', draw: s });
  if (lamp) {
    seq.lines.push(`depth craftlamp ${Shadow} ${Shadow}`);
    for (const s of solid.filter((x) => !held.test(x.look))) step('shadow', 'shadow', { ...reflects.shadow, separate_images: [], separate_samplers: [] }, { globals: { ...steady, unity_MatrixVP: fromLamp.clip, _ShadowBias: [0, 0, 0, 0] }, depth: 'craftlamp', draw: s });
  }
  seq.target('craftfacing', width, height);
  for (const k of ['craftopen', 'craftsmooth']) seq.target(k, width, height, 1);
  solid.forEach((s, k) => step('facing', 'facing', reflects.facing, { globals: { ...steady, ...s.globals }, into: 'craftfacing', depth: 'craftdeep', wipe: k ? [] : [['craftfacing', [0, 0, 0, 0]], ['craftdeep', [0, 0, 0, 0]]], draw: s }));
  step('whole', 'open', reflects.open, { globals: steady, into: 'craftopen', images: { _BenchFacings: 'craftfacing' } });
  step('whole', 'smooth', reflects.smooth, { globals: steady, into: 'craftsmooth', images: { _BenchFacings: 'craftfacing', _BenchOpen: 'craftopen' } });
  seq.unset = unset;
  const triangles = skins.reduce((k, s) => k + s.count / 3, 0);
  return { triangles, images: hull ? { _SeaKeptOutHalf: 'crafthull' } : {}, draw: (into, depth) => solid.forEach((s) => step('kit', lamp ? 'kitlamp' : 'kit', lamp ? reflects.kitlamp : reflects.kit, { globals: { ...steady, ...s.globals }, into, depth, draw: s, images: { _BenchLampShadow: 'craftlamp', _BaseMap: s.base, _MainLightShadowmapTexture: 'craftshadow', _ScreenSpaceOcclusionTexture: 'craftsmooth' } })) };
}
