// The word under a sign: there until the sign has been used three times, said again for a moment when one asks, kept in the browser; every sign has a word and a picture, and no two pictures are the same for two meanings.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Says } from '../walk-page/page/says.js';

globalThis.innerWidth = 390;
const { readFileSync, mkdtempSync, writeFileSync, copyFileSync } = await import('node:fs'), { join } = await import('node:path'), { tmpdir } = await import('node:os'), { pathToFileURL, fileURLToPath } = await import('node:url');
const here = fileURLToPath(new URL('.', import.meta.url)), folder = mkdtempSync(join(tmpdir(), 'signs-'));
for (const f of ['signs.js', 'ring.js']) copyFileSync(join(here, 'page', f), join(folder, f));
for (const f of ['says.js', 'screen.js']) copyFileSync(join(here, '../walk-page/page', f), join(folder, f));
writeFileSync(join(folder, 'package.json'), '{"type":"module"}');
const { Enough, Learnt, learnt, listens, Long, Press, shown, signAt, Stays } = await import(pathToFileURL(join(folder, 'signs.js')).href), { Marks } = await import(pathToFileURL(join(folder, 'ring.js')).href);

const shelf = (was = {}) => ({ was, getItem: (k) => was[k] ?? null, setItem: (k, v) => void (was[k] = v) });

test('the word stays until the sign was used three times, and long after the page is closed', () => {
  const store = shelf(), l = new Learnt(store, () => 0);
  for (let i = 0; i < Enough; i++) {
    assert.equal(l.wordOf('tiller'), 'steer');
    l.used('tiller');
  }
  assert.equal(l.wordOf('tiller'), '');
  assert.equal(l.wordOf('oars'), 'row');
  assert.equal(new Learnt(store, () => 0).wordOf('tiller'), '');
});

test('who asks is told again, for a moment', () => {
  let now = 1000;
  const l = new Learnt(shelf({ 'signs used': '{"tiller":3}' }), () => now);
  assert.equal(l.wordOf('tiller'), '');
  l.asked('tiller');
  assert.equal(l.wordOf('tiller'), 'steer');
  now += Stays + 1;
  assert.equal(l.wordOf('tiller'), '');
});

test('a quick touch is a quick touch however late the page comes to it, and a long one is long', async () => {
  const late = () => new Promise((r) => setTimeout(r, Long + 50)), l = new Learnt(shelf({ 'signs used': '{"tiller":3}' }), () => 0);
  const quick = new Press('tiller', { timeStamp: 1000 }, l);
  await late();
  assert.equal(l.wordOf('tiller'), 'steer', 'held so long as far as the page knows');
  assert.equal(quick.ends({ timeStamp: 1060 }), false);
  assert.equal(l.wordOf('tiller'), '', 'and then it was only slow');
  const long = new Press('tiller', { timeStamp: 1000 }, l);
  assert.equal(long.ends({ timeStamp: 1000 + Long }), true);
  assert.equal(l.wordOf('tiller'), 'steer', 'said though its clock had not rung');
});

test('on a page that is slow three quick touches on a sign are three uses, and the fourth still does what it stands for', async () => {
  const on = new EventTarget(), did = [], view = { id: 'view', dispatchEvent: (e) => did.push(e.type) }, late = () => new Promise((r) => setTimeout(r, Long + 50));
  Object.assign(on, { document: {}, innerWidth: 390, innerHeight: 844, PointerEvent: class extends Event {} });
  const sends = (type, at) => {
    const e = new Event(type);
    for (const [k, v] of Object.entries({ target: view, timeStamp: at, pointerId: 1, clientX: 100, clientY: 100 })) Object.defineProperty(e, k, { value: v });
    on.dispatchEvent(e);
  };
  learnt.all = {};
  learnt.again.clear();
  const says = () => [{ mark: 'tiller', at: [100, 100] }];
  shown.add(says);
  listens(on);
  for (let i = 0; i < Enough; i++) {
    sends('pointerdown', 1000 * i);
    await late();
    sends('pointerup', 1000 * i + 60);
  }
  assert.equal(learnt.wordOf('tiller'), '');
  assert.deepEqual(did, []);
  sends('pointerdown', 9000);
  await late();
  sends('pointerup', 9060);
  assert.deepEqual(did, ['pointerdown', 'pointerup']);
  sends('pointerdown', 10000);
  sends('pointerup', 10000 + Long);
  assert.deepEqual(did, ['pointerdown', 'pointerup'], 'a long one only asks');
  assert.equal(learnt.wordOf('tiller'), 'steer');
  shown.delete(says);
});

test('a memory that is broken or refuses says every word', () => {
  for (const was of ['x', '[1]', '{"tiller":"3","nothing":9,"oars":-4}']) assert.equal(new Learnt(shelf({ 'signs used': was })).wordOf('tiller'), 'steer');
  const l = new Learnt({ getItem: () => { throw new Error('no'); }, setItem: () => { throw new Error('no'); } });
  l.used('tiller');
  assert.equal(l.wordOf('tiller'), 'steer');
});

test('a finger is on the sign nearest to it, or on none', () => {
  const all = new Set([() => [{ mark: 'oars', at: [100, 100] }, { mark: 'sail', at: [130, 100] }], () => []]);
  assert.equal(signAt(104, 100, 46, all).mark, 'oars');
  assert.equal(signAt(126, 100, 46, all).mark, 'sail');
  assert.equal(signAt(300, 300, 46, all), null);
});

test('every picture has a word, and a word of its own unless the thing is the same', () => {
  const Same = { mouse: 'finger', plus: 'puts', helm: 'tiller', eye: null, points: null };
  for (const k of Object.keys(Marks)) if (k !== 'points') assert.ok(Says.signs[k], `${k} has no word`);
  const by = new Map();
  for (const [k, word] of Object.entries(Says.signs)) by.set(word, [...(by.get(word) ?? []), k]);
  for (const [word, ks] of by) if (ks.length > 1) assert.ok(ks.some((k) => ks.includes(Same[k])), `${word}: ${ks}`);
  const drawn = new Map();
  for (const [k, picture] of Object.entries(Marks)) drawn.set(picture, [...(drawn.get(picture) ?? []), k]);
  assert.deepEqual([...drawn.values()].filter((ks) => ks.length > 1).map((ks) => ks.join(' ')), []);
});
