import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readMap, moduleOf, references, reachFindings, typesIn, cycles } from './modules.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..', '..');
const B = 'unity/Assets/Boat/';
const mapText = `module world uses
module sea uses world
module land uses world sea
module net uses world sea land
module tests uses *
Scripts/Sea/ sea
Scripts/Sea/World.cs world
Scripts/Land/ land
Scripts/Net/ net
Scripts/Net/Net*Test.cs tests
Shaders/ sea`;

const files = () => new Map([
  [B + 'Scripts/Sea/World.cs', 'public static class World { public const float Around = 1f; }'],
  [B + 'Scripts/Sea/Sea.cs', 'public class Sea : MonoBehaviour { public static Sea Instance; public struct Inner { } void Update() { Shader.SetGlobalFloat("_SeaLevel", World.Around); } }'],
  [B + 'Scripts/Land/Islands.cs', 'public class Islands : MonoBehaviour { static readonly int FireId = Shader.PropertyToID("_FireAt"); void Start() { var s = Sea.Instance; Shader.SetGlobalVector(FireId, v); } }'],
  [B + 'Scripts/Net/NetWorld.cs', 'public class NetWorld : NetworkBehaviour { void Spawned() { var i = Islands.Instance; } }'],
  [B + 'Scripts/Net/NetDockTest.cs', 'public class NetDockTest : MonoBehaviour { void Update() { var w = NetWorld.Instance; } }'],
  [B + 'Scripts/Sea/Shaders/Sea.shader', 'Shader "Boat/Sea" { HLSLPROGRAM\nfloat4 _FireAt;\nfloat _SeaLevel;\nENDHLSL }'],
]);

test('a file is in the module of its longest row, a * standing for any run of a name', () => {
  const map = readMap(mapText);
  assert.equal(moduleOf(B + 'Scripts/Sea/World.cs', map), 'world');
  assert.equal(moduleOf(B + 'Scripts/Sea/Sky.cs', map), 'sea');
  assert.equal(moduleOf(B + 'Scripts/Net/NetDockTest.cs', map), 'tests');
  assert.equal(moduleOf(B + 'Scripts/Net/NetWorld.cs', map), 'net');
  assert.equal(moduleOf(B + 'Scripts/Play/Sailor.cs', map), '');
  assert.equal(moduleOf('tools/work/lint.mjs', map), null);
  assert.throws(() => readMap('module a uses b'));
  assert.throws(() => readMap('module a uses\nScripts/X/ b'));
});

test('types and shader globals are followed across modules, not a name in a comment, a string, a member or a nested type', () => {
  const f = files();
  f.set(B + 'Scripts/Sea/Wake.cs', 'public class Wake : MonoBehaviour { // Islands\n string s = "Islands"; float Islands() => 1f; Inner x; void Update() { Islands(); } }');
  const { refs } = references(f, readMap(mapText));
  const seen = refs.map((r) => `${r.path.split('/').pop()} ${r.kind}:${r.target} ${r.from}>${r.to}`).sort();
  assert.deepEqual(seen, [
    'Islands.cs type:Sea land>sea',
    'NetDockTest.cs type:NetWorld tests>net',
    'NetWorld.cs type:Islands net>land',
    'Sea.cs type:World sea>world',
    'Sea.shader global:_FireAt sea>land',
  ]);
  assert.deepEqual([...typesIn('public class A { struct B { } } enum C { D }')].sort(), ['A', 'C']);
});

test('a reach added across the map fails the lint; one taken out lowers the count of old ones', () => {
  const f = files();
  const known = 'Scripts/Sea/Shaders/Sea.shader global:_FireAt  1  sea>land\n';
  const before = reachFindings(f, mapText, known);
  assert.deepEqual([before.errors.length, before.old], [0, 1]);
  f.set(B + 'Scripts/Sea/Sea.cs', f.get(B + 'Scripts/Sea/Sea.cs').replace('void Update() {', 'void Update() { var isles = Islands.Instance;'));
  const added = reachFindings(f, mapText, known);
  assert.equal(added.errors.length, 1);
  assert.match(added.errors[0], /Scripts\/Sea\/Sea\.cs:1: module: sea reaches land \(type Islands\)/);
  const g = files();
  g.set(B + 'Scripts/Sea/Shaders/Sea.shader', g.get(B + 'Scripts/Sea/Shaders/Sea.shader').replace('float4 _FireAt;\n', ''));
  const taken = reachFindings(g, mapText, known);
  assert.deepEqual([taken.errors.length, taken.old, taken.gone], [0, 0, ['Scripts/Sea/Shaders/Sea.shader global:_FireAt']]);
});

test('a known reach used once more than its line holds fails the lint; one used less is a note', () => {
  const f = files();
  f.set(B + 'Scripts/Sea/Sea.cs', f.get(B + 'Scripts/Sea/Sea.cs').replace('void Update() {', 'void Update() { var isles = Islands.Instance;'));
  const known = 'Scripts/Sea/Sea.cs type:Islands  1  sea>land\nScripts/Sea/Shaders/Sea.shader global:_FireAt  1  sea>land\n';
  const held = reachFindings(f, mapText, known);
  assert.deepEqual([held.errors.length, held.notes.length, held.old], [0, 0, 2]);
  f.set(B + 'Scripts/Sea/Sea.cs', f.get(B + 'Scripts/Sea/Sea.cs').replace('var isles = Islands.Instance;', 'var isles = Islands.Instance; var more = Islands.Instance;'));
  const grown = reachFindings(f, mapText, known);
  assert.equal(grown.errors.length, 1);
  assert.match(grown.errors[0], /Scripts\/Sea\/Sea\.cs:1: module: sea reaches land \(type Islands\) 2 times, over the 1/);
  const fell = reachFindings(f, mapText, known.replace('type:Islands  1', 'type:Islands  3'));
  assert.deepEqual([fell.errors, fell.notes], [[], ['Scripts/Sea/Sea.cs type:Islands: 2 uses, 3 listed in tools/work/modules-known.txt (the curator lowers it)']]);
});

test('the cycles are the knots of modules that reach each other', () => {
  const edges = new Map([['a', new Set(['b'])], ['b', new Set(['c'])], ['c', new Set(['a'])], ['d', new Set(['a'])]]);
  assert.deepEqual(cycles(edges, ['a', 'b', 'c', 'd']), [['a', 'b', 'c']]);
});

test('the kept map holds every game file and the tip has no reach that is not listed', () => {
  const map = readMap(readFileSync(path.join(root, 'tools', 'work', 'modules.txt'), 'utf8'));
  const list = execFileSync('git', ['-C', root, 'ls-files', B + 'Scripts', B + 'Editor', B + 'Shaders'], { encoding: 'utf8' }).split('\n').filter((p) => /\.(cs|shader|hlsl|compute)$/.test(p));
  const f = new Map(list.map((p) => [p, readFileSync(path.join(root, p), 'utf8')]));
  assert.deepEqual(list.filter((p) => !moduleOf(p, map)), []);
  const r = reachFindings(f, readFileSync(path.join(root, 'tools', 'work', 'modules.txt'), 'utf8'), readFileSync(path.join(root, 'tools', 'work', 'modules-known.txt'), 'utf8'));
  assert.deepEqual(r.errors, []);
  assert.ok(r.old > 0);
});
