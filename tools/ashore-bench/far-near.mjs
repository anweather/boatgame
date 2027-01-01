// Holds an island's far shape to the island itself, where the one takes the other's place: home (or a made island by its key) drawn both ways from 2.2 km off its middle, the way the game measures it, from two sides by noon, by a low sun and under a shut sky (three benches at once, a minute and a half), then the mean colour of 21 patches of the slopes and the outline set against each other (far_near.py). Exits 1 when they have drifted apart. Usage: node tools/ashore-bench/far-near.mjs <folder> [--island <key>] [--sides 0,180] [--away 1000] [--fov 15] [--lights noon,low] [--as-played: the cliffs in broken layers and the old land, as a build has them] [--judge]
import { execFile, spawnSync } from 'node:child_process';
import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from '../sky-bench/bench.mjs';
import { compiled, dllOf } from './bench.mjs';

const here = dirname(fileURLToPath(import.meta.url));
export const Away = 2200, Fov = 15;
export const limits = { mean: 4, worst: 10, outline: 1.5, outlineMost: 3.5 };
export const lights = { noon: ['--hour', '12', '--weather', 'humidity=0.45'], low: ['--hour', '17.4', '--weather', 'humidity=0.45'], shut: ['--hour', '12', '--weather', 'humidity=0.9,overcast=1'] };

export const eyesOf = (sides, away = Away) => sides.flatMap((s) => ['near', 'far', 'none'].map((k) => `mid${away}@${s}~${k}`));
export const pictureOf = (folder, light, kind, side, away = Away) => join(folder, `${light}-${`mid${away}@${side}~${kind}`.replace(/[^a-z0-9.]+/gi, '_')}.png`);

export function tooFar(said) {
  const over = [];
  if (said.apart.mean > limits.mean) over.push(`the slopes' patches ${said.apart.mean} apart on average (${limits.mean} at most)`);
  if (said.apart.worst > limits.worst) over.push(`the worst patch ${said.apart.worst} apart (${limits.worst})`);
  if (said.outline.mean > limits.outline) over.push(`the outline ${said.outline.mean} dots off on average (${limits.outline})`);
  if (said.outline['most of 95 in 100'] > limits.outlineMost) over.push(`the outline ${said.outline['most of 95 in 100']} dots off at 95 in a hundred (${limits.outlineMost})`);
  return over;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), value = (n, otherwise) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : otherwise);
  const folder = resolve(args[0]), island = value('island', 'home'), sides = value('sides', '0,180').split(',').map(Number), away = Number(value('away', Away)), fov = Number(value('fov', Fov));
  const asPlayed = args.includes('--as-played') ? ['--cliffs', '--layers', '--old-land', ...(args.includes('--no-columns') ? ['--no-columns'] : [])] : [], asked = value('lights', Object.keys(lights).join(',')).split(',');
  mkdirSync(folder, { recursive: true });
  if (!args.includes('--judge')) {
    dllOf(tools());
    compiled(tools());
    const drawn = ([light, more]) => new Promise((done, fail) => execFile(process.execPath, [join(here, 'bench.mjs'), 'draw', '1', island, folder, '--name', light, '--plants', '--eyes', eyesOf(sides, away).join(','), '--size', '1280x720', '--fov', String(fov), ...asPlayed, ...more], { maxBuffer: 1 << 28 }, (e, _, err) => (e ? fail(new Error(`${light}: ${err.slice(0, 600)}`)) : done())));
    await Promise.all(asked.map((l) => [l, lights[l]]).map(drawn));
  }
  let failed = 0;
  const all = {};
  for (const light of asked) for (const side of sides) {
    const r = spawnSync('python3', [join(here, 'far_near.py'), ...['near', 'far', 'none'].map((k) => pictureOf(folder, light, k, side, away)), String(fov)], { encoding: 'utf8' });
    if (r.status) throw new Error(r.stderr);
    const said = JSON.parse(r.stdout), over = tooFar(said);
    all[`${light} ${side}`] = said;
    if (over.length) failed++;
    console.log(`far-near: ${light}, side ${side}: patches ${said.apart.mean} apart, ${said.apart.worst} at worst, ${said.lighter} lighter; outline ${said.outline.mean} dots off, ${said.outline['most of 95 in 100']} at 95 in a hundred${over.length ? `: APART, ${over.join('; ')}` : ''}`);
  }
  writeFileSync(join(folder, 'far-near.json'), JSON.stringify(all, null, 1) + '\n');
  console.log(failed ? `far-near: ${failed} of ${Object.keys(all).length} views have drifted apart` : 'far-near: the far shape is the island');
  process.exit(failed ? 1 : 0);
}
