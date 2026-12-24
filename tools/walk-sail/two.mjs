// Runs two pages and one raft with a bad line between them in .NET (Rules/TwoTrial.cs), says how far apart they had her, and draws the curves. Usage: node tools/walk-sail/two.mjs [curves.svg] [--seconds 90] [--late 0.15] [--lost 0.1] [--stops 40] [--swaps 60] [--gone 0 (when the first page closes)]
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { here, told } from './make.mjs';

export const Row = 16;

export function two({ seconds = 90, late = 0.15, lost = 0.1, stops = 40, swaps = 60, gone = 0 } = {}) {
  const start = JSON.parse(readFileSync(join(here, 'kept/crossing.json'), 'utf8')).told, folder = mkdtempSync(join(tmpdir(), 'two-')), bin = join(folder, 'net.bin');
  execFileSync('dotnet', [told, 'two', start.join(','), bin, ...[seconds, late, lost, stops, swaps, gone].map(String)]);
  const all = new Float32Array(new Uint8Array(readFileSync(bin)).buffer);
  rmSync(folder, { recursive: true });
  return Array.from({ length: all.length / Row }, (_, i) => all.subarray(i * Row, (i + 1) * Row));
}

export function judged(rows, from = 6) {
  const at = rows.filter((r) => r[0] >= from), most = (f) => at.reduce((m, r, i) => Math.max(m, f(r, i)), 0), share = (f, s) => at.map(f).sort((a, b) => a - b)[Math.floor(at.length * s)], jump = (o) => {
    let worst = 0, when = 0;
    for (let i = 2; i < at.length; i++) {
      const j = Math.hypot(...[0, 1, 2].map((k) => at[i][o + k] - 2 * at[i - 1][o + k] + at[i - 2][o + k])) * 1000;
      if (j > worst) [worst, when] = [j, at[i][0]];
    }
    return { mm: Math.round(worst * 10) / 10, at: Math.round(when * 10) / 10 };
  };
  const r = (v) => Math.round(v * 1000) / 1000;
  return { apartHalf: r(share((x) => x[1], 0.5)), apartWorst: r(most((x) => x[1])), upWorst: r(most((x) => Math.abs(x[2]))), turnWorst: r(most((x) => x[3])), behindHalf: r(share((x) => x[4], 0.5)), jerkOfTheOneWhoSails: jump(5), jerkOfTheOther: jump(8), captains: [...new Set(at.map((x) => `${x[12]}/${x[13]}`))].join(' '), floatsWorst: r(most((x) => x[11])), sinksWorst: r(most((x) => -x[11])) };
}

function drawn(rows) {
  const w = 1000, h = 130, last = rows.at(-1)[0], line = (of, k, low, high, c) => `<polyline fill="none" stroke="${c}" stroke-width="1" points="${rows.filter((_, i) => i % 3 === 0).map((r) => `${((r[0] / last) * w).toFixed(1)},${(k * (h + 34) + 24 + h * (1 - (Math.max(low, Math.min(high, of(r))) - low) / (high - low))).toFixed(1)}`).join(' ')}"/>`;
  const all = [['how far apart along the water, 0 to 0.5 m', (r) => r[1], 0, 0.5], ['how far apart in height, -0.1 to 0.1 m', (r) => r[2], -0.1, 0.1], ['how far apart in turn, 0 to 5 degrees', (r) => r[3], 0, 5], ['how far behind on the sea\'s clock, -1 to 1 s', (r) => r[4], -1, 1]];
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${w} ${all.length * (h + 34)}" font-family="sans-serif" font-size="13"><rect width="100%" height="100%" fill="#fff"/>${all.map(([name, of, lo, hi], k) => `<text x="4" y="${k * (h + 34) + 17}">${name}</text><rect x="0" y="${k * (h + 34) + 24}" width="${w}" height="${h}" fill="#f2f5f7"/>${line(of, k, lo, hi, '#1f6f8b')}`).join('')}</svg>`;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), set = {};
  for (const k of ['seconds', 'late', 'lost', 'stops', 'swaps', 'gone']) if (args.includes(`--${k}`)) set[k] = Number(args.splice(args.indexOf(`--${k}`), 2)[1]);
  const rows = two(set);
  console.log(JSON.stringify(judged(rows), null, 1));
  if (args[0]) writeFileSync(args[0], drawn(rows));
}
