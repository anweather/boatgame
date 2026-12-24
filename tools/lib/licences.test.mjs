// licences.txt: every package the lock file brings into a player's build, the launcher's, the letters, the sounds and the figure are in it with a licence that lets us; and a release refuses a build that holds a program nobody named, an old file or none.
import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import test from 'node:test';
import { freeLicences, letters, licenceRefusals, licencesName, licencesText, lockOf, madeWith, packagesIn, parts, soundLines, sounds, strangers, unnamed } from './licences.mjs';
import { root } from './machine.mjs';
import { gameShape } from './updates.mjs';

const said = licencesText(root, { year: 2026 });

function build(programs, file = said) {
  const folder = mkdtempSync(path.join(tmpdir(), 'licences-'));
  mkdirSync(path.join(folder, 'Boat_Data', 'Managed'), { recursive: true });
  writeFileSync(path.join(folder, 'Boat.exe'), '');
  for (const p of programs) writeFileSync(path.join(folder, 'Boat_Data', 'Managed', p), '');
  if (file) writeFileSync(path.join(folder, licencesName), file);
  return folder;
}

function refusals(programs, file) {
  const folder = build(programs, file);
  try { return licenceRefusals(root, folder); } finally { rmSync(folder, { recursive: true, force: true }); }
}

test('every package of the lock file and the launcher is named, its licence read at the version we ship', () => {
  assert.deepEqual(unnamed(root), []);
  for (const p of parts(root)) assert.ok(said.includes(`${p.name}\n    version ${p.version},`), p.name);
});

test('every program of a real build belongs to a row or is ours', () => {
  const programs = gameShape().map((f) => f.file.split('/').pop()).filter((f) => /\.(dll|exe)$/.test(f));
  assert.ok(programs.length > 150);
  assert.deepEqual(strangers(root, programs), []);
});

test('a package new to the lock file, or moved to another version, is said by name', () => {
  const made = madeWith(root), [first] = packagesIn(lockOf(root)).filter((p) => made.packages[p.id]);
  const without = { ...made, packages: { ...made.packages } };
  delete without.packages[first.id];
  assert.match(unnamed(root, without).join('\n'), new RegExp(`${first.id} \\S+ is new in packages-lock.json`));
  const read = Object.fromEntries(parts(root).map((p) => [p.text, { version: p.version }]));
  read[first.id] = { version: '0.0.1' };
  assert.deepEqual(unnamed(root, made, read).length, 1);
  assert.match(unnamed(root, made, read)[0], /read at 0\.0\.1/);
});

test('a release refuses a build with a stranger in it, with no file, or with the file of another version', () => {
  assert.deepEqual(refusals(['Unity.Burst.dll', 'Boat.Sea.dll']), []);
  assert.match(refusals(['Somebody.Elses.dll']).join(), /in no row of tools\/licences\/made-with\.json: Somebody\.Elses\.dll/);
  assert.match(refusals([], null).join(), /has no licences\.txt/);
  const vivox = parts(root).find((p) => p.id === 'com.unity.services.vivox');
  assert.match(refusals([], said.replace(`version ${vivox.version},`, 'version 1.0.0,')).join(), /does not name com\.unity\.services\.vivox/);
});

test('every sound is one its maker gave to everybody, and none is left out', () => {
  const heard = sounds(root), urls = new Set(heard.map((s) => s.url));
  assert.ok(heard.length > 250);
  for (const s of heard) {
    assert.match(s.licence, freeLicences, `${s.url}: read its licence, and name it as that asks`);
    assert.ok(s.by, `${s.url} has no maker`);
  }
  for (const l of soundLines(root)) assert.ok(urls.has(/https?:\/\/\S+/.exec(l)[0]), l);
});

test('every letter kept has its maker, and all share one licence', () => {
  const kept = letters(root), files = readdirSync(path.join(root, 'unity', 'Assets', 'Resources', 'Lettering')).filter((f) => f.endsWith('.ttf'));
  assert.equal(kept.length, files.length);
  for (const l of kept) {
    assert.match(l.notice, /Copyright/);
    assert.ok(said.includes(l.notice), l.file);
  }
});

test('the file says what Unity asks for, the figure, and nothing of ours that is private', () => {
  assert.match(said, /Boat was made with Unity®\. Unity is a trademark/);
  assert.match(said, /Human Base Meshes\n {4}version 1\.4\.1, Blender Studio\n {4}CC0/);
  assert.match(said, /Velopack\n {4}version [\d.]+, Caelan Sayler/);
  assert.doesNotMatch(said, /C:\\Users|\/home\/|\/Users\//);
});
