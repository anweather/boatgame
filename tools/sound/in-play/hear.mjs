// Hear the cities of the game with no Unity: `node tools/sound/in-play/hear.mjs [place] [spot] [--out <folder>]` prints for each spot (spots.mjs) how loud it is, its loudest and stillest second, its peak, each ear, how many sounds at once and how many megabytes are held for it, then what is heard, loudest first; with a folder it writes each as a WAV.
import { mkdirSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { Rate, hears, read } from './ears.mjs';
import { wav } from './lay.mjs';
import { spots } from './spots.mjs';

const args = process.argv.slice(2), out = args.includes('--out') ? args[args.indexOf('--out') + 1] : null, [place, spot] = args.filter((a, i) => !a.startsWith('--') && args[i - 1] !== '--out');
for (const [town, all] of Object.entries(spots)) {
  if (place && place !== town) continue;
  const list = read(town);
  console.log(`\n${town}\nspot       whole  loudest  stillest  peak   left   right  at once  MB`);
  for (const [name, s] of Object.entries(all)) {
    if (spot && spot !== name) continue;
    const h = hears(list, s, s.seconds ?? 30), f = (v) => v.toFixed(1).padStart(6);
    console.log(`${name.padEnd(10)}${f(h.whole)} ${f(h.loudest)}  ${f(h.quietest)}  ${f(h.peak)} ${f(h.ears[0])} ${f(h.ears[1])}  ${String(h.most).padStart(5)}  ${h.held.toFixed(1)}`);
    console.log(`  ${[...h.names].sort((a, b) => b[1] - a[1]).map(([n, v]) => `${n} ${v.toFixed(2)}`).join(', ')}`);
    if (!out) continue;
    mkdirSync(out, { recursive: true });
    const both = new Float32Array(h.left.length * 2);
    h.left.forEach((v, i) => ((both[i * 2] = v), (both[i * 2 + 1] = h.right[i])));
    const b = wav(both, Rate);
    b.writeUInt16LE(2, 22), b.writeUInt32LE(Rate * 4, 28), b.writeUInt16LE(4, 32);
    writeFileSync(join(out, `${town}-${name}.wav`), b);
  }
}
