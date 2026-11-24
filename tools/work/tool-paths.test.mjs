// The guard of the tools' paths (T76, tools/work/tool-paths.mjs): every tool's path the live files name is there, and one spoiled path fails.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { missing, missingHere, namedPaths } from './tool-paths.mjs';

test('every tool path the repository names is a file or folder that is there', () => {
  assert.deepEqual(missingHere(), []);
});

test('a spoiled path fails, and a glob, a placeholder and a made folder do not', () => {
  const text = 'run node tools/work/lint.mjs, then tools/work/lnt.mjs; tools/views/*/*-views.txt, tools/<name>.mjs, tools/atlas/out/world.json';
  const there = new Set(['tools/work/lint.mjs', 'tools/views']);
  const gone = missing({ files: ['CLAUDE.md'], read: () => text, exists: (p) => there.has(p) });
  assert.deepEqual(gone, ['CLAUDE.md:1: tools/work/lnt.mjs']);
});

test('the history keeps the paths of its day', () => {
  const read = () => 'tools/old.mjs';
  assert.deepEqual(missing({ files: ['docs/backlog/LOG.md', 'docs/studies/a.md', 'docs/backlog/B01-a.md'], read, exists: () => false, done: new Set(['B01']) }), []);
  assert.equal(missing({ files: ['docs/backlog/B02-a.md'], read, exists: () => false, done: new Set(['B01']) }).length, 1);
});

test('a path is read to its end, without the sentence after it', () => {
  assert.deepEqual(namedPaths('see tools/check/tour.txt. And ../tools/make/net.mjs.').map((p) => p.path), ['tools/check/tour.txt', 'tools/make/net.mjs']);
});
