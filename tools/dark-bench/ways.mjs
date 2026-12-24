// The two ways to the city in the cave as the game would draw them (-hollow-ways), without Unity: from their kept file, the cubes the game shows from an eye (core/Islands `hollow-ways-pictured`), their rock by CaveRock.shader, their water by BlackWater.shader, what lies in them by Kit.shader, a torch in the hand or the raft's lamp as the game gives it, and where a way looks out into it the city from its own file; the picture by the game's tone curve with the eye opened as far as it opens. The hand's shadow is not drawn: the bench has no lights of URP's own. Usage: node tools/dark-bench/ways.mjs <hollow-ways.town> <folder> [--city hollow.town] [--only 02,08] [--size 1600x900]
import { mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Sequence, run, tools } from '../sky-bench/bench.mjs';
import { linearToRgb, png, toneNumbers } from '../sky-bench/lib.mjs';
import { basis, materials, painting, seenFrom } from '../kit-bench/lib.mjs';
import { step } from './bench.mjs';
import { bloomed, cityPasses, compiled, dark, floats, toned } from './hollow.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), boat = join(root, 'unity/Assets/Boat'), scripts = join(boat, 'Scripts'), build = join(here, 'build'), out = join(build, 'spv-hollow');
const Diagonal = Math.SQRT1_2, Eye = 1.6, Torch = { colour: [1, 0.56, 0.22], strong: 1.6 * 0.82, reach: 22 * Math.sqrt(0.45) };
const passes = [...cityPasses.filter(([n]) => n !== 'beam'), ['cave', 'City/Game/Shaders/CaveRock.shader', [], dark], ['mirrored', 'City/Game/Shaders/CaveRock.shader', ['_CAVE_MIRRORED'], dark], ['water', 'City/Game/Shaders/BlackWater.shader', [], dark]];
export const toHall = ([x, y, z]) => [-108 + (x - 309.5 - (z - 50)) * Diagonal, y, -58 + (x - 309.5 + (z - 50)) * Diagonal];
const levels = [[-150, 4], [-60, 3.95], [20, 3.6], [60, 3.56], [130, 3.25], [161, 3.1], [168, 3], [176, 2.65], [184, 2.25], [192, 1.85], [208, 1.05], [223, 0.5], [262, 0.42], [299, 0.18], [334, 0.02], [500, 0.02]];
const level = (x) => { const k = levels.findIndex(([at]) => at > x), [a, b] = [levels[k - 1], levels[k]]; return a[1] + ((b[1] - a[1]) * (x - a[0])) / (b[0] - a[0]); };

export function posed(v) {
  const turn = (d) => (d * Math.PI) / 180, yaw = turn(v.yaw), pitch = turn(v.pitch), way = [Math.sin(yaw) * Math.cos(pitch), Math.sin(pitch), Math.cos(yaw) * Math.cos(pitch)];
  let eye = v.eye, lamp = null;
  if (v.raft) {
    const [x, z, d] = v.raft, s = Math.sin(turn(d)), c = Math.cos(turn(d)), y = level(x) + 0.32, out_ = (a, up, b) => [x + c * a + s * b, y + up, z - s * a + c * b];
    eye = out_(v.on[0], (v.high ?? 1.72) - 0.12 - 0.28, v.on[1]);
    lamp = out_(0.95, 0.36, 1.75);
  }
  if (v.torch === 'hand') lamp = [eye[0] + 0.3 * Math.cos(yaw) + 0.42 * Math.sin(yaw), eye[1] - 0.02, eye[2] - 0.3 * Math.sin(yaw) + 0.42 * Math.cos(yaw)];
  if (!v.torch) lamp = null;
  const e = toHall(eye), a = toHall(eye.map((q, i) => q + way[i] * 10));
  return { ...v, eye: e, at: a, lamp: lamp && toHall(lamp) };
}

