// Places joined by walking (`joins` in places.json): from the last hut of the home village one walks on up the path and is on home's hill, facing on, and back down again; the two ends lie apart, so that nobody is sent to and fro; the hour goes along.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { opened } from './look.mjs';
import { bodyIn, townOf } from './route.mjs';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), places = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places, joined = places.flatMap((p) => (p.joins ?? []).map((j) => ({ from: p, ...j, to: places.find((q) => q.key === j.to) }))), made = joined.every((j) => existsSync(join(out, j.from.key, '0.json')));

test('one arrives on the ground, clear of the way back', { skip: made ? false : 'the page is not made' }, async () => {
  assert.ok(joined.length > 1);
  for (const j of joined) {
    const town = await townOf(j.to.key), body = bodyIn(town), y = town.heightAt(j.eye[0], j.eye[1]);
    body.at = [j.eye[0], y, j.eye[1]];
    body.ready();
    assert.ok(y > town.facts.water + 0.5 && body.held(j.eye[0], y, j.eye[1]).deep < 0.05, `${j.from.key} to ${j.to.key} arrives at ${y.toFixed(1)}`);
    for (const back of j.to.joins) assert.ok(Math.hypot(back.at[0] - j.eye[0], back.at[1] - j.eye[1]) > back.near + 3, 'one would go straight back');
  }
});

test('whoever wades in under the home village\'s dock until the planks hold their head can turn back out to sea', { skip: made ? false : 'the page is not made' }, async () => {
  const town = await townOf('home-village'), wedged = [1331.8839643462397, -0.6229260546609151, 873.6642416906449], far = [0, 1, 2, 3, 4, 5, 6, 7].map((k) => {
    const body = bodyIn(town), way = (k * Math.PI) / 4;
    body.at = [...wedged];
    for (let i = 0; i < 80; i++) {
      body.ready();
      body.step(0.05, Math.sin(way) * 0.07, Math.cos(way) * 0.07, false);
      assert.ok(body.at[1] > 0.9 || body.held(...body.at).deep < 0.03, `their head went into the planks, walking ${k * 45} degrees`);
    }
    return Math.hypot(body.at[0] - wedged[0], body.at[2] - wedged[2]);
  });
  assert.ok(far.filter((m) => m > 1.5).length >= 3, `they got ${far.map((m) => m.toFixed(1)).join(', ')} m off`);
});

test('one walks from the village on to the hill and back, at the same hour', { skip: made ? false : 'the page is not made' }, async () => {
  const [up] = joined.filter((j) => j.from.key === 'home-village'), { page, said, close } = await opened(out, up.from.key, { size: [640, 360] });
  try {
    for (const j of [up, joined.find((o) => o.from === up.to)]) {
      await page.evaluate(([x, z, far]) => {
        const w = window.walk, s = w.state, y = w.drawn.town.heightAt(x - far, z - far);
        w.body.at = [x - far, y, z - far];
        Object.assign(s, { high: y, t: 0.8, want: 0.8, share: 0.4, yaw: Math.PI / 4 });
        s.keys.add('KeyW');
      }, [...j.at, 2.4]);
      await page.waitForFunction((size) => window.walk.state.walking && window.walk.drawn.town.facts.name === size, j.to.name, { timeout: 60000 });
      const t = await page.evaluate(() => (window.walk.state.keys.clear(), window.walk.state.t));
      assert.ok(Math.abs(t - 0.8) < 0.02, `the hour is ${t}`);
    }
    assert.deepEqual(said, []);
  } finally {
    await close();
  }
});
