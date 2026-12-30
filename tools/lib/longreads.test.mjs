// What a long test class reads, and so which changes run it (#1659, from experiment #1497; tools/lib/longreads.mjs): the long tests of a subclass and of a test case, a set-up class run before every test of its project, the stand-ins for Unity, a vendored package, a type found by reflection, a face filled as the game loads, and the pass record that carries the same files.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readMap } from '../work/rules/modules.mjs';
import { readTestMap, survey } from './picked.mjs';
import { check, gameModules, gameModulesText, layout, pickProjects, readProject } from './testprojects.mjs';
import { longList, pickLong, readsOf } from './longreads.mjs';
import { hashed, inputsOf, longClasses, settle } from './longpass.mjs';
import { longTests } from './longnamed.mjs';
import { load } from '../check/picked.mjs';

const game = 'unity/Assets/Boat/Scripts/';
const modulesText = `module world uses
module sky uses world
module maker uses world
module boats uses world sky
Scripts/World/ world
Scripts/Sky/ sky
Scripts/Maker/ maker
Scripts/Boats/ boats`;
const long = (name, body, more = '') => `using NUnit.Framework;\npublic class ${name}\n{\n    [Test, Category("Long")]\n    public void Lasts() { ${body} }\n${more}}\n`;
const files = {
  'core/World/World.csproj': `<Project><ItemGroup><Compile Include="../UnityMath/*.cs" /><Compile Include="$(Game)World/*.cs" /><Compile Include="$(Game)Sky/*.cs" /><Compile Include="$(Game)Maker/*.cs" /><Compile Include="$(Game)Boats/*.cs" /></ItemGroup></Project>`,
  'core/Tests/Tests.csproj': '<Project><PropertyGroup><IsTestProject>true</IsTestProject></PropertyGroup><ItemGroup><Compile Include="../Tests.Sky/*.cs" /><Compile Include="../Tests.Boats/*.cs" /><Compile Include="../Tests.Valley/*.cs" /></ItemGroup><ItemGroup><ProjectReference Include="../World/World.csproj" /></ItemGroup></Project>',
  'core/Piece/Piece.csproj': '<Project><ItemGroup><Compile Include="../../packages/piece/Runtime/*.cs" /></ItemGroup></Project>',
  'packages/piece/Runtime/Cell.cs': 'public sealed class Cell { }',
  'unity/Assets/StreamingAssets/Piece/rules.json': '{}',
  'core/UnityMath/Mathf.cs': 'public static class Mathf { }',
  'core/Tools/Drawn.cs': 'public static class Drawn { public static void It() { } }',
  'core/Tools/Inked.cs': 'public static class Inked { public static void It() { } }',
  [game + 'World/Seeded.cs']: 'public static class Seeded { public static int Of(int s) => s; }',
  [game + 'World/Doors.cs']: 'public static class Doors { public static void Open() { } }',
  [game + 'World/Loads.cs']: 'public static class Loads\n{\n    [RuntimeInitializeOnLoadMethod]\n    public static void Reset() { }\n}',
  [game + 'World/ICity.cs']: 'public interface ICity { }',
  [game + 'World/Lane.cs']: 'public static class Lane { static ICity by; public static void FoundBy(ICity c) => by = c; public static bool Any => by != null; }',
  [game + 'Sky/Storms.cs']: 'public static class Storms { public static int Count() => Lane.Any ? Seeded.Of(1) : WeatherKind.All; }',
  [game + 'Sky/WeatherKind.cs']: 'public abstract class WeatherKind { public static int All => Of(typeof(WeatherKind).Assembly.GetTypes()); static int Of(System.Type[] ts) { foreach (var t in ts) if (typeof(WeatherKind).IsAssignableFrom(t)) return 1; return 0; } }',
  [game + 'Sky/Calm.cs']: 'public sealed class Calm : WeatherKind { }',
  [game + 'Maker/Island.cs']: 'public static class Island { public static int Made() => 1; }',
  [game + 'Maker/City.cs']: 'public sealed class City : ICity { int at = Island.Made(); }',
  [game + 'Maker/LaneFilled.cs']: 'public static class LaneFilled\n{\n    [RuntimeInitializeOnLoadMethod]\n    public static void Fill() => Lane.FoundBy(new City());\n}',
  [game + 'Boats/Raft.cs']: 'public static partial class Raft { public static int Sail() => Seeded.Of(2); }',
  [game + 'Boats/RaftDeck.cs']: 'public static partial class Raft { static int deck = 1; }',
  [game + 'Boats/Canoe.cs']: 'public static class Canoe { }',
  'core/Tests.Sky/SkySetUp.cs': 'using NUnit.Framework;\n[SetUpFixture]\npublic class SkySetUp\n{\n    [OneTimeSetUp]\n    public void Hand() => LaneFilled.Fill();\n}\npublic class LaneTests\n{\n    [Test]\n    public void Runs() { Doors.Open(); }\n}\n',
  'core/Tests.Sky/StormTests.cs': long('StormTests', 'Seeded.Of(3);'),
  'core/Tests.Sky/PlainSkyTests.cs': 'using NUnit.Framework;\npublic class PlainSkyTests\n{\n    [Test]\n    public void Quick() { Storms.Count(); }\n    sealed class Odd : WeatherKind { }\n}\n',
  'core/Tests.Sky/KindTests.cs': long('KindTests', 'Storms.Count();'),
  'core/Tests.Boats/RaftTests.cs': long('RaftTests', 'Raft.Sail();'),
  'core/Tests.Boats/WalkTests.cs': long('WalkTests', 'typeof(Raft).Assembly.GetTypes();'),
  'core/Tests.Boats/HullTests.cs': 'using NUnit.Framework;\npublic class HullTests\n{\n    protected virtual int Seeds => 1;\n    [Test]\n    public void Floats() { }\n}\n\n[Category("Long")]\npublic class HullEverySeedTests : HullTests\n{\n    protected override int Seeds => 9;\n}\n',
  'core/Tests.Boats/CaseTests.cs': 'using NUnit.Framework;\npublic class CaseTests\n{\n    [TestCase("short")]\n    [TestCase("long", Category = "Long")]\n    public void Sails(string how) { }\n}\n',
  'core/Tests.Boats/AskTests.cs': 'using NUnit.Framework;\npublic class AskTests\n{\n    public static TestCaseData[] Asked => new[] { new TestCaseData(1).SetCategory("Long") };\n    [TestCaseSource(nameof(Asked))]\n    public void Answers(int n) { }\n}\n',
  'core/Tests.Valley/ValleyTests.cs': long('ValleyTests', 'var at = Find("unity", "Assets", "StreamingAssets", "Piece");'),
};
const project = (m, modules, more = '') => `<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TestModule>${m}</TestModule></PropertyGroup><Import Project="../Tests.props" /><ItemGroup><BoatModule Include="${modules}" />${more}</ItemGroup></Project>`;
const row = (f, m) => `<BoatTest Include="$(MSBuildThisFileDirectory)${f}" Project="${m}" />`;
const projects = {
  'core/Tests.props': `<Project><ItemGroup>${['SkySetUp', 'StormTests', 'PlainSkyTests', 'KindTests'].map((n) => row(`Tests.Sky/${n}.cs`, 'sky')).join('\n')}\n${['RaftTests', 'WalkTests', 'HullTests', 'CaseTests', 'AskTests'].map((n) => row(`Tests.Boats/${n}.cs`, 'boats')).join('\n')}\n${row('Tests.Valley/ValleyTests.cs', 'valley')}</ItemGroup></Project>`,
  'core/Tests.Sky/Tests.Sky.csproj': project('sky', 'sky;world;maker'),
  'core/Tests.Boats/Tests.Boats.csproj': project('boats', 'boats;world;sky', '<Compile Include="../Tools/Drawn.cs;../Tools/Inked.cs" Link="Tools/%(Filename)%(Extension)" />'),
  'core/Tests.Valley/Tests.Valley.csproj': project('valley', 'world', '</ItemGroup><ItemGroup><ProjectReference Include="../Piece/Piece.csproj" />'),
};
const testMap = 'path tools/ nothing\npath unity/ nothing\npath core/ everything\npath core/Tests/ own\npath core/Tools/ nothing\npath packages/piece/ own\npath unity/Assets/StreamingAssets/Piece/ own';

