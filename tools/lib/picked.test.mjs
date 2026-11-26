// The picked set's tests (T97, tools/lib/picked.mjs, tools/check/picked.mjs): the real test map holds, a test class in no module fails it, and a change picks the classes of the modules it touches and of those depending on them.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readMap } from '../work/rules/modules.mjs';
import { readTestMap, survey, checkMap, pick, filter, compiled, testClassesIn, pathRow, linksOnly } from './picked.mjs';
import { load } from '../check/picked.mjs';

const boat = 'unity/Assets/Boat/';
const modulesText = `module world uses
module sky uses world
module sea uses world sky
module land uses world sky sea
module goals uses world
module menu uses *
module tests uses *
Scripts/Sea/ sea
Scripts/Sea/Seeded.cs world
Scripts/Sky/ sky
Scripts/Land/ land
Scripts/Goals/ goals
Scripts/Menu/ menu
Editor/Tests/ tests`;

const files = {
  'core/World/World.csproj': `<Project><ItemGroup>
    <Compile Include="../UnityMath/*.cs" />
    <Compile Include="$(Game)Sea/*.cs" />
    <Compile Include="$(Game)Sky/Storms.cs" />
    <Compile Include="$(Game)Land/Hut.cs" />
    <Compile Include="$(Game)Goals/Deed.cs" />
  </ItemGroup></Project>`,
  'core/Tests/Tests.csproj': `<Project><PropertyGroup><IsTestProject>true</IsTestProject></PropertyGroup><ItemGroup>
    <Compile Include="$(Game)../Editor/Tests/StormTests.cs" />
  </ItemGroup><ItemGroup><ProjectReference Include="../World/World.csproj" /></ItemGroup></Project>`,
  'core/UnityMath/Mathf.cs': 'public static class Mathf { }',
  'core/World/QuickRun.cs': 'public static class QuickRun { public static float Go() => SeaWaves.H(null); }',
  'core/Tests/QuickRunTests.cs': 'using NUnit.Framework;\npublic class QuickRunTests\n{\n    [Test]\n    public void Runs() { QuickRun.Go(); }\n}',
  [boat + 'Scripts/Sea/Seeded.cs']: 'public static class Seeded { public static int Of(int s) => s; }',
  [boat + 'Scripts/Sea/SeaWaves.cs']: 'public static class SeaWaves { public static float H(Storms s) => Seeded.Of(1); }',
  [boat + 'Scripts/Sky/Storms.cs']: 'public sealed class Storms { int seed = Seeded.Of(2); }',
  [boat + 'Scripts/Sky/Sky.cs']: 'public sealed class Sky : MonoBehaviour { Storms storms; }',
  [boat + 'Scripts/Land/Hut.cs']: 'public sealed class Hut { float h = SeaWaves.H(null); }',
  [boat + 'Scripts/Goals/Deed.cs']: 'public sealed class Deed { int s = Seeded.Of(3); }',
  [boat + 'Editor/Tests/StormTests.cs']: 'using NUnit.Framework;\npublic class StormTests\n{\n    [Test]\n    public void Rises() { var s = new Storms(); }\n}',
  'core/Tests/GreatStormTests.cs': 'using NUnit.Framework;\npublic class GreatStormTests\n{\n    [Test, Category("Long")]\n    public void Great() { var s = new Storms(); }\n}',
  'core/Tests/HutTests.cs': 'using NUnit.Framework;\npublic class HutTests\n{\n    [TestCase(1)]\n    public void Stands(int n) { var h = new Hut(); PlainBody.Make(); }\n    sealed class Helper { }\n}\npublic static class HutNumbers { }',
  'core/Tests/DeedTests.cs': 'using NUnit.Framework;\npublic class DeedTests\n{\n    [Test]\n    public void Done() { var d = new Deed(); }\n}',
  'core/Tests/PlainBody.cs': 'public sealed class PlainBody { public static PlainBody Make() => new PlainBody(); }',
  'core/Tests/TimeTests.cs': 'using NUnit.Framework;\npublic class TimeTests\n{\n    [Test]\n    public void Step() { var f = System.IO.Path.Combine("unity", "ProjectSettings", "TimeManager.asset"); }\n}',
  'docs/work/how-we-work.md': '',
  'tools/work/lint.mjs': '',
};
const testMapText = `path docs/ nothing
path tools/ nothing
path unity/ nothing
path core/ everything
path core/Tests/ own
path core/Tests/Tests.csproj everything
StormTests sky
GreatStormTests sky
HutTests land
DeedTests goals
TimeTests world
QuickRunTests sea
none menu tests`;

function fixture(mapText = testMapText, more = {}) {
  const all = { ...files, ...more };
  const map = readMap(modulesText);
  const s = survey({ tracked: Object.keys(all), read: (f) => all[f], map });
  const tm = readTestMap(mapText, new Set(map.order));
  return { map, s, tm, exists: (f) => f in all };
}

