// Guard (#1771, unity/docs/first-met.md): how many shader texts the Mac's driver was given on a walk from the starting island to the dock that the build's own pack does not hold, each a stop on a machine that never had the game: a new look or a new place wants the forms recorded again (tools/measure/play/forms.mjs record). A build with no pack holds none and fails. On Windows nothing counts them in a build a player gets, and the guard says so.
import { copyFileSync, existsSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { here, normalGame, playing, root, runGame } from '../../lib/machine.mjs';

export const mostUnlisted = 12;

export function unlistedIn(log) {
  const m = /^TEXTS UNLISTED (\d+) of (\d+) met, (\d+) ms/m.exec(log);
  return m ? { unlisted: Number(m[1]), met: Number(m[2]), ms: Number(m[3]) } : null;
}

export function judged(log, said) {
  const u = unlistedIn(log), walked = /: done/.test(said) && /stuck 0 times/.test(said);
  if (!walked || !u || !u.met) return { pass: false, value: null, max: mostUnlisted, lines: [!walked ? 'VOID: the walk was not walked to its end' : 'VOID: the build said nothing of the texts it met'] };
  return { value: u.unlisted, max: mostUnlisted, pass: u.unlisted <= mostUnlisted, lines: [`${u.unlisted} of the ${u.met} texts met are in no list; the driver took ${u.ms} ms over them here`] };
}

export default {
  name: 'forms-met', task: '#1771', what: 'the shaders met on a first walk to the dock are in the build\'s recording', unit: 'texts in no list', order: 97, build: true,
  async run(ctx) {
    if (process.platform !== 'darwin') return { pass: true, value: 0, max: mostUnlisted, lines: ['NOT COUNTED: only the Mac\'s driver is asked for texts one can hear'] };
    if (!existsSync(here.game)) throw new Error('no build: node tools/make/build.mjs first');
    const walk = path.join(ctx.folder, 'try.txt'), said = path.join(ctx.folder, 'try.said.txt'), log = path.join(ctx.folder, 'game.log');
    for (const f of [said, log]) rmSync(f, { force: true });
    copyFileSync(path.join(root, 'tools/measure/land/tries/first-dock.txt'), walk);
    await runGame(playing(normalGame, ['-home-try', walk, '-take-texts', 'unlisted', '-screen-width', '1920', '-screen-height', '1080', '-screen-fullscreen', '0', '-logFile', log]), { timeoutSeconds: 420, saves: 'forms-met' });
    const read = (f) => (existsSync(f) ? readFileSync(f, 'utf8') : '');
    return judged(read(log), read(said));
  },
};
