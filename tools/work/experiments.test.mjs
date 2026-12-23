// The experiments' board file (tools/work/experiments.mjs): one experiment answered or tagged in place, the file's format kept byte for byte, and the list filtered by where, status and tag.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { answer, boardText, main, pick, tag } from './experiments.mjs';

const rows = () => [
  { issue: 1102, theme: 'water', question: 'mid waves?', where: 'outside', batch: 'sea', status: 'done', verdict: "Don't", result: 'none missing', path: 'docs/research/experiments/1102-mid-waves/README.md' },
  { issue: 1176, theme: 'sky', question: 'a green flash?', where: 'unity', batch: 'sky', status: 'queued', verdict: '', result: '', path: '' },
  { issue: 1180, theme: 'play', question: 'do players see it?', where: 'players', batch: 'play', status: 'queued', verdict: '', result: '', path: '' },
];

function board(list = rows()) {
  const dir = mkdtempSync(path.join(tmpdir(), 'boat-experiments-'));
  const file = path.join(dir, 'board.json');
  writeFileSync(file, JSON.stringify(list, null, 1));
  return { dir, file, done: () => rmSync(dir, { recursive: true, force: true }) };
}

test('set marks one experiment answered and keeps the file indented by 1 with no final newline, its keys in order', () => {
  const b = board();
  try {
    const said = [];
    const code = main(['set', '1176', '--verdict', 'Take it', '--result', 'A green rim shows in dry air.', '--path', 'docs\\research\\experiments\\1176-green-flash\\README.md', '--board', b.file], { log: (l) => said.push(l) });
    assert.equal(code, 0);
    const text = readFileSync(b.file, 'utf8');
    const want = rows();
    Object.assign(want[1], { status: 'answered', verdict: 'Take it', result: 'A green rim shows in dry air.', path: 'docs/research/experiments/1176-green-flash/README.md' });
    assert.equal(text, JSON.stringify(want, null, 1));
    assert.ok(!text.endsWith('\n'));
    assert.deepEqual(Object.keys(JSON.parse(text)[1]), Object.keys(rows()[1]));
    assert.match(said[0], /^#1176 {2}answered/);
  } finally { b.done(); }
});

test('set refuses an unknown issue or a missing verdict, result or path, and leaves the file alone', () => {
  const b = board();
  try {
    const before = readFileSync(b.file, 'utf8');
    assert.throws(() => main(['set', '9999', '--verdict', 'x', '--result', 'y', '--path', 'z', '--board', b.file], { log: () => {} }), /no experiment #9999/);
    assert.throws(() => main(['set', '1176', '--verdict', 'x', '--path', 'z', '--board', b.file], { log: () => {} }), /--result is needed/);
    assert.throws(() => answer(rows(), 1176, { verdict: 'x', result: 'y' }), /--path is needed/);
    assert.equal(readFileSync(b.file, 'utf8'), before);
  } finally { b.done(); }
});

test('list filters by where and by status, and refuses a value it does not know', () => {
  assert.deepEqual(pick(rows(), { status: 'queued' }).map((r) => r.issue), [1176, 1180]);
  assert.deepEqual(pick(rows(), { where: 'players', status: 'queued' }).map((r) => r.issue), [1180]);
  assert.deepEqual(pick(rows(), {}).length, 3);
  assert.throws(() => pick(rows(), { where: 'moon' }), /--where is one of/);
  assert.throws(() => pick(rows(), { status: 'maybe' }), /--status is one of/);
  const b = board();
  try {
    const said = [];
    assert.equal(main(['list', '--where', 'outside', '--board', b.file], { log: (l) => said.push(l) }), 0);
    assert.equal(said.length, 2);
    assert.match(said[0], /^#1102 +done +outside +water +Don't +mid waves\?$/);
    assert.equal(said[1], '1 of 3 experiments');
  } finally { b.done(); }
});

test('the board is read relative to the folder it is run from by default', () => {
  const b = board();
  try {
    const nested = path.join(b.dir, 'docs', 'research', 'experiments');
    mkdirSync(nested, { recursive: true });
    writeFileSync(path.join(nested, 'board.json'), boardText(rows()));
    const said = [];
    assert.equal(main(['list', '--status', 'done'], { log: (l) => said.push(l), cwd: b.dir }), 0);
    assert.equal(said.at(-1), '1 of 3 experiments');
  } finally { b.done(); }
});

test('tag sets one to three known tags in place, keeps them through set, and lists by tag', () => {
  const b = board();
  try {
    const onto = path.join(b.dir, 'docs', 'research');
    mkdirSync(onto, { recursive: true });
    writeFileSync(path.join(onto, 'ontology.json'), JSON.stringify({ levels: [], areas: [{ id: 'sky', tags: [{ id: 'low-sun' }, { id: 'halos' }] }] }));
    const said = [];
    assert.equal(main(['tag', '1176', 'low-sun, halos', '--board', b.file], { log: (l) => said.push(l), cwd: b.dir }), 0);
    assert.match(said[0], /\[low-sun, halos\]$/);
    main(['set', '1176', '--verdict', 'Take it', '--result', 'r', '--path', 'p', '--board', b.file], { log: () => {} });
    const text = readFileSync(b.file, 'utf8');
    assert.ok(!text.endsWith('\n'));
    const row = JSON.parse(text)[1];
    assert.deepEqual(row.tags, ['low-sun', 'halos']);
    assert.deepEqual(Object.keys(row), [...Object.keys(rows()[1]), 'tags']);
    assert.deepEqual(pick(JSON.parse(text), { tag: 'halos' }).map((r) => r.issue), [1176]);
  } finally { b.done(); }
});

test('tag refuses no tag, a tag not in the ontology and more than three', () => {
  const known = new Set(['a', 'b', 'c', 'd']);
  assert.throws(() => tag(rows(), 1176, '', known), /has no tag/);
  assert.throws(() => tag(rows(), 1176, 'a,tides', known), /names the tag "tides"/);
  assert.throws(() => tag(rows(), 1176, 'a,b,c,d', known), /has 4 tags/);
  assert.throws(() => tag(rows(), 9999, 'a', known), /no experiment #9999/);
  assert.deepEqual(tag(rows(), 1176, 'a,b', known).tags, ['a', 'b']);
});
