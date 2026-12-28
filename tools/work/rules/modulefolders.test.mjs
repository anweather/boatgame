// The modules' own folders' rule (R25, R26), tools/work/rules/modulefolders.mjs: a cut module with its CLAUDE.md, shaders, core tests, scene parts and Unity tests inside its folder passes; each of them outside, or the CLAUDE.md missing, fails; a Unity test in the shared Editor/Tests/ naming only cut assemblies fails, one naming the rest of the game stays; and the repository holds it.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { folderFindings } from './modulefolders.mjs';

const B = 'unity/Assets/Boat/';
const mapText = `module world uses
module sea uses world
module play uses world sea
module editor uses *
module tests uses *
assembly Boat.World Scripts/World/ world
assembly Boat.Sea Scripts/Sea/ sea
assembly Boat.Parts Editor/Parts/ +Boat.World +Boat.Sea
assembly Assembly-CSharp - play
assembly Boat.Editor Editor/ editor
assembly Boat.Tests Editor/Tests/ tests
assembly Boat.Sea.Tests Scripts/Sea/Tests/ +Boat.World +Boat.Sea +UnityEngine.TestRunner
place Scripts/Sea/Editor/ Boat.Parts
place Scripts/Sea/Tests/ Boat.Sea.Tests
Editor/ editor
Editor/Tests/ tests
Scripts/*/Editor/ editor
Scripts/*/Tests/ tests
Scripts/Play/ play
Shaders/ sea
Scripts/World/ world
Scripts/Sea/ sea
`;
const tests = (file) => `<Project><ItemGroup><BoatTest Include="${file}" Project="sea" /></ItemGroup></Project>`;
const good = () => ({
  paths: [B + 'Scripts/World/CLAUDE.md', B + 'Scripts/Sea/CLAUDE.md', B + 'Editor/Parts/CLAUDE.md', B + 'Scripts/Sea/Shaders/Sea.shader', B + 'Scripts/Sea/Editor/SeaPart.cs', B + 'Scripts/Sea/Editor/Boat.Parts.asmref'],
  texts: new Map([[B + 'Scripts/Sea/Editor/SeaPart.cs', 'public class SeaPart : ScenePart { }'], [B + 'Editor/Parts/ScenePart.cs', 'public abstract class ScenePart { }'], [B + 'Scripts/Sea/Swell.cs', 'public static class Swell { }'], [B + 'Scripts/Play/Sailor.cs', 'public class Sailor { }'], [B + 'Scripts/Sea/Tests/SwellTests.cs', 'public class SwellTests { [Test] public void Rises() { Swell.Height(); } }']]),
  mapText,
  testsText: tests('$(MSBuildThisFileDirectory)Tests.Sea/SeaTests.cs'),
  cut: ['Boat.World', 'Boat.Sea', 'Boat.Parts', 'Boat.Sea.Tests'],
});

test('a module with everything in its folder passes', () => {
  const r = folderFindings(good());
  assert.deepEqual(r.errors, []);
  assert.deepEqual(r.counts, { claude: 3, shaders: 1, tests: 1, parts: 1, unityTests: 1, editorTests: 0 });
});

