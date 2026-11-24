// The landing order (tools/lib/landing.mjs): a task lands in the wave after the last open task it needs, a done need holds nothing back, "holds back" counts what waits directly and through others, the longest chain is weighed by size, and the blocked-by pairs are the open needs.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { landing, render } from './landing.mjs';

const t = (id, needs = [], h = {}) => ({ id, name: id, group: 'g', size: 'S', status: 'ready', who: 'builder', needs, ...h });
const board = () => ({ groups: [{ id: 'g', name: 'G' }], tasks: [t('A'), t('B', ['A']), t('C', ['B'], { size: 'L' }), t('D', ['A', 'X']), t('X', [], { status: 'done' }), t('E')] });

test('a task lands in the wave after the last open task it needs, and a done need holds nothing back', () => {
  const l = landing(board());
  assert.deepEqual(l.waves.map((w) => w.sort()), [['A', 'E'], ['B', 'D'], ['C']]);
  assert.equal(l.wave.get('D'), 1);
});

test('holds back counts what waits on a task directly and through others; the first to land hold the most', () => {
  const l = landing(board());
  assert.equal(l.holds.get('A'), 3);
  assert.equal(l.holds.get('E'), 0);
  assert.deepEqual(l.first, ['A']);
});

test('the longest chain is weighed by size, and the blocked-by pairs are the open needs', () => {
  const l = landing(board());
  assert.deepEqual(l.chains[0], { weight: 6, path: ['A', 'B', 'C'] });
  assert.deepEqual(l.pairs.sort(), [['B', 'A'], ['C', 'B'], ['D', 'A']]);
  assert.match(render(board(), l, (id) => (id === 'A' ? 7 : null)), /A \(#7\) → B → C/);
});
