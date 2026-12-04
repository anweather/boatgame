// The material rule (M01), tools/work/rules/materials.mjs: a substance defined outside the library is found (the kit's shader by name, a material made from the kit's or Lit, a colour written to a material, a scene part's colour on a kit material, a static colour named for a substance); comments, the library, tests and the effects that are no substance are not; the known list holds what is left and may only fall; and the repository holds to its list.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { materialFindings, materialRule, knownText, KnownFile } from './materials.mjs';

const B = 'unity/Assets/Boat/';

test('each way of defining a substance outside the library is found', () => {
  const found = materialFindings([
    [B + 'Scripts/Land/Hut.cs', [
      'class Hut {',
      '  static readonly Color Bark = new(0.4f, 0.3f, 0.2f), Gold = new(1f, 0.8f, 0f);',
      '  void A() { var m = new Material(Shader.Find("Boat/Kit")); m.color = Color.red; }',
      '  void B(Material painted) { var w = new Material(painted) { color = Color.blue }; w.SetColor("_BaseColor", Color.green); }',
      '}',
    ].join('\n')],
    [B + 'Scripts/Land/Editor/HutPart.cs', 'class HutPart {\n  void Lay() { var x = Mat("Hut wall", Kit(), new Color(0.6f, 0.5f, 0.3f), smoothness: 0.1f); }\n}'],
  ]);
  assert.deepEqual(found.map((f) => `${f.path.slice(B.length)}:${f.line} ${f.what}`), [
    "Scripts/Land/Editor/HutPart.cs:2 a scene part's colour on a kit or Lit material",
    'Scripts/Land/Hut.cs:2 a colour named for a substance (Bark)',
    "Scripts/Land/Hut.cs:3 the kit's shader found by name",
    "Scripts/Land/Hut.cs:3 a material made from the kit's, Lit or a kit look's",
    "Scripts/Land/Hut.cs:3 a colour written to a material's .color",
    "Scripts/Land/Hut.cs:4 a material made from the kit's, Lit or a kit look's",
    "Scripts/Land/Hut.cs:4 a colour written to a material's _BaseColor",
    'Scripts/Land/Hut.cs:4 a colour given to a new material',
  ]);
});

test('the library, tests, comments and the effects that are no substance are left alone', () => {
  const line = 'class X {\n  static readonly Color Stone = new(0.3f, 0.3f, 0.3f);\n  void A(Material m) { m.SetColor("_BaseColor", Color.white); }\n}';
  assert.deepEqual(materialFindings([
    [B + 'Scripts/Materials/Swatches.cs', line],
    [B + 'Scripts/Land/Tests/HutTests.cs', line],
    [B + 'Scripts/Sea/Foam.cs', line],
    [B + 'Scripts/Sky/Clouds.cs', line],
    [B + 'Scripts/Land/Quiet.cs', 'class Quiet {\n  // m.SetColor("_BaseColor", c); static readonly Color Bark = new(1f, 1f, 1f);\n  static readonly Color Gold = new(1f, 0.8f, 0f);\n}'],
  ]), []);
});

test('the known list: listed warns, unlisted or grown fails, fewer is a note', () => {
  const files = [
    [B + 'Scripts/Land/A.cs', 'class A { void F(Material m) { m.SetColor("_BaseColor", c); m.SetColor("_BaseColor", d); } }'],
    [B + 'Scripts/Land/B.cs', 'class B { void F(Material m) { m.SetColor("_BaseColor", c); } }'],
    [B + 'Scripts/Land/C.cs', 'class C { void F(Material m) { m.SetColor("_BaseColor", c); } }'],
  ];
  const r = materialRule(files, 'Scripts/Land/A.cs 1\nScripts/Land/B.cs 3\nScripts/Land/Gone.cs 2\n');
  assert.equal(r.errors.length, 2);
  assert.match(r.errors[0], /A\.cs: material: 2 substances .* 1 listed/);
  assert.match(r.errors[1], /C\.cs:1: material: .* outside the material library/);
  assert.deepEqual(r.warnings, [B + 'Scripts/Land/B.cs: 1 substance(s) defined outside the material library']);
  assert.deepEqual(r.fewer, ['Scripts/Land/B.cs 1 (3 listed)', 'Scripts/Land/Gone.cs 0 (2 listed)']);
  assert.match(knownText(r.uses), /^Scripts\/Land\/A\.cs 2$/m);
});

test('the repository holds to its known list, which names no file twice', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const paths = execFileSync('git', ['-C', root, 'ls-files', '--cached', '--others', '--exclude-standard', 'unity/Assets/Boat'], { encoding: 'utf8' }).split('\n').filter((p) => p.endsWith('.cs'));
  const known = readFileSync(root + KnownFile, 'utf8');
  const r = materialRule(paths.map((p) => [p, readFileSync(root + p, 'utf8')]), known);
  assert.deepEqual(r.errors, []);
  assert.ok(r.uses.size > 0, 'the rule finds what the study left for its later rounds');
  const rows = known.split('\n').filter((l) => l && !l.startsWith('#')).map((l) => l.split(' ')[0]);
  assert.equal(new Set(rows).size, rows.length);
});
