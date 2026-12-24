// Whatever is drawn many in one draw has that form in a build (many-in-one-draw.mjs): the rule on made-up shaders, on a build's own list of forms, and on the game as it is.
import assert from 'node:assert/strict';
import path from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { askedForByAFile, drawnOneByOne, drawsMany, lacking, shadersForMany, unasked } from './many-in-one-draw.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const made = [{ name: 'Boat/Folk', guid: 'a' }, { name: 'Boat/Bird', guid: 'b' }, { name: 'Boat/Sail', guid: 'c' }];

test('a shader for many that no kept material asks for is named, one drawn one by one is not', () => {
  assert.deepEqual(unasked(made, new Set(['b'])), ['Boat/Folk']);
  assert.deepEqual(unasked(made, new Set(['a', 'b'])), []);
});

test('a build\'s own list says what it cannot draw, and an older list says nothing', () => {
  assert.deepEqual(lacking(`${drawsMany}Boat/Bird, Boat/Kit\nBoat/Folk, ForwardLit, Fragment: 48 forms`, made), ['Boat/Folk']);
  assert.deepEqual(lacking(`${drawsMany}Boat/Bird, Boat/Folk`, made), []);
  assert.equal(lacking('Boat/Folk, ForwardLit, Fragment: 48 forms', made), null);
});

test('in the game every shader for many has its kept material, and every one excused is there still', () => {
  const shaders = shadersForMany(root);
  assert.ok(shaders.length >= 8 && shaders.every((s) => s.name && s.guid));
  assert.deepEqual(unasked(shaders, askedForByAFile(root)), [], 'keep a material of it in unity/Assets/Resources with GPU instancing on');
  for (const name of drawnOneByOne.keys()) assert.ok(shaders.some((s) => s.name === name), `${name} is no shader for many any more: take it off the list`);
});
