// The Mac's main program linked again (code-together.mjs): what of Unity's it leans on is told when it changes
import test from 'node:test';
import assert from 'node:assert/strict';
import { entryKnown, entrySource, madeFor } from './code-together.mjs';

const main = 'int main(int argc, const char *argv[])\n{\n#if UNITY_ASAN\n    unity_asan_configure();\n#endif\n\n    return PlayerMain(argc, argv);\n}\n';

test('Unity\'s main program is taken only as it is known', () => {
  assert.ok(entryKnown(main));
  assert.ok(!entryKnown(main.replace('return', 'prepare();\n    return')));
});

test('its source lies in the editor the project is made with', () => assert.match(entrySource('6000.3.27f1'), /6000\.3\.27f1\/Unity\.app\/Contents\/PlaybackEngines\/MacStandaloneSupport\/Source/));

test('the systems it is made for are read from Unity\'s own', () => assert.deepEqual(madeFor(' platform 1\n    minos 12.0\n      sdk 13.1\n'), { least: '12.0', sdk: '13.1' }));
