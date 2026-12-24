import { test } from 'node:test';
import assert from 'node:assert/strict';
import { asks, quick } from './quick-shaders.mjs';

const two = 'Shader "A"\n{\n    HLSLPROGRAM\n    #pragma vertex V\n    ENDHLSL\n    HLSLPROGRAM\n    #pragma use_dxc metal\n    #pragma vertex W\n    ENDHLSL\n}\n';

test('each program that does not ask is made to, once', () => {
  const made = quick(two, 'A.shader');
  assert.equal(made.split(asks).length - 1, 2);
  assert.equal(quick(made, 'A.shader'), made);
  assert.match(made, /HLSLPROGRAM\n {4}#pragma use_dxc metal\n {4}#pragma vertex V/);
});

test('a shader whose shared part asks, and one that stays with the older compiler, are left alone', () => {
  const shared = `HLSLINCLUDE\n${asks}\nENDHLSL\nHLSLPROGRAM\n#pragma vertex V\nENDHLSL\n`;
  assert.equal(quick(shared, 'B.shader'), shared);
  assert.equal(quick(two, 'PalmStand.shader'), two);
});

test('a compute shader asks before its first kernel', () => {
  assert.equal(quick('// what it is\n#pragma kernel A\n#pragma kernel B\n', 'C.compute'), `// what it is\n${asks}\n#pragma kernel A\n#pragma kernel B\n`);
});
