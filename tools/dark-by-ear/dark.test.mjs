// Holds the way in by ear (tools/dark-by-ear): the page hears by the game's own sums, what stops does stop, the dead end is silent, each asking has the answer the rock gives, and the page is small enough to publish. What needs the made page (make.mjs) or .NET is left out, and said so, where there is none.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { hasNet } from '../walk-code/make.mjs';
import { kept, turned } from './rules.mjs';
import { CaveEcho$ } from './page/cave.js';
import { Walk } from './page/walk.js';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), read = (f) => JSON.parse(readFileSync(f, 'utf8')), made = existsSync(join(out, 'told.json')) ? {} : { skip: 'the page is not made (make.mjs)' };
const walk = made.skip ? null : new Walk(read(join(here, 'way.json')), read(join(here, 'score.json')), read(join(out, 'told.json')));
const Least = 0.004, place = (name) => walk.told.places.find((p) => p.name === name), from = (name, t) => walk.comes(name, t);

test("the page's hearing is the game's", hasNet() ? {} : { skip: 'no .NET' }, () => assert.equal(readFileSync(kept, 'utf8'), turned()));

test('a round hall answers in the browser as in the game', () => {
  const heard = CaveEcho$.Heard_CaveHollow_CaveWall_Singles_Singles_Singles_Single_Single_Int32;
  const h = heard((x, y, z) => Math.fround(100 - Math.hypot(x, y, z)), () => 5, [0, 0, 0], [0, 0, 0], [0, 0, 1], 2, 420, 600);
  assert.ok(Math.abs(h.Answer(0.35)[0] - 200 / 343) < 0.03, String(h.Answer(0.35)));
});

test('the sea stops at the dive, the stream before the crack is through', made, () => {
  assert.ok(from('sea', 20));
  assert.equal(from('sea', walk.leg('by the stream').begins), null);
  const by = from('stream high', walk.leg('where the stream leaves').begins), far = from('stream leaves', walk.leg('the second asking').begins);
  assert.ok(by.db - far.db > 15, `${by.db} and ${far.db}`);
});

test('in the dead end there is nothing for five seconds', made, () => {
  const l = walk.leg('the dead end'), a = l.begins + 0.5, heard = [...walk.body(), ...walk.strokes()].filter((s) => s.t > a && s.t < a + 5 && (!s.from || s.loud * 10 ** ((from(s.from, s.t)?.db ?? -99) / 20) > Least));
  assert.deepEqual(heard.map((s) => [s.clip, s.from, s.loud * 10 ** ((from(s.from, s.t)?.db ?? 0) / 20)]), []);
  assert.ok(place('dead end').dies[1] < 0.25);
});

test('narrow, to the left, and as a church tower: the rock says so', made, () => {
  assert.ok(place('crawl').nearest < 0.4 && place('crawl').dies[1] < 0.1);
  const t = walk.leg('the second asking').begins + 1, sides = [1, 3, 8, 10].map((s) => walk.airAt(t + s).from[0]);
  assert.ok(sides[0] > 0.5 && sides[1] > 0 && sides[2] < 0 && sides[3] < -0.5, sides.join(' '));
  assert.ok(walk.leg('the second asking').ends - t >= 11, 'one whole breath of the air while one is asked');
  const fall = walk.strokes().filter((s) => /^stone/.test(s.from ?? '')), kicked = walk.leg('the third asking').begins + 1.2;
  assert.ok(Math.abs(fall[2].t - kicked - 2.78) < 0.05 && fall[2].clip === 'plop');
  assert.deepEqual(walk.asks().map((a) => a[a.is]), ['narrow', 'to the left', 'as a church tower']);
});

test("the friend's voice comes from another side than the friend", made, () => {
  const t = walk.leg('the dead end').begins + 6.2, ear = walk.earAt(t), at = walk.way.sources.friend, off = Math.hypot(...at.map((v, i) => v - ear[i])), truly = walk.aside(at.map((v, i) => (v - ear[i]) / off), t), heard = from('friend', t), come = walk.aside(heard.from, t);
  assert.ok(heard.corners >= 2, `${heard.corners} corners`);
  assert.ok(truly[0] - come[0] > 0.4, `${truly[0]} and ${come[0]}`);
});

test('a step on the ledge comes back after a second and a half, and then again', made, () => {
  const p = place('ledge'), mid = (from, to) => {
    let sum = 0;
    for (let k = Math.round(from * 100); k < to * 100; k++) for (const s of ['left', 'right']) sum += 10 ** ((parseInt(p[s][1].slice(k * 2, k * 2 + 2), 16) / 2 - 105) / 10);
    return sum / (to - from);
  };
  assert.ok(mid(1.54, 1.62) > 8 * mid(1.3, 1.5));
  assert.ok(mid(3.1, 3.18) > 3 * mid(2.7, 3));
});

test('every sound the score asks for is there, within the walk', { skip: made.skip ?? (existsSync(join(out, 'clips.json')) ? false : 'no clips') }, () => {
  const { clips } = read(join(out, 'clips.json'));
  for (const s of [...walk.body(), ...walk.strokes()]) assert.ok(clips[s.clip] && s.t >= 0 && s.t <= walk.long && (!s.from || walk.way.sources[s.from]), JSON.stringify(s));
  for (const l of walk.score.loops) assert.ok(clips[l.clip].loop && walk.way.sources[l.at]);
  for (const f of readdirSync(out)) assert.ok(statSync(join(out, f)).size < 940000, f);
});
