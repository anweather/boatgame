// The dam's page held together (701): its places each say where one stands, its shaders have both halves and keep what a discard gives in a variable, and the rules it asks for are in the island's own C#.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { All } from './page/shaders.js';

const read = (f) => readFileSync(new URL(f, import.meta.url), 'utf8');

test('every place has a name, a key of its own and somewhere to stand', () => {
  const { round, stops } = JSON.parse(read('./stops.json'));
  assert.match(round, /Round .*20\d\d/);
  assert.equal(new Set(stops.map((s) => s.key)).size, stops.length);
  for (const s of stops) assert.ok(s.name && (s.on ?? s.eye ?? s.row), s.key);
});

test('every shader has both halves, and no discard hangs on an unkept answer', () => {
  for (const [name, { vert, frag }] of Object.entries(All)) {
    assert.match(vert, /void main\(\)/, name);
    assert.match(frag, /void main\(\)/, name);
    for (const line of frag.split('\n').filter((l) => l.includes('discard'))) assert.match(line, /if \(\w+\) discard;/, `${name}: ${line}`);
  }
});

test('the rules the page asks for are in the island\'s own C#', () => {
  const asked = [...read('./make.mjs').matchAll(/'(Dam\w+):([^']+)'/g)];
  assert.equal(asked.length, 3);
  for (const [, type, members] of asked) {
    const text = read(`../../unity/Assets/Boat/Scripts/DamIsle/${type}.cs`);
    for (const m of members.split(',').filter((v) => !v.startsWith('new'))) assert.ok(new RegExp(`\\b${m}\\b`).test(text), `${type}.${m}`);
  }
});
