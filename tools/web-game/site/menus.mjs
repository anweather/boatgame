// The first screen, the menu's three pages, the player's options, the signs with their words and the feedback question, as a phone (390 by 844), a phone on its side and a laptop see them, two people in one world: for strangers to look at, and for the write-up. The site is made first (make.mjs). Usage: node tools/web-game/site/menus.mjs <folder> [--only phone,side,laptop]
import { mkdirSync, mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { blind, browsed, goes, ready, until } from './browsers.mjs';

const args = process.argv.slice(2), folder = args[0], only = args.includes('--only') ? args[args.indexOf('--only') + 1].split(',') : ['phone', 'side', 'laptop'], wait = (ms) => new Promise((r) => setTimeout(r, ms));
const Sizes = { phone: { phone: true, scale: 2, share: 0.5 }, side: { phone: true, size: [844, 390], scale: 1.5, share: 0.4 }, laptop: { size: [1280, 720], scale: 1, share: 0.5 } };
mkdirSync(folder, { recursive: true });
const b = await browsed({ server: { late: 5, more: 5, worlds: mkdtempSync(join(tmpdir(), 'menus-')), common: 16 } });
const shot = async (p, name) => {
  await wait(250);
  await p.screenshot({ path: join(folder, `${p.name}-${name}.png`), timeout: 30000 });
}, presses = async (p, id, name) => {
  await p.click(id);
  await shot(p, name);
};
const mia = await b.opens('', { name: 'mia', size: [320, 200], share: 0.2 });
await goes(mia, 'Mia');
await blind(mia);
for (const kind of only) {
  const p = await b.opens('', { ...Sizes[kind], name: kind });
  await ready(p);
  await until(p, () => /Mia/.test(document.getElementById('first-line').textContent), null, 12000);
  await wait(900);
  await shot(p, '1-first');
  await presses(p, '#more', '2-first-more');
  await p.click('#more');
  if (!(await goes(p, 'Joe'))) console.log(b.said.join('\n'), await p.evaluate(() => [document.getElementById('first-line').textContent, document.getElementById('trouble-said').textContent, document.getElementById('hint').textContent, window.walk?.key]));
  await p.evaluate(() => {
    const { state, voyage: v } = window.walk;
    Object.assign(state, { wakes: null, rises: null, low: 1.6, waves: 0, yaw: 0.5, pitch: -0.08 });
    v.morning.up = true;
    v.morning.stood_();
  });
  await until(p, () => window.walk.together.friends.size > 0, null, 15000);
  await blind(p, false);
  await wait(9000);
  await shot(p, '3-game');
  await presses(p, '#menu', '4-menu');
  await presses(p, '#menu-settings', '5-settings');
  await p.click('#settings .turns-back');
  await presses(p, '#menu-who', '6-who');
  await presses(p, '#party-list .more', '7-player');
  await p.click('#party .turns-back');
  await presses(p, '#say', '8-feedback');
  await p.click('#ask-later');
  await p.click('#menu');
  await presses(p, '#phone', '9-device');
  await p.close();
}
console.log(b.said.join('\n'));
await b.close();
process.exit(0);
