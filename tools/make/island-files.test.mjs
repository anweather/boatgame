// The first start's files put in the build (island-files.mjs), with a stand-in for the game: a script that writes what a new game would unless the build has it.
import test from 'node:test';
import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { cacheOf, citiesChosen, filesIn, firstIslandsKept, homeStands, islesIn, paintingsIn, paintingsOf, shapesIn, shipCities, shipIslandFiles, shipPaintings, shippedIn } from './island-files.mjs';

const standIn = `
const fs = require('fs'), path = require('path');
const [cache, shipped, kind] = process.argv.slice(1);
if (kind === 'crashes') process.exit(3);
const code = kind === 'names them anew' ? String(process.pid) : 'code';
const isle = path.join('0123456789abcdef', 'w1-near.island');
setTimeout(() => {
  if (kind === 'writes nothing') return;
  if (!fs.existsSync(path.join(shipped, isle))) {
    fs.mkdirSync(path.join(path.dirname(cache), '0123456789abcdef'), { recursive: true });
    fs.writeFileSync(path.join(path.dirname(cache), isle), 'an isle');
  }
  for (const what of ['ground', 'rock']) {
    const name = code + '-' + what + '.rock';
    if (fs.existsSync(path.join(shipped, name))) continue;
    if (kind === 'is late with one' && what === 'rock' && !fs.existsSync(path.join(shipped, code + '-ground.rock'))) continue;
    fs.mkdirSync(cache, { recursive: true });
    const part = path.join(cache, name + '.part');
    fs.writeFileSync(part, what);
    setTimeout(() => fs.renameSync(part, path.join(cache, name)), 150);
  }
}, 100);
setInterval(() => {}, 1000);
`;

function placed(t, kind) {
  const folder = mkdtempSync(path.join(tmpdir(), 'island-files-'));
  t.after(() => rmSync(folder, { recursive: true, force: true }));
  const cache = cacheOf(folder, 'win32'), shipped = shippedIn(folder, 'win32');
  return { cache, shipped, run: () => shipIslandFiles({ start: () => spawn(process.execPath, ['-e', standIn, cache, shipped, kind], { stdio: 'ignore' }), cache, shipped, quietMs: 400, mostMs: 2500 }) };
}

for (const kind of ['plays', 'is late with one']) test(`what a game that ${kind} wrote is in the build, and its last start writes nothing`, async (t) => {
  const { cache, shipped, run } = placed(t, kind);
  mkdirSync(cache, { recursive: true });
  writeFileSync(path.join(cache, 'mine.rock'), 'the player\'s');
  const { files } = await run();
  assert.deepEqual(files.map((f) => f.name), ['code-ground.rock', 'code-rock.rock', '0123456789abcdef/w1-near.island']);
  assert.deepEqual(filesIn(shipped).map((f) => f.name), ['0123456789abcdef', 'code-ground.rock', 'code-rock.rock']);
  assert.deepEqual(islesIn(shipped).map((f) => f.size), [7]);
  assert.deepEqual(filesIn(cache).map((f) => f.name), ['mine.rock']);
  assert.equal(readFileSync(path.join(cache, 'mine.rock'), 'utf8'), 'the player\'s');
});

for (const [kind, why] of [['names them anew', /still worked out 2/], ['crashes', /ended by itself/], ['writes nothing', /no whole files/]])
  test(`a game that ${kind} leaves the build with no files`, async (t) => {
    const { shipped, cache, run } = placed(t, kind);
    await assert.rejects(run(), why);
    assert.equal(existsSync(shipped), false);
    assert.equal(existsSync(cache), false);
  });

const painter = `
const fs = require('fs'), path = require('path');
const [kept, kind] = process.argv.slice(1), folder = path.join(kept, 'code');
if (kind === 'crashes') process.exit(3);
if (kind === 'paints') {
  fs.mkdirSync(folder, { recursive: true });
  for (const name of ['hull-tarred-8x4.paint', 'tones-timber-8x4.paint']) fs.writeFileSync(path.join(folder, name), name);
  fs.writeFileSync(path.join(folder, 'paintings.txt'), 'PAINTINGS 2 made');
}
setInterval(() => {}, 1000);
`;

function painted(t, kind) {
  const folder = mkdtempSync(path.join(tmpdir(), 'paintings-'));
  t.after(() => rmSync(folder, { recursive: true, force: true }));
  const kept = paintingsOf(cacheOf(folder, 'win32')), shipped = paintingsIn(shippedIn(folder, 'win32'));
  return { kept, shipped, run: () => shipPaintings({ start: () => spawn(process.execPath, ['-e', painter, kept, kind], { stdio: 'ignore' }), kept, shipped, mostMs: 2500 }) };
}

test('a Mac keeps them where Unity says the game keeps what is temporary, under its own name', () => {
  assert.equal(cacheOf('/builds', 'darwin', '/var/folders/x/T', 'com.somebody.boat'), path.join('/var/folders/x/T', 'com.somebody.boat', 'IslandCache', 'rock'));
});

