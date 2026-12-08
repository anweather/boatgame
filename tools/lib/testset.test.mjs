import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { coreClasses, chosen, pidOf, hoursUp, longToo, longLeftOutOn } from './testset.mjs';
import { root } from './machine.mjs';

test('the core builds the Editor test files Tests.csproj names, in Editor/Tests/ or a module\'s Tests/ (R26)', () => {
  const core = coreClasses('<Compile Include="$(Game)../Editor/Tests/StormTests.cs" />\n<Compile Include="$(Game)..\\Editor\\Tests\\FogTests.cs" />\n<Compile Include="$(Game)Sky/Tests/CalmTests.cs" />\n<Compile Include="../Tests.*/*.cs" />\n<Compile Include="Other.cs" />');
  assert.deepEqual([...core].sort(), ['CalmTests', 'FogTests', 'StormTests']);
  const real = coreClasses(readFileSync(path.join(root, 'core', 'Tests', 'Tests.csproj'), 'utf8'));
  assert.ok(real.has('ReachTests') && real.has('WorldWrapTests'));
  assert.ok(!real.has('SaveTests'));
});

test('by default only what the core does not run; --all everything; --only the named', () => {
  const classes = ['AirTests', 'SaveTests', 'StormTests'];
  const core = new Set(['AirTests', 'StormTests']);
  assert.deepEqual(chosen(classes, core), ['SaveTests']);
  assert.deepEqual(chosen(classes, core, { all: true }), classes);
  assert.deepEqual(chosen(classes, core, { only: ['StormTests'] }), ['StormTests']);
  assert.throws(() => chosen(classes, core, { only: ['Nope'] }), /Nope/);
});

test('the Editor\'s pid from unity status, and how long it has been up', () => {
  const status = 'port\tstate\tproject\tversion\tpid\n7800\tready\tC:\\Users\\A\\boatgame\\unity\t6000.3.27f1\t23568\n7801\tready\tC:/Users/A/boatgame-2/unity\t6000.3.27f1\t99\n';
  assert.equal(pidOf(status, 'C:\\Users\\A\\boatgame\\unity'), 23568);
  assert.equal(pidOf(status, 'C:/Users/A/boatgame-2/unity'), 99);
  assert.equal(pidOf(status, '/elsewhere'), null);
  assert.equal(hoursUp(new Date('2026-11-20T10:00:00Z'), new Date('2026-11-20T13:30:00Z')), 3.5);
  assert.equal(hoursUp(null), null);
});

test('--all on a Mac leaves out FogTests\', HomeWindTests\' and WorldWrapTests\' long tests; the PC runs them; --only runs them anywhere', () => {
  assert.deepEqual(longLeftOutOn.darwin, ['FogTests', 'HomeWindTests', 'WorldWrapTests']);
  for (const name of ['FogTests', 'HomeWindTests', 'WorldWrapTests']) {
    assert.equal(longToo(name, { all: true, platform: 'darwin' }), false);
    assert.equal(longToo(name, { all: true, platform: 'win32' }), true);
    assert.equal(longToo(name, { only: [name], platform: 'darwin' }), true);
  }
  assert.equal(longToo('SaveTests', { all: true, platform: 'darwin' }), true);
  assert.equal(longToo('SaveTests', { platform: 'darwin' }), false);
  assert.equal(longToo('SaveTests', { platform: 'win32' }), false);
});
