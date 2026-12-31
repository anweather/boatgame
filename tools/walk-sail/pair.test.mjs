// The walking page with the crossing in it, in a browser: alone with no room at all one still boards and sails, and home from the list is the walk it was, with nothing of the sea loaded; two over a bad line sail one raft, each with a hand of her, and the other sails her on when the first closes the page. Left out where the page is not made.
import assert from 'node:assert/strict';
import { existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { test } from 'node:test';
import { apart, notes, summed } from './pair.mjs';
import { aboard, Bad, blind, browsed, facts, steers, until } from './see.mjs';

const here = dirname(fileURLToPath(import.meta.url)), made = join(here, 'out'), skip = existsSync(join(made, 'sails.js')) && existsSync(join(made, 'the-cay/0.json')) ? false : 'the page is not made: node tools/walk-sail/make.mjs', o = { size: [480, 270], share: 0.4 };

test('with no room one boards, sails and brings the village in; home from the list loads nothing of the sea', { skip }, async () => {
  const b = await browsed();
  try {
    const page = await b.opens(o);
    await blind(page);
    await aboard(page);
    await steers(page);
    assert.ok(await until(page, () => window.walk.voyage.places['home-village']?.folk && Math.hypot(window.walk.voyage.row[7], window.walk.voyage.row[9]) > 1.2, null, 30000), JSON.stringify(await facts(page)));
    await page.close();
    const home = await b.opens({ ...o, place: 'home-village' }), asked = await home.evaluate(() => performance.getEntriesByType('resource').map((r) => r.name.split('/').pop()));
    assert.ok(!asked.some((f) => ['sails.js', 'raft.json', 'worker.js', 'voyage.js'].includes(f)), asked.join(' '));
    assert.equal(await home.evaluate(() => window.walk.voyage), null);
    assert.deepEqual([...new Set(b.said)], []);
  } finally {
    await b.close();
  }
});

test('two on one raft over a bad line', { skip }, async () => {
  const b = await browsed(Bad, { stepped: true });
  try {
    const [one, two] = [await b.opens({ ...o, name: 'one' }), await b.opens({ ...o, name: 'two' })];
    await Promise.all([blind(one), blind(two)]);
    const goes = await b.stepped();
    await aboard(one);
    await steers(one);
    assert.ok(await goes(10, two, () => window.walk.voyage.touched && window.walk.voyage.others.size > 0));
    await aboard(two, [-0.4, 0.02, -1]);
    await steers(two);
    await goes(5);
    await Promise.all([notes(one), notes(two)]);
    await goes(3);
    const [a_, c_] = await Promise.all([one, two].map((p) => p.evaluate(() => window.noted))), lay = summed(apart(a_, c_));
    const [a, c] = await Promise.all([facts(one), facts(two)]);
    assert.deepEqual([a.captain, a.mine, c.captain, c.mine], ['me', { oar: true, sheet: false }, 'other', { oar: false, sheet: true }]);
    assert.ok(c.wrong < 60, `${c.wrong} mm wrong when last told`);
    assert.ok(lay.frames > 20 && lay.alongTheWater.worst < 0.5 && lay.upAndDown.worst < 0.15, `at the same moment of the sea's clock: ${JSON.stringify(lay)}`);
    await one.close();
    assert.ok(await goes(9, two, () => window.walk.voyage.crew.captain === window.walk.voyage.me && window.walk.voyage.mine.oar && window.walk.voyage.mine.sheet), JSON.stringify(await facts(two)));
    assert.deepEqual([...new Set(b.said)], []);
  } finally {
    await b.close();
  }
});
