// The city compendium's guard's tests (C34, tools/work/cities.mjs): the repository's compendium holds every theme in the code, and a missing folder, a missing file, a voice that does not parse and a voice that lacks a key each fail.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { faults, faultsHere, files, folderOf, keys, kitsIn, themesIn, voiceFaults } from './cities.mjs';

const source = 'var chalk = T("chalk", "the chalk city", "downs", CityLayout.StreetAndPlots,\n var cone = T("cone", "the terraced cone", "cone",';
const voice = (over = {}) => JSON.stringify({ theme: 'chalk', name: 'the chalk city', rhythm: 'slow', greetings: ['a'], leaveTakings: ['a'], yes: ['a'], no: ['a'], thanks: ['a'], oaths: ['a'], sayings: Array(10).fill('a'), tics: ['a'], landmarks: ['a'], neverSaid: ['a'], ownWords: [{ word: 'a', meaning: 'b' }], ...over });
const whole = (except = []) => {
  const there = new Set(['docs/design/cities/chalk', 'docs/design/cities/cone']);
  for (const d of ['chalk', 'cone', '_template']) for (const f of files) there.add(`docs/design/cities/${d}/${f}`);
  for (const p of except) there.delete(p);
  return (p) => there.has(p);
};

test('the compendium in the repository holds every city theme in the code', () => {
  assert.deepEqual(faultsHere(), []);
});

test('the themes are read from the code by their ids', () => {
  assert.deepEqual(themesIn(source).map((t) => t.id), ['chalk', 'cone']);
});

test('a whole compendium has no faults', () => {
  const read = (p) => voice({ theme: p.split('/')[3] });
  assert.deepEqual(faults({ source, has: whole(), read }), []);
});

test('a theme with no folder fails', () => {
  const has = whole(['docs/design/cities/cone']);
  assert.deepEqual(faults({ source, has, read: (p) => voice({ theme: p.split('/')[3] }) }), ['docs/design/cities/cone: no folder for the terraced cone']);
});

test('a folder that lacks a file fails', () => {
  const has = whole(['docs/design/cities/chalk/voice.md']);
  assert.deepEqual(faults({ source, has, read: (p) => voice({ theme: p.split('/')[3] }) }), ['docs/design/cities/chalk/voice.md: missing']);
});

test('a voice that does not parse fails', () => {
  assert.match(voiceFaults('{ "theme": ', 'chalk')[0], /does not parse/);
});

test('a voice that lacks a key, or has fewer than ten sayings, fails', () => {
  for (const k of keys) {
    const v = JSON.parse(voice());
    delete v[k];
    assert.ok(voiceFaults(JSON.stringify(v), 'chalk').some((f) => f.includes(`lacks "${k}"`)), k);
  }
  assert.deepEqual(voiceFaults(voice({ sayings: ['one'] }), 'chalk'), ['voice.json has 1 sayings, fewer than ten']);
  assert.deepEqual(voiceFaults(voice({ ownWords: [{ word: 'a' }] }), 'chalk'), ['voice.json\'s "ownWords" is not a list of a word and its meaning']);
});

test('a voice filed under another theme fails', () => {
  assert.deepEqual(voiceFaults(voice(), 'cone'), ['voice.json\'s theme is "chalk", not "cone"']);
});

test('a folder is named by the city kit id, matched by the city name in words', () => {
  const kits = kitsIn(['const string Id = "salt";\n public static readonly KitCity City = new KitCity(Id, "salt", "city", "the white grid", "letters"']);
  assert.equal(folderOf({ id: 'grid', name: 'the white grid' }, kits), 'salt');
  assert.equal(folderOf({ id: 'chalk', name: 'the chalk city' }, kits), 'chalk');
  const src = 'T("grid", "the white grid", "salt",';
  const has = (p) => p !== 'docs/design/cities/salt';
  assert.deepEqual(faults({ source: src, kits, has, read: () => voice({ theme: 'salt' }) }), ['docs/design/cities/salt: no folder for the white grid']);
});
