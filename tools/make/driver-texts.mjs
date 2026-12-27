#!/usr/bin/env node
// The shaders' texts for the Mac's driver put in a build (unity/docs/first-met.md): starts the fresh build with -take-texts, which makes every recorded form ready and writes down what Unity then hands to the driver, puts that beside the recording in the build, and signs the build again. A text is as this build made it, so another build's is of no use, and a build with none makes nothing ready ahead. island-files.mjs runs it on the Mac.
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, rmSync, statSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { here, normalGame, playing, runGame } from '../lib/machine.mjs';
import { kinds } from '../lib/firstmet.mjs';

const usage = `node tools/make/driver-texts.mjs [--build <folder>]     on the Mac only, after build.mjs: some 40 seconds, a window open`;

export const recordingIn = (build) => path.join(build, 'Boat.app', 'Contents', 'Resources', 'Data', 'StreamingAssets', 'FirstMet', kinds.Mac);
export const packIn = (build) => path.join(recordingIn(build), 'driver-texts.pack');

export function keptSaid(log) {
  const m = /^TEXTS kept: (\d+) texts and (\d+) functions in (\d+) chapters, (\d+) KB, (\d+) left out/m.exec(log);
  return m ? { texts: Number(m[1]), functions: Number(m[2]), chapters: Number(m[3]), kb: Number(m[4]), leftOut: Number(m[5]) } : null;
}

export async function shipTexts(build, { run = runGame, sign = (app) => execFileSync('codesign', ['--force', '--deep', '--sign', '-', app], { stdio: 'inherit' }) } = {}) {
  if (!existsSync(recordingIn(build))) return null;
  const exe = path.join(build, path.relative(here.folder, here.game)), work = path.join(tmpdir(), `driver-texts-${process.pid}`), made = path.join(work, 'driver-texts.pack'), log = path.join(work, 'game.log');
  rmSync(packIn(build), { force: true });
  mkdirSync(work, { recursive: true });
  try {
    const code = await run(playing(normalGame, ['-take-texts', made, '-logFile', log, '-screen-width', '1920', '-screen-height', '1080', '-screen-fullscreen', '0']), { game: exe, saves: 'driver-texts', timeoutSeconds: 400 });
    const kept = keptSaid(existsSync(log) ? readFileSync(log, 'utf8') : '');
    if (code !== 0 || !kept || !existsSync(made)) throw new Error(`the game ended with ${code} and ${kept ? 'its file is not there' : 'said nothing of the texts'}`);
    if (!kept.functions) throw new Error('texts were heard but none of their functions: the driver says them another way now (DriverFunction.Told)');
    copyFileSync(made, packIn(build));
    sign(path.join(build, 'Boat.app'));
    return { ...kept, bytes: statSync(packIn(build)).size };
  } finally { rmSync(work, { recursive: true, force: true }); }
}

export const shippedSaid = (s) => (s ? `${s.texts} shader texts and ${s.functions} functions of ${s.chapters} chapters, ${s.kb} KB, for the Mac's driver${s.leftOut ? `; ${s.leftOut} left out` : ''}` : 'no recording of the shaders\' forms in this build, so no texts for the driver');

if (import.meta.url === pathToFileURL(process.argv[1] ?? '').href) {
  const i = process.argv.indexOf('--build');
  if (process.platform !== 'darwin' || process.argv.includes('--help')) { console.log(usage); process.exit(1); }
  shipTexts(path.resolve(i > 0 ? process.argv[i + 1] : here.folder)).then((s) => { console.log(shippedSaid(s)); process.exit(s ? 0 : 1); }, (e) => { console.log(`NOT put in the build: ${e.message}`); process.exit(1); });
}
