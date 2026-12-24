// The sea bench's plain parts and what it reads out of the game's files, proved with no GPU, compiler or Unity.
import test from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { camera, passProgram, uniformBlock } from '../sky-bench/lib.mjs';
import { eyeGlobals, faces, Far, foamShares, halves, lightToward, meanColour, Near, ProbeLevels, ProbeSide, shadowOver, shadowRect, shadeKeptBy, ShadowTexels, shrunk, skyLight, smallWaveStages, sprayFades } from './lib.mjs';
import { looks, options } from './bench.mjs';

const scripts = new URL('../../unity/Assets/Boat/Scripts/', import.meta.url);
const read = (file) => readFileSync(new URL(file, scripts), 'utf8');
const near = (a, b, by = 1e-6) => a.forEach((v, i) => assert.ok(Math.abs(v - b[i]) < by, `${a} against ${b}`));
const times = (m, p) => [0, 1, 2, 3].map((r) => m[r] * p[0] + m[4 + r] * p[1] + m[8 + r] * p[2] + m[12 + r]);

test('Sea.shader still gives the pass the bench draws, and the computes their kernels', () => {
  const pass = passProgram(read('Sea/Shaders/Sea.shader'), 0);
  assert.equal(pass.vertex, 'Vert');
  assert.equal(pass.fragment, 'Frag');
  const small = read('Sea/Shaders/SmallWaves.compute');
  for (const k of ['Spectrum', 'Step', 'Assemble']) assert.match(small, new RegExp(`#pragma kernel ${k}\\b`));
  assert.match(read('Sea/Shaders/SeaFoam.compute'), /#pragma kernel Step\b/);
});

test('the numbers the inputs say again are still the game\'s', () => {
  const ours = readFileSync(new URL('./Inputs/Program.cs', import.meta.url), 'utf8');
  const same = (text, theirs, mine) => {
    const a = new RegExp(`${theirs}\\s*=\\s*([\\d.]+)f`).exec(text), b = new RegExp(`${mine}\\s*=\\s*([\\d.]+)f`).exec(ours);
    assert.ok(a && b, `${theirs} and ${mine}`);
    assert.equal(Number(a[1]), Number(b[1]), theirs);
  };
  const foam = read('Sea/SeaFoam.cs'), sea = read('Sea/Sea.cs');
  for (const [theirs, mine] of [['texel', 'FoamTexel'], ['life', 'FoamLife'], ['rate', 'FoamRate'], ['freshFor', 'FoamFresh'], ['small', 'FoamSmall'], ['streaksFrom', 'StreaksFrom'], ['streaksFull', 'StreaksFull'],
    ['streakLasts', 'StreakLasts'], ['offStreakFades', 'OffStreakFades'], ['drift', 'FoamDrift']]) same(foam, theirs, mine);
  for (const [theirs, mine] of [['fineStep', 'FineStep'], ['fineHalf', 'FineHalf'], ['growth', 'Growth']]) same(sea, theirs, mine);
  same(read('Sea/SmallWaves.cs'), 'Longest', 'SmallLongest');
  const sizes = /Sizes = \{([^}]*)\}/;
  assert.equal(sizes.exec(read('Sea/SmallWaves.cs'))[1], sizes.exec(ours)[1]);
  assert.match(read('Sea/CalmWater.cs'), /\(0\.003f \+ 0\.00512f \* windSpeed\)/);
  assert.match(ours, /\(0\.003f \+ 0\.00512f \* weather\.WindSpeed\)/);
});

test('a place ahead lands in the middle, one above it higher up, and its depth reads back as its distance', () => {
  const eye = [100, 1.7, -40], cam = camera({ yaw: 30, pitch: 0, fov: 60, width: 1280, height: 720 });
  const g = eyeGlobals(cam, eye, 1280, 720);
  const at = (away, up) => eye.map((v, i) => v + cam.forward[i] * away + cam.up[i] * up);
  const ahead = times(g.unity_MatrixVP, at(50, 0));
  near([ahead[0] / ahead[3], ahead[1] / ahead[3], ahead[3]], [0, 0, 50], 1e-4);
  const above = times(g.unity_MatrixVP, at(50, 5));
  assert.ok(above[1] / above[3] < 0, 'the picture\'s first row is its top');
  assert.ok(Math.abs(1 / (g._ZBufferParams[2] * (ahead[2] / ahead[3]) + g._ZBufferParams[3]) - 50) < 0.05);
  assert.ok(Math.abs(1 / g._ZBufferParams[3] - Far) < 1);
  assert.ok(Math.abs(ahead[2] - Near) < 1e-9);
  near([times(g.unity_MatrixV, at(50, 0))[2]], [-50], 1e-4);
});

