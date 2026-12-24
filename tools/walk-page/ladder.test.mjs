// The page's ladders (page/body.js, Ladder) held against the ship at anchor as she was sent: each can be climbed from where one stands at its foot to where one stands at its head and down again, the rope ladder from the sea too, and the sea is kept out of her hull and nowhere else.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Ladder } from './page/body.js';
import { bodyIn, townOf } from './route.mjs';

const town = await townOf('greylag'), skip = town ? false : 'the page is not made';

function pushed(body, ladders, from, to) {
  body.at = [...from];
  body.ready();
  body.set(...from);
  const dx = to[0] - from[0], dz = to[2] - from[2], long = Math.hypot(dx, dz), met = Ladder.met(ladders, body, dx / long, dz / long);
  assert.ok(met, 'no ladder was met');
  let steps = 0;
  while (!met.step(1 / 30, 1, body)) assert.ok(steps++ < 900, 'the ladder has no end');
  for (let i = 0; i < 20; i++) {
    body.ready();
    body.step(1 / 30, 0, 0, false);
  }
  return body.at;
}

for (const l of town?.facts.ladders ?? []) {
  test(`${l.name}: up it and down again, standing at both ends`, { skip }, () => {
    const body = bodyIn(town), top = pushed(body, town.facts.ladders, l.stand, l.foot);
    assert.ok(Math.hypot(...top.map((v, i) => v - l.top[i])) < 0.35 && body.stands, `came to ${top}`);
    assert.ok(body.held(...body.at).deep < 0.05);
    const foot = pushed(body, town.facts.ladders, l.top, l.head);
    assert.ok(Math.hypot(...foot.map((v, i) => v - l.stand[i])) < 0.35 && body.stands, `came to ${foot}`);
  });
}

test('somebody swimming comes aboard by the rope ladder', { skip }, () => {
  const body = bodyIn(town), l = town.facts.ladders[0];
  Object.assign(body, { at: [l.foot[0], town.facts.water - 1.25, l.foot[2]], swims: true, stands: false });
  assert.equal(Ladder.met(town.facts.ladders, body, 0, 0.01)?.ladder, l);
});

test('her hull keeps the sea out as far as it reaches at the waterline', { skip }, () => {
  const { half, from, to } = town.facts.dry;
  assert.ok(half.length === 33 && half[0] === 0 && half.at(-1) === 0 && to - from === 28);
  assert.ok(half.every((v) => v >= 0 && v < 3.5) && Math.max(...half) > 2.5);
});
