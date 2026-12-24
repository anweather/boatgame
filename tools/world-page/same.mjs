// The world on the page held to the world in the game's own .NET build: the same questions put to both (the made page in Chromium, Native/ here), every word and number told compared, for a few seeds. Usage: node tools/world-page/same.mjs [seed ...] (1 and 7 with none), after make.mjs.
import { execFile } from 'node:child_process';
import { createRequire } from 'node:module';
import { promisify } from 'node:util';
import { data, native } from './make.mjs';
import { serve } from './serve.mjs';

const { chromium } = createRequire('/')('playwright');
const seeds = process.argv.length > 2 ? process.argv.slice(2).map(Number) : [1, 7];
const Near = 1.5, NearShare = 0.002;

function apart(a, b, at, out) {
  if (typeof a === 'number' && typeof b === 'number') {
    const off = Math.abs(a - b);
    out.numbers++;
    if (off > 0) out.moved++;
    if (off > Math.max(Near, Math.abs(a) * NearShare)) out.wrong.push(`${at}: ${a} here, ${b} on the page`);
  } else if (a && b && typeof a === 'object' && typeof b === 'object') {
    for (const k of new Set([...Object.keys(a), ...Object.keys(b)])) apart(a[k], b[k], `${at}.${k}`, out);
  } else if (a !== b) out.wrong.push(`${at}: ${JSON.stringify(a)} here, ${JSON.stringify(b)} on the page`);
}

const ask = async (seed, ...args) => (await promisify(execFile)('dotnet', [native, 'ask', String(seed), data, ...args.map(String)], { maxBuffer: 1e9 })).stdout.trim().split('\n').map((l) => JSON.parse(l));

async function held(seed, browser, at) {
  const world = (await ask(seed, 'world'))[0], cities = world.islands.filter((i) => i.city), keys = [...world.islands.filter((i) => !i.city).sort((a, b) => a.km - b.km).slice(0, 4), cities[0]].map((i) => i.key), to = cities.sort((a, b) => a.km - b.km)[0];
  const passage = [1, 1500, ...world.dock, to.x, to.z];
  const here = await Promise.all([['still'], ['creatures'], ['day', 4000], ['winds', 4000], ['islands', ...keys], ['passage', ...passage]].map((q) => ask(seed, ...q)));
  const page = await browser.newPage();
  await page.addInitScript((s) => localStorage.setItem('world-chart', JSON.stringify({ seeds: [s] })), seed);
  await page.goto(at);
  await page.waitForFunction(() => chartPage.panes[0].world?.told, null, { timeout: 60000 });
  const there = await page.evaluate(async ({ keys, passage }) => {
    const { world } = chartPage.panes[0], c = world.chart, islands = [];
    for (const key of keys) {
      const { told, heights } = await c.ask('island', { key, day: 0, most: 200 });
      let sum = 2166136261;
      for (const b of heights) sum = Math.imul(sum ^ b, 16777619) >>> 0;
      islands.push(told, { heights: sum });
    }
    return [world.told, [await c.ask('still')], [await c.ask('creatures')], [await c.ask('day', { at: 4000 })], [await c.ask('winds', { at: 4000 })], islands, [await world.passage(passage.slice(2), passage[0], passage[1])]];
  }, { keys, passage });
  await page.close();
  const sums = here[4].filter((x) => x.heights).map((x, k) => x.heights === there[5].filter((y) => y.heights)[k].heights);
  const out = { numbers: 0, moved: 0, wrong: [] }, told = (all) => all.filter((x) => !x.heights);
  ['world', 'still', 'creatures', 'day', 'winds', 'islands', 'passage'].forEach((name, k) => apart(k ? told(here[k - 1]) : world, k ? told(there[k]) : there[0], name, out));
  console.log(`world ${seed}: ${out.numbers} numbers, ${out.moved} moved by their last place, ${out.wrong.length} apart; ${sums.filter(Boolean).length} of ${sums.length} islands' heights the same to the bit`);
  for (const w of out.wrong.slice(0, 12)) console.log(`  ${w}`);
  return out.wrong.length;
}

const server = await serve(), browser = await chromium.launch();
let wrong = 0;
for (const seed of seeds) wrong += await held(seed, browser, server.at);
await browser.close();
server.close();
process.exitCode = wrong ? 1 : 0;
