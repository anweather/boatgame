// The test projects' check (T104, tools/lib/testprojects.mjs): the real projects hold; a stale module file, a test file in two projects, a module a project's files use and it does not compile, one the map does not allow without its reason, and one compiled for nothing each fail it.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { load } from '../check/picked.mjs';
import { check, extras, readTests, readProject, toRepo, toMsbuild, gameModulesText, gameModules, testsProps, projectName, projectPath, isModuleProject, isIntegration } from './testprojects.mjs';

const ctx = load();
const base = { ...ctx, read: ctx.now };
const edited = (file, change) => ({ ...base, read: (f) => (f === file ? change(ctx.now(f)) : ctx.now(f)) });

test('the real test projects hold, and each test file the core builds runs in one of them', () => {
  assert.deepEqual(check(base), []);
  const listed = readTests(ctx.now(testsProps)).map((t) => t.file);
  assert.equal(new Set(listed).size, listed.length);
  for (const [, f] of ctx.s.classes) assert.ok(listed.includes(f), `${f} is listed`);
});

test('paths go between the repository and the props both ways', () => {
  for (const f of ['unity/Assets/Boat/Scripts/Sea/SeaWaves.cs', 'unity/Assets/Boat/Editor/WeatherTables.cs', 'core/UnityMath/Mathf.cs']) assert.equal(toRepo(toMsbuild(f)), f);
  assert.equal(toRepo('$(EditorTests)FogTests.cs'), 'unity/Assets/Boat/Editor/Tests/FogTests.cs');
  assert.equal(toRepo('$(CoreTests)RaftTests.cs'), 'core/Tests/RaftTests.cs');
});

test('a stale module file fails', () => {
  const rows = gameModules(base).map((r) => (r.file.endsWith('/Seeded.cs') ? { ...r, module: 'sea' } : r));
  const problems = check({ ...base, read: (f) => (f === 'core/GameModules.props' ? gameModulesText(rows) : ctx.now(f)) });
  assert.ok(problems.some((p) => /GameModules\.props is stale/.test(p)), problems.join('\n'));
});

test('a test file in two projects fails', () => {
  const problems = check(edited(testsProps, (t) => t.replace('<BoatTest Include="$(MSBuildThisFileDirectory)Tests.Goals/GoalsTests.cs" Project="goals" />', '<BoatTest Include="$(MSBuildThisFileDirectory)Tests.Goals/GoalsTests.cs" Project="goals" />\n    <BoatTest Include="$(MSBuildThisFileDirectory)Tests.Goals/GoalsTests.cs" Project="world" />')));
  assert.ok(problems.some((p) => /GoalsTests\.cs is listed for goals and world/.test(p)), problems.join('\n'));
});

test('a module a project uses and does not compile, one not allowed without Why, and one compiled for nothing each fail', () => {
  const sky = 'core/Tests.Sky/Tests.Sky.csproj';
  const less = check(edited(sky, (t) => t.replace(/\s*<BoatModule Include="editor"[^>]*\/>/, '')));
  assert.ok(less.some((p) => /Tests\.Sky\.csproj uses editor .* and does not compile it/.test(p)), less.join('\n'));
  const bare = check(edited(sky, (t) => t.replace(/<BoatModule Include="editor"[^>]*\/>/, '<BoatModule Include="editor" />')));
  assert.ok(bare.some((p) => /sky may not use editor .* says Why/.test(p)), bare.join('\n'));
  const goals = 'core/Tests.Goals/Tests.Goals.csproj';
  const more = check(edited(goals, (t) => t.replace('<BoatModule Include="goals;world" />', '<BoatModule Include="goals;world" />\n    <BoatModule Include="life" Why="none" />')));
  assert.ok(more.some((p) => /Tests\.Goals\.csproj compiles life and none of its files uses it/.test(p)), more.join('\n'));
});

test('a project reads its module, its modules with their reasons and its helpers', () => {
  const r = readProject('<TestModule>boats</TestModule><BoatModule Include="boats;world" /><BoatModule Include="player" Why="QuickRun" /><Compile Include="../Tests/PlainBody.cs" />', 'core/Tests.Boats/Tests.Boats.csproj');
  assert.equal(r.module, 'boats');
  assert.deepEqual(r.modules, [{ module: 'boats', why: null }, { module: 'world', why: null }, { module: 'player', why: 'QuickRun' }]);
  assert.deepEqual(r.helpers, ['core/Tests/PlainBody.cs']);
});

