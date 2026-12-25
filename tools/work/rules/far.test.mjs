import { test } from 'node:test';
import assert from 'node:assert/strict';
import { farFindings, bendFindings, screenFindings } from './far.mjs';

const air = ['unity/Assets/Boat/Scripts/Air/Shaders/Air.hlsl', 'half3 AiredBy(half3 c, float d) { return lerp(unity_FogColor.rgb, c, AirSeen(d)); }'];

test('the fog colour read in Air.hlsl alone passes; read elsewhere it fails, or warns while its task waits', () => {
  assert.deepEqual(farFindings([air, ['unity/Assets/Boat/Scripts/Far/Shaders/FarRain.shader', 'half3 g = FarHaze(d);']]), { errors: [], warnings: [], reads: 0 });
  const read = farFindings([air, ['unity/Assets/Boat/Scripts/Far/Shaders/FarRain.shader', '  half3 g = unity_FogColor.rgb;']], new Map());
  assert.equal(read.errors.length, 1);
  assert.match(read.errors[0], /FarRain\.shader:1: the fog colour read outside Air\.hlsl/);
  const waits = farFindings([['unity/Assets/Boat/Scripts/Sky/Shaders/Sky.shader', 'x = unity_FogColor.rgb;']], new Map([['unity/Assets/Boat/Scripts/Sky/Shaders/Sky.shader', 'F04']]));
  assert.equal(waits.errors.length, 0);
  assert.match(waits.warnings[0], /until F04/);
  assert.equal(farFindings([['unity/Assets/Boat/Scripts/Sea/Shaders/Sea.shader', '// unity_FogColor in a comment']]).reads, 0);
  assert.equal(farFindings([['unity/Assets/Boat/Editor/Tests/X.compute', 'float4 unity_FogColor;']]).reads, 0);
});

const drop = ['unity/Assets/Boat/Scripts/Air/Shaders/Air.hlsl', 'float WorldDrop(float flat)\n{\n    return flat * flat * 0.5 * WorldBend();\n}\nfloat HorizonDip(float h) { return sqrt(2.0 * h * WorldBend()); }'];

