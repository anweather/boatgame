// The modules' own folders' rule (R25), tools/work/rules/modulefolders.mjs: a cut module with its CLAUDE.md, shaders, core tests and scene parts inside its folder passes; each of them outside, or the CLAUDE.md missing, fails; and the repository holds it.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { folderFindings } from './modulefolders.mjs';

const B = 'unity/Assets/Boat/';
const mapText = `module world uses
module sea uses world
module editor uses *
assembly Boat.World Scripts/World/ world
assembly Boat.Sea Scripts/Sea/ sea
assembly Boat.Parts Editor/Parts/ +Boat.World +Boat.Sea
assembly Boat.Editor Editor/ editor
place Scripts/Sea/Editor/ Boat.Parts
Editor/ editor
Scripts/*/Editor/ editor
Shaders/ sea
Scripts/World/ world
Scripts/Sea/ sea
`;
const tests = (file) => `<Project><ItemGroup><BoatTest Include="${file}" Project="sea" /></ItemGroup></Project>`;
const good = () => ({
  paths: [B + 'Scripts/World/CLAUDE.md', B + 'Scripts/Sea/CLAUDE.md', B + 'Editor/Parts/CLAUDE.md', B + 'Scripts/Sea/Shaders/Sea.shader', B + 'Scripts/Sea/Editor/SeaPart.cs', B + 'Scripts/Sea/Editor/Boat.Parts.asmref'],
  texts: new Map([[B + 'Scripts/Sea/Editor/SeaPart.cs', 'public class SeaPart : ScenePart { }'], [B + 'Editor/Parts/ScenePart.cs', 'public abstract class ScenePart { }']]),
  mapText,
  testsText: tests('$(MSBuildThisFileDirectory)Tests.Sea/SeaTests.cs'),
  cut: ['Boat.World', 'Boat.Sea', 'Boat.Parts'],
});

test('a module with everything in its folder passes', () => {
  const r = folderFindings(good());
  assert.deepEqual(r.errors, []);
  assert.deepEqual(r.counts, { claude: 3, shaders: 1, tests: 1, parts: 1, editorTests: 0 });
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

test('an Editor test of a cut module is counted, not failed, until the Editor\'s tests are an assembly', () => {
  const g = good();
  g.testsText = tests('$(EditorTests)SwellTests.cs');
  const r = folderFindings(g);
  assert.deepEqual([r.errors, r.counts.editorTests], [[], 1]);
});

test('the repository holds it', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const paths = execFileSync('git', ['ls-files', '--cached', '--others', '--exclude-standard'], { cwd: root, encoding: 'utf8' }).split('\n').filter(Boolean);
  const texts = new Map(paths.filter((p) => p.startsWith(B) && p.endsWith('.cs')).map((p) => [p, readFileSync(root + p, 'utf8')]));
  const cut = paths.filter((p) => p.startsWith(B) && p.endsWith('.asmdef')).map((p) => p.split('/').pop().replace(/\.asmdef$/, ''));
  const r = folderFindings({ paths, texts, mapText: readFileSync(root + 'tools/work/modules.txt', 'utf8'), testsText: readFileSync(root + 'core/Tests.props', 'utf8'), cut });
  assert.deepEqual(r.errors, []);
  assert.ok(r.counts.shaders >= 50 && r.counts.tests >= 120 && r.counts.parts >= 10, JSON.stringify(r.counts));
});
