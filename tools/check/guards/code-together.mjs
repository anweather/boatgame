// Guard (#1791, D69): in the Mac's running game Mono's compiled code lies in the one stretch of memory the library in the build keeps for it (tools/make/code-together.mjs), read with vmmap half a minute after one can move; code anywhere else, or none found, is a build whose calls may be rewritten under a running thread again, as after a Unity whose Mono asks for its memory another way. A game already running, after a long run: node tools/make/code-together.mjs running <pid>. On Windows, and on a Mac with an Intel chip, there is nothing to count and the guard says so.
import { existsSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { here, normalGame, playing, startGame, stopGames } from '../../lib/machine.mjs';
import { judged, mapOf } from '../../lib/compiled-code.mjs';
import { startIn } from '../../lib/firstmet.mjs';
import { wait } from '../../lib/guard.mjs';

const movesWithin = 300, warmFor = 30;

async function warmed(game, log) {
  const until = Date.now() + movesWithin * 1000;
  while (startIn(existsSync(log) ? readFileSync(log, 'utf8') : '') === null) {
    if (game.exitCode !== null || game.signalCode) throw new Error('the game ended by itself before one could move');
    if (Date.now() > until) throw new Error(`one could not move after ${movesWithin} s`);
    await wait(1000);
  }
  await wait(warmFor * 1000);
}

export default {
  name: 'code-together', task: '#1791', what: 'the Mac\'s compiled code lies in the one stretch of memory kept for it', unit: 'regions elsewhere', order: 96, build: true,
  async run(ctx) {
    if (process.platform !== 'darwin' || process.arch !== 'arm64') return { pass: true, value: 0, max: 0, lines: ['NOT COUNTED: only Mono on an Apple chip rewrites a call\'s address under a running thread'] };
    if (!existsSync(here.game)) throw new Error('no build: node tools/make/build.mjs first');
    const log = path.join(ctx.folder, 'game.log');
    rmSync(log, { force: true });
    const game = startGame(playing(normalGame, ['-screen-width', '1280', '-screen-height', '720', '-screen-fullscreen', '0', '-logFile', log]), { saves: 'code-together' });
    try {
      await warmed(game, log);
      const text = mapOf(game.pid);
      writeFileSync(path.join(ctx.folder, 'vmmap.txt'), text);
      return judged(text);
    } finally { stopGames([game]); }
  },
};
