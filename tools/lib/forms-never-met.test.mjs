// The forms a build leaves out, counted here by the very rules the build has (forms-never-met.mjs, unity/Assets/Boat/Editor/FormsNeverMet.cs): the same names in the same order, and on a small pass the same forms left.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { test } from 'node:test';
import { drawn, inPlay, rules } from './forms-never-met.mjs';

const code = readFileSync(path.join(import.meta.dirname, '../../unity/Assets/Boat/Editor/FormsNeverMet.cs'), 'utf8'), named = (text) => [...text.matchAll(/new\(\) \{ name = "([^"]+)",/g)].map((m) => m[1]);

test('the rules are the build\'s own, by name and in order', () => {
  const [first, second] = code.split('public static readonly Rule[] InPlay');
  assert.deepEqual(rules.map((r) => r.name), named(first).filter((n) => !n.startsWith('a play build with')));
  assert.deepEqual(inPlay.map((r) => r.name).filter((n) => !/^a play build with(out)? [A-Z_]+$/.test(n)), named(second));
  assert.equal([...second.matchAll(/^\s+(?:Always|Instead)\(/gm)].length, inPlay.length - named(second).length);
});

test('a form goes only where the one in its place is there', () => {
  assert.deepEqual(drawn(['', 'GRAVEL_STREAMS', 'LAND_LEFT', 'GRAVEL_STREAMS LAND_LEFT'], 'Boat/Land'), ['', 'LAND_LEFT', 'GRAVEL_STREAMS LAND_LEFT']);
  assert.deepEqual(drawn(['', 'GRAVEL_STREAMS'], 'Boat/Grass'), ['', 'GRAVEL_STREAMS']);
  assert.deepEqual(drawn(['', 'LOW_HAZE'], 'Boat/Kit', true), ['LOW_HAZE']);
  assert.deepEqual(drawn([''], 'Boat/Kit', true), ['']);
  assert.deepEqual(drawn(['', 'SKY_KEPT', 'SKY_KEPT_STARS', 'SKY_STARS_HELD'], 'Boat/Sky', true), ['SKY_KEPT_STARS', 'SKY_STARS_HELD']);
});
