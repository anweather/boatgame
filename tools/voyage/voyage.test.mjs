// The voyage's plain sums and its cut's promises: the eye's way, the changes laid into a bench, the birds put together, the waves' speed; the cities on the oars' bar, the home note kept for the end, every shot and light named.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { flock } from './movers.mjs';
import { curve, pathOf } from './path.mjs';
import { laid } from './prepare.mjs';
import { mix, running, soft } from './waves.mjs';

const here = import.meta.dirname, film = JSON.parse(readFileSync(join(here, 'cut.json'), 'utf8')), shot = (name) => film.shots.find((s) => s.name === name);
const Bar = 1.8, HomeAt = 19 * Bar, HighAt = 28.3;

test('the eye passes its keys, and goes without a jump between them', () => {
  const at = pathOf([{ t: 0, eye: [0, 1, 0], at: [0, 1, 9], fov: 50 }, { t: 0.4, eye: [4, 2, 1], at: [4, 1, 9], fov: 40 }, { t: 1, eye: [9, 1, 5], at: [9, 1, 12], fov: 60 }]);
  assert.deepEqual(at(0.4).eye.map((v) => +v.toFixed(6)), [4, 2, 1]);
  assert.equal(at(1).fov, 60);
  let last = at(0).eye, most = 0;
  for (let i = 1; i <= 200; i++) {
    const now = at(i / 200).eye;
    most = Math.max(most, Math.hypot(...now.map((v, c) => v - last[c])));
    last = now;
  }
  assert.ok(most < 0.12, `${most}`);
});

test('a way of two keys is even, so a shot is cut in and out while moving', () => {
  const f = curve([0, 1], [0, 10]);
  for (const t of [0.1, 0.25, 0.5, 0.9]) assert.ok(Math.abs(f(t) - 10 * t) < 1e-9);
});

test('a bench is changed once, and a bench that has changed under us is refused', () => {
  const changes = [['seq.run(t);', 'globalThis.voyage(); seq.run(t);'], ['not there', 'x', false]], once = laid('a; seq.run(t);', changes, 'bench');
  assert.equal(once, 'a; globalThis.voyage(); seq.run(t);');
  assert.equal(laid(once, changes, 'bench'), once);
  assert.throws(() => laid('other', changes, 'bench'), /not found/);
});

test('a bird is its wings, body and beak together, and two birds apart are two', () => {
  const vertices = [], groups = [], part = (x, y, z, yolk) => {
    const first = vertices.length / 8;
    for (const d of [0, 0.2, 0.4]) vertices.push(x + d, y, z, 0, 1, 0, 0, 0);
    groups.push(Object.assign([first, first + 1, first + 2], { yolk }));
  };
  for (const x of [0, 10]) for (const [dx, yolk] of [[0, false], [0.4, false], [-0.4, false], [0.6, true]]) part(x + dx, 20, 5, yolk);
  const birds = flock(groups, vertices);
  assert.equal(birds.length, 2);
  for (const b of birds) assert.ok(b.beak && b.g.length === 12);
});

test('long waves run faster than short ones, and easings end where they should', () => {
  const [[, , , short], [, , , long]] = running([[0, 5, 1, 0], [0, 50, 1, 0]], 1), speed = (phase, length) => (-phase * length) / (2 * Math.PI);
  assert.ok(speed(long, 50) > 3 * speed(short, 5));
  assert.equal(soft(1, 2, 0.5), 0);
  assert.equal(soft(1, 2, 3), 1);
  assert.deepEqual(mix([0, 2], [2, 4], 0.5), [1, 3]);
});

test('the cities are cut on the oars, and the home note is not sung before the end', () => {
  const cities = film.shots.filter((s) => s.name.startsWith('5-'));
  assert.equal(cities.length, 9);
  for (const c of cities) assert.ok(Math.abs(c.seconds / Bar - Math.round(c.seconds / Bar)) < 1e-6, c.name);
  for (const s of film.sounds.filter((s) => s.clip.includes('song-8'))) assert.ok(s.to < HomeAt, 'the rowers stop before home');
  const hum = film.sounds.find((s) => s.clip.includes('song-1'));
  assert.ok(hum.to <= HighAt, 'the hum is broken before its high note');
  const broken = hum.at[1] + hum.to - hum.from, before = film.shots.slice(0, film.shots.indexOf(shot('4-wall'))).reduce((a, s) => a + s.seconds - (s.dissolve ?? 0), 0);
  assert.ok(Math.abs(broken - before) < 0.1, `the storm breaks it: ${broken} and ${before}`);
});

test('every shot of the cut has its own recipe, and every sound names a shot that is there', () => {
  const recipes = readdirSync(join(here, 'shots')).map((f) => f.replace(/\.(json|mjs)$/, ''));
  for (const s of film.shots) assert.ok(recipes.includes(s.name), s.name);
  for (const s of film.sounds) assert.ok(shot(s.at[0]), `${s.clip}`);
  for (const f of readdirSync(join(here, 'shots')).filter((f) => f.endsWith('.json'))) {
    const j = JSON.parse(readFileSync(join(here, 'shots', f), 'utf8'));
    assert.ok(Math.abs(j.seconds - shot(f.replace('.json', '')).seconds) < 1e-6, `${f} is as long as the cut has it`);
  }
  assert.ok(existsSync(join(here, 'reel.c')));
});
