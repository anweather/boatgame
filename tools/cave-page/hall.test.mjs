// The test ground gone through by the game's own body, with no page: down on the belly and back through the water, sideways through the crack and up the shaft, down the pit and out again, up the wall, the friend's rope and the friend's hand; never in the rock, and what a step costs. Run: node --test tools/cave-page/hall.test.mjs
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { hasNet } from '../walk-code/make.mjs';
import { A, Place, gripOf, soup, unpacked } from './page/hall.js';
import { kept, turned } from './rules.mjs';

const here = dirname(fileURLToPath(import.meta.url)), read = (f) => JSON.parse(readFileSync(join(here, 'page', f), 'utf8'));
if (!existsSync(join(here, 'page/place.json'))) execFileSync(process.execPath, [join(here, 'hall.mjs')]);
const told = read('place.json'), hall = await unpacked(told, Array.from({ length: told.cuts }, (_, i) => read(`hall-${i}.json`))), all = soup(hall), Dt = 1 / 60;

function goes(place, one, by, { left = false, right = false, look, near = 0.35, most = 60, until, ropes = true } = {}) {
  let least = 9, turned = 0, worst = 0, steps = 0, spent = 0;
  for (const to of by) {
    let i = 0;
    for (; i < most * 60; i++) {
      const at = A(one.body.at), d = [to[0] - at[0], 0, to[2] - at[2]], far = Math.hypot(...d);
      if (until ? until(one) : far < near) break;
      const way = d.map((v) => v / Math.max(far, 1e-3)), t0 = performance.now();
      if (ropes) for (const r of place.ropes) r.Step(Math.fround(Dt), place.skin);
      place.steps(one, Dt, { left, right, look: look ?? way, wish: until ? [0, 0, 0] : way });
      const ms = performance.now() - t0;
      spent += ms;
      worst = Math.max(worst, ms);
      steps++;
      const b = one.body;
      assert.ok(b.Fits(b.at.x, b.at.y, b.at.z, b.tall), `in the rock at ${A(b.at)}`);
      least = Math.min(least, b.tall);
      turned = Math.max(turned, b.turned);
    }
    assert.ok(i < most * 60, `stopped at ${A(one.body.at).map((v) => v.toFixed(2))} on the way to ${to}, tall ${one.body.tall.toFixed(2)}, will ${one.body.free}`);
  }
  return { least, turned, worst, mean: spent / Math.max(1, steps) };
}

const Low = [[-5.6, 0, 0.5], [-9, 0, 0.2], [-11.5, 0, -0.4], [-13.5, 0, -0.2], [-15.4, 0, 0.9], [-16.8, 0, 2.2], [-18, 0, 3.6]], Wet = [[-16.6, 0, 5.5], [-14.6, 0, 6.3], [-12, 0, 6.5], [-9.4, 0, 5.9], [-7.2, 0, 4.7], [-5, 0, 3.3], [0, 0, 2]];
const Crack = [[5.6, 0, 1], [8.3, 0, 1.4], [10.2, 0, 0.7], [12, 0, 1.2], [13.8, 0, 0.7], [15.6, 0, 0], [17.4, 0, -0.9]], Gallery = [[16.2, 0, -4.6], [12, 0, -5.8], [8, 0, -6.5], [4.6, 0, -6.7], [2.4, 0, -6.6]];

test('down on the belly, and back by the water', () => {
  const place = new Place(hall, all), one = place.one(), dry = goes(place, one, Low);
  assert.ok(dry.least < 0.5, `as low as ${dry.least}`);
  const wet = goes(place, one, Wet);
  assert.ok(wet.least < 0.72, `as low as ${wet.least} in the water`);
  console.log(`a step: ${dry.mean.toFixed(2)} ms, the worst ${dry.worst.toFixed(1)}`);
});

