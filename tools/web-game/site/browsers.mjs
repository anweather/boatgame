// Unseen browsers for trying the site: each somebody of their own (a browser each, as each player has a device: one that loads a place holds up no other's picture; nothing shared but the server), a computer or a phone of 390 by 844, with a line as slow or lossy as one likes, and what the tries ask of them. Used by try.mjs, times.mjs and pictures.mjs. A page opened `as` another is the same browser later: it has that one's memory. `again()` ends the server and begins it anew. With WEB_GAME_AT=<port> they play what listens there on this machine (the images just built: web-game/pipeline/played.mjs), over the same bad line, and not the files and the server of this folder.
import { createRequire } from 'node:module';
import { existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { served } from './serve.mjs';

const here = dirname(fileURLToPath(import.meta.url)), { chromium } = createRequire(import.meta.url)('playwright'), Slow = Number(process.env.WEB_GAME_SLOW ?? 1);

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
  const built = server && Number(process.env.WEB_GAME_AT), own = built ? await builtAt(built, server) : server ? await roomed(server) : null, site = own?.site ?? await served(folder, 0, line, own?.port, own?.road.port), ours = [], launched = async () => ours[ours.push(await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', '--autoplay-policy=no-user-gesture-required'] })) - 1], pages = () => ours.flatMap((o) => o.contexts()).flatMap((c) => c.pages()), said = [];
  const opens = async (path = '', { name = '', phone = false, size = phone ? [390, 844] : [800, 450], scale = 1, share = 0.4, mbit = 0, before = null, as = null } = {}) => {
    const context = as?.context() ?? await (await launched()).newContext({ viewport: { width: size[0], height: size[1] }, hasTouch: phone, isMobile: phone, deviceScaleFactor: scale }), page = await context.newPage();
    context.setDefaultTimeout(Patience);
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
    await page.addInitScript(() => addEventListener('DOMContentLoaded', () => {
      let was = performance.now();
      const runs = () => {
        const now = performance.now();
        window.ran_ += Math.min(0.2, (now - was) / 1000);
        if (window.walk?.state.walking) window.gaps_.push(now - was);
        was = now;
        requestAnimationFrame(runs);
      };
      Object.assign(window, { told_: [], ran_: 0, gaps_: [] });
      runs();
      for (const id of ['hint', 'news']) {
        const e = document.getElementById(id), reads = () => e.textContent.trim() && window.told_.at(-1) !== e.textContent && window.told_.push(e.textContent);
        if (e) new MutationObserver(reads).observe(e, { childList: true, characterData: true, subtree: true });
      }
    }));
    if (before) await page.addInitScript(before);
    page.on('console', (m) => ['error', 'warning'].includes(m.type()) && !/GL Driver Message|GPU stall/.test(m.text()) && said.push(`${name}: ${m.text()}`));
    page.on('pageerror', (e) => said.push(`${name}: ${e.message} ${e.stack?.split('\n')[1] ?? ''}`));
    if (mbit) {
      const cdp = await context.newCDPSession(page);
      await cdp.send('Network.enable');
      await cdp.send('Network.emulateNetworkConditions', { offline: false, latency: mbit < 5 ? 80 : 40, downloadThroughput: mbit * 125000, uploadThroughput: 125000 });
      page.cdp = cdp;
    }
    if (Slow > 1) await (await context.newCDPSession(page)).send('Emulation.setCPUThrottlingRate', { rate: Slow });
    page.name = name;
    if (path !== 'about:blank') await page.goto(site.at + path);
    return page;
  };
  return { opens, said, at: site.at, launched, pages, ...own, roomNow: () => own.room, again: () => own.again(), close: async () => (await pace(pages()), await Promise.all(ours.map((o) => o.close())), site.close(), own?.road.close(), await own?.room?.closes(), await own?.kept?.ends()) };
}

async function pace(pages) {
  const all = await Promise.all(pages.map((p) => p.evaluate(() => (window.gaps_ ?? []).sort((a, b) => a - b)).catch(() => []))), of = all.filter((g) => g.length);
  if (of.length) console.log(`a picture came every ${Math.round(Math.max(...of.map((g) => g[g.length >> 1])))} ms on the slowest page, ${Math.round(Math.max(...of.map((g) => g[Math.floor(g.length * 0.99)])))} ms the slowest one in a hundred, ${Math.round(Math.max(...of.map((g) => g.at(-1))))} ms the longest`);
}

export const Patience = Number(process.env.PATIENCE ?? 180000);
export const until = (page, test, arg = null, timeout = Patience) => page.waitForFunction(test, arg, { timeout, polling: 60 }).then(() => true, () => false);

export async function once(looks, fine, patience = Patience) {
  for (const end = Date.now() + patience; ; await new Promise((r) => setTimeout(r, 100))) {
    const is = await looks();
    if (fine(is) || Date.now() > end) return is;
  }
}

export const passes = async (page, seconds) => until(page, (end) => window.ran_ >= end, await page.evaluate((s) => window.ran_ + s, seconds), Patience + seconds * 5000);

export const forgets = (page) => page.evaluate(() => void (window.told_.length = 0));

export const isTold = (page, words, patience = Patience) => until(page, (w) => window.told_.some((t) => new RegExp(w).test(t)), words, patience);

export const keeps = (page) => page.evaluate(() => {
  const line = window.partyLine, real = line?.keeps;
  if (!real || real.looked) return;
  line.keeps = Object.assign((part) => {
    const is = real.call(line, part);
    if (is) window.kept_ = part;
    return is;
  }, { looked: true });
});

export const isKept = async (page, test) => (await keeps(page), !!(await once(() => page.evaluate(() => window.kept_?.own ?? null), (own) => own && test(own))));

export const facts = (page) => page.evaluate(() => {
  const { walk } = window, v = walk?.voyage, at = v?.on ? v.feet() : walk?.body?.at;
  return { first: !document.getElementById('first').hidden && !document.getElementById('first').classList.contains('gone'), line: document.getElementById('first-line').textContent, go: document.getElementById('go').hidden ? null : document.getElementById('go').textContent, trouble: document.getElementById('trouble').classList.contains('on') ? document.getElementById('trouble-said').textContent : null, key: walk?.key, walking: walk?.state.walking, on: v?.on, raft: v?.touched ? v.raft : 0, whole: v?.morning?.whole, laid: v?.morning?.beach.raft.LogsPlaced, mates: v?.mates().length, captain: v?.crew.captain === v?.me, term: v?.crew.term, others: v?.pose ? [...v.others.values()].map(({ said: m, at }) => [m.on, m.raft, m.term, !!m.her, Math.round((performance.now() / 1000 - at) * 10) / 10]) : null, swimmers: v?.pose && v.on ? v.swimmers().map((f) => v.pose.in(f.at).map((x) => Math.round(x * 10) / 10)) : null, friends: walk?.together.friends.size, mine: v?.mine, at: at?.map((x) => Math.round(x * 10) / 10), her: v?.row ? [v.row[0], v.row[2]].map(Math.round) : null, mastless: v?.morning?.mastless, hint: document.getElementById('hint').classList.contains('on') ? document.getElementById('hint').textContent : '' };
});

export const blind = (page, on = true) => page.evaluate((v) => void (window.blind = v), on);

export async function shot(page, file) {
  await blind(page, false);
  await page.evaluate(() => new Promise((r) => requestAnimationFrame(() => requestAnimationFrame(() => requestAnimationFrame(r)))));
  await blind(page);
  await page.screenshot({ path: file, timeout: Patience });
}

export const tapsWhere = (page, finds) => page.evaluate((of) => {
  const at = new Function(`return (${of})`)()();
  if (!at) return false;
  for (const type of ['pointerdown', 'pointerup']) document.getElementById('view').dispatchEvent(new PointerEvent(type, { bubbles: true, cancelable: true, pointerId: 91, pointerType: 'touch', isPrimary: true, button: 0, buttons: type === 'pointerdown' ? 1 : 0, clientX: at[0], clientY: at[1] }));
  return true;
}, String(finds));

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

export async function begins(page) {
  const is = await until(page, () => window.walk?.state.walking && document.getElementById('first').classList.contains('gone'), null);
  await keeps(page);
  if (!is) console.log(`${page.name} is not in after ${Patience / 1000} s: ${await page.evaluate(() => JSON.stringify({ first: document.getElementById('first').className, line: document.getElementById('first-line').textContent, go: document.getElementById('go').textContent, trouble: document.getElementById('trouble-said')?.textContent, walking: window.walk?.state.walking, key: window.walk?.key, line_: window.partyLine?.state, pictures: window.gaps_.length, ran: window.ran_, seen: document.visibilityState }))}`);
  return is;
}

export async function goes(page, name) {
  await ready(page);
  if (name && await page.locator('#name').waitFor({ timeout: 5000 }).then(() => true, () => false)) await page.fill('#name', name);
  await page.click('#go');
  await blind(page);
  return begins(page);
}
