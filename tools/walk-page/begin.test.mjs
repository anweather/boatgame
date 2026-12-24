// Where one begins in each place, held for all eight people one can be: the spots the page itself chooses (spotOf in page/main.js, by the same rule) have a floor under them, are out of the water and in nobody's wall.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { bodyIn, townOf } from './route.mjs';

const places = JSON.parse(readFileSync(new URL('places.json', import.meta.url), 'utf8')).places, page = readFileSync(new URL('page/main.js', import.meta.url), 'utf8');
const rule = page.slice(page.indexOf('function spotOf'), page.indexOf('async function enter')), spotIn = (body) => new Function('body', `${rule}; return spotOf;`)(body);

for (const place of places) {
  const town = await townOf(place.key);
  test(`${place.name}: whoever one is, one begins on a floor`, { skip: town ? false : 'the page is not made' }, () => {
    const body = bodyIn(town), spot = spotIn(body), { eye, look } = town.facts;
    for (let who = 0; who < 8; who++) {
      body.at = [eye[0], eye[1] ?? 3, eye[2]];
      body.ready();
      const [x, y, z] = spot(eye, [look[0], 0, look[2]], who);
      assert.ok(Math.abs(body.floor(x, z, y + 0.1) - y) < 0.06, `${who} begins ${(y - body.floor(x, z, y + 0.1)).toFixed(2)} m over the floor`);
      assert.ok(y > town.facts.water - 0.05 && body.held(x, y, z).deep < 0.05, `${who} begins in the water or a wall`);
    }
  });
}
