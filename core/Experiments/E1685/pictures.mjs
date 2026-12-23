// The rip's pictures (#1685): `node core/Experiments/E1685/pictures.mjs <folder> <name=bed,width,at,eye,sea,light,rip[,face[,clock]]> ... [--at-once 4]` draws each through the sea bench (tools/sea-bench, its machine set up as its README says) over e1685's land, with the sea's shader as it stands but for the trial rip (shaders.mjs), and writes <name>.png with <name>.json beside it: what it shows, and which columns of the picture the gap lies between. bed plain|strip|bar, eye sand|rise|raft, sea light|fresh|strong, light noon|low, rip 0|1, clock in the world's seconds (2400).
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';
import { shadersMade } from './shaders.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../../..'), run = promisify(execFile);
const dotnet = existsSync('/opt/dotnet/dotnet') ? '/opt/dotnet/dotnet' : 'dotnet';
export const seas = { light: { wind: 1, high: 0.92 }, fresh: { wind: 2, high: 1.24 }, strong: { wind: 3, high: 2.08 } };
export const lights = { noon: '12', low: '17.4' };
const Wide = 1280, High = 720, Fov = 60;

export function column(tangent) {
  return Math.round(Wide / 2 + (tangent * High) / 2 / Math.tan((Fov * Math.PI) / 360));
}

async function drawn(folder, work, name, spec, env) {
  const [bed, width, at, eye, sea, light, rip, face = '0', world = '2400'] = spec.split(',');
  const land = join(work, name);
  await run(dotnet, [join(work, 'e1685/e1685.dll'), 'land', land, bed, width, at, eye, String(seas[sea].high), rip, face]);
  const kept = JSON.parse(readFileSync(join(land, 'land.json'), 'utf8'));
  const bedKey = [...`${bed},${width},${at}`].reduce((h, c) => (h * 31 + c.charCodeAt(0)) % 999983, 7);
  const out = join(folder, `${name}.png`);
  await run('node', [join(root, 'tools/sea-bench/bench.mjs'), 'draw', '--land', land, '--out', out, '--hour', lights[light], '--weather', `humidity=0.3,wind=${seas[sea].wind}`, '--size', `${Wide}x${High}`,
    '--world', world, '--foam-step', '0.2', '--set', `_RipBed=${bedKey}`, ...(eye === 'raft' ? ['--boat', '0,0,143,0', '--aboard', '1', '--wake-steps', '1'] : [])], { env, maxBuffer: 1 << 26 });
  rmSync(land, { recursive: true });
  writeFileSync(out.replace(/png$/, 'json'), JSON.stringify({ bed, width: Number(width), at: Number(at), eye, sea, light, rip: Number(rip), clock: Number(world), gap: kept.gap && kept.gap.map(column) }) + '\n');
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), many = args.indexOf('--at-once');
  const atOnce = many < 0 ? 4 : Number(args.splice(many, 2)[1]);
  const [folder, ...asked] = args, work = join(here, 'obj/pictures');
  mkdirSync(folder, { recursive: true });
  mkdirSync(work, { recursive: true });
  execFileSync(dotnet, ['build', here + '/E1685.csproj', '-c', 'Release', '-o', join(work, 'e1685'), '-v', 'q']);
  const env = { ...process.env, SEA_BENCH_SHADERS: shadersMade(work), SEA_BENCH_BUILD: join(work, 'bench'), LP_NUM_THREADS: '1', DOTNET_ROOT: dirname(dotnet), PATH: `${dirname(dotnet)}:${process.env.PATH}` };
  const waiting = asked.map((a) => a.split('=')).filter(([name]) => !existsSync(join(folder, `${name}.json`)));
  const first = existsSync(join(env.SEA_BENCH_BUILD, 'spv')) ? 0 : 1;
  const one = async ([name, spec]) => {
    const began = Date.now();
    await drawn(resolve(folder), work, name, spec, env);
    console.log(`${name} ${spec} ${((Date.now() - began) / 1000).toFixed(0)} s`);
  };
  if (first && waiting.length) await one(waiting.shift());
  await Promise.all(Array.from({ length: atOnce }, async () => {
    while (waiting.length) await one(waiting.shift());
  }));
}
