// The world page held: the page's questions read as they are meant, the way into the game named as the game names it, the page and its packing whole, and (where the maker has run) the passages, the islands and the answers as the game's code gives them.
import assert from 'node:assert/strict';
import { execFile } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { promisify } from 'node:util';
import { here, root } from './make.mjs';

const folder = mkdtempSync(join(tmpdir(), 'world-page-'));
writeFileSync(join(folder, 'package.json'), '{"type":"module"}');
for (const f of ['ask.js', 'going.js']) writeFileSync(join(folder, f), readFileSync(join(here, 'page', f)));
const { answers, read } = await import(join(folder, 'ask.js'));
const { bearing, Flags, going, goingToTown, Rows } = await import(join(folder, 'going.js'));

const code = (f) => readFileSync(join(root, 'unity/Assets/Boat/Scripts', f), 'utf8');
const places = [{ name: 'home', names: ['home'], x: 0, z: 0 }, { name: 'Rik', names: ['Rik', 'the bone city', 'bone city'], x: 9000, z: 0 }];
const isle = { key: 9, name: 'Tas', kind: 'Cloud jungle', biome: 'jungle', scale: 'Huge', form: 'Dome', sea: 'Open', peak: 200 };
const village = { id: 'village', name: 'a small village', home: 'hamlet', people: 'chalk', high: 14, cliff: 12, cliffTall: 30, x: 1, z: 2, parts: [] };
const made = { highest: 210, rock: 'basalt', sites: [village], cliffs: [{ tall: 30, x: 0, z: 0 }], lakes: [], gorge: { drop: 40, x: 5, z: 6 }, plants: ['tree fern'], animals: ['jaguar'], goods: ['resin'] };

test('a question is read into what is wanted, how many and near what', () => {
  const gorge = read('an island with a gorge near home', places);
  assert.equal(gorge.near.name, 'home');
  assert.deepEqual(gorge.wants, [[['gorge']]]);
  const falls = read('the nearest three with a fresh rockfall', places);
  assert.deepEqual([falls.most, falls.rockfall, falls.wants.length], [3, true, 0]);
  const cliff = read('a village on a cliff', places);
  assert.deepEqual([cliff.cliff, cliff.wants], [true, [[['village']]]]);
  assert.equal(read('a hill lake near the bone city', places).near.name, 'Rik');
  assert.equal(read('higher than 300 m', places).higher, 300);
  assert.equal(read('two islands with jaguars', places).most, 2);
});

test('an island answers by what is known of it, and only then', () => {
  const says = (q, m = made) => answers(read(q, places), isle, m);
  assert.equal(says('a big jungle with a gorge').length, 3);
  assert.equal(says('a village on a cliff')[0].at.site, village);
  assert.equal(says('a village on a cliff', { ...made, sites: [{ ...village, high: 2 }] }), null);
  assert.equal(says('a village on a cliff', { ...made, sites: [{ ...village, cliff: 300 }] }), null);
  const low = { ...made, sites: [{ ...village, high: 1 }] };
  assert.equal(answers({ ...read('a village on a cliff', places), under: true }, isle, low)[0].at.site.high, 1);
  assert.ok(says('a jaguar') && says('tree ferns') && says('a waterfall') && says('higher than 205 m'));
  assert.equal(says('higher than 300 m'), null);
  assert.equal(says('a gorge', undefined) && answers(read('a gorge', places), isle, undefined), null);
  assert.equal(says('a lighthouse'), null);
});

