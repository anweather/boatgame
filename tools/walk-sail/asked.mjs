// How far the raft ends from where she would have, when the sea is asked only every second, third, ... step (OpenSea.every): .NET alone, the same wind, sea and helm (Rules/Trial.cs). Usage: node tools/walk-sail/asked.mjs [seconds, 600] [every, 2,12 (ten more: with a step twice as long, too; 12 is how the page sails her)]
import { execFile } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { promisify } from 'node:util';
import { here, told } from './make.mjs';

const [seconds = '600', which = '2,12'] = process.argv.slice(2), start = JSON.parse(readFileSync(join(here, 'kept/crossing.json'), 'utf8')).told.join(','), folder = mkdtempSync(join(tmpdir(), 'asked-')), run = promisify(execFile);
const sail = async (every) => {
  const bin = join(folder, `${every}.bin`);
  await run('dotnet', [told, 'trial', start, seconds, bin, String(every)]);
  return new Float32Array(new Uint8Array(readFileSync(bin)).buffer);
};
const [whole, ...less] = await Promise.all(['1', ...which.split(',')].map(sail)), n = whole.length / 16;
for (const [k, a] of less.entries()) {
  let worst = 0, up = 0, turn = 0, way = 0;
  for (let i = 0; i < n; i++) {
    const o = i * 16;
    worst = Math.max(worst, Math.hypot(a[o] - whole[o], a[o + 2] - whole[o + 2]));
    up = Math.max(up, Math.abs(a[o + 1] - whole[o + 1]));
    turn = Math.max(turn, 2 * Math.acos(Math.min(1, Math.abs(a[o + 3] * whole[o + 3] + a[o + 4] * whole[o + 4] + a[o + 5] * whole[o + 5] + a[o + 6] * whole[o + 6]))) * 57.3);
    if (i) way += Math.hypot(whole[o] - whole[o - 16], whole[o + 2] - whole[o - 14]);
  }
  const o = (n - 1) * 16;
  console.log(JSON.stringify({ every: which.split(',')[k], sailed: Math.round(way), apartAtTheEnd: Math.hypot(a[o] - whole[o], a[o + 2] - whole[o + 2]).toFixed(3), apartWorst: worst.toFixed(3), upWorst: up.toFixed(3), turnWorst: turn.toFixed(2) }));
}
rmSync(folder, { recursive: true });
