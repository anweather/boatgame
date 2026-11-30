// The spell chemistry piece's sync and check (D41): the game's rules are the 5e ones with only the game's own added, and the piece is as synced.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { check, derive, ownRows, simOwn } from './chemistry.mjs';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');

const materials = (rows) => `{\n  "terrain": {\n${rows.map((r, i) => `    "${r}": { "name": "${r}" }${i < rows.length - 1 ? ',' : ''}`).join('\n')}\n  },\n  "covers": {}\n}\n`;
const sim = '{\n  "defense": { "kinds": ["bone-hound"] },\n  "chance": { "adapter": "dice", "sites": {} },\n  "weather": { "meteors": { "every": 18, "spell": "meteor" } }\n}\n';

test('the game adds its own kinds after the 5e ones, counts every chance and keeps the meteors', () => {
  const made = derive({ 'materials.json': materials(['grass', 'wood']), 'sim.json': sim }, ownRows(materials(['grass', 'wood', 'plank']), materials(['grass', 'wood'])));
  assert.equal(made['materials.json'], materials(['grass', 'wood', 'plank']));
  assert.match(made['sim.json'], /"chance": \{ "adapter": "counted", "sites": \{\} \}/);
  assert.match(made['sim.json'], /"kinds": \[\]/);
  assert.match(made['sim.json'], /"spell": "meteor"/);
  assert.equal(simOwn.length, 2);
});

test('a kind the 5e rules come to have too stops the sync', () => {
  assert.throws(() => derive({ 'materials.json': materials(['grass', 'plank']), 'sim.json': sim }, [{ key: 'plank', line: '    "plank": { "name": "plank" }' }]), /name the game's kind apart/);
});

test('the piece is as synced, and the rules are the 5e ones with the game\'s own', () => {
  assert.deepEqual(check(root), []);
});