function fixture() {
  const all = { ...files, ...projects };
  const tracked = Object.keys(all), read = (f) => all[f] ?? null, map = readMap(modulesText);
  all['core/GameModules.props'] = gameModulesText(gameModules({ s: survey({ tracked, read, map }), map, tracked, read }));
  const ctx = { map, s: survey({ tracked, read, map }), tm: readTestMap(testMap, new Set(map.order)), tracked, read, now: read, exists: (f) => f in all };
  return { ...ctx, layout: layout(ctx) };
}
const f = fixture();
const picked = (ctx, ...changed) => { const r = pickProjects(changed, ctx); const l = pickLong(changed, r, ctx); return l.everything ?? l.classes.map((x) => x.c); };

test('a long class is one that runs a long test: a subclass marked long is, by its own name; the class it takes its tests from is not; one marked on a test case or a case\'s source is', () => {
  assert.deepEqual(longList(f.s).map((x) => x.c), ['AskTests', 'CaseTests', 'HullEverySeedTests', 'KindTests', 'RaftTests', 'StormTests', 'ValleyTests', 'WalkTests']);
  assert.deepEqual(picked(f, 'core/Tests.Boats/HullTests.cs'), ['HullEverySeedTests', 'WalkTests']);
  assert.deepEqual(longTests(f.read).flatMap((x) => x.classes).sort(), longList(f.s).map((x) => x.c));
});

