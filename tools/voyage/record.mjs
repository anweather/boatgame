// Loaded before a prepared kit bench (node --import record.mjs .../bench.mjs scene ...): in place of one picture it keeps the scene and the globals of every frame of the shot named by VOYAGE_SHOT, for reel.c to draw. The shot's keys are places the eye passes, in the bench's own units; the way between them is one smooth line.
import { mkdirSync, readFileSync, readdirSync, copyFileSync, writeFileSync, openSync, writeSync, closeSync } from 'node:fs';
import { join } from 'node:path';
import { pathOf } from './path.mjs';
import { movers } from './movers.mjs';

globalThis.voyage = ({ seq, kit, o, steady, scene, skins, firstAt, fov, width, height, folder }) => {
  const shot = JSON.parse(readFileSync(process.env.VOYAGE_SHOT, 'utf8')), at = pathOf(shot.keys), count = shot.frames, fps = shot.fps ?? 24;
  const stand = shot.stand ?? shot.keys[0], [eye0, at0] = [o.eye, o.at], total = seq.files, lines = seq.lines.length, blocks = [], draws = [], own = { pass: seq.pass };
  const lamps = steady._BenchLampColours, glows = skins.flat().map((s) => [s.globals, s.globals._BenchEmission]);
  const moved = (from, to, base) => base.map((v, i) => v + to[i] - from[i]), [eyeFrom, atFrom] = shot.standworld ?? [stand.eye, stand.at];
  seq.pass = function (program, reflect, asked) {
    const before = seq.files, kept = seq.lines.length;
    own.pass.call(this, program, reflect, asked);
    blocks.push(before);
    seq.lines.length = kept;
  };
  if (shot.mostLamps && steady._BenchCounts) steady._BenchCounts = steady._BenchCounts.map((c, i) => (i === 1 ? Math.min(c, shot.mostLamps) : c));
  const step = seq.step;
  seq.step = function (vert, frag, reflect, asked) {
    step.call(this, vert, frag, reflect, asked);
    draws.push(asked.draw ? [asked.draw.first, asked.draw.count] : [0, 0]);
  };
  mkdirSync(join(folder, 'frames'), { recursive: true });
  mkdirSync(join(folder, 'patch'), { recursive: true });
  const file = openSync(join(folder, 'frames.bin'), 'w'), head = Buffer.alloc(4), move = movers(shot, kit, folder);
  const given = seq.lines.findLast((l) => l.startsWith('save ')).split(' ')[1];
  let still = 0;
  const wanted = shot.only ?? Array.from({ length: count }, (_, n) => n);
  for (const n of wanted) {
    const share = count > 1 ? n / (count - 1) : 0, key = at(share), clock = n / fps + (shot.clock ?? 0);
    steady._BenchClock = [clock, shot.waves ?? 1, shot.stillwaves ?? 0.35, 0];
    if (shot.lamps) {
      const lit = at.along(shot.lamps, share);
      if (lamps) steady._BenchLampColours = lamps.map((c, i) => (i % 4 === 3 ? c : c * lit));
      for (const [g, e] of glows) if (e) g._BenchEmission = e.map((c, i) => (i < 3 ? c * lit : c));
    }
    if (shot.flicker && lamps) steady._BenchLampColours = lamps.map((c, i) => (i % 4 === 3 || Math.max(...lamps.slice(i - (i % 4), i - (i % 4) + 3)) < shot.flicker ? c : c * (1 + 0.1 * Math.sin(clock * 11.3 + i) + 0.07 * Math.sin(clock * 23.7) + 0.06 * Math.sin(clock * 5.1))));
    blocks.length = draws.length = 0;
    seq.files = total;
    const eyeNow = moved(eyeFrom, key.eye, eye0), atNow = moved(atFrom, key.at, at0);
    scene({ eye: eyeNow, at: atNow, fov: key.fov ?? fov, width, height, near: 0.1 }, firstAt, given, ...(shot.film ? [n - wanted[0] + 1] : []));
    seq.lines.length = lines;
    still = total - blocks.length;
    head.writeUInt32LE(n);
    writeSync(file, head);
    blocks.forEach((b, i) => writeSync(file, Buffer.concat([Buffer.from(new Uint32Array(draws[i]).buffer), readFileSync(join(folder, `ubo${b}.bin`))])));
    move(n, clock, eyeNow, atNow);
  }
  closeSync(file);
  for (const spv of readdirSync(seq.compiled).filter((f) => f.endsWith('.spv'))) copyFileSync(join(seq.compiled, spv), join(folder, spv));
  writeFileSync(join(folder, 'manifest.txt'), seq.lines.join('\n') + '\n');
  writeFileSync(process.env.VOYAGE_SAID, JSON.stringify({ folder, still, frames: wanted.length, width, height }));
  process.exit(0);
};
