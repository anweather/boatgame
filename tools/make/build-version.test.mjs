// The version a build sets (WindowsBuild.Version) is the one ProjectSettings.asset keeps, so a build leaves the tree clean (T27).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const read = (p) => readFileSync(path.join(root, p), 'utf8');

test('the build sets the version ProjectSettings keeps', () => {
  const built = /const string Version = "([^"]+)"/.exec(read('unity/Assets/Boat/Editor/WindowsBuild.cs'))?.[1];
  const kept = /^\s*bundleVersion: (\S+)/m.exec(read('unity/ProjectSettings/ProjectSettings.asset'))?.[1];
  assert.ok(built, 'WindowsBuild.Version found');
  assert.equal(kept, built, 'bump bundleVersion in ProjectSettings.asset with WindowsBuild.Version');
});