test('each thing outside its module\'s folder fails', () => {
  const g = good();
  g.paths = g.paths.filter((p) => p !== B + 'Scripts/World/CLAUDE.md' && p !== B + 'Scripts/Sea/Editor/Boat.Parts.asmref');
  g.paths.push(B + 'Shaders/Wake.shader');
  g.texts.set(B + 'Editor/Parts/SkyPart.cs', 'public class SkyPart : ScenePart { }');
  g.testsText = tests('$(CoreTests)SeaTests.cs');
  const r = folderFindings(g);
  assert.equal(r.errors.length, 5);
  assert.match(r.errors.join('\n'), /Boat\.World has no CLAUDE\.md/);
  assert.match(r.errors.join('\n'), /Shaders\/Wake\.shader: module: a shader of Boat\.Sea outside its folder/);
  assert.match(r.errors.join('\n'), /core\/Tests\/SeaTests\.cs: module: a core test of Boat\.Sea outside core\/Tests\.Sea\//);
  assert.match(r.errors.join('\n'), /Editor\/Parts\/SkyPart\.cs: module: a scene part in the shared/);
  assert.match(r.errors.join('\n'), /has no Boat\.Parts\.asmref/);
});

test('a Unity test outside its module\'s Tests/ fails, and one in Editor/Tests/ naming only cut assemblies fails', () => {
  const g = good();
  g.texts.set(B + 'Scripts/Sea/SwellMoreTests.cs', 'public class SwellMoreTests { [Test] public void Falls() { } }');
  g.texts.set(B + 'Editor/Tests/SwellAgainTests.cs', 'public class SwellAgainTests { [Test] public void Rises() { Swell.Height(); } }');
  const r = folderFindings(g);
  assert.equal(r.errors.length, 2);
  assert.match(r.errors.join('\n'), /SwellMoreTests\.cs: module: a Unity test of Boat\.Sea outside its Tests\/ folder/);
  assert.match(r.errors.join('\n'), /SwellAgainTests\.cs: module: a Unity test naming only cut assemblies \(Boat\.Sea\): git mv it .* into unity\/Assets\/Boat\/Scripts\/Sea\/Tests\//);
});

test('a Unity test in Editor/Tests/ naming the rest of the game stays, and is counted; a core row of a cut module there too', () => {
  const g = good();
  g.texts.set(B + 'Editor/Tests/SailorTests.cs', 'public class SailorTests { [Test] public void Sails() { new Sailor(); Swell.Height(); } }');
  g.testsText = tests('$(EditorTests)SailorTests.cs');
  const r = folderFindings(g);
  assert.deepEqual([r.errors, r.counts.editorTests], [[], 1]);
});

test('a core row whose file is in another module\'s Tests/ fails', () => {
  const g = good();
  g.paths.push(B + 'Scripts/World/CLAUDE.md');
  g.texts.set(B + 'Scripts/World/Tests/WorldTests.cs', 'public class WorldTests { [Test] public void Is() { } }');
  g.testsText = tests('$(Game)World/Tests/WorldTests.cs');
  const r = folderFindings(g);
  assert.ok(r.errors.some((e) => /WorldTests\.cs: module: a core test of Boat\.Sea outside/.test(e)), r.errors.join('\n'));
});

test('the repository holds it', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const paths = execFileSync('git', ['ls-files', '--cached', '--others', '--exclude-standard'], { cwd: root, encoding: 'utf8', maxBuffer: 1 << 28 }).split('\n').filter(Boolean);
  const texts = new Map(paths.filter((p) => p.startsWith(B) && p.endsWith('.cs')).map((p) => [p, readFileSync(root + p, 'utf8')]));
  const cut = paths.filter((p) => p.startsWith(B) && p.endsWith('.asmdef')).map((p) => p.split('/').pop().replace(/\.asmdef$/, ''));
  const r = folderFindings({ paths, texts, mapText: readFileSync(root + 'tools/work/modules.txt', 'utf8'), testsText: readFileSync(root + 'core/Tests.props', 'utf8'), cut });
  assert.deepEqual(r.errors, []);
  assert.ok(r.counts.shaders >= 50 && r.counts.tests >= 120 && r.counts.parts >= 10 && r.counts.unityTests >= 20, JSON.stringify(r.counts));
});

test('the Editor\'s own assembly needs its CLAUDE.md, and its parts and the tests naming it stay where they are (R24)', () => {
  const g = good();
  g.cut.push('Boat.Editor', 'Boat.Tests');
  g.texts.set(B + 'Editor/NetPart.cs', 'public class NetPart : ScenePart { }');
  g.texts.set(B + 'Editor/Tests/NetPartTests.cs', 'public class NetPartTests { [Test] public void Lays() { new NetPart(); } }');
  g.paths.push(B + 'Editor/SurfCheck.compute');
  const r = folderFindings(g);
  assert.deepEqual(r.errors, [B + 'Editor/: module: Boat.Editor has no CLAUDE.md (R25): what it is and is not, its faces, what it may reference, its shaders and tests, how to prove a change, its gotchas, its doc']);
  assert.equal(r.counts.editorTests, 1);
  g.paths.push(B + 'Editor/CLAUDE.md');
  assert.deepEqual(folderFindings(g).errors, []);
});