test('the way into the game is the game\'s own switches and rows', () => {
  const line = code('World/CommandLine.cs'), rows = ['Land/Castaway.cs', 'City/Game/SailToTheDoor.cs', 'Play/Sailor.cs', 'City/Game/CitiesInWorld.cs', 'City/Game/TownInWorld.cs', 'World/AllNew.cs'].map(code).join('\n');
  for (const f of Object.values(Flags)) assert.ok(line.includes(`"${f}"`) || rows.includes(`"${f}"`), f);
  for (const r of Object.values(Rows)) assert.ok(rows.includes(`"${r}"`), r);
  assert.ok(rows.includes('"Sail in to the " + theme + " city of seed " + seed'));
  assert.ok(rows.includes('"Go to the " + called'));
  const world = { seed: 1, around: 240000, dock: [0, 0], islands: [{ city: 'bone', name: 'Rik', x: 20000, z: 0 }] };
  assert.equal(going(world, world.islands[0]).row, 'Sail in to the bone city of seed 1');
  assert.match(going(world, { x: 0, z: 5000 }).row, /Go to the village.*north \(0°\) for 5\.0 km/);
  assert.match(going({ ...world, seed: 7 }, { x: 20000, z: 3000 }).start, /-sail-in bone:7/);
  assert.equal(goingToTown({ key: 'bone-landing' }).row, 'Go to the bone landing');
});

test('a bearing goes the short way round the world', () => {
  const way = bearing({ x: 116000, z: 0 }, { x: -122000, z: 0 }, 240000);
  assert.deepEqual([way.km, way.bearing], [2, 90]);
});

test('every kind of weather the game has is kept on the page', () => {
  const sky = join(root, 'unity/Assets/Boat/Scripts/Sky'), kept = readFileSync(join(here, 'Maker/Kept.xml'), 'utf8');
  const kinds = readdirSync(sky).filter((f) => f.endsWith('.cs')).flatMap((f) => [...readFileSync(join(sky, f), 'utf8').matchAll(/class (\w+) : WeatherKind/g)].map((m) => `${f.slice(0, -3)}/${m[1]}`));
  assert.ok(kinds.length > 10);
  assert.deepEqual([...kept.matchAll(/fullname="(\w+\/\w+)"/g)].map((m) => m[1]), kinds.sort());
});

test('the page asks nothing of anybody else and has no comment but the first', () => {
  for (const f of readdirSync(join(here, 'page'))) {
    const text = readFileSync(join(here, 'page', f), 'utf8');
    assert.doesNotMatch(text, /https?:\/\//, f);
    if (f.endsWith('.js')) assert.equal((text.match(/^\s*\/\//gm) ?? []).length, 1, f);
  }
  const door = readFileSync(join(here, 'Maker/Program.cs'), 'utf8'), worker = readFileSync(join(here, 'page/worker.js'), 'utf8');
  for (const [, name] of worker.matchAll(/game\.(\w+)\(/g)) assert.match(door, new RegExp(`static \\S+ ${name}\\(`), name);
});

const native = join(here, 'Native/bin/Release/net8.0/worldnative.dll'), data = join(here, 'build/data');
const ready = existsSync(native) && existsSync(join(data, 'valley.ground'));
const ask = async (...args) => (await promisify(execFile)('dotnet', [native, 'ask', '1', data, ...args.map(String)], { maxBuffer: 1e9 })).stdout.trim().split('\n').map((l) => JSON.parse(l));

test('the world, its lanes and its handed islands are all told', { skip: !ready }, async () => {
  const [w] = await ask('world');
  assert.ok(w.islands.length > 200 && w.islands.filter((i) => i.city).length === 5);
  assert.deepEqual(w.handed.map((h) => h.key).sort(), [1, 2, 3, 4, 5, 6]);
  assert.ok(w.towns.filter((t) => !t.village).length >= 10 && w.lanes.every((l) => l.way.length > 1));
  assert.ok(w.emptiest.off > 5000);
});

test('a passage is sailed by the game\'s sum, and the ship is quicker than the raft', { skip: !ready }, async () => {
  const [[raft], [ship]] = await Promise.all([0, 1].map((boat) => ask('passage', boat, 0, 160, 300, -8662, 8962)));
  assert.ok(ship.plain < raft.plain && ship.hurried <= ship.plain && raft.km > 10);
  assert.ok(raft.met.every((m) => m.minute <= raft.plain + 0.2 && m.minute >= 0));
  assert.ok(raft.passed.some((p) => p.key === 4));
});
