// The sealed assemblies' rule (T111) and the cut assemblies' (R17), tools/work/rules/assemblies.mjs: the real code holds both; a game file outside the city naming the city's look fails the first, and a cut assembly's .asmdef with a package or without Boat.Analyzers, or a file of it outside its folder, fails the second.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { sealedFindings, cutFindings, pieceFindings } from './assemblies.mjs';

const look = 'unity/Assets/Boat/Scripts/City/Look/';
const files = (more) => new Map([
  [look + 'KitDrawn.cs', 'public static class KitDrawn { public static void Draw() { } }'],
  ['unity/Assets/Boat/Scripts/City/CityScene.cs', 'public class CityScene { void A() { KitDrawn.Draw(); } }'],
  ...more,
]);

test('the city\'s look is named only by the city\'s own code', () => {
  assert.deepEqual(sealedFindings(files([])).errors, []);
  const sea = 'unity/Assets/Boat/Scripts/Sea/Sea.cs';
  const r = sealedFindings(files([[sea, 'public class Sea {\n  void A() { KitDrawn.Draw(); }\n}']]));
  assert.equal(r.errors.length, 1);
  assert.match(r.errors[0], /^unity\/Assets\/Boat\/Scripts\/Sea\/Sea\.cs:2: assembly: names KitDrawn of Boat\.CityLook/);
});

test('the repository holds it', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const tracked = execFileSync('git', ['ls-files', 'unity/Assets/Boat'], { cwd: root, encoding: 'utf8' }).split('\n').filter((f) => f.endsWith('.cs'));
  const all = new Map(tracked.map((f) => [f, readFileSync(root + f, 'utf8')]));
  const r = sealedFindings(all);
  assert.deepEqual(r.errors, []);
  assert.ok(r.types >= 10, `${r.types} types found in the city's sealed assemblies`);
});

const mapText = `module world uses
module games uses world
module net uses world games
Scripts/World/ world
Scripts/Games/ games
Scripts/Net/ net
assembly Boat.World Scripts/World/ world
assembly Boat.Games Scripts/Games/ games
assembly Boat.Net Scripts/Net/ net`;
const asm = (name, refs) => JSON.stringify({ name, references: refs });
const code = new Map([
  ['unity/Assets/Boat/Scripts/World/Clock.cs', 'public static class Clock { }'],
  ['unity/Assets/Boat/Scripts/Games/Race.cs', 'public class Race { double t = Clock.Now; }'],
]);

test('a cut assembly is held to its row in the module map (R17)', () => {
  const good = new Map([
    ['unity/Assets/Boat/Scripts/World/Boat.World.asmdef', asm('Boat.World', ['Boat.Analyzers'])],
    ['unity/Assets/Boat/Scripts/Games/Boat.Games.asmdef', asm('Boat.Games', ['Boat.World', 'Boat.Analyzers'])],
  ]);
  const r = cutFindings(code, good, mapText);
  assert.deepEqual(r.errors, []);
  assert.deepEqual(r.cut, ['Boat.World', 'Boat.Games']);
  const netcode = new Map([...good, ['unity/Assets/Boat/Scripts/Games/Boat.Games.asmdef', asm('Boat.Games', ['Boat.World', 'Unity.Netcode.Runtime'])]]);
  const bad = cutFindings(code, netcode, mapText).errors;
  assert.equal(bad.length, 2);
  assert.match(bad[0], /references Unity\.Netcode\.Runtime, beyond what its row/);
  assert.match(bad[1], /does not reference Boat\.Analyzers/);
  const astray = new Map([...code, ['unity/Assets/Boat/Scripts/Games/Ledger.cs', 'public class Ledger { }']]);
  const rows = mapText.replace('Scripts/Games/ games', 'Scripts/Games/ games\nScripts/Games/Ledger.cs world');
  const moved = cutFindings(astray, good, rows).errors;
  assert.ok(moved.some((e) => /Games\/Ledger\.cs: assembly: of Boat\.World by tools\/work\/modules\.txt but outside its folder/.test(e)), moved.join('\n'));
});

test('the repository\'s cut assemblies hold their rows', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const tracked = execFileSync('git', ['ls-files', 'unity/Assets/Boat'], { cwd: root, encoding: 'utf8' }).split('\n');
  const cs = new Map(tracked.filter((f) => f.endsWith('.cs')).map((f) => [f, readFileSync(root + f, 'utf8')]));
  const defs = new Map(tracked.filter((f) => f.endsWith('.asmdef')).map((f) => [f, readFileSync(root + f, 'utf8')]));
  const r = cutFindings(cs, defs, readFileSync(root + 'tools/work/modules.txt', 'utf8'));
  assert.deepEqual(r.errors, []);
  for (const a of ['Boat.World', 'Boat.Games', 'Boat.Goals', 'Boat.Patches', 'Boat.Save', 'Boat.Talk']) assert.ok(r.cut.includes(a), `${a} is cut`);
});

test('the chemistry piece\'s assemblies each have their row and reference no more than it lets (I25)', () => {
  const rows = `module world uses
module chemistry uses
assembly Boat.World Scripts/World/ world
assembly Chem.Land -
assembly Chemistry - chemistry +Chem.Land`;
  const at = 'packages/com.anweather.chemistry-core/Runtime/';
  const good = new Map([[`${at}Land/Chem.Land.asmdef`, asm('Chem.Land', [])], [`${at}Chemistry.asmdef`, asm('Chemistry', ['Chem.Land'])]]);
  assert.deepEqual(pieceFindings(good, rows), { errors: [], named: ['Chem.Land', 'Chemistry'] });
  const reach = pieceFindings(new Map([...good, [`${at}Chemistry.asmdef`, asm('Chemistry', ['Chem.Land', 'Boat.World'])]]), rows).errors;
  assert.equal(reach.length, 1);
  assert.match(reach[0], /references Boat\.World, beyond what its row/);
  const unnamed = pieceFindings(new Map([...good, [`${at}Extra.asmdef`, asm('Chem.Extra', [])]]), rows).errors;
  assert.match(unnamed[0], /Chem\.Extra has no row in tools\/work\/modules\.txt/);
});

test('the repository\'s chemistry piece holds its rows', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const tracked = execFileSync('git', ['ls-files', '--cached', '--others', '--exclude-standard', 'packages/com.anweather.chemistry-core'], { cwd: root, encoding: 'utf8' }).split('\n');
  const defs = new Map(tracked.filter((f) => f.endsWith('.asmdef')).map((f) => [f, readFileSync(root + f, 'utf8')]));
  const r = pieceFindings(defs, readFileSync(root + 'tools/work/modules.txt', 'utf8'));
  assert.deepEqual(r.errors, []);
  assert.deepEqual(r.named.sort(), ['Chem.Land', 'Chemistry']);
});
