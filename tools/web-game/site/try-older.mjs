// A world kept by an older version of the web game, found again by this one: an unseen browser plays the older version's own page on its own server, closes it; then this version stands at the same address on the same folder, and the same browser opens the plain address, sees its world in the list, goes in and stands where it stood; once more by the world's own link (`own`). `shared`: the same in the world everybody lands in. `open`: the older page is not closed but left open while the server changes under it; it goes on, and it and a friend with this version's page see one another, and Rar too when he tells the friend a long line. Usage: node tools/web-game/site/try-older.mjs <folder for pictures> <an older checkout with its site made and npm ci run in its server> [--part own|shared|open] (own if not said; the other two want an older version that has the shared world)
import { mkdirSync, mkdtempSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { pathToFileURL } from 'node:url';
import { aboard, quiet, stands, wait } from './asea.mjs';
import { goes, moreOf, ready, shot, until } from './browsers.mjs';
import { Jokes } from '../minds/jokes.mjs';
import { served } from './serve.mjs';

const [folder, older] = process.argv.slice(2, 4).map((f) => resolve(f)), part = process.argv.includes('--part') ? process.argv[process.argv.indexOf('--part') + 1] : 'own', { chromium } = createRequire(import.meta.url)('playwright'), kept = mkdtempSync(join(tmpdir(), 'try-older-')), wrong = [], said = [];
mkdirSync(folder, { recursive: true });
const holds = (what, fine, more = '') => {
  console.log(`${fine ? 'yes' : 'NO '} older, ${part}: ${what}${more ? ` (${more})` : ''}`);
  if (!fine) wrong.push(what);
};

async function up(root, port) {
  const from = (f) => import(pathToFileURL(join(root, 'tools/web-game/server', f)).href), [{ RoomServer }, { Worlds }, { remembers }, commons] = await Promise.all([from('room-server.mjs'), from('worlds.mjs'), from('minds.mjs'), from('commons.mjs').catch(() => null)]);
  const worlds = await new Worlds(kept).begins(), room = new RoomServer({ worlds, remembers, secret: Buffer.alloc(32, 7), ...(commons ? { commons: await new commons.Commons(worlds, { seats: 16 }).begins() } : {}) }), its = await room.opens(0), site = await served(join(root, 'tools/web-game/site/out'), port, undefined, its);
  return { at: site.at, port: Number(new URL(site.at).port), ends: async () => (await room.closes(), await worlds.ends(), site.close()) };
}

const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), context = await browser.newContext({ viewport: { width: 390, height: 844 }, deviceScaleFactor: 2 });
await context.addInitScript(() => {
  const g = WebGL2RenderingContext.prototype;
  for (const k of ['drawArrays', 'drawElements', 'drawArraysInstanced', 'drawElementsInstanced', 'clear']) {
    const real = g[k];
    g[k] = function (...a) {
      return window.blind ? undefined : real.apply(this, a);
    };
  }
});
const opens = async (url) => {
  const p = await context.newPage();
  p.on('pageerror', (e) => said.push(e.message));
  await p.goto(url);
  return p;
}, state = (p) => p.evaluate(() => ({ code: location.pathname.split('/').at(-1), key: window.walk.key, on: window.walk.voyage.on, body: window.walk.body.at.map((n) => Math.round(n * 10) / 10), who: window.walk.state.who, raft: [window.walk.voyage.row[0], window.walk.voyage.row[2]].map(Math.round), rar: window.walk.voyage.minds?.own.rows.map((r) => r.slice(1, 4).join()) })), same = (a, b) => a.code === b.code && a.key === b.key && !b.on && Math.hypot(a.body[0] - b.body[0], a.body[2] - b.body[2]) < 0.7;

async function begins(p, name) {
  await ready(p);
  if (part !== 'own' || !(await until(p, () => document.getElementById('fresh') && !document.getElementById('fresh').hidden, null, 4000))) return goes(p, name);
  if (await p.locator('#name').isVisible()) await p.fill('#name', name);
  if (await p.locator('#more').count()) await moreOf(p);
  await p.click('#fresh');
  await p.evaluate(() => (window.blind = true));
  return until(p, () => window.walk?.state.walking && document.getElementById('first').classList.contains('gone'), null, 60000);
}

