// The weather tool's flags checked (node --test tools): a flag the tool would drop without a word is refused, and every one it takes passes.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { flagsRefused, paceFlagsFrom } from './weather-flags.mjs';

const kinds = 'storms|0.5|stormDays -storm-days 1.5 0.05 100 days between;stormMinutes -storm-minutes 4 0.5 60 how long;|cirrus 1 0.1 1 1\n' +
  'home-waters|0.5|homeKm -home-km 6 0 200 how far;homeShare -home-share 0 0 1 how stormy;|\n';
const known = { switches: new Set(['--core', '--list']), options: new Set(['--days', '--seeds']), paceFlags: paceFlagsFrom(kinds) };

test('the kinds answer gives every setting its flag, and the pace its own four', () => {
  assert.deepEqual([...paceFlagsFrom(kinds)].sort(), ['--day-minutes', '--home-km', '--home-share', '--start-hour', '--storm-days', '--storm-minutes', '--weather-pace', '--weather-start']);
});

test('the flags a table takes pass', () => {
  assert.deepEqual(flagsRefused(['storms', 'village', '--days', '180', '--home-share', '1', '--storm-days', '0.25', '--core', '--list'], known), []);
  assert.deepEqual(flagsRefused(['passes', '--seeds', '1,5', '--weather-start', '-300'], known), []);
});

test('a setting by a name no setting has is refused, as the home waters by their kind', () => {
  assert.equal(flagsRefused(['storms', '--home-waters', '1', '--core'], known).length, 1);
  assert.match(flagsRefused(['storms', '--lane-share', '1'], known)[0], /no setting/);
});

test('--name=value and a setting with no number are refused', () => {
  assert.match(flagsRefused(['storms', '--home-share=1'], known)[0], /--home-share 1, with a space/);
  assert.match(flagsRefused(['storms', '--home-share', 'off'], known)[0], /wants a number/);
  assert.match(flagsRefused(['storms', '--home-share'], known)[0], /wants a number/);
  assert.match(flagsRefused(['storms', '--days', '--core'], known)[0], /wants a value/);
});
