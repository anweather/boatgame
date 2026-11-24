// The hazard prototype's tests: one shared draw, odds that rise with their signs, about six chance moments an hour with one waiting at a time, a holed boat lost only when the crew does not repair it, the whirlpool's drift at 50, 150 and 300 m, and crews that read the signs coming through better.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync, existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { newGame } from '../loop/rules.js';
import { draw, lightningOdds, biteOdds, freakOdds, whirl, simulate, summary, crossing, run, legsFor, whirlpools, flood, latestRepair, Leak } from './hazards.js';

const file = join(dirname(fileURLToPath(import.meta.url)), '..', 'loop', 'out', 'loop.json');
const noWorld = !existsSync(file) && 'needs tools/loop/out/loop.json (dotnet run --project core/Islands -c Release -- loop)';
let cached = null;
const world = () => (cached ??= newGame(JSON.parse(readFileSync(file, 'utf8')), 1));
let sims = null;
const sim = () => (sims ??= simulate(world(), { hours: 120, seed: 3 }));

test('the draw is the same for the same seed, place and clock, and differs with them', () => {
  assert.equal(draw(1, 'lightning', 500, 900, 1234), draw(1, 'lightning', 500, 900, 1234));
  assert.equal(draw(1, 'lightning', 500, 900, 1234), draw(1, 'lightning', 510, 905, 1234));
  assert.notEqual(draw(1, 'lightning', 500, 900, 1234), draw(2, 'lightning', 500, 900, 1234));
  assert.notEqual(draw(1, 'lightning', 500, 900, 1234), draw(1, 'lightning', 500, 900, 1235));
  assert.notEqual(draw(1, 'lightning', 500, 900, 1234), draw(1, 'bite', 500, 900, 1234));
});

test('the odds rise with what makes them likelier', () => {
  assert.ok(lightningOdds('ship', 1) > lightningOdds('canoe', 1) && lightningOdds('canoe', 1) > lightningOdds('raft', 1));
  assert.ok(lightningOdds('ship', 1) > lightningOdds('ship', 0.6));
  assert.ok(Math.abs(lightningOdds('ship', 1) - 1 / 6 * Math.SQRT2) < 1e-9);
  assert.ok(biteOdds('birds') > biteOdds('fish'));
  assert.ok(freakOdds(1) > freakOdds(0));
});

test('a raft drifting past a whirlpool: drawn in at 50 m, carried round at 150 m, clear at 300 m, the same every run', () => {
  assert.equal(whirl(50).fate, 'drawn in');
  assert.equal(whirl(150).fate, 'carried round');
  assert.equal(whirl(300).fate, 'clear');
  assert.deepEqual(whirl(150), whirl(150));
});

test('the same crossing plays the same', { skip: noWorld }, () => {
  const s = world();
  const [a, b] = legsFor(s, 'canoe')[40];
  const c1 = crossing(s, 'canoe', a, b, 5000), c2 = crossing(s, 'canoe', a, b, 5000);
  c1.pools = c2.pools = whirlpools(s);
  assert.deepEqual(run(c1, 'badly'), run(c2, 'badly'));
});

test('about six chance moments an hour, at most one waiting, each seen for 5 s or more', { skip: noWorld }, () => {
  const sum = summary(sim());
  const rates = [];
  for (const boat of Object.keys(sum)) for (const ck of ['well', 'badly', 'not']) rates.push(sum[boat][ck].momentsAnHour);
  const mean = rates.reduce((a, b) => a + b, 0) / rates.length;
  assert.ok(mean > 4 && mean < 8, `mean ${mean.toFixed(1)} an hour: ${rates.map(r => r.toFixed(1)).join(', ')}`);
  for (const r of Object.values(sim())) for (const list of Object.values(r.runs)) for (const x of list) {
    const moments = x.results.filter(e => e.chance).sort((p, q) => p.open - q.open);
    for (let i = 0; i < moments.length; i++) {
      assert.ok(moments[i].t - moments[i].open >= 5, `${moments[i].kind} seen ${moments[i].t - moments[i].open} s`);
      if (i) assert.ok(moments[i].open >= moments[i - 1].t, 'two waiting at once');
    }
  }
});

test('chance ends a voyage only when a holed boat goes unrepaired, and never comes unseen or out of its weather', { skip: noWorld }, () => {
  for (const r of Object.values(sim())) for (const [ck, list] of Object.entries(r.runs)) for (const x of list) for (const e of x.results.filter(q => q.chance)) {
    if (e.loss.ended) assert.ok(e.loss.sunk && ck === 'not' && e.loss.flood.repairedAt === null, `${e.kind} ended a voyage for ${ck}`);
    if (e.kind === 'lightning' || e.kind === 'freak') assert.ok(e.inStorm, `${e.kind} outside a storm`);
  }
});

test('a crew that repairs the hole promptly always saves her, one to four aboard, in a storm', () => {
  for (const boat of ['raft', 'canoe', 'ship']) for (let n = 1; n <= 4; n++) {
    for (const ck of ['well', 'badly']) assert.equal(flood(boat, n, ck).fate, 'saved', `${boat} ${n} ${ck}`);
    assert.ok(latestRepair(boat, n) > Leak.wellSees + 60, `${boat} ${n}: ${latestRepair(boat, n)} s`);
  }
  for (const boat of ['raft', 'canoe', 'ship']) assert.equal(flood(boat, 1, 'not').fate, 'sunk', boat);
  assert.ok(flood('ship', 4, 'not').at > flood('ship', 1, 'not').at);
  assert.ok(Leak.ship.founders / Leak.ship.inflow >= 600);
});

test('a sinking leaves the strongbox in the wreck and the crew washed up', { skip: noWorld }, () => {
  const lost = Object.values(sim()).flatMap(r => r.runs.not.flatMap(x => x.results)).filter(e => e.loss.sunk);
  assert.ok(lost.length > 0);
  for (const e of lost) assert.ok(e.loss.wreck.purses === 0.5 && e.loss.wreck.inWreck.includes('hold') && e.sev === 4);
});

test('a frayed line eased never parts; only a crew that never eases it loses one', { skip: noWorld }, () => {
  for (const r of Object.values(sim())) {
    for (const ck of ['well', 'badly']) assert.equal(r.runs[ck].flatMap(x => x.results).filter(e => e.kind === 'chafe' && e.happened).length, 0, ck);
    assert.ok(r.runs.not.flatMap(x => x.results).some(e => e.kind === 'chafe' && e.happened));
  }
});

test('a crew that reads the signs well is harmed less, and loses less time, than one that does not', { skip: noWorld }, () => {
  const sum = summary(sim());
  for (const boat of Object.keys(sum)) {
    const harm = ck => Object.entries(sum[boat][ck].by).filter(([k]) => k !== 'bite').reduce((a, [, k]) => a + k.harmed, 0);
    assert.ok(harm('well') * 2 < harm('not'), `${boat}: ${harm('well')} against ${harm('not')}`);
    assert.ok(sum[boat].well.lostAnHour < sum[boat].not.lostAnHour);
  }
});
