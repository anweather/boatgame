import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, existsSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { onlyText, viewNames, notTaken, paceAside, detailMeant } from './views.mjs';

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

test("a take sets the machine's kept pace aside while it runs and puts it back, and asks for the detail it means (T59)", async () => {
  const saves = mkdtempSync(path.join(tmpdir(), 'saves-'));
  writeFileSync(path.join(saves, 'pace.json'), '{"dayMinutes":5}');
  let during = null;
  await paceAside(saves, () => { during = existsSync(path.join(saves, 'pace.json')); });
  assert.equal(during, false);
  assert.equal(readFileSync(path.join(saves, 'pace.json'), 'utf8'), '{"dayMinutes":5}');
  await assert.rejects(paceAside(saves, () => { throw new Error('the game crashed'); }));
  assert.ok(existsSync(path.join(saves, 'pace.json')));
  assert.equal(detailMeant, 1);
});
