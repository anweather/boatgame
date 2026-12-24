// A compiled file says where its debug file lay when it was made: a path on the maker's machine, with the maker's name in it. Nothing in a game reads it, for the debug file does not go out; so a finished build keeps the debug file's own name in its place, each compiled file as long as it was.
import { readFileSync, readdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';

const mark = 'RSDS', beforeThePath = 24;

export const ours = (file) => /^(Boat\.|Chem|Assembly-CSharp).*\.dll$/.test(path.basename(file));

export function bared(bytes) {
  let changed = 0;
  for (let at = bytes.indexOf(mark, 0, 'latin1'); at >= 0; at = bytes.indexOf(mark, at + mark.length, 'latin1')) {
    const from = at + beforeThePath, end = bytes.indexOf(0, from);
    if (end < 0) break;
    const said = bytes.toString('utf8', from, end);
    if (!/[\\/][^\\/]+\.pdb$/i.test(said)) continue;
    bytes.fill(0, from, end);
    bytes.write(said.split(/[\\/]/).at(-1), from, 'utf8');
    changed++;
  }
  return changed;
}

export function bareTheBuild(folder) {
  let files = 0;
  for (const f of readdirSync(folder, { recursive: true }).filter(ours)) {
    const at = path.join(folder, f), bytes = readFileSync(at);
    if (!bared(bytes)) continue;
    writeFileSync(at, bytes);
    files++;
  }
  return files;
}
