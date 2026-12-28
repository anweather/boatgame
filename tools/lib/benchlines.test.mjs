import { test } from 'node:test';
import assert from 'node:assert/strict';
import path from 'node:path';
import { gameTimed, waitedIn, readLines, judgeLines, linesFile, linesFrom, sayLine } from './benchlines.mjs';

const kept = readLines('# the frame rate lines\n# size 2560x1440\naboard-fair 236\nfair-sea   191\n');

test('a view at its line passes, one 10% under fails, one with no line is named', () => {
  assert.equal(kept.size, '2560x1440');
  assert.deepEqual(kept.views, { 'aboard-fair': 236, 'fair-sea': 191 });
  const held = judgeLines({ 'aboard-fair': 236, 'fair-sea': 180, 'new-view': 99 }, kept);
  assert.equal(held.failed.length, 0);
  assert.deepEqual(held.unlined, ['new-view']);
  const raised = readLines('aboard-fair 262.2\nfair-sea 191\n');
  const r = judgeLines({ 'aboard-fair': 236, 'fair-sea': 191 }, raised);
  assert.deepEqual(r.failed.map((x) => x.view), ['aboard-fair']);
  assert.match(sayLine(r.failed[0]), /^FAIL aboard-fair: 236 fps against its line 262 \(10\.0% under/);
});

test('a slow slide fails against the line though each night is within 7% of the last', () => {
  let fps = 236;
  for (let night = 0; night < 5; night++) fps *= 0.95;
  assert.equal(judgeLines({ 'aboard-fair': fps }, kept).failed.length, 1);
});

test('the lines are the median of three runs', () => {
  assert.deepEqual(linesFrom([{ a: 100, b: 10 }, { a: 120, b: 30 }, { a: 90, b: 20 }]), { a: 100, b: 20 });
});

test('a view with a kept line and no row in the table is not measured and fails; with -bench-views only those asked are expected (T59)', async () => {
  const { expectedViews } = await import('./benchlines.mjs');
  const r = judgeLines({ 'aboard-fair': 236 }, kept);
  assert.deepEqual(r.missing, ['fair-sea']);
  assert.deepEqual(expectedViews(kept, ['-bench-views', 'aboard-fair']), ['aboard-fair']);
  assert.deepEqual(judgeLines({ 'aboard-fair': 236 }, kept, undefined, expectedViews(kept, ['-bench-views', 'aboard-fair'])).missing, []);
  assert.deepEqual(expectedViews(kept, []), ['aboard-fair', 'fair-sea']);
});

test('--rounds 3 runs three rounds into numbered tables and the view is judged by their median (T62)', async () => {
  const { roundsAsked, roundFiles } = await import('./benchlines.mjs');
  const a = roundsAsked(['2560', '1440', 'x.csv', '-bench-views', 'fair-sea', '--rounds', '3']);
  assert.equal(a.rounds, 3);
  assert.deepEqual(a.args, ['2560', '1440', 'x.csv', '-bench-views', 'fair-sea']);
  assert.deepEqual(roundsAsked(['2560']), { rounds: 1, args: ['2560'] });
  assert.ok(roundsAsked(['--rounds', 'two']).error);
  assert.deepEqual(roundFiles('b/head.csv', 3), ['b/head-1.csv', 'b/head-2.csv', 'b/head-3.csv']);
  assert.deepEqual(roundFiles('b/head.csv', 1), ['b/head.csv']);
  const median = linesFrom([{ 'fair-sea': 100 }, { 'fair-sea': 80 }, { 'fair-sea': 97 }]);
  const lined = readLines('# size 2560x1440\nfair-sea 100\n');
  assert.equal(judgeLines(median, lined).failed.length, 0);
  assert.equal(judgeLines({ 'fair-sea': 80 }, lined).failed.length, 1, 'one slow round alone would fail');
});

test('each machine judges against its own kept lines: the Mac its bench-lines.mac.txt, the PC bench-lines.txt (T68)', () => {
  assert.equal(path.basename(linesFile('/repo', 'darwin')), 'bench-lines.mac.txt');
  assert.equal(path.basename(linesFile('/repo', 'win32')), 'bench-lines.txt');
  assert.equal(path.dirname(linesFile('/repo', 'darwin')), path.join('/repo', 'tools', 'measure'));
});

test('a table and the kept lines say which game they are of', () => {
  assert.equal(gameTimed('# a card, a processor, 2560x1440, Direct3D11, 6000.3, the game as played\nview,fps\n'), 'the game as played');
  assert.equal(gameTimed('# a card, 2560x1440, Direct3D11, 6000.3, the game as played without -people\n'), 'the game as played without -people');
  assert.equal(gameTimed('# a card, 2560x1440, Direct3D11, 6000.3\nview,fps\n'), null);
  assert.equal(readLines('# size 2560x1440\nisland 200').game, 'the game of before');
  assert.equal(readLines('# game: the game as played\nisland 200').game, 'the game as played');
});

test('a table says whether it waited until the game was done with loading, and kept lines say so too', () => {
  assert.equal(waitedIn("# a card\n# waited 23 s before the first view, until the game's workers were quiet\nview,fps\n"), "waited 23 s before the first view, until the game's workers were quiet");
  assert.equal(waitedIn('# a card\nview,fps\n'), null);
  assert.equal(readLines('# size 2560x1440\nisland 200').waited, false);
  assert.equal(readLines('# size 2560x1440\n# waited: timed once the game was done with loading\nisland 200').waited, true);
});
