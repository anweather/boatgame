// The release's notes: one list and what is under both, never the lines meant for the user, never another version's.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { lists, notesFile, notesFor, notesFrom } from './release-notes.mjs';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const made = '# Boat 0.0.14: notes\n\nFor the user: private\n\n<!-- A -->\nas it is\n<!-- /A -->\n<!-- B -->\nall new\n<!-- /B -->\n<!-- both -->\nthe keys\n<!-- /both -->\n';

test('one list, then what is under both, and nothing said to the user', () => {
  assert.equal(notesFrom(made, '0.0.14', 'A'), 'as it is\n\nthe keys\n');
  assert.equal(notesFrom(made, '0.0.14', 'B'), 'all new\n\nthe keys\n');
});

test('no list, another version or a missing part is refused by name', () => {
  assert.throws(() => notesFrom(made, '0.0.14', undefined), /--list A/);
  assert.throws(() => notesFrom(made, '0.0.15', 'A'), /written for 0\.0\.14, and this release is 0\.0\.15/);
  assert.throws(() => notesFrom(made.replace('<!-- /B -->', ''), '0.0.14', 'B'), /no part B/);
});

test('the notes in the repository give both lists, with no task, switch, path or private word in them', () => {
  const version = /^# Boat (\S+?):/m.exec(readFileSync(path.join(root, notesFile), 'utf8'))[1];
  for (const list of lists) {
    const notes = notesFor(root, version, list);
    assert.doesNotMatch(notes, /#\d{2,}|\b[BCGHIKLMTWX]\d{2,3}\b/, 'no task');
    assert.doesNotMatch(notes, /(^|\s)`?-[a-z]+-[a-z]+/m, 'no switch');
    assert.doesNotMatch(notes, /C:\\Users|\/Users\/|@[a-z]+\.[a-z]+|<!--|For the user/i, 'nothing private');
  }
});
