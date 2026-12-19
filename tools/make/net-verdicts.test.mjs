// Every two-player run net.mjs knows has a verdict: a row in its verdicts table, or a block of its own named in judgedInline (#1368).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const text = readFileSync(path.join(path.dirname(fileURLToPath(import.meta.url)), 'net.mjs'), 'utf8');
const block = (from) => text.slice(text.indexOf(from), text.indexOf('\n};\n', text.indexOf(from)));
const modes = [...block('const modes = {').matchAll(/^  (\w+): \{/gm)].map((m) => m[1]);
const verdictsLine = text.split('\n').find((l) => l.startsWith('const verdicts = {'));
const verdicts = [...verdictsLine.matchAll(/(\w+): \(logs(?:, texts)?\) =>/g)].map((m) => m[1]);
const inline = JSON.parse(text.split('\n').find((l) => l.startsWith('const judgedInline = ')).replace('const judgedInline = ', '').replace(/;$/, '').replaceAll("'", '"'));

test('every mode has a verdict, in the table or judged below and named in judgedInline', () => {
  assert.ok(modes.length > 60, `modes read: ${modes.length}`);
  const none = modes.filter((m) => !verdicts.includes(m) && !inline.includes(m));
  assert.deepEqual(none, [], `modes with no verdict: ${none.join(', ')}`);
});

test('each mode named in judgedInline is judged below by a block of its own', () => {
  const judged = new Set([...text.matchAll(/mode === '(\w+)'/g)].map((m) => m[1]));
  const blockless = inline.filter((m) => m !== 'undefined' && m !== 'leave' && !judged.has(m));
  assert.deepEqual(blockless, []);
  assert.ok(text.includes('if (joinerSaves) {'), 'leave is judged by its own save and clock');
  assert.ok(text.includes('if (!r.ok && !flags.apart) code = 1;'), 'the plain run is judged by the compare');
});

test('no mode is both in the table and named in judgedInline', () => {
  assert.deepEqual(inline.filter((m) => verdicts.includes(m)), []);
});
