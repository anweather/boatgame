#!/usr/bin/env node
// The first charm cast by the hands while standing aboard (T153): for each boat (the raft, the ship laid at her pier) and each charm, the build started afresh (-aboard -cast-aboard, Measure/CastAboard), the charm put in the right hand, gathered by the left and cast at the sea 60 m off, twice; every frame from 1 s before the charm is taken (3 s before the gather) to 3 s after each cast with its phases, our dearest costs, the collections and the bytes made. Prints a line a round and writes <folder>/<boat>-<kind>.csv and .txt. Takes the graphics lock.
import { existsSync, mkdirSync, readFileSync, rmSync } from 'node:fs';
import path from 'node:path';
import { here, runGame, oldGame, playing } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';
import { waitForEditors } from '../../lib/beside.mjs';

const usage = `node tools/measure/meteor/cast-aboard.mjs <folder> [--boats raft,ship] [--kinds meteor,wave,lightning,iceberg] [--size 1920x1080]
    a game a boat and charm, each started cold; <folder>/<boat>-<kind>.csv (a frame a row) and .txt (a line a cast)`;
const args = process.argv.slice(2);
if (args.length === 0 || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args.length ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const folder = path.resolve(args[0]);
const boats = flag('--boats', 'raft,ship').split(',');
const kinds = flag('--kinds', 'meteor,wave,lightning,iceberg').split(',');
const [w, h] = flag('--size', '1920x1080').split('x');
if (!existsSync(here.game)) { console.log('no build: node tools/make/build.mjs first'); process.exit(1); }
mkdirSync(folder, { recursive: true });
await take('cast-aboard.mjs');
await waitForEditors();
let failed = 0;
for (const boat of boats)
  for (const kind of kinds) {
    const out = path.join(folder, `${boat}-${kind}.csv`);
    const said = out.replace(/\.csv$/, '.txt');
    rmSync(out, { force: true });
    rmSync(said, { force: true });
    const code = await runGame(playing(oldGame, ['-screen-width', w, '-screen-height', h, '-screen-fullscreen', '0', '-aboard', '-cast-aboard', boat, kind, out, '-logFile', path.join(folder, `${boat}-${kind}.log`)]), { timeoutSeconds: 300 });
    if (!existsSync(said)) { console.log(`${boat} ${kind}: nothing written (the game ended ${code}; see its log)`); failed++; continue; }
    for (const l of readFileSync(said, 'utf8').split(/\r?\n/).filter(Boolean)) console.log(l);
  }
process.exit(failed ? 1 : 0);
