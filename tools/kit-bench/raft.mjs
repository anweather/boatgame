// The raft pictured on her sea without Unity (#1656): one JSON file of views, each her steps, the sea, the light, who is aboard and the eye; her mesh from the game's plain code (Meshes/RaftScene.cs), drawn by the kit's shader as bench.mjs draws a building, with a stand-in sea (sea.hlsl) that mirrors her and shows what is under it. Usage: tools/kit-bench/README.md.
import { mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { run, tools } from '../sky-bench/bench.mjs';
import { linearToRgb, png, toneNumbers } from '../sky-bench/lib.mjs';
import { Pictures, boat, build, compiled, lightOf, meshesBuilt, shadedByLamps, shadesOf, through } from './bench.mjs';
import { box, linear, materials, painting, readPng, seenFrom, seenFromSun, skyLight, toSun, under } from './lib.mjs';

const ShadowSize = 4096;

export const lights = {
  noon: { sun: [58, 205], strength: 1.75, colour: [1, 0.95, 0.86], high: [0.2, 0.42, 0.74], low: [0.68, 0.8, 0.88], glow: [0.5, 0.45, 0.35], sky: [0.5, 0.62, 0.78], side: [0.52, 0.58, 0.62], ground: [0.16, 0.24, 0.28], deep: [0.012, 0.085, 0.115], clouds: [0.42, 0.55, 3, 8], haze: [2600, 200] },
  low: { sun: [11, 250], strength: 1.9, colour: [1, 0.7, 0.43], high: [0.27, 0.38, 0.62], low: [0.95, 0.72, 0.53], glow: [0.95, 0.5, 0.24], sky: [0.4, 0.46, 0.62], side: [0.55, 0.47, 0.44], ground: [0.13, 0.17, 0.2], deep: [0.012, 0.055, 0.075], clouds: [0.45, 0.5, 9, 2], haze: [1900, 150] },
  rain: { sun: [48, 200], strength: 0.22, colour: [0.85, 0.9, 1], high: [0.36, 0.4, 0.44], low: [0.55, 0.59, 0.61], glow: [0, 0, 0], sky: [0.6, 0.64, 0.68], side: [0.52, 0.56, 0.59], ground: [0.16, 0.2, 0.22], deep: [0.018, 0.05, 0.058], clouds: [0.75, 0.4, 5, 1], haze: [70, 6] },
  storm: { sun: [30, 220], strength: 0.32, colour: [0.9, 0.93, 0.95], high: [0.27, 0.32, 0.37], low: [0.52, 0.57, 0.58], glow: [0.12, 0.12, 0.1], sky: [0.54, 0.59, 0.64], side: [0.47, 0.52, 0.55], ground: [0.12, 0.17, 0.19], deep: [0.02, 0.075, 0.08], clouds: [0.75, 0.45, 2, 6], haze: [260, 20] },
  dusk: { sun: [3.5, 262], strength: 0.75, colour: [1, 0.55, 0.36], high: [0.1, 0.19, 0.42], low: [0.66, 0.53, 0.5], glow: [0.72, 0.33, 0.12], sky: [0.25, 0.28, 0.42], side: [0.33, 0.28, 0.32], ground: [0.08, 0.1, 0.13], deep: [0.008, 0.026, 0.04], clouds: [0.4, 0.5, 4, 4], haze: [1500, 150], lit: 1 },
  night: { sun: [34, 150], strength: 0.16, colour: [0.62, 0.74, 1], high: [0.055, 0.075, 0.13], low: [0.12, 0.15, 0.21], glow: [0.05, 0.06, 0.08], sky: [0.11, 0.14, 0.22], side: [0.1, 0.12, 0.17], ground: [0.04, 0.05, 0.07], deep: [0.0015, 0.005, 0.009], clouds: [0.25, 0.5, 1, 1], haze: [2500, 200], night: [1, 1.4], lit: 1.25 },
};

const Under = { deep: [0.008, 0.115, 0.165], thick: 1 };

export function picture(name, view, out, fine = 2) {
  const began = Date.now(), t = tools(), reflects = compiled(t), dll = meshesBuilt(t);
  const folder = join(build, `raft-${process.pid}-${name}`);
  mkdirSync(folder, { recursive: true });
  try {
    const light = { ...lights[view.light ?? 'noon'], ...(view.lightOver ?? {}) };
    writeFileSync(join(folder, 'spec.json'), JSON.stringify(view));
    run(t.dotnet, [dll, folder, 'raft', join(folder, 'spec.json')], t.env);
    const made = JSON.parse(readFileSync(join(folder, 'raft.json'), 'utf8'));
    const [width, height] = view.size ?? [1600, 900], w = width * fine, h = height * fine;
    const l = { ...lightOf({ light: {} }), sunHigh: light.sun[0], sunFrom: light.sun[1], sunStrength: light.strength, sunColour: light.colour, sky: light.sky, side: light.side, ground: light.ground };
    const sun = toSun(l), sky = skyLight(l), laid = materials(boat), seq = new Pictures(folder);
    const texture = (key, p, filter = 'linear') => seq.texture(key, { dims: 2, width: p.width, height: p.height, depth: 1, mips: p.mips, channels: 4, wrap: 'repeat', filter, data: p.data });
    texture('white', { width: 1, height: 1, mips: 1, data: new Float32Array([1, 1, 1, 1]) });
    seq.texture('black3d', { dims: 3, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'linear', data: new Float32Array(4) });
    const paintings = {};
    const afar = (skin) => view.afar && skin.paint !== 'Mat' && skin.look !== 'kit.sail';
    const paintingOf = (skin) => {
      if (skin.painting === 'none' || afar(skin)) return null;
      const own = made.paintings[skin.painting];
      if (own) return (paintings[skin.painting] ??= Object.assign(painting({ ...own, rgb: readFileSync(join(folder, own.file)) }, { firstRowOnTop: false }), { name: `painting${Object.keys(paintings).length}` }));
      const key = skin.painting === 'plait' ? 'plait' : (laid[skin.paint] ?? laid.Stone).picture;
      if (!key) return null;
      return (paintings[key] ??= Object.assign(key === 'plait' ? painting({ ...made.plait, rgb: readFileSync(join(folder, 'plait.rgb')) }, { firstRowOnTop: false }) : painting(readPng(readFileSync(key)), { firstRowOnTop: true }), { name: `painting${Object.keys(paintings).length}` }));
    };
    const lit = made.lamp && !view.lampOut ? light.lit ?? 0 : 0;
    const skins = made.skins.map((skin) => {
      const p = paintingOf(skin), own = p ? under(skin.colour, p.mean) : skin.colour.map(linear), glow = skin.look === 'kit.lampglass' ? 0.85 * lit : skin.look === 'kit.caprim' ? 0.35 * lit : skin.look === 'rain' ? 0.3 : skin.look === 'spray' ? 0.12 : 0;
      return {
        look: skin.look, draw: { mesh: 'kit', first: skin.first, count: skin.count, cull: false }, twoSided: skin.twoSided, base: p?.name ?? 'white',
        globals: { _BaseColor: [...own, 1], _Smoothness: afar(skin) ? laid.Stone.smoothness : skin.smoothness >= 0 ? skin.smoothness : (laid[skin.paint] ?? laid.Stone).smoothness, _BenchLayer: 1, _BenchThrough: through[skin.look] ?? [0, 0, 0, skin.twoSided ? 0.01 : 0], _BenchEmission: [...own.map((c, i) => c * glow * (skin.look === 'kit.lampglass' ? [1, 0.6, 0.22][i] : 1)), 0] },
      };
    });
    const solid = skins.filter((s) => s.look !== 'rain');
    for (const p of Object.values(paintings)) texture(p.name, p);
    const { vertices, triangles } = box([-3900, -3900, -3900].map((v, i) => v + made.eye[i]), [3900, 3900, 3900].map((v, i) => v + made.eye[i]));
    writeFileSync(join(folder, 'sky-vertices.bin'), Buffer.from(new Float32Array(vertices).buffer));
    writeFileSync(join(folder, 'sky-triangles.bin'), Buffer.from(new Uint32Array(triangles).buffer));
    seq.lines.push('mesh kit vertices.bin triangles.bin', 'mesh sky sky-vertices.bin sky-triangles.bin');
    const deep = made.under ? view.deep ?? Under.deep : light.deep;
    const [flick, warm] = [1, [1, 0.62, 0.28]];
    const steady = {
      _BaseMap_ST: [1, 1, 0, 0], _Surface: 0, _PatchOn: 0, _PatchCells: [1, 1, 1, 0], _KitGroundOn: 0, _KitRooms: 0, _KitIndoorShades: [1, 1, 1, 0],
      _BenchSunWay: [...sun, 0], _BenchSunLight: [...l.sunColour.map((c) => linear(c) * l.sunStrength), 1], _BenchSkyMean: sky.mean, _BenchSkyRise: sky.rise, _BenchSkyBend: sky.bend, _BenchEmission: [0, 0, 0, 0],
      _BenchOcclusion: [1, 0.25, 0, 0], _BenchReach: [0.45, 0.55, 0, 0], _BenchHaze: [...light.haze, 0, 0], _BenchHigh: [...light.high.map(linear), 0], _BenchLow: [...light.low.map(linear), 0], _BenchGlow: [...light.glow.map(linear), 0],
      _BenchCounts: [0, lit ? 1 : 0, 1, 0], _BenchLamps: made.lamp ? [...made.lamp, 14] : [0, 0, 0, 1], _BenchLampColours: [...warm.map((c) => c * lit * 1.9 * flick), 0],
      _BenchClouds: light.clouds, _BenchNight: [...(light.night ?? [0, 0]), 0, 0], _BenchWater: [0, 1, made.under ? 1 : 0, 0], _BenchWaterDeep: [...deep, view.murk ?? 1], _BenchSea: [view.ripple ?? 1, view.glitter ?? 1, view.rain ? 0.35 : 0, view.touch ?? 1],
    };
    if (shadedByLamps && lit) Object.assign(steady, shadesOf(t, folder, { eye: made.eye, lamps: [[...steady._BenchLamps, 1, 0.008]], skins: solid.filter((s) => !s.look.startsWith('person ')).map((s) => [s.draw.first, s.draw.count]) })[0]);
    const kitLook = shadedByLamps && lit ? 'kitshade' : 'kit', reach = view.shadowReach ?? 4.6, seenSun = seenFromSun(sun, [-reach, -2.2, -reach], [reach, 5.2, reach], ShadowSize);
    seq.lines.push(`depth shadow ${ShadowSize} ${ShadowSize}`);
    for (const s of solid) seq.step('shadow.vert.spv', 'shadow', { ...reflects.shadow, separate_images: [], separate_samplers: [] }, { globals: { ...steady, unity_MatrixVP: seenSun.clip, _ShadowBias: [-1.5 * seenSun.texel, -1.2 * seenSun.texel, 0, 0] }, depth: 'shadow', draw: s.draw });
    for (const key of ['lit', 'below', 'facing', 'mirror']) seq.target(key, w, h);
    for (const key of ['open', 'smooth', 'mirrorOpen']) seq.target(key, w, h, 1);
    seq.lines.push(`depth deep ${w} ${h}`, `depth mirrorDeep ${w} ${h}`);
    const eyed = (v, water = {}) => {
      const s = seenFrom({ ...v, width: w, height: h, near: 0.05 });
      return { ...steady, unity_MatrixVP: s.clip, _BenchFromClip: s.back, _BenchForward: s.forward, _WorldSpaceCameraPos: v.eye, _ScreenParams: [w, h, 1 + 1 / w, 1 + 1 / h], _MainLightWorldToShadow: seenSun.map, ...water };
    };
    const fov = view.fov ?? 62, eye = eyed({ eye: made.eye, at: made.at, fov });
    const maps = (extra = {}) => ({ _MainLightShadowmapTexture: 'shadow', _ScreenSpaceOcclusionTexture: 'smooth', ...extra });
    solid.forEach((s, k) => seq.step('facing.vert.spv', 'facing', reflects.facing, { globals: eye, outputs: ['facing'], depth: 'deep', wipe: k ? [] : [['facing', [0, 0, 0, 0]], ['deep', [0, 0, 0, 0]]], draw: s.draw }));
    seq.step('whole.vert.spv', 'open', reflects.open, { globals: eye, outputs: ['open'], images: { _BenchFacings: 'facing' } });
    seq.step('whole.vert.spv', 'smooth', reflects.smooth, { globals: eye, outputs: ['smooth'], images: { _BenchFacings: 'facing', _BenchOpen: 'open' } });
    const all = (list, globals, into, depth, back) => list.forEach((s, k) => seq.step(`${kitLook}.vert.spv`, kitLook, reflects[kitLook], { globals: { ...globals, ...s.globals }, outputs: [into], depth, draw: s.draw, wipe: k ? [] : [[into, back], [depth, [0, 0, 0, 0]]], images: maps({ _BaseMap: s.base }) }));
    const skyFace = (globals, into, depth) => seq.step('kit.vert.spv', 'kit', reflects.kit, { globals: { ...globals, _BaseColor: [0, 0, 0, 1], _Smoothness: 0, _BenchLayer: 0, _BenchEmission: [0, 0, 0, 1] }, outputs: [into], depth, draw: { mesh: 'sky', first: 0, count: 36, cull: false }, images: maps({ _BaseMap: 'white' }) });
    if (!made.under) {
      const flip = (p) => [p[0], -p[1], p[2]];
      const mirrored = eyed({ eye: flip(made.eye), at: flip(made.at), fov }, { _BenchWater: [0, 1, 0, 1], _BenchOcclusion: [0, 0, 0, 0] });
      const turned = [...mirrored.unity_MatrixVP];
      for (let c = 0; c < 4; c++) turned[c * 4 + 1] = -turned[c * 4 + 1];
      all(solid.filter((k) => !k.look.startsWith('isle')), { ...mirrored, unity_MatrixVP: turned }, 'mirror', 'mirrorDeep', [0, 0, 0, 0]);
      all(solid, eye, 'below', 'deep', [0, 0, 0, 0]);
    }
    all(solid, eye, 'lit', 'deep', [0, 0, 0, 1]);
    skyFace(eye, 'lit', 'deep');
    seq.step('sea.vert.spv', 'sea', reflects.sea, { globals: eye, outputs: ['lit'], depth: 'deep', draw: { mesh: 'kit', first: made.water.first, count: made.water.count, cull: false }, images: { _BenchScene: made.under ? 'white' : 'below', _BenchFacings: 'facing', _BenchMirror: made.under ? 'white' : 'mirror', _MainLightShadowmapTexture: 'shadow', _BaseMap: 'white' } });
    for (const s of skins.filter((k) => k.look === 'rain')) seq.step('kit.vert.spv', 'kit', reflects.kit, { globals: { ...eye, ...s.globals }, outputs: ['lit'], depth: 'deep', draw: s.draw, images: maps({ _BaseMap: 'white', _ScreenSpaceOcclusionTexture: 'white' }) });
    seq.target('done', width, height);
    seq.step('tone.vert.spv', 'tone', reflects.tone, { globals: toneNumbers(readFileSync(join(boat, 'Scripts/Sky/ToneCurve.cs'), 'utf8')), outputs: ['done'], images: { _BlitTexture: 'lit' } });
    seq.lines.push('save done done.f32');
    seq.run(t);
    mkdirSync(out, { recursive: true });
    const file = join(out, `${name}.png`), numbers = seq.read('done.f32'), exposed = view.exposure ? numbers.map((v, i) => (i % 4 === 3 ? v : v * view.exposure)) : numbers;
    writeFileSync(file, png(width, height, linearToRgb(exposed, width, height)));
    return { name, file, triangles: made.triangles, parts: made.parts, seconds: (Date.now() - began) / 1000 };
  } finally {
    if (view.keep) console.log(`raft: kept in ${folder}`);
    else rmSync(folder, { recursive: true });
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const [file, out, ...rest] = process.argv.slice(2), fineAt = rest.indexOf('--fine'), fine = fineAt >= 0 ? Number(rest.splice(fineAt, 2)[1]) : 2;
  if (!file || !out) {
    console.error('usage: node tools/kit-bench/raft.mjs <views.json> <folder> [view ...] [--fine 1 (a quick draft)]');
    process.exit(1);
  }
  const { base = {}, views } = JSON.parse(readFileSync(file, 'utf8'));
  const missing = rest.find((n) => !views[n]);
  if (missing) {
    console.error(`no view ${missing}: one of ${Object.keys(views).join(', ')}`);
    process.exit(1);
  }
  for (const name of rest.length ? rest : Object.keys(views)) {
    const v = views[name], r = picture(name, { ...base, ...v, raft: { ...base.raft, ...v.raft } }, resolve(out), fine);
    console.log(`raft: ${name}: ${r.triangles} triangles on her, ${r.seconds.toFixed(1)} s, ${r.file}`);
    if (v.parts) console.log(JSON.stringify(r.parts));
  }
}
