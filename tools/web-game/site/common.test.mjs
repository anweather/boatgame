// What the common world's page says and decides, with no browser: who is there in words, a full one and the next, the hour that goes by the clock, which raft has room, how the first morning's light goes over into the clock's, and with whom one shares a first morning.
import assert from 'node:assert/strict';
import { copyFileSync, mkdtempSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import test from 'node:test';
import { hourAt, lineOf, roomyIn, Round, sharesMorning } from './page/common.js';

const there = (...names) => names.map((name) => ({ name })), aboard = (raft, me, her = false) => ({ said: { on: 'raft', raft, me, her: her ? [1] : null } });

test('one is told who is there, in words', () => {
  const say = (...names) => lineOf({ there: there(...names), n: 1 }, (n) => n === 'Foul');
  assert.equal(say('Mia'), 'Mia is playing now.');
  assert.equal(say('Mia', 'Joe'), 'Mia and Joe are playing now.');
  assert.equal(say('Mia', 'Joe', 'Ann', 'Bo', 'Cy'), 'Mia, Joe, Ann and 2 more are playing now.');
  assert.equal(say('Mia', 'Foul'), 'Mia and someone else are playing now.');
  assert.equal(say(''), 'Someone is playing now.');
  assert.equal(say('', ''), '2 players are playing now.');
  assert.match(say(), /^No one else is playing right now/);
  assert.match(lineOf({ there: [], n: 2, full: 1 }), /^One shared world is full\. You'll join world 2\.$/);
  assert.match(lineOf({ there: there('Mia'), n: 3, full: 2 }), /^2 shared worlds are full\. You'll join world 3\. Mia is playing now\.$/);
});

test('the hour goes from morning to dusk and back by the clock, slowly, and is the same for all', () => {
  const all = Array.from({ length: 721 }, (_, i) => hourAt(i * 5000));
  assert.ok(all.every((h) => h >= 0.1 && h <= 1.8) && Math.max(...all) > 1.7 && Math.min(...all) < 0.13);
  assert.ok(all.every((h, i) => !i || Math.abs(h - all[i - 1]) < 0.01));
  assert.equal(hourAt(123456), hourAt(123456 + Round));
  assert.equal(hourAt(5001), hourAt(9999));
  assert.ok(all.filter((h) => h < 1).length > all.length * 0.55);
});

test('a raft with room is found: one\u2019s own first, then the one with most of them aboard, never a full one', () => {
  const full = [aboard(1, 11, true), ...[12, 13, 14, 15, 16].map((me) => aboard(1, me))];
  assert.equal(roomyIn(full, 0, 6), null);
  assert.equal(roomyIn(full.slice(0, 5), 0, 6).said.raft, 1, 'five aboard leave room for one');
  assert.equal(roomyIn([...full, aboard(2, 21, true)], 0, 6).said.raft, 2);
  assert.equal(roomyIn([aboard(2, 21, true), aboard(3, 31, true), aboard(3, 32)], 0, 6).said.raft, 3);
  assert.equal(roomyIn([aboard(2, 21, true), aboard(3, 31, true), aboard(3, 32)], 2, 6).said.raft, 2);
});

test('a first morning is shared with whoever lashes beside one, and not taken away by one who has sailed', () => {
  const s = (more) => ({ dawn: [40, 3, -1], place: 'the-cay', on: null, ...more });
  assert.equal(sharesMorning(s(), false, false), true);
  assert.equal(sharesMorning(s({ on: 'raft' }), false, false), false);
  assert.equal(sharesMorning(s(), true, false), false);
  assert.equal(sharesMorning(s({ on: 'raft' }), true, true), true);
  assert.equal(sharesMorning(s({ dawn: null }), false, true), false);
});

test('the first morning\u2019s light goes over into the clock\u2019s within a minute, and nobody sees it jump', async () => {
  const laid = mkdtempSync(join(tmpdir(), 'light-'));
  writeFileSync(join(laid, 'package.json'), '{"type":"module"}');
  for (const [d, f] of [['walk-sail', 'day.js'], ['walk-sail', 'turning.js'], ['walk-page', 'light.js']]) copyFileSync(fileURLToPath(new URL(`../../${d}/page/${f}`, import.meta.url)), join(laid, f));
  const { atHour, dayOf } = await import(pathToFileURL(join(laid, 'day.js')).href), { Turning, turnedBy } = await import(pathToFileURL(join(laid, 'turning.js')).href), { hourAt: lightAt } = await import(pathToFileURL(join(laid, 'light.js')).href);
  const hour = (sunHigh, sunFrom, bright) => ({ sunHigh, sunFrom, sunLight: [bright, bright, bright * 0.9], lit: 1 - bright, folk: 'some', sea: 'one' }), final = { noon: hour(58, 200, 1), low: hour(22, 262, 0.7), dusk: hour(3, 281, 0.1), after: [{ ...hour(-8, 290, 0), at: 2 }] }, facts = { hours: final };
  dayOf(facts);
  const t = atHour(11), places = [{ key: 'the-cay', facts, turn: 0 }, { key: 'home-village', facts: { hours: turnedBy(facts.hours, 170) }, turn: -170 }], was = places.map((p) => lightAt(p.facts.hours, t)), turning = new Turning(facts.hours, t, final), far = (a, b) => Math.max(...a.sun.map((v, i) => Math.abs(v - b.sun[i])), ...a.sunLight.map((v, i) => Math.abs(v - b.sunLight[i])));
  let on = turning.step(0, places, 0.4), last = places.map((p) => lightAt(p.facts.hours, t));
  last.forEach((h, i) => assert.ok(far(h, was[i]) < 1e-6, 'it begins with the very light there was'));
  last = places.map((p) => lightAt(p.facts.hours, 0.4));
  last.forEach((h, i) => assert.ok(far(h, was[i]) < 1e-6, 'whatever hour the clock says'));
  let steps = 0;
  for (; on; steps++) {
    on = turning.step(0.1, places, 0.4);
    const now = places.map((p) => lightAt(p.facts.hours, 0.4));
    now.forEach((h, i) => assert.ok(far(h, last[i]) < 0.01, `step ${steps}: ${far(h, last[i])}`));
    last = now;
  }
  assert.ok(steps > 590 && steps < 610);
  assert.ok(far(last[0], lightAt(final, 0.4)) < 1e-9 && far(last[1], lightAt(turnedBy(final, 170), 0.4)) < 1e-9, 'and ends with the clock\u2019s own');
});
