// The guard of the player's own saves (T73): no tool names the player's save folder but machine.mjs, to refuse it, and the release's words to the player that say where the notes are.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readdirSync, readFileSync, statSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const tools = path.join(path.dirname(fileURLToPath(import.meta.url)), '..');
const allowed = {
  'lib/machine.mjs': 'names it to refuse it',
  'lib/machine.test.mjs': 'checks the refusal',
  'work/own-saves.test.mjs': 'this guard',
  'make/release.mjs': "the release's notes tell the player where F10's notes are",
  'make/release.sh': "the release's notes tell the player where F10's notes are",
};
const naming = /userSaves|persistentDataPath|LocalLow|Application Support|\.saves\b|setAside\(\)|putBack\(/;

function* files(dir) {
  for (const name of readdirSync(dir)) {
    if (name === 'node_modules' || name.startsWith('.')) continue;
    const full = path.join(dir, name);
    if (statSync(full).isDirectory()) yield* files(full);
    else if (/\.(mjs|js|cs|py|sh)$/.test(name)) yield full;
  }
}

export function namers(root = tools) {
  const found = [];
  for (const file of files(root)) {
    const rel = path.relative(root, file).split(path.sep).join('/');
    if (allowed[rel]) continue;
    readFileSync(file, 'utf8').split('\n').forEach((line, i) => { if (naming.test(line)) found.push(`${rel}:${i + 1}: ${line.trim().slice(0, 120)}`); });
  }
  return found;
}

test("no tool names the player's own save folder but to refuse it (T73)", () => {
  assert.deepEqual(namers(), []);
});
