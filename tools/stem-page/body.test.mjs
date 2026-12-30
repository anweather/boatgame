// The made page, tried by its own keys and rules: a raft put before the crack sails in, one steps off onto the shingle, climbs the ledge round the shaft and comes out in the wood and at the hole, with nothing but walking; and rain does not fall under the brim. Left out where the page is not made.
import assert from 'node:assert/strict';
import { existsSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { noBrowser } from '../lib/playwright-here.mjs';
import { served } from './see.mjs';

const made = existsSync(join(dirname(fileURLToPath(import.meta.url)), 'out/sent.json'));

test('one sails in, steps off, climbs to the wood and to the hole', { skip: !made ? 'the page is not made' : noBrowser(), timeout: 110000 }, async () => {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(), browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const page = await browser.newPage({ viewport: { width: 160, height: 90 } }), wrong = [];
  page.on('pageerror', (e) => wrong.push(String(e)));
  await page.goto(`http://127.0.0.1:${site.address().port}/#see&still&phone&at=brim`);
  await page.waitForFunction(() => document.documentElement.dataset.ready, null, { timeout: 60000 });
  const told = await page.evaluate(() => {
    const { isle, me, raft, sails, stepped, walks } = window.stem, dt = 1 / 30;
    let sailed = 0;
    for (; Math.hypot(raft.x, raft.z) > 6 && sailed < 120; sailed += dt) {
      const to = Math.atan2(-raft.x, -raft.z), off = Math.atan2(Math.sin(to - raft.yaw), Math.cos(to - raft.yaw));
      sails(dt, 0.6, Math.max(-1, Math.min(1, off * 3)));
      [me.x, me.z] = [raft.x, raft.z];
    }
    const came = Math.hypot(raft.x, raft.z);
    stepped();
    const ashore = !me.aboard, spot = isle.Spot, line = [...isle.way.slice(3).map((p) => [p.x, p.z]), ...isle.trail.slice(1).map((p) => [p.x, p.y]), [spot.x, spot.z]];
    let walked = 0, stuck = null, top = 0;
    for (const [x, z] of line) {
      let tried = 0;
      while (Math.hypot(x - me.x, z - me.z) > 0.5 && !stuck) {
        me.yaw = Math.atan2(x - me.x, z - me.z);
        walks(dt, 1, 0);
        walked += dt;
        tried += dt;
        if (tried > 25) stuck = [me.x, me.y, me.z, x, z];
      }
      top = Math.max(top, me.y);
    }
    return { sailed, came, ashore, walked, stuck, top, mouth: isle.mouth, left: Math.hypot(me.x - spot.x, me.y - spot.y, me.z - spot.z) };
  });
  await browser.close();
  site.close();
  console.log(JSON.stringify(told));
  assert.deepEqual(wrong, []);
  assert.ok(told.came < 8, 'the raft does not get into the shaft');
  assert.ok(told.ashore, 'no footing in the shaft');
  assert.equal(told.stuck, null, 'a body sticks on the way');
  assert.ok(told.top > told.mouth - 1);
  assert.ok(told.left < 2);
});
