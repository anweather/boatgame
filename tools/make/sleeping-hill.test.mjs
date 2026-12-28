import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { dirname, join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { asked } from './sleeping-hill.mjs';

const tool = join(dirname(fileURLToPath(import.meta.url)), 'sleeping-hill.mjs');

test('each beginning asks the city\'s own tool for what it needs', () => {
  assert.deepEqual(asked(['beach', 'play', 'there']), ['--ways', 'play', 'there', '--', '-sleeping-hill', 'beach']);
  assert.deepEqual(asked(['cove', '--near', 'play', 'there', '--', '-fps']), ['--river', 'play', 'there', '--', '-sleeping-hill', 'near', '-fps']);
  assert.deepEqual(asked(['beach', '--near', 'flags']), ['--ways', 'flags', '--', '-sleeping-hill', 'near-beach']);
  assert.equal(asked(['hill', 'flags']), null);
  assert.equal(asked(['city', 'play']), null);
});

test('the flags are the game\'s, the hill\'s among them', () => {
  const said = spawnSync('node', [tool, 'cave', 'flags'], { encoding: 'utf8' });
  assert.equal(said.status, 0, said.stderr);
  assert.match(said.stdout, /-hollow-ways .*-sleeping-hill/);
});
