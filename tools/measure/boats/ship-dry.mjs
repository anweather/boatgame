#!/usr/bin/env node
// The sea kept out of the ship (B301): the build takes tools/views/near/ship-dry-views.txt (stands inside her, looking down at a floor, in three seas, level and heeled 15 degrees, each as drawn and with the sea left out), and tools/measure/boats/ship_dry.py counts the pixels where the sea shows inside her; a line a view and the most, and a picture of where (<view>-sea.jpg) for each that shows any. Exits 1 when any view shows the sea over SeaAllowed of its pixels. node tools/measure/boats/ship-dry.mjs [<folder>] [--from <take>]
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { root, here } from '../../lib/machine.mjs';
import { takeViews } from '../../views/views.mjs';

export const SeaAllowed = 0.0001;

export function verdict(rows) {
  const most = rows.reduce((m, r) => Math.max(m, r.missing ? Infinity : r.share), 0);
  return { most, pass: rows.length > 0 && most <= SeaAllowed };
}

export async function shipDry(folder, from = null) {
  const take = from ?? (await takeViews(path.join(root, 'tools', 'views', 'near', 'ship-dry-views.txt'), folder)).folder;
  const r = spawnSync(here.python, [path.join(root, 'tools', 'measure', 'boats', 'ship_dry.py'), take], { encoding: 'utf8', maxBuffer: 1 << 24 });
  if (r.status !== 0) throw new Error(`ship_dry.py: ${r.stderr}`);
  const rows = JSON.parse(r.stdout);
  return { take, rows, ...verdict(rows) };
}

if (process.argv[1]?.endsWith('ship-dry.mjs')) {
  const args = process.argv.slice(2);
  if (args.includes('--help')) { console.log('node tools/measure/boats/ship-dry.mjs [<folder>] [--from <take>]'); process.exit(0); }
  const from = args.includes('--from') ? path.resolve(args[args.indexOf('--from') + 1]) : null;
  const folder = path.resolve(args.find((a, i) => !a.startsWith('--') && args[i - 1] !== '--from') ?? path.join(root, 'unity', 'Builds', 'ship-dry'));
  const res = await shipDry(folder, from);
  for (const r of res.rows) console.log(r.missing ? `${r.name}: NO -nosea picture` : `${r.name}: ${r.pixels} pixels of sea inside her (${(r.share * 100).toFixed(3)}%)`);
  console.log(`the sea inside the ship: ${res.pass ? 'none' : `SEEN, at most ${(res.most * 100).toFixed(3)}% of a view`} (${res.take})`);
  process.exitCode = res.pass ? 0 : 1;
}
