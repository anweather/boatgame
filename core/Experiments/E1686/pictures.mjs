// The moving water's pictures (#1686): `node core/Experiments/E1686/pictures.mjs <folder> <name=gap,at,eye,sea,runs,face[,seconds apart]> ... [--at-once 4]` draws five moments of each beach through the sea bench (tools/sea-bench, its machine set up as its README says) over e1686's land, planks and coconuts adrift, and writes <name>-0.png to <name>-4.png and <name>.json: what it is, and which columns the gap lies between. gap 0 for a beach with none, eye sand|rise|raft|swimmer, sea light|fresh|strong, runs 0|1 the stream.
import { execFile, execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';
import { column, seas } from '../E1685/pictures.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../../..'), run = promisify(execFile);
const dotnet = existsSync('/opt/dotnet/dotnet') ? '/opt/dotnet/dotnet' : 'dotnet';
const args = process.argv.slice(2), many = args.indexOf('--at-once');
const atOnce = many < 0 ? 4 : Number(args.splice(many, 2)[1]);
const [folderAsked, ...asked] = args, folder = resolve(folderAsked), work = join(here, 'obj/pictures'), First = 2400;

mkdirSync(folder, { recursive: true });
mkdirSync(work, { recursive: true });
execFileSync(dotnet, ['build', join(here, 'E1686.csproj'), '-c', 'Release', '-o', join(work, 'e1686'), '-v', 'q']);
const env = { ...process.env, LP_NUM_THREADS: '1', DOTNET_ROOT: dirname(dotnet), PATH: `${dirname(dotnet)}:${process.env.PATH}` };

async function drawn({ name, spec, k }) {
  const [gap, at, eye, sea, runs, face, apart = '1'] = spec.split(','), world = First + k * Number(apart);
  const land = join(work, `${name}-${k}`), out = join(folder, `${name}-${k}.png`);
  const said = await run(dotnet, [join(work, 'e1686/e1686.dll'), 'film', land, gap, at, eye, String(seas[sea].wind), runs, String(world), face]);
  const kept = JSON.parse(readFileSync(join(land, 'land.json'), 'utf8'));
  const bed = [...`${gap},${at}`].reduce((h, c) => (h * 31 + c.charCodeAt(0)) % 999983, 7);
  await run('node', [join(root, 'tools/sea-bench/bench.mjs'), 'draw', '--land', land, '--out', out, '--hour', '12', '--weather', `humidity=0.3,wind=${seas[sea].wind}`, '--size', '1280x720',
    '--world', String(world), '--foam-step', '0.2', '--frames', '8', '--set', `_TrialBed=${bed}`, ...(eye === 'raft' ? ['--boat', '0,0,143,0', '--aboard', '1', '--wake-steps', '1'] : [])], { env, maxBuffer: 1 << 26 });
  rmSync(land, { recursive: true });
  rmSync(out.replace(/png$/, 'json'), { force: true });
  if (k === 0) writeFileSync(join(folder, `${name}.json`), JSON.stringify({ gap: Number(gap), at: Number(at), eye, sea, runs: Number(runs), apart: Number(apart), columns: kept.gap && kept.gap.map(column) }) + '\n');
  return said.stdout.trim();
}

const waiting = asked.flatMap((a) => {
  const [name, spec] = a.split('=');
  return [0, 1, 2, 3, 4].map((k) => ({ name, spec, k }));
}).filter(({ name, k }) => !existsSync(join(folder, `${name}-${k}.png`)));
const one = async (job) => {
  const began = Date.now(), said = await drawn(job);
  console.log(`${job.name}-${job.k} ${job.spec} ${((Date.now() - began) / 1000).toFixed(0)} s ${said}`);
};
if (!existsSync(join(root, 'tools/sea-bench/build')) && waiting.length) await one(waiting.shift());
await Promise.all(Array.from({ length: atOnce }, async () => {
  while (waiting.length) await one(waiting.shift());
}));
