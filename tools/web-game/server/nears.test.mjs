// How often one of a crowd hears another (nears.mjs), by itself and over the real server: a raft's own at every word, the nearest too, the rest of a dock less often, another place once a second; and whoever falls still is seen where they stopped, however far. Run: node --test tools/web-game/server/nears.test.mjs
import assert from 'node:assert/strict';
import test from 'node:test';
import { setTimeout as rest } from 'node:timers/promises';
import { WebSocket } from 'ws';
import './closing.testing.mjs';
import { farOf, gapsFor, movedOn, Nearest, Often, whereIn } from './nears.mjs';
import { RoomServer } from './room-server.mjs';

const her = (x, z) => [1, x * 1000, 0, z * 1000, ...Array(22).fill(0)], land = (x, z, place = 'home-village') => ({ place, at: [x, 1, z] }), aboard = (raft, at) => ({ place: 'the-cay', raft, aboard: [0, 0, 0, 0, 0, 0, 0, 0], ...(at ? { her: her(...at) } : {}) }), swims = (x, z, more = {}) => ({ place: 'the-cay', swims: [x * 100, z * 100, 0, 0], ...more });
const gaps = (own, ...others) => {
  const rafts = new Map(), seats = [own, ...others].map((s, i) => ({ peer: i, where: whereIn(s) }));
  for (const { where } of seats) if (where?.her) rafts.set(where.raft || where.owns, where.her);
  return [...gapsFor(seats[0], seats.slice(1), rafts)].sort((a, b) => a[0] - b[0]).map(([, g]) => g);
};

test('the raft one is on is heard at every word, one over the sea seldom, another place once a second', () => {
  assert.deepEqual(gaps(aboard(1, [0, 0]), aboard(1), aboard(2, [60, 0]), aboard(3, [300, 0]), aboard(4, [900, 0]), land(5, 5)), [Often.beside, Often.inSight, Often.there, Often.away, Often.away]);
  assert.deepEqual(gaps(aboard(1, [0, 0]), swims(3, 0), swims(2, 1, { raft: 1, by: [0, 0] })), [Often.beside, Often.beside]);
  assert.deepEqual(gaps({ ...land(0, 0), raft: 1, her: her(500, 500) }, aboard(1), { ...land(80, 0), raft: 1 }, aboard(2)), [Often.beside, Often.inSight, Often.away]);
  assert.deepEqual(gaps(land(0, 0), land(3, 0), land(60, 0), land(300, 0), land(1, 0, 'cap-landing')), [Often.beside, Often.inSight, Often.there, Often.away]);
});

test('in a crowd the nearest are heard at every word and the rest a few times a second', () => {
  const all = gaps(land(0, 0), ...Array.from({ length: 15 }, (_, i) => land(15 - i, 0)));
  assert.equal(all.filter((g) => g === Often.beside).length, Nearest);
  assert.deepEqual(all.slice(-Nearest), Array(Nearest).fill(Often.beside));
  assert.ok(all.slice(0, 10).every((g) => g === Often.inSight));
});

test('a step aboard, ashore or into another town is told at once', () => {
  const was = whereIn(land(0, 0));
  assert.equal(movedOn(was, whereIn(land(5, 0))), false);
  for (const is of [land(0, 0, 'cap-landing'), aboard(1), swims(0, 0), { ...land(0, 0), raft: 1 }]) assert.equal(movedOn(was, whereIn(is)), true);
});

test('rubbish is nobody\u2019s place, and nobody is made silent by it', () => {
  for (const no of [null, 3, {}, { at: 'x' }, { at: [1, 2, null] }, { swims: [1, 'a'] }, { place: 7, at: [1, 2] }]) assert.equal(whereIn(no), null, JSON.stringify(no));
  assert.equal(farOf(null, whereIn(land(1, 1)), new Map()), 0);
});

test('over the server: one far away comes once a second, and their last word always comes', { timeout: 20000 }, async () => {
  const server = new RoomServer({ mayCome: () => true }), port = await server.opens(0), { party } = await (await fetch(`http://127.0.0.1:${port}/party`, { method: 'POST' })).json(), all = [];
  for (const [i, s] of [land(0, 0), land(2, 0), land(9, 9, 'cap-landing')].entries()) {
    const w = new WebSocket(`ws://127.0.0.1:${port}/room`), one = { w, words: [], s };
    w.on('message', (d) => one.words.push(...[JSON.parse(d)].flat()));
    await new Promise((r) => w.on('open', r));
    w.send(JSON.stringify({ t: 'hello', party, key: String(i).repeat(32), rooms: [] }));
    w.send(JSON.stringify({ t: 'in', r: 'town', s }));
    while (!one.words.some((x) => x.t === 'all')) await rest(10);
    one.peer = one.words.find((x) => x.t === 'hi').peer;
    all.push(one);
  }
  await rest(600);
  const [own, near, far] = all, from = own.words.length;
  for (let n = 1; n <= 24; n++) {
    for (const o of [near, far]) o.w.send(JSON.stringify({ t: 'is', r: 'town', s: { ...o.s, n } }));
    await rest(80);
  }
  await rest(1300);
  const of = (o) => own.words.slice(from).filter((x) => x.t === 'is' && x.p === o.peer).map((x) => x.s.n);
  assert.ok(of(near).length >= 20 && of(far).length >= 2 && of(far).length <= 5, `${of(near).length} ${of(far)}`);
  assert.deepEqual([of(near).at(-1), of(far).at(-1)], [24, 24]);
  all.forEach((o) => o.w.terminate());
  await server.closes();
});
