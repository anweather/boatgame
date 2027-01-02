// A play build's start files held against what such a build always has on (tools/lib/played.mjs): today's go through, and one that lacks a switch, takes one away or gives a look a number is named.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { test } from 'node:test';
import { root } from './machine.mjs';
import { againstPlayed, playedFolder, startFilesOf } from './played.mjs';

const code = (f) => readFileSync(path.join(root, 'unity/Assets/Boat/Scripts/World', f), 'utf8'), against = (files) => againstPlayed(files, code('AllNew.cs'), code('AllLooks.cs'));
const right = ['-no-stripes', '-clear-evening', '-high-clouds'], file = (...switches) => [{ name: 'one', switches }];

test("today's thirteen start files ask for nothing a play build has not", () => {
  const files = startFilesOf(path.join(root, playedFolder));
  assert.equal(files.length, 13);
  assert.deepEqual(against(files), []);
});

test('a start file that asks for something else is named with what it asks', () => {
  assert.deepEqual(against(file(...right, '-not', 'first-day-waits', '-day-minutes', '96')), []);
  assert.match(against(file('-no-stripes', '-high-clouds')).join(), /does not type -clear-evening/);
  assert.match(against(file(...right, '-not', 'talk', 'low-haze')).join(), /leaves out low-haze/);
  assert.match(against(file(...right, '-not', 'all-looks')).join(), /leaves out all-looks/);
  assert.match(against(file(...right, '-cloud-fluff', '0.5')).join(), /gives -cloud-fluff a number/);
  assert.match(against(file(...right, '-nothing-new')).join(), /game of before/);
  assert.match(against([]).join(), /no start file/);
});
