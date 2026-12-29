// Two tabs of the page in the stand-in room: one raft, the second follows the first's, its pegs and its pointing arm are seen, and the helm changes hands. Run: node --test tools/way-page/two.test.mjs
import assert from 'node:assert/strict';
import { copyFileSync, mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';
import { made } from './make.mjs';

test('two on one raft', { timeout: 100000 }, async () => {
  await made();
  const folder = mkdtempSync(join(tmpdir(), 'way-two-'));
  copyFileSync(join(dirname(fileURLToPath(import.meta.url)), 'out/finding-the-way.html'), join(folder, 'index.html'));
  const { pages, said, close } = await opened(folder, '', { size: [480, 270], tabs: 2, standin: { rate: 30, lost: 0.1, late: 0.1 } });
  const both = async (seconds) => { for (let t = 0; t < seconds; t += 0.1) { for (const q of pages) await q.evaluate(() => way.runs(0.1)); await pages[0].waitForTimeout(12); } };
  try {
    for (const q of pages) { await q.waitForSelector('#two:not([hidden])'); await q.evaluate(() => { way.still(); document.getElementById('together').click(); }); await q.waitForTimeout(200); }
    await pages[0].evaluate(() => { way.does.go(); way.keys.add('ArrowRight'); });
    await both(3);
    await pages[0].evaluate(() => way.keys.clear());
    await pages[1].evaluate(() => { way.me.yaw = 35; way.does.cut(); way.does.point(); });
    await both(2);
    const [a, b] = await Promise.all(pages.map((q) => q.evaluate(() => ({ ...way.now, follows: way.follows(), pegs: way.friends.other.pegs, points: way.friends.other.points }))));
    assert.equal(a.follows, false); assert.equal(b.follows, true);
    assert.ok(Math.abs(((a.heading - a.bearing + 540) % 360) - 180) > 25, 'the helm turned her');
    assert.ok(Math.abs(((a.heading - b.heading + 540) % 360) - 180) < 4, `one heading: ${a.heading} ${b.heading}`);
    assert.ok(Math.hypot(a.at[0] - b.at[0], a.at[1] - b.at[1]) < 60, 'one place');
    assert.deepEqual(a.pegs, [35]); assert.equal(a.points, true);
    await pages[1].evaluate(() => way.does.helm());
    await both(1.5);
    assert.deepEqual(await Promise.all(pages.map((q) => q.evaluate(() => way.follows()))), [true, false]);
    assert.deepEqual(said, []);
  } finally { await close(); rmSync(folder, { recursive: true }); }
});
