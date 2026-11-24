// The guard of the docs' paths (T77, tools/work/doc-paths.mjs): every doc path and link the live files name is there, and one spoiled link fails.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { missing, missingHere, linkedDocs } from './doc-paths.mjs';

test('every doc path and link the repository names is a file or folder that is there', () => {
  assert.deepEqual(missingHere(), []);
});

test('a spoiled path and a spoiled link fail; one read from the file\'s folder, an old place and a web link do not', () => {
  const there = new Set(['docs/design/GLOSSARY.md', 'docs/work/HANDOFF.md', 'unity/docs/sky-and-light.md']);
  const read = (f) => ({
    'CLAUDE.md': 'see docs/design/GLOSSARY.md and docs/design/GLOSARY.md, and the old docs/backlog/LOG.md',
    'docs/work/RULINGS.md': 'the [handoff](HANDOFF.md), the [map](../READ.md) and [the site](https://example.com/a.md)',
    'unity/CLAUDE.md': 'docs/sky-and-light.md',
  })[f];
  const gone = missing({ files: ['CLAUDE.md', 'docs/work/RULINGS.md', 'unity/CLAUDE.md'], read, exists: (p) => there.has(p) });
  assert.deepEqual(gone, ['CLAUDE.md:1: docs/design/GLOSARY.md', 'docs/work/RULINGS.md:1: docs/READ.md']);
});

test('the history keeps the paths of its day', () => {
  const read = () => 'docs/old.md';
  assert.deepEqual(missing({ files: ['docs/design/studies/a.md', 'docs/play/2026-11-17.md', 'docs/work/kickoff.md'], read, exists: () => false }), []);
});

test('a relative link is read from its own folder', () => {
  assert.deepEqual(linkedDocs('docs/design/adr/0001.md', 'see [the index](../DECISIONS.md#top)').map((l) => l.path), ['docs/design/DECISIONS.md']);
});
