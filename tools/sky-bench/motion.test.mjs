// Clouds that come into sight are whole at once with -clouds-at-once (brief 579): after a quarter turn against a low sun their edges are there in the first frames, with no more dots standing alone than in the same sky at rest, and no dark lines where a cliff lets go of them. About a minute and a half; needs what the bench needs.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { openTiles, quickClouds, tools, wallAt } from './bench.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const without = (() => {
  try {
    tools();
    return spawnSync('python3', ['-c', 'import numpy, PIL']).status === 0 ? false : 'no Python with numpy and Pillow';
  } catch (e) {
    return e.message;
  }
})();

function measured(folder, rest, args) {
  const said = spawnSync(process.execPath, [join(here, 'motion.mjs'), 'take', folder, '--rest', rest, '--rates', '120', '--size', '640x360', ...args], { encoding: 'utf8' });
  assert.equal(said.status, 0, said.stderr);
  return JSON.parse(readFileSync(join(folder, 'measured.json'), 'utf8'));
}

test('over 72 frames a second one dot in nine is worked out, as CloudsSpread says', () => {
  const quick = quickClouds(readFileSync(join(here, '../../unity/Assets/Boat/Scripts/Sky/CloudsSpread.cs'), 'utf8'));
  assert.equal(quick.sparse, 3);
  assert.equal(new Set(quick.turns.map(String)).size, 9);
  assert.equal(quick.untraced, -0.05);
});

test('a wall\'s edge stands where it is said to, and the tiles behind it are shut', () => {
  assert.ok(Math.abs(wallAt(0, 20, { fov: 60, width: 1280, height: 720 }, 0, 60) - 0.5) < 1e-9);
  const { data, width } = openTiles(0.5, 32, 8);
  assert.deepEqual(Array.from({ length: width }, (_, i) => data[i * 4]), [1, 1, 1, 1, 0, 0, 0, 0]);
});

test('what comes into sight is whole at once with -clouds-at-once', { skip: without }, () => {
  const folder = mkdtempSync(join(tmpdir(), 'motion-'));
  try {
    const today = measured(join(folder, 'today'), folder, ['--only', 'low', '--cases', 'quarter']), mended = measured(join(folder, 'mended'), folder, ['--only', 'low', '--cases', 'quarter', '--', '--define', 'SKY_AT_ONCE']);
    const cliffs = [[], ['--', '--define', 'SKY_AT_ONCE']].map((more, i) => measured(join(folder, `cliff${i}`), folder, ['--only', 'broken', '--cases', 'cliff', ...more])['broken-cliff-120']);
    const [before, after] = [today, mended].map((m) => m['low-quarter-120']);
    console.log(`# frame 8 after a quarter turn: ${(100 * before[8].sharp).toFixed(0)} % of the fine marks today, ${(100 * after[8].sharp).toFixed(0)} % mended, ${after[8].alone.toFixed(1)} dots alone in a thousand (${after[8].atRest.toFixed(1)} at rest); beside a cliff off by ${cliffs[0][16].off.toFixed(1)} today, ${cliffs[1][16].off.toFixed(1)} mended`);
    assert.ok(after[8].sharp > before[8].sharp + 0.2);
    for (const n of [1, 2, 4, 8, 16, 30]) assert.ok(after[n].alone <= after[n].atRest + 0.3, `frame ${n}: ${after[n].alone}`);
    assert.ok(cliffs[1][16].off < cliffs[0][16].off * 0.6);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});
