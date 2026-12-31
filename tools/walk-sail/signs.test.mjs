// The word under a sign: there until the sign has been used three times, said again for a moment when one asks, kept in the browser; every sign has a word and a picture, and no two pictures are the same for two meanings.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Says } from '../walk-page/page/says.js';

globalThis.innerWidth = 390;
const { readFileSync, mkdtempSync, writeFileSync, copyFileSync } = await import('node:fs'), { join } = await import('node:path'), { tmpdir } = await import('node:os'), { pathToFileURL, fileURLToPath } = await import('node:url');
const here = fileURLToPath(new URL('.', import.meta.url)), folder = mkdtempSync(join(tmpdir(), 'signs-'));
for (const f of ['signs.js', 'ring.js']) copyFileSync(join(here, 'page', f), join(folder, f));
copyFileSync(join(here, '../walk-page/page/says.js'), join(folder, 'says.js'));
writeFileSync(join(folder, 'package.json'), '{"type":"module"}');
const { Enough, Learnt, signAt, Stays } = await import(pathToFileURL(join(folder, 'signs.js')).href), { Marks } = await import(pathToFileURL(join(folder, 'ring.js')).href);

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
  assert.deepEqual([...drawn.values()].filter((ks) => ks.length > 1).map((ks) => ks.join(' ')), ['finger hooks', 'lowers storms', 'hand wave'], 'the same thing done, said more closely');
});
