import { test } from 'node:test';
import assert from 'node:assert/strict';
import { farFindings } from './far.mjs';

const air = ['unity/Assets/Boat/Shaders/Air.hlsl', 'half3 AiredBy(half3 c, float d) { return lerp(unity_FogColor.rgb, c, AirSeen(d)); }'];

test('the fog colour read in Air.hlsl alone passes; read elsewhere it fails, or warns while its task waits', () => {
  assert.deepEqual(farFindings([air, ['unity/Assets/Boat/Shaders/FarRain.shader', 'half3 g = FarHaze(d);']]), { errors: [], warnings: [], reads: 0 });
  const read = farFindings([air, ['unity/Assets/Boat/Shaders/FarRain.shader', '  half3 g = unity_FogColor.rgb;']], new Map());
  assert.equal(read.errors.length, 1);
  assert.match(read.errors[0], /FarRain\.shader:1: the fog colour read outside Air\.hlsl/);
  const waits = farFindings([['unity/Assets/Boat/Shaders/Sky.shader', 'x = unity_FogColor.rgb;']], new Map([['unity/Assets/Boat/Shaders/Sky.shader', 'F04']]));
  assert.equal(waits.errors.length, 0);
  assert.match(waits.warnings[0], /until F04/);
  assert.equal(farFindings([['unity/Assets/Boat/Shaders/Sea.shader', '// unity_FogColor in a comment']]).reads, 0);
  assert.equal(farFindings([['unity/Assets/Boat/Editor/Tests/X.compute', 'float4 unity_FogColor;']]).reads, 0);
});
