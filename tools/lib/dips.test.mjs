import { test } from 'node:test';
import assert from 'node:assert/strict';
import { dipFindings } from './dips.mjs';

const air = ['unity/Assets/Boat/Scripts/Air/Shaders/Air.hlsl', 'float HorizonDip(float height)\n{\n    return sqrt(2.0 * max(height, LowestEye) * WorldBend());\n}\nfloat HorizonAway(float h) { return sqrt(2.0 * h * WorldShell()); }\n'];

test('the dip written once, in Air.hlsl, passes; a second copy in a shader or in C# fails', () => {
  assert.deepEqual(dipFindings([air, ['unity/Assets/Boat/Scripts/Sea/Shaders/Sea.shader', 'float dip = HorizonDip(height);']]), []);
  const copy = dipFindings([air, ['unity/Assets/Boat/Scripts/Sky/Shaders/Sky.shader', '  float dip = sqrt(2.0 * SeaHeight() * WorldBend());']]);
  assert.equal(copy.length, 2);
  assert.match(copy[0], /Sky\.shader:1: the horizon's sum outside Air\.hlsl/);
  assert.match(copy[1], /written 2 times/);
  assert.equal(dipFindings([air, ['unity/Assets/Boat/Scripts/Far/Reach.cs', 'float d = Mathf.Sqrt(2f * h / radius);']]).length, 1);
  assert.equal(dipFindings([['unity/Assets/Boat/Scripts/Sea/Shaders/Sea.shader', 'x']]).length, 1);
  assert.deepEqual(dipFindings([air, ['unity/Assets/Boat/Scripts/Sea/Shaders/Sea.shader', '// sqrt(2.0 * h * WorldBend()) in a comment']]), []);
});
