// Opens every place of the made page in a real browser as a phone does, walks a few steps in it at noon and at dusk, and turns round: nothing may be said to go wrong, on the page or by the graphics card, and what is drawn stays within what a phone is held to. ONLY=key,key for some of them; PAGE=folder for another made page, as tools/walk-sail/out, the whole one that is put online: in the towns alone the cay asks in vain for the crossing (voyage.js), which only that one has.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';
import { Drawn } from './page/draw.js';

const here = dirname(fileURLToPath(import.meta.url)), out = resolve(process.env.PAGE || join(here, 'out')), alone = !existsSync(join(out, 'voyage.js')), crossing = (said) => /voyage\.js|status of 404/.test(said), only = (process.env.ONLY || undefined)?.split(','), places = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places.filter((p) => !only || only.includes(p.key));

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
            for (let i = 0; i < 6; i++) await turn();
            for (let i = 0; i < 20 && (d.counted.triangles > 250e3 || d.counted.draws > 92); i++) await turn();
            most[0] = Math.max(most[0], d.counted.triangles);
            most[1] = Math.max(most[1], d.counted.draws);
            const e = d.gl.getError();
            if (e) wrong.push(`the graphics card says ${e} at ${hour}`);
          }
        }
        w.state.keys.clear();
        return { most, wrong, at: w.body.at };
      });
      assert.deepEqual([...said.filter((s) => !(alone && place.key === 'the-cay' && crossing(s))), ...most.wrong], []);
      assert.ok(most.at.every(Number.isFinite), 'one is somewhere');
      assert.ok(most.most[0] <= 250e3 && most.most[1] <= 92, `${Math.round(most.most[0])} triangles, ${most.most[1]} draws`);
    } finally {
      await close();
    }
  })));
});

test('what comes for a place one has left already is let go without a word', async () => {
  const left = Object.assign(Object.create(Drawn.prototype), { town: null });
  await left.paintedFrom('home-village');
  left.comes(new Uint8Array(4));
  assert.equal(left.town, null);
});
