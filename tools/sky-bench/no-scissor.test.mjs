// A shower's rim thins out against the sky (476): the first shower of a new world, 22 km off home's beach at noon, once went from nothing to solid within some fifty metres, so it ended along a crisp line as if cut out with scissors, dark grey right up to clear blue. Held by how many dots of the kept clouds its outline takes from clear to solid. Skipped where the bench has no compiler or driver (README.md); half a minute where it has.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from './bench.mjs';
import { pngRead } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url)), kept = process.env.SKY_BENCH_BUILD ?? join(here, 'build');
const softest = 5.7, outline = { left: 150, right: 280, top: 0, bottom: 140 }, from = 0.35, to = 0.65;
const look = ['--hour', '12', '--x', '455', '--z', '372', '--eye', '3', '--yaw', '229', '--pitch', '8', '--fov', '45', '--world', '600'];
const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

function edgeWidths({ width, height, rgb }) {
  const hidden = (x, y) => rgb[((height - 1 - y) * width + x) * 3] / 255, widths = [];
  for (let y = outline.top + 1; y < outline.bottom; y++)
    for (let x = outline.left; x < outline.right; x++) {
      const at = hidden(x, y);
      if (at <= from || at >= to) continue;
      const across = (hidden(x + 1, y) - hidden(x - 1, y)) / 2, down = (hidden(x, y + 1) - hidden(x, y - 1)) / 2;
      widths.push(1 / Math.max(Math.hypot(across, down), 1e-3));
    }
  return widths.sort((a, b) => a - b);
}

test("a shower's rim thins out against the sky", { skip: without }, () => {
  const folder = mkdtempSync(join(tmpdir(), 'no-scissor-')), run = `no-scissor-${process.pid}`;
  try {
    const drawn = spawnSync(process.execPath, [join(here, 'bench.mjs'), 'draw', '--flat-haze', '--run', run, ...look, '--size', '1280x720', '--frames', '16', '--mask', '--out', join(folder, 'shower.png')],
      { encoding: 'utf8', env: { ...process.env, SKY_BENCH_FAIR: '30', SKY_BENCH_INPUTS: join(kept, 'inputs-fair-30') } });
    assert.equal(drawn.status, 0, drawn.stdout + drawn.stderr);
    const widths = edgeWidths(pngRead(readFileSync(join(folder, 'shower.mask.png')))), middle = widths[widths.length >> 1];
    console.log(`# the shower's rim is ${middle?.toFixed(1)} dots wide, over ${widths.length} dots of its outline`);
    assert.ok(widths.length > 200, 'the shower is no longer where this test looks for it');
    assert.ok(middle > softest, `the rim is ${middle.toFixed(1)} dots wide, not over ${softest}`);
  } finally {
    rmSync(folder, { recursive: true, force: true });
    rmSync(join(kept, run), { recursive: true, force: true });
  }
});
