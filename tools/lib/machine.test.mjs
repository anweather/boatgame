// The machine module's places on each platform (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import path from 'node:path';
import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { machine, stalePsoLibrary, psoLargest, refuseUserSaves, withOwnSaves, toolSaves, here, noBuildHere, normalGame, oldGame, gamePlayed, playing, saysWhichGame, startGame, playersFolderListing, listingChanges } from './machine.mjs';

test('on Windows the build is Boat.exe under Builds/Windows and the saves under LocalLow', () => {
  const m = machine('win32', 'C:\\Users\\a', 'C:\\work\\boatgame');
  assert.equal(m.menu, 'Boat/Build Windows');
  assert.equal(m.game, 'C:\\work\\boatgame\\unity\\Builds\\Windows\\Boat.exe');
  assert.equal(m.userSaves, 'C:\\Users\\a\\AppData\\LocalLow\\anweather\\Boat');
  assert.deepEqual(m.settings, { kind: 'registry', key: 'HKCU\\Software\\anweather\\Boat' });
  assert.equal(m.processName, 'Boat.exe');
  assert.equal(m.gameTemp, 'C:\\Users\\a\\AppData\\Local\\Temp\\anweather\\Boat');
});

test('a Direct3D 12 pipeline library born under another build, or too large, is stale (T95)', () => {
  assert.equal(stalePsoLibrary({ exists: false, size: 0, marker: null, build: 'b' }), false);
  assert.equal(stalePsoLibrary({ exists: true, size: 2_700_000, marker: 'b', build: 'b' }), false);
  assert.equal(stalePsoLibrary({ exists: true, size: 2_700_000, marker: 'a', build: 'b' }), true);
  assert.equal(stalePsoLibrary({ exists: true, size: 2_700_000, marker: null, build: 'b' }), true);
  assert.equal(stalePsoLibrary({ exists: true, size: psoLargest + 1, marker: 'b', build: 'b' }), true);
  assert.equal(stalePsoLibrary({ exists: true, size: 10, marker: 'b', build: null }), true);
});

test('on the Mac the build is the app under Builds/Mac and the saves under Application Support', () => {
  const m = machine('darwin', '/Users/a', '/work/boatgame', 'PlayerSettings:\n  companyName: Someone\n  productName: Boat\n  applicationIdentifier:\n    Android: com.a.b\n    Standalone: com.Some.boat\n    iPhone: com.c.d\n');
  assert.equal(m.menu, 'Boat/Build Mac');
  assert.equal(m.game, '/work/boatgame/unity/Builds/Mac/Boat.app/Contents/MacOS/Boat');
  assert.equal(m.userSaves, '/Users/a/Library/Application Support/Someone/Boat');
  assert.deepEqual(m.settings, { kind: 'defaults', domain: 'com.Some.boat' });
});

test('the game has its own company and bundle identifier, not the Unity template\'s (B45)', () => {
  const m = machine('darwin', '/Users/a');
  assert.equal(m.settings.domain, 'com.anweather.boat');
  assert.equal(m.userSaves, '/Users/a/Library/Application Support/anweather/Boat');
});

test('the tour keeps its lines in the PC\'s files on Windows and in the Mac\'s own on the Mac', () => {
  const pc = machine('win32', 'C:\\Users\\a', 'C:\\work\\boatgame');
  assert.equal(pc.tour, 'C:\\work\\boatgame\\tools\\check\\tour.txt');
  assert.equal(pc.tourQuick, 'C:\\work\\boatgame\\tools\\check\\tour-quick.txt');
  const mac = machine('darwin', '/Users/a', '/work/boatgame', '');
  assert.equal(mac.tour, '/work/boatgame/tools/check/tour.mac.txt');
  assert.equal(mac.tourQuick, '/work/boatgame/tools/check/tour-quick.mac.txt');
});

test('a machine with no build says so', () => {
  assert.throws(() => machine('linux', '/home/a', '/work'), /no builds for linux/);
});

test("a tool's game is given a folder of its own, never the player's (T73)", { skip: noBuildHere }, () => {
  const given = withOwnSaves(['-aboard'], 'machine-test');
  assert.deepEqual(given.slice(0, 2), ['-aboard', '-save-folder']);
  assert.equal(given[2], path.join(toolSaves, 'machine-test'));
  assert.deepEqual(withOwnSaves(['-save-folder', given[2]]), ['-save-folder', given[2]]);
  assert.throws(() => withOwnSaves(['-save-folder', here.userSaves]), /the player's own save folder/);
  assert.throws(() => refuseUserSaves(path.join(here.userSaves, 'notes')), /the player's own save folder/);
  assert.equal(refuseUserSaves(toolSaves), toolSaves);
  rmSync(given[2], { recursive: true, force: true });
});

test("a folder's listing is its names, sizes and times, and says what changed (T74)", () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'listing-'));
  try {
    mkdirSync(path.join(dir, 'Unity'));
    writeFileSync(path.join(dir, 'save.json'), '{}');
    const before = playersFolderListing(dir);
    assert.match(before[0], /^save\.json\t2\t\d{4}-/);
    assert.equal(before[1], 'Unity/');
    assert.deepEqual(listingChanges(before, playersFolderListing(dir)), []);
    writeFileSync(path.join(dir, 'Unity', 'a.txt'), 'x');
    assert.deepEqual(listingChanges(before, playersFolderListing(dir)).map((l) => l.split('\t')[0]), ['+ Unity/a.txt']);
  } finally {
    rmSync(dir, { recursive: true, force: true });
  }
});

test('a build is started with a word on which game, and a tool that means the old one says so unless it was asked for the other (D66)', () => {
  assert.deepEqual(playing(oldGame, ['-aboard'], []), ['-nothing-new', '-aboard']);
  assert.deepEqual(playing(oldGame, ['-aboard', normalGame], []), ['-aboard', '-all-new']);
  assert.deepEqual(playing(oldGame, ['-aboard'], ['-all-new']), ['-aboard'], 'BOAT_GAME_ARGS may say it');
  assert.equal(gamePlayed([], []), 'the game of before');
  assert.equal(gamePlayed([normalGame, '-not', 'people'], []), 'everything new with -not people');
  assert.equal(gamePlayed(['-people'], []), 'the game of before with -people');
  assert.equal(saysWhichGame(['-people']), false);
  assert.throws(() => startGame(['-aboard'], { game: process.execPath, saves: 'test' }), /which game/);
});
