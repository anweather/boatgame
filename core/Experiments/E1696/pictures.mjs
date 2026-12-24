// The pictures of a reef from each eye aboard (#1696): `node core/Experiments/E1696/pictures.mjs <folder> <way,eye,off,light,wind,bed[,sails]> ... [--at-once 4]` draws each through the sea bench (its machine set up as its README says) into <folder>/<way>-<eye>-<off>-<light>-<wind>-<bed>.png with a .json beside it: way reef|gap; eye wheel|bow|nest|raft; off the metres from her stem to where the water is too thin for her; light noon|ahead|behind|grey (ahead and behind, a low sun); wind light|fresh; bed home|bare (no reef); sails how much of them is set, 0 to 1 (0). `all` for the 240 over whole reef; a picture already there is kept. The lights are drawn one after another, so each place's foam is laid once.
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../../..'), run = promisify(execFile);
export const lights = { noon: ['12', 'humidity=0.3'], ahead: ['17.2', 'humidity=0.3'], behind: ['6.8', 'humidity=0.3'], grey: ['11', 'humidity=0.9,overcast=1,mid=0.8'] };
export const winds = { light: 1, fresh: 2 }, eyes = ['wheel', 'bow', 'nest', 'raft'], offs = [150, 100, 60, 40, 20], beds = ['home', 'bare'];
export const Pitch = -6, Fov = 60, Size = [1280, 720], Raft = { up: 1.9, back: 2, right: 0 };

export function placed(ways, way, eye, off) {
  const { lip, yaw } = ways.ways[way], e = eye === 'raft' ? Raft : ways.eyes[eye], a = (yaw * Math.PI) / 180, f = [Math.sin(a), Math.cos(a)];
  const at = (along, right) => [lip[0] + f[0] * along + f[1] * right, lip[1] + f[1] * along - f[0] * right];
  return { eye: at(-off - e.back, e.right), up: e.up, stem: at(-off, 0), yaw };
}

export const all = () => Object.keys(lights).flatMap((light) => Object.keys(winds).flatMap((wind) => beds.flatMap((bed) => offs.flatMap((off) => eyes.filter((e) => e !== 'raft').map((eye) => ['reef', eye, off, light, wind, bed].join(','))))));

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), many = args.indexOf('--at-once'), atOnce = many < 0 ? 4 : Number(args.splice(many, 2)[1]);
  const folder = resolve(args[0]), work = join(here, 'obj/pictures'), e1696 = join(work, 'e1696/e1696.dll');
  mkdirSync(folder, { recursive: true });
  mkdirSync(work, { recursive: true });
  execFileSync('dotnet', ['build', join(here, 'E1696.csproj'), '-c', 'Release', '-o', join(work, 'e1696'), '-v', 'q']);
  const ways = JSON.parse(execFileSync('dotnet', [e1696, 'ways'], { encoding: 'utf8' })), made = new Map();
  const once = (key, make) => {
    if (!made.has(key)) made.set(key, make());
    return made.get(key);
  };
  const land = (way, eye, off, bed) => once(bed === 'bare' ? bed : `${way}-${eye}-${off}`, async () => {
    const into = join(work, bed === 'bare' ? bed : `${way}-${eye}-${off}`), at = placed(ways, way, eye, off).eye;
    if (existsSync(join(into, 'done'))) return into;
    await run('dotnet', [e1696, 'land', into, bed, ...at.map(String)]);
    writeFileSync(join(into, 'raft-triangles.bin'), Buffer.alloc(statSync(join(into, 'raft-triangles.bin')).size));
    writeFileSync(join(into, 'done'), '');
    return into;
  });
  const hull = (way, off, sails) => once(`${way}-${off}-${sails}`, async () => {
    const into = join(work, `hull-${way}-${off}${sails === '0' ? '' : `-${sails}`}`), { stem, yaw } = placed(ways, way, 'bow', off);
    await run('dotnet', [e1696, 'hull', into, ...stem.map(String), String(yaw), sails]);
    return into;
  });
  const env = { ...process.env, LP_NUM_THREADS: '1' };
  const waiting = (args.slice(1).flatMap((a) => (a === 'all' ? all() : [a]))).filter((a) => !existsSync(join(folder, `${a.replaceAll(',', '-')}.json`)));
  const one = async (asked) => {
    const [way, eye, off, light, wind, bed, sails = '0'] = asked.split(','), p = placed(ways, way, eye, Number(off)), began = Date.now();
    const ship = eye === 'raft' ? [] : ['--hull', await hull(way, Number(off), sails)], [hour, air] = lights[light];
    await run('node', [join(root, 'tools/sea-bench/bench.mjs'), 'draw', '--beach-from', await land(way, eye, Number(off), bed), ...ship, '--x', String(p.eye[0]), '--z', String(p.eye[1]), '--eye', String(p.up), '--yaw', String(p.yaw),
      '--pitch', String(Pitch), '--fov', String(Fov), '--size', Size.join('x'), '--hour', hour, '--weather', `${air},wind=${winds[wind]}`, '--foam-seconds', '12', '--foam-step', '0.2', '--wet-seconds', '0.4', '--out', join(folder, `${asked.replaceAll(',', '-')}.png`)], { env, maxBuffer: 1 << 26 });
    console.log(`${asked} ${((Date.now() - began) / 1000).toFixed(0)} s`);
  };
  if (!existsSync(join(root, 'tools/sea-bench/build/spv')) && waiting.length) await one(waiting.shift());
  await Promise.all(Array.from({ length: atOnce }, async () => {
    while (waiting.length) await one(waiting.shift());
  }));
}
