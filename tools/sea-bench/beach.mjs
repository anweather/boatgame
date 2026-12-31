// A beach of the game's own islands in the sea bench's picture (--beach home|coral|black|valley|cay): the land made by Inputs/BeachLand.cs and kept by what made it, the eye stood by the beach's own frame (metres along it, inland of the still water's line, over the ground or the sea), Land.shader compiled as it stands for the ground, its rocks and the soft sand, Footprint.shader for the prints, WetSand.compute for how long ago the sea left each place, and two shadow maps of all that stands there.
import { existsSync, linkSync, mkdirSync, readFileSync, renameSync, rmSync, writeFileSync } from 'node:fs';
import { createHash } from 'node:crypto';
import { dirname, join } from 'node:path';
import { passProgram } from '../sky-bench/lib.mjs';
import { seenFromSun } from '../kit-bench/lib.mjs';

export const beaches = ['home', 'village', 'coral', 'black', 'valley', 'mouth', 'cay'];
const ShadowSide = 2048, NearSpan = 22, FarSpan = 170, WetSide = 512, WetTexel = 0.3, WetLongest = 1000;
const Dries = 75, ShineLasts = 5, DryBy = Dries * 1.35, CellTexels = 4, WetCells = WetSide / CellTexels;

export function beachMade(run, t, dll, build, place, seed, stood = {}) {
  const more = place === 'cay' ? [stood.stage ?? 'woken', String(Math.round(stood.along + 4 * Math.sin((stood.face * Math.PI) / 180))), String(Math.round(stood.inland + 4 * Math.cos((stood.face * Math.PI) / 180)))] : [];
  if (!beaches.includes(place)) throw new Error(`no beach ${place}: one of ${beaches.join(', ')}`);
  const key = createHash('sha1').update(readFileSync(dll)).update(readFileSync(dll.replace(/seainputs\.dll$/, 'Boat.World.dll'))).digest('hex').slice(0, 12);
  const folder = join(build, 'beach', [place, seed, key, ...more, ...(stood.reefInLife ? ['reef'] : [])].join('-'));
  if (!existsSync(join(folder, 'beach.json'))) {
    const making = `${folder}-${process.pid}`;
    run(t.dotnet, [dll, 'beach', making, place, String(seed), ...more], { ...t.env, BENCH_REEF_IN_LIFE: stood.reefInLife ? '1' : '' });
    if (existsSync(folder)) rmSync(making, { recursive: true });
    else renameSync(making, folder);
  }
  return { folder, ...JSON.parse(readFileSync(join(folder, 'beach.json'), 'utf8')) };
}

export const benchStands = {
  'wreck-beach': { stood: () => ({ along: 0, inland: 22, up: 1.6, face: 0 }), pitch: 2 },
  surf: { stood: (beach) => ({ along: beach.dock[0] - 6, inland: beach.dock[1], up: 1.2, face: 90 }), pitch: -4 },
};

function cellsOf(file) {
  const bytes = readFileSync(file), since = new Float32Array(new Uint8Array(bytes).buffer), cells = new Float32Array(WetCells * WetCells);
  since.forEach((s, i) => {
    if (s >= 0 && s < DryBy) cells[Math.floor(Math.floor(i / WetSide) / CellTexels) * WetCells + Math.floor((i % WetSide) / CellTexels)] = 1;
  });
  return cells.map((_, i) => Math.max(...[-1, 0, 1].flatMap((j) => [-1, 0, 1].map((k) => cells[(Math.floor(i / WetCells) + j) * WetCells + (i % WetCells) + k] ?? 0))));
}

export function standing(beach, { along, inland, up, face }) {
  if (beach.place === 'cay') {
    const heights = new Float32Array(new Uint8Array(readFileSync(join(beach.folder, 'own-heights.bin'))).buffer), side = 340, [ax, az] = beach.inland;
    const i = Math.min(Math.max(Math.round(along * 2) + side / 2, 0), side - 1), j = Math.min(Math.max(Math.round(inland * 2) + side / 2, 0), side - 1);
    return { x: beach.shore[0] + ax * inland + az * along, z: beach.shore[1] + az * inland - ax * along, eye: Math.max(heights[j * side + i], 0) + up, yaw: (Math.atan2(ax, az) * 180) / Math.PI + face };
  }
  const [ix, iz] = beach.inland, place = [beach.shore[0] + ix * inland + iz * along, beach.shore[1] + iz * inland - ix * along];
  const at = Math.min(Math.max(inland / 1, -30), 40) + 30, k = Math.min(Math.floor(at), beach.profile.length - 2);
  const ground = beach.profile[k] + (beach.profile[k + 1] - beach.profile[k]) * (at - k);
  return { x: place[0], z: place[1], eye: Math.max(ground, 0) + up, yaw: (Math.atan2(ix, iz) * 180) / Math.PI + face };
}

