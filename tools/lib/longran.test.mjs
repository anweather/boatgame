// What makes a long test class run anew by what it ran (tools/lib/longran.mjs): each way a changed line can reach its answer, on a small world of made-up files, and the ones that cannot.
import test from 'node:test';
import assert from 'node:assert/strict';
import { readMap } from '../work/rules/modules.mjs';
import { layout } from './testprojects.mjs';
import { survey } from './picked.mjs';
import { countsUnrun, keptOf, movedSince, readRan, treeOf, worldOf } from './longran.mjs';

const game = 'unity/Assets/Boat/Scripts/';
const files = {
  'tools/work/modules.txt': 'module world uses\nmodule sea uses world\nScripts/World/ world\nScripts/Sea/ sea\n',
  'core/World/World.csproj': '<Project><ItemGroup><Compile Include="$(Game)**/*.cs" /></ItemGroup></Project>',
  'core/Tests/Tests.csproj': '<Project><PropertyGroup><IsTestProject>true</IsTestProject></PropertyGroup><ItemGroup><Compile Include="../Tests.*/*.cs" /><ProjectReference Include="../World/World.csproj" /></ItemGroup></Project>',
  'core/Tests.props': '<Project><PropertyGroup><X>1</X></PropertyGroup><ItemGroup>\n<BoatTest Include="$(MSBuildThisFileDirectory)Tests.Sea/WaveTests.cs" Project="sea" />\n</ItemGroup></Project>',
  'core/GameModules.props': `<Project><ItemGroup>${['Sea/Waves', 'Sea/Foam', 'World/Seeded', 'World/Sizes'].map((f) => `<GameModuleFile Include="$(Game)${f}.cs" Module="${f.startsWith('Sea') ? 'sea' : 'world'}" />`).join('')}</ItemGroup></Project>`,
  'core/Tests.Sea/Tests.Sea.csproj': '<Project><PropertyGroup><TestModule>sea</TestModule></PropertyGroup><Import Project="../Tests.props" /><ItemGroup><BoatModule Include="sea;world" /></ItemGroup></Project>',
  'core/Tests.Sea/WaveTests.cs': '[Category("Long")] public class WaveTests { [Test] public void High() { Waves.High(); var t = File.ReadAllText("wave-table.txt"); } }',
  [`${game}Sea/Waves.cs`]: 'public static class Waves { public static float High() { if (Seeded.Of(1) > 2f) Foam.Lay(); return Sizes.Most; } }',
  [`${game}Sea/Foam.cs`]: 'public static class Foam { public static void Lay() { int a = 1; } }',
  [`${game}World/Seeded.cs`]: 'public static class Seeded { public static float Of(int s) { return s; } }',
  [`${game}World/Sizes.cs`]: 'public static class Sizes { public const float Most = 3f; public static float Half() { return Most / 2f; } }',
  'docs/wave-table.txt': '1 2 3',
};
const ran = ['WaveTests', 'Waves', 'Seeded'];

function world(changes = {}) {
  const all = Object.fromEntries(Object.entries({ ...files, ...changes }).filter(([, t]) => t != null));
  const read = (f) => all[f] ?? null, tracked = Object.keys(all);
  const map = readMap(read('tools/work/modules.txt'));
  const ctx = { tracked, read, map, s: survey({ tracked, read, map }) };
  return worldOf(ctx, layout(ctx), '8');
}

const x = { c: 'WaveTests', p: 'core/Tests.Sea/Tests.Sea.csproj', file: 'core/Tests.Sea/WaveTests.cs' };
const before = world(), tree = treeOf(before), kept = keptOf(x, ran, before, tree);
const moved = (changes) => movedSince(x, kept, tree.files, world(changes));
const edit = (f, a, b) => { assert.ok(files[f].includes(a)); return { [f]: files[f].replace(a, b) }; };

test('nothing changed: not run again', () => assert.equal(moved({}), null));

test('a changed line in a file it ran makes it anew, and so does that file gone', () => {
  assert.match(moved(edit(`${game}World/Seeded.cs`, 'return s;', 'return s + 1;')), /runs .*Seeded\.cs/);
  assert.match(moved(edit('core/Tests.Sea/WaveTests.cs', 'Waves.High();', 'Waves.High(); Waves.High();')), /runs .*WaveTests/);
  assert.match(moved({ [`${game}Sea/Waves.cs`]: null }), /runs/);
});

test('a line in a method it never ran does not, but a constant beside it does', () => {
  assert.equal(moved(edit(`${game}Sea/Foam.cs`, 'int a = 1;', 'int a = 2;')), null);
  assert.equal(moved(edit(`${game}World/Sizes.cs`, 'Most / 2f', 'Most / 3f')), null);
  assert.match(moved(edit(`${game}World/Sizes.cs`, 'Most = 3f', 'Most = 4f')), /a constant.*Sizes/);
});

test('a data file it names, and how its tests are built', () => {
  assert.match(moved({ 'docs/wave-table.txt': '1 2 4' }), /reads docs\/wave-table/);
  assert.match(moved(edit('core/Tests.props', '<X>1</X>', '<X>2</X>')), /built/);
});

test('a row added to the shared lists for a file nobody runs does not', () => {
  const row = `<GameModuleFile Include="$(Game)Sea/Spray.cs" Module="sea" />`;
  assert.equal(moved({ ...edit('core/GameModules.props', '</ItemGroup>', `${row}</ItemGroup>`), [`${game}Sea/Spray.cs`]: 'public static class Spray { public static int A() { return 1; } }' }), null);
});

test('a new file with more of a type it ran makes it anew', () => {
  const row = `<GameModuleFile Include="$(Game)Sea/WavesMore.cs" Module="sea" />`;
  assert.match(moved({
    ...edit('core/GameModules.props', '</ItemGroup>', `${row}</ItemGroup>`),
    ...edit(`${game}Sea/Foam.cs`, 'int a = 1;', 'int a = 2; new MoreWaves();'),
    ...edit(`${game}Sea/Waves.cs`, 'Foam.Lay()', 'Foam.Lay()'),
    [`${game}Sea/WavesMore.cs`]: 'public class MoreWaves {} public static partial class Waves { static int more = 1; }',
  }), /more of a type|runs/);
});

test('what counts without running: constants, fields, enums and bases, never a method body', () => {
  const said = countsUnrun('class A : B { const int C = 1; [Range(0, 1)] public float f = 2f; enum E { X = 4 } int P { get { return 9; } } int F() { const int no = 7; return 8; } (int, int) pair; static readonly int[] a = { 5, 6 }; int G() => 10; }');
  for (const s of ['class A : B', 'C = 1', 'f = 2f', 'X = 4', 'pair', '5, 6']) assert.ok(said.includes(s), `${s} in ${said}`);
  for (const s of ['8', '10', '7']) assert.ok(!said.includes(s), `${s} in ${said}`);
});

test('a listing that heard fewer methods than were compiled is no listing', () => {
  assert.deepEqual(readRan('compiled 3, heard 4\nWaves\nSeeded\n'), ['Waves', 'Seeded']);
  assert.equal(readRan('compiled 9, heard 4\nWaves\n'), null);
  assert.equal(readRan(''), null);
});
