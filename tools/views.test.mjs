import { test } from 'node:test';
import assert from 'node:assert/strict';
import { onlyText, viewNames } from './views.mjs';

test('a views file cut to the views named, its comments kept, and its names read', () => {
  const text = '# a comment\na 12 sea:300,2 out 0 60 - - -\nb 12 sea:300,2 out 0 60 - - -\n\nc 6 deck bow 0 70 rock=1 mast -\n';
  assert.equal(onlyText(text, null), text);
  assert.equal(onlyText(text, ['b', 'c']), '# a comment\nb 12 sea:300,2 out 0 60 - - -\n\nc 6 deck bow 0 70 rock=1 mast -\n\n');
  assert.deepEqual(viewNames(text), ['a', 'b', 'c']);
});
