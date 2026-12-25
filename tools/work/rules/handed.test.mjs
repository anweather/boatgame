// The handed rule (R27), tools/work/rules/handed.mjs: Sea.Instance and Sky.Instance only in their roots; anywhere else, or in a comment or a string not, and the repository holds it.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { handedFindings, roots } from './handed.mjs';

const B = 'unity/Assets/Boat/Scripts/';

test('the singletons in their roots pass, anywhere else fails', () => {
  const ok = handedFindings([[roots.Sea, 'public sealed class SeaInScene { bool Here => Sea.Instance != null; }'], [roots.Sky, 'public sealed class SkyInScene { Sky Now => Sky.Instance; }']]);
  assert.deepEqual(ok.errors, []);
  assert.equal(ok.inRoots, 2);
  const bad = handedFindings([[B + 'Boats/Hull.cs', 'public class Hull {\n void F() { var s = Sea.Instance; var k = global::Sky.Instance; }\n}']]);
  assert.equal(bad.errors.length, 2);
  assert.match(bad.errors[0], /Boats\/Hull\.cs:2: handed: Sea\.Instance outside its root/);
  assert.match(bad.errors[1], /Sky\.Instance/);
  assert.deepEqual(handedFindings([[roots.Sky, 'class X { void F() { var s = Sea.Instance; } }']]).errors.length, 1);
});

test('a comment or a string naming them is not a use', () => {
  assert.deepEqual(handedFindings([[B + 'Play/Helm.cs', '// Sea.Instance once\nclass Helm { string s = "Sky.Instance"; }']]).errors, []);
});

test('the repository holds it', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const paths = execFileSync('git', ['-C', root, 'ls-files', '--cached', '--others', '--exclude-standard', 'unity/Assets/Boat'], { encoding: 'utf8' }).split('\n').filter((p) => p.endsWith('.cs'));
  const found = handedFindings(paths.map((p) => [p, readFileSync(root + p, 'utf8')]));
  assert.deepEqual(found.errors, []);
  assert.ok(found.inRoots > 0);
});