test('the repository\'s test map holds: every core test class in a module, every module with its classes or marked none', () => {
  const { map, s, tm } = load();
  assert.ok(s.classes.size > 100, `only ${s.classes.size} test classes found`);
  assert.deepEqual(checkMap(tm, s, map.order), []);
});

test('the fixture\'s test map holds', () => {
  const f = fixture();
  assert.deepEqual([...f.s.classes.keys()].sort(), ['DeedTests', 'GreatStormTests', 'HutTests', 'QuickRunTests', 'StormTests', 'TimeTests']);
  assert.deepEqual(checkMap(f.tm, f.s, f.map.order), []);
});

test('a test class in no module fails the check, and so do a module with no class and no none, and a class whose row does not reach what it uses', () => {
  const f = fixture(testMapText.replace('DeedTests goals\n', ''));
  assert.deepEqual(checkMap(f.tm, f.s, f.map.order), ['DeedTests (core/Tests/DeedTests.cs) is in no module: give it a row in tools/work/test-modules.txt', 'goals has no test class and is not marked none']);
  const g = fixture(testMapText.replace('HutTests land', 'HutTests sky'));
  assert.deepEqual(checkMap(g.tm, g.s, g.map.order), ['land has no test class and is not marked none', 'HutTests uses land, sea, which its row\'s modules (sky) do not reach: add them to its row']);
  const h = fixture(testMapText + '\nGoneTests sky\nBadTests nowhere');
  assert.deepEqual(checkMap(h.tm, h.s, h.map.order), ['tools/work/test-modules.txt:15: BadTests: no such module nowhere', 'GoneTests has a row but the core has no such test class', 'BadTests has a row but the core has no such test class']);
});

test('only top-level classes with a test in them are test classes', () => {
  assert.deepEqual(testClassesIn(files['core/Tests/HutTests.cs']), ['HutTests']);
  assert.deepEqual(testClassesIn('public class A\n{\n    // [Test]\n    string s = "[Test]";\n}'), []);
});

test('a project\'s files: its own folder, its links with $(Game) and a wildcard', () => {
  assert.deepEqual(compiled('core/World/World.csproj', files['core/World/World.csproj'], Object.keys(files)), ['core/UnityMath/Mathf.cs', 'core/World/QuickRun.cs', boat + 'Scripts/Goals/Deed.cs', boat + 'Scripts/Land/Hut.cs', boat + 'Scripts/Sea/SeaWaves.cs', boat + 'Scripts/Sea/Seeded.cs', boat + 'Scripts/Sky/Storms.cs']);
});

test('docs and tools alone pick no test class', () => {
  const r = pick(['docs/work/how-we-work.md', 'tools/work/lint.mjs'], fixture());
  assert.equal(r.everything, null);
  assert.deepEqual(r.classes, []);
});

test('a module touched picks its classes and those of the modules depending on it', () => {
  const f = fixture();
  assert.deepEqual(pick([boat + 'Scripts/Goals/Deed.cs'], f).classes, ['DeedTests']);
  const sky = pick([boat + 'Scripts/Sky/Storms.cs'], f);
  assert.deepEqual(sky.classes, ['GreatStormTests', 'HutTests', 'QuickRunTests', 'StormTests']);
  assert.deepEqual(sky.touched, ['sky']);
  assert.deepEqual(sky.dependents, ['land', 'sea']);
  assert.equal(pick([boat + 'Scripts/Sea/Seeded.cs'], f).classes.length, 6);
});

test('a game file the core does not compile picks nothing; one in no row, or core code with no row, picks everything', () => {
  const f = fixture();
  assert.deepEqual(pick([boat + 'Scripts/Sky/Sky.cs'], f).classes, []);
  const lost = pick([boat + 'Scripts/Boats/Raft.cs'], fixture(testMapText, { [boat + 'Scripts/Boats/Raft.cs']: '' }));
  assert.match(lost.everything, /in no module/);
  assert.equal(lost.classes.length, 6);
  assert.match(pick(['core/UnityMath/Mathf.cs'], f).everything, /moves every test/);
  assert.match(pick(['README.toml'], f).everything, /no path row/);
});

test('a gone game file counts its module as touched', () => {
  assert.deepEqual(pick([boat + 'Scripts/Goals/Deed2.cs'], fixture()).touched, ['goals']);
});

test('a test file picks its own classes, a helper those using it, a file a test names that test', () => {
  const f = fixture();
  assert.deepEqual(pick(['core/Tests/DeedTests.cs'], f).classes, ['DeedTests']);
  assert.deepEqual(pick([boat + 'Editor/Tests/StormTests.cs'], f).classes, ['StormTests']);
  assert.deepEqual(pick(['core/Tests/PlainBody.cs'], f).classes, ['HutTests']);
  assert.deepEqual(pick(['core/World/QuickRun.cs'], f).classes, ['QuickRunTests']);
  assert.deepEqual(pick(['unity/ProjectSettings/TimeManager.asset'], f).classes, ['TimeTests']);
});

