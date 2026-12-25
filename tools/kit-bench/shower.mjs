// A shower coming on, filmed from one eye (#1110): one view of a views.json under "showers", drawn by the kit bench many moments to a run (the town, its shadows and the rain's roof are made once, only what the rain and the lamps change is drawn again), the drops falling at their own pace while the wetting runs "faster" times as fast, the rain growing and the lamps coming up from "lit" to "litTo". Writes <name>.mp4. Usage: node tools/kit-bench/shower.mjs <views.json> <folder> [--only name] [--part 1/8 (that share of the frames, drawn and kept; all the parts drawn, --join makes the film)] [--join].
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, readdirSync, renameSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { tools } from '../sky-bench/bench.mjs';
import { draw, meshesBuilt, sceneOptions } from './bench.mjs';
import { shotsOf } from './scenes.mjs';

const usage = 'usage: node tools/kit-bench/shower.mjs <views.json> <folder> [--only name] [--part 1/8] [--join]';

export function momentsOf({ seconds, rate, faster, grows, lit, litTo }) {
  let wet = 0;
  return Array.from({ length: Math.round(seconds * rate) }, (_, k) => {
    const clock = k / rate, share = Math.min(1, clock / grows), rain = 0.06 + 0.94 * share * share * (3 - 2 * share);
    wet += (rain * faster) / rate;
    return { name: String(k).padStart(4, '0'), clock, rain, rained: wet, lit: lit + (litTo - lit) * Math.min(1, clock / (0.8 * seconds)) };
  });
}

function main() {
  const args = process.argv.slice(2), taken = (name) => {
    const i = args.indexOf(`--${name}`);
    return i < 0 ? undefined : args.splice(i, 2)[1];
  };
  const only = taken('only'), part = taken('part'), joins = args.indexOf('--join');
  if (joins >= 0) args.splice(joins, 1);
  const [list, folder] = args;
  if (!list || !folder || args.length > 2) throw new Error(usage);
  const set = JSON.parse(readFileSync(list, 'utf8'));
  for (const film of (set.showers ?? []).filter((f) => !only || f.name === only)) {
    const { seconds, rate, faster, grows, litTo, ...view } = film, frames = join(resolve(folder), `${film.name}-frames`);
    mkdirSync(frames, { recursive: true });
    if (part || joins < 0) {
      const { args: words } = shotsOf({ ...set, views: [view] })[0], o = sceneOptions([set.key, film.name, frames, ...words]);
      const [n, of] = (part ?? '1/1').split('/').map(Number), all = momentsOf({ ...film, lit: o.lit }), each = Math.ceil(all.length / of);
      const wet = JSON.parse(execFileSync(tools().dotnet, [meshesBuilt(tools()), '-', 'wetting', ...all.map((m) => String(m.rained))], { maxBuffer: 1 << 26 }));
      const moments = all.map((m, k) => ({ ...m, wet: wet[k], rain: [m.rain, o.rain[1], o.rain[2]] })).slice((n - 1) * each, n * each);
      const { pictures } = draw({ ...o, moments });
      pictures.forEach((p, k) => renameSync(p, join(frames, `${moments[k].name}.png`)));
      console.log(`shower: ${film.name}, frames ${moments[0].name} to ${moments.at(-1).name}`);
    }
    if (part && joins < 0) continue;
    const have = readdirSync(frames).filter((f) => f.endsWith('.png')).length, want = Math.round(seconds * rate);
    if (have !== want) throw new Error(`${have} frames of ${want} are drawn`);
    execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate), '-i', join(frames, '%04d.png'), '-vf', 'scale=960:-2:flags=lanczos', '-c:v', 'libx264', '-preset', 'slow', '-crf', '24', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', join(resolve(folder), `${film.name}.mp4`)]);
  }
}

if (process.argv[1] && resolve(process.argv[1]).endsWith('shower.mjs')) main();
