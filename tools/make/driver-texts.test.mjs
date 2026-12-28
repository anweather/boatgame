// The shaders' texts for the Mac's driver put in a build (driver-texts.mjs), with a stand-in for the game: what it wrote lies beside the recording and the build is signed; a game that fell over or heard no function leaves the build with none, and an older build's texts are gone with it.
import test from 'node:test';
import assert from 'node:assert/strict';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { keptSaid, packIn, recordingIn, shippedSaid, shipTexts } from './driver-texts.mjs';

const after = (args, flag) => args[args.indexOf(flag) + 1];
const said = (functions) => `TEXTS kept: 12 texts and ${functions} functions in 3 chapters, 34 KB, 1 left out\n`;

function placed(t, recorded = true) {
  const build = mkdtempSync(path.join(tmpdir(), 'driver-texts-test-'));
  t.after(() => rmSync(build, { recursive: true, force: true }));
  if (recorded) { mkdirSync(recordingIn(build), { recursive: true }); writeFileSync(packIn(build), 'an older build\'s'); }
  return build;
}

const game = ({ code = 0, functions = 20 } = {}) => async (args) => {
  if (code === 0) writeFileSync(after(args, '-take-texts'), 'the texts');
  writeFileSync(after(args, '-logFile'), code === 0 ? said(functions) : 'it fell over');
  return code;
};

const mac = { skip: process.platform !== 'darwin' && 'the game\'s place in a build is the Mac\'s' };

test('what the game wrote lies beside the recording, and the build is signed after', mac, async (t) => {
  const build = placed(t), signed = [];
  const s = await shipTexts(build, { run: game(), sign: (app) => signed.push([app, readFileSync(packIn(build), 'utf8')]) });
  assert.deepEqual(signed, [[path.join(build, 'Boat.app'), 'the texts']]);
  assert.match(shippedSaid(s), /^12 shader texts and 20 functions of 3 chapters, 34 KB, .*; 1 left out$/);
});

for (const [why, of] of [['fell over', { code: 3 }], ['heard no function', { functions: 0 }]])
  test(`a game that ${why} leaves the build with no texts`, mac, async (t) => {
    const build = placed(t);
    await assert.rejects(shipTexts(build, { run: game(of), sign: () => assert.fail('nothing to sign') }));
    assert.equal(existsSync(packIn(build)), false);
  });

test('a build with no recording asks for no texts', async (t) => {
  assert.match(shippedSaid(await shipTexts(placed(t, false), { run: () => assert.fail('not started') })), /^no recording/);
});

test('a log that says nothing of the texts is not taken for one that does', () => {
  assert.equal(keptSaid('WARM AHEAD done'), null);
  assert.deepEqual(keptSaid(`a line\n${said(20)}`), { texts: 12, functions: 20, chapters: 3, kb: 34, leftOut: 1 });
});
