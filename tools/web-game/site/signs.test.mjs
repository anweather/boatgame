// What is held about signs and words on the screen with no browser: where a pointing finger's mark lands, where a resting thumb points at nothing, how many things stand at once and which wait, that words are said for the hand one plays with, and that every sign the game may ask for is drawn and is told to whoever tries signs on strangers.
import assert from 'node:assert/strict';
import { readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';

Object.assign(globalThis, { innerWidth: 390, innerHeight: 844, location: { hash: '', search: '' } });
const tools = fileURLToPath(new URL('../../', import.meta.url)), out = join(tools, 'walk-sail/out'), { Cries, heardAs, holdsFor, saysOf, spotOn } = await import(join(out, 'looks.js')), { hand, kept, thumbs, walkingSide } = await import(join(out, 'screen.js')), { chosen, Most } = await import('./page/desk.js'), { Marks } = await import(join(out, 'ring.js'));
const eye = [0, 2, 0], way = (x, y, z) => [x, y, z].map((v) => v / Math.hypot(x, y, z)), near = (a, b, by = 0.05) => a.forEach((v, k) => assert.ok(Math.abs(v - b[k]) < by, `${a} is not ${b}`));

test('a finger on the sea marks the sea, on a hill the hill, on a wall the wall', () => {
  near(spotOn(eye, way(0, -0.1, 1), {}), [0, 0, 20]);
  const hill = spotOn(eye, way(0, 0, 1), { ground: (x, z) => (z > 50 ? 8 : -3) });
  assert.ok(hill[2] >= 50 && hill[2] < 54, String(hill));
  const wall = spotOn(eye, way(0, 0, 1), { walled: (a, b) => a[2] < 10 && b[2] >= 10 });
  assert.ok(wall[2] > 8.5 && wall[2] < 11, String(wall));
});

test('above the sea\'s edge it is the place that lies that way, else far off', () => {
  near(spotOn(eye, way(0.05, 0.02, 1), { places: [{ far: 640, way: 0 }] }).slice(2), [640 / Math.hypot(0.05, 1)], 1);
  assert.ok(Math.abs(Math.hypot(...spotOn(eye, way(1, 0.4, 0), {}).filter((_, k) => k !== 1)) - 300) < 1);
});

test('a thumb that rests where it walks points at nothing, wherever the phone is held', () => {
  assert.equal(holdsFor(80, 700, 390, 844, true), null);
  assert.equal(holdsFor(80, 330, 844, 390, true), null);
  assert.ok(holdsFor(80, 300, 390, 844, true) < holdsFor(300, 700, 390, 844, false));
});

test('never more than three things, one line of words among them, and only answers while one talks', () => {
  const all = ['#hint', '#house', '#ring', '#meets', '#marks > i', '#people'].map((of) => ({ of, item: of }));
  assert.deepEqual(chosen(all).shown, ['#hint', '#ring', '#meets']);
  assert.equal(chosen(all).shown.length, Most);
  assert.deepEqual(chosen(all, { talks: true }).shown, []);
  assert.deepEqual(chosen([{ of: '#said', item: 'said' }, ...all], { talks: true }).shown, ['said']);
});

test('the left hand walks and steers on the other side, and is told so', () => {
  assert.ok(walkingSide(10) && !walkingSide(380));
  assert.equal(thumbs('Left thumb here, right thumb there'), 'Left thumb here, right thumb there');
  hand.left = true;
  assert.ok(!walkingSide(10) && walkingSide(380));
  assert.equal(thumbs('<b>Left thumb</b> here, <b>right thumb</b> there'), '<b>Right thumb</b> here, <b>left thumb</b> there');
  hand.left = false;
});

test('a sign at the edge stands whole on the screen', () => {
  assert.deepEqual(kept([-900, -900]), [46, 84]);
  assert.deepEqual(kept([9000, 9000]), [344, 784]);
});

test('every sign that is asked for is drawn', () => {
  const page = join(tools, 'walk-sail/page'), asked = new Set(readdirSync(page).filter((f) => f.endsWith('.js')).flatMap((f) => [...readFileSync(join(page, f), 'utf8').matchAll(/(?:mark: |ring\.(?:on|offers)\([^;]*?, )'([a-z]+)'/g)].map((m) => m[1])));
  assert.ok(asked.size > 15);
  for (const k of asked) assert.ok(Marks[k], `no sign is drawn for ${k}`);
  const told = readFileSync(join(tools, 'web-game/site/signs.mjs'), 'utf8');
  for (const k of Object.keys(Marks)) assert.ok(['mouse', 'plus', 'helm', 'sail', 'eye'].includes(k) || new RegExp(`\\b${k}: '`).test(told), `signs.mjs does not say what ${k} means`);
});

test('one finger says look, help or you row, and only of the very thing it points at', () => {
  assert.equal(saysOf({ there: [4, 0, 0, 0], cry: [4, Cries.Help] }), 'help!');
  assert.equal(saysOf({ there: [4, 0, 0, 0], cry: [4, Cries.Row] }), 'you row!');
  assert.equal(saysOf({ there: [5, 0, 0, 0], cry: [4, Cries.Help] }), 'look!');
  assert.equal(saysOf({ there: [4, 0, 0, 0] }), 'look!');
  assert.equal(saysOf({ there: [4, 0, 0, 0], cry: [4, 77] }), 'look!');
});

test('in the common world a call goes as far as it can be of use, and who is asked to row are those on the raft', () => {
  const row = { there: [4, 0, 0, 0], cry: [4, Cries.Row] }, help = { there: [4, 0, 0, 0], cry: [4, Cries.Help] }, look = { there: [4, 0, 0, 0] }, common = true;
  assert.deepEqual([row, help, look].map((s) => heardAs(s, { sails: true, common, far: 2 })), ['you row!', 'help!', 'look!']);
  assert.deepEqual([row, help, look].map((s) => heardAs(s, { sails: false, common, far: 30 })), ['look!', 'help!', 'look!']);
  assert.deepEqual([row, help, look].map((s) => heardAs(s, { sails: false, common, far: 70 })), [null, 'help!', null]);
  assert.deepEqual([row, help, look].map((s) => heardAs(s, { sails: false, common, far: 200 })), [null, null, null]);
  assert.deepEqual([row, help, look].map((s) => heardAs(s, { sails: false, common: false, far: 200 })), ['look!', 'help!', 'look!']);
});
