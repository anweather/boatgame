// The scan of a finished build for private things (private.mjs) on made-up names: this machine's folders and names, git's names and addresses, in plain and in wide text; others' own paths in others' own files do not fail; and no render pass of ours leaves the file parameter to the compiler, which writes the machine's own path into the code file.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { root } from '../lib/machine.mjs';
import { foundIn, ownWords, said, scan } from './private.mjs';

const words = ownWords({ home: 'C:\\Users\\Wilma', user: 'wilma', host: 'WILMAS-PC', clone: 'D:\\Work\\boat-clone', authors: ['Wilma Reed', 'wilma@reed.example.org', 'Claude', 'noreply@anthropic.com'], me: ['', ''], company: 'reedgames' });
const fails = (text, file = 'Boat_Data/Managed/Boat.Sky.dll') => foundIn(Buffer.isBuffer(text) ? text : Buffer.from(text), file, words).filter((f) => f.fails).map((f) => f.text);
const wide = (text, before = 0) => Buffer.concat([Buffer.alloc(before, 1), Buffer.from(text, 'utf16le')]);

test('the words looked for are this machine\'s and git\'s, not Claude\'s nor the game\'s maker\'s', () => {
  assert.deepEqual([...words].sort(), ['C:\\Users\\Wilma', 'D:\\Work\\boat-clone', 'WILMAS-PC', 'Wilma Reed', 'wilma', 'wilma@reed.example.org'].sort());
  assert.ok(!ownWords({ home: '/root', user: 'root', host: 'reedgames', clone: '/srv/boat', authors: [], me: [], company: 'reedgames' }).includes('reedgames'));
});

test('a path, a name, a mail address is found, in plain text and in a code file\'s wide text at either byte', () => {
  for (const before of [0, 1]) assert.match(fails(wide('C:\\Users\\Wilma\\dev\\boat\\CloudFeature.cs', before))[0], /^C:\\Users\\Wilma\\dev\\boat\\CloudFeature\.cs/);
  assert.equal(fails('at /Users/somebody/boat/x.cs').length, 1);
  assert.equal(fails('at /home/somebody/boat/x.cs').length, 1);
  assert.equal(fails('d:/work/boat-clone/unity/Library').length, 1);
  assert.deepEqual(fails('write to pat@example.com now'), ['pat@example.com']);
  assert.deepEqual(fails('by Wilma Reed'), ['Wilma Reed']);
  assert.deepEqual(fails('the wilmanite rock, home/village, a@b'), []);
});

test('what others left in their own files is told apart, but not this machine\'s words in them', () => {
  assert.deepEqual(fails('C:\\Users\\Adrien\\Workspace\\Newtonsoft.Json.pdb', 'Boat_Data/Managed/Newtonsoft.Json.dll'), []);
  assert.deepEqual(fails('crawler@exactseek.com', 'MonoBleedingEdge/etc/mono/browscap.ini'), []);
  assert.deepEqual(fails('jbevain@gmail.com', 'licences.txt'), []);
  assert.equal(fails('C:\\Users\\Wilma\\x.pdb', 'Boat_Data/Managed/Newtonsoft.Json.dll').length, 1);
  assert.equal(fails('C:\\Users\\Adrien\\x.cs', 'Boat_Data/Managed/Boat.Sky.dll').length, 1);
  assert.equal(fails('C:\\Users\\Adrien\\x.cs', 'Boat_Data/Managed/Chem.Land.dll').length, 1);
});

test('a first name alone in others\' own files is theirs, in ours it is not, and a whole name is nobody\'s but its owner\'s', () => {
  assert.deepEqual(fails('copyright Wilma Smith', 'licences.txt'), []);
  assert.deepEqual(fails('copyright Wilma Reed', 'licences.txt'), ['Wilma Reed']);
  assert.deepEqual(fails('saved by Wilma', 'Boat_Data/Managed/Boat.Sky.dll'), ['Wilma']);
});

test('the makers of two fonts have their address in the font itself, which goes out in the game\'s resources', () => {
  assert.deepEqual(fails('omnibus.type@gmail.com', 'Boat_Data/resources.assets'), []);
  assert.deepEqual(fails('wilma@reed.example.org', 'Boat_Data/resources.assets'), ['wilma@reed.example.org']);
});

test('a folder is looked through whole, but for what a release leaves out', () => {
  const folder = mkdtempSync(path.join(tmpdir(), 'private-'));
  try {
    mkdirSync(path.join(folder, 'Boat_Data', 'StreamingAssets'), { recursive: true });
    mkdirSync(path.join(folder, 'Boat_BurstDebugInformation_DoNotShip'));
    writeFileSync(path.join(folder, 'Boat_BurstDebugInformation_DoNotShip', 'a.txt'), 'C:\\Users\\Wilma\\a');
    writeFileSync(path.join(folder, 'build-stamp.json'), '{"by":"Wilma Reed"}');
    writeFileSync(path.join(folder, 'Boat_Data', 'app.info'), 'reedgames\nBoat');
    assert.equal(said(scan(folder, words)), 'nothing private in 1 files');
    writeFileSync(path.join(folder, 'Boat_Data', 'StreamingAssets', 'log.txt'), 'saved by wilma');
    assert.match(said(scan(folder, words)), /StreamingAssets\/log\.txt: a name or folder of this machine or of git: wilma\n1 private thing in 2 files/);
  } finally { rmSync(folder, { recursive: true, force: true }); }
});

test('every render pass of ours names its own file, so the compiler does not write the machine\'s path', () => {
  const scripts = path.join(root, 'unity', 'Assets', 'Boat', 'Scripts');
  let passes = 0;
  for (const f of readdirSync(scripts, { recursive: true }).filter((n) => n.endsWith('.cs'))) {
    readFileSync(path.join(scripts, f), 'utf8').split('\n').forEach((line, i) => {
      if (!/\.Add(?:\w*RenderPass|ComputePass|UnsafePass|BlitPass|CopyPass)\b[<(]/.test(line)) return;
      passes++;
      assert.match(line, /file: nameof\(\w+\)/, `${f}:${i + 1}: give the pass file: nameof(its class)`);
    });
  }
  assert.ok(passes >= 14);
});

test('a release refuses a build with a private thing in it', () => {
  assert.match(readFileSync(path.join(root, 'tools', 'make', 'release.mjs'), 'utf8'), /scan\(build\)\.found\.filter\(\(f\) => f\.fails\)/);
});
