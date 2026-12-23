// The filmed walk's plain sums (walk.mjs): the pace, the stays, the head's turn, the light between its hours and the joining of takes.
import assert from 'node:assert/strict';
import { readFileSync, readdirSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { blurred, evenly, framed, joined, lightAt, mostTurn, Stature } from './walk.mjs';

const straight = (to, step = 0.06) => Array.from({ length: Math.round(to / step) + 1 }, (_, i) => [0, 0, i * step]);
const take = (more = {}) => ({ places: [{}, {}], ...more });

test('a straight walk goes at its pace, and the eye is a standing person\'s', () => {
  const { frames, seconds } = framed(take(), { way: straight(14), marks: [0, 233] }, 24, []);
  assert.ok(seconds > 10 && seconds < 12.5, `${seconds}`);
  const fast = Math.max(...frames.slice(1).map((f, i) => Math.hypot(f.feet[0] - frames[i].feet[0], f.feet[2] - frames[i].feet[2]) * 24));
  assert.ok(fast < 1.45, `${fast}`);
  for (const f of frames) assert.ok(Math.abs(f.eye[1] - Stature) < 0.02);
});

test('a stay holds the feet where they are', () => {
  const way = straight(6), { frames, placeTime } = framed({ places: [{}, { stay: 2 }, {}] }, { way, marks: [0, 50, 100] }, 24, []);
  const held = frames.filter((f) => f.t > placeTime[1] + 0.1 && f.t < placeTime[1] + 1.9);
  assert.ok(held.length > 30);
  assert.ok(Math.max(...held.map((f) => f.feet[2])) - Math.min(...held.map((f) => f.feet[2])) < 0.01);
});

test('the head never turns faster than 40 degrees a second, a corner or a thing behind', () => {
  const way = [...straight(5), ...Array.from({ length: 84 }, (_, i) => [(i + 1) * 0.06, 0, 5])];
  const looks = [{ from: 0 }, { from: 1, to: {} }], { frames } = framed(take({ looks }), { way, marks: [0, way.length - 1] }, 24, [null, [0, 1, -20]]);
  assert.ok(mostTurn(frames, 24) <= 40.5, `${mostTurn(frames, 24)}`);
  assert.ok(Math.abs(frames.at(-1).yaw - frames[0].yaw) > 60);
});

test('an even line keeps its ends and its length, and a blur keeps a level line', () => {
  const line = evenly(straight(3), 0.03);
  assert.ok(Math.abs(line.length - 3) < 1e-9);
  assert.deepEqual(line.points.at(-1), [0, 0, 3]);
  assert.ok(blurred([2, 2, 2, 2], 3).every((v) => Math.abs(v - 2) < 1e-12));
});

test('the light goes from one hour to the next', () => {
  const lights = { noon: { lit: 0, sky: [1, 1, 1] }, dusk: { lit: 1, sky: [0, 0.5, 1] } };
  assert.deepEqual(lightAt([[0, 'noon'], [1, 'dusk']], lights, 0.5), { lit: 0.5, sky: [0.5, 0.75, 1] });
  assert.equal(lightAt([[0, 'noon'], [0.5, 'dusk']], lights, 0.9).lit, 1);
});

test('two takes dissolve one into the other and lose no other frame', () => {
  const frames = (n) => Array.from({ length: n }, () => ({})), film = joined([{ first: 0, frames: frames(24) }, { first: 24, frames: frames(24), dissolve: 0.5 }], 24);
  assert.equal(film.length, 36);
  assert.deepEqual([film[11], film[12].a, film[12].b, film.at(-1)], [{ a: 11 }, 12, 24, { a: 47 }]);
});

test('every walk file names lights it has, and each take has places and eyes that rest in it', () => {
  const folder = join(import.meta.dirname, 'walks');
  for (const f of readdirSync(folder)) {
    const walk = JSON.parse(readFileSync(join(folder, f), 'utf8'));
    for (const k of walk.takes) {
      assert.ok(k.places.length > 1, f);
      for (const [, name] of k.lights) assert.ok(walk.lights[name], `${f}: ${name}`);
      for (const l of k.looks ?? []) assert.ok(l.from <= k.places.length - 1, `${f}: a look from ${l.from}`);
    }
  }
});
