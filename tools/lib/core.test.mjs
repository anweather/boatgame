// Finding dotnet for the .NET build (node --test tools): DOTNET first, then the PATH, then the usual places. And the crossing pairs run side by side, a process each, answered in order (T32).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import path from 'node:path';
import { dotnet } from './core.mjs';
import * as core from './core.mjs';

const exe = process.platform === 'win32' ? 'dotnet.exe' : 'dotnet';

test('DOTNET names it outright', () => {
  assert.equal(dotnet({ DOTNET: '/opt/x/dotnet' }, '/home/a', () => false), '/opt/x/dotnet');
});

test('else the first folder on the PATH that has it', () => {
  const has = path.join('/b', exe);
  assert.equal(dotnet({ PATH: ['/a', '/b'].join(path.delimiter) }, '/home/a', (p) => p === has), has);
});

test('else the .dotnet folder at home', () => {
  const has = path.join('/home/a', '.dotnet', exe);
  assert.equal(dotnet({ PATH: '' }, '/home/a', (p) => p === has), has);
});

test('with none anywhere it says so', () => {
  assert.throws(() => dotnet({ PATH: '' }, '/home/a', () => false), /no dotnet found/);
});

test('the crossing pairs, nine, in the one process order: the canoe sailed, paddled, then the raft, seeds 1 to 3 (T32)', () => {
  const pairs = core.crossPairs();
  assert.equal(pairs.length, 9);
  assert.deepEqual(pairs[0], ['leg', '1', 'home', 'sailed']);
  assert.deepEqual(pairs[4], ['leg', '2', 'home', 'paddled']);
  assert.deepEqual(pairs[8], ['leg', '3', 'home', 'raft']);
});

test('side by side, the answers come back in the jobs order however long each takes (T32)', async () => {
  let running = 0, most = 0;
  const run = async (job) => {
    running++;
    most = Math.max(most, running);
    await new Promise((r) => setTimeout(r, (5 - Number(job[0])) * 5));
    running--;
    return `line ${job[0]}\n`;
  };
  const text = await core.sailSideBySide([['1'], ['2'], ['3'], ['4']], 3, run);
  assert.equal(text, 'line 1\nline 2\nline 3\nline 4\n');
  assert.equal(most, 3);
});
