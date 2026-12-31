// The rules of a party with no socket (parties.mjs, limits.mjs): codes, who hears whom, a seat kept for a minute, a party gone after an hour, and the counting of what is too much.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Addresses, Bucket, Limits, neighbourhood } from './limits.mjs';
import { isCode, isLeft, isRoom, newCode, Parties, peerOf, Signs } from './parties.mjs';

const Second = 1000, Hour = 3600 * Second, key = (n) => n.toString(16).padStart(32, '0');

function begun(limits = {}, now = 0) {
  const told = [], ended = [], parties = new Parties({ limits: { ...Limits, ...limits }, now, tell: (line, word, seat, room) => told.push([line, JSON.parse(word ?? parties.wordOf(seat, room))]), ends: (line, why) => ended.push([line, why]) });
  const heard = (line) => told.splice(0).filter(([l]) => l === line).map(([, w]) => w);
  return { parties, told, ended, heard };
}

test('a code is six signs that cannot be mixed up, and hardly ever the same twice', () => {
  assert.ok(![...'015280BSZOILUG'].some((c) => Signs.includes(c)));
  const all = new Set(Array.from({ length: 20000 }, newCode));
  assert.ok(all.size > 19985);
  assert.ok([...all].every(isCode));
  for (const no of ['K7QM4', 'K7QM4XX', 'K7QM4O', 'k7qm4x', 7, null, ['K', '7', 'Q', 'M', '4', 'X']]) assert.equal(isCode(no), false);
  for (const no of ['', 'A', '../x', 'a b', '<b>', 'a'.repeat(49), '__proto__', {}]) assert.equal(isRoom(no), false);
});

test('two parties with rooms of one name never hear each other', () => {
  const { parties, told } = begun(), [a, b] = [parties.makes(0).code, parties.makes(0).code];
  const one = parties.sits(a, key(1), 'a1', [], 0).seat, two = parties.sits(a, key(2), 'a2', [], 0).seat, far = parties.sits(b, key(1), 'b1', [], 0).seat;
  for (const s of [one, two, far]) parties.enters(s, 'town', '{}');
  assert.notEqual(one.peer, far.peer);
  told.length = 0;
  parties.says(one, 'town', '{"at":1}');
  assert.deepEqual(told, [['a2', { t: 'is', r: 'town', p: one.peer, s: { at: 1 } }]]);
});

test('who drops is missed after the silence, not before, and comes back as the same one', () => {
  const { parties, heard } = begun(), { code } = parties.makes(0), one = parties.sits(code, key(1), 'one', [], 0).seat, two = parties.sits(code, key(2), 'two', [], 0).seat;
  parties.enters(one, 'town', '{"at":1}');
  parties.enters(two, 'town', '{}');
  heard('');
  parties.dropped(one, 'one');
  parties.hears(two, 4000);
  parties.looks(4400);
  assert.deepEqual(heard('two'), []);
  parties.looks(4500);
  assert.deepEqual(heard('two'), [{ t: 'left', r: 'town', p: one.peer }]);
  const back = parties.sits(code, key(1), 'again', ['town'], 50000).seat;
  assert.equal(back, one);
  assert.deepEqual(heard('two'), [{ t: 'is', r: 'town', p: one.peer, s: { at: 1 } }]);
});

test('a full party keeps the seat of who dropped for a minute, then gives it away', () => {
  const { parties } = begun({ seats: 2 }), { code } = parties.makes(0), one = parties.sits(code, key(1), 'one', [], 0).seat, two = parties.sits(code, key(2), 'two', [], 0).seat;
  parties.dropped(one, 'one');
  parties.hears(two, 59000);
  parties.looks(59000);
  assert.equal(parties.sits(code, key(3), 'three', [], 59000).why, 'full');
  parties.looks(60000);
  assert.ok(parties.sits(code, key(3), 'three', [], 60000).seat);
  assert.equal(parties.sits(code, key(1), 'one', [], 60001).why, 'full');
});

test('one secret in two windows: the later has the seat, the earlier is told', () => {
  const { parties, ended } = begun(), { code } = parties.makes(0), seat = parties.sits(code, key(1), 'old', [], 0).seat;
  assert.equal(parties.sits(code, key(1), 'new', [], 5).seat, seat);
  assert.deepEqual(ended, [['old', 'taken']]);
  parties.goes(seat, 'old', 6);
  assert.equal(seat.line, 'new');
  assert.equal(parties.counts().there, 1);
});

test('a party is gone an hour after the last has left; an unknown code opens nothing on a server older than an hour', () => {
  const { parties } = begun(), { code } = parties.makes(2 * Hour), one = parties.sits(code, key(1), 'one', [], 2 * Hour).seat;
  parties.goes(one, 'one', 3 * Hour);
  parties.looks(4 * Hour - 1);
  assert.equal(parties.all.size, 1);
  parties.looks(4 * Hour);
  assert.equal(parties.all.size, 0);
  assert.equal(parties.sits(code, key(1), 'one', [], 4 * Hour).why, 'gone');
});