test('a set-up class is read by every long class of its project, with what it hands over', () => {
  assert.deepEqual(picked(f, game + 'Maker/Island.cs'), ['KindTests', 'StormTests']);
  assert.deepEqual(picked(f, 'core/Tests.Sky/SkySetUp.cs'), ['KindTests', 'StormTests']);
  assert.ok(!picked(f, game + 'World/Doors.cs').includes('StormTests'), 'what another class beside the set-up names is not read');
});

test('the stand-ins for Unity are read by every long class', () => {
  assert.deepEqual(picked(f, 'core/UnityMath/Mathf.cs'), longList(f.s).map((x) => x.c));
});

test('a vendored package, and the folder of data a test names a part at a time, are read by the long classes of the projects that build them', () => {
  assert.deepEqual(picked(f, 'packages/piece/Runtime/Cell.cs'), ['ValleyTests']);
  const x = longClasses(f, f.layout).find((y) => y.c === 'ValleyTests');
  assert.ok(readsOf(x, f, f.layout).has('unity/Assets/StreamingAssets/Piece/rules.json'));
});

test('a type found by reflection is read, a test file\'s own too; an assembly walked whole is every file its project compiles', () => {
  assert.deepEqual(picked(f, game + 'Sky/Calm.cs'), ['KindTests', 'WalkTests']);
  assert.deepEqual(picked(f, 'core/Tests.Sky/PlainSkyTests.cs'), ['KindTests']);
  assert.deepEqual(picked(f, game + 'Boats/Canoe.cs'), ['WalkTests']);
});

test('what runs as the game loads is read by every class that compiles it, and a partial type by its every file', () => {
  assert.deepEqual(picked(f, game + 'World/Loads.cs'), longList(f.s).map((x) => x.c));
  assert.deepEqual(picked(f, game + 'Maker/LaneFilled.cs'), ['KindTests', 'StormTests']);
  assert.deepEqual(picked(f, game + 'Boats/RaftDeck.cs'), ['RaftTests', 'WalkTests']);
});

test('a class reads the files it reaches, not every file of their modules', () => {
  assert.deepEqual(picked(f, game + 'World/Doors.cs'), ['WalkTests']);
  assert.ok(picked(f, game + 'World/Seeded.cs').includes('RaftTests'));
});

test('a gone file runs the long classes that read its module', () => {
  assert.deepEqual(picked(f, game + 'Boats/Gone.cs'), ['RaftTests', 'WalkTests']);
});

test('two helpers in one Compile row are two files', () => {
  assert.deepEqual(readProject(projects['core/Tests.Boats/Tests.Boats.csproj'], 'core/Tests.Boats/Tests.Boats.csproj').helpers, ['core/Tools/Drawn.cs', 'core/Tools/Inked.cs']);
  assert.deepEqual(pickProjects(['core/Tools/Inked.cs'], f).projects, ['core/Tests.Boats/Tests.Boats.csproj']);
  assert.deepEqual(picked(f, 'core/Tools/Inked.cs'), ['WalkTests']);
});

test('the pass record carries every file whose change picks the class', () => {
  const classes = longClasses(f, f.layout);
  const before = new Map(hashed(classes, f, f.layout, f.read, 'v').map((x) => [x.c, x.hash]));
  for (const file of Object.keys(files).filter((x) => x.endsWith('.cs') || x.endsWith('.json'))) {
    const changed = (x) => (x === file ? f.read(x) + '\n' : f.read(x));
    const moved = hashed(classes, f, f.layout, changed, 'v').filter((x) => x.hash !== before.get(x.c)).map((x) => x.c);
    const r = picked(f, file);
    if (Array.isArray(r)) assert.deepEqual(moved, r, file);
  }
});

