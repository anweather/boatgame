// What the PC's five places say is read right (#607, pc.mjs), and each is asked for whole.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { places, readSaid } from './pc.mjs';

test('a place says its time, all its draws and those of people', () => {
  const r = readSaid('900 frames, middle 7.25 ms, one in a hundred over 11.40 ms, the worst 20.00 ms\n== town\nDRAWS 812 counted, 500 in the picture\n  people 8 (2+6, 55k)\n  what people hold 6 (2+4, 7k)\n  people whose faces move 2 (2+0, 49k)\n  grass 40 (40+0, 90k)\n');
  assert.deepEqual(r, { middle: 7.25, late: 11.4, draws: 812, people: 16 });
});

test('every place has where it stands and which way it looks', () => {
  assert.equal(Object.keys(places).length, 5);
  for (const p of Object.values(places)) assert.match(p.at, /^(town|castle|city|world):(-?[\d.]+,){2}-?[\d.]+:(-?[\d.]+,){2}-?[\d.]+$/);
});
