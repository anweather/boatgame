// The folder the three cities are walked from: each start file says switches the game has, one city each, and a city's files never lie where a release would take them.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { root } from '../lib/machine.mjs';
import { Cities, caveLines, cloudLines, copied, flagsOf, startOf } from './three-cities.mjs';

const world = (file) => readFileSync(path.join(root, 'unity', 'Assets', 'Boat', 'Scripts', 'World', file), 'utf8');

test('every switch of a start file is a switch of the game, and each city has its own', () => {
  const known = world('CommandLine.cs'), cities = world('CitySwitches.cs'), own = Cities.map((c) => c.flag);
  for (const c of Cities) {
    for (const flag of flagsOf(c).filter((w) => w.startsWith('-') && w !== '-not')) assert.ok(known.includes(`new("${flag}"`), flag);
    assert.ok(cities.includes(`"${c.flag}"`), c.flag);
  }
  assert.equal(new Set(own).size, 3);
});

test('a start file keeps its own save and its own log, in Windows\' lines', () => {
  const said = startOf(Cities[0], ['-start-hour', '21']);
  assert.match(said, /Boat\.exe" -aboard -city-above-the-clouds -new-game -day-minutes 96 -start-hour 21 -not first-day-waits -save-folder "%~dp0save clouds" -logFile "%~dp0save clouds\\walk\.log"\r\n$/);
  assert.ok(!/[^\r]\n/.test(said));
});

test('the files a city reads are the ones the game asks for', () => {
  const asked = ['City/Game/Hollow/HollowInWorld.cs', 'City/Game/Hollow/WaysInWorld.cs', 'City/Game/Deep/DeepInWorld.cs', 'City/Game/Deep/DeepFolkKept.cs'].map((f) => readFileSync(path.join(root, 'unity', 'Assets', 'Boat', 'Scripts', f), 'utf8')).join('\n');
  for (const f of Cities.flatMap((c) => c.files)
    .filter((f) => !f.file.startsWith('peak-'))) assert.ok(asked.includes(`"${f.file}"`), f.file);
});

test('the way up reads the town and every stop on its way, and begins in the first city', () => {
  const stops = Cities.find((c) => c.name === 'way-up');
  assert.deepEqual(stops.files.map((f) => f.file).slice(0, 5), ['peak-hanging.town', 'peak-crown.town', 'peak-foot.town', 'peak-low-landing.town', 'peak-high-landing.town']);
  assert.ok(flagsOf(stops).join(' ').startsWith('-aboard -city-above-the-clouds -the-way-up '));
});

test('the copy of the build leaves out what the build has of towns and what no player needs', () => {
  assert.ok(copied('C:\\b\\Boat_Data\\level0'));
  for (const f of ['C:\\b\\Towns', 'C:\\b\\Towns\\hollow.town', '/b/Towns/x.town', 'C:\\b\\IslandCache\\1', 'C:\\b\\Boat_BurstDebugInformation_DoNotShip']) assert.ok(!copied(f), f);
});

test('the cave\'s scripted player stands at ten eyes, on the floor under each', () => {
  const lines = caveLines(JSON.parse(readFileSync(path.join(root, 'tools/dark-bench/hollow-views.json'), 'utf8')).views);
  assert.equal(lines.filter((l) => l.startsWith('shot ')).length, 10);
  assert.ok(lines.includes('at -105.4 30.00 -57.4'));
});

test('the scripted player above the clouds stands where the page\'s pictures were taken, looks where they look, and the hour only goes on', () => {
  const lines = cloudLines(JSON.parse(readFileSync(path.join(root, 'docs/design/studies/city-from-ground/quarters/peak/views.json'), 'utf8')).seen);
  const hours = lines.filter((l) => l.startsWith('hour ')).map((l) => Number(l.slice(5)));
  assert.deepEqual(hours, [...hours].sort((a, b) => a - b));
  assert.equal(lines.filter((l) => l.startsWith('shot ')).length, 16);
  assert.ok(lines.includes('at 141.5 4.08 92.4'));
  assert.ok(lines.includes('look 122 8.6 92.2'));
});
