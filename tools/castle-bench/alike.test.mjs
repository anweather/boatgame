// The leaf shader's own form for the castle island's garden (#1823, CUT_GARDEN) leaves every other form as it is: each pass with the garden's lines taken out reads, once its words are settled, the same with and without the garden's form in the file.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const file = fileURLToPath(new URL('../../unity/Assets/Boat/Scripts/Look/Shaders/CutLeaf.shader', import.meta.url));

export function settled(text, words) {
  const kept = [], open = [];
  for (const line of text.split('\n')) {
    const said = line.trim(), on = open.every((o) => o.on);
    if (/^#if/.test(said)) {
      const known = /CUT_(STOOD|PALM|GARDEN|CROWNED)/.test(said);
      if (known) {
        const asked = said.replace(/^#ifdef (\w+)/, 'defined($1)').replace(/^#ifndef (\w+)/, '!defined($1)').replace(/^#if /, '').replace(/defined\((\w+)\)/g, (_, w) => String(words.has(w)));
        open.push({ known, on: Function(`return ${asked}`)() });
        continue;
      }
      open.push({ known, on: true });
    } else if (/^#else/.test(said) && open.at(-1).known) {
      open.at(-1).on = !open.at(-1).on;
      continue;
    } else if (/^#endif/.test(said) && open.pop().known) continue;
    if (!on) continue;
    const defined = said.match(/^#define (CUT_\w+)/);
    if (defined) words.add(defined[1]);
    kept.push(line);
  }
  return kept.join('\n');
}

const shader = readFileSync(file, 'utf8');

for (const word of [null, 'CUT_STOOD', 'CUT_PALM'])
  test(`${word ?? 'no word'}: nothing of the garden is in it`, () => {
    const text = settled(shader, new Set(word ? [word] : [])).replace(/^\/\/.*$|^\s*#pragma.*$/gm, '');
    assert.doesNotMatch(text, /garden/i);
    assert.match(text, /CutLit\(p, n, view, albedo, open, sun, light\.direction, input\.positionCS\)/);
  });

test('CUT_GARDEN: the garden has its own light and the stood plants\' places', () => {
  const text = settled(shader, new Set(['CUT_GARDEN']));
  assert.match(text, /GardenLit\(/);
  assert.match(text, /StructuredBuffer<float4x4> _Trees/);
  assert.doesNotMatch(text, /half3 lit = CutLit/);
});
