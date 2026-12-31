// Unseen browsers for trying the site: each somebody of their own (a context: nothing shared but the server), a computer or a phone of 390 by 844, with a line as slow or lossy as one likes, and what the tries ask of them. Used by try.mjs, times.mjs and pictures.mjs. A page opened `as` another is the same browser later: it has that one's memory. `again()` ends the server and begins it anew. With WEB_GAME_AT=<port> they play what listens there on this machine (the images just built: web-game/pipeline/played.mjs), over the same bad line, and not the files and the server of this folder.
import { createRequire } from 'node:module';
import { existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { served } from './serve.mjs';

const here = dirname(fileURLToPath(import.meta.url)), { chromium } = createRequire(import.meta.url)('playwright');

async function roomed({ late = 5, more = 10, limits, heard = null, minds = null, worlds = null, common = 0 } = {}) {
  const found = [join(here, '..'), join(here, 'build/tools/web-game')].map((d) => join(d, 'server')).find((d) => existsSync(join(d, 'node_modules/ws')));
  if (!found) throw new Error('no room server: put web-game/server here (or its branch into build/) and run npm ci in it');
  const [{ RoomServer }, { laid }, { Commons }] = await Promise.all(['room-server.mjs', 'badline.mjs', 'commons.mjs'].map((f) => import(pathToFileURL(join(found, f)).href))), { Worlds } = worlds ? await import(pathToFileURL(join(found, 'worlds.mjs')).href) : {}, { remembers } = await import(pathToFileURL(join(found, 'minds.mjs')).href), begins = async (at) => {
    const kept = worlds ? await new Worlds(worlds, { room: { writes: 1000 } }).begins() : null, commons = common && kept ? await new Commons(kept, { seats: common }).begins() : null, room = new RoomServer({ commons, limits: { ...(worlds ? { born: 3000 } : {}), ...(common ? { ofAll: common } : {}), ...limits }, heard, minds, worlds: kept, remembers, secret: Buffer.alloc(32, 7) });
    return { room, kept, port: await room.opens(at) };
  }, own = await begins(0), road = await laid(own.port, { late, more });
  own.again = async () => {
    await own.room.closes();
    await own.kept?.ends();
    Object.assign(own, await begins(own.port));
  };
  return Object.assign(own, { road });
}

async function builtAt(port, { late = 5, more = 10 } = {}) {
  const { laid } = await import('../server/badline.mjs'), road = await laid(port, { late, more });
  return { port, road, site: { at: `http://127.0.0.1:${road.port}/`, close: () => {} } };
}

export async function browsed({ line, folder, server = null } = {}) {
  const built = server && Number(process.env.WEB_GAME_AT), own = built ? await builtAt(built, server) : server ? await roomed(server) : null, site = own?.site ?? await served(folder, 0, line, own?.port, own?.road.port), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', '--autoplay-policy=no-user-gesture-required'] }), said = [];
  const opens = async (path = '', { name = '', phone = false, size = phone ? [390, 844] : [800, 450], scale = 1, share = 0.4, mbit = 0, before = null, as = null } = {}) => {
    const context = as?.context() ?? await browser.newContext({ viewport: { width: size[0], height: size[1] }, hasTouch: phone, isMobile: phone, deviceScaleFactor: scale }), page = await context.newPage();
    await context.grantPermissions(['clipboard-read', 'clipboard-write']).catch(() => {});
    await page.addInitScript((s) => {
      window.share_ = s;
      const g = WebGL2RenderingContext.prototype;
      for (const k of ['drawArrays', 'drawElements', 'drawArraysInstanced', 'drawElementsInstanced', 'clear']) {
        const real = g[k];
        g[k] = function (...a) {
          return window.blind ? undefined : real.apply(this, a);
        };
      }
      let site = null;
      Object.defineProperty(window, 'walkSite', { get: () => site, set: (v) => {
        const begins = v.begins.bind(v);
        v.begins = (api) => (Object.defineProperty(window.walk.state, 'share', { get: () => window.share_, set: () => {} }), begins(api));
        site = v;
      } });
    }, share);
    if (before) await page.addInitScript(before);
    page.on('console', (m) => ['error', 'warning'].includes(m.type()) && !/GL Driver Message|GPU stall/.test(m.text()) && said.push(`${name}: ${m.text()}`));
    page.on('pageerror', (e) => said.push(`${name}: ${e.message} ${e.stack?.split('\n')[1] ?? ''}`));
    if (mbit) {
      const cdp = await context.newCDPSession(page);
      await cdp.send('Network.enable');
      await cdp.send('Network.emulateNetworkConditions', { offline: false, latency: mbit < 5 ? 80 : 40, downloadThroughput: mbit * 125000, uploadThroughput: 125000 });
      page.cdp = cdp;
    }
    page.name = name;
    if (path !== 'about:blank') await page.goto(site.at + path);
    return page;
  };
  return { opens, said, at: site.at, browser, ...own, again: () => own.again(), close: async () => (await browser.close(), site.close(), own?.road.close(), await own?.room?.closes(), await own?.kept?.ends()) };
}

export const until = (page, test, arg = null, timeout = 40000) => page.waitForFunction(test, arg, { timeout, polling: 60 }).then(() => true, () => false);

export const facts = (page) => page.evaluate(() => {
  const { walk } = window, v = walk?.voyage, at = v?.on ? v.feet() : walk?.body?.at;
  return { first: !document.getElementById('first').hidden && !document.getElementById('first').classList.contains('gone'), line: document.getElementById('first-line').textContent, go: document.getElementById('go').hidden ? null : document.getElementById('go').textContent, trouble: document.getElementById('trouble').classList.contains('on') ? document.getElementById('trouble-said').textContent : null, key: walk?.key, walking: walk?.state.walking, on: v?.on, raft: v?.touched ? v.raft : 0, whole: v?.morning?.whole, laid: v?.morning?.beach.raft.LogsPlaced, mates: v?.mates().length, captain: v?.crew.captain === v?.me, term: v?.crew.term, others: v?.pose ? [...v.others.values()].map(({ said: m, at }) => [m.on, m.raft, m.term, !!m.her, Math.round((performance.now() / 1000 - at) * 10) / 10]) : null, swimmers: v?.pose && v.on ? v.swimmers().map((f) => v.pose.in(f.at).map((x) => Math.round(x * 10) / 10)) : null, friends: walk?.together.friends.size, mine: v?.mine, at: at?.map((x) => Math.round(x * 10) / 10), her: v?.row ? [v.row[0], v.row[2]].map(Math.round) : null, mastless: v?.morning?.mastless, hint: document.getElementById('hint').classList.contains('on') ? document.getElementById('hint').textContent : '' };
});

export const blind = (page, on = true) => page.evaluate((v) => void (window.blind = v), on);

export async function shot(page, file) {
  await blind(page, false);
  await page.evaluate(() => new Promise((r) => requestAnimationFrame(() => requestAnimationFrame(() => requestAnimationFrame(r)))));
  await page.screenshot({ path: file, timeout: 30000 });
  await blind(page);
}

export const ready = (page) => until(page, () => !document.getElementById('go').hidden && !document.getElementById('go').disabled);

export async function atMenu(page, on = 'menu-first') {
  if (!(await page.evaluate(() => document.getElementById('panel').classList.contains('on')))) await page.click('#menu');
  await page.waitForFunction(() => document.getElementById('panel').classList.contains('on'));
  if (on === 'menu-first') return;
  if (await page.locator(`#${on}`).isHidden()) await page.evaluate((id) => document.getElementById({ party: 'menu-who', settings: 'menu-settings' }[id]).click(), on);
  await page.locator(`#${on}`).waitFor();
}

export const shutsMenu = async (page) => {
  if (await page.evaluate(() => document.getElementById('panel').classList.contains('on'))) await page.click('#menu');
};

export async function moreOf(page) {
  if (await page.locator('#first-more').isHidden()) await page.click('#more');
}

export async function goes(page, name) {
  await ready(page);
  if (name && await page.locator('#name').waitFor({ timeout: 1500 }).then(() => true, () => false)) await page.fill('#name', name);
  await page.click('#go');
  await blind(page);
  return until(page, () => window.walk?.state.walking && document.getElementById('first').classList.contains('gone'), null, 60000);
}
