// The trial rip's lines find their places in the sea's shader as it stands, and a shader without those places is refused (#1685).
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import test from 'node:test';
import { ripped, scripts } from './shaders.mjs';
import { column } from './pictures.mjs';

test('the rip is laid once into the shader as it stands', () => {
  const text = readFileSync(join(scripts, 'Sea/Shaders/Sea.shader'), 'utf8'), made = ripped(text);
  assert.equal(made.split('RipLaid(').length, 2);
  assert.equal(made.split('\n').length, text.split('\n').length + 2);
});

test('a shader without its places is refused', () => assert.throws(() => ripped('nothing')));

test('a place straight ahead is the middle column, one at the side the edge', () => {
  assert.equal(column(0), 640);
  assert.equal(column(Math.tan(Math.PI / 6) * (1280 / 720)), 1280);
});