test('a data file under an own row that no test names picks everything', () => {
  assert.match(pick(['core/Tests/numbers.txt'], fixture(testMapText, { 'core/Tests/numbers.txt': '' })).everything, /no test names it/);
});

test('the path rows: the longest wins, ** any folders', () => {
  const rows = readTestMap('path core/ everything\npath core/Tests/ own\npath **.md nothing').paths;
  assert.equal(pathRow('core/Tests/A.cs', rows), 'own');
  assert.equal(pathRow('core/World/World.csproj', rows), 'everything');
  assert.equal(pathRow('unity/docs/sea.md', rows), 'nothing');
  assert.equal(pathRow('LICENSE', rows), null);
});

test('the filter keeps a class whose name ends another\'s apart from it, and the long ones out (or alone)', () => {
  const all = ['GreatStormTests', 'HutTests', 'StormTests'];
  assert.equal(filter(['StormTests'], all), '(FullyQualifiedName~StormTests.&FullyQualifiedName!~GreatStormTests.)&TestCategory!=Long');
  assert.equal(filter(['HutTests', 'StormTests'], all, true), '(FullyQualifiedName~HutTests.|(FullyQualifiedName~StormTests.&FullyQualifiedName!~GreatStormTests.))&TestCategory=Long');
});

test('a project file whose only change is its links counts as the files it links or drops; any other change moves everything', () => {
  const f = fixture();
  const was = files['core/World/World.csproj'].replace('    <Compile Include="$(Game)Goals/Deed.cs" />\n', '');
  const asked = { ...f, tracked: Object.keys(files), before: () => was, now: (p) => files[p] };
  assert.deepEqual(linksOnly('core/World/World.csproj', was, files['core/World/World.csproj'], Object.keys(files)), [boat + 'Scripts/Goals/Deed.cs']);
  assert.deepEqual(pick(['core/World/World.csproj'], asked).classes, ['DeedTests']);
  const other = { ...asked, before: () => was.replace('<Project>', '<Project Sdk="x">') };
  assert.match(pick(['core/World/World.csproj'], other).everything, /moves every test/);
});

test('a scene or other game file that is not code, in no row, picks only the tests naming it', () => {
  assert.deepEqual(pick([boat + 'Scenes/SailingTest.unity'], fixture()).classes, []);
});

test('by file, a change picks only the classes whose files reach the changed file', () => {
  const f = { ...fixture(), byFile: true };
  assert.deepEqual(pick([boat + 'Scripts/Sea/SeaWaves.cs'], f).classes, ['HutTests', 'QuickRunTests']);
  const more = { [boat + 'Scripts/Sea/Breakers.cs']: 'public static class Breakers { }' };
  assert.deepEqual(pick([boat + 'Scripts/Sea/Breakers.cs'], fixture(testMapText, more)).classes, ['HutTests', 'QuickRunTests']);
  assert.deepEqual(pick([boat + 'Scripts/Sea/Breakers.cs'], { ...fixture(testMapText, more), byFile: true }).classes, []);
  assert.deepEqual(pick([boat + 'Scripts/Sky/Storms.cs'], f).classes, ['GreatStormTests', 'HutTests', 'QuickRunTests', 'StormTests']);
  assert.deepEqual(pick([boat + 'Scripts/Goals/Deed2.cs'], f).classes, ['DeedTests']);
});

test('the replay reads the failed classes from a run\'s results and names those the picked set would have missed', async () => {
  const { failedClasses, missed } = await import('../check/picked-replay.mjs');
  const trx = `<TestRun><TestDefinitions>
    <UnitTest name="Rises" storage="x" id="a1"><Execution id="e1" /><TestMethod codeBase="x" adapterTypeName="x" className="StormTests" name="Rises" /></UnitTest>
    <UnitTest name="Stands" storage="x" id="b2"><Execution id="e2" /><TestMethod codeBase="x" adapterTypeName="x" className="HutTests" name="Stands" /></UnitTest>
  </TestDefinitions><Results>
    <UnitTestResult executionId="e1" testId="a1" testName="Rises" duration="00:00:01" outcome="Passed" />
    <UnitTestResult executionId="e2" testId="b2" testName="Stands" duration="00:00:01" outcome="Failed" />
  </Results></TestRun>`;
  assert.deepEqual(failedClasses(trx), { failed: ['HutTests'], ran: 2 });
  assert.deepEqual(missed(['HutTests', 'DeedTests'], ['DeedTests']), ['HutTests']);
});
