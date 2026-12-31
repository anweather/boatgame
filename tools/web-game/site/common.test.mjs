// What the common world's page says and decides, with no browser: who is there in words, a full one and the next, the hour that goes by the clock, which raft has room, and with whom one shares a first morning.
import assert from 'node:assert/strict';
import test from 'node:test';
import { hourAt, lineOf, roomyIn, Round, sharesMorning } from './page/common.js';

const there = (...names) => names.map((name) => ({ name })), aboard = (raft, me, her = false) => ({ said: { on: 'raft', raft, me, her: her ? [1] : null } });

test('one is told who is there, in words', () => {
  const say = (...names) => lineOf({ there: there(...names), n: 1 }, (n) => n === 'Foul');
  assert.equal(say('Mia'), 'Mia is there now.');
  assert.equal(say('Mia', 'Joe'), 'Mia and Joe are there now.');
  assert.equal(say('Mia', 'Joe', 'Ann', 'Bo', 'Cy'), 'Mia, Joe, Ann and 2 more are there now.');
  assert.equal(say('Mia', 'Foul'), 'Mia and somebody else are there now.');
  assert.equal(say(''), 'Somebody is there now.');
  assert.equal(say('', ''), '2 people are there now.');
  assert.match(say(), /^Nobody is there just now/);
  assert.match(lineOf({ there: [], n: 2, full: 1 }), /^The first world is full just now, so this is the second\./);
  assert.match(lineOf({ there: there('Mia'), n: 3, full: 2 }), /^The first 2 worlds are full just now, so this is the third\. Mia is there now\.$/);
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
  const full = [aboard(1, 11, true), aboard(1, 12), aboard(1, 13), aboard(1, 14)];
  assert.equal(roomyIn(full), null);
  assert.equal(roomyIn([...full, aboard(2, 21, true)]).said.raft, 2);
  assert.equal(roomyIn([aboard(2, 21, true), aboard(3, 31, true), aboard(3, 32)]).said.raft, 3);
  assert.equal(roomyIn([aboard(2, 21, true), aboard(3, 31, true), aboard(3, 32)], 2).said.raft, 2);
});

test('a first morning is shared with whoever lashes beside one, and not taken away by one who has sailed', () => {
  const s = (more) => ({ dawn: [40, 3, -1], place: 'the-cay', on: null, ...more });
  assert.equal(sharesMorning(s(), false, false), true);
  assert.equal(sharesMorning(s({ on: 'raft' }), false, false), false);
  assert.equal(sharesMorning(s(), true, false), false);
  assert.equal(sharesMorning(s({ on: 'raft' }), true, true), true);
  assert.equal(sharesMorning(s({ dawn: null }), false, true), false);
});
