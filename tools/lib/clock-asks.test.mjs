// No tool sets the game clock's source directly (T89): GameClock.Source is read-only, so a tool asks for it (GameClock.AskSource) and gives it up (GameClock.GiveUpSource), or the Editor refuses the tool's code.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const tools = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');

function files(dir) {
  const found = [];
  for (const entry of readdirSync(dir, { withFileTypes: true })) {
    if (entry.name === 'node_modules') continue;
    const at = path.join(dir, entry.name);
    if (entry.isDirectory()) found.push(...files(at));
    else if (/\.(mjs|cs|sh)$/.test(entry.name) && !entry.name.endsWith('.test.mjs')) found.push(at);
  }
  return found;
}

test('no tool assigns GameClock.Source', () => {
  const setting = [];
  for (const file of files(tools)) {
    readFileSync(file, 'utf8').split('\n').forEach((line, i) => {
      if (/GameClock\.Source\s*=(?!=)/.test(line)) setting.push(`${path.relative(tools, file)}:${i + 1}`);
    });
  }
  assert.deepEqual(setting, []);
});
