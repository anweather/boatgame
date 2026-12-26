// The eye flown out of a cloud toward the sun, into one, and set down by a cut in a cloud's last thin mist, on the sky bench: the sky may not be full of white and dark grains, with the full clouds or the light ones. The march once began up to 75 m off and could step back behind the eye, so each dot met the thin mist round it or missed it by luck. Skipped where the bench has no compiler or driver (README.md); under a minute where it has.
import { before, test } from 'node:test';
import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { mkdtempSync, readFileSync, readdirSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from './bench.mjs';
import { pngRead } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const grainMost = 1.6, skyShare = 0.4, apart = [4, 8];
const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

const towardTheSun = ['--hour', '12', '--yaw', 'sun', '--pitch', '5', '--x', '0', '--eye', '2500', '--size', '640x360', '--as-kept'];
export const flights = {
  'out of a cloud': [...towardTheSun, '--z', '6850', '--flies', '0,0,-500', '--film', '61', '--every', '10', '--frames', '80'],
  'into a cloud': [...towardTheSun, '--z', '-3900', '--flies', '0,0,-500', '--film', '61', '--every', '10', '--frames', '80'],
  'after a cut': [...towardTheSun, '--z', '6650', '--film', '16', '--every', '3', '--frames', '16'],
};

export function grainOf({ width, height, rgb }) {
  const light = (x, y) => (rgb[(y * width + x) * 3] + rgb[(y * width + x) * 3 + 1] + rgb[(y * width + x) * 3 + 2]) / 3;
  return Math.max(...apart.map((off) => {
    let sum = 0, dots = 0;
    for (let y = off; y < height * skyShare; y++)
      for (let x = off; x < width - off; x++, dots++) sum += Math.min(Math.abs(light(x, y) - (light(x - off, y) + light(x + off, y)) / 2), Math.abs(light(x, y) - (light(x, y - off) + light(x, y + off)) / 2));
    return sum / dots;
  }));
}

export function grainsOf(flight, clouds = []) {
  const folder = mkdtempSync(join(tmpdir(), 'out-of-a-cloud-'));
  return new Promise((done, failed) => {
    const p = spawn(process.execPath, [join(here, 'bench.mjs'), 'draw', '--out', join(folder, 'film.png'), ...flight, ...clouds], { env: { ...process.env, SKY_BENCH_FAIR: '30', LP_NUM_THREADS: '1' } }), said = [];
    p.stderr.on('data', (d) => said.push(d));
    p.stdout.resume();
    p.on('close', (code) => {
      try {
        if (code !== 0) throw new Error(Buffer.concat(said).toString());
        done(readdirSync(folder).filter((f) => /-\d+\.png$/.test(f)).sort().map((f) => grainOf(pngRead(readFileSync(join(folder, f))))));
      } catch (e) {
        failed(e);
      } finally {
        rmSync(folder, { recursive: true, force: true });
      }
    });
  });
}

const kinds = { 'the full clouds': [], 'the light clouds': ['--light'] }, seen = {};
before(async () => {
  if (without) return;
  const asked = Object.entries(flights).flatMap(([flight, look]) => Object.entries(kinds).map(([kind, clouds]) => [`${flight}, ${kind}`, look, clouds]));
  await Promise.all(asked.map(async ([name, look, clouds]) => (seen[name] = await grainsOf(look, clouds))));
});

for (const flight of Object.keys(flights))
  for (const kind of Object.keys(kinds))
    test(`no snow ${flight}, ${kind}`, { skip: without }, () => {
      const grains = seen[`${flight}, ${kind}`], most = Math.max(...grains);
      console.log(`# ${flight}, ${kind}: ${grains.map((g) => g.toFixed(2)).join(' ')} of 255`);
      assert.ok(most < grainMost, `a dot stands ${most.toFixed(2)} of 255 off those round it, not under ${grainMost}`);
    });
