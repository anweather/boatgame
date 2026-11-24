// The co-op crossing: the same crossing plays the same, with hirelings too; in a storm three leave no more undone than one, and four half as much or less; one player can sail the raft in fair weather; the ship in fresh weather needs more than two; hired hands pump and row and save the ship in a storm; two to a sheet leaves more undone; a wheel that holds frees the helmsman; more rowers row faster, up to four; a hireling's skill grows with crossings and a seasoned crew rides out a storm a green one doesn't; a bosun takes the wheel only when told and lets go of it in a storm; an order costs the player seconds; hirelings take the chores so the player does the sailing; five hired leave one player idle; three hirelings cost under a fifth of the loop's income.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { run, rowed, seenFrom, skillOf, wages, OrderCost } from './crossing.js';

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

const hire = (jobs, crossings = 6) => jobs.map(job => ({ job, crossings }));
const three = ['bosun', 'deckhand', 'rower'];

test('a hireling is slow at first and seasoned after six crossings, and a seasoned crew rides out a storm a green one does not', () => {
  assert.deepEqual(skillOf(0), { react: 12, rate: 0.5 });
  assert.deepEqual(skillOf(6), { react: 2, rate: 1 });
  assert.deepEqual(skillOf(3), { react: 7, rate: 0.75 });
  const green = run('ship', 'storm', 1, 40, 1, { hirelings: hire(three, 0), orders: 'well' });
  const seasoned = run('ship', 'storm', 1, 40, 1, { hirelings: hire(three, 6), orders: 'well' });
  assert.ok(seasoned.missed * 5 < green.missed, `${seasoned.missed} against ${green.missed}`);
  assert.deepEqual(run('ship', 'turning', 2, 30, 3, { hirelings: hire(three, 2), orders: 'well' }), run('ship', 'turning', 2, 30, 3, { hirelings: hire(three, 2), orders: 'well' }));
});

test('a bosun takes the wheel only when told, which frees a lone player in fresh weather, and lets go of it in a storm', () => {
  const standing = run('ship', 'fresh', 1, 40, 1, { hirelings: hire(three) });
  const ordered = run('ship', 'fresh', 1, 40, 1, { hirelings: hire(three), orders: 'well' });
  assert.ok(standing.crew[0].steer > 30 && ordered.crew[0].steer < 5, `${standing.crew[0].steer}% against ${ordered.crew[0].steer}%`);
  assert.ok(ordered.lost < standing.lost, `${ordered.lost}% against ${standing.lost}%`);
  assert.equal(ordered.hirelings[0].job, 'bosun');
  assert.ok(ordered.hirelings[0].steer > 50);
  const storm = run('ship', 'storm', 1, 40, 1, { hirelings: hire([...three, 'lookout', 'deckhand']), orders: 'well', roles: ['orders'] });
  assert.ok(storm.helmUnmanned > 80 && storm.lost > 15, `${storm.helmUnmanned}% unsteered, ${storm.lost}% lost`);
});

test('an order costs the player a word, a walk in a storm, and a crossing needs only a few', () => {
  const r = run('ship', 'turning', 1, 40, 1, { hirelings: hire(three), orders: 'well' });
  assert.ok(r.orders >= 3 && r.orders <= 8, `${r.orders} orders`);
  assert.equal(r.crew[0].orders, r.orders);
  const word = run('ship', 'fresh', 1, 40, 1, { hirelings: hire(['deckhand']), orders: [{ t: 0, to: [0], say: 'pump' }] });
  const walk = run('ship', 'storm', 1, 40, 1, { hirelings: hire(['deckhand']), orders: [{ t: 0, to: [0], say: 'pump' }] });
  assert.equal(word.orders, 1);
  assert.equal(word.orderSeconds, OrderCost.word);
  assert.equal(walk.orderSeconds, 8 + OrderCost.walkExtra);
});

test('with hirelings the player sails and finds rather than pumping, and five hired leave one player idle', () => {
  const alone = run('ship', 'fresh', 1, 40, 1);
  const helped = run('ship', 'fresh', 1, 40, 1, { hirelings: hire(three), orders: 'well' });
  assert.ok(alone.crew[0].chores > 40 && helped.crew[0].chores < 10, `${alone.crew[0].chores}% against ${helped.crew[0].chores}%`);
  assert.ok(helped.missed * 5 < alone.missed);
  const five = run('ship', 'turning', 1, 40, 1, { hirelings: hire([...three, 'lookout', 'deckhand']), orders: 'well' });
  assert.ok(five.crew[0].idle > 40 && helped.crew[0].idle < 10, `${five.crew[0].idle}% idle`);
});

test('three hirelings cost under a fifth of what the loop earns', () => {
  assert.deepEqual(wages(three), { day: 11, share: 18 });
});
