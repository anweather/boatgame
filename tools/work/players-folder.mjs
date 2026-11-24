// The player's own folder's listing (T74): its names, sizes and times only, never its contents; `take <file>` writes it, `compare <a> <b>` says what changed between two.
import { readFileSync, writeFileSync } from 'node:fs';
import { playersFolderListing, listingChanges } from '../lib/machine.mjs';

const [command, a, b] = process.argv.slice(2);
if (command === 'take' && a) {
  const lines = playersFolderListing();
  writeFileSync(a, lines.join('\n') + '\n');
  console.log(`${lines.length} entries listed into ${a}`);
} else if (command === 'compare' && a && b) {
  const read = (f) => readFileSync(f, 'utf8').split('\n').filter(Boolean);
  const changed = listingChanges(read(a), read(b));
  console.log(changed.length ? `the player's folder changed:\n${changed.join('\n')}` : "the player's folder: the same to the file");
  process.exit(changed.length ? 1 : 0);
} else {
  console.log('node tools/work/players-folder.mjs take <file> | compare <before> <after>');
  process.exit(command === '--help' ? 0 : 1);
}
