// Holds the three rumours to what was promised of them: the mountain's true height over the sea's edge and how large that is on a screen, its shape, the lamps' way, the cave a raft fits into, and that friends believe only a rumour that is whole. Needs `make.mjs --files` once (out/). Usage: node --test tools/walk-rumours/rumours.test.mjs
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), skip = existsSync(join(out, 'peak.js')) ? false : 'the page is not made: make.mjs', said = JSON.parse(readFileSync(join(here, 'rumours.json'), 'utf8')), page = (f) => import(join(out, f));

test('from home the top stands 2.1 degrees over the sea, some twenty dots of a 720 high picture', { skip }, async () => {
  const { overLine } = await page('peak.js'), up = overLine(2600, 2.5), dots = (Math.tan((up * Math.PI) / 180) * 360) / Math.tan((32 * Math.PI) / 180);
  assert.ok(Math.abs(up - 2.1) < 0.05, `${up}`);
  assert.ok(dots > 19 && dots < 23, `${dots}`);
});

test('the mountain kept for the page is the game\'s, top and all', () => {
  const { heights, wide } = JSON.parse(readFileSync(join(here, 'kept/peak.json'), 'utf8')), b = Buffer.from(heights, 'base64'), all = Array.from({ length: wide * wide }, (_, i) => b.readInt16LE(i * 2));
  assert.ok(Math.max(...all) > 2550 && Math.max(...all) <= 2620);
  assert.ok(all[0] < 0);
});

test('six lamps go the other way; one stops, stays under the raft for as long as one looks, and then goes down', { skip }, async () => {
  const { Stays, Stopper, lampsAt } = await page('deep.js'), at = (s, left = null) => lampsAt(s, null, left);
  assert.equal(at(40).length, 6);
  at(45).forEach((l, i) => i === Stopper || assert.ok(l.at[2] < at(35)[i].at[2]));
  for (const s of [Stays + 8, 300, 3000]) assert.ok(Math.hypot(...at(s)[Stopper].at) < 4.5 && at(s)[Stopper].much > 0.5);
  assert.ok(at(400, 300)[Stopper].much < 0.01);
  for (let s = 26; s < 120; s += 0.1) at(s + 0.1).forEach((l, i) => assert.ok(Math.hypot(...l.at.map((v, k) => v - at(s)[i].at[k])) < 0.75, `lamp ${i} leaps at ${s}`));
});

test('the raft goes into the cave under a roof, and stops before the roof meets the water', { skip }, async () => {
  const { Stops, Goes, roofAt } = await page('hollow.js');
  assert.ok(roofAt(Stops) > 3 && roofAt(Goes) < 0.6);
});

test('words are at most two short sentences, and the cloth comes only after the mountain has gone', () => {
  for (const { rumour } of said.places) for (const s of rumour.says) assert.ok(s.text.split(/[.!?]/).filter((t) => t.trim()).length <= 2 && s.text.length < 60, s.text);
  const { fades, scrap } = said.places[0].rumour;
  assert.ok(scrap.from >= fades[1]);
});

test('a friend\'s rumour is believed only when it is whole', { skip }, async () => {
  const { believed } = await page('friends.js'), within = { lo: [0, -9, 0], hi: [500, 90, 500] }, p = { at: [1, 1, 1], yaw: 0, pitch: 0, s: 1, doing: 'walk', who: 1 };
  assert.deepEqual(believed({ ...p, rumour: [12, 0, 3, -1, 0] }, within).rumour, [12, 0, 3, -1, 0]);
  for (const bad of [[NaN, 0, 0, -1, 0], [1, 0.5, 0, -1, 0], [1, 0, 0, -1], 'x', null]) assert.equal(believed({ ...p, rumour: bad }, within).rumour, undefined);
});
