// Guard (B315): the Debug page's "A ship by the dock" lays a ship one can see and board, in the build started as a player starts it (wrecked on the starting island), her stowed at the start not drawn, then from the fresh start and after each of the page's places (-ship-check, unity/Assets/Boat/Scripts/Measure/ShipCheck.cs); the number is how many of those failed (her object off, her parts not drawn, under 0.5% of the view from her pier (she fills 1.8% of it laid, 0 unseen), more than 30 m from her berth, or not aboard her), with a picture from her pier and one from one's own eyes each time.
import { existsSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { here, runGame, oldGame, playing } from '../../lib/machine.mjs';

export function shipChecks(log) {
  const lines = log.split(/\r?\n/).filter((l) => l.includes('SHIP CHECK ')).map((l) => l.slice(l.indexOf('SHIP CHECK ') + 11).trim());
  const cases = lines.filter((l) => /: (PASS|FAIL)/.test(l));
  const failed = cases.filter((l) => /: FAIL/.test(l)).length;
  const done = lines.some((l) => l.startsWith('done:'));
  return { cases: cases.length, failed, done, lines };
}

export default {
  name: 'ship',
  what: 'the Debug page\'s ship by the dock is seen at her pier and boarded, from a wrecked start and after each place',
  unit: 'failed',
  build: true,
  order: 64,
  async run(ctx) {
    if (!existsSync(here.game)) throw new Error('no build: node tools/make/build.mjs first');
    const log = path.join(ctx.folder, 'ship.log');
    rmSync(log, { force: true });
    await runGame(playing(oldGame, ['-screen-width', '1280', '-screen-height', '720', '-screen-fullscreen', '0', '-logFile', log, '-ship-check', ctx.folder]), { timeoutSeconds: 400 });
    const r = shipChecks(existsSync(log) ? readFileSync(log, 'utf8') : '');
    const lines = [...r.lines];
    if (!r.done) lines.push('the check did not finish');
    if (r.cases < 10) lines.push(`only ${r.cases} of 10 cases taken`);
    return { value: r.failed + (r.done ? 0 : 1) + Math.max(0, 10 - r.cases), max: 0, lines };
  },
};
