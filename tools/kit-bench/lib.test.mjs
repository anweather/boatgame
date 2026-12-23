// The kit bench's plain parts and what it reads out of the game's files, proved with no GPU, compiler or Unity.
import test from 'node:test';
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { png, passProgram } from '../sky-bench/lib.mjs';
import { box, capsule, fits, linear, materials, painting, readPng, seenFrom, seenFromSun, skyLight, stand, toSun, under, unit, workbench } from './lib.mjs';
import { options, sceneOptions } from './bench.mjs';
import { momentsOf } from './shower.mjs';

const boat = fileURLToPath(new URL('../../unity/Assets/Boat', import.meta.url));
const near = (a, b, by = 1e-6) => a.forEach((v, i) => assert.ok(Math.abs(v - b[i]) < by, `${a} against ${b}`));
const times = (m, p) => {
  const v = [0, 1, 2, 3].map((r) => m[r] * p[0] + m[4 + r] * p[1] + m[8 + r] * p[2] + m[12 + r]);
  return v.slice(0, 3).map((x) => x / v[3]);
};

test('every kit look has its material, and every painting it names, in the repository', () => {
  const looks = materials(boat);
  const named = readFileSync(`${boat}/Scripts/Materials/KitPalette.cs`, 'utf8').match(/public enum KitLook \{([^}]*)\}/)[1].split(',').map((n) => n.trim());
  assert.deepEqual(Object.keys(looks).sort(), named.sort());
  for (const m of Object.values(looks)) {
    assert.ok(m.smoothness >= 0 && m.smoothness <= 1);
    assert.ok(m.picture === null || existsSync(m.picture));
  }
  assert.equal(looks.Stone.picture, null);
  assert.match(looks.Thatch.picture, /Bark\.png$/);
});

test('the workbench\'s light, camera and pad are read from its scene part', () => {
  const w = workbench(readFileSync(`${boat}/Scripts/Kit/Editor/WorkbenchPart.cs`, 'utf8'));
  assert.ok(Object.values(w).flat().every(Number.isFinite), JSON.stringify(w));
  assert.ok(toSun(w)[1] > 0.5);
  near([Math.hypot(...toSun(w))], [1]);
});

test('Kit.shader still gives the passes the bench draws', () => {
  const text = readFileSync(`${boat}/Scripts/Materials/Shaders/Kit.shader`, 'utf8');
  assert.equal(passProgram(text, 0).fragment, 'KitPassFragment');
  assert.equal(passProgram(text, 1).vertex, 'ShadowPassVertex');
});

test('a PNG written is read back, and a painting\'s mips keep its mean light', () => {
  const rgb = Buffer.from(Array.from({ length: 4 * 4 * 3 }, (_, i) => (i * 37) % 256));
  const read = readPng(png(4, 4, rgb));
  assert.deepEqual(read.rgb, rgb);
  const p = painting(read, { firstRowOnTop: true });
  assert.equal(p.mips, 3);
  near([...p.data.slice(-4, -1)], p.mean, 1e-5);
  near([p.data[0]], [linear(rgb[3 * 4 * 3] / 255)]);
});

test('a look\'s colour laid over its painting averages the look\'s colour', () => {
  const mean = [0.5, 0.25, 0.8], over = under([0.6, 0.4, 0.2], mean);
  near(over.map((v, i) => v * mean[i]), [0.6, 0.4, 0.2].map(linear));
});

test('the sky\'s light is its own colour averaged when all round is one colour, and brighter above a dark ground', () => {
  const even = skyLight({ sky: [0.5, 0.5, 0.5], side: [0.5, 0.5, 0.5], ground: [0.5, 0.5, 0.5] });
  near(even.mean, [0.5, 0.5, 0.5].map(linear));
  near([...even.rise, ...even.bend], [0, 0, 0, 0, 0, 0]);
  assert.ok(skyLight({ sky: [0.8, 0.8, 0.8], side: [0.5, 0.5, 0.5], ground: [0.2, 0.2, 0.2] }).rise[0] > 0);
});

