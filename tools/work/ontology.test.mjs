// The research's ontology kept true (T162): every note and board entry tagged from docs/research/ontology.json, and every tag's evidence there.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { boardFile, evidencePath, faults, noteTags, notesFolder, ontologyFile } from './ontology.mjs';

const repo = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');

test('the repository\'s notes, board and ontology have no faults', () => {
  assert.deepEqual(faults(repo), []);
});

function world({ noteTagsLine = '- **Tags:** waves', boardTags = ['waves'], evidence = ['water-a.md', '#1102'] } = {}) {
  const dir = mkdtempSync(path.join(tmpdir(), 'boat-ontology-'));
  mkdirSync(path.join(dir, notesFolder), { recursive: true });
  mkdirSync(path.dirname(path.join(dir, boardFile)), { recursive: true });
  writeFileSync(path.join(dir, ontologyFile), JSON.stringify({
    levels: [0, 1, 2, 3, 4].map((level) => ({ level, word: String(level), meaning: 'm' })),
    areas: [{ id: 'water', name: 'The sea', what: 'w', tags: [{ id: 'waves', name: 'Waves', what: 'w', level: 3, why: 'y', evidence, checked: 'read' }] }],
  }));
  writeFileSync(path.join(dir, notesFolder, 'water-a.md'), `# Water: a\n\n- **Link:** https://youtu.be/x\n${noteTagsLine}\n\n## What it teaches\n`);
  writeFileSync(path.join(dir, boardFile), JSON.stringify([{ issue: 1102, theme: 'water', tags: boardTags }], null, 1));
  return { dir, done: () => rmSync(dir, { recursive: true, force: true }) };
}

test('a well-tagged world has no faults', () => {
  const w = world();
  try { assert.deepEqual(faults(w.dir), []); } finally { w.done(); }
});

test('a note with no tag, or a tag the ontology lacks, is a fault', () => {
  for (const [line, want] of [['', /note water-a\.md has no tag/], ['- **Tags:** waves, tides', /note water-a\.md names the tag "tides"/]]) {
    const w = world({ noteTagsLine: line });
    try { assert.match(faults(w.dir).join('\n'), want); } finally { w.done(); }
  }
});

test('a board entry with no tag, an unknown tag or more than three is a fault', () => {
  for (const [tags, want] of [[null, /#1102 has no tag/], [[], /#1102 has no tag/], [['tides'], /#1102 names the tag "tides"/], [['waves', 'waves', 'waves', 'waves'], /#1102 has 4 tags/]]) {
    const w = world({ boardTags: tags });
    try { assert.match(faults(w.dir).join('\n'), want); } finally { w.done(); }
  }
});

test('a tag whose evidence names a file that is not there is a fault', () => {
  const w = world({ evidence: ['water-gone.md', 'docs/nowhere.md', '#1102', 'B415'] });
  try {
    const said = faults(w.dir).join('\n');
    assert.match(said, /evidence water-gone\.md is not there/);
    assert.match(said, /evidence docs\/nowhere\.md is not there/);
    assert.doesNotMatch(said, /#1102|B415/);
  } finally { w.done(); }
});

test('a note\'s tags are read from its Tags line, and evidence is a file only when it looks like one', () => {
  assert.deepEqual(noteTags('# T\n\n- **Tags:** waves, swell ,foam\n'), ['waves', 'swell', 'foam']);
  assert.deepEqual(noteTags('# T\n'), []);
  assert.equal(evidencePath('#1102'), null);
  assert.equal(evidencePath('B415'), null);
  assert.equal(evidencePath('water-a.md'), `${notesFolder}/water-a.md`);
  assert.equal(evidencePath('docs/work/HANDOFF.md'), 'docs/work/HANDOFF.md');
});
