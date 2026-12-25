// The long tests that name a change (T180): a change to the fog's file names FogTests and not a long test that never says Fog; a changed long test names itself; a word given names its tests; a run's count is read; a class not passed on the commit is left.
import test from 'node:test';
import assert from 'node:assert/strict';
import { longTests, namedBy, subjectsOf, countOf, notRunOn, byProject, whereOf } from './longnamed.mjs';

const files = {
  'core/Tests.props': `<Project>
    <BoatTest Include="$(Game)Sky/Tests/FogTests.cs" Project="sky" />
    <BoatTest Include="$(Game)Sky/Tests/CalmTests.cs" Project="sky" />
    <BoatTest Include="$(Game)Sky/Tests/FogLookTests.cs" Project="sky" />
    <BoatTest Include="$(MSBuildThisFileDirectory)Tests.Boats/MastTests.cs" Project="boats" />
  </Project>`,
  'unity/Assets/Boat/Scripts/Sky/Tests/FogTests.cs': '[Category("Long")]\npublic class FogTests { [Test] public void A() { Fog.At(); } class Craft { } }',
  'unity/Assets/Boat/Scripts/Sky/Tests/CalmTests.cs': '[Category("Long")]\npublic class CalmTests { [Test] public void A() { Calm.At(); Foggy(); } }',
  'unity/Assets/Boat/Scripts/Sky/Tests/FogLookTests.cs': 'public class FogLookTests { void A() { Fog.At(); } }',
  'core/Tests.Boats/MastTests.cs': 'public class MastTests { [Test, Category("Long")] public void Snaps() { BoatRig.Mast(); } }',
};
const read = (f) => files[f] ?? null;

test('only the long test files are read, with their projects, and not a helper class inside one', () => {
  const t = longTests(read);
  assert.deepEqual(t.map((x) => [x.classes[0], x.project]), [['FogTests', 'core/Tests.Sky/Tests.Sky.csproj'], ['CalmTests', 'core/Tests.Sky/Tests.Sky.csproj'], ['MastTests', 'core/Tests.Boats/Tests.Boats.csproj']]);
});

test("a change to the fog's file names FogTests, not a test that only says Foggy", () => {
  const n = namedBy(longTests(read), ['unity/Assets/Boat/Scripts/Sky/Fog.cs', 'docs/a.md']);
  assert.deepEqual(n.map((x) => x.c), ['FogTests']);
  assert.equal(n[0].why, 'names Fog');
});

test('a changed long test names itself, and a word given names its tests', () => {
  assert.deepEqual(namedBy(longTests(read), ['core/Tests.Boats/MastTests.cs']).map((x) => [x.c, x.why]), [['MastTests', 'changed itself']]);
  assert.deepEqual(namedBy(longTests(read), [], ['BoatRig']).map((x) => x.c), ['MastTests']);
});

test('subjects are the C# files names, three letters or more', () => {
  assert.deepEqual(subjectsOf(['a/Fog.cs', 'a/Fog.cs', 'b/UI.cs', 'c/x.md']), ['Fog']);
});

test('the run is a project at a time, by its classes', () => {
  const n = namedBy(longTests(read), ['x/Fog.cs', 'x/Calm.cs', 'x/BoatRig.cs']);
  assert.deepEqual(byProject(n), [['core/Tests.Boats/Tests.Boats.csproj', ['MastTests']], ['core/Tests.Sky/Tests.Sky.csproj', ['CalmTests', 'FogTests']]]);
  assert.equal(whereOf(['A', 'B']), 'NUnit.Where=cat == Long && (class == A || class == B)');
});

test("a run's count is read, and none when it did not finish", () => {
  assert.deepEqual(countOf('x\nPassed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 26 s - Tests.Sky.dll (net8.0)\n'), { ok: true, failed: 0, passed: 8, total: 8 });
  assert.equal(countOf('error CS1002'), null);
});

test('a class not passed on this commit is left to run', () => {
  const n = [{ c: 'FogTests' }, { c: 'CalmTests' }];
  assert.deepEqual(notRunOn({ abc: { FogTests: 'passed', CalmTests: 'failed' } }, 'abc', n).map((x) => x.c), ['CalmTests']);
  assert.deepEqual(notRunOn({}, 'abc', n).map((x) => x.c), ['FogTests', 'CalmTests']);
});