test('a class picked by a name that ran no test is never a pass, even from a clean run', () => {
  const record = { classes: { A: { hash: '0' } } };
  const said = settle(record, [{ c: 'A', p: 'p', hash: '1' }, { c: 'B', p: 'p', hash: '2' }], new Map([['B', { passed: 1, failed: 0, skipped: 0 }]]), true);
  assert.deepEqual(said, { passed: ['B'], failed: [], unknown: [], empty: ['A'] });
  assert.deepEqual(Object.keys(record.classes), ['B']);
});

const ctx = load();
const real = { ...ctx, layout: layout(ctx) };
const weather = ['StormTests', 'FogTests', 'CalmTests', 'WeatherTests', 'GreatStormTests', 'HomeWindTests', 'StormPassTests', 'StormDiscTests', 'WeatherKindTests', 'WorldWrapTests', 'AfternoonStormsMeasureTests', 'EditorNumbersTests'];
const picks = (file, classes) => { const got = picked(real, file); for (const c of classes) assert.ok(got.includes(c), `${file} picks ${c}, not only ${got}`); return got; };

test('the repository: each miss experiment #1497 found is picked', () => {
  for (const x of ['IslandMaker/CityIslands.cs', 'IslandMaker/IslandShape.cs', 'IslandMaker/IslandRecipe.cs', 'IslandMaker/WorldSites.cs', 'IslandMaker/City/BoneKit.cs', 'MadeIslands/NearestCity.cs']) picks(game + x, weather);
  assert.equal(picks('core/UnityMath/Mathf.cs', weather).length, longList(real.s).length);
  picks('packages/com.anweather.chemistry-core/Runtime/World.cs', ['ValleyChemistryTests']);
  picks(game + 'BoatPlan/ShipPlan.cs', ['IslandsKeptTests']);
  picks('core/Islands/BaysTool.cs', ['IslandShoreTests', 'IslandsKeptTests']);
  picks('core/Islands/PlanExport.cs', ['PlanExportTests']);
  picks('core/Tests.Goals/BarterTests.cs', ['PlayedCrewTests']);
  picks(game + 'Sea/Surf.cs', ['CityShoreTests']);
  picks(game + 'Play/PlanFacesFilled.cs', ['StormTests', 'ShipSailsTests']);
  picks('core/Tests.Landplan/GrownHomeTests.cs', ['GrownHomeEverySeedTests', 'GrownExtentEverySeedTests', 'GrownHillPathEverySeedTests']);
  picks('core/Tests.Integration.Sailing/StormSeaRaftTests.cs', ['StormSeaRaftTests']);
});

test('the repository: the broad files that ran the ship\'s hours of tests, none of which run them, no longer do', () => {
  for (const x of ['Doors/KeptDoors.cs', 'Chances/ChanceBook.cs', 'Land/Tow.cs', 'Boats/MastLightning.cs', 'Boats/Ramming.cs']) assert.ok(!picked(real, game + x).includes('ShipSailsTests'), x);
});

test('the repository: an experiment kept in core/Experiments runs no test, its own project file too, but for a file a test project compiles, which runs that project', () => {
  const experiments = ctx.tracked.filter((f) => f.startsWith('core/Experiments/'));
  const compiled = experiments.filter((f) => ctx.s.units.has(f) || ctx.s.helpers.has(f)), kept = experiments.filter((f) => !compiled.includes(f));
  assert.ok(kept.some((f) => f.endsWith('.csproj')) && kept.some((f) => f.endsWith('.cs')));
  assert.ok(compiled.includes('core/Experiments/PeopleInTheWind/Walker.cs'));
  for (const f of compiled) {
    const { projects } = pickProjects([f], real);
    assert.ok(projects.length > 0 && projects.every((p) => real.now(p).includes(f.slice('core/'.length))), f);
  }
  assert.ok(!real.now('core/Boat.Core.sln').includes('Experiments'));
  assert.deepEqual(picked(real, ...kept), []);
  const ram = game + 'Boats/Ramming.cs';
  assert.ok(picked(real, ram).includes('RamTests'));
  assert.deepEqual(picked(real, ...kept, ram), picked(real, ram), 'the experiments beside a change add nothing to what it runs by itself');
});

test('the repository: the pass record of every long class carries what it reads', () => {
  for (const x of longClasses(real, real.layout)) {
    const kept = new Set(inputsOf(x, real, real.layout));
    for (const r of readsOf(x, real, real.layout)) assert.ok(kept.has(r), `${x.c}: ${r}`);
  }
  assert.deepEqual(check({ ...real, read: real.now }), []);
});
