// Plays the three rumours as somebody would, by the page's own keys, and says what came of it: the way from the fire to the beach and up the tree at a walk, the raft rowed into the cave, the light that stays while one looks and goes when one does not, and two friends on one raft who see the same second. Usage: node tools/walk-rumours/play.mjs <folder> [--only dawn,climb,noon,night,friends]
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), only = args.includes('--only') ? args.splice(args.indexOf('--only'), 2)[1].split(',') : null, folder = resolve(args[0]), out = join(here, 'out');
mkdirSync(folder, { recursive: true });

async function goes(page, points, most, near = 1.2, runs = false) {
  return page.evaluate(async ([points, most, near, runs]) => {
    const w = window.walk, began = performance.now(), turn = () => new Promise((r) => requestAnimationFrame(r)), from = w.rumour.second;
    let seen = null, round = 0, side = 1;
    w.state.keys.add('KeyW');
    if (runs) w.state.keys.add('ShiftLeft');
    for (const [x, z] of points) {
      while (Math.hypot(w.body.at[0] - x, w.body.at[2] - z) > near) {
        if (performance.now() - began > most * 1000) {
          w.state.keys.clear();
          return { stuck: w.body.at.map((v) => Math.round(v * 10) / 10), toward: [x, z], state: Object.keys(w.state).filter((k) => ['wakes', 'rises', 'sat', 'climb', 'ladder'].includes(k) && w.state[k]) };
        }
        const now = performance.now();
        if (now - (seen?.when ?? -9e9) > 1500) {
          if (seen && Math.hypot(w.body.at[0] - seen.at[0], w.body.at[2] - seen.at[1]) < 0.35) [round, side] = [now + 2200, -side];
          seen = { when: now, at: [w.body.at[0], w.body.at[2]] };
        }
        if (!w.state.ladder) w.state.yaw = Math.atan2(x - w.body.at[0], z - w.body.at[2]) + (now < round ? 1.35 * side : 0);
        await turn();
      }
    }
    w.state.keys.clear();
    return { at: w.body.at.map((v) => Math.round(v * 10) / 10), seconds: Math.round(w.rumour.second - from) };
  }, [points, most, near, runs]);
}

