// Holds the page's numbers against .NET's: the thousand steps (Same/Thousand.cs) run by both, bit by bit. Usage: node tools/walk-code/same.mjs <net.bin> <same.js>
import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { pathToFileURL } from 'node:url';

const [net, js] = process.argv.slice(2), bytes = readFileSync(net), { Thousand$ } = await import(pathToFileURL(resolve(js)));
const a = new Float32Array(new Uint8Array(bytes).buffer), b = Float32Array.from(Thousand$.All()), ab = new Int32Array(a.buffer), bb = new Int32Array(b.buffer);
const off = [...a.keys()].filter((i) => ab[i] !== bb[i]), apart = Math.max(0, ...off.map((i) => Math.abs(a[i] - b[i])));
console.log(JSON.stringify({ numbers: a.length, theirs: b.length, notTheSame: off.length, first: off[0] ?? null, farthest: apart, changed: new Set(ab).size }));
process.exitCode = off.length || a.length !== b.length ? 1 : 0;
