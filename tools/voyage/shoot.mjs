// Draws a shot of the voyage from shots/<name>.json: the place's own bench makes the scene in its worktree (prepare.mjs), record.mjs keeps it with every frame's globals, a few reels draw the frames side by side, and they are kept as pictures cut.py reads. Usage: node tools/voyage/shoot.mjs <name> [--places folder of worktrees] [--rough (a small still each half second, on one sheet)] [--workers 4] [--size 1280x720] [--frames a,b,c]
import { spawn, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), build = join(here, 'build');

export function reelBuilt() {
  const out = join(build, 'reel'), from = [join(here, 'reel.c'), join(here, '../sky-bench/host.c')];
  mkdirSync(build, { recursive: true });
  if (!existsSync(out) || from.some((f) => statSync(f).mtimeMs > statSync(out).mtimeMs)) {
    const r = spawnSync('cc', ['-O2', '-march=native', '-o', out, from[0], '-lvulkan', '-lm'], { encoding: 'utf8' });
    if (r.status) throw new Error(r.stderr);
  }
  return out;
}

export async function reeled(folder, still, frames, { workers = 4, again = false } = {}) {
  const reel = reelBuilt(), began = Date.now(), env = { ...process.env, VK_DRIVER_FILES: '/usr/share/vulkan/icd.d/lvp_icd.json', VK_ICD_FILENAMES: '/usr/share/vulkan/icd.d/lvp_icd.json', LP_NUM_THREADS: String(Math.max(1, Math.floor(4 / workers))) };
  const run = (i, last) => new Promise((done, fail) => {
    const p = spawn(reel, [folder, still, i, Math.min(workers, frames), ...(again ? ['again'] : [])].map(String), { env, stdio: ['ignore', 'ignore', 'pipe'] });
    let said = '';
    p.stderr.on('data', (d) => (said += d));
    p.on('close', (c) => (c === 0 ? done() : last ? fail(new Error(`a reel stopped: ${said}`)) : done(i)));
  });
  const stopped = (await Promise.all(Array.from({ length: Math.min(workers, frames) }, (_, i) => run(i)))).filter((i) => i !== undefined);
  for (const i of stopped) await run(i, true);
  return (Date.now() - began) / 1000;
}

export async function shoot(name, { places, rough, workers, size = '1280x720', only }) {
  const shot = JSON.parse(readFileSync(join(here, 'shots', `${name}.json`), 'utf8')), kept = join(build, rough ? `${name}-rough` : name), said = join(build, `.${name}.said`);
  const count = (shot.frames = Math.round(shot.seconds * (shot.fps ?? 24)));
  if (rough) shot.only = Array.from({ length: Math.ceil(count / 12) }, (_, i) => Math.min(count - 1, i * 12));
  if (only) shot.only = only;
  const asked = join(build, `.${name}.json`), tree = resolve(places, shot.tree), stand = shot.stand ?? shot.keys[0];
  mkdirSync(build, { recursive: true });
  writeFileSync(asked, JSON.stringify(shot));
  const views = shot.light ? JSON.parse(readFileSync(join(tree, shot.light[0]), 'utf8')).lights[shot.light[1]] : {}, light = { ...views, ...shot.more };
  const args = ['--import', join(here, 'record.mjs'), join(tree, 'tools/kit-bench/bench.mjs'), 'scene', shot.key, 'voyage', join(build, `.${name}`), '--eye', stand.eye.join(), '--at', stand.at.join(), '--fov', String(shot.keys[0].fov ?? shot.fov ?? 62), '--size', rough ? '640x360' : size, ...Object.entries(light).flatMap(([k, v]) => [`--${k}`, String(v)])];
  const chunk = shot.film ?? Infinity, wanted = shot.only ?? Array.from({ length: count }, (_, n) => n), pieces = [];
  for (let i = 0; i < wanted.length; i += rough ? 1 : Math.min(chunk, wanted.length)) pieces.push(shot.film ? wanted.slice(i, i + (rough ? 1 : chunk)) : wanted);
  if (rough && !shot.film) pieces.length = 1;
  rmSync(kept, { recursive: true, force: true });
  mkdirSync(kept, { recursive: true });
  for (const piece of pieces) {
  if (shot.film) {
    writeFileSync(asked, JSON.stringify({ ...shot, only: piece }));
    const f = args.indexOf('--film');
    if (f >= 0) args.splice(f, 2);
    args.push('--film', `${piece.length + 1},24,${(shot.clock ?? 0) + (piece[0] - 1) / 24}`);
  }
  const began = Date.now(), r = spawnSync('node', args, { cwd: tree, encoding: 'utf8', maxBuffer: 1 << 28, env: { ...process.env, VOYAGE_SHOT: asked, VOYAGE_SAID: said, VOYAGE_MESHES: join(tree, 'tools/kit-bench/build/kitmeshes/kitmeshes.dll'), PATH: `/opt/dotnet:${process.env.PATH}` } });
  if (r.status || !existsSync(said)) throw new Error(`${name}: ${r.stderr || r.stdout}`);
  if (r.stdout.trim()) console.log(r.stdout.trim());
  const s = JSON.parse(readFileSync(said, 'utf8'));
  rmSync(said);
  console.log(`voyage: ${name} made ready in ${((Date.now() - began) / 1000).toFixed(0)} s: ${s.frames} frames`);
  const seconds = await reeled(s.folder, s.still, s.frames, { workers: rough ? workers : 4, again: shot.again });
  const drawn = readdirSync(join(s.folder, 'frames')).filter((f) => f.endsWith('.rgb')).length;
  if (drawn !== s.frames) throw new Error(`${name}: ${drawn} of ${s.frames} frames were drawn`);
  const p = spawnSync('python3', [join(here, 'keep.py'), join(s.folder, 'frames'), kept, String(s.width), String(s.height), ...(rough && piece === pieces.at(-1) ? ['sheet'] : [])], { encoding: 'utf8' });
  if (p.status) throw new Error(p.stderr);
  rmSync(s.folder, { recursive: true });
  console.log(`voyage: ${name}: ${readdirSync(kept).length} pictures in ${kept}, ${(seconds / s.frames).toFixed(2)} s a frame`);
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), value = (name, usual) => (args.includes(`--${name}`) ? args.splice(args.indexOf(`--${name}`), 2)[1] : usual);
  const rough = args.includes('--rough') && args.splice(args.indexOf('--rough'), 1).length > 0, places = value('places', resolve(here, '../../..')), workers = Number(value('workers', 4)), size = value('size'), only = value('frames')?.split(',').map(Number);
  for (const name of args) await shoot(name, { places, rough, workers, size, only });
}
