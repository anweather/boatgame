// The peak by ear holds what was asked: every clip a sound names is made and small, the town falls quiet by night one thing after the other and wakes, the way up has its silence and then the town over it, nothing rings, and the shape alone makes the homes still, the bridge the windiest and only the boards over nothing hollow.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, statSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { airAt, boardsUnder, boxes, reachOf, standing, underfoot } from '../walk-page/page/wind.js';
import { heard } from '../walk-page/page/sound.js';
import { TownHearing$ } from '../walk-page/page/rules.js';
import { laid } from './lay.mjs';
import { heightAt } from './page/way.js';

const here = dirname(fileURLToPath(import.meta.url)), page = join(resolve(here, '../..'), 'tools/walk-page/page'), read = (f) => JSON.parse(readFileSync(f, 'utf8'));
const town = read(join(page, 'sound-peak.json')), shape = read(join(here, 'shape.json')), reach = boxes(Object.values(shape.solid)), nobody = { rooms: [], canopies: [] }, at = (key) => shape.places.find((p) => p.key === key).at;

function names(ear, hour, seconds = 240) {
  const all = new Map();
  for (let t = 0; t < seconds; t += 0.5) for (const h of heard(town, nobody, ear, { clock: 5000 + t, hour, ...airAt(town.wind, ear, reach, hour, 5000 + t) })) {
    const n = town.sounds[Math.floor(h.own / 97)].name;
    all.set(n, Math.max(all.get(n) ?? 0, h.loud));
  }
  return all;
}

test('the kept list is the laid one, and its clips are there in parts of under a megabyte', () => {
  const { lacks, list } = laid(read(join(here, 'sounds.json')), read(join(here, 'spots.json')), read(join(here, '../../docs/research/sound/peak.json')).clips);
  assert.deepEqual(lacks, []);
  assert.deepEqual(read(join(here, '../walk-page/heard/peak.json')).sounds, JSON.parse(JSON.stringify(list.sounds)));
  assert.deepEqual(town.sounds.slice(0, list.sounds.length), JSON.parse(JSON.stringify(list.sounds)));
  const clips = new Set();
  for (let i = 0; i < town.parts; i++) {
    const f = join(page, `sound-peak-${i}.json`);
    assert.ok(existsSync(f) && statSync(f).size < 940000);
    for (const k of Object.keys(read(f))) clips.add(k.split('+')[0]);
  }
  for (const s of town.sounds) assert.ok(clips.has(s.clip), s.clip);
});

test('the shape alone says the wind and which boards are hollow', () => {
  const speed = (key) => standing(at(key), [-1, 0, 0], reach).speed;
  assert.ok(speed('homes') * 2 < speed('street') && speed('street') < speed('lip') && speed('lip') < speed('bridge'));
  const under = (key) => underfoot([at(key)[0], at(key)[1] - 1.6, at(key)[2]], reach);
  assert.deepEqual(['lift', 'street', 'homes', 'bridge', 'lip'].map(under), ['hollow', 'hollow', 'tuff', 'hollow', 'hollow']);
});

test('a place drawn in triangles tells the same by its own solid', () => {
  const laidBoards = { between: (a, b) => [[4.8, 5], [-9e9, -200]].some(([lo, hi]) => (Math.min(a[1], b[1]) < lo && Math.max(a[1], b[1]) > lo) || (Math.min(a[1], b[1]) < hi && Math.max(a[1], b[1]) > hi)) };
  assert.equal(boardsUnder(laidBoards, [0, 5, 0]), 'hollow');
  assert.equal(boardsUnder({ between: (a, b) => b[1] < 4.9 && a[1] > 4.9 && a[1] > 4.999 }, [0, 5, 0]), 'tuff');
  assert.equal(boardsUnder({ between: () => true }, [0, 5, 0]), 'boards');
  const wall = reachOf({ between: (a, b) => a[0] > -10 && b[0] <= -10 });
  assert.ok(Math.abs(wall([0, 0, 0], [-1, 0, 0], 45) - 10) < 2 && wall([0, 0, 0], [1, 0, 0], 45) === 45);
});

test('the built quarter has every sound the rough one has, at its own points', () => {
  const list = read(join(here, '../walk-page/heard/peak-hanging.json'));
  assert.equal(list.sounds.length, read(join(here, '../walk-page/heard/peak.json')).sounds.length);
  assert.deepEqual(list.sounds.find((s) => s.name === 'the lee: the wind over the roof').high, [[-81, 0], [-21, 1]]);
});

test('the town falls quiet one thing after the other, and wakes', () => {
  const lasts = (name) => {
    const s = town.sounds.find((q) => q.name === name);
    let h = 17;
    while (h < 29 && TownHearing$.ShareAt(s.hours, h) > 0.01) h += 0.05;
    return h;
  };
  const order = ['children on their lines', 'a loom', "the market's murmur", "a big kite's line", 'the barrel that fills, and the brake', 'carriers calling round a corner', 'goats on the roofs', 'single voices', 'the runnels by the homes', 'the gutter along the street', 'a spout into a tub'].map(lasts);
  for (let i = 1; i < order.length; i++) assert.ok(order[i] - order[i - 1] > 0.09, `${i}: ${order[i - 1]} then ${order[i]}`);
  assert.ok(names(at('homes'), 3.6).size < names(at('homes'), 17).size / 2);
});

test('the bell is heard on a still morning and never in a wind, the storm only late and from below', () => {
  const bell = "the harbour's bell, from nowhere", storm = 'thunder under the floor';
  assert.ok(names(at('homes'), 6.5).has(bell) && names(at('lip'), 6.5).has(bell) && !names(at('lip'), 12).has(bell));
  assert.ok(names(at('lip'), 22).has(storm) && !names(at('lip'), 12).has(storm));
  assert.ok(town.sounds.find((s) => s.name === storm).at[0][1] < -500);
});

test('the way up: rain and birds, then grey and one\u2019s own rope, a silence, and the town above', () => {
  const heardAt = (y) => names([-7, y, -78], 16.6, 60);
  assert.ok(heardAt(-2190).has("the harbour's water") && heardAt(-2190).has('birds, fewer and fewer'));
  const grey = heardAt(-900);
  assert.ok(grey.has("one's own rope") && !grey.has('birds, fewer and fewer') && !grey.has('rain on the harbour and the wood'));
  for (const [, loud] of heardAt(-560)) assert.ok(loud < 0.02);
  assert.ok(heardAt(-150).has('a call down to the basket') && heardAt(26.6).has('the gutter along the street'));
  let last = -Infinity;
  for (let t = 0; t < 290; t += 1) {
    assert.ok(heightAt(t) >= last);
    last = heightAt(t);
  }
});
