// Errands with no page and no server: the clock alone says where somebody is, whoever looks and however seldom; a plan that cannot be done is known before he sets out; a step that fails has another way; what he found is what the world held, and a thing is in one place at a time; called back, late and by halves; the ways are walked by the page's own body over the village as it is drawn. Run: node --test tools/web-game/minds/errands.test.mjs
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import test from 'node:test';
import { Distant, errandOf, isGoal, planFor, taleIn, Ways, whereIs, wrongWith } from './errand.js';
import { fetchedOf, piecesOf, Tide } from './lies.js';
import { Outings } from './outings.js';

const data = JSON.parse(readFileSync(new URL('errands.json', import.meta.url), 'utf8')), ways = new Ways(data), o = new Outings(data), Noon = Math.floor(Date.UTC(2027, 0, 2, 12) / Tide) * Tide + 60e3, by = 'a'.repeat(20), seat = ways.at.get('seat');
const so = (more = {}) => ({ isHere: () => true, isThere: () => true, wants: () => 'cord', cameIn: () => null, lit: 0, ...more }), goal = (does, thing, to) => ({ does, thing, to });
const worldWith = (fits) => {
  for (let i = 0; i < 400; i++) {
    const w = { code: `W${i}`, fetched: [] };
    if (fits(piecesOf(w, Noon, data))) return w;
  }
  throw new Error('no such world');
}, wood = (all) => all.filter((p) => p.thing === 'driftwood'), sends = (w, g, more = {}, now = Noon) => o.begins(w, { who: 'rar', by, goal: g, start: seat, ...more }, now);
function plays(w, is = so(), every = 250, from = Noon, most = 900e3) {
  const says = [];
  for (let t = from; w.errand && t < from + most; t += every) says.push(...o.looks(w, is, t));
  return { says, tale: w.tales?.[by] };
}

test('each of the three errands, by rules, is a sound plan and comes home in minutes', () => {
  for (const g of [...data.spots.filter((s) => s.go).map((s) => goal('see', s.key)), ...Distant.map((k) => goal('see', k)), goal('fetch', 'driftwood'), goal('fetch', 'coconut'), ...['loth', 'kas', 'zer', 'niloth'].map((k) => goal('ask', k)), goal('watch', 'raft'), goal('carry', 'driftwood', 'loth')]) {
    assert.ok(isGoal(g, ways), JSON.stringify(g));
    for (const halves of [false, true]) assert.equal(wrongWith(planFor({ ...g, halves }, ways), ways), '', JSON.stringify([g, halves]));
    const w = worldWith((all) => wood(all).length > 1);
    sends(w, g);
    const { tale } = plays(w);
    assert.ok(tale && tale.ended - Noon <= data.most * 1000 + 1000, `${JSON.stringify(g)} ${tale?.ended - Noon}`);
    assert.ok(tale.ended - Noon > 15e3, 'he is really away');
  }
  for (const g of [goal('see', 'moon'), goal('fetch', 'moon'), goal('ask', 'widow'), goal('burn', 'raft'), {}]) assert.equal(isGoal(g, ways), false);
});

