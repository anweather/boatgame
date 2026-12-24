// The build's licences.txt (licences.mjs): what the game holds is named in it, each with its author, licence and text, and a package, a version, a font, a sound or a DLL added without a row is red.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { root } from '../lib/machine.mjs';
import { gameShape } from '../lib/updates.mjs';
import { faultsOf, fileName, gameHolds, licencesText, partsIn, putIn, unnamedIn } from './licences.mjs';

const parts = partsIn(), holds = gameHolds();
const read = (f) => readFileSync(path.join(root, f), 'utf8');
const also = (key, thing) => faultsOf(parts, { ...holds, [key]: [...holds[key], thing] });

test('everything of others the game holds today has its row, its licence and its text', () => {
  assert.deepEqual(faultsOf(parts, holds), []);
});

test('every program of a real build is somebody\'s', () => {
  assert.deepEqual(unnamedIn(parts, [...gameShape().map((g) => g.file), 'BoatLauncher.exe', 'Boat_Data/Managed/Chem.Land.dll']), []);
  assert.deepEqual(unnamedIn(parts, ['Boat_Data/Managed/DOTween.dll', 'Boat_Data/Managed/UnityEngine.TestRunner.dll', 'Boat_Data/StreamingAssets/patches.json']), ['Boat_Data/Managed/DOTween.dll', 'Boat_Data/Managed/UnityEngine.TestRunner.dll']);
});

test('what is added without a row is red', () => {
  assert.match(also('packages', { name: 'com.unity.cinemachine', version: '3.1.0' }).join(), /package com\.unity\.cinemachine 3\.1\.0 has no row/);
  assert.match(also('nugets', { name: 'Serilog', version: '4.0.0' }).join(), /launcher package Serilog 4\.0\.0 has no row/);
  const font = also('assets', 'unity/Assets/Resources/Lettering/reef.ttf');
  assert.match(font.join(), /the font reef has no reef-OFL\.txt/);
  assert.match(font.join(), /the font reef is not in the credits/);
  assert.match(also('assets', 'unity/Assets/Boat/Fonts/reef.otf').join(), /no row says whose it is/);
  assert.match(also('assets', 'unity/Assets/Resources/Music/tune.ogg').join(), /tune\.ogg: no row says whose it is/);
});

test('a package made new, taken out, or another Unity asks for its licence again', () => {
  const newer = { ...holds, packages: holds.packages.map((p) => (p.name === 'com.unity.burst' ? { ...p, version: '1.9.0' } : p)) };
  assert.match(faultsOf(parts, newer).join(), /com\.unity\.burst is 1\.9\.0, its row and its licence are 1\.8\.31's/);
  assert.match(faultsOf(parts, { ...holds, packages: holds.packages.filter((p) => p.name !== 'com.unity.timeline') }).join(), /com\.unity\.timeline is not in the game any more/);
  assert.match(faultsOf(parts, { ...holds, engine: '6000.3.99f1' }).join(), /Unity is 6000\.3\.99f1/);
  assert.match(faultsOf(parts, { ...holds, framework: 'net11.0' }).join(), /net11\.0/);
});

test('the file names each author, and holds each licence\'s own words once', () => {
  const text = licencesText();
  for (const p of parts.filter((q) => !q.ours && !q.notInTheBuild)) assert.ok(text.includes(p.name) && text.includes(p.by), p.name);
  for (const words of ['Copyright (c) 2007 James Newton-King', 'Copyright © 2024 Velopack Ltd.', 'Copyright (c) .NET Foundation and Contributors', 'Copyright (c) 2020 Epic Games, Inc.', 'Copyright 2001-2023 Xiph.Org', 'Mono (Unity Fork), 6000.3.27f1 | MIT', 'Reserved Font Name "Josefin Sans"', 'MICROSOFT SOFTWARE LICENSE TERMS']) assert.ok(text.includes(words), words);
  for (const licence of ['Unity Companion License ("License")', 'Unity Package Distribution License ("License")', 'CC0 1.0 Universal']) assert.equal(text.split(licence).length, 2, licence);
  const notes = parts.flatMap((p) => p.credits ?? []).map(read).join('\n');
  const recordings = [...notes.matchAll(/https:\/\/(?:freesound\.org|archive\.org|commons\.wikimedia\.org)\/\S+/g)].map((m) => m[0]);
  assert.ok(recordings.length > 250);
  for (const r of recordings) assert.ok(text.includes(r), r);
  assert.doesNotMatch(notes, /" by ,/, 'a recording without its author');
});

test('a Mac\'s file names the Mac\'s player and not what only Windows has', () => {
  const text = licencesText(root, 'darwin');
  assert.match(text, /Platform: +macOS/);
  assert.doesNotMatch(text, /MICROSOFT SOFTWARE LICENSE TERMS|Velopack Ltd/);
});

test('the build is given the file, the release refuses one without it', () => {
  const folder = mkdtempSync(path.join(tmpdir(), 'licences-'));
  try {
    mkdirSync(path.join(folder, 'Boat_Data', 'Managed'), { recursive: true });
    writeFileSync(path.join(folder, 'Boat_Data', 'Managed', 'Strange.dll'), '');
    const { faults, parts: named } = putIn(folder, { platform: 'win32' });
    assert.deepEqual(faults, ['Boat_Data/Managed/Strange.dll is in the build and no row names it']);
    assert.ok(named > 25);
    assert.match(readFileSync(path.join(folder, fileName), 'utf8'), /^BOAT: WHOSE WORK IS IN IT\r\n/);
  } finally { rmSync(folder, { recursive: true, force: true }); }
  assert.match(read('tools/make/build.mjs'), /writeStamp\(here\.folder, stamp\);\n[\s\S]*^ {2}console\.log\(said\(putIn\(here\.folder\)\)\);$/m);
  assert.match(read('tools/make/release.mjs'), /if \(!existsSync\(path\.join\(build, licencesFile\)\)\) checked\.refusals\.push/);
});