test('an even sky lights every way alike, and a brighter top lights what looks up more', () => {
  const side = 16, sky = (f) => faces.map((cam) => {
    const data = new Float32Array(side * side * 4);
    for (let j = 0; j < side; j++) for (let i = 0; i < side; i++) {
      const u = ((i + 0.5) / side) * 2 - 1, v = ((j + 0.5) / side) * 2 - 1;
      const up = cam.forward[1] + u * cam.right[1] - v * cam.up[1];
      data.fill(f(up), (j * side + i) * 4, (j * side + i) * 4 + 3);
    }
    return data;
  });
  const lit = skyLight(sky((up) => (up > 0 ? 1 : 0.5)), side);
  const [up, down] = [lightToward(lit, [0, 1, 0])[0], lightToward(lit, [0, -1, 0])[0]];
  assert.ok(up > down * 1.5, `${up} up, ${down} down`);
  near(lightToward(lit, [1, 0, 0]), lightToward(lit, [0, 0, 1]), 0.02);
  const dark = skyLight(sky((up) => (up > 0 ? 1 : 0.5)), side, 0);
  assert.ok(lightToward(dark, [0, 1, 0])[0] < up, 'the shade as dark as real shade');
  const nothing = skyLight(sky(() => 0), side);
  near(lightToward(nothing, [0, 1, 0]), [0, 0, 0]);
});

test('the six pictures round the eye look the six ways and meet at their edges', () => {
  near(faces[1].forward, [1, 0, 0]);
  near(faces[4].forward, [0, 1, 0]);
  near(faces[4].up, [0, 0, -1]);
  near(faces[5].up, [0, 0, 1]);
  const own = readFileSync(new URL('./behind.hlsl', import.meta.url), 'utf8');
  const lighting = readFileSync(new URL('./include/Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl', import.meta.url), 'utf8');
  assert.match(own, /_BenchFace4, sampler_LinearClamp, OnFace\(way, float3\(0, 1, 0\), float3\(1, 0, 0\), float3\(0, 0, -1\)\)/);
  assert.match(lighting, new RegExp(`BenchProbeLevels = ${ProbeLevels}\\.0, BenchProbeSide = ${ProbeSide}\\.0`));
});

test('the haze is the ring\'s mean, the shadow over the eye the four texels round it', () => {
  assert.deepEqual(meanColour([1, 2, 3, 1, 3, 2, 1, 1]), [2, 2, 2]);
  const picture = new Float32Array(ShadowTexels * ShadowTexels * 4), m = ShadowTexels / 2;
  for (const [i, j] of [[m - 1, m - 1], [m, m - 1], [m - 1, m], [m, m]]) picture[(j * ShadowTexels + i) * 4] = 0.5;
  assert.equal(shadowOver(picture), 0.5);
  const [x, z, by, n] = shadowRect(100, -50);
  assert.ok(Math.abs((100 - x) * by * n - m) < 1 && Math.abs((-50 - z) * by * n - m) < 1);
});

test('the small waves take eight steps along x, then eight along y, each way\'s first marked', () => {
  const stages = smallWaveStages();
  assert.equal(stages.length, 16);
  assert.deepEqual(stages.filter((s) => s._First).map((s) => s._Vertical), [0, 1]);
  assert.deepEqual(stages[15], { _Stage: 7, _Vertical: 1, _First: 0 });
});

test('a whole number is packed as one, not as a float', () => {
  const reflect = { ubos: [{ type: 'g', block_size: 16, binding: 0 }], types: { g: { members: [{ name: '_Count', type: 'int', offset: 0 }, { name: '_Level', type: 'float', offset: 4 }] } } };
  const { bytes } = uniformBlock(reflect, { _Count: [64], _Level: 2 });
  assert.equal(bytes.readInt32LE(0), 64);
  assert.equal(bytes.readFloatLE(4), 2);
});

test('a look gives its hour and weather, and what is asked beside it wins', () => {
  const v = options(['--look', 'gale', '--hour', '9', '--set', '_Ripple=2', '--looks', 'none', '--size', '640x360']);
  assert.equal(v.weather, looks.gale.weather);
  assert.equal(v.hour, '9');
  assert.deepEqual(v.sets, { _Ripple: [2] });
  assert.equal(v.width, 640);
  assert.throws(() => options(['--look', 'none']), /no look none/);
  assert.throws(() => options(['--wave', '3']), /no option/);
});

