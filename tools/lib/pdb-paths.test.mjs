// The place of its debug file taken out of a compiled file (pdb-paths.mjs): the name stays, the rest is nought, the length and every other byte as they were; one that holds no path is left alone.
import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { test } from 'node:test';
import { bareTheBuild, bared } from './pdb-paths.mjs';

const made = (pdb) => Buffer.concat([Buffer.from('MZ code and more'), Buffer.from('RSDS'), Buffer.alloc(20, 7), Buffer.from(pdb), Buffer.from([0]), Buffer.from('what follows')]);

test('the debug file keeps its name and loses its place, on either machine', () => {
  for (const [place, name] of [['C:\\Users\\Wilma\\boat\\unity\\Library\\Bee\\Boat.Sky.pdb', 'Boat.Sky.pdb'], ['/Users/wilma/boat/Boat.Sea.pdb', 'Boat.Sea.pdb']]) {
    const before = made(place), after = Buffer.from(before);
    assert.equal(bared(after), 1);
    assert.equal(after.length, before.length);
    assert.equal(after.toString('latin1').replaceAll('\0', ''), before.toString('latin1').replaceAll('\0', '').replace(place, name));
    assert.equal(bared(after), 0, 'a second time finds nothing');
  }
});

test('a mark that is no debug file\'s is left as it is', () => {
  const plain = Buffer.concat([Buffer.from('RSDS and then text with C:\\Users\\Wilma\\notes.txt'), Buffer.from([0])]), was = Buffer.from(plain);
  assert.equal(bared(plain), 0);
  assert.deepEqual(plain, was);
});

test('of a build only our own compiled files are changed', () => {
  const folder = mkdtempSync(path.join(tmpdir(), 'pdb-'));
  try {
    const managed = path.join(folder, 'Boat_Data', 'Managed');
    mkdirSync(managed, { recursive: true });
    for (const f of ['Boat.Sky.dll', 'Newtonsoft.Json.dll']) writeFileSync(path.join(managed, f), made('C:\\Users\\Wilma\\x.pdb'));
    assert.equal(bareTheBuild(folder), 1);
    assert.ok(!readFileSync(path.join(managed, 'Boat.Sky.dll')).includes('Wilma'));
    assert.ok(readFileSync(path.join(managed, 'Newtonsoft.Json.dll')).includes('Wilma'));
  } finally { rmSync(folder, { recursive: true, force: true }); }
});
