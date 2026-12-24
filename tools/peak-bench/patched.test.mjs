// The mountain's changes to the sky's shaders still find what they replace, once each, and a change that no longer fits says which it is.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import test from 'node:test';
import { changed, changes } from './patched.mjs';

const shaders = join(dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Boat/Scripts/Sky/Shaders');

test('every change fits the shader as it stands', () => {
  for (const [file, list] of Object.entries(changes)) {
    const text = readFileSync(join(shaders, file), 'utf8').replace(/\r/g, '');
    assert.notEqual(changed(text, list), text, file);
  }
});

test('a change that no longer fits is named', () => {
  assert.throws(() => changed('nothing here', [['the lid', 'low', 'lower']]), /the lid/);
  assert.throws(() => changed('low low', [['the lid', 'low', 'lower']]), /2 times/);
});
