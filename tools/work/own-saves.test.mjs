// The guard of the player's own saves (T73, T121): no tool names the player's save folder but machine.mjs, to refuse it, and the release's words to the player that say where the notes are; no game code names it but GameFolder, which keeps a run's saves (so a measurer's start option never falls back to it); and every tool that starts the build does it through machine.mjs's startGame or runGame, which give it a save folder of its own.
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

const scripts = path.join(tools, '..', 'unity', 'Assets', 'Boat', 'Scripts');
const gameAllowed = { 'World/GameFolder.cs': "the run's own folder: the player's in a build with none given, as the player plays" };

export function gameNamers(root = scripts) {
  const found = [];
  for (const file of files(root)) {
    if (!file.endsWith('.cs')) continue;
    const rel = path.relative(root, file).split(path.sep).join('/');
    if (gameAllowed[rel]) continue;
    readFileSync(file, 'utf8').split('\n').forEach((line, i) => { if (/persistentDataPath/.test(line)) found.push(`${rel}:${i + 1}: ${line.trim().slice(0, 120)}`); });
  }
  return found;
}

test("no game code but GameFolder names the player's own folder, so no measurer's start option falls back to it (T121)", () => {
  assert.deepEqual(gameNamers(), []);
});

const startsAGame = /\b(?:spawn|spawnSync|execFile|execFileSync)\(\s*(?:here\.game|game\b|path\.join\([^)]*Boat\.exe|['"`][^'"`]*Boat\.exe)/;

export function gameStarters(root = tools) {
  const found = [];
  for (const file of files(root)) {
    const rel = path.relative(root, file).split(path.sep).join('/');
    if (rel === 'lib/machine.mjs' || rel.startsWith('update/') || rel === 'lib/updates.mjs') continue;
    readFileSync(file, 'utf8').split('\n').forEach((line, i) => { if (startsAGame.test(line)) found.push(`${rel}:${i + 1}: ${line.trim().slice(0, 120)}`); });
  }
  return found;
}

test('every tool that starts the build does it through startGame or runGame, which give it a save folder of its own (T121)', () => {
  assert.deepEqual(gameStarters(), []);
});

test('every tool that starts the build says which game it wants: everybody\'s, or the one of before that it compares with (D66)', () => {
  const silent = [];
  for (const file of files(tools)) {
    const rel = path.relative(tools, file).split(path.sep).join('/');
    if (rel === 'lib/machine.mjs' || rel.endsWith('.test.mjs')) continue;
    readFileSync(file, 'utf8').split('\n').forEach((line, i) => { if (/(?<![\w.])(?:startGame|runGame)\((?!playing\((?:oldGame|normalGame), )/.test(line) && !(rel === 'check/guards/errors.mjs' && line.includes('...more]'))) silent.push(`${rel}:${i + 1}`); });
  }
  assert.deepEqual(silent, []);
});
