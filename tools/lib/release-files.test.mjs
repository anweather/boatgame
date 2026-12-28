// What of a build's folder goes out to a player (release-files.mjs).
import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { test } from 'node:test';
import { goesOut, outgoing } from './release-files.mjs';

test('what a start or a hand left beside the game stays here, and the release\'s own islands go out', () => {
  for (const file of ['Boat.exe', 'licences.txt', 'terms.txt', 'Boat_Data/StreamingAssets/IslandCache/a.rock', 'Boat_Data\\StreamingAssets\\Paintings\\p.png', 'MonoBleedingEdge/etc/run.bat']) assert.ok(goesOut(file), file);
  for (const file of ['IslandCache', 'IslandCache/rock/a.rock', 'Towns\\stilt-quarter.town', 'CapTown/town.bin', 'Start in the bone city.bat', 'Play the game.cmd', '.tour-built', 'build-stamp.json', 'Boat_BurstDebugInformation_DoNotShip/a.txt', 'Boat_BackUpThisFolder_ButDontShipItWithYourGame', 'Boat_BackUpThisFolder_ButDontShipItWithYourGame/il2cppOutput/a.cpp'])
    assert.ok(!goesOut(file), file);
});

test('a folder\'s outgoing files are named from it, folders gone through', () => {
  const folder = mkdtempSync(path.join(tmpdir(), 'release-files-'));
  try {
    for (const f of ['Boat.exe', 'IslandCache/x.island', 'Boat_Data/StreamingAssets/IslandCache/y.rock', 'Towns/t.town', 'Try it.bat']) {
      mkdirSync(path.join(folder, path.dirname(f)), { recursive: true });
      writeFileSync(path.join(folder, f), '');
    }
    assert.deepEqual(outgoing(folder).sort(), ['Boat.exe', 'Boat_Data/StreamingAssets/IslandCache/y.rock']);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});
