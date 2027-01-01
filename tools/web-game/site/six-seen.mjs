// Six on one raft as a player sees them, and what they cost a phone: one page in the common world and five programs who say what a real page says, standing at the places the rules give. Pictures from the oar, from the bow and from a second raft, on a wide screen and on an upright phone (the seventh's is try-six.mjs's); and the milliseconds of script a frame on the phone's setting with one, four and six on deck and back again, as this machine has it and slowed four times. The card of a real phone is not in it. Usage: node tools/web-game/site/six-seen.mjs <folder for pictures> [--phone] [--costs]
import { mkdirSync, mkdtempSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { quiet, wait } from './asea.mjs';
import { blind, browsed, goes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), [folder] = args, phone = args.includes('--phone') || args.includes('--costs'), costs = args.includes('--costs'), { WebSocket } = createRequire(new URL('../server/server.mjs', import.meta.url))('ws');
mkdirSync(folder, { recursive: true });
const b = await browsed({ server: { worlds: mkdtempSync(join(tmpdir(), 'six-seen-')), common: 16, limits: { fromOne: 16 } } }), page = await b.opens('', { name: 'mia', phone, ...(phone ? { scale: costs ? 1 : 2 } : { size: [1280, 720] }), share: 0.5 });
await goes(page, 'Mia');
await quiet(page);
await page.evaluate(() => {
  const { voyage: v } = window.walk;
  v.boards(null, [0.3, 0.02, -0.9]);
  v.worker.postMessage({ castOff: true, puts: [v.crossing.told[10] + 160, v.crossing.told[11] + 90, 40] });
});
await wait(2500);
await page.evaluate(() => {
  window.walk.voyage.uses(true);
  window.walk.voyage.casts();
});
const party = page.url().split('/').at(-1), raft = await page.evaluate(() => window.walk.voyage.raft), began = performance.now(), all = [], At = [[-62, -142, 1, 1, 0], [-75, 65, 0, 0, 0.5], [75, 65, 0, 0, 0.3], [-75, -5, 0, 0, -0.4], [75, 135, 0, 0, -0.2]];
async function joins() {
  const i = all.length + 1, [x, z, how, works, yaw] = At[i - 1], s = new WebSocket(`ws://127.0.0.1:${b.port}/room`, { headers: { origin: `http://127.0.0.1:${b.port}` } }), said = () => {
    const t = (performance.now() - began) / 1000;
    return { yaw: 0, pitch: 0, doing: 'walk', who: i, sits: [0, 1, 0], s: Math.round(t * 1000) / 1000, waves: 0, high: 0.42, found: 0, me: 1899454706 + i, term: 0, turn: i + 1, place: 'the-cay', raft, aboard: [x, z, Math.round((yaw + 0.2 * Math.sin(t / 2 + i)) * 1000), 0, how, works, works ? 300 : -1, 0] };
  };
  await new Promise((r) => s.on('open', r));
  s.send(JSON.stringify({ t: 'hello', party, key: i.toString(16).padStart(32, '0'), rooms: [] }));
  s.send(JSON.stringify({ t: 'in', r: 'the-crossing', s: said() }));
  all.push({ s, says: setInterval(() => s.readyState === 1 && s.send(JSON.stringify({ t: 'is', r: 'the-crossing', s: said() })), 1000 / 12) });
}

function goesAway() {
  const { s, says } = all.pop();
  clearInterval(says);
  s.close();
}
const crew = (n) => until(page, (n) => window.walk.voyage.mates().length === n, n, 10000);

if (costs) {
  await blind(page, false);
  await page.evaluate(() => {
    const real = requestAnimationFrame;
    window.scripts = [];
    window.requestAnimationFrame = (f) => real((now) => {
      const from = performance.now();
      f(now);
      window.scripts.push(performance.now() - from);
    });
  });
  await blind(page);
  const cdp = await page.context().newCDPSession(page), rows = [];
  await until(page, () => window.walk.voyage.places['home-village']?.whole, null, 30000);
  for (const n of [1, 4, 6, 4, 1]) {
    while (all.length < n - 1) await joins();
    while (all.length > n - 1) goesAway();
    await crew(n - 1);
    await wait(2500);
    for (const rate of [1, 4]) {
      await cdp.send('Emulation.setCPUThrottlingRate', { rate });
      rows.push({ aboard: n, 'slowed by': rate, ...await page.evaluate(async () => {
        await new Promise((r) => setTimeout(r, 300));
        window.scripts.length = 0;
        await new Promise((r) => setTimeout(r, 4000));
        const v = window.scripts.filter((x) => x > 0.3).sort((x, y) => x - y), { counted } = window.walk.drawn, f = (x) => Math.round(x * 10) / 10;
        return { frames: v.length, 'half ms': f(v[Math.floor(v.length / 2)]), '95 of 100 ms': f(v[Math.floor(v.length * 0.95)]), 'the raft ms': f(window.walk.voyage.spent), triangles: counted.triangles, draws: counted.draws };
      }) });
    }
    await cdp.send('Emulation.setCPUThrottlingRate', { rate: 1 });
  }
  console.table(rows);
} else {
  while (all.length < 5) await joins();
  await crew(5);
  await page.evaluate(() => (window.share_ = 1));
  await wait(5000);
  const name = phone ? 'phone' : 'wide', looks = (how) => page.evaluate((how) => new Function(`return (${how})`)()(window.walk.voyage, window.walk.state), how.toString());
  await looks((v, s) => Object.assign(s, { yaw: v.pose.yaw, pitch: -0.02 }));
  await wait(400);
  await shot(page, join(folder, `from-the-oar-${name}.png`));
  await looks((v, s) => {
    v.stops();
    clearInterval(window.held);
    window.held = setInterval(() => Object.assign(v, { local: [innerWidth > innerHeight ? 0.1 : 0.5, 0.02, 1.8] }), 5);
    Object.assign(s, { yaw: v.pose.yaw + Math.PI, pitch: -0.12 });
  });
  await wait(1200);
  await looks((v, s) => Object.assign(s, { yaw: v.pose.yaw + Math.PI, pitch: -0.12 }));
  await shot(page, join(folder, `from-the-bow-${name}.png`));
  await page.evaluate(() => {
    const { voyage: v } = window.walk;
    clearInterval(window.held);
    v.local = [0.6, 0.02, 0.4];
    v.ties(v.row[0], v.row[2], 0.6, false);
  });
  const other = await b.opens('', { name: 'bob', phone, ...(phone ? { scale: 2 } : { size: [1280, 720] }), share: 1 });
  await goes(other, 'Bob');
  await quiet(other);
  await wait(1500);
  await other.evaluate(() => {
    const { voyage: v } = window.walk;
    v.boards(null, [0.6, 0.02, -1.6]);
    const near = [...v.fleet.values()][0];
    v.worker.postMessage({ castOff: true, puts: [near.at[0] + 4.5, near.at[2] - 3, 40] });
    v.worker.postMessage({ ties: [near.at[0] + 4.5, near.at[2] - 3, 0.6, false] });
  });
  await wait(1200);
  await other.evaluate(() => {
    const { voyage: v, state } = window.walk, [x, , z] = v.feet(), { at } = [...v.fleet.values()][0].pose;
    Object.assign(state, { yaw: Math.atan2(at[0] - x, at[2] - z), pitch: -0.06 });
  });
  console.log(JSON.stringify(await other.evaluate(() => [window.walk.voyage.fleet.size, window.walk.voyage.raft, window.walk.together.friends.size])));
  await wait(300);
  await shot(other, join(folder, `from-a-second-raft-${name}.png`));
}
for (const s of b.said.slice(0, 5)) console.log('said', s.slice(0, 200));
while (all.length) goesAway();
await b.close();
process.exit(0);
