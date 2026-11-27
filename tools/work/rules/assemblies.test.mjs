// The sealed assemblies' rule (T111, tools/work/rules/assemblies.mjs): the real code holds it, and a game file outside the city naming the city's look fails it while the city's own code naming it passes.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { sealedFindings } from './assemblies.mjs';

const look = 'unity/Assets/Boat/Scripts/City/Look/';
const files = (more) => new Map([
  [look + 'KitDrawn.cs', 'public static class KitDrawn { public static void Draw() { } }'],
  ['unity/Assets/Boat/Scripts/City/CityScene.cs', 'public class CityScene { void A() { KitDrawn.Draw(); } }'],
  ...more,
]);

test('the city\'s look is named only by the city\'s own code', () => {
  assert.deepEqual(sealedFindings(files([])).errors, []);
  const sea = 'unity/Assets/Boat/Scripts/Sea/Sea.cs';
  const r = sealedFindings(files([[sea, 'public class Sea {\n  void A() { KitDrawn.Draw(); }\n}']]));
  assert.equal(r.errors.length, 1);
  assert.match(r.errors[0], /^unity\/Assets\/Boat\/Scripts\/Sea\/Sea\.cs:2: assembly: names KitDrawn of Boat\.CityLook/);
});

test('the repository holds it', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const tracked = execFileSync('git', ['ls-files', 'unity/Assets/Boat'], { cwd: root, encoding: 'utf8' }).split('\n').filter((f) => f.endsWith('.cs'));
  const all = new Map(tracked.map((f) => [f, readFileSync(root + f, 'utf8')]));
  const r = sealedFindings(all);
  assert.deepEqual(r.errors, []);
  assert.ok(r.types >= 10, `${r.types} types found in the city's sealed assemblies`);
});
