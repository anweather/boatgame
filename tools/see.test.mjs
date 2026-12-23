// The one door: every way of looking it names is there, each says what it shows and what not, and a word finds the right one.
import assert from 'node:assert/strict';
import { existsSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { chosen, doors, listed, places } from './see.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '..'), given = { rule: ['TownStride'], town: ['cap-landing'], island: ['1', '536936480'], building: ['village:coastal-village', 'house'], pictures: ['docs/design/studies/city-from-ground/quarters/cap/town/views.json'] };
const runsOf = (d) => { const a = d.run(given[d.name] ?? []); return Array.isArray(a) ? a : a.runs; };

test('each door runs a tool that is there, and says what it shows and what it does not', () => {
  for (const d of doors) {
    assert.ok(d.shows && d.not, d.name);
    for (const [tool, first, , third] of runsOf(d)) assert.ok(existsSync(join(root, tool === 'node' ? first : 'core/Islands')), `${d.name}: ${first} ${third}`);
    assert.ok(listed().includes(d.say), d.name);
  }
});

test('every bench has a door', () => {
  const used = doors.flatMap(runsOf).flat().join(' ');
  for (const bench of readdirSync(join(root, 'tools')).filter((f) => /-(bench|page)$/.test(f))) assert.ok(used.includes(`tools/${bench}/`) || ['rule-page', 'walk-page'].includes(bench), `${bench} has no door in tools/see.mjs`);
});

test('a name alone finds its door, an unknown word none, and what is missing is said', () => {
  assert.equal(chosen(['cap-landing']).door.name, 'town');
  assert.equal(chosen(['Schooling']).door.name, 'rule');
  assert.equal(chosen(['sky', '--hour', '6']).door.name, 'sky');
  assert.equal(chosen(['teapot']), null);
  assert.ok(places().length > 10);
  assert.match(doors.find((d) => d.name === 'town').run(['nowhere']).cannot, /cap-landing/);
  assert.match(doors.find((d) => d.name === 'island').run([]).cannot, /a seed and a key/);
});