test('the camera puts what it looks at in the middle, up at the top, the near plane at depth one, and its inverse undoes it', () => {
  const view = { eye: [1, 2, -8], at: [1, 2, 0], fov: 40, width: 1280, height: 720 };
  const { clip, back } = seenFrom(view);
  near(times(clip, [1, 2, 0]).slice(0, 2), [0, 0]);
  assert.ok(times(clip, [1, 3, 0])[1] < 0);
  assert.ok(times(clip, [2, 2, 0])[0] > 0);
  near([times(clip, [1, 2, -7.9])[2]], [1], 1e-4);
  near(times(back, times(clip, [0.3, 2.7, 1.1])), [0.3, 2.7, 1.1], 1e-6);
});

test('the sun\'s map holds the whole building, the nearer to the sun the deeper its number', () => {
  const lo = [0, 0, 0], hi = [6, 5, 9], way = unit([0.3, 0.8, -0.5]), { map } = seenFromSun(way, lo, hi, 4096);
  for (const x of [0, 6]) for (const y of [0, 5]) for (const z of [0, 9]) assert.ok(times(map, [x, y, z]).every((v) => v >= -1e-9 && v <= 1 + 1e-9));
  assert.ok(times(map, [3 + way[0], 2.5 + way[1], 4.5 + way[2]])[2] > times(map, [3, 2.5, 4.5])[2]);
});

test('every view holds the whole building, the corner from a person\'s eyes', () => {
  const lo = [0, 0, 0], hi = [6, 5, 9], size = { fov: 40, width: 1280, height: 720 };
  for (const name of ['street', 'right', 'back', 'left', 'corner']) assert.ok(fits(stand(name, lo, hi, size), lo, hi, 0.9), name);
  assert.equal(stand('corner', lo, hi, size).eye[1], 1.7);
  assert.throws(() => stand('above', lo, hi, size), /no view above/);
});

test('the pad and the figure face outward, wound as the kit\'s own faces are', () => {
  for (const m of [box([0, 0, 0], [1, 2, 3]), capsule([0, 0, 0], 1.8, 0.45)]) {
    let faced = 0;
    for (let i = 0; i < m.triangles.length; i += 3) {
      const [a, b, c] = [0, 1, 2].map((k) => m.vertices.slice(m.triangles[i + k] * 8, m.triangles[i + k] * 8 + 6));
      const u = [0, 1, 2].map((k) => b[k] - a[k]), v = [0, 1, 2].map((k) => c[k] - a[k]);
      const n = [u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0]];
      const out = n[0] * a[3] + n[1] * a[4] + n[2] * a[5];
      assert.ok(out > -1e-9, 'a face wound inward');
      if (out > 1e-9) faced++;
    }
    assert.ok(faced >= 12);
  }
});

test('a command\'s words are read, and a wrong one said', () => {
  const o = options(['bone', 'rib house', 'out', '--sun', '30,120', '--count', '6']);
  assert.deepEqual([o.place, o.kind, o.count, o.light.sunHigh, o.light.sunFrom, o.views.length], ['bone', 'rib house', 6, 30, 120, 5]);
  assert.throws(() => options(['bone', 'rib house']), /usage/);
  assert.throws(() => options(['bone', 'rib house', 'out', '--sunn', '1']), /no option --sunn/);
  assert.throws(() => options(['bone', 'rib house', 'out', '--sun', '30']), /needs 2 numbers/);
  assert.throws(() => options(['bone', 'rib house', 'out', '--eye', '1,2,3']), /go together/);
});

