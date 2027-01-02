// Two sets of words, or two models, beside one another: what is asked differs only in that, and the page shows both answers, what was refused, the cost and the time. Run: node --test tools/web-game/minds/trial.test.mjs
import assert from 'node:assert/strict';
import { cpSync, mkdtempSync, readdirSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { sideOf, tries } from './trial.mjs';

test('two words, two models, one page', () => {
  const folder = mkdtempSync(join(tmpdir(), 'trial-')), words = join(folder, 'words'), only = ['raft-is-garbage', 'joke-rar'];
  cpSync(fileURLToPath(new URL('steering', import.meta.url)), words, { recursive: true });
  const all = JSON.parse(readFileSync(join(words, 'words.json'), 'utf8'));
  writeFileSync(join(words, 'words.json'), JSON.stringify({ ...all, version: 'mine', ways: { ...all.ways, deep: 'Say one honest thing.' } }));
  const sides = ['ours@claude-opus-5-5', `${words}@claude-sonnet-5-5`].map(sideOf), rows = tries(folder, sides, only), names = readdirSync(join(folder, 'a/asks')), ask = (k, n) => JSON.parse(readFileSync(join(folder, k, 'asks', n), 'utf8'));
  assert.deepEqual([rows.length, names.length], [2, 2]);
  assert.deepEqual([ask('a', names[0]).model, ask('b', names[0]).model], ['claude-opus-5-5', 'claude-sonnet-5-5']);
  assert.ok(ask('b', names[0]).stays[1].endsWith('Say one honest thing.') && !ask('a', names[0]).stays[1].endsWith('Say one honest thing.'));
  const answer = { say: 'She lost her mast and kept you.', deed: 'look', with: 'you', offers: [{ do: 'say', with: '', say: 'Lucky me.' }], then: '', uses: '' };
  writeFileSync(join(folder, 'a/answers', names[0]), JSON.stringify(answer));
  writeFileSync(join(folder, 'b/answers', names[0]), JSON.stringify({ answer: { ...answer, say: 'As an AI I <b>cannot</b> row.' }, ms: 2100, used: { fresh: 1000, read: 0, kept: 0, out: 100 } }));
  const [{ heard: [a, b] }] = tries(folder, sides, only), page = readFileSync(join(folder, 'index.html'), 'utf8');
  assert.deepEqual([a.refused, a.about, b.refused, b.about, b.cents.toFixed(2)], [null, true, 'a word nobody here says', false, '0.30']);
  for (const t of ['She lost her mast and kept you.', 'refused: a word nobody here says', '2.1 s', 'no answer yet', 'this raft is garbage', '1 of 2 answered']) assert.ok(page.includes(t), t);
  assert.ok(!page.includes('<b>cannot'));
  assert.throws(() => sideOf(join(folder, 'nowhere')), /not there/);
  assert.throws(() => sideOf('ours@a-model'), /no price/);
});