test('a plan that cannot be done is told apart, and why', () => {
  const back = [{ tool: 'back' }, { tool: 'tell' }], of = (...all) => wrongWith([...all.map(([tool, thing]) => ({ tool, with: thing })), ...back], ways);
  assert.equal(of(['fly', 'caps']), 'no such tool');
  assert.equal(of(['fetch', 'driftwood']), 'no such thing there');
  assert.equal(of(['go', 'far'], ['fetch', 'gold']), 'no such thing there');
  assert.equal(of(['go', 'caps']), 'no such spot');
  assert.equal(of(['go', 'told'], ['fetch', 'driftwood']), 'nobody asked yet');
  assert.equal(of(['go', 'loth'], ['carry', 'loth']), 'nothing in his hands');
  assert.equal(of(['ask', 'loth']), 'not beside them');
  assert.equal(of(['go', 'far'], ['look', 'caps']), 'not to be seen from there');
  assert.equal(of(['go', 'far'], ['watch', 'raft']), 'not to be watched from there');
  assert.equal(of(['go', 'kas'], ['ask', 'kas'], ['go', 'told'], ['fetch', 'driftwood']), '');
  assert.equal(of(['go', 'palms'], ['fetch', 'coconut'], ['go', 'loth'], ['carry', 'loth']), '');
  assert.match(wrongWith([{ tool: 'go', with: 'far' }, { tool: 'look', with: 'far' }], ways), /back and then tell/);
  assert.match(of(...Array(9).fill(['go', 'far'])), /two to six/);
  assert.equal(wrongWith([{ tool: 'go', with: 'far' }, { tool: 'look', with: 'far' }, ...back], ways, { since: 420 }), 'longer than eight minutes');
  assert.equal(wrongWith('x', ways), 'no two to six steps');
});

test('the clock alone: looked at every quarter second, once a minute, or after an hour, it is the same errand', () => {
  for (const g of [goal('see', 'far'), goal('fetch', 'driftwood'), goal('ask', 'loth')]) {
    const all = [250, 61e3, 3600e3].map((every) => {
      const w = worldWith((p) => wood(p).length === 0 || wood(p).length === 3);
      sends(w, g);
      return plays(w, so(), every, Noon, 4 * 3600e3).tale;
    });
    assert.deepEqual(all[1], all[0]);
    assert.deepEqual(all[2], all[0]);
  }
});

test('he is where the clock puts him, never further than his pace from a moment ago, and a stored errand goes on', () => {
  let w = worldWith((p) => wood(p).length === 2), was = null;
  sends(w, goal('fetch', 'driftwood'));
  for (let t = Noon; w.errand; t += 250) {
    o.looks(w, so(), t);
    if (!w.errand) break;
    const is = whereIs(w.errand, t, ways);
    if (was) assert.ok(Math.hypot(is.at[0] - was[0], is.at[1] - was[1]) <= data.pace * 0.25 * 1.5 + 0.05, `${was} ${is.at}`);
    was = is.at;
    const kept = JSON.parse(JSON.stringify(w));
    assert.deepEqual({ ...errandOf(kept.errand) }, kept.errand);
    assert.deepEqual(fetchedOf(kept.fetched), kept.fetched);
    w = kept;
  }
  assert.ok(Math.hypot(was[0] - seat[0], was[1] - seat[1]) < 1);
  assert.equal(w.tales[by].has[0], 'driftwood');
  assert.equal(taleIn(w.tales[by]).goal.thing, 'driftwood');
});

test('two pieces are tied up, his knot opens, and the other lies where it fell', () => {
  const spots = (all) => wood(all).map((p) => p.spot), w = worldWith((all) => spots(all).filter((s) => s === planFor(goal('fetch', 'driftwood'), ways)[0].with).length > 1), before = piecesOf(w, Noon, data).length;
  sends(w, goal('fetch', 'driftwood'));
  const { tale } = plays(w), left = piecesOf(w, tale.ended, data);
  assert.deepEqual(tale.has, ['driftwood', 1]);
  assert.ok(tale.found.some(([what]) => what === 'lost'));
  assert.equal(left.length, before - 1);
  assert.ok(o.isTold(w, by, tale.n, true, tale.ended + 1));
  assert.equal(piecesOf(w, tale.ended + 2, data).length, before - 1, 'given is gone from the ground');
});

