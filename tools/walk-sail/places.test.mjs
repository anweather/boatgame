// Six on one raft: how many she carries, who of those that got on in the same moment has the last place, and room on her deck for all of them, with somebody at the oar who can be got past.
import assert from 'node:assert/strict';
import { existsSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { pathToFileURL } from 'node:url';
import { hasNet } from '../walk-code/make.mjs';
import { Crew, here, rules } from './make.mjs';

const out = join(here, 'out/crew.js'), skip = existsSync(out) || hasNet() ? false : 'the page is not made: node tools/walk-sail/make.mjs';
const { Places$, Deck$ } = skip ? {} : await import(pathToFileURL(hasNet() ? made() : out));

function made() {
  const file = join(mkdtempSync(join(tmpdir(), 'places-')), 'crew.mjs');
  rules(file, Crew);
  return file;
}

const crew = (rows, oar = false) => {
  const all = Places$.fresh();
  all.Clears();
  for (const [id, turn, x = 0, z = 0, works = false] of rows) all.Has(id, turn, x, z, works);
  all.oarWorked = oar;
  return all;
}, many = (n) => Array.from({ length: n }, (_, i) => [i + 10, i + 1]), far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);

test('six get on, the seventh does not', { skip }, () => {
  assert.equal(Places$.Carries, 6);
  for (let n = 0; n < 6; n++) assert.equal(crew(many(n)).Full, false, `${n} aboard leave room`);
  assert.equal(crew(many(6)).Full, true);
  assert.equal(crew(many(3)).NextTurn(), 4);
});

test('of two who got on in the same moment for the last place one keeps it, and every screen has the same one', { skip }, () => {
  const seven = [...many(5), [70, 6], [30, 6]];
  for (let turned = 0; turned < seven.length; turned++) {
    const all = crew([...seven.slice(turned), ...seven.slice(0, turned)]);
    assert.deepEqual(seven.map(([id, turn]) => all.Keeps(id, turn)), [true, true, true, true, true, false, true]);
  }
  const eight = [...many(5), [70, 6], [30, 6], [50, 6]], all = crew(eight);
  assert.deepEqual(eight.filter(([id, turn]) => !all.Keeps(id, turn)).map(([id]) => id), [70, 50]);
});

test('whoever was silent for a while and is heard again has not lost the place to one who came after', { skip }, () => {
  const all = crew([...many(6), [5, 7]]);
  assert.deepEqual([all.Keeps(10, 1), all.Keeps(5, 7)], [true, false]);
});

test('whoever comes aboard is given a place where nobody is, not in the mast and not before the oar', { skip }, () => {
  const on = [[1, 1, Deck$.SeatX, Deck$.SeatZ, true], [2, 2, Deck$.MateX, Deck$.SeatZ, true]];
  while (on.length < 6) {
    const { x, y } = crew(on, true).Free();
    assert.ok(on.every((o) => far([x, y], o.slice(2)) >= Deck$.Elbow), `${on.length} aboard: ${x} ${y}`);
    assert.ok(far([x, y], [0, Deck$.MastZ]) >= Deck$.MastRound && !Places$.BeforeTheOar({ x, y }));
    on.push([on.length + 1, on.length + 1, x, y]);
  }
});

test('six who all stand in one spot part, and stay on her, off the mast and clear of the oar', { skip }, () => {
  for (const [x, z] of [[0, 1.3], [0.9, -1.7], [0, 0], [-1, 1.8], [0.3, -0.6]]) {
    const on = [[1, 1, Deck$.SeatX, Deck$.SeatZ, true], ...Array.from({ length: 5 }, (_, i) => [i + 2, i + 2, x + i * 0.001, z])];
    for (let t = 0; t < 6; t += 0.05) for (const o of on.slice(1)) {
      const to = crew(on, true).MakesRoom(o[0], { x: o[2], y: o[3] }, false, 0.05);
      assert.ok(far([to.x, to.y], o.slice(2)) < 0.1, 'nobody is thrown across her');
      [o[2], o[3]] = [to.x, to.y];
    }
    on.forEach((a, i) => on.slice(i + 1).forEach((b) => assert.ok(far(a.slice(2), b.slice(2)) > 0.42, `from ${x} ${z}: ${a} and ${b}`)));
    for (const [, , a, b] of on.slice(1)) assert.ok(Math.abs(a) <= Deck$.HalfWide + 1e-6 && Math.abs(b) <= Deck$.HalfLong + 1e-6 && far([a, b], [0, Deck$.MastZ]) > 0.23 && !Places$.BeforeTheOar({ x: a + 1e-4 * Math.sign(a), y: b + 1e-3 }), `${a} ${b}`);
  }
});

test('whoever stands or sits in the way is got past, from the bow to the oar', { skip }, () => {
  for (const yields of [true, false]) {
    const on = [[1, 1, 0.4, 1.7], [2, 2, 0.05, 0.3], [3, 3, 0.75, 0.3], [4, 4, -0.7, 0.3], [5, 5, 0.6, -0.7], [6, 6, -0.6, -0.7]];
    let t = 0;
    for (; t < 8 && !Deck$.NearTheOar({ x: on[0][2], y: on[0][3] - 1.5 }); t += 0.05) {
      const to = crew(on).Passes(1, Deck$.Walked({ x: on[0][2], y: on[0][3] }, { x: 0, y: -1.4 * 0.05 }));
      [on[0][2], on[0][3]] = [to.x, to.y];
      if (yields) for (const o of on.slice(1)) {
        const by = crew(on).MakesRoom(o[0], { x: o[2], y: o[3] }, false, 0.05);
        [o[2], o[3]] = [by.x, by.y];
      }
    }
    assert.ok(t < 8, `${yields ? 'they give way' : 'they do not move'}, and one still stands at ${on[0].slice(2)}`);
  }
});

test('whoever sits where the one at the oar has to be moves over, and moves for nobody else', { skip }, () => {
  const sits = [2, 2, 0.5, -1.2];
  assert.ok(far(Object.values(crew([[1, 1, 0.6, -1.42, true], sits], true).MakesRoom(2, { x: 0.5, y: -1.2 }, true, 1)), [0.6, -1.42]) >= 0.42);
  const { x, y } = crew([[1, 1, 0.6, 0.4], [2, 2, 0.5, 0.5]]).MakesRoom(2, { x: 0.5, y: 0.5 }, true, 1);
  assert.deepEqual([x, y], [0.5, 0.5]);
});