const plays = {
  async dawn() {
    const { page, said, close } = await opened(out, 'first-dawn', { size: [400, 225] });
    await page.waitForTimeout(9000);
    await page.screenshot({ path: join(folder, 'dawn-waking.png') });
    console.log('dawn: to the beach', JSON.stringify(await goes(page, [[1294.4, 862.4], [1294.4, 857.6], [1297.4, 852.8], [1302.2, 848], [1311.8, 838.4], [1321.4, 828.8], [1325, 825.2]], 110, 0.6, true)));
    await page.evaluate(() => Object.assign(window.walk.state, { yaw: (206 * Math.PI) / 180, pitch: 0.02 }));
    await page.waitForTimeout(700);
    await page.screenshot({ path: join(folder, 'dawn-beach.png') });
    console.log('dawn:', said.join(' ').slice(0, 800) || 'no error');
    await close();
  },
  async climb() {
    const { page, said, close } = await opened(out, 'first-dawn', { size: [640, 360] }), { stand, foot } = await page.evaluate(() => window.walk.drawn.town.facts.ladders[0]);
    console.log('climb: to the tree', JSON.stringify(await goes(page, [[stand[0], stand[2]]], 35, 0.5)));
    const up = await page.evaluate(async ([x, z]) => {
      const w = window.walk, began = performance.now();
      w.state.keys.add('KeyW');
      while (performance.now() - began < 40000 && !(w.body.at[1] > 17 && !w.state.ladder)) {
        if (!w.state.ladder) w.state.yaw = Math.atan2(x - w.body.at[0], z - w.body.at[2]);
        await new Promise((r) => requestAnimationFrame(r));
      }
      w.state.keys.clear();
      await new Promise((r) => setTimeout(r, 1500));
      return { at: w.body.at, stands: w.body.stands, second: w.rumour.second };
    }, [foot[0], foot[2]]);
    console.log('climb: up', JSON.stringify(up));
    await page.evaluate(() => Object.assign(window.walk.state, { yaw: (206 * Math.PI) / 180, pitch: -0.02 }));
    await page.waitForTimeout(700);
    await page.screenshot({ path: join(folder, 'climb-top.png') });
    if (said.length) console.log('climb:', said.join(' ').slice(0, 800));
    await close();
  },
  async noon() {
    const { page, said, close } = await opened(out, 'still-noon', { size: [640, 360] });
    await page.keyboard.press('KeyE');
    await page.keyboard.down('KeyW');
    const rows = [];
    for (let i = 0; i < 5; i++) {
      await page.waitForTimeout(6000);
      rows.push(await page.evaluate(() => [Math.round(window.walk.rumour.second), Math.round(window.walk.rumour.rows)]));
    }
    console.log('noon: seconds and metres rowed', JSON.stringify(rows));
    await page.evaluate(() => (window.walk.rumour.rows = 262));
    await page.waitForTimeout(16000);
    await page.keyboard.up('KeyW');
    console.log('noon: comes to rest at', await page.evaluate(() => window.walk.rumour.rows.toFixed(1)));
    await page.screenshot({ path: join(folder, 'noon-end.png') });
    console.log('noon:', said.join(' ').slice(0, 800) || 'no error');
    await close();
  },
  async night() {
    const { page, said, close } = await opened(out, 'deep-night', { size: [640, 360] });
    const saw = await page.evaluate(async () => {
      const w = window.walk, m = w.rumour, wait = (s) => new Promise((r) => setTimeout(r, s * 1000)), out = {};
      m.set += 47;
      const aims = () => {
        const p = m.lights[2].at, e = m.deck.stood(), d = [p[0] + m.deck.at[0] - e[0], p[1] - e[1] - 1.6, p[2] + m.deck.at[1] - e[2]];
        Object.assign(w.state, { yaw: Math.atan2(d[0], d[2]), pitch: Math.max(-1.45, Math.atan2(d[1], Math.hypot(d[0], d[2]))) });
      };
      const until = performance.now() + 22000;
      while (performance.now() < until) (aims(), await wait(0.05));
      Object.assign(out, { looked: Math.round(m.second), stayed: m.left === null });
      Object.assign(w.state, { yaw: 0, pitch: 0.2 });
      const from = performance.now();
      while (m.left === null && performance.now() - from < 15000) await wait(0.1);
      out.wentAfter = Math.round((performance.now() - from) / 100) / 10;
      await wait(24);
      return { ...out, hour: Math.round(w.state.t * 100) / 100 };
    });
    console.log('night:', JSON.stringify(saw));
    await page.screenshot({ path: join(folder, 'night-morning.png') });
    console.log('night:', said.join(' ').slice(0, 800) || 'no error');
    await close();
  },
  async friends() {
    const { pages: [a, b], said, close } = await opened(out, 'still-noon', { size: [480, 270], standin: {}, tabs: 2 });
    await a.bringToFront();
    await a.evaluate(() => (window.walk.rumour.rows = 90));
    await b.waitForTimeout(3000);
    const both = await Promise.all([a, b].map((p) => p.evaluate(() => ({ friends: window.walk.together.friends.size, second: Math.round(window.walk.rumour.second * 10) / 10, now: Date.now() / 1000, rows: Math.round(window.walk.rumour.rows), off: [...window.walk.together.friends.values()].map((f) => f.at && Math.hypot(...f.at.map((v, k) => v - window.walk.rumour.deck.pose.at[k])).toFixed(1)) }))));
    console.log('friends:', JSON.stringify(both), said.join(' ').slice(0, 800) || 'no error');
    await close();
  },
};
const asked = Object.entries(plays).filter(([k]) => !only || only.includes(k));
for (let i = 0; i < asked.length; i += 3) await Promise.all(asked.slice(i, i + 3).map(([, f]) => f()));