test('the drop written once, in Air.hlsl, passes; a copy, or the bend asked in another shader or in C#, fails', () => {
  assert.deepEqual(bendFindings([drop, ['unity/Assets/Boat/Scripts/Sea/Shaders/Sea.shader', 'p = WorldBent(p);']]), { errors: [], sums: 1 });
  const copy = bendFindings([drop, ['unity/Assets/Boat/Scripts/Far/Shaders/FarIsland.shader', '  float y = w.y - dot(f, f) * 0.5 * WorldBend();']]);
  assert.equal(copy.errors.length, 2);
  assert.match(copy.errors[0], /FarIsland\.shader:1: the world's bend asked outside Air\.hlsl/);
  assert.match(copy.errors[1], /written 2 times/);
  assert.equal(bendFindings([drop, ['unity/Assets/Boat/Scripts/Sea/Sea.cs', 'float d = x * x / (2f * radius);']]).errors.length, 1);
  assert.deepEqual(bendFindings([drop, ['unity/Assets/Boat/Scripts/Far/SphereWorld.cs', 'public float Drop(float d, float h) => d * d / (2f * radius);']]).errors, []);
});

test('a far or sky shader that reads the screen fails; the sea screen reads are listed by function', () => {
  const layer = (p) => (p.endsWith('Sea.shader') ? ['near', 'far'] : p.endsWith('Sky.shader') ? ['sky'] : ['far']);
  const sky = screenFindings([['unity/Assets/Boat/Scripts/Sky/Shaders/Sky.shader', 'half4 Frag(V i)\n{\n  half3 c = SampleSceneColor(uv);\n}']], layer);
  assert.equal(sky.errors.length, 1);
  assert.match(sky.errors[0], /Sky\.shader:3: the screen read in far or sky code/);
  const read = 'half4 Mirrored(float3 f)\n{\n  x = SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, s, uv, 0);\n}';
  const sea = screenFindings([['unity/Assets/Boat/Scripts/Sea/Shaders/SeaNear.hlsl', read]], (p) => (p.endsWith('SeaNear.hlsl') ? ['near'] : layer(p)));
  assert.deepEqual(sea.errors, []);
  assert.deepEqual(sea.sea, ['3 Mirrored']);
  assert.deepEqual(sea.farPixels, []);
  const inSea = screenFindings([['unity/Assets/Boat/Scripts/Sea/Shaders/Sea.shader', read]], layer);
  assert.match(inSea.errors[0], /Sea\.shader:3: the screen read in the sea outside its near water's include/);
  const inFar = screenFindings([['unity/Assets/Boat/Scripts/Sea/Shaders/SeaFar.hlsl', read]], (p) => ['far']);
  assert.match(inFar.errors[0], /SeaFar\.hlsl:3: the screen read in far or sky code/);
  assert.deepEqual(screenFindings([['unity/Assets/Boat/Scripts/Air/Shaders/Air.hlsl', '#include "DeclareDepthTexture.hlsl"']], layer).errors, []);
});

test('the screen reads on far pixels may only fall: one more than kept fails, fewer asks for the number to come down (T62); none since F07', async () => {
  const { MostFarPixelReads } = await import('./far.mjs');
  const layer = (p) => (p.endsWith('Both.shader') ? ['near', 'far'] : ['near']);
  const reads = (n) => [['unity/Assets/Boat/Shaders/Both.shader', 'half4 Frag(V i)\n{\n' + '  x += SampleSceneColor(uv);\n'.repeat(n) + '}']];
  assert.equal(MostFarPixelReads, 0);
  const kept = screenFindings(reads(12), layer, 12);
  assert.deepEqual([kept.errors, kept.warnings], [[], []]);
  const more = screenFindings(reads(13), layer, 12);
  assert.equal(more.errors.length, 1);
  assert.match(more.errors[0], /the screen read on far pixels: 13 lines, at most 12/);
  const fewer = screenFindings(reads(11), layer, 12);
  assert.deepEqual(fewer.errors, []);
  assert.match(fewer.warnings[0], /lower MostFarPixelReads .* to 11/);
  assert.match(screenFindings(reads(1), layer).errors[0], /the screen read on far pixels: 1 lines, at most 0/);
  assert.deepEqual(screenFindings([['unity/Assets/Boat/Scripts/Land/Shaders/Land.shader', 'half4 F()\n{\n  SampleSceneDepth(uv);\n}']], layer).farPixels, [], 'a near-only shader is not counted');
});

test('a number typed in both the far haze and the sky shaders fails; plain small numbers do not (F25)', async () => {
  const { twiceFindings, numbersIn } = await import('./far.mjs');
  const haze = 'unity/Assets/Boat/Scripts/Air/FarHaze.cs', sky = 'unity/Assets/Boat/Scripts/Sky/Shaders/Sky.shader', over = 'unity/Assets/Boat/Scripts/Sky/Shaders/SkyOver.hlsl';
  const typed = twiceFindings([[haze, 'float g = Mathf.Max(a * 0.6f, b * 2f) / 0.3f;'], [sky, 'float gloom = max(a * 0.6, b);'], [over, 'static const float DeckFull = 0.3;']]);
  assert.deepEqual(typed.twice.sort(), [0.3, 0.6]);
  assert.match(typed.errors[0], /FarHaze\.cs:1: the number 0\.6 is typed in the far haze and in the sky's shaders too \(Sky\.shader:1\)/);
  const once = twiceFindings([[haze, 'public const int Ways = 256; float t = 2f * 0.5f;'], [over, 'float x = 0.3;']]);
  assert.deepEqual(once.errors, []);
  assert.deepEqual([...numbersIn('x = 1e-6f + 2f + 25000f; // 0.7').keys()], [0.000001, 25000]);
});

test('a thing placed on the screen unbent, or by URP\'s own vertex, is found; one placed by WorldBent is not (F27)', async () => {
  const { unbentFindings } = await import('./far.mjs');
  const flat = ['unity/Assets/Boat/Scripts/Look/Shaders/Bird.shader', 'o.positionCS = TransformWorldToHClip(world);'];
  const object = ['unity/Assets/Boat/Scripts/Play/Shaders/ChartSheet.shader', 'o.positionCS = TransformObjectToHClip(v.positionOS.xyz);'];
  const urp = ['unity/Assets/Boat/Scripts/Materials/Shaders/Kit.shader', '#pragma vertex LitPassVertex'];
  const bent = ['unity/Assets/Boat/Scripts/Look/Shaders/Fish.shader', 'o.positionCS = TransformWorldToHClip(WorldBent(world));'];
  const named = ['unity/Assets/Boat/Scripts/Sea/Shaders/Sea.shader', 'p = WorldBent(p);\no.positionWS = p;\no.positionCS = TransformWorldToHClip(p);'];
  const shadow = ['unity/Assets/Boat/Scripts/Land/Shaders/Land.shader', 'float4 c = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, l)));'];
  const palm = ['unity/Assets/Boat/Scripts/Look/Shaders/Palm.shader', 'a.positionOS = float4(PalmSwayedBent(p.positionOS.xyz, s, c), 1.0);\na.texcoord = p.texcoord;\nreturn LitPassVertex(a);'];
  const screen = ['unity/Assets/Boat/Scripts/Sky/Shaders/ToneCurve.shader', 'o.positionCS = TransformObjectToHClip(v.positionOS.xyz);'];
  assert.equal(unbentFindings([flat, object, urp]).errors.length, 3);
  assert.deepEqual(unbentFindings([bent, named, shadow, palm, screen]).errors, []);
});

test('every thing the game draws in the world bends with it (F27)', async () => {
  const { unbentFindings } = await import('./far.mjs');
  const { readdirSync, readFileSync } = await import('node:fs');
  const { join } = await import('node:path');
  const root = join(import.meta.dirname, '..', '..', '..');
  const files = [];
  const walk = (dir) => {
    for (const e of readdirSync(join(root, dir), { withFileTypes: true })) {
      const p = `${dir}/${e.name}`;
      if (e.isDirectory()) walk(p);
      else if (/\.(shader|hlsl)$/.test(e.name)) files.push([p, readFileSync(join(root, p), 'utf8')]);
    }
  };
  walk('unity/Assets/Boat');
  assert.deepEqual(unbentFindings(files).errors, []);
});
