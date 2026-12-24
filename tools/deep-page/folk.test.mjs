// The people of the city under the sea made ready for the game (folk.mjs, skin.mjs): numbers of two bytes kept as they were, and the shader's paint the page's own. The second is tried where the page has been made (make.mjs).
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { halved } from './folk.mjs';
import { File, fresh } from './skin.mjs';

const made = existsSync(join(dirname(fileURLToPath(import.meta.url)), 'out/reef.js'));

const whole = (h) => {
  const power = (h >> 10) & 31, rest = h & 1023, v = power === 0 ? (rest / 1024) * 2 ** -14 : (1 + rest / 1024) * 2 ** (power - 15);
  return h & 0x8000 ? -v : v;
};

test('a bone\'s numbers come back from two bytes as near as two bytes hold', () => {
  for (const v of [0, 1, -1, 0.5, 1.7345, -0.0123, 0.99999, 3e-5]) assert.ok(Math.abs(whole(halved(v)) - v) <= Math.max(Math.abs(v) / 2048, 6e-8), `${v} came back ${whole(halved(v))}`);
});

test('the game paints them as the page does', { skip: !made }, async () => assert.equal(readFileSync(File, 'utf8'), await fresh(), 'node tools/deep-page/skin.mjs'));
