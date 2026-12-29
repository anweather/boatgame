// No dark specks low in a low sun's sky (#1814): the rays' shade on the sky, the sun a degree under and small high clouds about, has no dots in it. They were those clouds' shadows, each read at one point and taken for 20 km of cloud. The sky is drawn with the rays and without, and what the rays take is compared with its own mean round about.
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { draw, tools } from './bench.mjs';
import { pngRead } from './lib.mjs';

const width = 480, height = 270, round = 6;
const view = ['--hour', '18.069', '--x', '30455', '--z', '372', '--yaw', 'sun+35', '--pitch', '9', '--fov', '14', '--weather', 'cirrus=0.8,humidity=0.05', '--size', `${width}x${height}`, '--frames', '8'];

function missing() {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
}

export function worstDot(taken) {
  let worst = 0;
  for (let y = round; y < height - round; y += 2)
    for (let x = round; x < width - round; x += 2) {
      const at = y * width + x, about = (taken[at - round] + taken[at + round] + taken[at - round * width] + taken[at + round * width]) / 4;
      worst = Math.max(worst, taken[at] - about);
    }
  return worst;
}

test('the rays of a low sun put no specks on the sky', { skip: missing() }, () => {
  const folder = mkdtempSync(join(tmpdir(), 'specks-'));
  try {
    const light = (name, more) => {
      draw([...view, ...more, '--out', join(folder, name)]);
      const { rgb } = pngRead(readFileSync(join(folder, name)));
      return Float32Array.from({ length: width * height }, (_, i) => (rgb[i * 3] + rgb[i * 3 + 1] + rgb[i * 3 + 2]) / 3);
    };
    const without = light('without.png', ['--set', '_RaysFaded=1']), withRays = light('with.png', []);
    const worst = worstDot(without.map((v, i) => v - withRays[i]));
    assert.ok(worst < 3, `a speck ${worst.toFixed(1)} of 255 darker than the sky round it`);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});