async function staysOpen(p, stood, port) {
  const was = await state(p);
  await stood.ends();
  await wait(1500);
  const next = await up(resolve(import.meta.dirname, '../../..'), port), isIn = await until(p, () => window.partyLine.state === 'in', null, 30000), now = await state(p);
  holds('the older page finds the new server by itself and stands where it stood', isIn && same(was, now), JSON.stringify([was, now]));
  const other = await browser.newContext({ viewport: { width: 390, height: 844 } }), q = await other.newPage();
  q.on('pageerror', (e) => said.push(e.message));
  await q.goto(`${next.at}p/${was.code}`);
  await goes(q, 'Joe');
  await until(q, () => window.walk.voyage?.pose, null, 20000);
  if (!(await until(q, () => window.walk.key === 'home-village', null, 3000))) {
    await aboard(q, 0.3);
    await q.evaluate(() => {
      const { voyage: v } = window.walk;
      v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
    });
    await until(q, () => window.walk.key === 'home-village' && window.walk.voyage.minds?.hand, null, 40000);
  }
  await stands(q, 1324, 866, 1326, 866);
  const sees = (o) => until(o, () => [...window.walk.together.friends].some(([k, f]) => !k.startsWith('of the game') && f.at && f.said), null, 15000);
  holds('it and a friend with the new page see one another', (await sees(p)) && (await sees(q)));
  await until(q, () => window.walk.voyage.minds?.hand?.ready, null, 15000);
  await q.evaluate((text) => {
    const { minds: m } = window.walk.voyage;
    m.keeping.says('rar', 'look', 'you', 0, text);
  }, Jokes[6].say);
  await wait(3000);
  const seen = await p.evaluate(() => {
    const { voyage: v } = window.walk, theirs = [...v.others].filter(([k]) => !k.startsWith('of the game')).map(([, o]) => o.said.folk);
    return { folk: theirs.every((f) => f?.h), line: theirs[0]?.e?.at(-1)?.[5] ?? '', rar: !!v.minds.hand.friend?.at };
  });
  holds('Rar stays for the older page when he tells the friend a long line', seen.folk && seen.rar, JSON.stringify(seen));
  await shot(p, join(folder, 'older-open.png'));
  await next.ends();
}

try {
  let stood = await up(older, 0), p = await opens(stood.at);
  const { port } = stood;
  await begins(p, 'Mia');
  await quiet(p);
  await aboard(p, 0.3);
  await p.evaluate(() => {
    const { voyage: v } = window.walk;
    v.worker.postMessage({ castOff: true, puts: [v.crossing.home.dockHead[0] + 6, v.crossing.home.dockHead[1] + 6, 40] });
  });
  await until(p, () => window.walk.key === 'home-village' && window.walk.voyage.minds?.hand, null, 40000);
  await stands(p, 1326, 866, 1322, 854);
  await p.evaluate(() => window.walk.voyage.minds.adds('rar', 'met'));
  await wait(9000);
  if (part === 'open') {
    await staysOpen(p, stood, port);
    throw null;
  }
  const was = await state(p), shared = await p.evaluate(() => !!window.walkSite?.isCommon);
  await p.close();
  await stood.ends();
  stood = await up(resolve(import.meta.dirname, '../../..'), port);
  p = await opens(stood.at);
  if (part === 'shared') {
    holds('the first screen says Continue', await until(p, () => document.getElementById('go').textContent === 'Continue', null, 20000));
    await shot(p, join(folder, 'older-shared.png'));
    await goes(p);
    await wait(3000);
    const now = await state(p);
    holds('one stands where one stood in the shared world, as the same figure', same(was, now) && was.who === now.who && now.rar?.includes('rar,met,'), JSON.stringify([was, now]));
    await p.close();
    await stood.ends();
    throw null;
  }
  if (shared) {
    await until(p, () => document.getElementById('go').textContent === 'Continue', null, 20000);
    const seen = await p.evaluate(() => [document.getElementById('go').innerText, document.getElementById('picked').innerText]);
    await shot(p, join(folder, 'older-first.png'));
    holds('whoever was in the shared world of the older version is asked to go on there', seen[0] === 'Continue' && /in the home village/.test(seen[1]), JSON.stringify(seen));
    await p.click('#go');
  } else {
    await until(p, () => document.querySelectorAll('#worlds > li').length === 1 && document.getElementById('go').textContent === 'Play', null, 20000);
    const seen = await p.evaluate(() => [document.getElementById('first-line').innerText, document.querySelector('#worlds > li')?.innerText ?? '']);
    await shot(p, join(folder, 'older-first.png'));
    holds('the world of the older version stands in the list, below the one everybody lands in', /You were in the home village/.test(seen[1]), JSON.stringify(seen));
    holds('the first screen says that there are worlds of one\'s own', await p.evaluate(() => document.getElementById('more').textContent === 'Your worlds and more'));
    await moreOf(p);
    await p.click('#worlds > li .opens');
  }
  await until(p, (c) => location.pathname.endsWith(c), was.code, 15000);
  if (!(await until(p, () => window.walk?.state?.walking && document.getElementById('first').classList.contains('gone'), null, 12000))) await goes(p);
  await wait(3000);
  let now = await state(p);
  holds('one goes in and stands where one stood', same(was, now), JSON.stringify([was, now]));
  holds('as the same figure, and Rar remembers', was.who === now.who && now.rar?.includes('rar,met,'), JSON.stringify(now.rar));
  await shot(p, join(folder, 'older-back.png'));
  await wait(5000);
  await p.close();
  p = await opens(`${stood.at}p/${was.code}`);
  await goes(p);
  await wait(3000);
  now = await state(p);
  holds('the world\u2019s own link leads into it as before', same(was, now), JSON.stringify(now));
  await p.close();
  await stood.ends();
} catch (e) {
  if (e) holds(`the story to its end: ${e.message.split('\n')[0]}`, false);
}
holds('no page complained', !said.length, said.slice(0, 4).join(' | '));
await browser.close();
process.exit(wrong.length ? 1 : 0);
