// The plain parts of making a city (#1794): what is asked, and what the bench said read as promises.
import test from 'node:test';
import assert from 'node:assert/strict';
import { asked, minutes, peopleOf, tableOf, weightOf } from './lib.mjs';

test('a recipe and its seeds are asked for, and what is not known is refused', () => {
  const o = asked(['cone', '--seed', '7', '--today']);
  assert.deepEqual([o.recipe, o.seed, o.seeds, o.today, o.pictures], ['cone', 7, 1, true, true]);
  assert.throws(() => asked(['cone', '--sead', '7']), /no option --sead/);
  assert.throws(() => asked(['cone', '--seed', 'red']), /whole number/);
  assert.throws(() => asked([]), /say one recipe/);
  assert.equal(asked(['bird', '--new', '--theme', 'bird', '--from', 'cone']).from, 'cone');
  assert.throws(() => asked(['bird', '--new', '--theme', 'bird']), /--from/);
});

test('people inside a wall are wrong, and nobody asked after is wrong too', () => {
  assert.deepEqual(peopleOf('people free: 170 of 170\n', 'by day').wrong, []);
  assert.deepEqual(peopleOf('people free: 169 of 170; somebody Walking inside a wall at 3.0,4.0\n', 'by day').wrong, ['somebody Walking inside a wall at 3.0,4.0']);
  assert.equal(peopleOf('', 'by day').wrong.length, 1);
});

test('the heaviest view is named, and one too heavy is wrong', () => {
  const line = (eye, far) => `ashore-bench: a/noon-${eye}.png; triangles near 0, middle 1000, far ${far}, 74 draws, 49k dots at 1080 lines: People 0.0/0.0/73.6\n`;
  assert.match(weightOf(line('f1', 200000) + line('f2', 299000)).found, /251 on average, 300 the most \(f2\)/);
  assert.equal(weightOf(line('f1', 2000000)).wrong.length, 1);
});

test('the table says ok or how many are wrong, and minutes are said as minutes', () => {
  assert.match(tableOf([{ name: 'a', found: '1', wrong: [] }, { name: 'b', found: '2', wrong: ['there'] }]), /^ok +a +1\n1 wrong +b +2\n +- there$/);
  assert.equal(minutes(72000), '1 min 12 s');
});
