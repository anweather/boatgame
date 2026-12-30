// Two passes of the shaders' recording joined (tools/lib/forms-joined.mjs): no state twice, the plain game's chapters first, what only the new switches ask for last, numbers past what JavaScript holds kept to the digit.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { joined, read, statesIn, without, written } from './forms-joined.mjs';

const state = (layout) => `{"vertexLayout": ${layout}, "renderPass": 5209254735697579019, "renderState": 15649462741326987297, "depthBias": 0.0}`;
const variant = (words, ...layouts) => `{"first": {"Hash": "1234567890"}, "second": {"shaderName": "Boat/Sky", "shaderAssetGUID": "aa", "shaderAssetLocalIdentifierInFile": 4800000, "keywordNames": "${words}", "subShaderIndex": 0, "passIndex": 0, "graphicsStateInfoSet": [${layouts.map(state).join(', ')}]}}`;
const file = (...variants) => `{"m_Version": 0, "m_VariantInfoMap": [${variants.join(', ')}], "m_VertexLayoutInfoMap": [{"first": 17772206260545142496, "second": {"scale": 1.0}}, {"first": 7, "second": {"scale": [0.5, -2]}}], "m_RenderPassInfoMap": [{"first": 5209254735697579019, "second": {}}]}`;
const big = '17772206260545142496', list = (...words) => `# head\n${words.map((w) => `Boat/Sky | FORWARDLIT | ${w} | kept`).join('\n')}\n`;

test('a file read and written says the same numbers', () => {
  const back = written(read(file(variant('A', big))));
  assert.match(back, /"vertexLayout": 17772206260545142496,/);
  assert.match(back, /"depthBias": 0\.0/);
  assert.match(back, /"Hash": "1234567890"/);
  assert.deepEqual(read(back), read(file(variant('A', big))));
});

test('a later chapter holds only the states no earlier one has, and only what those ask for', () => {
  const had = new Map(), first = without(read(file(variant('A B', big))), had), then = without(read(file(variant('B A', big, 7), variant('C', 7))), had);
  assert.deepEqual([statesIn(first), statesIn(then)], [1, 2]);
  assert.deepEqual(then.m_VertexLayoutInfoMap.map((e) => e.first), ['#7']);
  assert.deepEqual(without(read(file(variant('A B', 7))), had).m_VariantInfoMap, []);
});

test('a form with no states, as Direct3D 11 has them, is kept once', () => {
  const had = new Map();
  assert.equal(without(read(file(variant('A'))), had).m_VariantInfoMap.length, 1);
  assert.equal(without(read(file(variant('A'))), had).m_VariantInfoMap.length, 0);
});

test('the second pass comes after all of the first, with what it alone has', () => {
  const plain = [{ file: '01-home', states: file(variant('A', big)), list: list('A') }, { file: '09-city', states: file(variant('A', big), variant('B', 7)), list: list('A', 'B') }];
  const fresh = [{ file: '01-home', states: file(variant('A', big), variant('A HIGH', big)), list: list('A', 'A HIGH') }, { file: '09-city', states: file(variant('B', 7)), list: list('B') }];
  const all = joined(plain, fresh);
  assert.deepEqual(all.map((c) => [c.file, c.forms, c.made]), [['01-home', 1, 1], ['09-city', 1, 1], ['21-home-new', 1, 1]]);
  assert.deepEqual([...all.map((c) => c.file)].sort(), all.map((c) => c.file));
  assert.equal(all[2].list.split('\n').filter((l) => l && !l.startsWith('#')).join(), 'Boat/Sky | FORWARDLIT | A HIGH | kept');
  assert.match(all[1].list, /\| A \| kept/, 'a chapter of the plain game says all it met');
});

test('what the cities in scenes of their own ask for besides lies in one file, the last', () => {
  const plain = [{ file: '01-home', states: file(variant('A', big)), list: list('A') }];
  const all = joined(plain, plain, [{ file: 'stilt:26', states: file(variant('A', big, 7), variant('S', 7)), list: list('A', 'S') }, { file: 'caps:12', states: file(variant('S', 7), variant('C', big)), list: list('S', 'C') }]);
  assert.deepEqual(all.map((c) => [c.file, c.forms, c.made, Boolean(c.states)]), [['01-home', 1, 1, true], ['stilt:26', 2, 2, false], ['caps:12', 1, 1, false], ['40-scenes', 3, 3, true]]);
  assert.deepEqual(read(all[3].states).m_VertexLayoutInfoMap.map((e) => e.first).sort(), [`#${big}`, '#7'].sort());
  assert.match(all[3].list, /\| S \| kept\nBoat\/Sky \| FORWARDLIT \| C \| kept/);
});
