// What lies near stays: a phone that grows slower draws fewer of the fine shapes, but small things that all but go from a shape's plain form (stones in a row, a ring round a post, a pot) are never let go beside whoever stands still, and what is not drawn casts no shadow. Asked of the page's own picking, with a pretended graphics card, for every place that is made.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { Drawn } from './page/draw.js';
import { Flora } from './page/flora.js';
import { slighting } from './page/slight.js';
import { opened, unzipped } from './page/town.js';

const out = join(dirname(fileURLToPath(import.meta.url)), 'out'), listed = existsSync(join(out, 'places.json')) ? JSON.parse(readFileSync(join(out, 'places.json'), 'utf8')).places.filter((p) => existsSync(join(out, p.key, '0.json'))) : [], skip = listed.length ? false : 'the page is not made', Near = 14;

async function townOf({ key, parts, later }) {
  const read = (n, stem = '') => Array.from({ length: n ?? 0 }, (_, i) => JSON.parse(readFileSync(join(out, key, `${stem}${i}.json`), 'utf8'))), town = await opened(read(parts));
  if (later) town.more(await unzipped(read(later, 'later-')));
  return town;
}

function phoneIn(town) {
  const d = Object.assign(Object.create(Drawn.prototype), { town, small: true, tight: 1, light: 1, measure: { much: 1, held: true }, peak: null, half: null, pickedAt: null, nearWas: null, gl: { isContextLost: () => false }, can: { nearTo: 26, plainTo: 95, nearMost: 56e3, plainMost: 40e3, allMost: 130e3 } });
  d.mesh = (laid) => ({ laid, from: laid?.from });
  d.drop = () => {};
  d.eases();
  return d;
}

const settles = (d, eye) => {
  for (let i = 0; i < 400 && d.fill(eye, 50, { *putting() {} }); i++);
}, away = (c, eye) => Math.hypot(...[0, 1, 2].map((k) => Math.max(c.lo[k] - eye[k], 0, eye[k] - c.hi[k])));

function slightNear(d, eye) {
  const { town } = d, found = [];
  for (const c of town.cells) {
    if (c.hour || c.moves || !c.parts || away(c, eye) > Near || c.wood) continue;
    const shown = d.shownIn(c), all = d.slightOf(c);
    for (const i of all) found.push([i, shown.includes(c.made?.[0]) || (!!c.made?.[3] && shown.includes(c.made[3]))]);
  }
  return found;
}

for (const place of listed) {
  test(`${place.name}: nothing small near by goes while one stands still, however slow the phone grows`, { skip }, async () => {
    const town = await townOf(place), d = phoneIn(town), spots = town.cells.filter((c) => !c.hour && !c.moves && c.parts && d.slightOf(c).length).slice(0, 12).map((c) => [0, 1, 2].map((k) => (c.lo[k] + c.hi[k]) / 2)).map(([x, , z]) => [x, town.heightAt(x, z) + 1.6, z]);
    let asked = 0;
    for (const eye of spots) {
      Object.assign(d, { tight: 1, measure: { much: 1, held: true }, pickedAt: null });
      settles(d, eye);
      for (const [much, tight] of [[1, 1], [0.5, 1], [0.25, 0.7], [0, 0.4], [1, 1]]) {
        Object.assign(d, { tight, measure: { much, held: true }, pickedAt: null });
        d.picks(eye);
        const at = slightNear(d, eye);
        asked += at.length;
        assert.ok(at.every(([, on]) => on), `at ${eye.map(Math.round)}, ${much} of the whole: ${at.filter(([, on]) => !on).length} of ${at.length} gone at once`);
        settles(d, eye);
        assert.ok(slightNear(d, eye).every(([, on]) => on), `at ${eye.map(Math.round)}, ${much} of the whole, a while later`);
      }
    }
    assert.ok(!spots.length || asked > 0);
  });
}

test('when what is drawn near by changes, the near shadow is laid anew', { skip }, async () => {
  const town = await townOf(listed.find((p) => p.key === 'home-village') ?? listed[0]), d = phoneIn(town), eye = [1320.9, town.heightAt(1320.9, 871.6) + 1.6, 871.6];
  settles(d, eye);
  const whole = d.looksNear(eye);
  assert.equal(d.looksNear(eye), whole);
  Object.assign(d, { tight: 0.4, measure: { much: 0, held: true }, pickedAt: null });
  d.picks(eye);
  assert.notEqual(d.looksNear(eye), whole, 'fewer fine shapes, another shadow');
});

