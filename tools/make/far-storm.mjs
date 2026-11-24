#!/usr/bin/env node
// Two players far apart, one in a great storm (B145): after node tools/make/net.mjs <folder> 200 local far (or farswap), the NET FAR lines of both machines set side by side by the shared clock, every 5 s: the stormy raft's place, height and tilt as each has it, the wave height each machine's sea has at that raft, the bank's own height where each machine's eye is, and how far apart the two had the raft.
import { readFileSync } from 'node:fs';
import path from 'node:path';

const folder = process.argv[2];
if (!folder || folder === '--help' || folder === '-h') {
  console.log('node tools/make/far-storm.mjs <folder>   the table of a net.mjs far or farswap run (B145)');
  process.exit(folder ? 0 : 1);
}
const parse = (file) => {
  const rows = new Map();
  for (const line of readFileSync(path.join(folder, file), 'utf8').split('\n')) {
    const m = /NET FAR (host|joiner) (world=.*)$/.exec(line);
    if (!m) continue;
    const v = Object.fromEntries(m[2].trim().split(' ').map((kv) => kv.split('=')));
    rows.set(Math.round(Number(v.world)), v);
  }
  return rows;
};
const host = parse('host.log'), joiner = parse('client.log');
const xyz = (s) => s.split(',').map(Number);
const f = (x, d = 2) => Number(x).toFixed(d).padStart(7);
console.log('world s | raft height host joiner | tilt host joiner | Hs at the raft host joiner | Hs at the eye host joiner | storm host joiner | apart m');
let apartMost = 0, n = 0;
for (const [t, h] of [...host].sort((a, b) => a[0] - b[0])) {
  const j = joiner.get(t);
  if (!j) continue;
  const a = xyz(h.raft), b = xyz(j.raft);
  const apart = Math.hypot(a[0] - b[0], a[1] - b[1], a[2] - b[2]);
  apartMost = Math.max(apartMost, apart);
  n++;
  console.log(`${String(t).padStart(7)} | ${f(a[1])} ${f(b[1])} | ${f(h.tilt, 1)} ${f(j.tilt, 1)} | ${f(h.hsRaft)} ${f(j.hsRaft)} | ${f(h.hsHere)} ${f(j.hsHere)} | ${f(h.stormAtRaft)} ${f(j.stormAtRaft)} | ${f(apart)}`);
}
const first = [...host.values()][0], firstJ = [...joiner.values()][0];
console.log(`${n} moments on both; the raft at most ${apartMost.toFixed(2)} m apart; the host's eye at ${first?.eye}, the joiner's at ${firstJ?.eye}; aboard host ${first?.aboard}, joiner ${firstJ?.aboard}`);
