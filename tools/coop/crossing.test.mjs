// The co-op crossing: the same crossing plays the same; in a storm three leave no more undone than one, and four half as much or less; one player can sail the raft in fair weather; the ship in fresh weather needs more than two; hired hands pump and row and save the ship in a storm; two to a sheet leaves more undone; a wheel that holds frees the helmsman; more rowers row faster, up to four.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { run, rowed, seenFrom } from './crossing.js';

test('the same crossing plays the same', () => {
  assert.deepEqual(run('canoe', 'fresh', 3, 30, 4), run('canoe', 'fresh', 3, 30, 4));
});

test('in a storm a fuller crew leaves less undone', () => {
  for (const boat of ['raft', 'canoe', 'ship']) {
    const missed = [1, 2, 3, 4].map(n => run(boat, 'storm', n, 40, 1).missed);
    assert.ok(missed[2] <= missed[0] && missed[3] * 2 <= missed[0], `${boat}: ${missed.join(', ')}`);
  }
});

test('one player sails the raft in fair weather', () => {
  const r = run('raft', 'fair', 1, 40, 1);
  assert.ok(r.lost <= 5, `lost ${r.lost}%`);
});

test('the ship in fresh weather wants more than two', () => {
  assert.ok(run('ship', 'fresh', 2, 40, 1).missed > run('ship', 'fresh', 4, 40, 1).missed * 3);
});

test('hired hands pump and row but never steer or trim, and they save the ship in a storm', () => {
  const alone = run('ship', 'storm', 2, 40, 1), helped = run('ship', 'storm', 2, 40, 1, { hands: 2 });
  assert.ok(helped.lost < alone.lost / 4, `${helped.lost}% against ${alone.lost}%`);
  assert.equal(helped.crew.length, 2);
});

test('a ship that needs two to a sheet leaves more undone with the same crew; a wheel that holds frees the helmsman in fair weather', () => {
  assert.ok(run('ship', 'storm', 4, 40, 1, { crewed: true }).missed > run('ship', 'storm', 4, 40, 1).missed);
  assert.ok(run('ship', 'fair', 2, 40, 1).crew[0].engaged < run('ship', 'fair', 2, 40, 1, { wheelHolds: false }).crew[0].engaged);
});

test('more rowers row faster, up to four', () => {
  assert.ok(rowed(2, 1000).speed > rowed(1, 1000).speed && rowed(5, 1000).speed === rowed(4, 1000).speed && rowed(0, 1000).speed < rowed(1, 1000).speed);
  assert.ok(seenFrom(18, 30) > seenFrom(4, 30));
});
