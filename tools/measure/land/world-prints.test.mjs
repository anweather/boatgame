// Two builds' worlds set beside each other by their prints (world-prints.mjs).
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { test } from 'node:test';
import { root } from '../../lib/machine.mjs';
import { differing, keptPrints, readPrints, said } from './world-prints.mjs';

const log = (rocks, home) => `WORLD PART 3 home, ground: aaaaaaaaaaaaaaaa\nWORLD PART 3 home, rocks: ${rocks}\nWORLD PART 3 home, palms: cccccccccccccccc\nWORLD PRINT 3 home: ${home}\nWORLD PRINT 3 sites: dddddddddddddddd\nWORLD PRINTS said\n`;

test('what differs is named by its first part, and a missing world is not taken for the same', () => {
  const one = readPrints(log('bbbbbbbbbbbbbbbb', '1111111111111111')), other = readPrints(log('eeeeeeeeeeeeeeee', '2222222222222222'));
  assert.deepEqual(differing(one, one), { compared: 2, off: [] });
  assert.equal(said('both', differing(one, other)), 'both: 1 of 2 prints the same\n  3 home differs, 1111111111111111 and 2222222222222222, first in its rocks');
  assert.equal(differing(one, new Map()).compared, 0);
});

test('the kept prints are the core\'s own, three for each of twenty seeds', () => {
  const kept = keptPrints(readFileSync(path.join(root, 'core', 'Tests.Integration.Islands', 'RaisedTheSameTests.cs'), 'utf8'));
  assert.equal(kept.size, 60);
  assert.ok(kept.has('1 home') && kept.has('20 city'));
});
