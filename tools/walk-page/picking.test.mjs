// The breadfruit at home (page/picking.js): climbed by its pegs from the ground to the boards and down again, and home's fall: from where one comes in to the edge of the pool and into it, on what the page draws, with nobody falling through a floor or caught in a stone.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Ladder } from './page/body.js';
import { bodyIn, townOf, walked, way } from './route.mjs';

const home = await townOf('home-village'), fall = await townOf('home-fall');

function climbs(body, ladders, from, to) {
  body.at = [...from];
  body.ready();
  body.set(...from);
  const dx = to[0] - from[0], dz = to[2] - from[2], long = Math.hypot(dx, dz), met = Ladder.met(ladders, body, dx / long, dz / long);
  assert.ok(met, 'no peg was met');
  let steps = 0;
  while (!met.step(1 / 30, 1, body)) assert.ok(steps++ < 1800, 'the climb has no end');
  for (let i = 0; i < 40; i++) {
    body.ready();
    body.step(1 / 30, 0, 0, false);
  }
  return body.at;
}

test('up the breadfruit to its boards, and down again', { skip: home?.facts.ladders?.length ? false : 'the page is not made' }, () => {
  const body = bodyIn(home), l = home.facts.ladders.at(-1), top = climbs(body, home.facts.ladders, l.stand, l.foot);
  assert.ok(Math.hypot(...top.map((v, i) => v - l.top[i])) < 0.4 && body.stands, `came to ${top}`);
  assert.ok(top[1] - l.stand[1] > 10, `${top[1] - l.stand[1]} m up`);
  const foot = climbs(body, home.facts.ladders, l.top, l.head);
  assert.ok(Math.hypot(...foot.map((v, i) => v - l.stand[i])) < 0.4 && body.stands, `came to ${foot}`);
});

test('from the stepping stones\' side to the pool under the fall, and into its water', { skip: fall ? false : 'the page is not made' }, () => {
  const body = bodyIn(fall), at = ([x, z]) => {
    body.at = [x, fall.heightAt(x, z), z];
    body.ready();
    body.set(x, null, z);
    return [...body.at];
  }, to = at([535, 828]), found = way(body, at([588, 825]), to);
  assert.ok(found.path, `no way nearer than ${found.near}`);
  const end = walked(body, found.path);
  assert.ok(Math.hypot(end.at[0] - to[0], end.at[2] - to[2]) < 1.5);
  for (let i = 0; i < 1500 && !body.swims; i++) {
    body.water = fall.fell.water(...body.at) ?? fall.facts.water;
    const dx = 525 - body.at[0], dz = 819 - body.at[2], l = Math.max(0.3, Math.hypot(dx, dz));
    body.ready();
    body.step(1 / 30, (dx / l) * 0.045, (dz / l) * 0.045, false);
  }
  assert.ok(body.swims && Math.abs(body.at[1] - fall.fell.said.pool.level) < 2, `at ${body.at.map((v) => v.toFixed(1))}, the pool at ${fall.fell.said.pool.level}`);
});
