import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readMap } from './modules.mjs';
import { readPlan, planReport, planText, assemblyOf } from './assembly-plan.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..', '..');
const B = 'unity/Assets/Boat/';
const map = readMap(`module world uses
module sea uses world
module land uses world sea
module net uses world sea land
module menu uses world land net
module tests uses *
Scripts/World/ world
Scripts/Sea/ sea
Scripts/Sea/Clock.cs world
Scripts/Land/ land
Scripts/Net/ net
Scripts/Net/Net*Test.cs tests
Scripts/Menu/ menu
Editor/Tests/ tests`);

const files = () => new Map([
  [B + 'Scripts/World/World.cs', 'public static class World { public const float Around = 1f; }'],
  [B + 'Scripts/Sea/Clock.cs', 'public static class Clock { public static float Now => World.Around; }'],
  [B + 'Scripts/Sea/Sea.cs', 'using Unity.Mathematics;\npublic class Sea : MonoBehaviour { public static Sea Instance; void Update() { var t = Clock.Now; var i = Islands.Instance; } }'],
  [B + 'Scripts/Land/Islands.cs', 'public class Islands : MonoBehaviour { public static Islands Instance; void Start() { var s = Sea.Instance; } }'],
  [B + 'Scripts/Net/NetWorld.cs', 'using Unity.Netcode;\npublic class NetWorld : NetworkBehaviour { void Spawned() { var i = Islands.Instance; var p = Pause.Open; } }'],
  [B + 'Scripts/Net/NetDockTest.cs', 'public class NetDockTest : MonoBehaviour { void Update() { var w = NetWorld.Instance; } }'],
  [B + 'Scripts/Menu/Pause.cs', 'public class Pause : MonoBehaviour { public static bool Open; void Update() { var n = NetWorld.Instance; } }'],
  [B + 'Editor/Tests/SeaTests.cs', 'using NUnit.Framework;\npublic class SeaTests { [Test] public void Floats() { var s = Sea.Instance; var d = NetDockTest.Instance; } }'],
]);

const planText1 = `assembly Boat.World Scripts/World/ world
assembly Boat.Sea Scripts/Sea/ sea
assembly Boat.Land Scripts/Land/ land
assembly Boat.Menu Scripts/Menu/ menu -Boat.Net
assembly Boat.Net Scripts/Net/ net +Boat.Menu
assembly Boat.Runs Scripts/Net/Runs/ +*
assembly Boat.Tests Editor/Tests/ tests
place Scripts/Net/Net*Test.cs Boat.Runs`;

test('an assembly references what its modules may use, +* every one before it, + and - one more or one less', () => {
  const plan = readPlan(planText1, map);
  assert.deepEqual([...plan.refs.get('Boat.Sea')], ['Boat.World']);
  assert.deepEqual([...plan.refs.get('Boat.Menu')].sort(), ['Boat.Land', 'Boat.World']);
  assert.ok(plan.refs.get('Boat.Net').has('Boat.Menu'));
  assert.deepEqual([...plan.refs.get('Boat.Runs')].sort(), ['Boat.Land', 'Boat.Menu', 'Boat.Net', 'Boat.Sea', 'Boat.World']);
  assert.equal(assemblyOf(B + 'Scripts/Net/NetDockTest.cs', map, plan), 'Boat.Runs');
  assert.equal(assemblyOf(B + 'Scripts/Sea/Clock.cs', map, plan), 'Boat.World');
});

test('a type named in an assembly its own may not reference is an upward crossing; one it may is a reference it needs', () => {
  const plan = readPlan(planText1, map);
  const r = planReport(files(), map, plan);
  const sea = r.rows.get('Boat.Sea');
  assert.deepEqual([...sea.crossings.values()].map((c) => `${c.path} ${c.target} ${c.to}`), ['Scripts/Sea/Sea.cs Islands Boat.Land']);
  assert.deepEqual([...sea.needed], ['Boat.World']);
  assert.deepEqual([...r.rows.get('Boat.Menu').crossings.values()].map((c) => c.target), ['NetWorld']);
  assert.equal(r.rows.get('Boat.Net').crossings.size, 0);
  assert.equal(r.rows.get('Boat.Land').crossings.size, 0);
  assert.deepEqual(r.loops, []);
});

test('the files that change folder, the packages and what recompiles with an assembly', () => {
  const plan = readPlan(planText1, map);
  const r = planReport(files(), map, plan);
  assert.deepEqual(r.rows.get('Boat.World').moveIn, ['Scripts/Sea/Clock.cs']);
  assert.deepEqual(r.rows.get('Boat.Sea').swallowed, ['Scripts/Sea/Clock.cs (Boat.World)']);
  assert.deepEqual(r.rows.get('Boat.Runs').moveIn, ['Scripts/Net/NetDockTest.cs']);
  assert.deepEqual(r.rows.get('Boat.Net').swallowed, ['Scripts/Net/NetDockTest.cs (Boat.Runs)']);
  assert.deepEqual([...r.rows.get('Boat.Net').packages], [['Netcode', 1]]);
  assert.deepEqual([...r.rows.get('Boat.Sea').packages], [['Mathematics', 1]]);
  assert.deepEqual(r.rows.get('Boat.Land').recompiles.sort(), ['Boat.Net', 'Boat.Runs', 'Boat.Tests']);
  assert.match(planText(r), /^Boat\.Sea \| Scripts\/Sea\/ \| 1 \| .* \| 1 \(1\) \| Boat\.Land 1 \|/m);
  assert.match(planText(r, { crossingsOf: 'Boat.Menu' }), /Boat\.Menu > Boat\.Net {4}1 {2}Scripts\/Menu\/Pause\.cs:1 {2}NetWorld/);
  assert.match(planText(r, { into: 'Boat.Net' }), /Boat\.Runs uses Boat\.Net/);
  assert.match(planText(r, { crossingsOf: 'moves' }), /Boat\.World takes in {2}Scripts\/Sea\/Clock\.cs/);
});

test('a plan that loops, leaves a module out or names one twice is refused or reported', () => {
  assert.throws(() => readPlan('assembly A - world', map), /modules in no assembly/);
  assert.throws(() => readPlan(planText1 + '\nassembly Boat.Again - sea', map), /module sea in Boat.Sea and Boat.Again/);
  assert.throws(() => readPlan(planText1 + '\nplace Scripts/X/ Boat.Nowhere', map), /no such assembly/);
  const looped = readPlan(planText1.replace('menu -Boat.Net', 'menu'), map);
  assert.deepEqual(planReport(files(), map, looped).loops, [['Boat.Menu', 'Boat.Net']]);
});

test("T118's plans hold every module of the map and have no loop", () => {
  const out = execFileSync('node', [path.join(root, 'tools/work/modules.mjs'), '--assemblies', path.join(root, 'docs/design/studies/T118/plan.txt')], { encoding: 'utf8' });
  assert.match(out, /loops in the plan's references: none/);
  const apart = execFileSync('node', [path.join(root, 'tools/work/modules.mjs'), '--assemblies', path.join(root, 'docs/design/studies/T118/plan-apart.txt')], { encoding: 'utf8' });
  assert.match(apart, /loops in the plan's references: none/);
  assert.ok(readFileSync(path.join(root, 'docs/design/studies/T118/plan.txt'), 'utf8').includes('assembly Boat.Net'));
});
