import { test } from 'node:test';
import assert from 'node:assert/strict';
import { farFindings, bendFindings, screenFindings } from './far.mjs';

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

const drop = ['unity/Assets/Boat/Shaders/Air.hlsl', 'float WorldDrop(float flat)\n{\n    return flat * flat * 0.5 * WorldBend();\n}\nfloat HorizonDip(float h) { return sqrt(2.0 * h * WorldBend()); }'];

test('the drop written once, in Air.hlsl, passes; a copy, or the bend asked in another shader or in C#, fails', () => {
  assert.deepEqual(bendFindings([drop, ['unity/Assets/Boat/Shaders/Sea.shader', 'p = WorldBent(p);']]), { errors: [], sums: 1 });
  const copy = bendFindings([drop, ['unity/Assets/Boat/Shaders/FarIsland.shader', '  float y = w.y - dot(f, f) * 0.5 * WorldBend();']]);
  assert.equal(copy.errors.length, 2);
  assert.match(copy.errors[0], /FarIsland\.shader:1: the world's bend asked outside Air\.hlsl/);
  assert.match(copy.errors[1], /written 2 times/);
  assert.equal(bendFindings([drop, ['unity/Assets/Boat/Scripts/Sea/Sea.cs', 'float d = x * x / (2f * radius);']]).errors.length, 1);
  assert.deepEqual(bendFindings([drop, ['unity/Assets/Boat/Scripts/Sea/SphereWorld.cs', 'public float Drop(float d, float h) => d * d / (2f * radius);']]).errors, []);
});

test('a far or sky shader that reads the screen fails; the sea screen reads are listed by function', () => {
  const layer = (p) => (p.endsWith('Sea.shader') ? ['near', 'far'] : p.endsWith('Sky.shader') ? ['sky'] : ['far']);
  const sky = screenFindings([['unity/Assets/Boat/Shaders/Sky.shader', 'half4 Frag(V i)\n{\n  half3 c = SampleSceneColor(uv);\n}']], layer);
  assert.equal(sky.errors.length, 1);
  assert.match(sky.errors[0], /Sky\.shader:3: the screen read in far or sky code/);
  const sea = screenFindings([['unity/Assets/Boat/Shaders/Sea.shader', 'half4 Mirrored(float3 f)\n{\n  x = SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, s, uv, 0);\n}']], layer);
  assert.deepEqual(sea, { errors: [], sea: ['3 Mirrored'] });
  assert.deepEqual(screenFindings([['unity/Assets/Boat/Shaders/Air.hlsl', '#include "DeclareDepthTexture.hlsl"']], layer).errors, []);
});
