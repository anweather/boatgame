#!/usr/bin/env node
// The twenty dearest things of ours on the main thread, from what a bench wrote beside its table (<out>.costs.txt, Cost.Report): `node tools/measure/dearest.mjs unity/Builds/new.costs.txt [20]` prints each part with its milliseconds a frame in the view where it was dearest, and the most it took in one frame of any view. Bench everybody's own game with -all-new, else the bench plays the game of before.
import { readFileSync } from 'node:fs';
import { pathToFileURL } from 'node:url';

export function partsOf(text) {
  const parts = new Map();
  let view = '';
  for (const line of text.split(/\r?\n/)) {
    if (line.startsWith('== ')) view = line.slice(3).trim();
    const row = /^\s*(\d+\.\d+)\s{2}(.+?)(?:\s{2}\((\d+\.\d+) in one frame\))?(?:\s{2}\d+(?:\.\d+)? KB)?$/.exec(line);
    if (!row) continue;
    const [, ms, name, most = ms] = row, was = parts.get(name) ?? { name, ms: -1, view, most: 0, mostIn: view };
    if (Number(ms) > was.ms) Object.assign(was, { ms: Number(ms), view });
    if (Number(most) > was.most) Object.assign(was, { most: Number(most), mostIn: view });
    parts.set(name, was);
  }
  return [...parts.values()].sort((a, b) => b.ms - a.ms || b.most - a.most);
}

export const table = (parts, many) => ['  ms a frame   most in one   part', ...parts.slice(0, many).map((p) => `${p.ms.toFixed(2).padStart(12)} ${p.most.toFixed(2).padStart(13)}   ${p.name} (${p.view}${p.mostIn === p.view ? '' : `; most in ${p.mostIn}`})`)];

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  const [file, many = '20'] = process.argv.slice(2);
  if (!file) {
    console.log('node tools/measure/dearest.mjs <out>.costs.txt [20]');
    process.exit(1);
  }
  for (const line of table(partsOf(readFileSync(file, 'utf8')), Number(many))) console.log(line);
}