test('no driftwood anywhere: he asks Kas, and comes back with a coconut; with Kas away he looks himself', () => {
  for (const isHere of [() => true, (k) => k !== 'kas']) {
    const w = worldWith((p) => !wood(p).length);
    sends(w, goal('fetch', 'driftwood'));
    const { tale, says } = plays(w, so({ isHere }));
    assert.deepEqual(tale.has, ['coconut', 1], JSON.stringify(tale));
    assert.ok(tale.failed.some(([, , why]) => why === 'none') && says.includes('failed'));
    assert.equal(tale.failed.some(([tool, who, why]) => tool === 'ask' && who === 'kas' && why === 'nothing'), isHere('kas'));
  }
});

test('none where he looks first, some elsewhere: Kas has seen it', () => {
  const first = planFor(goal('fetch', 'driftwood'), ways)[0].with, w = worldWith((p) => wood(p).length && wood(p).every((x) => x.spot !== first));
  sends(w, goal('fetch', 'driftwood'));
  const { tale } = plays(w);
  assert.equal(tale.has[0], 'driftwood');
  assert.ok(tale.found.some(([what, thing]) => what === 'knows' && thing === 'driftwood'));
});

test('called back half way he turns where he is, and keeps what he holds; only whoever sent him can', () => {
  const w = worldWith((p) => wood(p).length > 0);
  sends(w, goal('see', 'far'));
  for (let t = Noon; t < Noon + 30e3; t += 250) o.looks(w, so(), t);
  const at = whereIs(w.errand, Noon + 30e3, ways).at;
  assert.equal(o.back(w, 'b'.repeat(20), Noon + 30e3), false);
  assert.equal(o.back(w, by, Noon + 30e3), true);
  assert.equal(o.back(w, by, Noon + 30e3), false, 'once');
  o.looks(w, so(), Noon + 30250);
  assert.ok(Math.hypot(...whereIs(w.errand, Noon + 30250, ways).at.map((v, i) => v - at[i])) < 1);
  const { tale } = plays(w, so(), 250, Noon + 30e3);
  assert.equal(tale.why, 'called');
  assert.ok(tale.ended < Noon + 70e3 && !tale.found.some(([what]) => what === 'saw'));
});

test('one errand at a time, a tale for whoever sent him alone, and what he holds is put down when nobody takes it', () => {
  const w = worldWith((p) => wood(p).length > 0);
  assert.ok(sends(w, goal('fetch', 'driftwood')));
  assert.equal(o.begins(w, { who: 'rar', by: 'b'.repeat(20), goal: goal('see', 'far'), start: seat }, Noon + 1000), null);
  const { tale } = plays(w, so({ isThere: () => false }));
  assert.equal(tale.laid, true);
  assert.ok(piecesOf(w, tale.ended, data).some((p) => p.spot === 'seat'));
  assert.deepEqual(Object.keys(w.tales), [by]);
  assert.equal(o.isTold(w, 'b'.repeat(20), tale.n, true, tale.ended), false);
  o.looks(w, so(), tale.ended + 25 * 3600e3);
  assert.deepEqual(w.tales, {});
});

test('by halves he goes a little way and tries once; somebody who is away is asked after at Zer; a raft comes in or not', () => {
  const run = (g, is, more) => {
    const w = worldWith((p) => !wood(p).length);
    sends(w, g, more);
    return plays(w, is).tale;
  };
  assert.ok(run(goal('fetch', 'driftwood'), so(), { halves: true }).found.every(([what]) => what !== 'took'));
  const away = run(goal('ask', 'kas'), so({ isHere: (k) => k !== 'kas' }));
  assert.ok(away.found.some(([what, who, , from]) => what === 'heard' && who === 'kas' && from === 'zer'));
  assert.ok(run(goal('watch', 'raft'), so({ cameIn: (a, b) => (Noon + 50e3 > a && Noon + 50e3 <= b ? Noon + 50e3 : null) })).found.some(([what]) => what === 'came'));
  assert.ok(run(goal('watch', 'raft'), so()).failed.some(([, , why]) => why === 'nobody'));
});