test("every painting made is in the build, and the player's own are back where they were", async (t) => {
  const { kept, shipped, run } = painted(t, 'paints');
  mkdirSync(path.join(kept, 'mine'), { recursive: true });
  const { files } = await run();
  assert.deepEqual(files.map((f) => f.name), ['hull-tarred-8x4.paint', 'tones-timber-8x4.paint']);
  assert.deepEqual(filesIn(shipped).map((f) => f.name), ['hull-tarred-8x4.paint', 'tones-timber-8x4.paint']);
  assert.deepEqual(filesIn(kept).map((f) => f.name), ['mine']);
});

for (const [kind, why] of [['crashes', /ended by itself/], ['paints nothing', /no paintings/]])
  test(`a game that ${kind} leaves the build with no paintings`, async (t) => {
    const { shipped, kept, run } = painted(t, kind);
    await assert.rejects(run(), why);
    assert.equal(existsSync(shipped), false);
    assert.equal(existsSync(kept), false);
  });

const slowHome = `
const fs = require('fs'), path = require('path');
const [cache, shipped, log] = process.argv.slice(1);
const kept = (name) => {
  if (fs.existsSync(path.join(shipped, name))) return;
  fs.mkdirSync(cache, { recursive: true });
  fs.writeFileSync(path.join(cache, name), name);
};
kept('cay.rock');
setTimeout(() => { fs.writeFileSync(log, 'ISLAND RAISED High (grown home): made in 22 s'); kept('home.rock'); }, 1200);
setInterval(() => {}, 1000);
`;

test('the quiet after the cay stands is not taken for the end: home, made long after it, is in the build too', async (t) => {
  const folder = mkdtempSync(path.join(tmpdir(), 'island-files-'));
  t.after(() => rmSync(folder, { recursive: true, force: true }));
  const cache = cacheOf(folder, 'win32'), shipped = shippedIn(folder, 'win32'), log = path.join(folder, 'game.log');
  const start = () => { rmSync(log, { force: true }); return spawn(process.execPath, ['-e', slowHome, cache, shipped, log], { stdio: 'ignore' }); };
  const { files } = await shipIslandFiles({ start, cache, shipped, stands: () => homeStands(log), quietMs: 400, mostMs: 4000 });
  assert.deepEqual(files.map((f) => f.name), ['cay.rock', 'home.rock']);
});

test('the first islands are kept once the log says so', (t) => {
  const folder = mkdtempSync(path.join(tmpdir(), 'first-islands-')), log = path.join(folder, 'log');
  t.after(() => rmSync(folder, { recursive: true, force: true }));
  assert.equal(firstIslandsKept(log), false);
  writeFileSync(log, 'ISLAND RAISED High');
  assert.equal(firstIslandsKept(log), false);
  writeFileSync(log, 'ISLAND RAISED High\nISLANDS kept ahead: 537067520, 536936432, in 9.1 s');
  assert.equal(firstIslandsKept(log), true);
});

const city = `
const fs = require('fs'), path = require('path');
const [cache, name, kind] = process.argv.slice(1), kept = path.dirname(cache);
if (kind === 'crashes') process.exit(3);
const put = (at) => { fs.mkdirSync(path.dirname(at), { recursive: true }); fs.writeFileSync(at, name); };
put(path.join(kept, '0123456789abcdef', name + '.island'));
put(path.join(kept, 'paintings', 'code', 'cities', 'afar-' + name + '.bin'));
put(path.join(kept, 'stands-' + name));
setInterval(() => {}, 1000);
`;

test('each city\'s island and its far-off shapes are in the build, and a city that never stands leaves no shapes', async (t) => {
  const { cache, shipped } = placed(t, 'plays');
  const ship = (kind) => shipCities({ cities: ['chalk-1', 'stilt-26'], start: (name) => spawn(process.execPath, ['-e', city, cache, name, kind], { stdio: 'ignore' }), stands: (name) => existsSync(path.join(path.dirname(cache), `stands-${name}`)), cache, shipped, mostMs: 4000 });
  const { files } = await ship('plays');
  assert.equal(files.length, 4);
  assert.deepEqual(islesIn(shipped).map((f) => f.name), ['0123456789abcdef/chalk-1.island', '0123456789abcdef/stilt-26.island']);
  assert.deepEqual(filesIn(path.join(shapesIn(shipped), 'code')).map((f) => f.name), ['afar-chalk-1.bin', 'afar-stilt-26.bin']);
  await assert.rejects(ship('crashes'), /ended by itself/);
  assert.equal(existsSync(shapesIn(shipped)), false);
});

test('the cities are those handed out with the game', () => {
  assert.deepEqual(citiesChosen('nearest-home chalk\nbone/26/535363664/b378 553d 2\nchalk/1/536674352/d8a1 d054 0\n'), ['bone:26', 'chalk:1']);
});
