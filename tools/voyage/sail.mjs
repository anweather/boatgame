// Draws a shot of the voyage at sea: shots/<name>.mjs says for each second how the raft, her crew, the waves and the light stand (a view of raft.mjs), and the raft's own bench draws each frame, a few at once. Usage: node tools/voyage/sail.mjs <name> [--places folder of worktrees] [--rough] [--workers 4] [--size 1280x720]
import { spawn, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), build = join(here, 'build');
const args = process.argv.slice(2), value = (name, usual) => (args.includes(`--${name}`) ? args.splice(args.indexOf(`--${name}`), 2)[1] : usual);
const rough = args.includes('--rough') && args.splice(args.indexOf('--rough'), 1).length > 0, places = value('places', resolve(here, '../../..')), workers = Number(value('workers', 4)), size = value('size', '1280x720').split('x').map(Number), share = value('share'), first = value('from');
process.env.PATH = `/opt/dotnet:${process.env.PATH}`;

const [name] = args, shot = await import(join(here, 'shots', `${name}.mjs`)), count = Math.round(shot.seconds * 24), out = join(build, rough ? `${name}-rough` : name);
const frames = Array.from({ length: count }, (_, i) => i).filter((i) => !rough || i % 12 === 0 || i === count - 1);

if (share !== undefined) {
  const { picture } = await import(join(places, 'raft/tools/kit-bench/raft.mjs'));
  for (let i = Number(share); i < frames.length; i += workers) {
    const n = frames[i], file = `${String(n).padStart(6, '0')}`;
    if (existsSync(join(out, `${file}.png`))) continue;
    picture(file, { ...shot.view(n / 24), size: rough ? [640, 360] : size }, out, 2);
    console.log(n);
  }
} else {
  if (value('go-on') === undefined && !args.includes('--go-on')) rmSync(out, { recursive: true, force: true });
  mkdirSync(out, { recursive: true });
  const began = Date.now();
  await Promise.all(Array.from({ length: workers }, (_, i) => new Promise((done, fail) => {
    setTimeout(() => {
      const p = spawn('node', [fileURLToPath(import.meta.url), name, '--places', places, '--workers', String(workers), '--size', size.join('x'), '--share', String(i), ...(rough ? ['--rough'] : [])], { stdio: ['ignore', 'ignore', 'pipe'], env: { ...process.env, LP_NUM_THREADS: String(Math.max(1, Math.floor(4 / workers))) } });
      let said = '';
      p.stderr.on('data', (d) => (said += d));
      p.on('close', (c) => (c === 0 ? done() : fail(new Error(said || 'a worker was stopped'))));
    }, i && !existsSync(join(places, 'raft/tools/kit-bench/build/kitmeshes/kitmeshes.dll')) ? 60000 : i * 700);
  })));
  console.log(`voyage: ${name}: ${readdirSync(out).length} pictures in ${out}, ${((Date.now() - began) / 1000 / frames.length).toFixed(2)} s a frame`);
  if (rough) spawnSync('python3', ['-c', `
import sys
from pathlib import Path
from PIL import Image
fs = sorted(Path(sys.argv[1]).glob('*.png'))
s = Image.new('RGB', (1920, 360 * -(-len(fs) // 3)))
for i, f in enumerate(fs): s.paste(Image.open(f), (i % 3 * 640, i // 3 * 360))
s.save(Path(sys.argv[1]) / 'sheet.jpg', quality=88)
`, out]);
}
