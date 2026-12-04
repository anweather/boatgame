// The unused reference rule (M01), tools/work/rules/references.mjs: an .asmdef reference whose types nothing in the assembly names is found, one named (an attribute by its short name too, a file of an .asmref's folder too) is not, a deeper assembly's files are not the outer one's, Boat.Analyzers and packages are not read; the known list holds what is left and a listed one gone is a note; and the repository holds to its list.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { unusedReferences, referenceRule, knownText, KnownFile } from './references.mjs';

const B = 'unity/Assets/Boat/';
const asm = (name, refs) => JSON.stringify({ name, references: refs });
const defs = new Map([
  [B + 'Scripts/World/Boat.World.asmdef', asm('Boat.World', ['Boat.Analyzers'])],
  [B + 'Scripts/Materials/Boat.Materials.asmdef', asm('Boat.Materials', ['Boat.World', 'Boat.Analyzers'])],
  [B + 'Scripts/Land/Boat.Land.asmdef', asm('Boat.Land', ['Boat.World', 'Boat.Materials', 'Boat.Analyzers', 'Unity.InputSystem'])],
  [B + 'Scripts/Sound/Boat.Sound.asmdef', asm('Boat.Sound', ['Boat.World', 'Boat.Materials', 'Boat.Land', 'Boat.Analyzers'])],
  [B + 'Scripts/Land/Tests/Boat.Land.Tests.asmdef', asm('Boat.Land.Tests', ['Boat.Land', 'Boat.Materials', 'Boat.TestKit'])],
  [B + 'Editor/TestKit/Boat.TestKit.asmdef', asm('Boat.TestKit', [])],
  [B + 'Editor/Parts/Boat.Parts.asmdef', asm('Boat.Parts', ['Boat.Materials', 'Boat.Sound'])],
  [B + 'Scripts/Land/Editor/Boat.Parts.asmref', JSON.stringify({ reference: 'Boat.Parts' })],
  [B + 'Analyzers/Boat.Analyzers.asmdef', asm('Boat.Analyzers', [])],
]);
const files = new Map([
  [B + 'Scripts/World/GameClock.cs', 'public static class GameClock { public static double Time; }'],
  [B + 'Analyzers/AnalyzersScope.cs', 'class AnalyzersScope { }'],
  [B + 'Scripts/Materials/Swatch.cs', 'public readonly struct Swatch { }\npublic enum KitLook { Plank }'],
  [B + 'Scripts/Land/Hut.cs', 'public class Hut {\n  // KitLook in a comment is no use\n  KitLook look = KitLook.Plank; double t = GameClock.Time;\n}'],
  [B + 'Scripts/Sound/Bell.cs', 'public class Bell {\n  string KitLook = "a member, not the type";\n  Hut hut;\n}'],
  [B + 'Scripts/Land/Tests/HutTests.cs', '[NonParallelizable] public class HutTests { Hut hut; }'],
  [B + 'Editor/TestKit/NonParallelizableAttribute.cs', 'public sealed class NonParallelizableAttribute : System.Attribute { }'],
  [B + 'Scripts/Land/Editor/HutPart.cs', 'public class HutPart { Swatch s; }'],
]);

test('a reference whose types nothing in the assembly names is found', () => {
  const r = unusedReferences(files, defs);
  assert.deepEqual(r.unused.map((u) => `${u.assembly} ${u.reference}`).sort(), [
    'Boat.Land.Tests Boat.Materials',
    'Boat.Materials Boat.World',
    'Boat.Parts Boat.Sound',
    'Boat.Sound Boat.Materials',
    'Boat.Sound Boat.World',
  ]);
  assert.equal(r.unused.find((u) => u.assembly === 'Boat.Sound' && u.reference === 'Boat.Materials').at, B + 'Scripts/Sound/Boat.Sound.asmdef');
});

test('the known list holds what is left, may only shrink, and names what is gone', () => {
  const none = referenceRule(files, defs, '');
  assert.equal(none.errors.length, 5);
  assert.match(none.errors.find((e) => e.includes('Boat.Sound references Boat.Materials')), /^unity\/Assets\/Boat\/Scripts\/Sound\/Boat\.Sound\.asmdef: reference: Boat\.Sound references Boat\.Materials, and nothing in it names a type of Boat\.Materials/);
  const list = knownText(none.unused);
  assert.deepEqual(referenceRule(files, defs, list).errors, []);
  const trimmed = new Map([...defs, [B + 'Scripts/Sound/Boat.Sound.asmdef', asm('Boat.Sound', ['Boat.World', 'Boat.Land'])]]);
  const after = referenceRule(files, trimmed, list);
  assert.deepEqual(after.errors, []);
  assert.deepEqual(after.gone, ['Boat.Sound Boat.Materials']);
  const grown = new Map([...defs, [B + 'Scripts/Land/Boat.Land.asmdef', asm('Boat.Land', ['Boat.World', 'Boat.Materials', 'Boat.TestKit'])]]);
  const more = referenceRule(files, grown, list);
  assert.equal(more.errors.length, 1);
  assert.match(more.errors[0], /Boat\.Land references Boat\.TestKit/);
});

test('the repository holds its list', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const tracked = execFileSync('git', ['ls-files', 'unity/Assets/Boat'], { cwd: root, encoding: 'utf8' }).split('\n');
  const cs = new Map(tracked.filter((f) => f.endsWith('.cs')).map((f) => [f, readFileSync(root + f, 'utf8')]));
  const found = new Map(tracked.filter((f) => /\.asm(def|ref)$/.test(f)).map((f) => [f, readFileSync(root + f, 'utf8')]));
  const r = referenceRule(cs, found, readFileSync(root + KnownFile, 'utf8'));
  assert.deepEqual(r.errors, []);
  assert.ok(r.read >= 300, `${r.read} references read`);
  assert.ok(!r.unused.some((u) => u.reference === 'Boat.Materials'), 'every reference to the material library is used (M01)');
});
