// The first start's files put in the build (island-files.mjs), with a stand-in for the game: a script that writes what a new game would unless the build has it.
import test from 'node:test';
import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { cacheOf, filesIn, shipIslandFiles, shippedIn } from './island-files.mjs';

const standIn = `
const fs = require('fs'), path = require('path');
const [cache, shipped, kind] = process.argv.slice(1);
if (kind === 'crashes') process.exit(3);
const code = kind === 'names them anew' ? String(process.pid) : 'code';
setTimeout(() => {
  if (kind === 'writes nothing') return;
  for (const what of ['ground', 'rock']) {
    const name = code + '-' + what + '.rock';
    if (fs.existsSync(path.join(shipped, name))) continue;
    fs.mkdirSync(cache, { recursive: true });
    const part = path.join(cache, name + '.part');
    fs.writeFileSync(part, what);
    setTimeout(() => fs.renameSync(part, path.join(cache, name)), 150);
  }
}, 100);
setInterval(() => {}, 1000);
`;

function placed(t, kind) {
  const folder = mkdtempSync(path.join(tmpdir(), 'island-files-'));
  t.after(() => rmSync(folder, { recursive: true, force: true }));
  const cache = cacheOf(folder, 'win32'), shipped = shippedIn(folder, 'win32');
  return { cache, shipped, run: () => shipIslandFiles({ start: () => spawn(process.execPath, ['-e', standIn, cache, shipped, kind], { stdio: 'ignore' }), cache, shipped, quietMs: 400, mostMs: 2500 }) };
}

test('what the first start wrote is in the build, and the second writes nothing', async (t) => {
  const { cache, shipped, run } = placed(t, 'plays');
  mkdirSync(cache, { recursive: true });
  writeFileSync(path.join(cache, 'mine.rock'), 'the player\'s');
  const { files } = await run();
  assert.deepEqual(files.map((f) => f.name), ['code-ground.rock', 'code-rock.rock']);
  assert.deepEqual(filesIn(shipped).map((f) => f.name), ['code-ground.rock', 'code-rock.rock']);
  assert.deepEqual(filesIn(cache).map((f) => f.name), ['mine.rock']);
  assert.equal(readFileSync(path.join(cache, 'mine.rock'), 'utf8'), 'the player\'s');
});

for (const [kind, why] of [['names them anew', /still worked out 2/], ['crashes', /ended by itself/], ['writes nothing', /no whole files/]])
  test(`a game that ${kind} leaves the build with no files`, async (t) => {
    const { shipped, cache, run } = placed(t, kind);
    await assert.rejects(run(), why);
    assert.equal(existsSync(shipped), false);
    assert.equal(existsSync(cache), false);
  });