test('what lies there is no chance: the same for everybody, other tides bring other things, and sometimes none', () => {
  const many = Array.from({ length: 200 }, (_, i) => wood(piecesOf({ code: 'K7QM4X' }, Noon + i * Tide, data)).length);
  assert.deepEqual(new Set(many), new Set([0, 1, 2, 3]));
  assert.deepEqual(piecesOf({ code: 'K7QM4X' }, Noon, data), piecesOf({ code: 'K7QM4X' }, Noon + 1000, data));
  for (const { spot } of Array.from({ length: 50 }, (_, i) => piecesOf({ code: `A${i}` }, Noon, data)).flat()) assert.ok(ways.spots.has(spot));
});

test('what a hand in the file would put there is left out', () => {
  const w = worldWith(() => true), e = JSON.parse(JSON.stringify(sends(w, goal('see', 'far'))));
  for (const bad of [null, {}, { ...e, goal: { does: 'burn', thing: 'raft' } }, { ...e, steps: [{}] }, { ...e, by: '<x>' }, { ...e, start: ['a', 1] }, { ...e, is: 'gone' }]) assert.equal(errandOf(bad), null);
  assert.deepEqual(fetchedOf([{ id: 'x' }, null, 7]), []);
  assert.equal(taleIn({ goal: { does: 'see', thing: 'far away' } }), null);
});

const out = new URL('../../walk-sail/out/', import.meta.url), made = existsSync(new URL('home-village/0.json', out));
test('every leg is walked by the page\'s own body beside the clock, over the village as it is drawn', { skip: made ? false : 'make the page first: node tools/web-game/pipeline/made.mjs' }, async () => {
  const [{ Body, Solid }, { opened }] = await Promise.all(['body.js', 'town.js'].map((f) => import(new URL(f, out).href))), { parts } = JSON.parse(readFileSync(new URL('places.json', out), 'utf8')).places.find((p) => p.key === 'home-village');
  const town = await opened(Array.from({ length: parts }, (_, i) => JSON.parse(readFileSync(new URL(`home-village/${i}.json`, out), 'utf8')))), solid = new Solid(town), body = new Body(solid, town.facts.water), firm = (x, z) => {
    for (const c of solid.near(x, z, 2)) if (!c.solid) solid.put(c, town.trodden(c));
  }, Dt = 1 / 30;
  for (const [a, b] of data.ways.flatMap(([p, q]) => [[p, q], [q, p]])) {
    const [from, to] = [ways.at.get(a), ways.at.get(b)], long = Math.hypot(to[0] - from[0], to[1] - from[1]), on = (m) => from.map((v, i) => v + ((to[i] - v) * Math.min(m, long)) / long);
    firm(...from);
    body.set(from[0], undefined, from[1]);
    for (let t = 0; t < long / data.pace; t += Dt) {
      const goes = on((t + 0.3) * data.pace), by_ = [goes[0] - body.at[0], goes[1] - body.at[2]], far = Math.hypot(...by_) || 1, k = Math.min(far, data.pace * 1.5 * Dt) / far, is = on(t * data.pace);
      firm(body.at[0], body.at[2]);
      body.step(Dt, by_[0] * k, by_[1] * k, false);
      assert.ok(Math.hypot(is[0] - body.at[0], is[1] - body.at[2]) < 0.6 && body.at[1] > 0.5 && !body.swims, `${a} to ${b}: at ${body.at.map((v) => v.toFixed(2))}, the clock says ${is.map((v) => v.toFixed(2))}`);
    }
  }
  for (const { spot, at } of [...Object.values(data.tide).flatMap((t) => t.lies.map(([spot, ...at]) => ({ spot, at })))]) {
    firm(...at);
    const y = body.floor(at[0], at[1], 3.4);
    assert.ok(y > 0.3 && y < 2.2 && Math.hypot(at[0] - ways.at.get(spot)[0], at[1] - ways.at.get(spot)[1]) < 4, `${spot} ${at}: ${y}`);
  }
});
