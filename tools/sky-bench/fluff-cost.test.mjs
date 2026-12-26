// What the clouds' march may cost with its fluffy heaps, near a storm at sea and off home's island by day, counted by the branches truly taken (471): it once worked out heaps the overcast then took away, asked for storms and islands out of reach, and read every billow where none could change the outcome. And that none of those skips shows: the same view with all of them taken out of the shader. Skipped where the bench has no compiler or driver (README.md); under a minute where it has.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { cpSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from './bench.mjs';
import { pngRead } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), kept = process.env.SKY_BENCH_BUILD ?? join(here, 'build');
const shaders = process.env.SKY_BENCH_SHADERS ?? resolve(here, '../../unity/Assets/Boat/Scripts/Sky/Shaders');
const seen = 8, meanMost = 0.1;
const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

const views = {
  'near a storm': { fair: '0', sums: 3300, reads: 48, look: ['--hour', '15.5', '--x', '-8000', '--z', '12000', '--eye', '4', '--yaw', '315', '--pitch', '14', '--weather', 'humidity=0.72,overcast=0.26,high=1,mid=0.14,cirrus=1,storm=14@315:0.75'] },
  "off home's island": { fair: '30', sums: 4950, reads: 63, look: ['--hour', '12', '--x', '851', '--z', '435', '--eye', '3', '--yaw', '261', '--pitch', '8'] },
};

function drawn({ fair, look }, flags, run, from = shaders) {
  return new Promise((done, failed) => {
    const p = spawn(process.execPath, [join(here, 'bench.mjs'), 'draw', '--flat-haze', '--run', run, ...look, ...flags], { env: { ...process.env, SKY_BENCH_SHADERS: from, SKY_BENCH_FAIR: fair, SKY_BENCH_INPUTS: join(kept, `inputs-fair-${fair}`), LP_NUM_THREADS: '1' } }), said = [];
    for (const out of [p.stdout, p.stderr]) out.on('data', (d) => said.push(d));
    p.on('close', (code) => {
      rmSync(join(kept, run), { recursive: true, force: true });
      if (code === 0) done(Buffer.concat(said).toString());
      else failed(new Error(Buffer.concat(said).toString()));
    });
  });
}

function askingEverything(folder) {
  for (const module of ['Sky', 'Air', 'World']) cpSync(resolve(shaders, '../..', module), join(folder, module), { recursive: true });
  const change = (file, from, to) => {
    const at = join(folder, 'Sky/Shaders', file), text = readFileSync(at, 'utf8');
    assert.match(text, from, `${file} no longer reads as this test changes it`);
    writeFileSync(at, text.replace(from, to));
  };
  change('BrokenOvercast.hlsl', /CastAlone = [\d.]+/, 'CastAlone = 2.0');
  change('BrokenOvercast.hlsl', /CastRagMost = [\d.]+, CastNothing = [\d.]+/, 'CastRagMost = 99.0, CastNothing = -1.0');
  change('HeapShapes.hlsl', /CottonNothing = [\d.]+, CottonLightNothing = [\d.]+/, 'CottonNothing = -99.0, CottonLightNothing = -99.0');
  change('SkyCommon.hlsl', /MapBare = max\(StormyRound[^;]+;/, 'MapBare = false;');
  change('SkyCommon.hlsl', /TuftsShade = LightMeetsOnlyHeaps\([^;]+;/, 'TuftsShade = false;');
  change('StormBody.hlsl', /StormsClearFor = max\(stormsClear, 0\.0\);/, 'StormsClearFor = 0.0;');
  return join(folder, 'Sky/Shaders');
}

test("the clouds' march asks no more than this near a storm and off an island", { skip: without }, async () => {
  const counted = await Promise.all(Object.entries(views).map(async ([name, view], i) => [name, view, JSON.parse((await drawn(view, ['--sums', '--size', '384x216', '--frames', '2'], `fluff-cost-${process.pid}-${i}`)).trim().split('\n').pop()).trace]));
  for (const [name, { sums, reads }, trace] of counted) {
    console.log(`# ${name}: ${Math.round(trace.sumsADot)} sums and ${trace.readsADot.toFixed(1)} reads a dot of the screen`);
    assert.ok(trace.sumsADot > 500 && trace.sumsADot < sums, `${name}: ${Math.round(trace.sumsADot)} sums a dot, not under ${sums}`);
    assert.ok(trace.readsADot < reads, `${name}: ${trace.readsADot.toFixed(1)} reads a dot, not under ${reads}`);
  }
});

test('what the march no longer asks is seen nowhere', { skip: without }, async () => {
  const folder = mkdtempSync(join(tmpdir(), 'fluff-cost-'));
  try {
    const all = askingEverything(folder), size = ['--size', '640x360', '--frames', '16'];
    await Promise.all(Object.values(views).flatMap((view, i) => [shaders, all].map((from, k) => drawn(view, [...size, '--out', join(folder, `${i}-${k}.png`)], `fluff-seen-${process.pid}-${i}-${k}`, from))));
    Object.keys(views).forEach((name, i) => {
      const [now, whole] = [0, 1].map((k) => pngRead(readFileSync(join(folder, `${i}-${k}.png`))).rgb), offs = Array.from(now, (v, at) => Math.abs(v - whole[at]));
      const most = offs.reduce((a, b) => Math.max(a, b), 0), mean = offs.reduce((a, b) => a + b, 0) / offs.length;
      console.log(`# ${name}: ${mean.toFixed(3)} of 255 on the mean, ${most} at most`);
      assert.ok(most <= seen && mean < meanMost, `${name}: ${mean.toFixed(3)} on the mean, ${most} at most`);
    });
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});
