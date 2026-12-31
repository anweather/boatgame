import { test } from 'node:test';
import assert from 'node:assert/strict';
import { wordsTwiceFindings } from './wordstwice.mjs';

const pass = (...lines) => `Pass { HLSLPROGRAM\n${lines.map((l) => `  #pragma ${l}`).join('\n')}\nENDHLSL }`;

test('a word declared for each stage apart is found, each word once', () => {
  const found = wordsTwiceFindings([['a.shader', pass('multi_compile_local_vertex _ A B', 'multi_compile_local_fragment _ B C')]]);
  assert.equal(found.length, 1);
  assert.match(found[0], /^a\.shader: B in/);
});

test('the same word in two passes, and other words in one, are right', () => {
  assert.deepEqual(wordsTwiceFindings([['b.shader', pass('multi_compile_local _ A B', 'multi_compile_fragment _ C') + pass('multi_compile_local _ A')], ['c.cs', pass('multi_compile _ A', 'multi_compile _ A')]]), []);
});
