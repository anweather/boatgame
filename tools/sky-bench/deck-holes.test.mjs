// A hole in a grey deck under a low sun is a hole and no outline of one (680): the evening's wash of slate filled the holes and kept the light on their edges, so a broken overcast at first light was veined like marble. Held by how many dots along the holes' edges are paler than the deck beside them and the hole both, and by the hole being paler than the deck. Skipped where the bench has no compiler or driver (README.md); half a minute where it has.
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
const look = ['--hour', '6.6', '--eye', '200', '--x', '41200', '--z', '72', '--yaw', '60', '--pitch', '14', '--size', '480x270'];
const reach = 14, lowest = 155, fewest = 1000, paler = 2, outlinedMost = 0.08, holePaler = 20;
const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

export function holeEdges(picture, mask) {
  const { width, height } = picture, light = (x, y) => (picture.rgb[(y * width + x) * 3] * 0.299 + picture.rgb[(y * width + x) * 3 + 1] * 0.587 + picture.rgb[(y * width + x) * 3 + 2] * 0.114);
  const hidden = (x, y) => mask.rgb[((mask.height - 1 - Math.floor((y * mask.height) / height)) * mask.width + Math.floor((x * mask.width) / width)) * 3] / 255;
  const round = (x, y, is) => {
    let sum = 0, n = 0;
    for (let dy = -reach; dy <= reach; dy += 2) for (let dx = -reach; dx <= reach; dx += 2)
      if (dx * dx + dy * dy <= reach * reach && is(hidden(x + dx, y + dy))) [sum, n] = [sum + light(x + dx, y + dy), n + 1];
    return n > 3 ? sum / n : NaN;
  };
  const said = { edges: 0, outlined: 0, holeOverDeck: 0 };
  for (let y = reach; y < lowest; y++) for (let x = reach; x < width - reach; x++) {
    const at = hidden(x, y);
    if (at <= 0.25 || at >= 0.95) continue;
    const deck = round(x, y, (h) => h > 0.97), hole = round(x, y, (h) => h < 0.1);
    if (Number.isNaN(deck + hole)) continue;
    said.edges++;
    if (light(x, y) > Math.max(deck, hole) + paler) said.outlined++;
    said.holeOverDeck += hole - deck;
  }
  return { edges: said.edges, outlined: said.outlined / said.edges, holeOverDeck: said.holeOverDeck / said.edges };
}

test('a hole in the deck at first light has no pale outline', { skip: without }, () => {
  const folder = mkdtempSync(join(tmpdir(), 'deck-holes-'));
  try {
    const drawn = spawnSync(process.execPath, [join(here, 'bench.mjs'), 'draw', ...look, '--mask', '--out', join(folder, 'dawn.png')], { encoding: 'utf8', env: { ...process.env, SKY_BENCH_FAIR: '30' } });
    assert.equal(drawn.status, 0, drawn.stdout + drawn.stderr);
    const read = (name) => pngRead(readFileSync(join(folder, name))), { edges, outlined, holeOverDeck } = holeEdges(read('dawn.png'), read('dawn.mask.png'));
    console.log(`# ${(outlined * 100).toFixed(0)}% of ${edges} dots along the holes' edges are paler than deck and hole; the hole is ${holeOverDeck.toFixed(0)} of 255 paler than the deck`);
    assert.ok(edges > fewest, 'the holes are no longer where this test looks for them');
    assert.ok(outlined < outlinedMost, `${(outlined * 100).toFixed(0)}% of the edge is an outline`);
    assert.ok(holeOverDeck > holePaler, 'the hole is filled with slate');
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});
