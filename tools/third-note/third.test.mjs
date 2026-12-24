// The third note on its page (brief 351): the rules are the game's own; a player who hums by the beat alone fills the child's note, makes the net light and is answered before the shut door, by a note or by staying; only the nearest answers; an idle visitor changes nothing; the lamps' hour has room for one; everybody floats in open water. Run: node --test tools/third-note/third.test.mjs
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import test from 'node:test';
import { hasNet } from '../walk-code/make.mjs';
import { Alone, Begins, Families, Net, Reef, Rule, Stations, Third } from './page/third.js';
import { kept, turned } from './rules.mjs';

const Dt = 1 / 60, look = (ratio) => (Rule.LookFor(ratio) * Math.PI) / 180, beside = (at, off = [1.3, 0, 1]) => at.map((v, i) => v + off[i]);

function plays(third, seconds, how) {
  for (let t = 0; t < seconds; t += Dt) third.step(Dt, { pace: 0, ...how(t, third) });
  return third;
}

test('the page runs on the game\'s rules', { skip: !hasNet() }, () => assert.equal(readFileSync(kept, 'utf8'), turned()));

test('a child takes the first note one finds, and then goes ahead to the net', () => {
  const third = plays(new Third(), 12, (t) => ({ eye: Begins.eye, pitch: look(1.5 + 6 / 82.5 * Math.max(0, 1 - t / 3)), hand: t > 0.5 && t < 7 }));
  assert.ok(third.told.includes('child'));
  assert.equal(third.child.station, 1);
  assert.ok(Math.hypot(...third.child.at.map((v, i) => v - Stations[1][i])) < 0.3);
});

test('a hum from the first glance beats already, before anybody has explained', () => {
  const third = plays(new Third(), 1.2, () => ({ eye: Begins.eye, pitch: Begins.pitch, hand: true }));
  assert.ok(third.child.left.gives > 0.5 && third.child.left.beat > 0.5 && third.child.left.beat < 9, `${third.child.left.beat}`);
});

test('whoever does nothing is asked again and again and nothing goes wrong', () => {
  const third = plays(new Third(), 90, () => ({ eye: Begins.eye }));
  assert.deepEqual(third.told, []);
  assert.ok(third.net.net < Rule.NetDeep * 0.5);
  assert.ok(third.all.every((h) => Number.isFinite(h.lit) && h.notes.every(Number.isFinite)));
});

test('the net comes up for whoever comes in at the pull, not for a steady hum', () => {
  const at = (n) => n.clock > Rule.PullAt && n.clock < 2, eye = beside(Net), third = plays(new Third(), 30, (_, t) => ({ eye, pitch: look(2.5), hand: at(t.net) })), steady = plays(new Third(), 30, (t) => ({ eye, pitch: look(2.5), hand: t % 16 < 11 })), off = plays(new Third(), 30, (_, t) => ({ eye, pitch: look(2.5), hand: t.net.clock > 2.2 && t.net.clock < 3 }));
  assert.ok(third.told.includes('net'));
  assert.ok(!steady.told.includes('net') && !off.told.includes('net'));
});

test('before the shut door a note answers, and so does staying', () => {
  const eye = beside(Alone), filled = plays(new Third(), 10, (t) => ({ eye, pitch: look(2.5), hand: t > 1 })), stayed = plays(new Third(), 16, () => ({ eye })), past = plays(new Third(), 16, () => ({ eye, pace: 1.2 }));
  assert.equal(filled.alone.state, 'filled');
  assert.equal(stayed.alone.state, 'kept');
  assert.equal(past.alone.state, 'asks');
  const both = plays(stayed, 8, () => ({ eye, pitch: look(2.5), hand: true }));
  assert.equal(both.alone.state, 'filled');
});

test('only whoever is nearest is answered', () => {
  const third = plays(new Third(), 9, (t) => ({ eye: Begins.eye, pitch: look(2.5), hand: t < 8 }));
  assert.equal(third.alone.state, 'asks');
  assert.equal(new Set(Object.values(Families)).size, 3);
});

test('one breath ends, and a closed hand hums no more until it opens', () => {
  const third = plays(new Third(), 20, () => ({ eye: [0, 0, 40], hand: true }));
  assert.ok(third.own.loud < 0.02 && third.own.breath > 0.9);
  plays(third, 0.5, () => ({ eye: [0, 0, 40], hand: false }));
  plays(third, 0.5, () => ({ eye: [0, 0, 40], hand: true }));
  assert.ok(third.own.loud > 0.8);
});

test('at the hour of the lamps the empty place can be filled by one of us', () => {
  const third = plays(new Third(), 6, (t) => ({ eye: [-14, -22, 12], pitch: look(2.5), hand: true, town: Reef.GapFrom + 0.5 + t }));
  assert.ok(third.told.includes('town') && third.takes > 0.9);
});

test('by the hand\'s own height one hums as high as by looking', () => {
  const third = new Third({ byHand: true });
  third.own.raised = Rule.Raised(1.5);
  plays(third, 4, () => ({ eye: Begins.eye, hand: true }));
  assert.ok(third.told.includes('child'));
});

const made = existsSync(new URL('../deep-page/out/deep.json', import.meta.url));
test('all of them float in open water, and the ways between them are free', { skip: !made }, async () => {
  const { gunzipSync } = await import('node:zlib'), { Deep } = await import('../deep-page/page/deep.js'), out = new URL('../deep-page/out/', import.meta.url), { parts } = JSON.parse(readFileSync(new URL('deep.json', out)));
  const { solid } = new Deep(new Uint8Array(gunzipSync(Buffer.concat(Array.from({ length: parts }, (_, i) => Buffer.from(JSON.parse(readFileSync(new URL(`deep/${i}.json`, out))), 'base64'))))));
  const least = (a, b) => Math.min(...Array.from({ length: 40 }, (_, i) => solid.off(a.map((v, k) => v + ((b[k] - v) * i) / 39))));
  const open = { begins: solid.off(Begins.eye), one: least(Stations[0], Stations[1]), two: least(Stations[1], Stations[2]), three: least(Stations[2], Stations[3]), net: solid.off(Net), under: least(Net, [Net[0] + 0.3, Net[1] - 4.2, Net[2] + 0.5]), alone: solid.off(Alone), bottom: solid.off([Alone[0], Alone[1] - 0.7, Alone[2]]) };
  console.log(Object.entries(open).map(([k, v]) => `${k} ${v.toFixed(2)}`).join(', '));
  assert.ok(Object.entries(open).every(([k, v]) => v > (k === 'alone' || k === 'bottom' ? 0.2 : 0.45)), JSON.stringify(open));
});
