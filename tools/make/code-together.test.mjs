// The Mac's main program linked again (code-together.mjs): what of Unity's it leans on is told when it changes
import test from 'node:test';
import assert from 'node:assert/strict';
import { mkdirSync, mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { appIn, entryKnown, entrySource, faultsIn, madeFor, whyNot } from './code-together.mjs';

const main = 'int main(int argc, const char *argv[])\n{\n#if UNITY_ASAN\n    unity_asan_configure();\n#endif\n\n    return PlayerMain(argc, argv);\n}\n';

test('Unity\'s main program is taken only as it is known', () => {
  assert.ok(entryKnown(main));
  assert.ok(!entryKnown(main.replace('return', 'prepare();\n    return')));
});

test('its source lies in the editor the project is made with', () => assert.match(entrySource('6000.3.27f1'), /6000\.3\.27f1\/Unity\.app\/Contents\/PlaybackEngines\/MacStandaloneSupport\/Source/));

test('the systems it is made for are read from Unity\'s own', () => assert.deepEqual(madeFor(' platform 1\n    minos 12.0\n      sdk 13.1\n'), { least: '12.0', sdk: '13.1' }));

test('a Mac\'s build is refused with the reason, and no other build is looked at', (t) => {
  const folder = mkdtempSync(path.join(tmpdir(), 'code-together-test-')), fails = () => { throw new Error('without the library'); };
  t.after(() => rmSync(folder, { recursive: true, force: true }));
  assert.deepEqual(faultsIn(folder, { platform: 'darwin', look: fails }), []);
  mkdirSync(appIn(folder));
  assert.deepEqual(faultsIn(folder, { platform: 'darwin', look: fails }), ['without the library']);
  assert.deepEqual(faultsIn(folder, { platform: 'darwin', look: () => 'kept' }), []);
  assert.deepEqual(faultsIn(folder, { platform: 'win32', look: fails }), []);
});

test('what a tool of Apple\'s said is the reason given, before node\'s own words', () => {
  assert.equal(whyNot({ stderr: Buffer.from('Boat.app: a sealed resource is missing\n'), message: 'Command failed' }), 'Boat.app: a sealed resource is missing');
  assert.equal(whyNot(new Error('not the one known')), 'not the one known');
});

test('the library goes into the build before the build is stamped as one that worked', () => {
  const build = readFileSync(path.join(import.meta.dirname, 'build.mjs'), 'utf8'), put = build.indexOf("=== 'darwin') keptTogether(");
  assert.ok(put > 0 && put < build.indexOf('  writeStamp('));
});
