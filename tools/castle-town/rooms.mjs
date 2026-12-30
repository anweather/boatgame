// The rooms of the castle town pictured from two places each at eye height, by day and by candle (#1824), through shot.mjs. Usage: node tools/castle-town/rooms.mjs <folder with the page> <folder for pictures> [--only hall,kitchen] [--hours day,candle] [--places a,b] [--size 1280x720] [--at once, 2]
import { execFile } from 'node:child_process';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { promisify } from 'node:util';

const args = process.argv.slice(2), taken = (name, or) => { const i = args.indexOf(name); return i < 0 ? or : args.splice(i, 2)[1]; };
const only = taken('--only')?.split(','), hours = taken('--hours', 'day,candle').split(','), places = taken('--places', 'a,b').split(','), size = taken('--size', '1280x720'), once = Number(taken('--at-once', '2')), [from, to] = args.map((a) => resolve(a));
const town = JSON.parse(readFileSync(join(from, 'town.json'), 'utf8')), m = town.plan.middle, first = town.plan.hold + 1.35;
const Castle = {
  hall: { room: 0, corner: [15, 7.3], a: [[4.3, 12.2], [16, 5.2], 1], b: [[15.9, 3], [3.6, 10.2], 2] },
  kitchen: { room: 1, corner: [23.3, 7.3], a: [[11.6, 2.9], [3.4, 13.4], -1], b: [[4.1, 13.1], [9.5, 3.4], -2] },
  chapel: { room: 2, corner: [23.3, 7.3], a: [[0.9, 9], [12, 8.6], 5], b: [[2.4, 13.4], [12.4, 6], -3] },
  armoury: { room: 3, corner: [23.3, 7.3], a: [[10.9, 2.6], [3, 10.2], -2], b: [[1.7, 8.7], [11.5, 6.4], -2] },
  map: { room: 4, corner: [23.3, 7.3], a: [[1.6, 3.2], [10, 8.2], -11], b: [[10.6, 9.6], [2.6, 3.6], -9] },
  library: { room: 5, corner: [23.3, 7.3], a: [[11, 12.4], [2, 3.4], 6], b: [[2.2, 4.8], [12.6, 11.8], 5] },
  lord: { room: 8, corner: [23.3, 7.3], a: [[11, 2.4], [2.2, 8.6], -3], b: [[4.6, 9.4], [11.6, 3.2], -4] },
  nursery: { room: 9, corner: [23.3, 7.3], a: [[11.4, 2.6], [2.4, 8.6], -5], b: [[3.1, 8.9], [11, 3.4], -6] },
};
const Hour = { day: 1, morning: 0, candle: 3 };
const spots = [];
for (const [name, r] of Object.entries(Castle)) {
  if (only && !only.includes(name)) continue;
  const q = r.room % 4, turned = ([u, v]) => { const x = u + r.corner[0], z = v + r.corner[1], p = [[x, z], [z, -x], [-x, -z], [-z, x]][q]; return [m[0] + p[0], m[1] + p[1]]; };
  for (const k of places)
    for (const h of hours) {
      const [eye, aim, pitch] = r[k], a = turned(eye), b = turned(aim), up = eye[2] ?? 0;
      spots.push({ name: `${name} ${k} ${h}`, at: [a[0], first + 8 * (r.room >> 2) + up, a[1]], yaw: (Math.atan2(b[0] - a[0], b[1] - a[1]) * 180) / Math.PI, pitch, hour: h === 'day' && q === 0 ? 0 : Hour[h], fov: r.fov ?? 68 });
    }
}
const extra = join(from, 'town-rooms.json');
try { for (const s of JSON.parse(readFileSync(extra, 'utf8'))) for (const h of hours) if ((!only || only.includes(s.room)) && places.includes(s.place)) spots.push({ ...s, name: `${s.room} ${s.place} ${h}`, hour: Hour[h], fov: 68 }); } catch { }
mkdirSync(to, { recursive: true });
const run = promisify(execFile), each = Math.ceil(spots.length / once), here = new URL('shot.mjs', import.meta.url).pathname;
const said = await Promise.all(Array.from({ length: once }, async (_, k) => {
  const mine = spots.slice(k * each, (k + 1) * each), file = join(to, `spots-${k}.json`);
  if (!mine.length) return '';
  writeFileSync(file, JSON.stringify(mine));
  const { stdout, stderr } = await run('node', [here, from, to, '--size', size, '--spots', file, '--bare'], { maxBuffer: 1e8 });
  return stdout + stderr;
}));
console.log(said.join(''));
