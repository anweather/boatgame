// The build's terms.txt (terms.mjs): thirteen plain lines, put beside the game, carried into the setup, and a release refused without them.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { foundIn, ownWords } from '../check/private.mjs';
import { goesOut } from '../lib/release-files.mjs';
import { notesFor } from '../lib/release-notes.mjs';
import { root } from '../lib/machine.mjs';
import { faultsIn, fileName, putIn, source } from './terms.mjs';

const read = (f) => readFileSync(path.join(root, f), 'utf8');
const inAFolder = (then) => {
  const folder = mkdtempSync(path.join(tmpdir(), 'terms-'));
  try { return then(folder); } finally { rmSync(folder, { recursive: true, force: true }); }
};

test('thirteen lines, numbered in order, with Unity\'s privacy policy, and nothing private', () => {
  const text = read(source);
  assert.deepEqual([...text.matchAll(/^ ?(\d+)\. \S/gm)].map((m) => Number(m[1])), Array.from({ length: 13 }, (_, i) => i + 1));
  assert.match(text, /https:\/\/unity\.com\/legal\/privacy-policy/);
  assert.deepEqual(foundIn(Buffer.from(text), fileName, ownWords()).filter((f) => f.fails), []);
});

test('the build writes them beside the game, in the line endings of its machine', () => inAFolder((folder) => {
  putIn(folder, { platform: 'win32' });
  assert.match(readFileSync(path.join(folder, fileName), 'utf8'), /^BOAT: WHAT WE AGREE\r\n/);
  assert.deepEqual(faultsIn(folder), []);
  putIn(folder, { platform: 'darwin' });
  assert.doesNotMatch(readFileSync(path.join(folder, fileName), 'utf8'), /\r/);
  assert.deepEqual(faultsIn(folder), []);
  assert.match(read('tools/make/build.mjs'), /^ {2}console\.log\(putTerms\(here\.folder\)\);$/m);
}));

test('a build without them, or with older ones, is named, and the release refuses it', () => inAFolder((folder) => {
  assert.match(faultsIn(folder).join(), /the build has no terms\.txt/);
  writeFileSync(path.join(folder, fileName), 'older lines\n');
  assert.match(faultsIn(folder).join(), /is not docs\/play\/terms\.txt as it is now/);
  assert.match(read('tools/make/release.mjs'), /^ {2}checked\.refusals\.push\(\.\.\.termsFaults\(build\)\);$/m);
}));

test('the setup carries them: they are not among the files left out, and the folder it is packed from is looked at again', () => {
  assert.ok(goesOut(fileName));
  assert.ok(!goesOut('build-stamp.json') && !goesOut('Boat_BackUpThisFolder_ButDontShipItWithYourGame_DoNotShip'));
  const release = read('tools/make/release.mjs');
  assert.match(release, /cpSync\(build, staged, \{ recursive: true, filter: \(from\) => goesOut\(path\.relative\(build, from\)\) \}\);\nif \(!rehearsal\) for \(const f of termsFaults\(staged\)\) stop\(f\);/);
  assert.match(release, /updates\.pack\(\{ dir: staged,/);
});

test('the message to friends and the notes name the file', () => {
  assert.match(read('docs/play/next-release-message.md'), /^> By playing you agree to terms\.txt, beside the game\.$/m);
  const version = /^# Boat (\S+?):/m.exec(read('docs/play/next-release.md'))[1];
  assert.match(notesFor(root, version), /`terms\.txt`/);
});
