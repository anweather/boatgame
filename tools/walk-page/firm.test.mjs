// Whoever sits is walked round, their knees as well as their seat, and only somebody shut in is let past (page/manners.js, Firm). On a bare floor, with walls where the trial needs them.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Firm } from './page/manners.js';

const sitter = (kind, at = [0, 0, 0], yaw = Math.PI) => ({ kind, last: at, figure: { yaw } });

function walks(people, from, seconds, wall = 1e9) {
  const body = { at: [...from], move(dx, dz) {
    if (Math.abs(this.at[0] + dx) > wall) return false;
    this.at[0] += dx;
    this.at[2] += dz;
    return true;
  } }, firm = new Firm(), wish = [0, 1.4], dt = 1 / 60;
  let least = 9;
  for (let i = 0; i < seconds * 60; i++) {
    const was = [...body.at];
    body.move(0, wish[1] * dt);
    firm.holds(body, was, people, wish, dt);
    if (!firm.past) for (const v of people) for (const [x, z, round] of firm.rounds(v)) least = Math.min(least, Math.hypot(body.at[0] - x, body.at[2] - z) - round);
  }
  return { body, firm, least };
}

for (const kind of ['sit', 'floor', 'squat', 'stand', 'keep']) test(`somebody who is there to ${kind} is walked round, not through`, () => {
  for (const x of [0, 0.1, -0.2]) {
    const { body, firm, least } = walks([sitter(kind)], [x, 0, -2], 5);
    assert.ok(body.at[2] > 1, `one stood fast at ${body.at[2]}`);
    assert.ok(least > -0.03, `one came ${-least} m into them`);
    assert.equal(firm.past, null);
  }
});

test('somebody shut in between a sitter and two walls is let past after some seconds', () => {
  const { body } = walks([sitter('sit')], [0, 0, -2], 12, 0.2);
  assert.ok(body.at[2] > 1, `still shut in at ${body.at[2]}`);
});

test('whoever walks, swims or sits on another floor holds nobody', () => {
  for (const v of [{ ...sitter('stand'), way: [] }, sitter('swim'), sitter('sit', [0, 2, 0])]) assert.ok(walks([v], [0, 0, -2], 3).body.at[2] > 2);
});
