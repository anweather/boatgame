// Whoever holds the key and walks off a way of the hanging side, in eight directions from every few metres of it: they stand on a way, fall into the cloud, or are hauled up from where they landed (page/mountain.js: Ways); nobody is left under the boards. Four workers share the ways. Left out where the place is not made (make.mjs).
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { isMainThread, parentPort, Worker, workerData } from 'node:worker_threads';
import { Body, Solid } from './page/body.js';
import { Ways } from './page/mountain.js';
import { opened, unzipped } from './page/town.js';

const folder = join(dirname(fileURLToPath(import.meta.url)), 'out/peak-hanging'), Many = 4, Apart = 4, skip = !existsSync(join(folder, '0.json'));

async function share(mine) {
  const texts = (which) => readdirSync(folder).filter((f) => which.test(f)).sort((a, b) => parseInt(a.match(/\d+/)) - parseInt(b.match(/\d+/))).map((f) => JSON.parse(readFileSync(join(folder, f), 'utf8'))), town = await opened(texts(/^\d+\.json$/));
  town.more(await unzipped(texts(/^later-\d+\.json$/)));
  const solid = new Solid(town), body = new Body(solid, town.facts.water), said = town.facts.peak.ways, left = [], froms = said.flatMap(({ name, line }) => line.slice(1).flatMap((b, i) => {
    const a = line[i], many = Math.max(1, Math.round(Math.hypot(...b.map((v, k) => v - a[k])) / Apart));
    return Array.from({ length: many }, (_, k) => [name, a.map((v, c) => v + ((b[c] - v) * (k + 0.5)) / many)]);
  })).filter((_, i) => i % Many === mine);
  let tried = 0, hauled = 0, fell = 0;
  for (const [name, from] of froms) for (let turn = 0; turn < 8; turn++) {
    const a = (turn * Math.PI) / 4, ways = new Ways(said);
    Object.assign(body, { at: [from[0], from[1] + 0.12, from[2]], up: 0, stands: true, swims: false });
    let ends = null;
    for (let k = 0; k < 200 && !ends; k++) {
      if (k % 5 === 0) for (const c of solid.near(body.at[0], body.at[2], 2.5)) if (!c.solid) solid.put(c, town.trodden(c));
      body.step(0.05, k < 120 ? Math.sin(a) * 0.09 : 0, k < 120 ? Math.cos(a) * 0.09 : 0, false);
      if (body.at[1] < -9) ends = 'cloud';
      else if (ways.stranded(0.05, body)) ends = 'hauled';
    }
    tried++;
    if (ends === 'hauled') hauled++;
    if (ends === 'cloud') fell++;
    if (!ends && body.stands && ways.last && body.at[1] < ways.last[1] - 1.3 && !(ways.off(body.at)?.out < 1.2)) left.push(`${name} ${from.map((v) => v.toFixed(1))} turned ${turn}: ${body.at.map((v) => v.toFixed(1))}`);
  }
  return { tried, hauled, fell, left };
}

if (!isMainThread) parentPort.postMessage(await share(workerData.mine));
else test('nobody who walks off a way with the key held is left under the boards', { skip }, async () => {
  const all = await Promise.all(Array.from({ length: Many }, (_, mine) => new Promise((done, not) => new Worker(fileURLToPath(import.meta.url), { workerData: { mine } }).on('message', done).on('error', not)))), sum = (k) => all.reduce((n, o) => n + o[k], 0);
  console.log(`edges: ${sum('tried')} tried, ${sum('fell')} fell into the cloud, ${sum('hauled')} were hauled up`);
  assert.ok(sum('tried') > 700);
  assert.deepEqual(all.flatMap((o) => o.left), []);
});
