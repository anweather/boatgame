// The recorded shaders' forms against what a scene can ask for, and a run's log read (tools/lib/firstmet.mjs).
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { test } from 'node:test';
import { root } from './machine.mjs';
import { askedBy, compared, metaFor, newSwitches, readForms, recordedChapters, saidWhen, startIn, stopsIn, told, visitIn } from './firstmet.mjs';

const forms = readForms('# WindowsPlayer-Direct3D11, 01-home\nBoat/Land | FORWARDLIT | A B | kept\nBoat/Land | FORWARDLIT | - | kept\nBoat/Land | SHADOWCASTER | - | heard\nBoat/Land | FORWARDLIT | GONE | kept\n');
const v = (pass, on) => ({ pass, on, declared: ['A', 'B', 'C'], whole: true });

test('a form in no list, a keyword never on, a pass Unity did not keep and a form the shader has no more are each named', () => {
  const c = compared('Boat/Land', [v('ForwardLit', []), v('ForwardLit', ['B', 'A']), v('ForwardLit', ['C']), v('ShadowCaster', [])], forms);
  assert.deepEqual(c.lacking.map((l) => [l.pass, l.forms, l.words, l.heard]), [['FORWARDLIT', ['Boat/Land | FORWARDLIT | C'], ['C'], 0], ['SHADOWCASTER', ['Boat/Land | SHADOWCASTER | -'], [], 1]]);
  assert.deepEqual(c.stale.map((s) => s.on), [['GONE']]);
  const said = told(c, true).join('\n');
  assert.match(said, /FORWARDLIT: 1 of 3 forms not recorded; never on: C/);
  assert.match(said, /SHADOWCASTER: recorded in no form; 1 drawn in the recording but not kept by Unity/);
  assert.match(said, /record again: Boat\/Land \| FORWARDLIT \| GONE/);
  assert.match(told(compared('Boat/Sea', [v('Sea', [])], forms))[0], /Boat\/Sea: in no list \(1 forms/);
});

test('a form is not gone for a word another shader declares, for a pass with no name or for a shader of no program at all', () => {
  const said = readForms('Boat/Sky | <UNNAMED PASS 0> | A | kept\nBoat/Sky | <UNNAMED PASS 4> | ELSEWHERE | kept\nBoat/Mask | MASK | - | kept\nBoat/Sky | <UNNAMED PASS 0> | GONE | kept\n'), words = new Set(['A', 'ELSEWHERE']);
  const sky = compared('Boat/Sky', [{ pass: 'pass 1', on: ['A'], declared: ['A'], whole: true }], said, words);
  assert.deepEqual(sky.stale.map((s) => s.on), [['GONE']]);
  assert.deepEqual(sky.lacking, []);
  assert.deepEqual(compared('Boat/Mask', [], said, words).stale, []);
});

test('a scene asks for the shaders its materials wear, through prefabs, and those the code names', () => {
  const g = (n) => String(n).repeat(32), files = { 'a.unity': `guid: ${g(1)}\nguid: ${g(9)}`, 'b.prefab': `guid: ${g(2)}`, 'c.mat': `m_Shader: {guid: ${g(3)}}` };
  const byGuid = new Map([[g(1), 'b.prefab'], [g(2), 'c.mat'], [g(3), 'Land.shader'], [g(4), 'Unasked.shader']]);
  assert.deepEqual(askedBy(['a.unity'], { text: (f) => files[f], byGuid, shaderNames: ['Named.shader'] }), ['Land.shader', 'Named.shader']);
});

test('the stops and the start are read from a log', () => {
  const log = 'START one can move 68.6 s after the click: the engine 3\nSTOP 1360 ms, 412 s after the start, at (1, 2, 3) x\nWARM\nSTOP 830 ms, 414 s after the start, y\n';
  const s = stopsIn(log);
  assert.deepEqual([s.count, s.all, s.longest, startIn(log)], [2, 2190, 1360, 68.6]);
  assert.deepEqual([stopsIn('').longest, startIn('')], [0, null]);
});

test('a kept file has a guid of its own that stays', () => {
  assert.match(metaFor('a/b.graphicsstate'), /^fileFormatVersion: 2\nguid: [0-9a-f]{32}\nDefaultImporter:/);
  assert.match(metaFor('a/b'), /folderAsset: yes/);
  assert.notEqual(metaFor('a/b.forms.txt'), metaFor('a/c.forms.txt'));
});

test('each stop of a visit is told with what was being done, where, and how much of it was drawing', () => {
  const stop = (ms, at, render) => `STOP ${ms} ms, ${at} s after the start, at (1, 2, 3) at hour 6.5 {before:${ms}.1_steps:8_render:${render}[Hull.FixedUpdate:9.0]}; not looked at what was new`;
  const log = ['START one can move 79.2 s after the click: the engine 54.2', stop(300, 20, 210.5), 'PASSAGE jumped to (1, 2)', stop(1500, 40, 1400.0)].join('\n');
  const v = visitIn(log);
  assert.equal(v.moves, 79.2);
  assert.deepEqual(v.stops.map((s) => [s.ms, s.at, s.where, s.render, s.during]), [[300, 20, '1, 2, 3', 210.5, 'before it began'], [1500, 40, '1, 2, 3', 1400, 'jumped to (1, 2)']]);
  const said = saidWhen('38.7 s, 546.00 1.60 877.36: begins\n39.0 s, 1.00 1.60 2.00 swimming: go d:0,-14\n');
  assert.deepEqual(said, [{ at: 38.7, words: 'begins' }, { at: 39, words: 'go d:0,-14' }]);
  assert.deepEqual(visitIn(log, { said }).stops.map((s) => s.during), ['before it began', 'go d:0,-14']);
});

test('what is recorded when no chapter is named is chapters the game has, in its own order, the ice and a city among them', () => {
  const chapters = [...readFileSync(path.join(root, 'unity/Assets/Boat/Scripts/Measure/FormChapters.cs'), 'utf8').matchAll(/new FormChapter\((?:"([^"]+)"|(\w+)),([^\n]*)/g)].map((m) => ({ name: m[1] ?? m[2].toLowerCase(), views: m[3] }));
  assert.deepEqual(chapters.map((c) => c.name).filter((n) => recordedChapters.includes(n)), recordedChapters);
  assert.match(chapters.find((c) => c.name === 'places').views, /"ice-wall"/);
});

test('each switch of the second pass is one the game knows', () => {
  const known = readFileSync(path.join(root, 'unity/Assets/Boat/Scripts/World/CommandLine.cs'), 'utf8');
  assert.deepEqual(newSwitches.filter((s) => !known.includes(`new("${s}",`)), []);
});
