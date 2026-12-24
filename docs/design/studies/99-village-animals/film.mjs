// The village's animals by the kit bench: `node docs/design/studies/99-village-animals/film.mjs <folder> <view> [still]`, a view of views.json with its eye and what it looks at in the village's own frame (u across, v toward the sea from the fire, metres up), drawn in pieces of six frames, three at a time, and joined by ffmpeg into a .gif; still draws its first frame alone, large. BENCH_PEOPLE names the near figures (../149-villages-alive/README.md).
import { execFile, execFileSync } from 'node:child_process';
import { copyFileSync, mkdirSync, readFileSync, readdirSync, renameSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = join(here, '../../../..'), [to, name, still] = process.argv.slice(2);
const set = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8')), v = set.views.find((x) => x.name === name), lights = JSON.parse(readFileSync(join(here, '../149-villages-alive/views.json'), 'utf8')).lights;
const { middle, toSea } = set, at = ([u, w, up]) => [middle[0] + toSea[1] * u + toSea[0] * w, up, middle[1] - toSea[0] * u + toSea[1] * w].map((n) => n.toFixed(3)).join(',');
const out = resolve(to), frames = join(out, name), rate = v.rate ?? 8, all = still ? 1 : Math.round(v.seconds * rate), piece = 6;
rmSync(frames, { recursive: true, force: true });
mkdirSync(frames, { recursive: true });
const light = Object.entries(lights[v.light]).flatMap(([k, a]) => [`--${k}`, String(a)]);
const pieces = Array.from({ length: Math.ceil(all / piece) }, (_, i) => i);
const drawn = (i) => new Promise((done, fail) => {
  const raw = join(out, `${name}-raw${i}`), many = Math.min(piece, all - i * piece);
  const args = [join(root, 'tools/kit-bench/bench.mjs'), 'scene', 'home-village', name, raw, '--eye', at(v.eye), '--at', at(v.at), '--fov', v.fov, '--size', still ? '1280x720' : '640x360', '--reach', 160, '--fine', still ? 2 : 1, ...light, '--hour', v.hour, '--beasts', v.beasts ?? '1', '--film', `${many},${rate},${(v.from ?? 0) + (i * piece) / rate}`];
  execFile('node', args.map(String), { maxBuffer: 1 << 26 }, (e, said, wrong) => {
    if (e) return fail(new Error(wrong || e.message));
    if (i === 0) console.log(said.split('\n').filter((l) => /beasts|fish|held/.test(l)).join('\n'));
    for (const f of readdirSync(raw).filter((x) => x.endsWith('.png'))) renameSync(join(raw, f), join(frames, `${String(i * piece + Number(f.match(/(\d{4})\.png$/)[1])).padStart(4, '0')}.png`));
    rmSync(raw, { recursive: true });
    done();
  });
});
await Promise.all([0, 1, 2].map(async () => {
  for (let i = pieces.shift(); i !== undefined; i = pieces.shift()) await drawn(i);
}));
if (still) copyFileSync(join(frames, '0000.png'), join(out, `${name}.png`));
else execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate), '-i', join(frames, '%04d.png'), '-vf', 'split[a][b];[a]palettegen=max_colors=160[p];[b][p]paletteuse=dither=bayer:bayer_scale=4', join(out, `${name}.gif`)]);
console.log(`${name}: ${all} frames`);
