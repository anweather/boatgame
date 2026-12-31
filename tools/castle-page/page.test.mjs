// The castle island's page (#1823), opened as a visitor does: no fault, every stop drawn, under 400,000 triangles wherever one stands on its ways or on the water, a light far shape at three kilometres, and its own walker gets from the landing to the shrine and to the keep's top. Left out where the page is not made: node tools/castle-page/make.mjs, then node --test tools/castle-page/page.test.mjs
import assert from 'node:assert/strict';
import { existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { after, before, test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const made = join(dirname(fileURLToPath(import.meta.url)), 'out/the-castle-island.html'), skip = existsSync(made) ? false : 'the page is not made';
let held;
before(async () => { if (!skip) held = await opened(made, { size: [96, 54] }); });
after(async () => { await held?.close(); });

test('every stop is drawn without a fault', { skip }, async () => {
  const told = await held.page.evaluate(() => Object.keys(castle.views).map((key) => { castle.see(castle.views[key]); castle.draw(); return [key, castle.state.counted.triangles, castle.state.eye.every(Number.isFinite)]; }));
  assert.ok(told.length >= 12);
  for (const [key, n, fine] of told) assert.ok(n > 1000 && fine, key);
  assert.deepEqual(held.wrong, []);
});

test('under 400,000 triangles near by, and light from three kilometres', { skip }, async () => {
  const told = await held.page.evaluate(() => {
    for (const k of ['drawElements', 'drawElementsInstanced', 'drawArrays', 'drawArraysInstanced']) WebGL2RenderingContext.prototype[k] = () => {};
    const all = [], from = (name, v) => { castle.see(v); castle.draw(); all.push([Math.round(castle.state.counted.triangles), name]); };
    for (const w of castle.isle().ways) for (let k = 0; k <= 4; k++) for (const yaw of [0, 120, 240]) from(`${w.name} ${k / 4} ${yaw}`, { way: w.name, at: k / 4, yaw });
    for (let k = 0; k < 8; k++) { const a = (k * Math.PI) / 4; from(`sea ${k}`, { eye: [Math.sin(a) * 520, 2.5, Math.cos(a) * 520], yaw: (k * 45 + 180) % 360 }); }
    from('three kilometres', { eye: [-500, 3, -3000], yaw: 9 });
    return all;
  });
  const far = told.pop(), most = told.sort((a, b) => b[0] - a[0])[0];
  console.log(`the most: ${most[0]} at ${most[1]}; from three kilometres ${far[0]}`);
  assert.ok(most[0] < 400000, `${most[0]} at ${most[1]}`);
  assert.ok(far[0] < 110000, `${far[0]} from three kilometres`);
});

test('the page walks its own ways', { skip }, async () => {
  const stuck = await held.page.evaluate(() => {
    const w = castle.walker(), out = [];
    for (const way of castle.isle().ways) {
      w.Put(way.line[0][0], way.line[0][2] + 0.1, way.line[0][1]);
      for (const [x, z] of way.line) {
        let n = 0;
        for (; Math.hypot(x - w.x, z - w.z) > 0.6 && n < 200; n++) { const d = Math.hypot(x - w.x, z - w.z); w.Step(((x - w.x) / d) * 2.2, ((z - w.z) / d) * 2.2, 1 / 30); }
        if (n >= 200) { out.push(`${way.name} at ${x}, ${z}`); break; }
      }
    }
    return out;
  });
  assert.deepEqual(stuck, []);
});
