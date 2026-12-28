// Guard: the game goes from place to place, lets each island go and listens on. On 24 December 2026 two of three such runs crashed: the surf's sound read the bed of an island that had been let go (PlacesSound, SurfBed.At). The build with everything new is flown to twelve places far apart, three seconds each; every place has its row, and the log holds no crash and no exception of ours.
import { existsSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { here, normalGame, playing, runGame } from '../../lib/machine.mjs';
import { exceptions } from './errors.mjs';

export const places = ['aboard-fair', 'fair-sea', 'deck', 'storm-near', 'sunset', 'island', 'looking-down', 'wreck-beach', 'village-night', 'dock-night', 'surf', 'forest-under'];

const crashed = /^Obtained \d+ stack frames|Native Crash Reporting|Caught fatal signal|Crash!!!/m;

export function judged({ log, table, asked = places }) {
  const missing = asked.filter((p) => !new RegExp(`^${p},`, 'm').test(table)), ours = exceptions(log), crash = crashed.test(log);
  const where = crash ? (/^#\d+\s+\S+ in\s+(\w+:\w+)/m.exec(log)?.[1] ?? 'unknown') : null;
  return {
    value: ours.length + missing.length + (crash ? 1 : 0),
    max: 0,
    lines: [
      `${asked.length - missing.length} of ${asked.length} places reached${missing.length ? `, not ${missing.join(', ')}` : ''}`,
      crash ? `the game crashed in ${where}` : 'no crash',
      `${ours.length} exceptions of ours${ours.length ? ` (first: ${ours[0]})` : ''}`,
    ],
  };
}

export default {
  name: 'places',
  what: 'the game goes to twelve places far apart, letting each island go, with no crash and no exception of ours',
  unit: 'faults',
  build: true,
  editor: false,
  order: 98,
  async run(ctx) {
    if (!existsSync(here.game)) throw new Error('no build: node tools/make/build.mjs first');
    const table = path.join(ctx.folder, 'places.csv'), log = path.join(ctx.folder, 'places.log');
    for (const f of [table, log]) rmSync(f, { force: true });
    await runGame(playing(normalGame, ['-screen-width', '1280', '-screen-height', '720', '-screen-fullscreen', '0', '-bench', table, '-bench-views', places.join(','), '-bench-settle', '6', '-bench-seconds', '3', '-logFile', log]), { timeoutSeconds: 420 });
    const read = (f) => (existsSync(f) ? readFileSync(f, 'utf8') : '');
    return judged({ log: read(log), table: read(table) });
  },
};
