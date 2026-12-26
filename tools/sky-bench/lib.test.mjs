// The sky bench's plain parts and the dumper's code, proved with no GPU, compiler or Unity (#1547).
import test from 'node:test';
import assert from 'node:assert/strict';
import { execFile } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { promisify } from 'node:util';
import { inflateSync } from 'node:zlib';
import { camera, cameraPush, capOnScreen, countedMarch, endedMarch, endedTrace, countedTrace, horizonRow, linearToRgb, looksOf, madeWhole, oneAtATime, partsName, passProgram, png, pngRead, seaKeyword, seaLooks, skyLooks, skyParts, srgb, toHalf, toneNumbers, uniformBlock, seenWidely } from './lib.mjs';
import { aPicture } from './bench.mjs';
import { variantsOf } from './cost.mjs';
import { halved, within } from './halves.mjs';
import { dumpCode } from './dumper/dump.mjs';
import { wayMoved } from './bench.mjs';
import { byAway } from './flicker.mjs';
import { byPlace, functionsOf } from './where.mjs';

const shaders = new URL('../../unity/Assets/Boat/Scripts/Sky/Shaders/', import.meta.url);

test('the sky pass is taken out of Sky.shader with its entry points and no pragmas', () => {
  const p = passProgram(readFileSync(new URL('Sky.shader', shaders), 'utf8'));
  assert.equal(p.vertex, 'Vert');
  assert.equal(p.fragment, 'Frag');
  assert.match(p.text, /#include "SkyCommon.hlsl"/);
  assert.doesNotMatch(p.text, /#pragma/);
});

test('a pass of the cloud pass gets the shader\'s shared HLSLINCLUDE before its own program, as Unity does', () => {
  const text = readFileSync(new URL('CloudPass.shader', shaders), 'utf8');
  const trace = passProgram(text, 0), resolve = passProgram(text, 1);
  assert.equal(trace.fragment, 'Trace');
  assert.equal(resolve.fragment, 'Resolve');
  for (const p of [trace, resolve]) assert.ok(p.text.indexOf('#include "SkyCommon.hlsl"') < p.text.indexOf(p.fragment === 'Trace' ? 'Traced Trace(' : 'Resolved Resolve('));
  assert.throws(() => passProgram(text, 99), /HLSL programs/);
});

test('the counters find the march, its look at the cloud and the trace in the shaders as they are, and the half-width try its light', () => {
  const text = readFileSync(new URL('SkyCommon.hlsl', shaders), 'utf8'), march = countedMarch(text);
  assert.match(march, /i\+\+\)\s*\{ BenchSteps\+\+;/);
  assert.match(march, /if \(onRay\) BenchLooks\+\+; \[branch\] if \(!above\) met = Density\(/);
  assert.match(countedTrace(readFileSync(new URL('CloudTraced.hlsl', shaders), 'utf8')), /float benchClouds = BenchReads - benchBefore;/);
  assert.notEqual(within(text, '            float od = floorHere', '            castSeen = max(castSeen, cast);'), text);
});

test('the painter of why a march ended finds its end and the trace in the shaders as they are', () => {
  const march = endedMarch(readFileSync(new URL('SkyCommon.hlsl', shaders), 'utf8'));
  assert.match(march, /BenchEnded = float4\([^;]+; CastKnown = false;/);
  assert.match(march, /transmit = within \? 0\.0 : transmit; looked = 1\.0e6;/);
  assert.match(endedTrace(readFileSync(new URL('CloudTraced.hlsl', shaders), 'utf8')), /return BenchEnded;/);
});

test('the camera looks along its yaw from north and its pitch up, right and up square to it', () => {
  const near = (a, b) => a.forEach((x, i) => assert.ok(Math.abs(x - b[i]) < 1e-9, `${a} against ${b}`));
  const north = camera({ yaw: 0, pitch: 0, fov: 60, width: 1280, height: 720 });
  near(north.forward, [0, 0, 1]);
  near(north.right, [1, 0, 0]);
  near(north.up, [0, 1, 0]);
  const east = camera({ yaw: 90, pitch: 30, fov: 60, width: 1280, height: 720 });
  near(east.forward, [Math.cos(Math.PI / 6), 0.5, 0]);
  near(east.right, [0, 0, -1]);
  assert.ok(east.up[1] > 0.8);
  assert.ok(Math.abs(north.tanUp - Math.tan(Math.PI / 6)) < 1e-12);
  assert.ok(Math.abs(north.tanRight / north.tanUp - 1280 / 720) < 1e-12);
  assert.equal(cameraPush(north).length, 48);
});

test('the horizon of a level view is the picture\'s middle, and lower as the view looks up', () => {
  assert.equal(horizonRow(0, 60), 0.5);
  assert.ok(horizonRow(10, 60) > 0.5);
});

test('globals are packed where the compiled block puts them, arrays at their stride, and the unset named', () => {
  const reflect = {
    ubos: [{ type: 'g', binding: 3, block_size: 96 }],
    types: { g: { members: [
      { name: '_A', type: 'float', offset: 0 },
      { name: '_B', type: 'vec3', offset: 4 },
      { name: '_C', type: 'vec4', offset: 32, array: [2], array_stride: 16 },
      { name: '_D', type: 'vec2', offset: 64 },
    ] } },
  };
  const b = uniformBlock(reflect, { _A: 1.5, _B: [1, 2, 3], _C: [1, 2, 3, 4, 5, 6, 7, 8], _Z: [9] });
  assert.equal(b.binding, 3);
  assert.equal(b.bytes.length, 96);
  assert.equal(b.bytes.readFloatLE(0), 1.5);
  assert.equal(b.bytes.readFloatLE(12), 3);
  assert.equal(b.bytes.readFloatLE(48), 5);
  assert.equal(b.bytes.readFloatLE(60), 8);
  assert.deepEqual(b.unset, ['_D']);
  assert.deepEqual(b.unknown, ['_Z']);
});

test('the tone curve\'s numbers are read from the game\'s own ToneCurve.cs', () => {
  const t = toneNumbers(readFileSync(new URL('../ToneCurve.cs', shaders), 'utf8'));
  assert.ok(t._ToneKnee > 0 && t._ToneKnee < 1);
  assert.ok(t._ToneWhiteSpread > 0);
  assert.throws(() => toneNumbers('class Other {}'), /Knee/);
});

test('a linear picture comes out as an sRGB PNG of its size', () => {
  assert.equal(srgb(0), 0);
  assert.ok(Math.abs(srgb(1) - 1) < 1e-12);
  assert.ok(Math.abs(srgb(0.5) - 0.7354) < 1e-3);
  const rgb = linearToRgb(new Float32Array([1, 0, 0.5, 1, 2, -1, 0, 1]), 2, 1);
  assert.deepEqual([...rgb], [255, 0, 188, 255, 0, 0]);
  const file = png(2, 1, rgb);
  assert.deepEqual([...file.subarray(1, 4)], [0x50, 0x4e, 0x47]);
  assert.equal(file.readUInt32BE(16), 2);
  assert.equal(file.readUInt32BE(20), 1);
  const idat = file.indexOf('IDAT');
  const rows = inflateSync(file.subarray(idat + 4, idat + 4 + file.readUInt32BE(idat - 4)));
  assert.deepEqual([...rows], [0, 255, 0, 188, 255, 0, 0]);
});

test('the dumper\'s code names the folder and every global and texture the passes read', () => {
  const names = readFileSync(new URL('./dumper/names.txt', import.meta.url), 'utf8');
  const code = dumpCode('/dumps/noon', names);
  assert.match(code, /var outDir = "[^"]*dumps\/noon";/);
  assert.doesNotMatch(code, /"SKY_DUMP_/);
  for (const n of ['_SunDirection', '_CloudRegion', '_SkyTable', '_CloudShape', '_FarHaze']) assert.ok(code.includes(n), n);
  assert.match(names, /^global _FarHaze vec4 256$/m);
  assert.match(names, /^texture _CloudShape 3d$/m);
});

test('all names every look of the sky and the sea, none no look, a name is held to them, and the sky is given only its own', () => {
  assert.deepEqual(looksOf('all'), { sky: skyLooks.join(','), sea: seaLooks });
  assert.deepEqual(looksOf('sea-blue,cloud-gold'), { sky: 'cloud-gold', sea: ['sea-blue'] });
  assert.ok(looksOf('all').sky.split(',').includes('cirrus-combed'), 'one of the game\'s own looks since D66');
  for (const no of ['', 'none']) assert.deepEqual(looksOf(no), { sky: '', sea: [] });
  assert.throws(() => looksOf('fluff'), /no look fluff/);
});

test('a camera holds still until its film begins, then turns and flies by the second, and a turn asked for is made in the last frame', () => {
  const view = { yaw: 90, pitch: 0, fov: 60, width: 160, height: 90 }, near = (a, b) => a.forEach((v, i) => assert.ok(Math.abs(v - b[i]) < 1e-6, `${a} ${b}`));
  const film = wayMoved(view, [0, 10, 0], { turns: 60, flies: [6, 0, 0] }, 10);
  near(film(0).cam.forward, film(9).cam.forward);
  near(film(9).eye, [0, 10, 0]);
  near(film(69).cam.forward, camera({ ...view, yaw: 150 }).forward);
  near(film(69).eye, [6, 10, 0]);
  const jump = wayMoved(view, [0, 10, 0], { turned: 30 }, 11);
  near(jump(10).cam.forward, camera({ ...view, yaw: 60 }).forward);
  near(jump(11).cam.forward, camera(view).forward);
});

test("the peak's cap is put on the whole screen by its own shader's text, and a changed shader says so", () => {
  const cap = capOnScreen(passProgram(readFileSync(new URL('PeakCap.shader', shaders), 'utf8')).text);
  assert.match(cap, /Varyings Vert\(uint corner : SV_VertexID\)/);
  assert.doesNotMatch(cap, /positionOS/);
  assert.throws(() => capOnScreen('nothing of it'), /no longer finds the cap's box/);
});

test('against a low sun the air takes more of a cloud than of an island as far off, and more the farther', () => {
  const heaps = readFileSync(new URL('../../unity/Assets/Boat/Scripts/Sky/Shaders/FarHeaps.hlsl', import.meta.url), 'utf8');
  const number = (name) => Number(new RegExp(`${name} = ([\\d.]+)`).exec(heaps)[1]);
  const smooth = (a, b, x) => { const t = Math.min(Math.max((x - a) / (b - a), 0), 1); return t * t * (3 - 2 * t); };
  assert.match(heaps, /1\.0 - AirSeen\(t \* FarHeapAirMore\)\) \* smoothstep\(FarHeapAirFrom, FarHeapAirWhole, t\)/);
  for (const reach of [60000, 18000]) {
    const seen = (d) => Math.exp(-d / reach), cloud = (d) => (1 - seen(d * number('FarHeapAirMore'))) * smooth(number('FarHeapAirFrom'), number('FarHeapAirWhole'), d);
    for (let d = 1000; d < 90000; d += 1000) {
      assert.ok(cloud(d + 1000) >= cloud(d), `${d} m`);
      if (d >= number('FarHeapAirWhole')) assert.ok(cloud(d) >= 1 - seen(d), `${d} m`);
    }
  }
});

const lib = new URL('./lib.mjs', import.meta.url).href;
const several = (count, code) => Promise.all(Array.from({ length: count }, () => promisify(execFile)(process.execPath, ['--input-type=module', '-e', code])));

test('several draws that first make the same thing at once each find it whole, and leave nothing half made', async () => {
  const into = mkdtempSync(join(tmpdir(), 'bench-')), folder = join(into, 'inputs');
  const code = `import { madeWhole } from ${JSON.stringify(lib)}; import { readFileSync, writeFileSync } from 'node:fs';
    const f = madeWhole(${JSON.stringify(folder)}, 'done.json', (at) => { for (let i = 0; i < 40; i++) writeFileSync(at + '/' + i, 'x'.repeat(20000)); writeFileSync(at + '/done.json', '{}'); });
    for (let i = 0; i < 40; i++) if (readFileSync(f + '/' + i).length !== 20000) throw new Error('half made');`;
  await several(6, code);
  assert.deepEqual(readdirSync(into), ['inputs']);
  rmSync(into, { recursive: true });
});

test('a build that several ask for is made by one at a time, and a lock whose holder has died holds nobody', async () => {
  const into = mkdtempSync(join(tmpdir(), 'bench-')), lock = join(into, 'lock'), log = join(into, 'log');
  writeFileSync(lock, '999999999');
  const code = `import { oneAtATime } from ${JSON.stringify(lib)}; import { appendFileSync } from 'node:fs';
    oneAtATime(${JSON.stringify(lock)}, () => { appendFileSync(${JSON.stringify(log)}, 'in '); Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, 40); appendFileSync(${JSON.stringify(log)}, 'out '); });`;
  await several(4, code);
  assert.equal(readFileSync(log, 'utf8'), 'in out '.repeat(4));
  assert.equal(existsSync(lock), false);
  assert.throws(() => oneAtATime(lock, () => { throw new Error('the build failed'); }), /the build failed/);
  assert.equal(oneAtATime(lock, () => oneAtATime(lock, () => 7)), 7);
  assert.equal(madeWhole(into, 'log', () => assert.fail('it was there')), into);
  rmSync(into, { recursive: true });
});

const turningFilm = (flare) => {
  const width = 64, height = 32, cameraOf = (n) => camera({ yaw: 60 + n * 0.5, pitch: 0, fov: 30, width, height });
  const frames = Array.from({ length: 5 }, (_, n) => {
    const cam = cameraOf(n), rgb = Buffer.alloc(width * height * 3);
    for (let y = 0; y < height; y++)
      for (let x = 0; x < width; x++) {
        const side = (((x + 0.5) / width) * 2 - 1) * cam.tanRight, yaw = (Math.atan2(cam.forward[0] + side * cam.right[0], cam.forward[2] + side * cam.right[2]) * 180) / Math.PI;
        rgb.fill(120 + 50 * Math.sin(yaw / 4) + (n === 2 ? flare : 0), (y * width + x) * 3, (y * width + x) * 3 + 3);
      }
    return pngRead(png(width, height, rgb));
  });
  return byAway(frames, cameraOf, [0, 0, 1]);
};

test('a still sky seen turning does not flicker, one frame brighter does, and where it looks is told from the sun', () => {
  const still = turningFilm(0), flared = turningFilm(20);
  assert.ok(Math.max(...still.map((b) => b.worst)) < 0.5, JSON.stringify(still));
  assert.ok(Math.min(...flared.map((b) => b.worst)) > 4, JSON.stringify(flared));
  assert.deepEqual(still.map((b) => b.away), [40, 50, 60, 70, 80]);
});

test('the bench draws with the parts of the sky the game would have in, by SkyParts.cs\' own numbers', () => {
  const parts = skyParts(readFileSync(new URL('../SkyParts.cs', shaders), 'utf8')), at = (degrees, disc = 1, flash = 0) => parts({ _SunDisc: [disc], _SunDirection: [0, Math.sin((degrees * Math.PI) / 180), 0], _FlashColor: [flash, 0, 0, 0] });
  assert.deepEqual(at(60), { rays: false, flash: false });
  assert.deepEqual(at(21), { rays: true, flash: false });
  assert.deepEqual(at(-7, 1, 2), { rays: true, flash: true });
  assert.deepEqual(at(-9), { rays: false, flash: false });
  assert.deepEqual(at(5, 0), { rays: false, flash: false });
  assert.equal(partsName('trace', at(5, 1, 1)), 'trace-rays-flash');
});

test('the sea is drawn by the keyword the game would set', () => {
  assert.deepEqual([seaKeyword(0, 0, 0, 0), seaKeyword(0, 1, 0, 0), seaKeyword(1, 0, 0, 1)], ['', 'SEA_TORN', 'SEA_ALL']);
});

test('a pass is compiled once for each mix of its keyword lines, the shared ones among them', () => {
  const sets = variantsOf('HLSLINCLUDE\n#pragma multi_compile _ A\nENDHLSL HLSLPROGRAM\n#pragma multi_compile_fragment _ B C\nENDHLSL HLSLPROGRAM\nENDHLSL');
  assert.deepEqual(sets.map((s) => s.reduce((n, k) => n * k.length, 1)), [6, 2]);
});

test('the 16-bit trial narrows colours and shares and leaves places and distances wide', () => {
  assert.equal(halved('float Fluff(float3 fq, float heaped, out float local)'), 'half Fluff(float3 fq, half heaped, out half local)');
  assert.equal(halved('    float2 lean = _CloudWindDir * layer * 2500.0;'), '    float2 lean = _CloudWindDir * layer * 2500.0;');
  assert.equal(halved('    float edge = lerp(4.0, dist, 1.0);'), '    half edge = lerp(4.0, dist, 1.0);');
  assert.equal(halved('static const float3 Tint = float3(0.9, 0.98, 1.12);'), 'static const half3 Tint = half3(0.9, 0.98, 1.12);');
  assert.equal(halved('static const float Span = 24000.0;'), 'static const float Span = 24000.0;');
});

test('a number is written at 16 bits as a card keeps it', () => {
  assert.deepEqual([0, 1, -2, 0.5, 65504, 1e6, 2 ** -24, 0.1].map(toHalf), [0, 0x3c00, 0xc000, 0x3800, 0x7bff, 0x7bff, 1, 0x2e66]);
});

test('the ring at the line carries, beside each bearing, what a wide eye sees there, as FarHaze.Widen works it out', () => {
  const ring = Array.from({ length: 256 }, (_, i) => (i >= 100 && i < 103 ? [0.1, 0.1, 0.1, 1] : [1, 1, 1, 1])).flat(), wide = seenWidely(ring);
  assert.ok(Math.abs(wide[101 * 4 + 3] - (1 - 2.7 / 89)) < 1e-9);
  assert.equal(wide[101 * 4], 0.1);
  assert.ok(Math.abs(wide[3] - 1) < 1e-9);
  const cs = readFileSync(new URL('../../unity/Assets/Boat/Scripts/Air/FarHaze.cs', import.meta.url), 'utf8');
  assert.match(cs, /WideWays = 44;/);
});

test('a pass counts for the dots it draws of a whole screen, the shade every second picture', () => {
  const seen = aPicture({ 'sky-rays': { dots: 60, sums: 100, reads: 2, worst: 120 }, shadow: { dots: 256 * 256, sums: 10, reads: 1, worst: 12 } }, 100);
  assert.equal(seen.sky.share, 0.6);
  assert.equal(seen.sky.sumsADot, 60);
  assert.ok(Math.abs(seen.shadow.sumsADot - (10 * 65536) / (1920 * 1080) / 2) < 1e-9);
});

test('where.mjs lays each sum and read at the function its line stands in', () => {
  const folder = mkdtempSync(join(tmpdir(), 'where-')), file = join(folder, 'sky.hlsl');
  writeFileSync(file, 'float Thick(float x)\n{\n    return x * x;\n}\n\nfloat Lit(float x)\n{\n    float a = Thick(x);\n    return a + 1.0;\n}\n');
  assert.deepEqual(functionsOf(readFileSync(file, 'utf8')).slice(0, 9).map((l) => l.inside), ['Thick', 'Thick', 'Thick', 'Thick', 'Thick', 'Lit', 'Lit', 'Lit', 'Lit']);
  const { counters, blocks } = byPlace([`%1 = OpString "${file}"`, '%2 = OpTypeFloat 32', '%3 = OpTypeVector %2 4', '%4 = OpFunction %2 None %5', '%6 = OpLabel', 'OpLine %1 3 12', '%7 = OpFMul %2 %8 %8', 'OpLine %1 9 12', '%9 = OpFAdd %3 %10 %11', '%12 = OpImageSampleExplicitLod %3 %13 %14 Lod %15'].join('\n'), false);
  assert.deepEqual(counters, [{ kind: 'sums', place: 'Thick' }, { kind: 'sums', place: 'Lit' }, { kind: 'reads', place: 'Lit' }]);
  assert.deepEqual([...blocks.get(4)], [[0, 1], [1, 4], [2, 1]]);
  rmSync(folder, { recursive: true });
});
