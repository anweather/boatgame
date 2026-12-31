// What the page tells of a visit (page/went.js) and of what somebody says (page/told.js), held to what the server takes (../server/hears.mjs): nobody is counted twice, whoever comes in further on is not said to have done what came before, a slow second is a slow second, and no name, party or address is in anything sent.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { stagesIn, Stages, Went } from './page/went.js';
import { hearing, leaves, told } from './page/told.js';
import * as server from '../server/hears.mjs';

const plays = (w, seconds, rate = 60, from = w.clock ?? 0) => {
  for (let i = 0; i <= seconds * rate; i++) w.frame((w.clock = from + (i * 1000) / rate));
}, summed = (...messages) => {
  const all = {};
  for (const m of messages) for (const [k, n] of server.wentOf({ t: 'went', ...m })) all[k] = (all[k] ?? 0) + n;
  return Object.fromEntries(Object.entries(all).filter(([, n]) => n));
};
const none = new Set();

test('the page and the server know the same stages', () => assert.deepEqual(Stages, server.Stages));

test('a visit told three times is one person, where they stand last', () => {
  const w = new Went({ phone: true });
  w.sees(none, false);
  plays(w, 70);
  w.sees(new Set(['raft']), true);
  const first = w.tells();
  assert.equal(w.tells(), null);
  plays(w, 130);
  w.sees(new Set(['raft', 'cast off']), true);
  const second = w.tells();
  plays(w, 5);
  const third = w.tells(), all = summed(first, second, third);
  assert.equal(all['reached/woke/phone alone/0'], 1);
  assert.equal(all['reached/raft/phone friends/1'], 1);
  assert.equal(all['reached/cast off/phone friends/3'], 1);
  assert.deepEqual(Object.entries(all).filter(([k]) => k.startsWith('stopped/') || k.startsWith('long/')), [['stopped/cast off/phone friends', 1], ['long/phone friends/3', 1]]);
  assert.ok(Math.abs(all['played/phone'] - 205) <= 1);
  assert.equal(all['played slowly/phone'], undefined);
});

test('who wakes aboard a friend\'s raft did not make it, and is where she is', () => {
  const w = new Went();
  w.sees(new Set(['raft', 'cast off']), true);
  plays(w, 2);
  w.sees(new Set(['raft', 'cast off', 'squall']), true);
  const all = summed(w.tells());
  assert.deepEqual(Object.keys(all).filter((k) => /reached|came|stopped/.test(k)).sort(), ['came/cast off', 'reached/squall/computer friends/0', 'reached/woke/computer friends/0', 'stopped/squall/computer friends']);
});

test('the same window read anew goes on with the same visit; one that told nothing begins one', () => {
  const w = new Went();
  assert.equal(w.kept(), null);
  w.sees(new Set(['raft']), false);
  plays(w, 61);
  const first = w.tells(), again = new Went({ kept: JSON.parse(JSON.stringify(w.kept())) });
  again.sees(new Set(['raft', 'cast off']), false);
  plays(again, 3);
  const all = summed(first, again.tells());
  assert.equal(all['reached/woke/computer alone/0'], 1);
  assert.equal(all['reached/cast off/computer alone/1'], 1);
  assert.equal(all['stopped/raft/computer alone'], undefined);
  assert.equal(all['stopped/cast off/computer alone'], 1);
  for (const bad of [{}, { met: 'x' }, { met: ['woke'], at: 'moon' }]) assert.equal(new Went({ kept: bad }).at, 'woke');
});

test('seconds under thirty frames are counted, thirty itself is not slow, and a page put away does not count', () => {
  const w = new Went();
  plays(w, 10, 20);
  assert.ok(Math.abs(w.slow - 10) < 1.1, `${w.slow}`);
  w.rests();
  plays(w, 10, 30, 900000);
  assert.ok(Math.abs(w.slow - 10) < 1.1 && Math.abs(w.played - 20) < 2.2, `${w.slow} of ${w.played}`);
  assert.ok(server.wentOf({ t: 'went', ...w.tells() }));
});

test('where one stands is read from the walk, and a walk half begun gives nothing', () => {
  assert.deepEqual([...stagesIn({})], []);
  const body = { stands: true, swims: false, at: [0, 1, 0] }, toldAt = Array(12).fill(0);
  assert.deepEqual([...stagesIn({ key: 'the-cay', body, voyage: { on: 'raft', row: [40, 0, 0], crossing: { told: toldAt }, morning: { whole: true, mastless: true } } })], ['raft', 'cast off', 'squall']);
  assert.deepEqual([...stagesIn({ key: 'the-cay', body, voyage: { on: 'raft', row: [3, 0, 0], crossing: { told: toldAt }, morning: { whole: true } } })], ['raft']);
  assert.deepEqual([...stagesIn({ key: 'home-village', body, life: { all: [{ talk: 1, last: [2, 1, 0] }] } })], ['ashore', 'met']);
  assert.deepEqual([...stagesIn({ key: 'home-village', body, life: { all: [{ talk: 1, last: [20, 1, 0] }, { last: null, talk: 1 }] } })], ['ashore']);
});

test('what is said goes to the server as it takes it, and a server that does not answer is said', async (t) => {
  const sent = [], answers = (ok, body = {}) => (globalThis.fetch = async (at, how) => (sent.push([at, how?.body && JSON.parse(how.body)]), { ok, json: async () => body }));
  const real = globalThis.fetch;
  t.after(() => (globalThis.fetch = real));
  answers(true, { hears: true });
  assert.equal(await hearing('/boat/'), true);
  assert.equal(await told({ face: 'So so', words: 'x'.repeat(400), where: 'village', after: 'met', minutes: 9, people: 2, phone: true, version: '01234567', name: 'Mia' }, '/boat/'), true);
  assert.equal(sent[1][0], '/boat/heard');
  assert.deepEqual(server.toldOf(sent[1][1]), { face: 'so so', words: 'x'.repeat(300), where: 'village', after: 'met', minutes: 9, people: 2, phone: true, version: '01234567' });
  assert.ok(!JSON.stringify(sent[1][1]).includes('Mia'));
  leaves({ phone: true }, '/');
  assert.deepEqual(sent.at(-1), ['/heard', { t: 'went', phone: true }]);
  answers(false);
  assert.equal(await told({ words: 'x' }, '/'), false);
  globalThis.fetch = async () => Promise.reject(new Error('no line'));
  assert.equal(await told({ words: 'x' }, '/'), false);
  assert.equal(await hearing('/'), false);
});
