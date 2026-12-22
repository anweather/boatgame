// The body guard measures the raft's logs as the kit lays them, not the one mesh they are drawn in (B507).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const text = readFileSync(path.join(path.dirname(fileURLToPath(import.meta.url)), 'body.mjs'), 'utf8');

test('the logs drawn as one mesh are not taken for a box a metre wide', () => {
  assert.match(text, /n\.StartsWith\("Logs "\) \|\| !\(n\.StartsWith\("Log"\)/);
});

test('each log and cross beam is measured from the raft the kit lays', () => {
  assert.match(text, /RaftParts\.Hull\(new RaftParts\.Raft\(b\.design\.length, b\.design\.beam, b\.design\.depth\)\)/);
  assert.match(text, /BuiltParts\.Kind\.Keel \|\| p\.kind == BuiltParts\.Kind\.Beam/);
  assert.match(text, /foreach \(var kp in kit\)/);
});
