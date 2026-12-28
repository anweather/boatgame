// The city compendium's guard's tests (C34, K31, tools/work/cities.mjs): the repository's compendium holds every theme in the code, and a missing folder, a missing file (days.md too), a voice that does not parse, a voice that lacks a key, a days block that lacks a reason or a trade's place, and a murmur that lacks a number each fail.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { root } from '../lib/machine.mjs';
import { daysFaults, faults, faultsHere, files, isProposed, isVillage, jobs, murmurFaults, murmurNumbers, proposedFiles, reasons, themesFile, folderOf, keys, kitsIn, talkFaults, themesIn, villageFiles, voiceFaults } from './cities.mjs';

const source = 'var chalk = T("chalk", "the chalk city", "downs", CityLayout.StreetAndPlots,\n var cone = T("cone", "the terraced cone", "cone",';
const map = (ks) => Object.fromEntries(ks.map((k) => [k, 'a']));
const book = (ks) => Object.fromEntries(ks.map((k) => [k, ['a']]));
const talk = () => ({ token: 'a', nod: 'a', left: 'a', right: 'a', sides: 'hand', leg: 'a', legEnd: 'a', then: 'a', askAgain: 'a', jobs: map(['Fisher', 'Grower', 'Weaver', 'Boatwright', 'Gatherer', 'Cook', 'Elder', 'Child']), places: map(['market', 'quay', 'great', 'yard', 'well', 'gate', 'inn', 'sacred']), toward: map(['up', 'down', 'along']), by: map(['noon', 'dusk', 'market', 'days', 'none', 'soon']), whereILive: ['a'], arrive: ['a'], here: ['a'], wayFar: ['a'], unknown: ['a'], ask: ['a'], taken: ['a'], refused: ['a'], done: ['a'], never: ['a'], weather: book(['fair', 'windRising', 'storm', 'fog', 'calm', 'rain']), heard: book(['short', 'plenty']) });
const days = () => ({ cares: ['a', 'b', 'c'], trades: Object.fromEntries(jobs.map((j) => [j, [j === 'Child' ? 'a' : 'a@b|c']])), reasons: book(reasons), work: { a: ['a'] } });
const murmur = () => ({ ...Object.fromEntries(murmurNumbers.map((k) => [k, 0.2])), stress: 'first' });
const voice = (over = {}) => JSON.stringify({ theme: 'chalk', name: 'the chalk city', rhythm: 'slow', murmur: murmur(), greetings: ['a'], leaveTakings: ['a'], yes: ['a'], no: ['a'], thanks: ['a'], oaths: ['a'], sayings: Array(10).fill('a'), tics: ['a'], landmarks: ['a'], neverSaid: ['a'], ownWords: [{ word: 'a', meaning: 'b' }], talk: talk(), days: days(), ...over });
const whole = (except = []) => {
  const there = new Set(['docs/design/cities/chalk', 'docs/design/cities/cone']);
  for (const d of ['chalk', 'cone', '_template']) for (const f of files) there.add(`docs/design/cities/${d}/${f}`);
  for (const p of except) there.delete(p);
  return (p) => there.has(p);
};

test('the compendium in the repository holds every city theme in the code', () => {
  assert.deepEqual(faultsHere(), []);
});

test('the themes are read from the code by their ids, a constant id too', () => {
  assert.deepEqual(themesIn(source).map((t) => t.id), ['chalk', 'cone']);
  const consts = 'public const string Giant = "giant", Hulks = "hulks";\n var giant = T(Giant, "the city on the giant\'s back", "giant", CityLayout.Girths,\n var hulks = T(Hulks, "the city of lashed hulks", null,';
  assert.deepEqual(themesIn(consts).map((t) => t.id), ['giant', 'hulks']);
});

test('the code holds nine themes today', () => {
  assert.equal(themesIn(readFileSync(path.join(root, themesFile), 'utf8')).length, 9);
});

test('a whole compendium has no faults', () => {
  const read = (p) => voice({ theme: p.split('/')[3] });
  assert.deepEqual(faults({ source, has: whole(), read }), []);
});

test('a theme with no folder fails', () => {
  const has = whole(['docs/design/cities/cone']);
  assert.deepEqual(faults({ source, has, read: (p) => voice({ theme: p.split('/')[3] }) }), ['docs/design/cities/cone: no folder for the terraced cone']);
});

test('a village with a voice of its own needs its own files and no plan or kit (#1556)', () => {
  const there = new Set(['docs/design/cities/home', ...villageFiles.map((f) => `docs/design/cities/home/${f}`)]);
  const cities = whole();
  const has = (p) => there.has(p) || cities(p);
  const read = (p) => voice({ theme: p.split('/')[3] });
  assert.equal(isVillage(voice({ village: true })), true);
  assert.equal(isVillage(voice()), false);
  assert.deepEqual(faults({ source, villages: ['home'], has, read }), []);
  there.delete('docs/design/cities/home/days.md');
  assert.deepEqual(faults({ source, villages: ['home'], has, read }), ['docs/design/cities/home/days.md: missing']);
});

test('a city written before its code needs its people, its voice and its lines, and no plan or kit', () => {
  const there = new Set(['docs/design/cities/peak', ...proposedFiles.map((f) => `docs/design/cities/peak/${f}`)]), cities = whole(), has = (p) => there.has(p) || cities(p), read = (p) => voice({ theme: p.split('/')[3] });
  assert.equal(isProposed(voice({ proposed: true })), true);
  assert.equal(isProposed(voice()), false);
  assert.deepEqual(faults({ source, proposed: ['peak'], has, read }), []);
  there.delete('docs/design/cities/peak/says.txt');
  assert.deepEqual(faults({ source, proposed: ['peak'], has, read }), ['docs/design/cities/peak/says.txt: missing']);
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

test('a voice whose talk block lacks a frame fails (D50)', () => {
  assert.deepEqual(voiceFaults(voice(), 'chalk'), []);
  const t = talk();
  delete t.ask;
  delete t.weather.fog;
  delete t.by.soon;
  assert.deepEqual(talkFaults(t), ['voice.json\'s talk.by lacks "soon"', 'voice.json\'s talk.ask is not a list of words', 'voice.json\'s talk.weather.fog is not a list of words']);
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

test('a days block that lacks a reason, a trade without where it works or too few cares fails (K31)', () => {
  assert.deepEqual(daysFaults(days()), []);
  const d = days();
  delete d.reasons.owed;
  d.trades.Fisher = ['fisher'];
  d.cares = ['a'];
  assert.deepEqual(daysFaults(d), ['voice.json\'s days.cares is not a list of 3 or more', 'voice.json\'s days.trades.Fisher has a trade without "@" and where it works', 'voice.json\'s days.reasons.owed is not a list of words']);
});

test('a city without its days.md fails (K31)', () => {
  const read = (p) => voice({ theme: p.split('/')[3] });
  assert.deepEqual(faults({ source, has: whole(['docs/design/cities/cone/days.md']), read }), ['docs/design/cities/cone/days.md: missing']);
});

test('a murmur that lacks a number, has no length to a syllable or stresses nothing known fails', () => {
  assert.deepEqual(murmurFaults(murmur()), []);
  for (const k of murmurNumbers) {
    const m = murmur();
    delete m[k];
    assert.ok(murmurFaults(m).some((f) => f.includes(`murmur.${k}`)), k);
  }
  assert.ok(murmurFaults({ ...murmur(), syllable: 0 }).some((f) => f.includes('above nought')));
  assert.ok(murmurFaults({ ...murmur(), stress: 'middle' }).some((f) => f.includes('murmur.stress')));
});