test('sideways through the crack, up the shaft, along the gallery, and all the way back', () => {
  const place = new Place(hall, all), one = place.one(), there = goes(place, one, [[3, 0, 3], ...Crack, [18.2, 0, -2.2]]);
  assert.ok(there.turned > 0.6, `turned ${there.turned}`);
  goes(place, one, [[0, 0, 0]], { left: true, right: true, look: [0, 0.75, -0.66], until: (o) => o.body.stands && o.body.at.y > 4.3, most: 40 });
  goes(place, one, Gallery);
  goes(place, one, [...Gallery].reverse().slice(1));
  goes(place, one, [[18.2, 0, -3.15]], { near: 0.2 });
  goes(place, one, [[0, 0, 0]], { left: true, right: true, look: [0, -0.85, 0.5], until: (o) => o.hands.climbs && !o.body.Going, most: 6 });
  goes(place, one, [[0, 0, 0]], { left: true, right: true, look: [0, -0.85, -0.5], until: (o) => o.body.stands, most: 40 });
  goes(place, one, [...Crack].reverse());
});

test('up the wall by its holds on to the balcony', () => {
  const place = new Place(hall, all), one = place.one();
  goes(place, one, [[-1.4, 0, -2], [-1.4, 0, -4.4]]);
  for (let i = 0; i < 60; i++) place.steps(one, Dt, { look: [0, 0, -1], wish: [0, 0, -1] });
  goes(place, one, [[0, 0, 0]], { left: true, right: true, look: [0, 0.7, -0.7], until: (o) => o.body.stands && o.body.at.y > 3.6, most: 40 });
});

test('down the pit by its rope and out by its rungs', () => {
  const place = new Place(hall, all), one = place.one(), pit = [3.6, 0, -1.6];
  goes(place, one, [[5.9, 0, -1.6], [5.05, 0, -1.6]], { near: 0.25 });
  goes(place, one, [[0, 0, 0]], { left: true, right: true, look: [-0.5, -0.86, 0], until: (o) => o.hands.climbs && !o.body.Going, most: 6 });
  goes(place, one, [[0, 0, 0]], { left: true, right: true, look: [0, -1, 0], until: (o) => o.body.stands, most: 60 });
  assert.ok(one.body.at.y < -4.5, `at ${A(one.body.at)}`);
  goes(place, one, [[1.2, 0, -2.6], [-0.8, 0, -3.2], [1.2, 0, -2.6], pit, [2.95, 0, -1.6]], { near: 0.3 });
  goes(place, one, [[0, 0, 0]], { left: true, right: true, look: [-0.7, 0.7, 0], until: (o) => o.body.stands && o.body.at.y > -0.3, most: 60 });
});

test('a friend lets down a rope, and a friend gives a hand', () => {
  const place = new Place(hall, all), one = place.one(), rope = place.ropes[1];
  goes(place, one, [[1.6, 0, -3], [1.6, 0, -4.9]]);
  for (let i = 0; i < 60 * 8; i++) {
    rope.Lets(Math.fround(0.7 * Dt));
    rope.Step(Math.fround(Dt), place.skin);
  }
  goes(place, one, [[0, 0, 0]], { left: true, right: true, look: [0, 0.1, -1], until: (o) => o.hands.left.closed && o.hands.right.closed, most: 6 });
  goes(place, one, [[0, 0, 0]], { left: true, right: true, look: [0, 1, 0], until: (o) => o.body.stands && o.body.at.y > 3.6, most: 60 });
  const second = place.one(1), f = told.place.friends[0], palm = gripOf(['Palm', ...f.palm, ...f.palm, ...f.side]);
  place.grips.push(palm);
  goes(place, second, [[-3, 0, -2], [f.palm[0] + 0.4, 0, f.palm[2]]], { near: 0.3 });
  goes(place, second, [[0, 0, 0]], { left: true, right: true, look: [-0.5, 0.85, 0], until: (o) => o.body.stands && o.body.at.y > 2.4, most: 20 });
});

test('the page runs on the rules as the C# has them', { skip: hasNet() ? false : 'no .NET here' }, () => assert.equal(turned(), readFileSync(kept, 'utf8')));
