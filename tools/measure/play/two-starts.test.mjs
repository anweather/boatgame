import test from 'node:test';
import assert from 'node:assert/strict';
import { metIn, partsOf, saveIn, table } from './two-starts.mjs';

const moves = 'START one can move 9.5 s after the click: the engine 1.5, the scene 4.0, the cay solid 3.0 later, let go 1.0 after that';

test('a mark is kept at the first look that finds it', () => {
  const met = metIn('Mono path', 0.4);
  metIn(`Mono path\n${moves}\n`, 9.6, met);
  metIn(`Mono path\n${moves}\nISLAND RAISED High (grown home): made in 4 s\n`, 20.2, met);
  assert.equal(met['the log begins'], 0.4);
  assert.equal(met['one can move'], 9.6);
  assert.equal(met['home stands'], 20.2);
  assert.equal(met["the village's shade is known"], undefined);
});

test('the shade read from its file is known too', () => {
  assert.equal(metIn('SHADE of the village: what the sun meets first is known for its whole path, read from its file', 3)["the village's shade is known"], 3);
});

test('what the start says of itself, and nothing where nobody moved', () => {
  assert.equal(partsOf(`x\n${moves}\n`), 'the engine 1.5, the scene 4.0, the cay solid 3.0 later, let go 1.0 after that');
  assert.equal(partsOf('x'), null);
});

test('the table says never for what did not come', () => {
  const said = table([{ name: 'A first', met: { 'one can move': 9.61 } }, { name: 'A second', met: {} }]).split('\n');
  assert.match(said[0], /A first\s+A second/);
  assert.match(said.find((l) => l.startsWith('one can move')), /9\.6 s\s+never/);
});

test('a start from a save tells when one is where one was, in the old build and the new', () => {
  const old = metIn('SAVE continued on launch\nSAVE loaded\nSAVE patches read for 14 things\n', 41);
  assert.equal(old['one is put where one was'], 41);
  const now = metIn('SAVE opens where one was: (40, 3.1, 210), on foot\n', 1.2);
  assert.equal(now['the save is read'], 1.2);
  assert.equal(now['one is put where one was'], undefined);
  assert.match(table([{ name: 'A first', met: old }], true), /one is put where one was\s+41\.0 s/);
  assert.doesNotMatch(table([{ name: 'A first', met: old }]), /where one was/);
});

test('a folder is told to hold a save by its names', () => {
  for (const name of ['save.json', 'save.bak', 'kept.json', 'kept.2.json', 'before.3.json']) assert.ok(saveIn(['settings.txt', name]), name);
  assert.ok(!saveIn(['settings.txt', 'save.newer.json']));
});