test('after a server began again the old codes open once more and the same secret is the same one', () => {
  const before = begun(), { code } = before.parties.makes(0), was = before.parties.sits(code, key(1), 'x', [], 0).seat.peer, after = begun({}, 500);
  assert.equal(after.parties.sits(code, key(1), 'y', ['town'], 900).seat.peer, was);
  assert.equal(was, peerOf(code, key(1)));
  assert.ok(!was.includes(key(1)));
});

test('what two leave in the village is told to all and found by who comes when they have gone, the newest ten, and not faster than one can carry', () => {
  const { parties, heard } = begun(), { code } = parties.makes(0), one = parties.sits(code, key(1), 'one', [], 0).seat, two = parties.sits(code, key(2), 'two', [], 0).seat;
  assert.equal(parties.keeps(one, [3, 6], 20 * Second), true);
  assert.deepEqual(heard('two'), [{ t: 'kept', all: [[3, 6]], many: 1 }]);
  assert.equal(parties.keeps(two, [6, -1], 21 * Second), false);
  for (let i = 2; i <= 14; i++) parties.keeps(one, [i % 8, -1], i * 20 * Second);
  parties.goes(one, 'one', 300 * Second);
  parties.goes(two, 'two', 300 * Second);
  const { party } = parties.sits(code, key(3), 'three', [], 400 * Second).seat;
  assert.deepEqual([party.kept.length, party.keptMany, party.kept.at(-1)], [Limits.kept, 14, [6, -1]]);
  for (const no of [[1], [16, 0], [-1, 2], [0.5, 1], 'ab', null, [1, 2, 5]]) assert.equal(isLeft(no), false);
});

test('no more parties than may be, and no more rooms than one can be in', () => {
  const { parties } = begun({ parties: 3, rooms: 2 }), codes = [1, 2, 3].map(() => parties.makes(0).code);
  assert.equal(parties.makes(0), null);
  assert.equal(parties.sits('K7QM4X', key(1), 'x', [], 0).why, 'gone');
  const { seat } = parties.sits(codes[0], key(1), 'x', [], 0);
  assert.deepEqual(['a', 'b', 'c', 'b'].map((r) => parties.enters(seat, r, '{}')), [true, true, false, true]);
});

test('a bucket gives what is in it and fills by the second', () => {
  const b = new Bucket({ most: 3, each: 2 }, 0);
  assert.deepEqual([1, 1, 1, 1].map((n) => b.takes(n, 0)), [true, true, true, false]);
  assert.equal(b.until(1, 0), 500);
  assert.equal(b.takes(1, 500), true);
  assert.equal(b.filled(1e6), 3);
});

test('an address is one house: IPv4 whole, IPv6 by its first half; and it is forgotten when it asks nothing', () => {
  assert.equal(neighbourhood('::ffff:10.1.2.3'), '10.1.2.3');
  assert.equal(neighbourhood('2001:db8:1:2:aaaa::1'), neighbourhood('2001:0db8:0001:0002:bbbb:cccc::9'));
  assert.notEqual(neighbourhood('2001:db8:1:3::1'), neighbourhood('2001:db8:1:2::1'));
  assert.equal(neighbourhood('::1'), '0:0:0:0');
  const all = new Addresses(Limits.perAddress), a = all.of('x', 0);
  a.comes.takes(5, 0);
  all.forgets(1000);
  assert.equal(all.all.size, 1);
  all.forgets(6000);
  assert.equal(all.all.size, 0);
});

test('a lantern hung at the caps is kept beside the masts and apart from them, and who never hangs one is told nothing of it', () => {
  const told = [], parties = new Parties({ limits: Limits, now: 0, tell: (line, m) => told.push(JSON.parse(m)), ends: () => {} }), party = parties.makes(0), seat = parties.sits(party.code, 'a'.repeat(32), 'one', [], 0);
  const one = seat.seat ?? seat;
  assert.ok(isLeft([2, -1, 1]) && isLeft([1, 2, 4]) && !isLeft([2, -1, 0]) && !isLeft([2, 16, 1]));
  parties.keeps(one, [3, 6], 20 * Second);
  assert.deepEqual(told.at(-1), { t: 'kept', all: [[3, 6]], many: 1 });
  parties.keeps(one, [2, -1, 1], 40 * Second);
  assert.deepEqual(told.at(-1), { t: 'kept', all: [[3, 6]], many: 1, lit: [[2, -1]], lits: 1 });
  parties.keeps(one, [4, 5, 2], 60 * Second);
  assert.deepEqual(told.at(-1), { t: 'kept', all: [[3, 6]], many: 1, lit: [[2, -1]], lits: 1, glass: [[4, 5]], glasses: 1 });
  parties.keeps(one, [4, 5, 3], 80 * Second);
  assert.deepEqual([told.at(-1).hung, told.at(-1).hungs, told.at(-1).glasses], [[[4, 5]], 1, 1]);
  parties.keeps(one, [1, 2, 4], 100 * Second);
  assert.deepEqual([told.at(-1).salt, told.at(-1).salts, told.at(-1).hungs], [[[1, 2]], 1, 1]);
  assert.equal(isLeft([4, 5, 5]), false);
});
