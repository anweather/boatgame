// Two friends in two browsers that know nothing of each other, on the web game as it is put up (`PUT-IT-UP.md`): one makes a party, sends the link, the other opens it and is on the same raft; a server that begins again, a tab opened twice, a page read anew. Takes pictures and says what was so. Usage: node tools/web-game/room/browser.mjs <address of the site> <folder for the pictures> ["command that starts the room server again"].
import { spawn } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join } from 'node:path';
import { aboard, facts, shot, steers, until } from '../../walk-sail/see.mjs';

const [site, folder, again] = process.argv.slice(2), { chromium } = createRequire(import.meta.url)('playwright'), said = [], fine = {};
mkdirSync(folder, { recursive: true });
const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
const person = (scale = 2) => browser.newContext({ ignoreHTTPSErrors: true, viewport: { width: 800, height: 450 }, deviceScaleFactor: scale });

async function opens(context, party, name) {
  const page = await context.newPage();
  page.on('pageerror', (e) => said.push(`${name}: ${e.message}`));
  page.on('websocket', (s) => s.url().includes(party) && said.push(`${name}: the party is in the socket's address`));
  await page.goto(`${site}/p/${party}#the-cay,crossingdebug`);
  await page.waitForFunction(() => window.walk?.state.walking, null, { timeout: 60000, polling: 100 });
  await page.addStyleTag({ content: '#debug{display:none!important}' });
  await page.evaluate(() => Object.defineProperty(window.walk.state, 'share', { get: () => 0.4, set: () => {} }));
  return page;
}

const friends = (page) => page.evaluate(() => window.walk.together.friends.size), peer = (page) => page.evaluate(() => window.walk.together.me);
const [a, b, c] = [await person(), await person(), await person(1)], first = await a.newPage();
await first.goto(`${site}/`);
const party = await first.evaluate(() => window.partyLine.make());
await first.close();
const [one, two] = [await opens(a, party, 'one'), await opens(b, party.toLowerCase(), 'two')];
for (const [p, who] of [[one, 0], [two, 3]]) await p.evaluate((w) => (window.walk.state.who = w), who);
fine.seeEachOther = await until(one, () => window.walk.together.friends.size === 1, null, 15000);
await aboard(one);
await steers(one);
await until(two, () => window.walk.voyage.touched && window.walk.voyage.others.size, null, 10000);
await aboard(two, [-0.5, 0.02, -0.9]);
await steers(two);
await two.waitForTimeout(4000);
for (const [p, yaw] of [[one, -1.35], [two, 1.35]]) await p.evaluate((y) => Object.assign(window.walk.state, { yaw: window.walk.voyage.pose.yaw + y, pitch: -0.2 }), yaw);
await two.waitForTimeout(1500);
const [x, y] = [await facts(one), await facts(two)];
fine.oneRaft = x.raft === y.raft && x.captain === 'me' && y.captain === 'other' && x.mine.oar && y.mine.sheet;
await Promise.all([shot(one, join(folder, 'one.png')), shot(two, join(folder, 'two.png'))]);

const stranger = await opens(c, await two.evaluate(() => window.partyLine.make()), 'stranger');
await stranger.waitForTimeout(1500);
fine.strangerSeesNobody = (await friends(stranger)) === 0 && (await friends(one)) === 1;
await stranger.close();

const keys = [await peer(one), await peer(two)];
if (again) {
  const began = Date.now(), ended = new Promise((r) => spawn('sh', ['-c', again], { stdio: 'ignore' }).once('exit', r));
  fine.missedWhileItBegins = await until(one, () => window.partyLine.state === 'away', null, 15000);
  await ended;
  fine.backAfterItBegan = (await until(one, () => window.partyLine.state === 'in' && window.walk.together.friends.size === 1, null, 20000)) && (await until(two, () => window.partyLine.state === 'in' && window.walk.together.friends.size === 1, null, 20000));
  fine.secondsApart = Math.round((Date.now() - began) / 100) / 10;
  fine.theSameOnes = (await peer(one)) === keys[0] && (await peer(two)) === keys[1];
}

await two.reload();
await two.waitForFunction(() => window.walk?.state.walking, null, { timeout: 60000, polling: 100 });
await until(two, () => window.walk.together.friends.size === 1, null, 15000);
fine.readAnewTheSame = (await peer(two)) === keys[1];
const [twin] = await Promise.all([b.waitForEvent('page'), two.evaluate(() => void window.open(location.href))]);
await twin.waitForFunction(() => window.walk?.state.walking && window.partyLine.state === 'in' && window.walk.together.me, null, { timeout: 60000, polling: 100 });
await twin.waitForTimeout(1500);
fine.openedTwiceIsTwo = (await peer(twin)) !== keys[1] && (await two.evaluate(() => window.partyLine.state)) === 'in';
fine.said = [...new Set(said)];
console.log(JSON.stringify(fine, null, 1));
await browser.close();
process.exit(Object.values(fine).includes(false) || said.length ? 1 : 0);
