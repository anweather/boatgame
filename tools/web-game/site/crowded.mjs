// What a phone's page has to do when many stand on one dock: one page of 390 by 844 among so many programs who say what real pages say (server/crowd.mjs), looking at them all; how many of them it shows, the triangles and draws of a frame, and the milliseconds of script a frame as this machine has it and slowed four times. The card of a real phone is not in it. Usage: node tools/web-game/site/crowded.mjs <folder for pictures> [--many 1,2,4,8,16,32,50]
import { mkdirSync, mkdtempSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { wordOf } from '../server/crowd.mjs';
import { quiet, stands, wait } from './asea.mjs';
import { blind, browsed, goes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], many = (args.includes('--many') ? args[args.indexOf('--many') + 1] : '1,2,4,8,16,32,50').split(',').map(Number), { WebSocket } = createRequire(new URL('../server/server.mjs', import.meta.url))('ws');
mkdirSync(folder, { recursive: true });
const b = await browsed({ server: { worlds: mkdtempSync(join(tmpdir(), 'crowded-')), common: 64, limits: { fromOne: 64, perAddress: { connections: 200, comes: { most: 200, each: 50 } } } } }), page = await b.opens('about:blank', { name: 'mia', phone: true, share: 0.5 });
await page.route(/friends\.\w+\.js/, async (r) => {
  const a = await r.fetch();
  await r.fulfill({ response: a, body: (await a.text()).replace(/MostFriends ?= ?\d+/, 'MostFriends = 64') });
});
await page.goto(b.at);
await goes(page, 'Mia');
await quiet(page);
await page.evaluate(() => {
  const { voyage: v } = window.walk;
  v.boards(v.pose.out([0.3, 0.02, -0.9]), [0.3, 0.02, -0.9]);
  v.climb = null;
  v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
});
await until(page, () => window.walk.key === 'home-village', null, 40000);
await stands(page, 1326, 857, 1326, 866);
await page.evaluate(() => {
  const real = requestAnimationFrame;
  window.scripts = [];
  window.requestAnimationFrame = (f) => real((now) => {
    const from = performance.now();
    f(now);
    window.scripts.push(performance.now() - from);
  });
});
await wait(6000);
const cdp = await page.context().newCDPSession(page), party = page.url().split('/').at(-1), all = [], began = performance.now();
console.log('people  shown  triangles   of people  draws  script ms   95 of 100   slowed x4   95 of 100');
for (const n of many) {
  while (all.length < n - 1) {
    const i = all.length + 1, s = new WebSocket(`ws://127.0.0.1:${b.port}/room`, { headers: { origin: `http://127.0.0.1:${b.port}` } });
    s.on('error', (e) => console.log(e.message));
    await new Promise((r) => s.on('open', r).on('close', r));
    s.send(JSON.stringify({ t: 'hello', party, key: i.toString(16).padStart(32, '0'), rooms: [] }));
    s.send(JSON.stringify({ t: 'in', r: 'the-crossing', s: wordOf(i, 'dock', 0) }));
    all.push(setInterval(() => s.readyState === 1 && s.send(JSON.stringify({ t: 'is', r: 'the-crossing', s: wordOf(i, 'dock', (performance.now() - began) / 1000) })), 1000 / 12));
  }
  await wait(1800);
  const row = [];
  for (const rate of [1, 4]) {
    await cdp.send('Emulation.setCPUThrottlingRate', { rate });
    row.push(await page.evaluate(async () => {
      await new Promise((r) => setTimeout(r, 300));
      window.scripts.length = 0;
      await new Promise((r) => setTimeout(r, 2500));
      const v = window.scripts.filter((x) => x > 1).sort((x, y) => x - y), { counted } = window.walk.drawn;
      return { half: v[Math.floor(v.length / 2)], most: v[Math.floor(v.length * 0.95)], triangles: counted.triangles, draws: counted.draws, shown: [...window.walk.together.friends.values()].filter((f) => !f.said?.own && f.at).length };
    }));
  }
  await cdp.send('Emulation.setCPUThrottlingRate', { rate: 1 });
  const [a, c] = row, f = (v, k = 0) => (v ?? NaN).toFixed(k).padStart(9);
  page.alone ??= a.triangles;
  console.log(`${String(n).padStart(6)} ${String(a.shown).padStart(6)} ${f(a.triangles)}   ${f(a.triangles - page.alone)}  ${String(a.draws).padStart(5)}  ${f(a.half, 1)}   ${f(a.most, 1)}   ${f(c.half, 1)}   ${f(c.most, 1)}`);
  if ([16, 50].includes(n)) {
    await page.evaluate(() => (window.share_ = 1));
    await shot(page, join(folder, `dock-${n}.png`));
    await page.evaluate(() => (window.share_ = 0.5));
    await blind(page);
  }
}
all.forEach(clearInterval);
for (const s of b.said.slice(0, 5)) console.log('said', s.slice(0, 200));
await b.close();
process.exit(0);