export function compileBeach({ dxc, reflect, out, here, scripts, seaShaders, reflects }) {
  const land = join(scripts, 'Land/Shaders'), hands = readFileSync(join(here, 'beach.hlsl'), 'utf8');
  const made = (name, text, vertex, fragment, defines, folder) => {
    const file = join(out, `${name}-pass.hlsl`), given = ['-D', 'char=charColour', ...defines.flatMap((d) => ['-D', d]), '-I', folder];
    writeFileSync(file, text);
    dxc(file, 'vs', vertex, `${name}.vert.spv`, given);
    dxc(file, 'ps', fragment, `${name}.frag.spv`, given);
    reflects[name] = reflect(`${name}.frag.spv`);
  };
  const ground = passProgram(readFileSync(join(land, 'Land.shader'), 'utf8'), 0), prints = passProgram(readFileSync(join(land, 'Footprint.shader'), 'utf8'), 0);
  made('ground', `${ground.text}\n#define BENCH_LAND\n${hands}`, 'BenchVert', ground.fragment, ['BENCH_SHADOWS', '_SAND_PATCH', 'AIR_LOOKS'], land);
  made('soft', `${ground.text}\n#define BENCH_LAND\n${hands}`, 'BenchVert', ground.fragment, ['BENCH_SHADOWS', '_SAND_PATCH', '_SAND_OVERLAY', 'AIR_LOOKS'], land);
  for (const [name, more] of [['groundRuns', []], ['softRuns', ['_SAND_OVERLAY']]]) made(name, `${ground.text}\n#define BENCH_LAND\n${hands}`, 'BenchVert', ground.fragment, ['BENCH_SHADOWS', '_SAND_PATCH', ...more, 'AIR_LOOKS', 'SAND_RUNS'], land);
  made('prints', `float4 _MainLightPosition;\n${prints.text}\n#define BENCH_PRINTS\n${hands}`, 'BenchVert', 'BenchFrag', [], land);
  const under = readFileSync(join(here, 'under.hlsl'), 'utf8');
  for (const [name, file, define] of [['ball', join(seaShaders, 'Underwater.shader'), 'BENCH_BALL'], ['line', join(seaShaders, 'Waterline.shader'), 'BENCH_LINE'], ['reef', join(scripts, 'Life/Shaders/Reef.shader'), 'BENCH_REEF']]) {
    const pass = passProgram(readFileSync(file, 'utf8'), name === 'line' ? 1 : 0);
    made(`${name}`.replace('line', 'waterline'), `${pass.text}\n#define ${define}\n${under}`, 'BenchVert', pass.fragment, name === 'reef' ? ['AIR_LOOKS'] : [], dirname(file));
  }
  const river = passProgram(readFileSync(join(land, 'RiverWater.shader'), 'utf8'), 0);
  made('river', river.text, river.vertex, river.fragment, ['BENCH_SHADOWS', '_MAIN_LIGHT_SHADOWS'], land);
  const own = join(here, 'beach.hlsl');
  dxc(own, 'vs', 'BenchVert', 'grown.vert.spv', ['-D', 'BENCH_SHADOWS']);
  dxc(own, 'ps', 'BenchFrag', 'grown.frag.spv', ['-D', 'BENCH_SHADOWS']);
  dxc(own, 'vs', 'SmokeVert', 'smoke.vert.spv', ['-D', 'BENCH_SMOKE']);
  dxc(own, 'ps', 'SmokeFrag', 'smoke.frag.spv', ['-D', 'BENCH_SMOKE']);
  reflects.smoke = reflect('smoke.frag.spv');
  dxc(own, 'vs', 'CastVert', 'cast.vert.spv', []);
  dxc(own, 'ps', 'CastFrag', 'cast.frag.spv', []);
  dxc(join(seaShaders, 'WetSand.compute'), 'cs', 'Step', 'wet.comp.spv', ['-fspv-use-unknown-image-format']);
  dxc(join(seaShaders, 'WetSand.compute'), 'cs', 'Round', 'round.comp.spv', ['-fspv-use-unknown-image-format']);
  for (const name of ['grown.frag', 'wet.comp', 'round.comp']) reflects[name.split('.')[0]] = reflect(`${name}.spv`);
  reflects.cast = reflect('cast.vert.spv');
}

