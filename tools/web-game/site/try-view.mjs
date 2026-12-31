// The view and the walk under real thumbs, on an unseen phone at home: how many swipes turn one round; whoever pushes one thumb towards Loth from the beach, some way beside her, comes to stand before her and is offered a word; the walking thumb slid sideways turns one; a look away is not taken back; a view left in the sky comes level. Usage: node tools/web-game/site/try-view.mjs <folder> [--site <a made site kept aside, in place of out/>] [--part <anything: it has one>]
import { mkdirSync } from 'node:fs';
import { join } from 'node:path';
import { aboard, quiet, stands, steers, wait } from './asea.mjs';
import { browsed, goes, shot, until } from './browsers.mjs';

const args = process.argv.slice(2), [folder] = args, b = await browsed({ folder: args.includes('--site') ? args[args.indexOf('--site') + 1] : undefined, server: {} }), wrong = [], holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} view: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};
mkdirSync(folder, { recursive: true });
const p = await b.opens('', { name: 'ann', phone: true }), cdp = await p.context().newCDPSession(p), fingers = new Map(), sends = (type, all = [...fingers]) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: all.map(([id, [x, y]]) => ({ id, x, y })) });
const down = (id, at) => (fingers.set(id, at), sends('touchStart')), move = (id, at) => (fingers.set(id, at), sends('touchMove')), up = async (id) => (await sends('touchEnd', [[id, fingers.get(id)]]), fingers.delete(id));
const around = (a) => Math.atan2(Math.sin(a), Math.cos(a)), is = () => p.evaluate(() => {
  const { state, body, voyage: { minds } } = window.walk, loth = minds.who('loth'), spot = loth?.at ?? loth?.spot;
  return { yaw: state.yaw, pitch: state.pitch, at: [...body.at], far: spot && Math.hypot(spot[0] - body.at[0], spot[2] - body.at[2]), off: spot && Math.atan2(spot[0] - body.at[0], spot[2] - body.at[2]) - state.yaw, mark: minds.markFor?.id ?? null };
});

async function swipes(id, from, by, ms = 100) {
  await down(id, from);
  for (let i = 1; i <= 4; i++) await wait(ms / 4), await move(id, [from[0] + (by[0] * i) / 4, from[1] + (by[1] * i) / 4]);
  await up(id);
  await wait(120);
}

async function begins(off = 0) {
  await p.evaluate(() => window.walk.voyage.minds.ends?.());
  const loth = await p.evaluate(() => (window.walk.voyage.minds.who('loth').at ?? window.walk.voyage.minds.who('loth').spot));
  await stands(p, 1296, 898, loth[0], loth[2]);
  await p.evaluate((off) => (window.walk.state.yaw += off), off);
  await wait(900);
}

try {
  await goes(p);
  await quiet(p);
  await aboard(p, 0.3);
  await steers(p, 0.02);
  await until(p, () => window.walk.key === 'home-village' && window.walk.life && window.walk.voyage.minds?.who('loth')?.here !== undefined, null, 40000);
  await p.evaluate(() => (clearInterval(window.steering), (window.walk.voyage.minds.hold.triesAt = 1e9), window.walk.voyage.morning && Object.assign(window.walk.voyage.morning, { done: true, greets: -1, met: { v: null, t: 60 } })));
  await begins();
  let turned = 0, n = 0;
  for (; n < 12 && turned < Math.PI * 0.95; n++) {
    const { yaw } = await is();
    await swipes(1, [250, 500], [110, 0]);
    turned += around((await is()).yaw - yaw);
  }
  holds('at most five quick swipes turn one round', n <= 5, `${n} swipes`);
  for (const off of [0.04, -0.1]) {
    await begins(off);
    await shot(p, join(folder, `view-from-${off}.png`));
    const from = Date.now(), before = await is();
    await down(1, [95, 700]);
    await move(1, [95, 640]);
    await until(p, () => {
      const l = window.walk.voyage.minds.who('loth'), s = l.at ?? l.spot, { body } = window.walk, far = Math.hypot(s[0] - body.at[0], s[2] - body.at[2]);
      window.least = Math.min(window.leastFrom === undefined ? 1e9 : (window.least ?? 1e9), far);
      window.leastFrom ??= 1;
      return far < 2.3 || far > window.least + 1.5;
    }, null, 45000);
    await wait(500);
    const there = await is();
    await up(1);
    await p.evaluate(() => (delete window.leastFrom, delete window.least));
    await wait(1200);
    const now = await is();
    holds(`one thumb towards her, ${off} aside, brings one before her`, now.far < 2.9 && Math.abs(around(now.off)) < 0.35 && !!now.mark, `${before.far.toFixed(0)} m off, ${((Date.now() - from) / 1000).toFixed(0)} s; ${there.far.toFixed(1)} m, looks ${around(now.off).toFixed(2)} aside, mark ${now.mark}`);
    await shot(p, join(folder, `view-before-her-${off}.png`));
  }
  await begins(2);
  const was = await is();
  await down(1, [95, 700]);
  await move(1, [150, 700]);
  await wait(1500);
  await up(1);
  holds('the walking thumb slid sideways turns one', around((await is()).yaw - was.yaw) > 0.6, `${around((await is()).yaw - was.yaw).toFixed(2)}`);
  await begins(0);
  await p.evaluate(() => { const { body } = window.walk; body.set(1296, undefined, 898); });
  await down(1, [95, 700]);
  await move(1, [95, 645]);
  await wait(500);
  await swipes(2, [230, 480], [90, 0]);
  const away = (await is()).yaw;
  await wait(1500);
  holds('a look away is not taken back', Math.abs(around((await is()).yaw - away)) < 0.05, `${around((await is()).yaw - away).toFixed(3)}`);
  await up(1);
  await begins(0);
  await p.evaluate(() => Object.assign(window.walk.voyage.minds, { sends: { id: 'loth', till: 1e9 }, goesTo: { id: 'loth', for: 45 } }));
  await wait(1500);
  const led = await is();
  await swipes(2, [230, 480], [110, 0]);
  await wait(700);
  const looks = await is();
  holds('while a sign leads one, one can look about and is still led', around(looks.yaw - led.yaw) > 0.4 && looks.far < led.far - 0.8, `${around(looks.yaw - led.yaw).toFixed(2)} aside, ${(led.far - looks.far).toFixed(1)} m nearer`);
  await p.evaluate(() => ((window.walk.voyage.minds.goesTo = window.walk.voyage.minds.sends = null), window.walk.voyage.walksOn(false)));
  await begins(0);
  await down(1, [95, 700]);
  await move(1, [95, 645]);
  await p.evaluate(() => (window.walk.state.pitch = 1));
  await wait(4000);
  await up(1);
  holds('a view left in the sky comes level while one walks', (await is()).pitch < 0.45, `${(await is()).pitch.toFixed(2)}`);
} catch (e) {
  holds(`played to its end (${e.message.split('\n')[0]})`, false);
}
holds('no page complained', !b.said.length, b.said.slice(0, 3).join(' | '));
await b.close();
process.exit(wrong.length ? 1 : 0);
