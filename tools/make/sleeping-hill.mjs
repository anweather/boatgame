#!/usr/bin/env node
// The sleeping hill made ready to be walked on (-sleeping-hill), the city in the cave and its two ways in the greatest one: `beach` begins on its beach with all of it raised, `cave` in the sea cave on foot, `cove` on the raft in the river's cove, `city` in the town; `play <folder>` is a folder with a file to double-click, `see <folder>` pictures and the frame's time at the ways' or the town's eyes, `flags` the game's flags alone. `--near` stands the hill at its near place. All but the hill is tools/make/hollow.mjs's.
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

export const usage = 'node tools/make/sleeping-hill.mjs beach|cave|cove|city [--near] play <folder> | see <folder> | flags [-- <more of the game\'s own flags>]';
const Begins = { beach: ['--ways'], cave: ['--ways'], cove: ['--river'], city: [] };

export function asked(args) {
  const more = args.includes('--') ? args.slice(args.indexOf('--') + 1) : [], own = args.includes('--') ? args.slice(0, args.indexOf('--')) : [...args], near = own.includes('--near'), [where, what, folder] = own.filter((a) => a !== '--near');
  if (!Begins[where] || !['play', 'see', 'flags'].includes(what) || what !== 'flags' && !folder) return null;
  const word = where === 'beach' ? (near ? 'near-beach' : 'beach') : near ? 'near' : null;
  return [...Begins[where], what, ...(folder ? [folder] : []), '--', '-sleeping-hill', ...(word ? [word] : []), ...more];
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const given = asked(process.argv.slice(2));
  if (!given) {
    console.log(usage);
    process.exit(1);
  }
  process.exit(spawnSync('node', [path.join(path.dirname(fileURLToPath(import.meta.url)), 'hollow.mjs'), ...given], { stdio: 'inherit' }).status ?? 1);
}
