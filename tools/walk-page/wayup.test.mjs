// The way up to the city above the clouds walked by the page's own body on what is drawn: from the quay to the shoulder and back down, along every lane, in at every door and out; the basket up and down, with its brake; the height of the cloud on every day; and the one sum of the air in every shader. Left out where the page is not made (node tools/walk-page/make.mjs --only the-way-up; OUT names another folder of made places).
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { follows } from './peak.test.mjs';
import { shared } from './page/shaders.js';
import { Basket, Days, RideLasts, aired, cloudOn, dayOf } from './page/wayup.js';
import { bodyIn, townOf } from './route.mjs';

const town = await townOf('the-way-up', process.env.OUT), skip = town ? false : 'the page is not made', told = town?.facts.peak;
const way = told ? Array.from({ length: told.way.length / 3 }, (_, i) => told.way.slice(i * 3, i * 3 + 3)) : [], parts = [0, 0.25, 0.5, 0.75].map((k) => way.slice(Math.floor(k * way.length), Math.min(way.length, Math.floor((k + 0.25) * way.length) + 2)));

parts.forEach((line, k) => test(`a person walks the way up and down, part ${k + 1} of 4`, { skip }, () => {
  const body = bodyIn(town);
  assert.equal(follows(body, line, 0.4), null);
  assert.equal(follows(body, [...line].reverse(), 0.4), null);
}));

test('a person walks every lane of the harbour there and back', { skip }, () => {
  const body = bodyIn(town), wrong = [];
  for (const { name, line } of told.lanes) for (const l of [line, [...line].reverse()]) {
    const said = follows(body, l, 0.5);
    if (said) wrong.push(`${name}: stands at ${said}`);
  }
  assert.deepEqual(wrong, []);
});

test('a person comes in at every door of the harbour and out again', { skip }, () => {
  const body = bodyIn(town), wrong = [];
  for (const r of town.facts.rooms) {
    const [dx, , dz] = r.doors[0], [mx, my, mz] = r.at, out = [-r.turn[1], r.turn[0]], s = Math.sign((dx - mx) * out[0] + (dz - mz) * out[1]), before = [dx + out[0] * s * 0.75, my, dz + out[1] * s * 0.75], inside = [dx - out[0] * s * 1.1, my, dz - out[1] * s * 1.1];
    const said = follows(body, [before, inside, before], 0.3);
    if (said) wrong.push(`the door at ${dx.toFixed(0)}, ${dz.toFixed(0)}: stands at ${said}`);
  }
  assert.equal(town.facts.rooms.length, 10);
  assert.deepEqual(wrong, []);
});

function rides(body, lift, wish, seconds) {
  let gone = 0;
  for (; gone < seconds && lift.rides; gone += 0.05) lift.step(0.05, body, wish(gone, lift));
  return gone;
}

test('the basket goes up and down in about four minutes, and one steps out on to a floor', { skip }, () => {
  const body = bodyIn(town), lift = new Basket(told), stands = (line) => assert.equal(follows(body, line, 0.4), null);
  stands([[114, 1.8, 50], [118.6, 2, 50]]);
  assert.ok(lift.takes(body.at), 'stands in it at the foot');
  let took = rides(body, lift, (_, l) => (l.gone >= l.long - 0.02 ? [-1, 1] : [0, 0]), 400);
  assert.ok(Math.abs(took - RideLasts) < 25, `up in ${took.toFixed(0)} s`);
  assert.ok(!lift.rides && Math.abs(body.at[1] - told.headAt[1]) < 1);
  const out = [...body.at];
  stands([out, [1099, 406, 661]]);
  body.at = [...told.headAt];
  assert.ok(lift.takes(body.at), 'stands in it at the head');
  took = rides(body, lift, (_, l) => (l.gone <= 0.02 ? [-1, 0] : [0, 0]), 400);
  assert.ok(!lift.rides && Math.abs(body.at[1] - 1.8) < 0.6, `down in ${took.toFixed(0)} s, at ${body.at}`);
});

test('whoever leans on the lever holds the basket, and it goes on when let go', { skip }, () => {
  const body = bodyIn(town), lift = new Basket(told);
  body.at = [...told.basketAt];
  assert.ok(lift.takes(body.at));
  rides(body, lift, () => [0, 0], 30);
  const held = lift.gone;
  assert.ok(held > 10);
  rides(body, lift, () => [1, 0], 4);
  const still = lift.gone;
  rides(body, lift, () => [1, 0], 5);
  assert.ok(lift.gone - still < 0.02, 'held');
  rides(body, lift, () => [-0.4, 0], 10);
  assert.ok(lift.gone > still + 5, 'goes on');
});

test('the cloud lies a hundred metres higher or lower by the day alone, and once in nine days the harbour lies in sun', () => {
  const tops = Days.map((_, d) => cloudOn(d, 0).top);
  assert.ok(Math.max(...tops) - Math.min(...tops) > 80 && Math.max(...tops) - Math.min(...tops) < 110);
  assert.equal(Days.filter((d) => d.clear).length, 1);
  assert.deepEqual(cloudOn(4, 0.3), cloudOn(4, 0.3));
  assert.equal(dayOf(9 * 86400000 + 5), 0);
  if (!skip) for (const [d] of Days.entries()) for (const t of [0, 0.5, 1, 2]) {
    const { top } = cloudOn(d, t);
    assert.ok(top > 285 && top < told.headAt[1] - 6, `day ${d}: the way comes out of it, at ${top}`);
  }
});

test('the air of the way up takes the place of the page\'s own in a shader, once', () => {
  const made = aired(shared.air);
  assert.equal(made.split('vec3 hazed(').length, 2);
  assert.ok(made.includes('vec3 banded(') && !shared.air.includes('banded'));
});

test('who runs off the way into a bank does not come to stand with their eyes inside it', { skip }, () => {
  const body = bodyIn(town), wrong = [];
  for (const [at, degrees] of [[52, 0], [72, 315], [432, 225], [436, 225], [456, 90], [532, 270]]) {
    const a = (degrees * Math.PI) / 180, from = way[at];
    body.at = [...from];
    body.ready();
    body.set(from[0], from[1] + 0.1, from[2]);
    let within = 0;
    for (let i = 0; i < 180; i++) {
      body.ready();
      body.step(1 / 30, (Math.sin(a) * 4) / 30, (Math.cos(a) * 4) / 30, false);
      if (body.solid.tops(body.at[0], body.at[1] + 1.6, body.at[2]) > 0) within++;
    }
    if (within > 5) wrong.push(`from step ${at} of the way, ${degrees} degrees: ${within} moments`);
  }
  assert.deepEqual(wrong, []);
});
