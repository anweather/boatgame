// The sun board's table held against its kit: the drawings and the rules come out of the print and the write-up, the cloud cards are the print's, and a notch points where it was cut however the board is turned.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { htmlOf, printed } from './make.mjs';
import { Clouds, Signs, crewTable, holderSheet, markOf, markWords, nextHour, notchNow, packed, report, slide, snip, unpacked } from './page/sun-board-sums.js';

const texts = (svg) => [...svg.matchAll(/<text[^>]*>([^<]*)<\/text>/g)].map((m) => m[1]);

test('every drawing and every part of the rules is found', () => {
  const { Print, SunRules } = printed();
  for (const [name, drawing] of Object.entries(Print)) { assert.ok(drawing?.length > 60, name); assert.equal((drawing.match(/<g[ >]/g) ?? []).length, (drawing.match(/<\/g>/g) ?? []).length, name); }
  assert.ok(texts(Print.trueChart).includes('THE LOW ISLAND') && !texts(Print.crewChart).join().includes('LOW'));
  assert.equal(SunRules.crew.length, 4);
  assert.doesNotMatch(SunRules.holder + SunRules.short, /\*\*|###/);
});
test('the cloud cards say what the print says, in its order', () => {
  const said = texts(printed().Print.clouds).filter((t) => t !== 'no shadow').join(' ').replace(/\s+/g, ' ');
  assert.equal(said, Clouds.map((c) => c.join(' ')).join(' '));
});
test('a notch keeps its angle to the day\'s line, so it stands where the island lies when the bow has turned', () => {
  const state = crewTable();
  state.turns.pointer = 15.5 * 6;
  snip(state, 'rock');
  assert.equal(notchNow(state, 0), 15.5);
  state.turns.board -= 20 * 6;
  assert.equal(notchNow(state, 0), 55.5);
  assert.equal(markWords(markOf(-27)), '55½');
  assert.equal(Object.keys(Signs).length, 4);
});
test('the hour uncovers two cards more, looking out one more, and never past the last', () => {
  const state = crewTable();
  nextHour(state);
  assert.deepEqual([state.hour, state.seen], [9, 4]);
  slide(state);
  nextHour(state);
  assert.deepEqual([state.hour, state.seen], [10, 5]);
  for (let i = 0; i < 20; i++) { nextHour(state); slide(state); }
  assert.deepEqual([state.hour, state.seen], [18, Clouds.length]);
});
test('both tables go into text and come back, and can be sent', () => {
  for (const [role, state] of [['crew', crewTable()], ['holder', holderSheet()]]) {
    const game = { role, state, moves: [], notes: {}, past: [], began: 0 };
    assert.deepEqual(unpacked(packed(game)), game);
    assert.match(report(game), /THE SUN BOARD/);
  }
  assert.equal(unpacked('x'), null);
});
test('the write-up becomes a page with its lists, its bold words and what is read out', () => {
  assert.equal(htmlOf('**A** b\nc\n\n1. x\n   y\n2. z\n\n> said\n> aloud'), '<p><b>A</b> b c</p><ol><li>x y</li><li>z</li></ol><blockquote>said aloud</blockquote>');
});