export function beachIn(seq, beach, { sun, eye, forward, afloat, look, under }) {
  for (const [name, tex] of Object.entries(beach.textures)) {
    seq.texture(name, { ...tex, path: join(beach.folder, tex.file) });
    seq.known.add(name);
  }
  seq.texture('white', { dims: 2, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array([1, 1, 1, 1]) });
  const count = (name) => (name === 'weed' && look ? 0 : beach.globals[`_Bench_${name}`][0]), centre = beach.globals._BenchCentre;
  for (const name of ['ground', 'grown', 'weed', 'raft', 'soft', 'prints', 'reef', 'river']) {
    for (const part of ['vertices', 'triangles']) {
      rmSync(join(seq.folder, `${name}-${part}.bin`), { force: true });
      linkSync(join(beach.folder, `${name}-${part}.bin`), join(seq.folder, `${name}-${part}.bin`));
    }
    if (count(name)) seq.lines.push(`mesh ${name} ${name}-vertices.bin ${name}-triangles.bin${name === 'river' ? ' 3,4,4,4' : ''}`);
  }
  const middle = (span, ahead) => [eye[0] + forward[0] * ahead, Math.min(eye[1], 6), eye[2] + forward[2] * ahead].map((x) => [x - span, x + span]);
  const map = (span, ahead) => {
    const m = middle(span, ahead);
    return seenFromSun(sun, m.map((x) => x[0]), m.map((x) => x[1]), ShadowSide);
  };
  const near = map(NearSpan, NearSpan * 0.6), far = map(FarSpan, FarSpan * 0.6);
  const moved = [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, centre[0], 0, centre[2], 1], still = [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1];
  const low = Math.min(8, Math.max(1, Math.hypot(sun[0], sun[2]) / Math.max(sun[1], 1e-3))), bias = (seen) => (seen.texel * 1.6 * low) / (seen.texel * ShadowSide);
  const globals = {
    ...beach.globals, _BenchShadowNearMap: near.map, _BenchShadowFarMap: far.map, _BenchShadowTexels: [bias(near), bias(far), 1 / ShadowSide, 0],
    _WetSandLook: [Dries, ShineLasts, WetLongest, 0],
  };
  const shadows = { _BenchShadowNear: 'castNear', _BenchShadowFar: 'castFar' };
  return {
    globals,
    shadows,
    cast(reflects) {
      for (const [name, seen] of [['castNear', near], ['castFar', far]]) {
        seq.lines.push(`depth ${name} ${ShadowSide} ${ShadowSide}`);
        for (const [mesh, at] of [['ground', centre], ['grown', [0, 0, 0, 0]], ['weed', [0, 0, 0, 0]], ['raft', [0, afloat, 0, 0]]].filter(([m]) => count(m)))
          seq.step('cast.vert.spv', 'cast', reflects.cast, { globals: { _BenchCastClip: seen.clip, _BenchCastMoved: at }, outputs: ['-'], depth: name, draw: { mesh, count: count(mesh) } });
      }
    },
    wash(reflects, g, washed, keptFile) {
      const corner = [0, 2].map((k) => (Math.floor(eye[k] / WetTexel) - WetSide / 2) * WetTexel);
      globals._WetSandRect = [corner[0], corner[1], 1 / (WetSide * WetTexel), 1];
      const key = createHash('sha1').update(JSON.stringify([corner, beach.folder, washed.moments.at(0), washed.moments.at(-1), g._SeaWaveSetA, g._SeaHs, g._SeaStormsRect])).update(readFileSync(join(seq.compiled, 'wet.comp.spv'))).digest('hex').slice(0, 16);
      const kept = keptFile(key);
      if (existsSync(kept)) {
        seq.texture('wetKeptCells', { dims: 2, width: WetCells, height: WetCells, depth: 1, mips: 1, channels: 1, wrap: 'clamp', filter: 'linear', data: cellsOf(kept) });
        seq.texture('wetKept', { dims: 2, width: WetSide, height: WetSide, depth: 1, mips: 1, channels: 1, wrap: 'clamp', filter: 'linear', path: kept });
        return { name: 'wetKept', cells: 'wetKeptCells' };
      }
      for (const n of ['A', 'B']) seq.lines.push(`storage wet${n} ${WetSide} ${WetSide} 1 1 1 clamp linear`);
      for (const n of ['wetCells', 'wetRound']) seq.lines.push(`storage ${n} ${WetCells} ${WetCells} 1 1 1 clamp nearest`);
      let [now, next] = ['wetA', 'wetB'];
      washed.moments.forEach((moment, n) => {
        seq.compute('wet', reflects.wet, {
          globals: { ...g, ...beach.globals, ...moment, _Window: [corner[0], corner[1], WetTexel, WetSide], _Moved: [n ? 0 : WetSide, n ? 0 : WetSide, washed.step, WetLongest], _DryBy: DryBy },
          images: { _Prev: now, _Next: next, _NextCells: 'wetCells' }, groups: [WetSide / 8, WetSide / 8, 1],
        });
        [now, next] = [next, now];
      });
      seq.compute('round', reflects.round, { globals: {}, images: { _Cells: 'wetCells', _NextCells: 'wetRound' }, groups: [WetCells / 8, WetCells / 8, 1] });
      return { name: now, cells: 'wetRound', kept };
    },
    draw(reflects, g, into, deep, images, runs) {
      const [land, soft] = runs ? ['groundRuns', 'softRuns'] : ['ground', 'soft'];
      const all = { ...shadows, ...images, ...Object.fromEntries(['_PathNear', '_PathKinds', '_TroddenMap', '_VillageGround'].map((n) => [n, beach.textures[n] ? n : n === '_PathNear' ? 'white' : 'black'])) };
      seq.step(`${land}.vert.spv`, land, reflects[land], { globals: { ...g, unity_ObjectToWorld: moved }, outputs: [into], depth: deep, draw: { mesh: 'ground', count: count('ground') }, images: all });
      seq.step(`${soft}.vert.spv`, soft, reflects[soft], { globals: { ...g, unity_ObjectToWorld: still }, outputs: [into], depth: deep, draw: { mesh: 'soft', count: count('soft') }, images: all });
      for (const mesh of ['grown', 'weed']) if (count(mesh)) seq.step('grown.vert.spv', 'grown', reflects.grown, { globals: g, outputs: [into], depth: deep, draw: { mesh, count: count(mesh) }, images: all });
      if (count('reef')) seq.step('reef.vert.spv', 'reef', reflects.reef, { globals: { ...g, unity_ObjectToWorld: still }, outputs: [into], depth: deep, draw: { mesh: 'reef', count: count('reef') }, images: all });
      seq.step('grown.vert.spv', 'grown', reflects.grown, { globals: { ...g, _BenchGrownMoved: [0, afloat, 0, 0] }, outputs: [into], depth: deep, draw: { mesh: 'raft', count: count('raft') }, images: all });
    },
    smoke(reflects, g, into, deep, under) {
      if (beach.place === 'cay') seq.step('smoke.vert.spv', 'smoke', reflects.smoke, { globals: g, outputs: [into], depth: deep, draw: { mesh: 'soft', count: 6 }, images: { _BenchUnder: under } });
    },
    river(reflects, g, into, deep, images, cam) {
      if (!count('river')) return;
      const view = [0, 1, 2].flatMap((c) => [cam.right[c], cam.up[c], -cam.forward[c], 0]).concat([0, 0, 0, 1]);
      seq.step('river.vert.spv', 'river', reflects.river, { globals: { ...g, unity_ObjectToWorld: moved, unity_MatrixV: view, _RiverClock: 30, _GlintLess: 0, _SunDirection: [...sun, 0] }, outputs: [into], depth: deep, draw: { mesh: 'river', count: count('river') }, images: { ...shadows, ...images }, mix: true });
    },
    prints(reflects, g, into, deep, under) {
      if (count('prints')) seq.step('prints.vert.spv', 'prints', reflects.prints, { globals: { ...g, unity_ObjectToWorld: still, _PrintNow: 1, _PrintLife: 300, _PrintFades: 60, _PrintWashes: 1.2 }, outputs: [into], depth: deep, draw: { mesh: 'prints', count: count('prints') }, images: { _BenchUnder: under } });
    },
  };
}

export function keptIn(folder, name) {
  mkdirSync(folder, { recursive: true });
  return join(folder, name);
}
