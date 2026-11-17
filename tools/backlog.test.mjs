// Taking a task by lane (tools/backlog.mjs): the PC's two clones, pc and pc2, share the pc lane, each marked as the one that took it (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { startable, takeFor } from './backlog.mjs';

const task = (id, h = {}) => ({ id, name: id, group: 'g', size: 'S', status: 'ready', who: 'builder', needs: [], spec: `${id}.md`, ...h });
const board = () => ({
  groups: [{ id: 'g', name: 'G' }],
  tasks: [
    task('A', { lane: 'pc', status: 'doing', by: 'pc' }),
    task('B', { lane: 'mac' }),
    task('C', { lane: 'pc' }),
    task('D'),
    task('E', { lane: 'pc', needs: ['A'] }),
    task('F', { lane: 'pc' }),
  ],
});

test('pc2 takes the first startable pc task not in hand, and is marked as its taker', () => {
  const data = board();
  const t = takeFor(data, 'pc2');
  assert.equal(t.id, 'C');
  assert.equal(t.status, 'doing');
  assert.equal(t.by, 'pc2');
});

test('pc and pc2 take different tasks one after the other, each marked by which', () => {
  const data = board();
  assert.equal(takeFor(data, 'pc2').id, 'C');
  const second = takeFor(data, 'pc');
  assert.equal(second.id, 'D');
  assert.equal(second.by, 'pc');
  assert.equal(takeFor(data, 'pc2').id, 'F');
  assert.equal(takeFor(data, 'pc'), null);
});

test("pc2 never takes the Mac's lane, and the Mac never takes the PC's", () => {
  assert.deepEqual(startable(board(), 'pc2').map((t) => t.id), ['C', 'D', 'F']);
  assert.deepEqual(startable(board(), 'mac').map((t) => t.id), ['B', 'D']);
});
