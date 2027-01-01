// The clouds at a low sun, every way they are met (#1762, 686): five covers by sunset, 10, 20 and 30 minutes after it and first light, from 4, 30, 250 and 1,000 m, toward the glow and away, 200 pictures: node tools/sky-bench/low-sun-views.mjs <folder> [--only c65,-toward] [--size 320x180] [--sheet a.jpg] [--count] [--kept], four at once (some twelve minutes for all; --kept leaves what is drawn already). --only keeps the names that hold every word said; a name is cover-time-height-way (c20-10min-30m-toward). --count says of each picture how many dots within its clouds are a bright line (heaps-at-dusk.test.mjs). SKY_BENCH_SHADERS draws another version's.
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url));
export const covers = { c20: 'humidity=0.5,overcast=0.2', c50: 'humidity=0.8,overcast=0.5', c65: 'humidity=0.8,overcast=0.65', c80: 'humidity=0.8,overcast=0.8', c95: 'humidity=0.8,overcast=0.95' };
export const times = { sunset: '18', '10min': '18.167', '20min': '18.333', '30min': '18.5', dawn: '5.75' };
export const heights = { '4m': '4', '30m': '30', '250m': '250', '1000m': '1000' }, ways = { toward: 'sun', away: 'sun+180' };

export function lowSunViews() {
  return Object.keys(covers).flatMap((c) => Object.keys(times).flatMap((t) => Object.keys(heights).flatMap((h) => Object.keys(ways).map((w) => ({
    name: `${c}-${t}-${h}-${w}`,
    args: ['--x', '41200', '--z', '72', '--hour', times[t], '--eye', heights[h], '--yaw', ways[w], '--pitch', '14', '--fov', '60', '--weather', covers[c]],
  })))));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const own = process.argv.slice(2), value = (n, otherwise) => (own.includes(`--${n}`) ? own[own.indexOf(`--${n}`) + 1] : otherwise);
  const folder = resolve(own[0]), only = value('only', '').split(',').filter(Boolean), size = value('size', '320x180');
  mkdirSync(folder, { recursive: true });
  const views = lowSunViews().filter((v) => only.every((o) => v.name.includes(o))), picture = (v) => join(folder, `${v.name}.png`), jobs = views.filter((v) => !own.includes('--kept') || !existsSync(picture(v).replace(/png$/, 'json')));
  let failed = 0;
  const next = async () => {
    for (let v = jobs.shift(); v; v = jobs.shift()) await new Promise((done) => execFile(process.execPath, [join(here, 'bench.mjs'), 'draw', ...v.args, '--size', size, '--mask', '--out', picture(v)],
      { maxBuffer: 1 << 26, env: { ...process.env, LP_NUM_THREADS: '1' } }, (e, out, err) => {
        if (e) console.log(`${v.name}: ${err.trim().split('\n').pop()}`, failed++);
        done();
      }));
  };
  await Promise.all([1, 2, 3, 4].map(next));
  if (own.includes('--count')) for (const v of views) console.log(`${v.name} ${execFileSync(process.execPath, [join(here, 'heaps-at-dusk.test.mjs'), picture(v)], { encoding: 'utf8' }).split('.png ')[1].trim()}`);
  if (value('sheet')) execFileSync('python3', ['-c', `
import sys
from PIL import Image, ImageDraw
out, across, names = sys.argv[1], 8, sys.argv[2:]
w, h = Image.open(names[0]).size
sheet = Image.new('RGB', (w * across, h * ((len(names) + across - 1) // across)))
for i, name in enumerate(names):
    one = Image.open(name).convert('RGB')
    ImageDraw.Draw(one).text((4, 3), name.split('/')[-1][:-4], fill='white', stroke_width=1, stroke_fill='black')
    sheet.paste(one, (i % across * w, i // across * h))
sheet.save(out, quality=88)
`, resolve(value('sheet')), ...views.map(picture)]);
  process.exitCode = failed ? 1 : 0;
}
