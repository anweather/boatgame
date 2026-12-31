// The level streaks left in far heaps under a big cloud's foot over home's trees (#1795): there as the game draws them, gone with -no-stripes, counted beside the same clouds asked for more often. Skipped where the bench has no compiler or driver (README.md); a minute or two where it has.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { tools } from './bench.mjs';
import { rowsOf, strays, underTheFoot } from './rows.mjs';

const levelMost = 0.3, worstMost = 1.5, levelToday = 1;
const without = (() => {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
})();

const painted = (light) => Float32Array.from({ length: 128 * 96 }, (_, i) => light(i % 128, Math.floor(i / 128)));

test('a streak in one picture alone is counted, a cloud in both is not', () => {
  const cloud = (x, y) => 120 + 60 * Math.sin(y / 5) * Math.cos(x / 9), right = painted(cloud), streaked = painted((x, y) => cloud(x, y) + (y % 12 < 3 ? 4 : 0));
  assert.equal(strays(right, right, 128, 96).share, 0);
  assert.ok(strays(streaked, right, 128, 96).share > 30);
  assert.equal(strays(streaked, right, 128, 96, true).share, 0);
});

test('no level streaks in the far heaps with -no-stripes, where today there are', { skip: without }, () => {
  const [today, mended] = rowsOf(underTheFoot, [[], ['--looks', 'all,no-stripes']]);
  console.log(`# level: ${today.level.share.toFixed(2)} % today (${today.level.worst.toFixed(1)} at worst), ${mended.level.share.toFixed(2)} % with -no-stripes (${mended.level.worst.toFixed(1)})`);
  assert.ok(today.level.share > levelToday, 'the count no longer sees what it was made for');
  assert.ok(mended.level.share < levelMost && mended.level.worst < worstMost);
});