test('with no word the looks are the game\'s own, and none is the sea of before', () => {
  const now = options([]), before = options(['--looks', 'none']);
  assert.deepEqual([now.shadeKept, now.sets, now.more], [0, { _SeaBlue: [1], _ReefAsInLife: [1] }, { torn: '1', glow: '1' }]);
  assert.deepEqual([before.looks, before.shadeKept, before.sets, before.more], ['', 1, {}, {}]);
});

test('the foam is counted as tools/measure/sea/foam.cs counts it', () => {
  const told = foamShares(new Float32Array([1, 0, 0.3, 1, 0.1, 0, 0, 0]));
  assert.equal(told.thick, 0.25);
  assert.equal(told.thin, 0.5);
  assert.ok(Math.abs(told.mean - 0.35) < 1e-6);
  const measured = readFileSync(new URL('../measure/sea/foam.cs', import.meta.url), 'utf8');
  assert.match(measured, /v > 0\.6f\) thick/);
  assert.match(measured, /v > 0\.15f\) thin/);
});

test('the foam is read back from the half floats the game keeps it in', () => {
  assert.deepEqual([...halves(Buffer.from([0x00, 0x3c, 0x00, 0x38, 0x00, 0xc0, 0x00, 0x00, 0x00, 0x3e]))], [1, 0.5, -2, 0, 1.5]);
  assert.match(read('Sea/SeaFoam.cs'), /RenderTextureFormat\.RGHalf/);
});

test('a picture drawn twice as fine is halved by the mean of each four', () => {
  const fine = new Float32Array([0, 4, 8, 1, 2, 4, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 4, 4, 0, 1, 6, 4, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1]);
  assert.deepEqual([...shrunk(fine, 4, 2, 2)], [3, 4, 2, 1, 1, 1, 1, 1]);
  assert.equal(shrunk(fine, 4, 2, 1), fine);
});

test('the spray is moved, stretched and faded by the numbers the game gives its particle systems', () => {
  const cs = read('Sea/Spray.cs'), laid = readFileSync(new URL('./Inputs/SprayLaid.cs', import.meta.url), 'utf8');
  const fades = sprayFades(cs, read('Sea/SprayTorn.cs'));
  assert.deepEqual(fades.spray, [0.5, 3, 0, 0]);
  assert.deepEqual(fades.mist, [9, 6, 0, 0]);
  assert.deepEqual(fades.puffs, [3, 5, 0, 0]);
  assert.match(cs, /gravityModifier = streaks \? 0f : 0\.7f/);
  assert.match(cs, /Linear\(0f, 0\.45f, 1f, 1f\)/);
  assert.match(laid, /new\("spray", false, true, 0\.7f, 0f, 0f, 0\.45f, 1f\)/);
  assert.match(cs, /driftMain\.gravityModifier = 0\.6f/);
  assert.match(laid, /new\("drift", true, true, 0\.6f, 0\.09f, 1f, 1f, 1f\)/);
  assert.match(cs, /tornMain\.gravityModifier = 0\.7f/);
  assert.match(cs, /mistDraw\.velocityScale = 0\.25f;\s*mistDraw\.lengthScale = 1\.2f/);
  assert.match(cs, /mistMain\.gravityModifier = 0\.03f/);
  assert.match(laid, /"mist", true, true, 0\.03f, 0\.25f, 1\.2f, 0\.5f, 1\.6f\)/);
  assert.match(cs, /GradientAlphaKey\(1f, 0\.12f\), new GradientAlphaKey\(0\.6f, 0\.5f\)/);
});

test('every look asked for takes the shade kept away, as -all-looks does, and one look by name does not', () => {
  assert.equal(shadeKeptBy('all'), 0);
  assert.equal(shadeKeptBy('cloud-fluff,all'), 0);
  assert.equal(shadeKeptBy('cloud-fluff'), 1);
  assert.equal(shadeKeptBy(''), 1);
  assert.equal(options(['--looks', 'all']).shadeKept, 0);
  assert.equal(options(['--looks', 'all', '--shade-kept', '0.5']).shadeKept, 0.5);
});

test('the films and the steadiness of a dusk give the sky light the shade kept of their plan', () => {
  const moments = readFileSync(new URL('./moments.mjs', import.meta.url), 'utf8');
  assert.match(moments, /skyLight\(.*, side, plan\.shadeKept\)/);
});
