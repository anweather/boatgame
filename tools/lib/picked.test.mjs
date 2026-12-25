// The picked set's tests (T97, T105; tools/lib/picked.mjs, tools/lib/testprojects.mjs, tools/check/picked.mjs): every file a project compiles selects it, a file in the wrong module fails that, and a change picks the projects that compile what it touches.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readMap } from '../work/rules/modules.mjs';
import { readTestMap, survey, compiled, testClassesIn, pathRow, linksOnly, foundByReflection, registersItself, implementsIn } from './picked.mjs';
import { pickLong, longWhere } from './longreads.mjs';
import { pickProjects, checkSelects, intersect, gameModules, gameModulesText } from './testprojects.mjs';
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
path core/Tests/Tests.csproj everything`;

const project = (m, modules, more = '') => `<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TestModule>${m}</TestModule></PropertyGroup><Import Project="../Tests.props" /><ItemGroup><BoatModule Include="${modules}" />${more}</ItemGroup></Project>`;
const projects = {
  'core/Tests.props': `<Project><ItemGroup>
    <BoatTest Include="$(EditorTests)StormTests.cs" Project="sky" />
    <BoatTest Include="$(CoreTests)GreatStormTests.cs" Project="sky" />
    <BoatTest Include="$(CoreTests)HutTests.cs" Project="land" />
    <BoatTest Include="$(CoreTests)DeedTests.cs" Project="goals" />
    <BoatTest Include="$(CoreTests)TimeTests.cs" Project="world" />
  </ItemGroup></Project>`,
  'core/Tests.Sky/Tests.Sky.csproj': project('sky', 'sky;world'),
  'core/Tests.Land/Tests.Land.csproj': project('land', 'land;world;sky;sea', '</ItemGroup><ItemGroup><Compile Include="../Tests/PlainBody.cs" />'),
  'core/Tests.Goals/Tests.Goals.csproj': project('goals', 'goals;world'),
  'core/Tests.World/Tests.World.csproj': project('world', 'world'),
  'core/Tests.Sea/Tests.Sea.csproj': project('sea', 'sea;world;sky', '<BoatModule Include="land" Why="QuickRunTests uses QuickRun" />'),
};

function fixture(mapText = testMapText, more = {}, edit = (x) => x) {
  const base = { ...files, ...projects, ...more };
  base['core/Tests.props'] = base['core/Tests.props'].replace('</ItemGroup>', '  <BoatTest Include="$(CoreTests)QuickRunTests.cs" Project="sea" />\n  </ItemGroup>');
  const map = readMap(modulesText);
  const s0 = survey({ tracked: Object.keys(base), read: (f) => base[f], map });
  const tracked = Object.keys(base);
  base['core/GameModules.props'] = gameModulesText(gameModules({ s: s0, map, tracked, read: (f) => base[f] }));
  const all = edit(base);
  const s = survey({ tracked: Object.keys(all), read: (f) => all[f], map });
  const tm = readTestMap(mapText, new Set(map.order));
  return { map, s, tm, tracked: Object.keys(all), read: (f) => all[f] ?? null, now: (f) => all[f] ?? null, exists: (f) => f in all };
}
const pick = (changed, f) => pickProjects(changed, f);
const names = (r) => [...r.projects].map((p) => p.split('/').pop().replace('.csproj', ''));

test('the repository\'s test projects hold: every file a project compiles selects it, and no class row is left', () => {
  const ctx = load();
  assert.ok(ctx.s.classes.size > 100, `only ${ctx.s.classes.size} test classes found`);
  assert.deepEqual(ctx.tm.problems, []);
  assert.deepEqual(checkSelects(ctx), []);
});

test('the fixture\'s projects hold, and a file put in the wrong module fails the check', () => {
  const f = fixture();
  assert.deepEqual([...f.s.classes.keys()].sort(), ['DeedTests', 'GreatStormTests', 'HutTests', 'QuickRunTests', 'StormTests', 'TimeTests']);
  assert.deepEqual(checkSelects(f), []);
  const wrong = fixture(testMapText, {}, (all) => ({ ...all, 'core/GameModules.props': all['core/GameModules.props'].replace(/(Goals\/Deed\.cs"\s+)Module="goals"/, '$1Module="sky"') }));
  assert.deepEqual(checkSelects(wrong), ['Land', 'Sea', 'Sky'].map((p) => `${boat}Scripts/Goals/Deed.cs is compiled by Tests.${p}, but a change to it runs Tests.Goals: it is in the wrong project (or the wrong module in core/GameModules.props)`));
});

test('a class row in the test map is refused, and so is a stop on no module or no project', () => {
  assert.match(readTestMap('StormTests sky', new Set(['sky'])).problems[0], /a test class's row went in T105/);
  const r = readTestMap('stop nowhere Tests.Sky\nstop sky Tests.Nope', new Set(['sky']), new Set(['Tests.Sky']));
  assert.deepEqual(r.problems, ['tools/work/test-modules.txt:1: no such module nowhere', 'tools/work/test-modules.txt:2: no such test project Tests.Nope']);
  assert.deepEqual([...readTestMap('stop sky Tests.Land Tests.Sea', new Set(['sky']), new Set(['Tests.Land', 'Tests.Sea'])).stops.get('sky')], ['Tests.Land', 'Tests.Sea']);
});

test('only top-level classes with a test in them are test classes', () => {
  assert.deepEqual(testClassesIn(files['core/Tests/HutTests.cs']), ['HutTests']);
  assert.deepEqual(testClassesIn('public class A\n{\n    // [Test]\n    string s = "[Test]";\n}'), []);
});

test('a project\'s files: its own folder, its links with $(Game) and a wildcard', () => {
  assert.deepEqual(compiled('core/World/World.csproj', files['core/World/World.csproj'], Object.keys(files)), ['core/UnityMath/Mathf.cs', 'core/World/QuickRun.cs', boat + 'Scripts/Goals/Deed.cs', boat + 'Scripts/Land/Hut.cs', boat + 'Scripts/Sea/SeaWaves.cs', boat + 'Scripts/Sea/Seeded.cs', boat + 'Scripts/Sky/Storms.cs']);
});

test('docs and tools alone pick no test project', () => {
  const r = pick(['docs/work/how-we-work.md', 'tools/work/lint.mjs'], fixture());
  assert.equal(r.everything, null);
  assert.deepEqual(r.projects, []);
});

test('a module touched picks every project that compiles it', () => {
  const f = fixture();
  assert.deepEqual(names(pick([boat + 'Scripts/Goals/Deed.cs'], f)), ['Tests.Goals']);
  assert.deepEqual(names(pick([boat + 'Scripts/Sky/Storms.cs'], f)), ['Tests.Land', 'Tests.Sea', 'Tests.Sky']);
  assert.deepEqual(names(pick([boat + 'Scripts/Land/Hut.cs'], f)), ['Tests.Land', 'Tests.Sea']);
  assert.equal(pick([boat + 'Scripts/Sea/Seeded.cs'], f).projects.length, 5);
});

test('a stop sends a project past it to its smoke', () => {
  const r = pick([boat + 'Scripts/Land/Hut.cs'], fixture(testMapText + '\nstop land Tests.Sea'));
  assert.deepEqual(names(r), ['Tests.Land']);
  assert.deepEqual(r.smoke, ['core/Tests.Sea/Tests.Sea.csproj']);
});

test('a game file the core does not compile picks nothing; one in no row, or core code with no row, picks everything', () => {
  const f = fixture();
  assert.deepEqual(pick([boat + 'Scripts/Sky/Sky.cs'], f).projects, []);
  const lost = pick([boat + 'Scripts/Boats/Raft.cs'], fixture(testMapText, { [boat + 'Scripts/Boats/Raft.cs']: '' }));
  assert.match(lost.everything, /in no row/);
  assert.equal(lost.projects.length, 5);
  assert.equal(pick(['core/UnityMath/Mathf.cs'], f).projects.length, 5);
  assert.match(pick(['README.toml'], f).everything, /no path row/);
  assert.match(pick(['core/Directory.Build.targets'], f).everything, /path row/);
});

test('a file core/World compiles that core/GameModules.props does not name moves everything', () => {
  const f = fixture(testMapText, {}, (all) => ({ ...all, 'core/GameModules.props': all['core/GameModules.props'].replace(/.*Goals\/Deed\.cs.*\n/, '') }));
  assert.match(pick([boat + 'Scripts/Goals/Deed.cs'], f).everything, /not in core\/GameModules\.props/);
});

test('a gone game file picks the projects of its module', () => {
  assert.deepEqual(names(pick([boat + 'Scripts/Goals/Deed2.cs'], fixture())), ['Tests.Goals']);
});

test('a test file picks its project, a helper those compiling it, a core file its module\'s, a file a test names that test\'s', () => {
  const f = fixture();
  assert.deepEqual(names(pick(['core/Tests/DeedTests.cs'], f)), ['Tests.Goals']);
  assert.deepEqual(names(pick([boat + 'Editor/Tests/StormTests.cs'], f)), ['Tests.Sky']);
  assert.deepEqual(names(pick(['core/Tests/PlainBody.cs'], f)), ['Tests.Land']);
  assert.deepEqual(names(pick(['core/World/QuickRun.cs'], f)), ['Tests.Land', 'Tests.Sea']);
  assert.deepEqual(names(pick(['unity/ProjectSettings/TimeManager.asset'], f)), ['Tests.World']);
  assert.deepEqual(names(pick(['core/Tests.Goals/Tests.Goals.csproj'], f)), ['Tests.Goals']);
});

test('core/Tests.props changed only in its BoatTest rows picks the projects they name; any other change moves everything', () => {
  const f = fixture();
  const now = f.read('core/Tests.props');
  const was = now.replace('    <BoatTest Include="$(CoreTests)DeedTests.cs" Project="goals" />\n', '');
  const asked = { ...f, before: () => was };
  assert.deepEqual(names(pick(['core/Tests.props'], asked)), ['Tests.Goals']);
  assert.match(pick(['core/Tests.props'], { ...f, before: () => now.replace('<Project>', '<Project x="1">') }).everything, /every test project shares/);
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

test('a project file whose only change is its links counts as the files it links or drops; any other change moves everything', () => {
  const f = fixture();
  const was = files['core/World/World.csproj'].replace('    <Compile Include="$(Game)Goals/Deed.cs" />\n', '');
  const asked = { ...f, before: () => was };
  assert.deepEqual(linksOnly('core/World/World.csproj', was, files['core/World/World.csproj'], f.tracked), [boat + 'Scripts/Goals/Deed.cs']);
  assert.deepEqual(names(pick(['core/World/World.csproj'], asked)), ['Tests.Goals']);
  const other = { ...asked, before: () => was.replace('<Project>', '<Project Sdk="x">') };
  assert.match(pick(['core/World/World.csproj'], other).everything, /path row/);
});

test('a scene or other game file that is not code, in no row, picks only the tests naming it', () => {
  assert.deepEqual(pick([boat + 'Scenes/SailingTest.unity'], fixture()).projects, []);
});

test('after a rebase, only the projects both the change and the commits that came in pick run again', () => {
  const f = fixture();
  const mine = pick([boat + 'Scripts/Land/Hut.cs'], f);
  assert.deepEqual(intersect(mine, pick([boat + 'Scripts/Goals/Deed.cs'], f)), []);
  assert.deepEqual(intersect(mine, pick([boat + 'Scripts/Sky/Storms.cs'], f)).map((p) => p.split('/').pop()), ['Tests.Land.csproj', 'Tests.Sea.csproj']);
  assert.deepEqual(intersect(mine, pick(['README.toml'], f)), mine.projects);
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

test('a type found by reflection is a use: a file that looks up the implementations of an interface uses every file that implements it (T104, the home lane\'s nearest city)', () => {
  assert.deepEqual([...foundByReflection('if (typeof(INearestCity).IsAssignableFrom(t) && !t.IsInterface) return t;')], ['INearestCity']);
  assert.ok(implementsIn('public sealed class NearestCity : INearestCity { }', 'INearestCity'));
  assert.ok(!implementsIn('public sealed class Other : IDisposable { INearestCity seen; }', 'INearestCity'));
  const f = fixture(testMapText, {
    [boat + 'Scripts/Sea/ILaneFinder.cs']: 'public interface ILaneFinder { }',
    [boat + 'Scripts/Sea/Lane.cs']: 'public static class Lane { static bool Any(System.Type t) => typeof(ILaneFinder).IsAssignableFrom(t); }',
    [boat + 'Scripts/Sea/Finder.cs']: 'public sealed class Finder : ILaneFinder { }',
  });
  assert.ok(f.s.fileEdges.get(boat + 'Scripts/Sea/Lane.cs').has(boat + 'Scripts/Sea/Finder.cs'));
  assert.ok(!f.s.fileEdges.get(boat + 'Scripts/Sea/Finder.cs').has(boat + 'Scripts/Sea/Lane.cs'));
});

test('a type that registers itself is a use: the file that defines what it implements uses it (R18, the home lane\'s nearest city)', () => {
  assert.deepEqual([...registersItself('public sealed class NearestCity : INearestCity\n{\n    [RuntimeInitializeOnLoadMethod]\n    static void Register() { }\n}')], ['INearestCity']);
  assert.deepEqual([...registersItself('public sealed class Other : INearestCity { }')], []);
  const f = fixture(testMapText, {
    [boat + 'Scripts/Sea/Lane.cs']: 'public interface ILaneFinder { }\npublic static class Lane { static ILaneFinder by; public static void FoundBy(ILaneFinder f) => by = f; }',
    [boat + 'Scripts/Sea/Finder.cs']: 'public sealed class Finder : ILaneFinder\n{\n    [RuntimeInitializeOnLoadMethod]\n    static void Register() => Lane.FoundBy(new Finder());\n}',
  });
  assert.ok(f.s.fileEdges.get(boat + 'Scripts/Sea/Lane.cs').has(boat + 'Scripts/Sea/Finder.cs'));
});

test('the long tests a change runs: a picked project\'s long classes that read a changed module, by the modules the files they name are in and those modules use (T122)', () => {
  const f = fixture(testMapText, { 'core/Tests/QuickRunTests.cs': 'using NUnit.Framework;\npublic class QuickRunTests\n{\n    [Test, Category("Long")]\n    public void Runs() { QuickRun.Go(); }\n}' });
  const long = (changed) => { const r = pick(changed, f); return pickLong(changed, r, f); };
  assert.deepEqual(long([boat + 'Scripts/Sky/Storms.cs']).classes.map((x) => x.c), ['GreatStormTests', 'QuickRunTests']);
  assert.deepEqual(long([boat + 'Scripts/Land/Hut.cs']).classes, [], 'the land picks Tests.Sea, but its long class reads only the sea, the sky and the world');
  assert.deepEqual(long(['core/Tests/QuickRunTests.cs']).classes.map((x) => x.c), ['QuickRunTests']);
  assert.deepEqual(long(['core/Tests.Sky/Tests.Sky.csproj']).whole, ['core/Tests.Sky/Tests.Sky.csproj']);
  assert.equal(pickLong([], { everything: 'a file in no module', projects: [], smoke: [], why: [] }, f).everything, 'a file in no module');
  assert.equal(longWhere(['A', 'B']), 'NUnit.Where=cat == Long && (class == A || class == B)');
});

test('a vendored piece the core references is not surveyed: its type names are not uses of the game\'s (I26a)', () => {
  const base = { ...files };
  base['core/World/World.csproj'] = base['core/World/World.csproj'].replace('</Project>', '<ItemGroup><ProjectReference Include="../Piece/Piece.csproj" /></ItemGroup></Project>');
  base['core/Piece/Piece.csproj'] = '<Project><ItemGroup><Compile Include="../../packages/piece/Runtime/*.cs" /></ItemGroup></Project>';
  base['packages/piece/Runtime/Village.cs'] = 'namespace Piece { public sealed class Village { Storms storms; Deed deed; } public sealed class Hut { } }';
  const s = survey({ tracked: Object.keys(base), read: (f) => base[f], map: readMap(modulesText) });
  assert.equal(s.units.has('packages/piece/Runtime/Village.cs'), false);
  assert.ok(s.units.has(boat + 'Scripts/Land/Hut.cs'));
});
