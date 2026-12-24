#!/usr/bin/env node
// The last basket out of the cloud, drawn without Unity (brief 411): node tools/peak-bench/ride.mjs <folder> [--from -30] [--to 15] [--step 5] [--part 0/3] [--size 640x360] [--frames 12] draws what one sees from the basket at so many seconds before (-) and after the clouds' top (Out, WayUpAir.OutAt), at the pace of a basket nobody brakes, by the game's own sea, sky, clouds before land and mountain, on the rope PeakPitch gives; what the picture has not is the basket itself and one's shadow on the cloud (cloud-peak ghost lays that over). --built: the mountain made by an earlier run is taken.
import { existsSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { drawn, landMade } from './real.mjs';

export const Foot = [177.1, 1390, -169.4], Head = [154, 2229.04, 82.05], Sea = 2225, EyeHigh = 1.62;

export function rides(high) {
  const t = (high - Foot[1]) / (Head[1] - Foot[1]), at = Foot.map((v, i) => v + (Head[i] - v) * t);
  return [at[0], at[1] - Sea + EyeHigh, at[2]];
}

export const Out = 2060, Pace = 6.72;

const turns = [[-30, 296, 12], [-13, 300, 8], [-9, 346, -13], [-4.5, 346, -12], [-1, 296, 4], [3, 274, 6], [8, 262, 5], [11, 292, 26], [15, 312, 50]];

export function looks(seconds) {
  const k = Math.max(1, turns.findIndex(([t]) => t >= seconds)), [a, b] = [turns[k - 1], turns[k]], t = Math.min(1, Math.max(0, (seconds - a[0]) / (b[0] - a[0]))), soft = t * t * (3 - 2 * t);
  return { yaw: a[1] + (b[1] - a[1]) * soft, pitch: a[2] + (b[2] - a[2]) * soft };
}

const [, script, folder, ...args] = process.argv;
if (script && resolve(script) === fileURLToPath(import.meta.url)) {
  const value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
  const from = Number(value('from', '-30')), to = Number(value('to', '15')), step = Number(value('step', '5')), [part, parts] = value('part', '0/1').split('/').map(Number);
  if (!args.includes('--built') || !existsSync(join(dirname(fileURLToPath(import.meta.url)), 'build/real/land'))) await landMade(false);
  for (let k = part; from + k * step <= to + 1e-6; k += parts) {
    const seconds = from + k * step, eye = rides(Out + seconds * Pace), { yaw, pitch } = looks(seconds), turn = (yaw * Math.PI) / 180, flat = Math.cos((pitch * Math.PI) / 180);
    const at = [eye[0] + Math.sin(turn) * flat, eye[1] + Math.sin((pitch * Math.PI) / 180), eye[2] + Math.cos(turn) * flat];
    drawn({ name: `ride${String(Math.round((seconds + 100) * 10)).padStart(4, '0')}`, eye, at, whole: true, fov: 70, hour: Number(value('hour', '11.2')), weather: value('weather', 'humidity=0.6,overcast=0.95,wind=2.5'), world: 1000 }, { out: resolve(folder), size: value('size', '640x360'), frames: value('frames', '12') });
  }
}
