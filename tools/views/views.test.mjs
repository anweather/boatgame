import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { onlyText, viewNames, notTaken, detailMeant, cloudsMeant, gameArgs } from './views.mjs';

test('a views file cut to the views named, its comments kept, and its names read', () => {
  const text = '# a comment\na 12 sea:300,2 out 0 60 - - -\nb 12 sea:300,2 out 0 60 - - -\n\nc 6 deck bow 0 70 rock=1 mast -\n';
  assert.equal(onlyText(text, null), text);
  assert.equal(onlyText(text, ['b', 'c']), '# a comment\nb 12 sea:300,2 out 0 60 - - -\n\nc 6 deck bow 0 70 rock=1 mast -\n\n');
  assert.deepEqual(viewNames(text), ['a', 'b', 'c']);
});

test('a view counts as taken only with all its pictures, one of three rocking pictures is not enough (T59)', () => {
  const folder = mkdtempSync(path.join(tmpdir(), 'views-'));
  writeFileSync(path.join(folder, 'pictures.json'), JSON.stringify([{ view: 'rock', file: 'rock-1.png' }, { view: 'rock', file: 'rock-2.png' }, { view: 'plain', file: 'plain.png' }]));
  for (const f of ['rock-1.png', 'plain.png']) writeFileSync(path.join(folder, f), '');
  assert.deepEqual(notTaken(folder, ['rock', 'plain', 'gone']), [{ view: 'rock', why: 'no rock-2.png' }, { view: 'gone', why: 'no picture in pictures.json' }]);
});

test("a take asks for the seed's weather without the story's rules, unless told or given its own", () => {
  assert.deepEqual(gameArgs(), ['-fair-minutes', '0', '-fog-days', '1', '-showers', '0']);
  assert.deepEqual(gameArgs(['-force-d3d11', '-fog-days', '3']), ['-force-d3d11', '-fog-days', '3', '-fair-minutes', '0', '-showers', '0']);
  assert.deepEqual(gameArgs(['-people'], true), ['-people']);
});

test('a take asks for the detail it means (T59), and on the Mac for the light clouds its player gets (D65)', () => {
  assert.equal(detailMeant, 1);
  assert.deepEqual(cloudsMeant('darwin'), ['-clouds-light']);
  assert.deepEqual(cloudsMeant('win32'), []);
});
