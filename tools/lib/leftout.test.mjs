// The voices' library for ARM chips is taken out of an x64 build and out of no other, and nothing else goes with it; stand-in builds.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { armFolder, chipOf, leaveOutArm } from './leftout.mjs';
import { licencesText, strangers } from './licences.mjs';
import { gameShape, root } from './updates.mjs';

const plugins = path.join('Boat_Data', 'Plugins', 'x86_64');

function exeFor(machine) {
  const exe = Buffer.alloc(256);
  exe.write('MZ', 0, 'latin1');
  exe.writeUInt32LE(128, 60);
  exe.write('PE\0\0', 128, 'latin1');
  exe.writeUInt16LE(machine, 132);
  return exe;
}

function build(t, exe, extra = []) {
  const folder = mkdtempSync(path.join(os.tmpdir(), 'boat-leftout-'));
  t.after(() => rmSync(folder, { recursive: true, force: true }));
  const files = [[armFolder, 'VivoxNative.dll'], [armFolder, 'vivoxsdk.dll'], [plugins, 'VivoxNative.dll'], [plugins, 'vivoxsdk.dll'], [plugins, 'lib_burst_generated.dll'], ...extra];
  for (const [at, name] of files) {
    mkdirSync(path.join(folder, at), { recursive: true });
    writeFileSync(path.join(folder, at, name), Buffer.alloc(1024));
  }
  writeFileSync(path.join(folder, 'Boat.exe'), exe);
  return folder;
}

test('an x64 build loses the ARM library and its empty folder, and says so', (t) => {
  const folder = build(t, exeFor(0x8664));
  assert.match(leaveOutArm(folder), /^left out: the voices' library for ARM chips, .* MB/);
  assert.equal(existsSync(path.join(folder, armFolder)), false);
  for (const name of ['VivoxNative.dll', 'vivoxsdk.dll', 'lib_burst_generated.dll']) assert.ok(existsSync(path.join(folder, plugins, name)), name);
  assert.match(leaveOutArm(folder), /nothing to leave out/);
});

test('another file in the same folder stays', (t) => {
  const folder = build(t, exeFor(0x8664), [[armFolder, 'another.dll']]);
  leaveOutArm(folder);
  assert.ok(existsSync(path.join(folder, armFolder, 'another.dll')));
  assert.equal(existsSync(path.join(folder, armFolder, 'vivoxsdk.dll')), false);
});

test('a build for ARM, or one whose program cannot be read, keeps it', (t) => {
  for (const [exe, chip] of [[exeFor(0xaa64), 'ARM64'], [Buffer.from('not a program'), 'unknown']]) {
    const folder = build(t, exe);
    assert.equal(chipOf(path.join(folder, 'Boat.exe')), chip);
    assert.match(leaveOutArm(folder), /left in/);
    assert.ok(existsSync(path.join(folder, armFolder, 'vivoxsdk.dll')));
  }
});

test('the two files are the ones a real build held, and licences.txt still names their package', () => {
  const held = gameShape().map((f) => f.file).filter((f) => /ARM64/.test(f)).map((f) => path.basename(f)).sort();
  assert.deepEqual(held, ['VivoxNative.dll', 'vivoxsdk.dll']);
  assert.match(licencesText(root), /com\.unity\.services\.vivox|Vivox/);
  assert.deepEqual(strangers(root, held), []);
  assert.match(readFileSync(path.join(root, 'tools', 'make', 'build.mjs'), 'utf8'), /leaveOutArm\(here\.folder\)/);
});
