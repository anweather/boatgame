// The whole set of a place's pictures by the kit bench's scene, four at a time: the eyes and the lights from tools/kit-bench/views/<place>.json, each picture <view>-<light>.jpg. Usage: node tools/kit-bench/views.mjs <place> <folder> [--only market-dusk,green] [--fine 1] [--at-once 4].
import { execFile, execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2);
const value = (name) => {
  const i = args.indexOf(`--${name}`);
  return i < 0 ? undefined : args.splice(i, 2)[1];
};
const only = value('only')?.split(','), fine = value('fine') ?? '2', atOnce = Number(value('at-once') ?? 4);
const [place, folder] = args;
if (!folder) throw new Error('views.mjs <place> <folder> [--only market-dusk,green] [--fine 1] [--at-once 4]');
const set = JSON.parse(readFileSync(join(here, 'views', `${place}.json`), 'utf8')), out = resolve(folder), raw = join(out, 'raw');
mkdirSync(raw, { recursive: true });
const built = join(here, 'build/kitmeshes');
execFileSync('dotnet', ['build', join(here, 'Meshes'), '-c', 'Release', '-o', built, '-v', 'q', '--nologo'], { stdio: ['ignore', 'ignore', 'inherit'] });
writeFileSync(join(built, 'kitmeshes.dll'), readFileSync(join(built, 'kitmeshes.dll')));
const shots = Object.entries(set.views).flatMap(([name, v]) => v.in.map((light) => ({ name: `${name}-${light}`, view: name, v, light }))).filter((s) => !only || only.includes(s.name) || only.includes(s.view));
const began = Date.now();
const shoot = ({ name, v, light }) => new Promise((done, fail) => {
  const more = ['--eye', v.eye, '--at', v.at, '--fov', v.fov, '--size', set.size, '--reach', v.reach ?? 420, '--whole', v.whole ?? 110, '--fine', fine, ...set.lights[light]].map(String);
  execFile('node', [join(here, 'bench.mjs'), 'scene', set.place, name, raw, ...more], { maxBuffer: 1 << 26 }, (e, _, said) => {
    if (e) return fail(new Error(`${name}: ${said || e.message}`));
    execFileSync('python3', ['-c', 'import sys;from PIL import Image;Image.open(sys.argv[1]).convert("RGB").save(sys.argv[2],quality=88)', join(raw, `${set.place}-${name}-given.png`), join(out, `${name}.jpg`)]);
    done();
  });
});
const waiting = [...shots];
await Promise.all(Array.from({ length: atOnce }, async () => {
  for (let s = waiting.shift(); s; s = waiting.shift()) await shoot(s);
}));
rmSync(raw, { recursive: true });
console.log(`views: ${shots.length} pictures in ${((Date.now() - began) / 1000).toFixed(0)} s, in ${out}`);
