// The eye flown past a near cloud on the sky bench, far clouds and a small bright one behind its thin edge: no far cloud's outline may stand in steps as wide as a traced block, and none may be cut off along a straight line on a block's border. The kept picture was once held within bounds that were the same over a whole block and jumped at its border. Skipped where the bench has no compiler or driver (README.md); half a minute where it has.
import { before, test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from './bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), kept = process.env.SKY_BENCH_BUILD ?? join(here, 'build');
const width = 320, height = 180, block = 2, edge = 8, lowest = height / 2 - 50, highest = height - edge;
const skyBehind = 0.22, cutOver = 4 / 255, cutOverBeside = 2.5, stepsMost = 1.1, longestCut = 14;
const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

const pastANearCloud = ['--hour', '9', '--x', '-2649.1', '--eye', '1700', '--z', '1980.2', '--yaw', '254', '--pitch', '8', '--fov', '21.79', '--flies', '-153.9,0,422.9'];

function keptPicture(flight) {
  const folder = mkdtempSync(join(tmpdir(), 'soft-edges-')), run = `soft-edges-${process.pid}`;
  try {
    const said = spawnSync(process.execPath, [join(here, 'bench.mjs'), 'draw', '--mask', '--run', run, '--size', `${width * 2}x${height * 2}`, '--frames', '40', '--moving', '36', '--out', join(folder, 'flight.png'), ...flight],
      { encoding: 'utf8', env: { ...process.env, SKY_BENCH_FAIR: '30' } });
    assert.equal(said.status, 0, said.stderr);
    const px = readFileSync(join(kept, run, 'clouds.f32')), dots = new Float32Array(px.buffer.slice(px.byteOffset, px.byteOffset + px.length));
    return Float32Array.from({ length: width * height }, (_, i) => (dots[i * 4] + dots[i * 4 + 1] + dots[i * 4 + 2]) / 3 + dots[i * 4 + 3] * skyBehind);
  } finally {
    rmSync(folder, { recursive: true, force: true });
    rmSync(join(kept, run), { recursive: true, force: true });
  }
}

export function jumpsOnBordersOverWithin(light) {
  const sums = [0, 0];
  for (let y = lowest; y < highest; y++) for (let x = edge; x < width - edge; x++) sums[x % block === 0 ? 0 : 1] += Math.abs(light[y * width + x] - light[y * width + x - 1]);
  return (sums[0] / sums[1]) * (block - 1);
}

export function longestStraightCut(light) {
  let longest = { dots: 0 };
  for (const upright of [true, false]) {
    const at = (across, along) => (upright ? light[along * width + across] : light[across * width + along]), jump = (across, along) => at(across, along) - at(across - 1, along);
    const [first, last, from, till] = upright ? [edge, width - edge, lowest, highest] : [lowest, highest, edge, width - edge];
    for (let across = first; across < last; across += block)
      for (let along = from, dots = 0, before = 0; along < till; along++) {
        const own = jump(across, along), cut = Math.abs(own) > Math.max(cutOver, cutOverBeside * Math.abs(jump(across - 1, along)), cutOverBeside * Math.abs(jump(across + 1, along)));
        dots = !cut ? 0 : own * before > 0 ? dots + 1 : 1;
        before = cut ? own : 0;
        if (dots > longest.dots) longest = { dots, upright, across, till: along };
      }
  }
  return longest;
}

let light;
before(() => {
  if (!without) light = keptPicture(pastANearCloud);
});

test('no far cloud behind a near one has an outline in steps while the eye flies', { skip: without }, () => {
  const steps = jumpsOnBordersOverWithin(light);
  assert.ok(steps < stepsMost, `the light jumps ${steps.toFixed(2)} times as much on the traced blocks' borders as within them`);
});

test('no bright patch of cloud is cut off along a straight line while the eye flies', { skip: without }, () => {
  const cut = longestStraightCut(light);
  assert.ok(cut.dots < longestCut, `a straight cut of ${cut.dots} dots: ${JSON.stringify(cut)}`);
});
