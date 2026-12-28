// Films a game that was played on the chair's page out of its moves (play.mjs serve --log keeps them): plays them again, four browsers each drawing its share, and joins the pictures. Usage: node tools/hollow-page/film.mjs <moves file> <film.mp4> [--size 640x360] [--rate 8] [--fast 1].
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { begun } from './play.mjs';

const args = process.argv.slice(2), taken = (n, other) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : other), size = taken('size', '640x360').split('x').map(Number), rate = Number(taken('rate', 8)), fast = Number(taken('fast', 1)), [from, to] = args, moves = readFileSync(from, 'utf8').split('\n').filter(Boolean), folder = mkdtempSync(join(tmpdir(), 'chair-film-'));
const Share = 40, Many = 4;
await Promise.all(Array.from({ length: Many }, async (_, k) => {
  const game = await begun({ size, film: folder, rate, keeps: (i) => Math.floor(i / Share) % Many === k });
  for (const m of moves) await game.does(m);
  if (k === 0) console.log(`${game.filmed()} pictures`);
  await game.close();
}));
execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', String(rate * fast), '-i', join(folder, '%05d.jpg'), '-c:v', 'libx264', '-crf', '27', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', to]);
rmSync(folder, { recursive: true });
