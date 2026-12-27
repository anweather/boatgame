import { test } from 'node:test';
import assert from 'node:assert/strict';
import { baseFindings, readBases, stateIn } from './bases.mjs';
import { readMap } from './modules.mjs';

const B = 'unity/Assets/Boat/Scripts/';
const map = readMap(`module world uses
module faces uses world
module land uses world faces
module sea uses world faces
module sky uses world faces
module tests uses *
Scripts/World/ world
Scripts/Faces/ faces
Scripts/Land/ land
Scripts/Sea/ sea
Scripts/Sky/ sky
Scripts/Sea/Tests/ tests`);
const list = `base world World/ lines 6 users 3
world Clock.cs the clock
world Folder.cs what the clock stands on
base faces Faces/ lines 4 handed
faces Bell.cs handed:Rung the dock's bell`;
const game = () => new Map([
  [B + 'World/Clock.cs', 'public static class Clock { public static double Now => Folder.At; }\n'],
  [B + 'World/Folder.cs', 'public static class Folder { public const double At = 1.0; }\n'],
  [B + 'Faces/Bell.cs', 'public static class Bell { public static System.Action Rung; }\n'],
  [B + 'Land/Hut.cs', 'class Hut { double At() => Clock.Now; }\n'],
  [B + 'Sea/Wave.cs', 'class Wave { double At() => Clock.Now; }\n'],
  [B + 'Sky/Cloud.cs', 'class Cloud { double At() => Clock.Now; }\n'],
]);
const said = (files, text = list) => baseFindings(files, map, text).errors;

test('a base whose files are listed, short and used by three holds, and what only it uses counts by its users', () => {
  assert.deepEqual(said(game()), []);
  assert.deepEqual(baseFindings(game(), map, list).counts[0], { module: 'world', files: 2, lines: 2, most: 6 });
});

test('a new file in the base fails and is told where to go', () => {
  const g = game().set(B + 'World/Lamp.cs', 'public static class Lamp { }\n');
  assert.match(said(g)[0], /Lamp\.cs: base: a new file in world.*Scripts\/Faces\//);
});

test('a base over its lines fails', () => {
  const g = game();
  g.set(B + 'World/Folder.cs', g.get(B + 'World/Folder.cs') + '\n'.repeat(6));
  assert.match(said(g)[0], /8 lines, over the 6/);
});

test('a type only two modules use fails and names them, tests not counted', () => {
  const g = game();
  g.delete(B + 'Sky/Cloud.cs');
  g.set(B + 'Sea/Tests/WaveTests.cs', 'class WaveTests { double At() => Clock.Now; }\n');
  assert.deepEqual(said(g).map((e) => e.split(': a thing')[0]), [`${B}World/Clock.cs: base: only land and sea use it`, `${B}World/Folder.cs: base: only land and sea use it`]);
});

test('a type read through its shader is used by who includes it', () => {
  const g = game().set(B + 'World/Steps.cs', 'public static class Steps { }\n');
  const text = list + '\nworld Steps.cs the steps';
  assert.match(said(g, text)[0], /Steps\.cs: base: no module uses it/);
  for (const m of ['Land', 'Sea', 'Sky']) g.set(`${B}${m}/Shaders/A.shader`, '#include "../../World/Shaders/Steps.hlsl"\n');
  assert.deepEqual(said(g, text), []);
});

test('a face may keep what is handed in and nothing else', () => {
  const g = game();
  g.set(B + 'Faces/Bell.cs', 'public static class Bell { public static System.Action Rung;\n static readonly System.Collections.Generic.List<int> heard = new();\n static int times; }\n');
  assert.deepEqual(said(g).map((e) => /base: (\w+) keeps/.exec(e)?.[1]), ['heard', 'times']);
  assert.deepEqual(stateIn('class A\n{\n    const int B = 1;\n    static readonly int[] table = { 1, 2 };\n    static readonly float[] kept = new float[8];\n}\n'), ['kept']);
});

test('a listed file that is gone, one with no reason, and a field no longer kept are said', () => {
  const g = game();
  g.set(B + 'Faces/Bell.cs', 'public static class Bell { }\n');
  const errors = said(g, list + '\nworld Gone.cs\n');
  assert.match(errors[0], /Gone\.cs is listed for world and not there/);
  assert.match(errors[1], /Gone\.cs has no reason/);
  assert.match(errors[2], /names Rung as handed in/);
});

test('a row that names no base or no file is refused', () => {
  assert.throws(() => readBases('sea Wave.cs why'), /a row is/);
  assert.throws(() => readBases('base world World/ users 3'), /a base is/);
});
