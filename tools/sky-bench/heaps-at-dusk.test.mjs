// A heap after sunset is one soft body and no bundle of skins (686): a light on its thin places alone drew a bright rim round every fold. Held by how many dots within a heap are a bright line, paler than both the dots a little way to either side of them. Skipped where the bench has no compiler or driver (README.md); half a minute where it has. Two pictures already drawn are counted with node tools/sky-bench/heaps-at-dusk.test.mjs <picture.png>, its .mask.png beside it.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from './bench.mjs';
import { pngRead } from './lib.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const look = ['--hour', '18.167', '--eye', '250', '--yaw', 'sun+18', '--pitch', '17', '--fov', '50', '--size', '480x270'];
const reachShare = 4 / 270, within = 0.97, paler = 0.07, lineMost = 0.05, fewest = 5000;
const ways = [[1, 0], [0, 1], [0.7, 0.7], [0.7, -0.7]];

export function heapLines(picture, hidden) {
  const { width, height, rgb } = picture, reach = height * reachShare;
  const light = (x, y) => {
    const i = (Math.round(y) * width + Math.round(x)) * 3;
    return rgb[i] * 0.299 + rgb[i + 1] * 0.587 + rgb[i + 2] * 0.114;
  };
  const said = { dots: 0, lines: 0 }, edge = Math.ceil(reach);
  for (let y = edge; y < height - edge; y++) for (let x = edge; x < width - edge; x++) {
    if (hidden(x, y) < within || ways.some(([dx, dy]) => hidden(x + dx * reach, y + dy * reach) < within || hidden(x - dx * reach, y - dy * reach) < within)) continue;
    const own = light(x, y);
    said.dots++;
    if (ways.some(([dx, dy]) => own > (1 + paler) * Math.max(light(x + dx * reach, y + dy * reach), light(x - dx * reach, y - dy * reach)))) said.lines++;
  }
  return { dots: said.dots, lines: said.lines / Math.max(said.dots, 1) };
}

export function counted(file) {
  const picture = pngRead(readFileSync(file)), mask = pngRead(readFileSync(file.replace(/\.png$/, '.mask.png')));
  return heapLines(picture, (x, y) => mask.rgb[((mask.height - 1 - Math.floor((y * mask.height) / picture.height)) * mask.width + Math.floor((x * mask.width) / picture.width)) * 3] / 255);
}

const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

const asked = process.argv.slice(2).filter((a) => a.endsWith('.png'));
for (const file of asked) console.log(file, counted(file));

if (!asked.length) test('a heap ten minutes after sunset has no bright line round its folds', { skip: without }, () => {
  const folder = mkdtempSync(join(tmpdir(), 'heaps-at-dusk-'));
  try {
    const drawn = spawnSync(process.execPath, [join(here, 'bench.mjs'), 'draw', ...look, '--mask', '--out', join(folder, 'dusk.png')], { encoding: 'utf8' });
    assert.equal(drawn.status, 0, drawn.stdout + drawn.stderr);
    const { dots, lines } = counted(join(folder, 'dusk.png'));
    console.log(`# ${(lines * 100).toFixed(1)}% of ${dots} dots within the heaps are a bright line`);
    assert.ok(dots > fewest, 'the heaps are no longer where this test looks for them');
    assert.ok(lines < lineMost, `${(lines * 100).toFixed(1)}% of the heap is outlines`);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});
