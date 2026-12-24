// Many files read from git in one go (git-texts.mjs): each whole, with its own bytes, one that is not there told as missing, and the reader asking for each once.
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { gitReader, gitTexts, textsTold } from './git-texts.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');

test('what git tells is cut at the bytes it counts, not at the letters, and a missing one is left out', () => {
  const told = Buffer.from('aaaa blob 6\nä\nöx\nHEAD:gone missing\nbbbb blob 0\n\ncccc blob 2\nzz\n'.replace('blob 6', `blob ${Buffer.byteLength('ä\nöx')}`));
  const texts = textsTold(told, ['one', 'HEAD:gone', 'empty', 'last']);
  assert.deepEqual([...texts], [['one', 'ä\nöx'], ['empty', ''], ['last', 'zz']]);
});

test('a file read so is the file git shows', () => {
  const specs = ['HEAD:CLAUDE.md', 'HEAD:no such file.md', 'HEAD:docs/README.md'];
  const texts = gitTexts(root, specs);
  for (const s of [specs[0], specs[2]]) assert.equal(texts.get(s), execFileSync('git', ['-C', root, 'show', s], { encoding: 'utf8', maxBuffer: 1 << 28 }));
  assert.equal(texts.has(specs[1]), false);
  assert.equal(gitTexts(root, []).size, 0);
});

test('the reader hands out what it read ahead and says what is not there', () => {
  const reader = gitReader(root);
  reader.ahead(['HEAD:CLAUDE.md', 'HEAD:CLAUDE.md', 'HEAD:nothing']);
  assert.ok(reader.text('HEAD:CLAUDE.md').startsWith('# CLAUDE.md'));
  assert.throws(() => reader.text('HEAD:nothing'), /nothing at HEAD:nothing/);
});
