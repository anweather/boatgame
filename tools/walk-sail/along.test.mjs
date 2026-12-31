// Whoever sails along: where the places on her are, whose eye the sail lets through and when, the reefs that lie across the ways with one gap each, what a page believes of being asked to row, and that two at the sail or at the oars are plainly faster than one while one alone is as she was.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { here } from './make.mjs';
import { over, reefsOf } from './page/reefs.js';

const made = existsSync(join(here, 'out/sails.js')), skip = made ? false : 'the page is not made: node tools/walk-sail/make.mjs', { Aboard$ } = made ? await import('./out/sails.js') : {}, { Bow, Mast, placeOf, seen } = made ? await import('./out/along.js') : {}, { Cries, saysOf } = made ? await import('./out/looks.js') : {}, { Deck$ } = made ? await import('./out/crew.js') : {};
const crossing = JSON.parse(readFileSync(join(here, 'kept/crossing.json'), 'utf8')), home = crossing.home.dockHead, cay = crossing.told.slice(10, 12), ends = { 'the-cay': cay, 'cap-landing': [777.7, 159.4], 'cone-landing': [325.1, -292.9], 'salt-quarter': [760.8, 544.1] }, reefs = reefsOf(ends, home);

test('each place is on her deck, on the side it is asked for, and clear of her mast', { skip }, () => {
  for (const what of [Bow, Mast]) for (const side of [-1, 1]) {
    const at = placeOf(what, side), kept = Deck$.Kept(at);
    assert.equal(Math.sign(at.x), side);
    assert.ok(Math.hypot(kept.x - at.x, kept.y - at.y) < 1e-6);
    assert.ok(Math.hypot(at.x, at.y - 1.4) > 0.3);
  }
  assert.ok(placeOf(Bow, 1).y > 1.6, 'before the sail');
});

test('the sail lets an eye through close behind it, half at the rope, and never at the oar', { skip }, () => {
  assert.ok(seen(0.5, 0) > 0.95);
  assert.equal(seen(0.5, 0, { oar: true }), 0);
  assert.equal(seen(-1.42, 0, { oar: true, sheet: true }), 0);
  assert.ok(seen(-1.42, 0, { sheet: true }) > 0.4);
  assert.equal(seen(1.66, 0), 0, 'at the bow it is behind one');
  assert.equal(seen(0.5, 2.6), 0, 'nor when one looks away');
  assert.equal(seen(0.5, 0, { up: 0.1 }), 0, 'nor when it is down');
});

test('every way out has one reef, straight across it, with a gap a raft goes through', () => {
  assert.equal(reefs.length, 4);
  for (const r of reefs) {
    const end = ends[r.key], far = Math.hypot(end[0] - home[0], end[1] - home[1]), along = [0, 1].map((k) => (end[k] - home[k]) / far);
    assert.ok(over(r, r.at), 'sailed straight she goes over it');
    for (let k = -30; k <= 30; k++) for (const aside of [-3, 0, 3]) assert.ok(!over(r, [r.gap[0] + along[0] * k + along[1] * aside, r.gap[1] + along[1] * k - along[0] * aside]), `${r.key}: the gap is shut`);
    assert.ok(r.all.length <= 12, 'more than the page can draw');
    for (const o of reefs) if (o !== r) assert.ok(Math.hypot(o.at[0] - r.at[0], o.at[1] - r.at[1]) > 150);
    assert.ok(Math.hypot(r.at[0] - home[0], r.at[1] - home[1]) > 250 && Math.hypot(r.at[0] - end[0], r.at[1] - end[1]) > 200, 'far from every harbour');
  }
});

test('an ask to row is read as one, an older page\u2019s mark as a look', { skip }, () => {
  assert.equal(saysOf({ cry: [4, Cries.Row], there: [4, 0, 0, 0] }), 'you row!');
  assert.equal(saysOf({ cry: [3, Cries.Row], there: [4, 0, 0, 0] }), 'look!');
  assert.equal(saysOf({ cry: null, there: [4, 0, 0, 0] }), 'look!');
});

function pace({ tended = false, rows = 0, trims = true, reef = null }) {
  const a = Aboard$.make(Float32Array.from(crossing.told)), { she } = a, step = 1 / 30;
  she.Lies(...cay, ...home);
  she.boat.time = 31;
  she.boat.LayOnSea();
  if (reef) for (const r of reef) she.Reef(...r);
  if (rows) she.boat.step.BreakMast();
  Object.assign(a, { ashore: false, tended, rowsToo: rows > 1 ? 1 : -1 });
  a.Stands(0, true, 0.6, -1.42, !rows);
  a.Stands(1, true, -0.62, -1.42, false);
  a.Holds(true);
  let from = null, scraped = 0;
  for (let t = 0; t < 75; t += step) {
    a.Say(step);
    const s = a.said, yaw = (Math.atan2(2 * (s[3] * s[5] + s[4] * s[6]), 1 - 2 * (s[3] * s[3] + s[4] * s[4])) * 180) / Math.PI, to = (Math.atan2(home[0] - s[0], home[1] - s[2]) * 180) / Math.PI, off = ((to - yaw + 540) % 360 + 360) % 360 - 180;
    if (t > 40) from ??= [s[0], s[2], t];
    a.steer = Math.max(-1, Math.min(1, (Math.max(-30, Math.min(30, off * 0.9 - s[28] * 45)) - s[16]) / 6));
    a.haul = Math.max(-1, Math.min(1, ((trims ? s[29] : 8) - s[17]) / 4));
    if (rows) a.RowsTo(to, 1);
    a.Pass(step, t);
    scraped += she.scrapes ? step : 0;
  }
  return { by: Math.hypot(a.said[0] - from[0], a.said[2] - from[1]) / (75 - from[2]), scraped };
}

test('two at the sail are plainly faster than one, but only with it well set', { skip }, () => {
  const alone = pace({}).by, two = pace({ tended: true }).by;
  assert.ok(alone > 2.6, `alone she makes ${alone}`);
  assert.ok(two > alone * 1.15 && two < alone * 1.4, `${alone} and ${two}`);
  assert.ok(Math.abs(pace({ tended: true, trims: false }).by - pace({ trims: false }).by) < 0.05, 'badly set, a second hand is no help');
});

test('two at the oars are plainly faster than one', { skip }, () => {
  const [one, two] = [1, 2].map((rows) => pace({ rows }).by);
  assert.ok(two > one * 1.15, `${one} and ${two}`);
});

test('over a reef she is slow and always comes off', { skip }, () => {
  const at = cay.map((v, k) => v + (home[k] - v) * 0.12), { by, scraped } = pace({ reef: [[...at, 8]] });
  assert.ok(scraped > 4 && scraped < 25, `she scraped ${scraped} s`);
  assert.ok(by > 1.5);
});
