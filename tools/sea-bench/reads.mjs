// How many texture reads and how many instructions a compiled fragment shader holds, counted from its SPIR-V as dxc left it, every branch counted once: node tools/sea-bench/reads.mjs <a.spv> [b.spv ...].
import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const Reads = new Set([87, 88, 89, 90, 91, 92, 93, 94, 95, 96, 97, 98]);
const Sums = (op) => (op >= 109 && op <= 191) || op === 12;

export function counted(words) {
  const out = { reads: 0, sums: 0 };
  for (let at = 5; at < words.length; at += Math.max(words[at] >>> 16, 1)) {
    const op = words[at] & 0xffff;
    if (Reads.has(op)) out.reads++;
    else if (Sums(op)) out.sums++;
  }
  return out;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url))
  for (const file of process.argv.slice(2)) {
    const bytes = readFileSync(file), { reads, sums } = counted(new Uint32Array(new Uint8Array(bytes).buffer));
    console.log(`${file}: ${reads} texture reads, ${sums} sums`);
  }
