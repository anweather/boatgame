// The mark that has a shader compiled by Unity's newer compiler for one build goes in and comes out without a trace, and none stands in the repository.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { Mark, isMarked, marked, shaders, unmarked } from './newer-compiler.mjs';

const root = path.resolve(import.meta.dirname, '..', '..');
const two = `Shader "A"
{
    SubShader
    {
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            ENDHLSL
        }
        Pass
        {
            HLSLPROGRAM
            #pragma use_dxc metal
            #pragma vertex Vert
            ENDHLSL
        }
        Pass
        {
            HLSLPROGRAM
            #pragma never_use_dxc
            #pragma vertex Vert
            ENDHLSL
        }
    }
}
`;

test('every program is marked but the one that refuses, and one marked for the Mac keeps that', () => {
  const m = marked(two);
  assert.equal(m.split(Mark).length - 1, 1);
  assert.match(m, /#pragma use_dxc metal d3d11\n/);
  assert.match(m, /never_use_dxc\n/);
  assert.equal(marked(m), m);
  assert.equal(unmarked(m), two);
});

test('the mark leaves no trace in any shader of ours, and none is left standing in one', () => {
  const all = shaders(root);
  assert.ok(all.length > 60);
  for (const file of all) {
    const text = readFileSync(file, 'utf8');
    assert.ok(!isMarked(text), `${file} is marked for the newer compiler and would draw nothing under Direct3D 11: node tools/make/build.mjs takes the marks out`);
    assert.equal(unmarked(marked(text)), text, file);
  }
});

test('the palms in stands stay with the older compiler: they write into the engine\'s own matrix', () => {
  const palms = shaders(root).find((f) => f.endsWith('PalmStand.shader'));
  assert.equal(marked(readFileSync(palms, 'utf8')), readFileSync(palms, 'utf8'));
});
