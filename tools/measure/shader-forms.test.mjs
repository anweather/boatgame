// The count of the forms a player's build compiles (shader-forms.mjs): keyword lines by stage, saved materials, the project's own sieve and what an include reaches.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { counted, formsOf, materialsOf, met, reaches } from './shader-forms.mjs';

const pipeline = new Map([['_MAIN_LIGHT_SHADOWS', { off: false, on: true }], ['_MAIN_LIGHT_SHADOWS_CASCADE', { off: true, on: true }], ['INSTANCING_ON', { off: true, on: true }]]);
const world = { pipeline, named: new Set(['KIT_WET', '_SEEN']) };
const row = (kind, stage, ...words) => ({ kind, stage, words });

test('a word doubles the stage it stands on, and one nobody turns on does not', () => {
  const rows = [row('multi_compile', null, '_', '_MAIN_LIGHT_SHADOWS', '_MAIN_LIGHT_SHADOWS_CASCADE'), row('multi_compile', 'fragment', '_', 'KIT_WET'), row('multi_compile', null, '_', 'NEVER')];
  assert.equal(formsOf(rows, 'vertex', { ...world, materials: [] }).length, 2);
  assert.equal(formsOf(rows, 'fragment', { ...world, materials: [] }).length, 4);
  assert.equal(formsOf(rows, 'fragment', { ...world, materials: [], without: 'KIT_WET' }).length, 2);
  assert.equal(formsOf([row('dynamic_branch', null, '_', 'KIT_WET')], 'fragment', { ...world, materials: [] }).length, 1);
});

test("a feature and instancing come only as the saved materials have them", () => {
  const rows = [row('shader_feature', 'fragment', '_', '_SEEN'), row('multi_compile', null, '_', 'INSTANCING_ON')], forms = (materials) => formsOf(rows, 'fragment', { ...world, materials });
  assert.deepEqual(forms([]), ['']);
  assert.deepEqual(forms([{ words: ['_SEEN', '_OTHER'], instanced: false }, { words: [], instanced: true }]), ['', '_SEEN', 'INSTANCING_ON']);
  const files = { 'a.mat': '  m_Shader: {fileID: 4800000, guid: ab12, type: 3}\n  m_ValidKeywords:\n  - _SEEN\n  m_InvalidKeywords: []\n  m_EnableInstancingVariants: 1\n' };
  assert.deepEqual([...materialsOf(Object.keys(files), (f) => files[f])], [['ab12', [{ words: ['_SEEN'], instanced: true }]]]);
});

test("the project's own sieve is counted as the build has it", () => {
  const of = (on, declared = [], casting = false) => met(new Set(on), new Set(declared), casting);
  assert.ok(!of(['SKY_GLOW']) && of(['SKY_ALL']) && of([]));
  assert.ok(of(['_SAND_PATCH', '_SAND_OVERLAY']) && of(['_SAND_OVERLAY']) && !of(['_SAND_OVERLAY'], ['_SAND_PATCH']) && !of(['_SAND_PATCH', '_SAND_OVERLAY'], [], true));
});

test('a pass no player draws is not counted, and an include is found through others', () => {
  const pass = (mode, more = '') => `Pass { Tags { "LightMode" = "${mode}" } Stencil { Pass Replace }\nHLSLPROGRAM\n#pragma vertex V\n#pragma fragment F\n#pragma multi_compile_fragment _ KIT_WET\n${more}\nENDHLSL\n}\n`;
  const text = `Shader "A" { SubShader {\n${pass('UniversalForward', '#include "b.hlsl"')}${pass('Meta')}${pass('XRMotionVectors')}} }`;
  const passes = counted('a.shader', text, { place: () => null, world, materials: [], macros: [] });
  assert.deepEqual(passes.map((p) => [p.stage, p.forms.length]), [['vertex', 1], ['fragment', 2]]);
  assert.deepEqual(passes[1].by, [{ word: 'KIT_WET', on: 1, left: 1 }]);
  const read = (f) => ({ 'b.hlsl': '#include "c/Air.hlsl"' })[f] ?? '', place = (n) => n;
  assert.ok(reaches(passes[0].blocks, 'a.shader', place, 'Air.hlsl', read));
  assert.ok(!reaches(passes[0].blocks, 'a.shader', place, 'Sea.hlsl', read));
  const kernels = counted('a.compute', '#pragma kernel One\n#pragma kernel Two\n#pragma multi_compile _ KIT_WET', { place: () => null, world, materials: [], macros: [] });
  assert.deepEqual(kernels.map((p) => [p.pass, p.forms.length]), [['One', 2], ['Two', 2]]);
});
