// The unity-time rule (X49), tools/work/rules/unitytime.mjs: a shader reading Unity's _Time fails, the effects' clock passes, a comment or another name with _Time in it passes, and the repository holds it.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { unityTimeFindings, shaderKinds } from './unitytime.mjs';

const S = 'unity/Assets/Boat/Scripts/Land/Shaders/';

test("a read of Unity's time fails, on the line it is on", () => {
  const bad = unityTimeFindings([[S + 'Flame.shader', 'Shader "X" {\n  float t = _Time.y;\n  float s = _SinTime.w;\n}'], [S + 'Fire.hlsl', 'float f() { return _Time.x; }']]);
  assert.equal(bad.errors.length, 3);
  assert.match(bad.errors[0], /Flame\.shader:2: unity time/);
  assert.match(bad.errors[1], /Flame\.shader:3:/);
  assert.match(bad.errors[2], /Fire\.hlsl:1:/);
});

test('the effects clock, comments, other names and C# pass', () => {
  const ok = unityTimeFindings([
    [S + 'Flame.shader', '// it once read _Time.y\nfloat t = _EffectTime; /* _Time */ float u = _SmallTime; float v = my_Time;'],
    ['unity/Assets/Boat/Scripts/Sea/SmallWaves.cs', 'int id = Shader.PropertyToID("_Time");'],
  ]);
  assert.deepEqual(ok.errors, []);
});

test("no shader of the game's reads Unity's time", () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const paths = execFileSync('git', ['ls-files', 'unity/Assets/Boat'], { cwd: root, encoding: 'utf8' }).split('\n').filter((p) => shaderKinds.some((k) => p.endsWith(k)));
  assert.ok(paths.length > 10);
  assert.deepEqual(unityTimeFindings(paths.map((p) => [p, readFileSync(root + p, 'utf8')])).errors, []);
});
