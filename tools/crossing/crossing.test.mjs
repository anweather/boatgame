// The plain files that run in the browser: each on the list turned and its numbers held against .NET's (three minutes; left out, and said so, where there is no .NET 8); every plain file on one list; a number apart told from a number the same.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { hasNet } from '../rule-page/dotnet.mjs';
import { CannotFile, CrossesFile, crossingFindings, listText, namesIn } from '../work/rules/crossing.mjs';
import { apart, held, held64, root } from './crossing.mjs';

const skip = hasNet() ? false : 'no .NET 8 on this machine: what runs in the browser is not held against the game';
const bits = (...v) => [...new Int32Array(new Float32Array(v).buffer)];

test('every file on the list runs in the browser and answers as .NET does', { skip, timeout: 600000 }, async () => {
  const listed = namesIn(readFileSync(join(root, CrossesFile), 'utf8')), rows = await held([...listed]), good = held64(rows, listed);
  assert.deepEqual(rows.filter((r) => !good.includes(r)).map((r) => `${r.file}: ${r.refused[0] ?? r.wrong[0]}`), []);
  assert.ok(rows.reduce((n, r) => n + r.numbers, 0) > 15000, 'the questions have grown few: the trials are not being made');
});

test('a number is the same to the bit, or near where a sine of the machine\'s own is in it', () => {
  assert.equal(apart(bits(1, 0.1, NaN), [1, Math.fround(0.1), NaN], false), null);
  assert.match(apart(bits(1, 0.1), [1, 0.1000001], false), /number 1/);
  assert.equal(apart(bits(1, 0.1), [1, 0.1000001], true), null);
  assert.match(apart(bits(1, 0.1), [1, 0.2], true), /number 1/);
  assert.match(apart(bits(1), [1, 2], true), /2 numbers, .NET 1/);
});

test("an ARM processor's cast of a number too large is no fault of a listed file, for the numbers are held where the players' are, on x64", () => {
  const rows = [{ file: 'a', refused: [], wrong: [] }, { file: 'b', refused: [], wrong: ['b: number 0 is 0, .NET 32767'] }, { file: 'c', refused: ['c:1 a new call'], wrong: [] }], names = (l) => l.map((r) => r.file).join('');
  assert.equal(names(held64(rows, new Set(['b', 'c']), true)), 'ab');
  assert.equal(names(held64(rows, new Set(['c']), true)), 'a');
  assert.equal(names(held64(rows, new Set(['b', 'c']), false)), 'a');
});

test('a new plain file is on a list, one that cannot has its reason, and nothing gone stays', () => {
  const S = 'unity/Assets/Boat/Scripts/', lists = { crosses: '# head\nLife/A.cs\n', cannot: 'Life/B.cs reads a file\n', notYet: 'Life/C.cs\n' }, plain = ['Life/A.cs', 'Life/B.cs', 'Life/C.cs'].map((f) => S + f);
  assert.deepEqual(crossingFindings(plain, lists).errors, []);
  assert.match(crossingFindings([...plain, S + 'Life/New.cs'], lists).errors[0], /New\.cs is a new plain file .*--add Life\/New\.cs/);
  assert.match(crossingFindings(plain, { ...lists, cannot: 'Life/B.cs\n' }).errors[0], /no reason/);
  assert.match(crossingFindings(plain.slice(1), lists).errors[0], /no plain file any more/);
  assert.equal(listText('# head\nx\n', ['b', 'a', 'a']), '# head\na\nb\n');
  assert.equal(CannotFile, 'tools/crossing/cannot.txt');
});
