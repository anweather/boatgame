// Sails the page's raft and .NET's in the same wind, sea and helm (Rules/Trial.cs) and says how far apart they end, number by number. Usage: node tools/walk-sail/same.mjs [seconds, 600] [--ashore (among shoals and posts)]
import { execFileSync } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { build, here, net, rules, told } from './make.mjs';

const Row = 16;

export async function same(seconds, ashore, file = join(build, 'sails.js')) {
  if (!existsSync(told)) net();
  if (!existsSync(file)) rules(file);
  const { Trial$ } = await import(pathToFileURL(file)), start = JSON.parse(readFileSync(join(here, 'kept/crossing.json'), 'utf8')).told, folder = mkdtempSync(join(tmpdir(), 'same-')), bin = join(folder, 'net.bin');
  execFileSync('dotnet', [told, 'trial', start.join(','), String(seconds), bin, ...(ashore ? ['ashore'] : [])]);
  const a = new Float32Array(new Uint8Array(readFileSync(bin)).buffer), began = performance.now(), b = Float32Array.from(Trial$[ashore ? 'Ashore' : 'All_Singles_Single'](start.map(Math.fround), seconds)), ms = (performance.now() - began) / (seconds * 80), last = a.length - Row;
  rmSync(folder, { recursive: true });
  const off = [...a.keys()].filter((i) => !Object.is(a[i], b[i]));
  return { numbers: a.length, theirs: b.length, notTheSame: off.length, firstAt: off.length ? Math.floor(off[0] / Row) / 10 : null, apart: Math.hypot(a[last] - b[last], a[last + 2] - b[last + 2]), from: [a[0], a[2]], end: [a[last], a[last + 2]], sailed: a.reduce((sum, _, i) => (i % Row || !i ? sum : sum + Math.hypot(a[i] - a[i - Row], a[i + 2] - a[i + 2 - Row])), 0), msAStep: Math.round(ms * 100) / 100 };
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), answer = await same(Number(args.find((a) => /^\d+$/.test(a)) ?? 600), args.includes('--ashore'));
  console.log(JSON.stringify(answer));
  process.exitCode = answer.notTheSame ? 1 : 0;
}
