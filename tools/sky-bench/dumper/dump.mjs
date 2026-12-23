// Dumps what the sky's shaders read from the open Editor's running game into a folder (#1547), for tools/sky-bench/bench.mjs draw --inputs <folder>: run it in Play mode with the main camera at the view wanted. Usage: node tools/sky-bench/dumper/dump.mjs <folder>.
import { readFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { script } from '../../lib/editor.mjs';

const here = dirname(fileURLToPath(import.meta.url));

export function dumpCode(folder, names) {
  const list = names.split('\n').map((l) => l.trim()).filter(Boolean).join(';');
  return readFileSync(join(here, 'sky-dump.cs'), 'utf8')
    .replace('"SKY_DUMP_OUT"', JSON.stringify(resolve(folder).replace(/\\/g, '/')))
    .replace('"SKY_DUMP_NAMES"', JSON.stringify(list));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const folder = process.argv[2];
  if (!folder) {
    console.log('usage: node tools/sky-bench/dumper/dump.mjs <folder>   (the Editor in Play mode at the view)');
    process.exit(2);
  }
  console.log(await script(dumpCode(folder, readFileSync(join(here, 'names.txt'), 'utf8')), { timeoutSeconds: 300 }));
}
