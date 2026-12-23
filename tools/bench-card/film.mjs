// A film straight from the host into ffmpeg, with no picture written between: the moving mesh comes in from the program that lays it, each frame is drawn, turned to eight bits by the driver and piped on, three frames under way at once; and what held it back, said in seconds: the drawing, the people laid, the reading back or the encoder.
import { spawn } from 'node:child_process';
import { readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { cardOf, hostStarted } from './machine.mjs';

export const encoderWords = ({ width, height, rate, out, encoder = 'libx264' }) => ['-y', '-loglevel', 'error', '-f', 'rawvideo', '-pix_fmt', 'rgba', '-s', `${width}x${height}`, '-r', String(rate), '-i', '-',
  '-vf', 'crop=trunc(iw/2)*2:trunc(ih/2)*2,scale=out_color_matrix=bt709:out_range=tv', '-c:v', encoder, ...(encoder === 'libx264' ? ['-crf', '18', '-preset', 'veryfast'] : ['-b:v', '16M']), '-pix_fmt', 'yuv420p', '-colorspace', 'bt709', '-color_primaries', 'bt709', '-color_trc', 'iec61966-2-1', '-movflags', '+faststart', out];

const ended = (p, what) => new Promise((done, fail) => {
  let said = '';
  p.stderr?.on('data', (d) => (said += d));
  p.on('error', (e) => fail(new Error(`${what}: ${e.message}`)));
  p.on('close', (code, signal) => (code === 0 ? done(said) : fail(new Error(`${what} stopped (${signal ?? code}):\n${said.slice(-3000)}`))));
});

export async function filmMade(t, seq, { from, width, height, rate, out, encoder }) {
  seq.filled();
  writeFileSync(join(seq.folder, 'manifest.txt'), seq.lines.join('\n') + '\n');
  const began = Date.now(), host = hostStarted(t, seq.folder), ffmpeg = spawn(process.env.BENCH_FFMPEG ?? 'ffmpeg', encoderWords({ width, height, rate, out, encoder }), { stdio: ['pipe', 'ignore', 'pipe'] });
  for (const p of [host.stdin, host.stdout, ffmpeg.stdin, from.stdout]) p.on('error', () => {});
  from.stdout.pipe(host.stdin);
  host.stdout.pipe(ffmpeg.stdin);
  const all = [ended(host, 'the host'), ended(ffmpeg, 'ffmpeg')];
  try {
    await Promise.all(all);
  } catch (e) {
    for (const p of [host, ffmpeg, from]) p.kill();
    const told = await Promise.allSettled(all);
    throw new Error(told.filter((r) => r.status === 'rejected').map((r) => r.reason.message).join('\n') || e.message);
  }
  return { ...JSON.parse(readFileSync(join(seq.folder, 'film.json'), 'utf8')), card: cardOf(seq.folder), whole: (Date.now() - began) / 1000, out };
}

export function heldBack(f) {
  const waits = { 'the drawing': f.waited, 'telling the card what to draw': f.telling, 'laying the people': f.people, 'the encoder': f.piped };
  if (f.copying > f.drawing) {
    waits['reading the pictures back'] = waits['the drawing'];
    delete waits['the drawing'];
  }
  return Object.entries(waits).sort((a, b) => b[1] - a[1])[0][0];
}

export function filmSaid(f, { rate, before }) {
  const each = (s) => (s > 0 ? `${(f.frames / s).toFixed(1)} a second` : 'not timed');
  return [
    `${f.out}: ${f.frames} frames, ${(f.frames / rate).toFixed(1)} s of film, in ${(before + f.whole).toFixed(1)} s (${before.toFixed(1)} before the first frame), drawn on ${f.card.name}`,
    `  ${each(f.seconds)} all told; the drawing alone ${each(f.drawing)}, reading back alone ${each(f.copying)}`,
    `  ${f.waited.toFixed(1)} s waiting for the drawing, ${f.telling.toFixed(1)} s telling the card what to draw, ${f.people.toFixed(1)} s waiting for the people to be laid, ${f.piped.toFixed(1)} s for the encoder: held back by ${heldBack(f)}`,
  ].join('\n');
}
