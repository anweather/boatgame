// What one hears on the bench of the page `a-day-above-the-clouds`, as numbers: the made page's own list and hearing, asked ten times a second through a whole day in a stand-in wind (no walls), and each sound's loudest moment in every stretch of the day. Usage: node tools/above-page/heard.mjs [<day>]
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { heard } from '../walk-page/page/sound.js';
import { dayAt, Long } from '../walk-page/page/dayplan.js';
import { TownHearing$ } from '../walk-page/page/rules.js';

const here = dirname(fileURLToPath(import.meta.url)), town = JSON.parse(readFileSync(join(here, 'out/sound-peak-crown.json'), 'utf8')), day = Number(process.argv[2] ?? 12), ear = [239.1, 97.6, 350], open = 0.8, Stretch = 28, all = new Map(), loudest = [];
for (let s = 0; s < Long; s += 0.1) {
  const plan = dayAt(day, s), hour = ((plan.hour % 24) + 24) % 24, clock = 40000 + s, k = Math.floor(s / Stretch), air = TownHearing$.ShareAt(town.wind.day, hour) * open * TownHearing$.WindAt(clock) * plan.airs;
  let sum = 0;
  for (const h of heard(town, { rooms: [], canopies: [] }, ear, { clock, hour, air, over: 0.5, from: [1, 0, 0] })) {
    const name = town.sounds[Number(h.key.split(' ')[0])]?.name ?? h.clip, row = all.get(name) ?? all.set(name, Array(Math.ceil(Long / Stretch)).fill(0)).get(name);
    row[k] = Math.max(row[k], h.loud);
    sum += h.loud ** 2;
  }
  loudest[k] = Math.max(loudest[k] ?? 0, Math.sqrt(sum));
}
const line = (n, r) => console.log(n.padEnd(36), r.map((v) => (v < 0.004 ? '   .' : v.toFixed(2))).join(' '));
line('from second', loudest.map((_, k) => k * Stretch));
line('hour', loudest.map((_, k) => dayAt(day, k * Stretch + Stretch / 2).hour % 24));
for (const [n, r] of [...all].sort((a, b) => Math.max(...b[1]) - Math.max(...a[1]))) if (Math.max(...r) >= 0.004) line(n, r);
line('all together', loudest);
