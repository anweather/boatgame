// The berth guard's reading of landing.mjs ship (B282): the least water under the ship's keel over every line, against 0.5 m.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { leastUnderKeel } from './berth.mjs';

test('the least water under her keel is read from every line that gives it', () => {
  const out = ['ok   at her mooring: the water under her keel 18.61 m at its least (13.5 m along her)',
    'ok   at the dock, load 1 of 10: the ship laid 0.10 m from where it was saved (1.50 m 4 s on, swinging on her rope), 18.01 m of water under her keel at its least',
    'ok   a minute later: the water under her keel 18.45 m at its least (13.5 m along her)'].join('\n');
  const r = leastUnderKeel(out);
  assert.equal(r.value, 18.01);
  assert.equal(r.pass, true);
  assert.equal(leastUnderKeel(out.replace('18.01', '0.20')).pass, false);
  assert.equal(leastUnderKeel('nothing').pass, false);
});
