// The city above the clouds walked by the page's own body on what is drawn: along every way of it from end to end and back, in at every door well into the room and out again; the lift and the fall; and nobody in the way of the basket. Left out where the page is not made (node tools/walk-page/make.mjs --only peak-hanging; OUT names another folder of made places).
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Body } from './page/body.js';
import { GreyKept, Lasts, Lift, Rise, Top, turnsTo } from './page/peak.js';
import { movesOf } from './page/town.js';
import { bodyIn, townOf } from './route.mjs';

const town = await townOf('peak-hanging', process.env.OUT), skip = town ? false : 'the page is not made', peak = town?.facts.peak;

export function follows(body, line, near = 0.4) {
  body.at = [line[0][0], line[0][1] + 0.25, line[0][2]];
  Object.assign(body, { stands: false, up: 0 });
  body.ready();
  for (let i = 0; i < 40; i++) body.step(1 / 60, 0, 0, false);
  for (let k = 1; k < line.length; k++) {
    const to = line[k];
    let stuck = 0;
    for (let i = 0; i < 4000; i++) {
      const dx = to[0] - body.at[0], dz = to[2] - body.at[2], far = Math.hypot(dx, dz);
      if (far < near) break;
      const was = [...body.at], pace = Math.min(far, 0.035);
      body.ready();
      body.step(1 / 40, (dx / far) * pace, (dz / far) * pace, false);
      if (Math.hypot(body.at[0] - was[0], body.at[2] - was[2]) < 0.004) stuck++;
      if (stuck > 50 || body.at[1] < Math.min(to[1], line[k - 1][1]) - 3) return `${body.at.map((v) => v.toFixed(2))} on the way to ${to.map((v) => v.toFixed(1))}`;
    }
    if (Math.abs(body.at[1] - to[1]) > 0.7) return `${body.at.map((v) => v.toFixed(2))}, not ${to.map((v) => v.toFixed(1))}`;
  }
  return null;
}

test('a person walks every way there and back', { skip }, () => {
  const body = bodyIn(town), wrong = [];
  for (const w of peak.ways) for (const line of [w.line, [...w.line].reverse()]) {
    const said = follows(body, line);
    if (said) wrong.push(`${w.name}: stands at ${said}`);
  }
  assert.deepEqual(wrong, []);
});

test('a person comes in at every door, well into the room, and out again', { skip }, () => {
  const body = bodyIn(town), wrong = [];
  for (const r of town.facts.rooms) {
    const [dx, , dz] = r.doors[0], [mx, my, mz] = r.at, across = [r.turn[0], r.turn[1]], out = [-across[1], across[0]], s = Math.sign((dx - mx) * out[0] + (dz - mz) * out[1]), before = [dx + out[0] * s * 0.75, my, dz + out[1] * s * 0.75], inside = [dx - out[0] * s * 1.1, my, dz - out[1] * s * 1.1], name = town.facts.names.map((n) => [Math.hypot(n.at[0] - dx, n.at[2] - dz, n.at[1] - my), n.name]).sort((a, b) => a[0] - b[0])[0][1];
    const said = follows(body, [before, inside, [(inside[0] + mx) / 2, my, (inside[2] + mz) / 2], inside, before], 0.3);
    if (said) wrong.push(`${name}: stands at ${said}`);
  }
  assert.equal(town.facts.rooms.length, town.facts.names.length);
  assert.deepEqual(wrong, []);
});

test('the basket begins in the cloud, never sinks, and ends where one steps out on to the deck', { skip }, () => {
  const body = bodyIn(town), lift = new Lift(peak);
  body.at = [...town.facts.eye];
  let was = lift.down;
  assert.ok(peak.basketAt[1] - was < Top - 30, 'begins in the grey');
  for (let i = 0; !lift.there; i++) {
    lift.step(0.05, body, [0.4, i % 80 < 40 ? 1 : -1]);
    assert.ok(lift.down <= was + 1e-6 && Math.abs(body.at[0] - peak.basketAt[0]) < peak.half && Math.abs(body.at[2] - peak.basketAt[2]) < peak.half);
    was = lift.down;
  }
  assert.ok(was < 0.01 && Rise > 0 && Lasts < 100);
  assert.equal(follows(body, [peak.basketAt, [peak.basketAt[0], 4.04, 85], peak.again, [147, 4.04, 92]]), null);
});

test('who steps off falls into the cloud, and where one is set again there is a floor', { skip }, () => {
  const body = bodyIn(town);
  body.at = [40, 14, 80];
  Object.assign(body, { stands: false, up: 0 });
  for (let i = 0; i < 90 && body.at[1] > -9; i++) body.step(1 / 30, 0, 0, false);
  assert.ok(body.at[1] <= -9 && !body.swims);
  body.ready(...[peak.again[0], peak.again[2]]);
  assert.ok(Math.abs(new Body(body.solid, body.water).floor(peak.again[0], peak.again[2], peak.again[1] + 0.3) - peak.again[1]) < 0.15);
});

test('only the basket and the barrel move, and nothing at all where there is no lift', () => {
  assert.deepEqual([0, 1, 2].map((i) => movesOf({ basket: 1, barrel: 2 }, i)), [-1, 0, 1]);
  for (const none of [null, undefined]) assert.equal(movesOf(none, 0) >= 0, false);
});

test('one looks out on the way up, and is turned to the keeper only in the last seconds', () => {
  assert.equal(turnsTo(Lasts), 0);
  assert.equal(turnsTo(8), 0);
  assert.equal(turnsTo(1), 1);
});

test('under the great clouds the grey is half as long, and still grey where it begins', { skip }, () => {
  const body = bodyIn(town), lift = new Lift(peak);
  lift.step(0.05, body, [0, 0], true);
  assert.ok(lift.left <= Lasts - GreyKept && peak.basketAt[1] - lift.down < -156 - 80);
});
