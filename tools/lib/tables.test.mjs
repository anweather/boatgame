// The weather's tables compared (node --test tools): field by field, the kept answers read back as written, the sea's exact bits.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { compareWaves, differences, doubleOf, floatOf, keptFile, readKept, readWaves, sayDifferences } from './tables.mjs';

test('the same answer has no differences, and a changed field is named', () => {
  assert.deepEqual(differences('village|159|325|0|', 'village|159|325|0|'), []);
  const found = differences('village|159|325|3|\nnext', 'village|159|325|4|\nnext');
  assert.equal(found.length, 1);
  assert.equal(found[0].line, 1);
  assert.deepEqual(found[0].fields.map((f) => [f.a, f.b]), [['3', '4']]);
  assert.match(sayDifferences(found), /1 line differs:\n {2}line 1: 3 in the Editor, 4 in the .NET build/);
  assert.equal(sayDifferences([]), 'identical, number for number');
});

test('lines a question skips (a wall time) are not differences', () => {
  const bake = (l) => l.startsWith('bake: ');
  assert.deepEqual(differences('a\nbake: 107 ms', 'a\nbake: 5 ms', { skip: bake }), []);
  assert.equal(differences('a\nbake: 107 ms', 'b\nbake: 5 ms', { skip: bake }).length, 1);
});

test('a missing line is a difference', () => {
  const found = differences('a\nb', 'a');
  assert.equal(found.length, 1);
  assert.equal(found[0].b, '');
});

test('the kept answers read back as they were written', () => {
  const blocks = [{ ask: ['count', 'village', '30', '0', '0'], answer: 'village|159|325|0|' }, { ask: ['ahead', 'crossing', '3'], answer: '(the default pace)\nline two\n' }];
  const back = readKept(keptFile(blocks));
  assert.deepEqual(back, [{ ask: blocks[0].ask, answer: blocks[0].answer }, { ask: blocks[1].ask, answer: '(the default pace)\nline two' }]);
});

test('the sea\'s samples come back from their bits exactly', () => {
  assert.equal(floatOf('3fc00000'), 1.5);
  assert.equal(doubleOf('4082c00000000000'), 600);
  const line = '0 3fc00000 40000000 3f800000 3e800000 00000000 00000000 00000000 3e000000 3f000000 4082c00000000000 64 60';
  const [row] = readWaves(line);
  assert.equal(row.x, 1.5);
  assert.equal(row.z, 2);
  assert.equal(row.height, 0.25);
  assert.equal(row.world, 600);
  assert.equal(row.drawn, 64);
  const other = readWaves(line.replace('3e800000', '3e800001'));
  const c = compareWaves([row], other);
  assert.equal(c.same, 0);
  assert.ok(c.most.height > 0 && c.most.height < 1e-7);
  assert.equal(compareWaves([row], [row]).same, 1);
});
