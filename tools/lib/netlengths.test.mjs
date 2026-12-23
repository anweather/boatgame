// How long a two-player run must be (tools/lib/netlengths.mjs): its seconds are counted from the friend's start, so a friend who joins late does not make the least longer (#1586).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { ShortestFor, ShortestRun, tooShort } from './netlengths.mjs';

const late = ['linelate', 'hatchlate', 'iceberglate', 'roguelate', 'icelate', 'cityawayjoiner', 'cityawaylate'];

test('a late friend is waited for before the seconds asked for begin, so they are not asked for twice (#1586)', () => {
  for (const mode of late) {
    const least = ShortestFor[mode]?.seconds ?? ShortestRun;
    assert.equal(tooShort(mode, least), null, `${mode}: ${least} s after its friend starts`);
    assert.match(tooShort(mode, least - 1) ?? 'none', /too short|at least/, `${mode}: a second under`);
  }
});

test('a friend who must lay a city first is given the time it takes', () => {
  assert.match(tooShort('cityawaylate', 60), /cityawaylate.*at least 150 s/);
  assert.match(tooShort('citylate', 220), /citylate.*at least 260 s/);
  assert.equal(tooShort('citylate', 260), null);
});

test('a run with no number of seconds is refused', () => {
  assert.match(tooShort(undefined, NaN), /too short/);
});
