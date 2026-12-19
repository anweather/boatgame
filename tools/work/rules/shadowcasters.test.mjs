import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { shadowCasterFindings } from './shadowcasters.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..', '..');
const kept = ['Land/Shaders/Land.shader', 'Land/Shaders/CliffRock.shader', 'Look/Shaders/ForestTree.shader'].map((p) => `unity/Assets/Boat/Scripts/${p}`);

test('a shadow pass biasing by the sun alone is found, one reading the point light is not', () => {
  const sunOnly = 'Pass { Tags { "LightMode" = "ShadowCaster" } HLSLPROGRAM float3 _LightDirection; ApplyShadowBias(p, n, _LightDirection); ENDHLSL }';
  const both = 'Pass { Tags { "LightMode" = "ShadowCaster" } HLSLPROGRAM #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW\nfloat3 _LightDirection; float3 _LightPosition; ENDHLSL }';
  const other = 'Pass { Tags { "LightMode" = "UniversalForward" } HLSLPROGRAM float3 _LightDirection; ENDHLSL }';
  assert.equal(shadowCasterFindings([['a.shader', sunOnly]]).errors.length, 1);
  assert.deepEqual(shadowCasterFindings([['b.shader', both], ['c.shader', other]]), { errors: [], passes: 1 });
});

test('the game\'s own shadow passes all cast for a fire\'s light', () => {
  const found = shadowCasterFindings(kept.map((p) => [p, readFileSync(path.join(root, p), 'utf8')]));
  assert.equal(found.passes, kept.length);
  assert.deepEqual(found.errors, []);
});
