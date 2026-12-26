// The eye flown among the clouds on the sky bench: no far cloud's top may carry a small box far darker than the cloud over and under it. The kept picture's look for its place before once took a hair of the next dot's distance for a dot of clear sky and fetched the middle of the view. Skipped where the bench has no compiler or driver (README.md); under a minute where it has.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from './bench.mjs';

const here = dirname(fileURLToPath(import.meta.url)), kept = process.env.SKY_BENCH_BUILD ?? join(here, 'build');
const width = 640, height = 360, dotsOver = 26, cloudy = 0.3, someCloud = 0.05, darkOf = 0.6;
const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

const amongTheClouds = ['--hour', '9', '--x', '-400', '--eye', '1700', '--z', '2600', '--yaw', '250', '--pitch', '0', '--flies', '-422.9,0,-153.9'];

function keptPicture(flight) {
  const folder = mkdtempSync(join(tmpdir(), 'no-boxes-')), run = `no-boxes-${process.pid}`;
  try {
    const said = spawnSync(process.execPath, [join(here, 'bench.mjs'), 'draw', '--mask', '--run', run, '--size', `${width * 2}x${height * 2}`, '--frames', '12', '--moving', '8', '--out', join(folder, 'flight.png'), ...flight],
      { encoding: 'utf8', env: { ...process.env, SKY_BENCH_FAIR: '30' } });
    assert.equal(said.status, 0, said.stderr);
    const px = readFileSync(join(kept, run, 'clouds.f32'));
    return new Float32Array(px.buffer.slice(px.byteOffset, px.byteOffset + px.length));
  } finally {
    rmSync(folder, { recursive: true, force: true });
    rmSync(join(kept, run), { recursive: true, force: true });
  }
}

export function boxesIn(dots) {
  const at = (x, y) => (y * width + x) * 4, cover = (x, y) => 1 - dots[at(x, y) + 3];
  const shade = (x, y) => Math.max(dots[at(x, y)], dots[at(x, y) + 1], dots[at(x, y) + 2]) / Math.max(cover(x, y), 1e-3);
  const boxes = [];
  let looked = 0;
  for (let y = height / 2 + dotsOver; y < height - 2; y += 2)
    for (let x = 0; x < width; x += 2) {
      const own = [[x, y], [x + 1, y], [x, y + 1], [x + 1, y + 1]], round = [[x, y - 1], [x + 1, y - 1], [x, y + 2], [x + 1, y + 2]];
      if (own.some((p) => cover(...p) < cloudy) || round.some((p) => cover(...p) < someCloud)) continue;
      looked++;
      if (own.reduce((sum, p) => sum + shade(...p), 0) / 4 < darkOf * Math.min(...round.map((p) => shade(...p)))) boxes.push([x, y]);
    }
  return { looked, boxes };
}

test('no small dark box stands along the tops of the far clouds while the eye flies', { skip: without }, () => {
  const { looked, boxes } = boxesIn(keptPicture(amongTheClouds));
  assert.ok(looked > 1000, `only ${looked} blocks of far cloud to look at`);
  assert.equal(boxes.length, 0, `dark boxes at ${JSON.stringify(boxes)}`);
});