test('a plant that is not drawn casts no shadow, from wherever one stands until the shadow is laid anew', { skip: skip || (listed.some((p) => p.key === 'home-hill') ? false : 'no place with plants is made') }, async () => {
  const town = await townOf(listed.find((p) => p.key === 'home-hill')), { size } = town.facts, can = { flora: 0.5, floraTo: 130, floraAll: 17, floraFew: true, floraDraws: 1e9, floraMost: 6e4 };
  let many = 0;
  for (const [x, z] of [[0.4, 0.4], [0.5, 0.6], [0.6, 0.45]].map((v) => v.map((n) => n * size))) for (const share of [1, 0.5, 0.2]) {
    const middle = [x, town.heightAt(x, z), z].map((v) => Math.round(v / 6) * 6), laid = [], flora = Object.assign(Object.create(Flora.prototype), { plants: town.flora, can, share, sets: { near: { drawn: [] } }, put: (_, picked) => laid.push(...picked.out.flatMap((o) => o.list.filter((v, i) => i % 2 === 0))), call() {} });
    flora.casts('near', null, middle, 34);
    many += laid.length;
    for (const off of [[2.9, 2.9, 2.9], [-2.9, 0, 2.9], [0, -2.9, -2.9]]) {
      const seen = new Set(town.flora.picked(middle.map((v, k) => v + off[k]), null, can, share).out.flatMap((o) => o.list.filter((v, i) => i % 2 === 0)));
      assert.deepEqual(laid.filter((i) => !seen.has(i)), []);
    }
  }
  assert.ok(many > 20, `${many} shadows asked`);
});

test('a row of stones and the ring round a post have a form in between, every stone of it, for a third of the faces or so', { skip }, async () => {
  const town = await townOf(listed.find((p) => p.key === 'home-village') ?? listed[0]), name = (g) => town.facts.lookNames[g.look], rows = [];
  for (const shape of new Set(town.facts.parts.map((p) => town.shapes[p[0]]))) {
    const fine = shape.levels[0].filter((g) => name(g) === 'kit.coral'), faces = (groups) => groups.reduce((n, g) => n + g.tri.length / 3, 0);
    if (faces(fine) < 1500) continue;
    const plain = shape.levels[1].filter((g) => name(g) === 'kit.coral');
    if (faces(plain) > faces(fine) * 0.08) continue;
    const steps = slighting(shape);
    let made;
    do made = steps.next();
    while (!made.done);
    const own = made.value.levels[0].filter((g) => name(g) === 'kit.coral'), wide = (groups) => [0, 1, 2].map((c) => groups.flatMap((g) => Array.from(g.tri, (v) => g.at[v * 3 + c])).reduce(([a, b], v) => [Math.min(a, v), Math.max(b, v)], [1e9, -1e9]));
    wide(own).flat().forEach((v, i) => assert.ok(Math.abs(v - wide(fine).flat()[i]) * shape.step < 1.5));
    rows.push(faces(own) / faces(fine));
  }
  assert.ok(rows.length >= 2 && rows.every((r) => r > 0.15 && r < 0.8), rows.map((r) => r.toFixed(2)).join());
});

test('beside one a shape\'s crude form does not poke out between the stones it stands for, and the post comes with its rings', { skip }, async () => {
  const town = await townOf(listed.find((p) => p.key === 'home-village') ?? listed[0]), whole = (steps) => {
    for (;;) {
      const { done, value } = steps.next();
      if (done) return value;
    }
  };
  let asked = 0;
  for (const c of town.cells.filter((o) => o.parts && !o.hour && town.slightOf(o).length).slice(0, 12)) {
    const gone = new Set(town.slightOf(c)), faces = c.parts.filter((i) => !town.stirs.has(i)).reduce((n, i) => {
      const shape = town.shapes[town.facts.parts[i][0]], plain = town.cut(shape, 1), all = plain.tri.length / 3;
      if (!gone.has(i)) return n + all;
      const slight = whole(slighting(shape)), lost = Array.from({ length: all }, (_, f) => slight.looks.has(plain.look[plain.tri[f * 3]])).filter(Boolean).length;
      asked += lost;
      return n + all - lost + slight.levels[0].reduce((m, g) => m + g.tri.length / 3, 0);
    }, 0);
    assert.equal(whole(town.layingSlight(c)).tri.length / 3, faces);
  }
  assert.ok(asked > 0);
});