test('an integration project (T141) is named for its area, may compile any module without Why, and each of its test files says Why', () => {
  assert.equal(projectName('integration.sailing'), 'Tests.Integration.Sailing');
  assert.equal(projectPath('integration.sailing'), 'core/Tests.Integration.Sailing/Tests.Integration.Sailing.csproj');
  assert.equal(projectPath('sky'), 'core/Tests.Sky/Tests.Sky.csproj');
  assert.ok(isModuleProject(projectPath('integration.sailing')) && isModuleProject(projectPath('sky')));
  assert.ok(isIntegration('integration.save') && !isIntegration('save'));
  const sailing = extras(base).find((e) => e.module === 'integration.sailing');
  assert.ok(sailing.modules.some((m) => m.module === 'player' && !m.why));
  assert.deepEqual(sailing.extra, []);
  const bare = check(edited(testsProps, (t) => t.replace(/(Tests\.Integration\.Sailing\/QuickRunTests\.cs" Project="integration\.sailing") Why="[^"]*"/, '$1')));
  assert.ok(bare.some((p) => /QuickRunTests\.cs runs in Tests\.Integration\.Sailing: its row .* says Why/.test(p)), bare.join('\n'));
  const odd = 'core/Tests.Integration.Save/Tests.Integration.Save.csproj';
  const wrong = check(edited(odd, (t) => t.replace('<TestModule>integration.save</TestModule>', '<TestModule>integration.Save2</TestModule>')));
  assert.ok(wrong.some((p) => /Tests\.Integration\.Save\.csproj: its TestModule integration\.Save2 is not/.test(p)), wrong.join('\n'));
});

test('the module projects T141 narrowed hold only their own module and what the map lets it use, but the reaches named in their rows', () => {
  const beyond = Object.fromEntries(extras(base).map((e) => [e.module, e.extra.map((m) => m.module).sort()]));
  assert.deepEqual(beyond.patches, []);
  assert.deepEqual(beyond.save, []);
  assert.deepEqual(beyond.landplan, ['citykindfaces', 'fire', 'islandmaker', 'kit', 'light', 'materials']);
  assert.deepEqual(beyond.sky, ['chances', 'citykindfaces', 'editor', 'fire', 'frame', 'islandmaker', 'kit', 'landplan', 'leaves', 'materials', 'paths', 'planfaces', 'save', 'sea']);
});

test('a module a project stands in for (R40) is not compiled nor followed, and its row says Why', () => {
  const free = 'core/Tests.Integration.Free/Tests.Integration.Free.csproj';
  assert.deepEqual(readProject(base.read(free), free, base.tracked, base.read).standIns.map((m) => m.module), ['planfaces']);
  assert.deepEqual(check(base).filter((p) => p.startsWith(free)), []);
  const without = check(edited(free, (t) => t.replace(/\s*<BoatStandIn [^>]*\/>/, '')));
  assert.ok(without.some((p) => /Tests\.Integration\.Free\.csproj uses planfaces/.test(p)), without.join('\n'));
  assert.ok(without.some((p) => /Tests\.Integration\.Free\.csproj uses landplan/.test(p)), without.join('\n'));
  const bare = check(edited(free, (t) => t.replace(/(<BoatStandIn Include="planfaces") Why="[^"]*"/, '$1')));
  assert.ok(bare.some((p) => /its BoatStandIn planfaces says Why/.test(p)), bare.join('\n'));
});

const goalsRow = '<BoatTest Include="$(MSBuildThisFileDirectory)Tests.Goals/GoalsTests.cs" Project="goals" />';
const withRow = (row) => edited(testsProps, (t) => t.replace(goalsRow, `${goalsRow}\n    ${row}`));

test('the module file missing fails, and says how to make it', () => {
  const problems = check({ ...base, exists: (f) => f !== 'core/GameModules.props' && base.exists(f) });
  assert.ok(problems.some((p) => /GameModules\.props is missing: node tools\/check\/test-projects\.mjs --write/.test(p)), problems.join('\n'));
});

test('a test file listed and not there, one the core does not build, and one for a module with no project each fail', () => {
  const gone = check(withRow('<BoatTest Include="$(MSBuildThisFileDirectory)Tests.Goals/GoneTests.cs" Project="goals" />'));
  assert.ok(gone.some((p) => /GoneTests\.cs is listed in core\/Tests\.props and is not there/.test(p)), gone.join('\n'));
  const unbuilt = check(withRow('<BoatTest Include="$(Game)Sea/SeaWaves.cs" Project="sea" />'));
  assert.ok(unbuilt.some((p) => /SeaWaves\.cs is listed in core\/Tests\.props but not built by the core/.test(p)), unbuilt.join('\n'));
  const homeless = check(edited(testsProps, (t) => t.replace(goalsRow, goalsRow.replace('Project="goals"', 'Project="nowhere"'))));
  assert.ok(homeless.some((p) => /GoalsTests\.cs: no test project for nowhere \(core\/Tests\.Nowhere\/Tests\.Nowhere\.csproj\)/.test(p)), homeless.join('\n'));
});

test("a project whose TestModule is no module of the map fails, and so does one not at its module's path", () => {
  const goals = 'core/Tests.Goals/Tests.Goals.csproj';
  const stray = check(edited(goals, (t) => t.replace('<TestModule>goals</TestModule>', '<TestModule>nosuch</TestModule>')));
  assert.ok(stray.some((p) => /Tests\.Goals\.csproj: its TestModule nosuch is not a module of tools\/work\/modules\.txt/.test(p)), stray.join('\n'));
  const misplaced = check(edited(goals, (t) => t.replace('<TestModule>goals</TestModule>', '<TestModule>life</TestModule>')));
  assert.ok(misplaced.some((p) => /Tests\.Goals\.csproj: the project for life is core\/Tests\.Life\/Tests\.Life\.csproj/.test(p)), misplaced.join('\n'));
});

test('the check run with an option it does not know fails, naming it, and checks nothing in silence', async () => {
  const { spawnSync } = await import('node:child_process');
  const r = spawnSync(process.execPath, ['tools/check/test-projects.mjs', '--chek'], { encoding: 'utf8' });
  assert.notEqual(r.status, 0);
  assert.match(`${r.stdout}${r.stderr}`, /--chek/);
});

test('every test project is in the solution, or a check that picks it beside another cannot start', () => {
  const sln = ctx.now('core/Boat.Core.sln').replaceAll('\\', '/');
  assert.deepEqual(ctx.tracked.filter((f) => isModuleProject(f) && !sln.includes(`"${f.slice('core/'.length)}"`)), []);
});