test('a scene is asked for by its eye, what it looks at, its reach and its figures', () => {
  const o = sceneOptions(['fjord-town', 'street', 'out', '--eye', '1,1.7,3', '--at', '4,2,6', '--figure', '7,8', '--figure', '9,10,1.4', '--reach', '250', '--fov', '60']);
  assert.deepEqual([o.scene, o.place, o.kind, o.eye, o.at, o.figures, o.reach, o.fov], [true, 'fjord-town', 'street', [1, 1.7, 3], [4, 2, 6], ['7,8', '9,10,1.4'], 250, 60]);
  assert.deepEqual([o.asked.whole, o.asked.plain], [75, 520]);
  const far = sceneOptions(['a', 'b', 'c', '--eye', '1,1,1', '--at', '2,1,1', '--whole', '0', '--plain', '90']);
  assert.deepEqual([far.asked.whole, far.asked.plain], [0, 90]);
  assert.equal(sceneOptions(['new-village:3:4.3', 'above', 'out', '--eye', '1,46,1', '--at', '2,0,1']).place, 'new-village:3:4.3');
  assert.throws(() => sceneOptions(['a', 'b', 'c', '--eye', '1,1,1', '--at', '2,1,1', '--plain', '-1']), /usage/);
  assert.throws(() => sceneOptions(['fjord-town', 'street', 'out']), /needs --eye/);
  assert.throws(() => sceneOptions(['fjord-town', 'street', 'out', '--eye', '1,2,3', '--at', '4,5,6', '--figure', '7']), /usage/);
  assert.throws(() => sceneOptions(['fjord-town', 'street', 'out', '--eye', '1,2,3', '--at', '4,5,6', '--figure', '7,8,0,0,flying']), /the pose one of/);
  assert.throws(() => sceneOptions(['fjord-town', 'street', 'out', '--eye', '1,2,3', '--at', '4,5,6', '--hour', 'morning']), /dawn, noon, dusk/);
});

test('a scene\'s people are asked for at an hour by its name or by the clock, and as a film', () => {
  const asked = (...more) => sceneOptions(['a', 'b', 'c', '--eye', '1,1,1', '--at', '2,1,1', ...more]);
  assert.deepEqual([asked('--hour', 'dusk').asked.hour, asked('--hour', '18.62').asked.hour, asked('--hour', '0').asked.hour, 'hour' in asked().asked], [19, 18.62, 0, false]);
  const film = asked('--hour', '18.62', '--film', '5,12,4.5');
  assert.deepEqual([film.film, film.asked.film, asked().film], [[5, 12, 4.5], '5,12,4.5', null]);
  for (const wrong of ['25', '-1', 'evening']) assert.throws(() => asked('--hour', wrong), /an hour of the clock such as 18.6/);
  assert.throws(() => asked('--film', '5,12,0'), /needs an --hour/);
  for (const wrong of ['0,12,0', '2.5,12,0', '5,0,0']) assert.throws(() => asked('--hour', 'dusk', '--film', wrong), /how many frames/);
  assert.throws(() => asked('--film', '5,12'), /needs 3 numbers/);
});

test('a shower comes on: each moment later, wetter and brighter lit than the one before, the drops at their own pace', () => {
  const all = momentsOf({ seconds: 15, rate: 20, faster: 16, grows: 9, lit: 0.45, litTo: 1.5 });
  assert.equal(all.length, 300);
  all.slice(1).forEach((m, i) => assert.ok(m.clock > all[i].clock && m.rain >= all[i].rain && m.rained > all[i].rained && m.lit >= all[i].lit));
  assert.ok(all[0].rain < 0.1 && all.at(-1).rain === 1 && all.at(-1).rained > 150);
  near([all[20].clock], [1]);
});

test('a scene in the rain hands on whether it falls and its slant, and a wrong count is refused', () => {
  const o = sceneOptions('cap-landing x out --eye 1,2,3 --at 4,5,6 --rain 0.7,2,-3 --rained 600,1 --figure 1,2,0,0,sack'.split(' '));
  assert.equal(o.asked.rain, '1,2,-3');
  assert.deepEqual(o.rain, [0.7, 2, -3]);
  assert.throws(() => sceneOptions('cap-landing x out --eye 1,2,3 --at 4,5,6 --rain 1,2'.split(' ')), /--rain needs/);
});
