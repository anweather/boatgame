// The paper map's export command: its arguments (bone, seed 13, into world/cities/bone/plan by default) and the files the export holds for bone, each that parses as what the planner reads.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { parse } from './plan-export.mjs';
import { root } from '../lib/machine.mjs';

test('bone on seed 13 into its own folder by default, or as named', () => {
  assert.deepEqual(parse([]), { seed: 13, city: 'bone', folder: path.join('world', 'cities', 'bone', 'plan') });
  assert.deepEqual(parse(['6', 'chalk', 'out']), { seed: 6, city: 'chalk', folder: 'out' });
  assert.throws(() => parse(['bone']));
  assert.equal(parse(['--help']).help, true);
});

test("bone's export holds the island, its ground, today's plan and the rules", () => {
  const folder = path.join(root, 'world', 'cities', 'bone', 'plan');
  const island = JSON.parse(readFileSync(path.join(folder, 'island.json'), 'utf8'));
  const plan = JSON.parse(readFileSync(path.join(folder, 'plan.json'), 'utf8'));
  const rules = JSON.parse(readFileSync(path.join(folder, 'rules.json'), 'utf8'));
  assert.equal(island.format, 'boatgame-city-island');
  assert.equal(island.seed, 13);
  assert.equal(island.name, 'Mawas');
  assert.equal(island.quayFrom, 'layout.json');
  assert.deepEqual(island.quay, JSON.parse(readFileSync(path.join(folder, 'layout.json'), 'utf8')).squares.find((q) => q.kind === 'quay').at);
  assert.equal(plan.quay.length, 2);
  for (const f of [island.heights.file, island.heights.today, island.groundImage]) assert.deepEqual([...readFileSync(path.join(folder, f)).subarray(1, 4)], [80, 78, 71]);
  assert.equal(plan.format, 'boatgame-city-plan');
  assert.ok(plan.streets.length > 100);
  assert.ok(plan.wall.gates.length > 0);
  assert.equal(rules.format, 'boatgame-city-rules');
  assert.ok(rules.kinds.main.grade < rules.kinds.street.grade && rules.kinds.street.grade < rules.kinds.lane.grade);
  assert.ok(rules.streetSteepest < rules.stair.pitch && rules.stair.pitch < rules.walkable && rules.walkable < rules.cliff);
});
