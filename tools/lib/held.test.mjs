// The table of what a build holds, read from the bench's memory file.
import test from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { grew, heldRead, heldTable, notWeighed, places } from './held.mjs';
import { root } from './machine.mjs';

const part = (name, held) => [`== ${name}`, 'unity: total allocated 1793 MB, reserved 2000 MB, mono used 400 MB, mono heap 702 MB, graphics driver 464 MB',
  `the C# heap once collected: ${held} MB held, 12 MB of what was used was waiting to be collected`, 'render targets: 40 of them, 266.0 MB', '      12.00 MB  shadows', 'textures: 300 of them, 390.2 MB',
  'meshes: 900 of them, 287.4 MB', 'shaders: 80 of them, 20.0 MB', 'sounds: 60 of them, 9.0 MB', 'readable meshes (their main-memory copies): 728 meshes, 230.1 MB, of which a collider reads 21.0 MB'].join('\r\n');
const said = (held) => places.map((p, k) => part(p, held + k)).join('\r\n');

test('every place is read, and two builds stand side by side', () => {
  const before = heldRead(said(313)), after = heldRead(said(274));
  assert.deepEqual(notWeighed(after), []);
  assert.equal(after.castle['C# in use'], 276);
  assert.equal(after.home['read twice'], 230.1);
  assert.equal(after.home.meshes, 287.4);
  const lines = heldTable(after, before).split('\n');
  assert.match(lines[1], /^C# in use +313 > 274 /);
  assert.equal(new Set(lines.map((l) => l.length)).size, 1);
  assert.equal(grew(after), 4);
});

test('a place that was not reached is said, never left out', () => {
  const run = heldRead(part('home', 300));
  assert.deepEqual(notWeighed(run), places.slice(1));
  assert.match(heldTable(run), /^C# in use +300 +\?/m);
  assert.equal(grew(run), undefined);
});

test('the player is asked to weigh each place, by the names that are read', () => {
  const tried = readFileSync(path.join(root, 'tools/measure/land/tries/held.isle.txt'), 'utf8');
  assert.deepEqual([...tried.matchAll(/^memory (\S+)/gm)].map((m) => m[1]), places);
});
