// Tests of the Editors seen beside a frame-rate run (beside.mjs).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { openEditors, playingFrom, waitLine, idleLine } from './beside.mjs';

test('the open Editors are read from unity status --json', () => {
  const json = JSON.stringify({ data: { instances: [{ projectPath: 'C:/a/unity', pid: 7, state: 'ready' }] } });
  assert.deepEqual(openEditors(json), [{ project: 'C:/a/unity', pid: 7, state: 'ready' }]);
  assert.deepEqual(openEditors('not json'), []);
  assert.deepEqual(openEditors(''), []);
});

test('an Editor in Play mode is waited for, an idle one named', () => {
  assert.equal(playingFrom('"True"\n'), true);
  assert.equal(playingFrom('False'), false);
  assert.equal(playingFrom(undefined), false);
  const e = { project: 'p', pid: 3 };
  assert.match(waitLine(e), /waiting while the Editor on p \(pid 3\) is in Play mode/);
  assert.match(idleLine(e), /about 8%/);
});
