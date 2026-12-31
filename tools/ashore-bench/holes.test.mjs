// The count of dots seen through the land (holes.mjs): a slit counts, the open sky and a land's edge do not, and what is not a number is told apart.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Empty, holesIn } from './holes.mjs';

const picture = (rows) => {
  const px = new Float32Array(rows.length * rows[0].length * 4);
  rows.join('').split('').forEach((c, i) => px.fill(c === ' ' ? Empty : c === '?' ? NaN : 0.4, i * 4, i * 4 + 3));
  return holesIn(px, rows[0].length, rows.length);
};

test('a slit one dot wide is counted, dot by dot', () => assert.equal(picture(['######', '##  ##', '######']).holes, 2));
test('the sky over a land is not a hole', () => assert.equal(picture(['      ', '      ', '      ', '######']).holes, 0));
test('a slanting row of dots is counted', () => assert.equal(picture(['#####', '# ###', '## ##', '### #', '#####']).holes, 3));
test('a colour that is not a number is counted apart', () => assert.deepEqual([picture(['###', '#?#', '###']).wrong, picture(['###', '#?#', '###']).holes], [1, 0]));
test('a window broader than a slit is no crack', () => assert.equal(picture(['#####', '#   #', '#   #', '#   #', '#####']).holes, 0));
test('a nick in the ridge that opens to the sky is no hole', () => assert.equal(picture(['     ', '## ##', '#####']).holes, 0));