export function drawWays(file, folder, views, [width, height], cityFile) {
  const t = tools(), reflects = compiled(t, passes), work = join(build, `ways-${process.pid}`), seq = new Sequence(work, out), said = join(work, 'eyes.txt'), laid = materials(boat);
  seq.known = new Set();
  try {
    const lines = views.map((v) => [v.name, ...v.eye, ...v.at, v.fov ?? 66, v.hour ?? 9].join(' '));
    writeFileSync(said, lines.join('\n'));
    const islands = join(root, 'core/Islands/bin/Release/net8.0/islands.dll');
    console.log(run(t.dotnet, [islands, 'hollow-ways-pictured', resolve(file), work, said], t.env).trim());
    const h = JSON.parse(readFileSync(join(work, 'ways.json'), 'utf8')), W = width * 2, H = height * 2, tone = toneNumbers(readFileSync(join(scripts, 'Sky/ToneCurve.cs'), 'utf8'));
    const beyond = cityFile ? views.filter((v) => /glow|pillar|ledge/.test(v.name)) : [], cityWork = join(work, 'city');
    let city = null;
    if (beyond.length) {
      mkdirSync(cityWork, { recursive: true });
      writeFileSync(join(cityWork, 'eyes.txt'), lines.filter((_, i) => beyond.includes(views[i])).join('\n'));
      console.log(run(t.dotnet, [islands, 'hollow-pictured', resolve(cityFile), cityWork, join(cityWork, 'eyes.txt'), '--opened'], t.env).trim());
      city = JSON.parse(readFileSync(join(cityWork, 'hollow.json'), 'utf8'));
    }
    const one = (name, v, dims = 2) => seq.texture(name, { dims, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(v) });
    one('white', [1, 1, 1, 1]);
    one('black3d', [0, 0, 0, 0], 3);
    const flat = (name, from) => { const data = floats(from); seq.texture(name, { dims: 2, width: data.length / 4, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'nearest', data }); };
    flat('palette', join(work, 'palette.f32'));
    flat('beds', join(work, 'beds.f32'));
    for (const name of ['Hollows', 'Broken', 'Grit']) {
      const b = readFileSync(join(work, `${name}.rgba`)), sizes = [], size = Math.sqrt(b.length / 4);
      let now = Float32Array.from(b, (x) => x / 255);
      for (let n = size; n >= 1; n /= 2) {
        sizes.push(now);
        if (n === 1) break;
        const half = n / 2, next = new Float32Array(half * half * 4);
        for (let y = 0; y < half; y++) for (let x = 0; x < half; x++) for (let c = 0; c < 4; c++) next[(y * half + x) * 4 + c] = (now[(y * 2 * n + x * 2) * 4 + c] + now[(y * 2 * n + x * 2 + 1) * 4 + c] + now[((y * 2 + 1) * n + x * 2) * 4 + c] + now[((y * 2 + 1) * n + x * 2 + 1) * 4 + c]) / 4;
        now = next;
      }
      const data = new Float32Array(sizes.reduce((s, m) => s + m.length, 0));
      sizes.reduce((at, m) => (data.set(m, at), at + m.length), 0);
      seq.texture(name, { dims: 2, width: size, height: size, depth: 1, mips: sizes.length, channels: 4, wrap: 'repeat', filter: 'linear', data });
    }
    const boxed = (name, box, from) => { for (const part of ['light', 'way', 'thrown']) seq.texture(`${name}${part}`, { dims: 3, width: box.cells[0], height: box.cells[1], depth: box.cells[2], mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: floats(join(from, `box-${part}.bin`)) }); };
    boxed('box', h.box, work);
    if (city) boxed('citybox', city.box, cityWork);
    if (city) flat('citypalette', join(cityWork, 'palette.f32'));
    const painted = new Map(), paints = (draws, from) => {
      for (const d of draws) {
        if (d.paint.includes('|') || d.paint === 'folk' || painted.has(d.paint)) continue;
        const b = readFileSync(join(from, `${d.paint}.rgb`)), p = painting({ width: b.readInt32LE(0), height: b.readInt32LE(4), rgb: b.subarray(8) }, { firstRowOnTop: false });
        painted.set(d.paint, `paint${painted.size}`);
        seq.texture(painted.get(d.paint), { dims: 2, width: p.width, height: p.height, depth: 1, mips: p.mips, channels: 4, wrap: 'repeat', filter: 'linear', data: p.data });
      }
    };
    paints(h.views.flatMap((v) => v.things), work);
    if (city) paints(city.views.flatMap((v) => v.town), cityWork);
    writeFileSync(join(work, 'lake.bin'), Buffer.from(new Float32Array([-164, 0, -190, -164, 0, 62, 172, 0, 62, 172, 0, -190]).buffer));
    writeFileSync(join(work, 'lake-tris.bin'), Buffer.from(new Uint32Array([0, 1, 2, 0, 2, 3]).buffer));
    seq.lines.push('mesh lake lake.bin lake-tris.bin 3', `depth deep ${W} ${H}`);
    h.views.forEach((v, n) => {
      const view = views[n], seen = seenFrom({ eye: v.eye, at: v.at, fov: v.fov, width: W, height: H, near: 0.05 }), { forward, right, up } = basis(v.eye, v.at), lit = `${v.name}lit`, sunny = [0.35, 0.8, 0.45], c = city?.views.find((q) => q.name === v.name);
      const lamps = view.lamp ? 1 : 0, first = (a) => [...a, ...Array(28).fill(0)];
      const boxOf = (b) => { const over = (k) => 1 / b.size[k]; return { _DarkToBox: [over(0), 0, 0, 0, 0, over(1), 0, 0, 0, 0, over(2), 0, ...b.low.map((q, k) => -q * over(k)), 1], _DarkCell: [...b.size.map((q, k) => (0.8 * q) / b.cells[k]), 1] }; };
      const g = {
        unity_MatrixVP: seen.clip, unity_MatrixV: [0, 1, 2].flatMap((k) => [right[k], up[k], -forward[k], 0]).concat([0, 0, 0, 1]), _WorldSpaceCameraPos: v.eye, _ScreenParams: [W, H, 1 + 1 / W, 1 + 1 / H],
        _BenchSunWay: [...sunny, 0], _BenchSunLight: [3.4, 3.05, 2.5, 1], _BenchHarmonics: [0.55, 0.75, 1, 0, ...Array(32).fill(0)], _BenchSkyMean: [0.55, 0.75, 1, 0], _BenchShadowTo: [0, 0, 0, 0], _Air: [1 / 5000, 0, 0, 0], _FarHaze: Array(1024).fill(0.6), unity_FogColor: [0.6, 0.7, 0.8, 1], _WorldShape: [0, 0, 1, 0],
        _SeaLevel: -60, _SeaUnder: 0, _EffectTime: 3, _CaveMiddle: [0, 0, 0, 0], _CaveClock: 7.3, _DarkGroups: Array(128).fill(1), _DarkEye: [v.sky, 0, 0, 0], _DarkHaze: [0, 0, 0, 0], _DarkMoments: [0, 0, 0, 0], _DarkMouth: [0, 0, 0, 0], _DarkToSun: [0, 1, 0, 0], ...boxOf(h.box),
        _HandLamps: lamps, _HandLampAt: first(view.lamp ? [...view.lamp, Torch.reach] : [0, 0, 0, 0]), _HandLampOf: first(view.lamp ? [...Torch.colour.map((q) => q * Torch.strong), 0] : [0, 0, 0, 0]),
        _BaseMap_ST: [1, 1, 0, 0], _BaseColor: [1, 1, 1, 1], _CanopyBurns: [1, 0, 0, 0], _MainLightWorldToShadow: Array(80).fill(0), _BenchOcclusion: [0, 0.25, 0, 0], _BenchLayer: 1, _DetailNormalMapScale: 1, _BenchHaze: [0, 0, 0, 0],
      };
      const images = { _DarkLight: 'boxlight', _DarkWay: 'boxway', _DarkThrown: 'boxthrown', _CaveHollows: 'Hollows', _CaveBroken: 'Broken', _CaveGrit: 'Grit', _CaveBeds: 'beds' };
      seq.lines.push(`mesh rock${v.name} ${v.name}-rock.bin ${v.name}-rock-tris.bin 3,4,4,4,4,4,4,4`, `mesh mirrored${v.name} ${v.name}-mirrored.bin ${v.name}-mirrored-tris.bin 3,4,4,4,4,4,4,4`, `mesh water${v.name} ${v.name}-water.bin ${v.name}-water-tris.bin 3,4,4`, `mesh things${v.name} ${v.name}-things.bin ${v.name}-things-tris.bin 3,3,2,4,4,4,4`);
      seq.target(lit, W, H);
      const all = (draws) => draws.reduce((s, d) => s + d.count, 0);
      const kits = (draws, mesh, palette, given, pics) => { for (const d of draws) if (d.count) step(seq, reflects, 'kit', { globals: { ...given, _Smoothness: laid[d.smooth].smoothness, _KitGlow: [d.glows, 0, 0, 0] }, images: { ...pics, _BaseMap: d.paint === 'folk' ? `folk${v.name}` : d.paint.includes('|') ? palette : painted.get(d.paint) }, outputs: [lit], depth: 'deep', draw: { mesh, first: d.first, count: d.count, cull: true } }); };
      step(seq, reflects, 'cave', { globals: g, images, outputs: [lit], depth: 'deep', wipe: [[lit, [0.55, 0.75, 1, 1]], ['deep', [0, 0, 0, 0]]], draw: { mesh: `rock${v.name}`, count: all(v.rock) } });
      if (all(v.mirrored)) step(seq, reflects, 'mirrored', { globals: { ...g, _CaveMirror: v.level }, images, outputs: [lit], depth: 'deep', draw: { mesh: `mirrored${v.name}`, count: all(v.mirrored) } });
      if (all(v.things)) kits(v.things, `things${v.name}`, 'palette', g, images);
      if (c) {
        flat(`folk${v.name}`, join(cityWork, `${v.name}-folk.f32`));
        seq.lines.push(`mesh crock${v.name} city/${v.name}-rock.bin city/${v.name}-rock-tris.bin 3,4,4,4,4,4,4`, `mesh ctown${v.name} city/${v.name}-town.bin city/${v.name}-town-tris.bin 3,3,2,4,4,4,4`);
        const cg = { ...g, ...boxOf(city.box), _RockOld: city.rock.old, _RockDark: city.rock.dark, _RockFresh: city.rock.fresh, _RockSoft: city.rock.soft, _RockTurf: city.rock.turf, _RockBand: [0, 1, 0, 0], _RockPlace: [0, 0, 0, 0], _DarkGroups: Array(128).fill(c.burn) }, ci = { ...images, _DarkLight: 'cityboxlight', _DarkWay: 'cityboxway', _DarkThrown: 'cityboxthrown' };
        step(seq, reflects, 'rock', { globals: cg, images: ci, outputs: [lit], depth: 'deep', draw: { mesh: `crock${v.name}`, count: all(c.rock) } });
        kits(c.town, `ctown${v.name}`, 'citypalette', cg, ci);
        if (c.lake) step(seq, reflects, 'lake', { globals: cg, images: ci, outputs: [lit], depth: 'deep', over: true, draw: { mesh: 'lake', count: 6 } });
      }
      if (all(v.water)) step(seq, reflects, 'water', { globals: g, images, outputs: [lit], depth: 'deep', over: true, draw: { mesh: `water${v.name}`, count: all(v.water) } });
      seq.lines.push(`save ${lit} ${v.name}-lit.f32`);
    });
    seq.run(t);
    mkdirSync(folder, { recursive: true });
    h.views.forEach((v, n) => {
      const lamp = views[n].lamp, far2 = lamp ? lamp.reduce((s, q, k) => s + (q - v.eye[k]) ** 2, 0) : 0, edge = lamp ? Math.max(0, 1 - (far2 / Torch.reach ** 2) ** 2) ** 2 / (far2 + 0.0144) : 0;
      const lit = v.lamps + (v.share * edge * Torch.strong * (Torch.colour[0] + Torch.colour[1] + Torch.colour[2])) / 3, opens = Math.min(h.most, Math.max(1, Math.sqrt(1 / Math.max(Math.min(1, v.sky) + lit, 1e-3))));
      const small = toned(seq.read(`${v.name}-lit.f32`), null, width, height, opens, tone);
      writeFileSync(join(folder, `${v.name}.png`), png(width, height, linearToRgb(small, width, height)));
      console.log(`${v.name}: the eye opens ${opens.toFixed(1)}`);
    });
    if (seq.unset.size) console.log(`dark-bench: left at nought: ${[...seq.unset].join(', ')}`);
  } finally {
    rmSync(work, { recursive: true, force: true });
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), value = (name, usual) => { const i = args.indexOf(`--${name}`); return i < 0 ? usual : args.splice(i, 2)[1]; };
  const only = value('only')?.split(','), size = value('size', '960x540').split('x').map(Number), city = value('city'), views = JSON.parse(readFileSync(value('views', join(here, 'ways-views.json')), 'utf8')).views, [file, folder] = args;
  if (!file || !folder) {
    console.error('usage: node tools/dark-bench/ways.mjs <hollow-ways.town> <folder> [--city hollow.town] [--only 02,08] [--size 1600x900]');
    process.exit(2);
  }
  drawWays(file, folder, views.filter((v) => !only || only.some((o) => v.name.startsWith(o))).map(posed), size, city);
}
