// Opens every place of the made page in a real browser as a phone does, walks a few steps in it at noon and at dusk, and turns round: nothing may be said to go wrong, on the page or by the graphics card, and what is drawn stays within what a phone is held to. ONLY=key,key for some of them.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), only = (process.env.ONLY || undefined)?.split(','), places = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places.filter((p) => !only || only.includes(p.key));

test('every place opens and nothing goes wrong', { concurrency: 3 }, async (t) => {
  await Promise.all(places.map((place) => t.test(place.name, { skip: existsSync(join(out, place.key, '0.json')) ? false : 'the page is not made' }, async () => {
    const { page, said, close } = await opened(out, place.key, { size: [390, 844], phone: true });
    try {
      const most = await page.evaluate(async () => {
        const w = window.walk, d = w.drawn, turn = () => new Promise((r) => requestAnimationFrame(r)), most = [0, 0], wrong = [];
        for (const hour of [0, 1]) {
          Object.assign(w.state, { t: hour, want: hour, share: 0.3, wakes: null });
          for (let k = 0; k < 8; k++) {
            w.state.yaw += Math.PI / 4;
            w.state.keys.add('KeyW');
            for (let i = 0; i < 3; i++) await turn();
            most[0] = Math.max(most[0], d.counted.triangles);
            most[1] = Math.max(most[1], d.counted.draws);
            const e = d.gl.getError();
            if (e) wrong.push(`the graphics card says ${e} at ${hour}`);
          }
        }
        w.state.keys.clear();
        return { most, wrong, at: w.body.at };
      });
      assert.deepEqual([...said, ...most.wrong], []);
      assert.ok(most.at.every(Number.isFinite), 'one is somewhere');
      if (place.told) assert.ok(most.most[0] <= 250e3 && most.most[1] <= 92, `${Math.round(most.most[0])} triangles, ${most.most[1]} draws`);
    } finally {
      await close();
    }
  })));
});
