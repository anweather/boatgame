// Opens the walking page with the crossing in it in one browser or two, with a line between them as good or bad as one likes (the stand-in room of tools/walk-page/standin), and gives what the scripts need to play it: hands that steer for the smoke or the cay, a stride to a place, a picture; and, where a slow machine must give the same answer as a quick one, a clock both pages share that goes on by one frame once each has drawn the last (`stepped`). Used by cross.mjs, pair.mjs, phone.mjs and cost.mjs; run alone it only serves.
import { createRequire } from 'node:module';
import { createReadStream, existsSync, readFileSync, statSync } from 'node:fs';
import { createServer } from 'node:http';
import { dirname, extname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.jpg': 'image/jpeg' }, Room = join(here, '../walk-page/standin/room.js');

export function served(folder = join(here, 'out'), port = 0, line = null) {
  const site = createServer((q, r) => {
    const path = decodeURIComponent(new URL(q.url, 'http://x').pathname).replace(/\/$/, '/index.html'), file = path === '/standin.js' ? Room : join(folder, path);
    if (path !== '/standin.js' && (!file.startsWith(folder) || !existsSync(file) || !statSync(file).isFile())) return void r.writeHead(404).end();
    r.writeHead(200, { 'content-type': kinds[extname(file)] ?? 'application/octet-stream', 'cache-control': 'no-store', 'content-security-policy': "script-src 'self' 'unsafe-inline' 'wasm-unsafe-eval'; worker-src 'self' blob:" });
    if (line && path === '/index.html') return void r.end(String(readFileSync(file)).replace('<script type="module"', `<script>window.standin=${JSON.stringify(line)}</script><script src="standin.js"></script>\n<script type="module"`));
    createReadStream(file).pipe(r);
  });
  return new Promise((r) => site.listen(port, '127.0.0.1', () => r({ at: `http://127.0.0.1:${site.address().port}/`, close: () => site.close() })));
}

const Frame = 16;

export const Bad = { rate: 30, lost: 0.1, least: 0.15, late: 0.03 };

export async function browsed(line = null, { stepped = false } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(undefined, 0, line), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), contexts = new Map(), said = [];
  const opens = async ({ place = 'the-cay', phone = false, size = phone ? [390, 844] : [960, 540], scale = 1, share = 0.5, name = '', morning = false, unseen = false } = {}) => {
    const kind = `${phone}${size}${scale}`, context = contexts.get('one') ?? (await browser.newContext({ viewport: { width: size[0], height: size[1] }, hasTouch: phone, isMobile: phone, deviceScaleFactor: scale }));
    if (stepped && !contexts.has('one')) await context.clock.install();
    contexts.set('one', context);
    const page = await context.newPage();
    await page.addInitScript((unseen) => {
      window.blind = unseen;
      const g = WebGL2RenderingContext.prototype;
      for (const k of ['drawArrays', 'drawElements', 'drawArraysInstanced', 'drawElementsInstanced', 'clear']) {
        const real = g[k];
        g[k] = function (...a) {
          return window.blind ? undefined : real.apply(this, a);
        };
      }
    }, unseen);
    page.kind = kind;
    page.on('console', (m) => m.type() === 'error' && said.push(`${name}: ${m.text()}`));
    page.on('pageerror', (e) => said.push(`${name}: ${e.message} ${e.stack?.split('\n')[1] ?? ''}`));
    await page.goto(`${site.at}#${place}${morning ? '' : ',crossing'}debug`);
    await page.waitForFunction(() => window.walk?.state.walking || document.getElementById('trouble').classList.contains('on'), null, { timeout: 180000, polling: 100 });
    await page.addStyleTag({ content: '#debug{display:none!important}' });
    await page.evaluate((s) => {
      Object.defineProperty(window.walk.state, 'share', { get: () => s, set: () => {} });
      Object.assign(window.walk.state, { wakes: null, rises: null, low: 1.6 });
    }, share);
    return page;
  };
  return { opens, said, at: site.at, browser, stepped: () => steps(contexts.get('one')), close: async () => (await browser.close(), site.close()) };
}

const answered = () => new Promise((done) => {
  const { port1, port2 } = new MessageChannel(), looks = () => (window.walk.voyage?.askedOnce && window.walk.voyage.waits ? port2.postMessage(0) : (port1.close(), done()));
  port1.onmessage = looks;
  port2.postMessage(0);
});

async function steps(context) {
  const pages = () => context.pages().filter((p) => !p.isClosed());
  for (let ahead = 500; ; ahead *= 2) {
    const now = Math.max(...await Promise.all(pages().map((p) => p.evaluate(() => Date.now()))));
    if (await context.clock.pauseAt(now + ahead).then(() => true, (e) => {
      if (ahead > 60000 || !/to the past/.test(e.message)) throw e;
    })) break;
  }
  return async (seconds, page = null, test = null) => {
    for (let ms = 0; ms < seconds * 1000; ms += Frame) {
      await context.clock.runFor(Frame);
      await Promise.all(pages().map((p) => p.evaluate(answered)));
      if (test && (await page.evaluate(test))) return true;
    }
    return !test;
  };
}

export const helm = (to) => {
  const { voyage: v } = window.walk;
  if (!v?.row) return;
  if (!v.mine.oar && !v.mine.sheet) return void ['KeyD', 'KeyA', 'KeyW', 'KeyS'].forEach((k) => v.keys.delete(k));
  const d = v.row, { crossing, keys } = v, home = crossing.home.dockHead, [sx, sz] = crossing.home.seaWay, cay = crossing.told.slice(10, 12), far = Math.hypot(home[0] - d[0], home[1] - d[2]), mark = to === 'cay' ? cay : far > 60 ? [home[0] + sx * 14, home[1] + sz * 14] : [home[0] + sx * 3.4, home[1] + sz * 3.4], q = d.subarray(3, 7), fx = 2 * (q[0] * q[2] + q[1] * q[3]), fz = 1 - 2 * (q[0] * q[0] + q[1] * q[1]);
  const going = Math.hypot(d[7], d[9]) > 0.6 ? Math.atan2(d[7], d[9]) : Math.atan2(fx, fz), want = Math.atan2(mark[0] - d[0], mark[1] - d[2]), off = (Math.atan2(Math.sin(want - going), Math.cos(want - going)) * 180) / Math.PI, wants = Math.max(-30, Math.min(30, off * 0.9 - d[28] * 45)), { oar, sheet } = v.mine;
  for (const [k, on] of [['KeyD', oar && wants - d[16] > 3], ['KeyA', oar && wants - d[16] < -3], ['KeyW', sheet && d[29] - d[17] > 4], ['KeyS', sheet && d[29] - d[17] < -4]]) on ? keys.add(k) : keys.delete(k);
};

export const steers = (page, to = 'home') => page.evaluate(([f, to]) => {
  const by = new Function(`return (${f})`)();
  clearInterval(window.steering);
  window.steering = setInterval(() => by(to), 50);
}, [helm.toString(), to]);

export const blind = (page, on = true) => page.evaluate((v) => void (window.blind = v), on);

export const lets = (page) => page.evaluate(() => (clearInterval(window.steering), window.walk.voyage.keys.clear()));

export const aboard = (page, local = [0.3, 0.02, -1.3], takes = true) => page.evaluate(([local, takes]) => {
  const { voyage: v } = window.walk;
  if (v.on !== 'raft') v.boards(v.pose.out(local), local);
  Object.assign(v, { local, climb: null });
  if (takes && !v.works) v.uses();
}, [local, takes]);

export const facts = (page) => page.evaluate(() => {
  const { voyage: v, key, state, drawn, together } = window.walk, d = v?.row;
  if (!d) return { key, sails: false, reached: together.reached, friends: together.friends.size };
  return { key, on: v.on, at: [d[0], d[1], d[2]].map((x) => Math.round(x * 10) / 10), speed: Math.round(Math.hypot(d[7], d[9]) * 10) / 10, oar: Math.round(d[16]), sheet: Math.round(d[17]), share: Math.round(d[31] * 100) / 100, tied: v.tied, raft: v.raft, captain: v.crew.captain === v.me ? 'me' : v.crew.captain ? 'other' : 'none', mine: v.mine, friends: together.friends.size, mates: v.touched ? v.mates().length : 0, heard: v.heardWords, wrong: Math.round((v.wrong ?? 0) * 1000), spent: Math.round(v.spent * 10) / 10, late: v.late, other: Object.keys(v.places).length, triangles: Math.round(drawn.counted.triangles), draws: drawn.counted.draws, yaw: Math.round(state.yaw * 100) / 100 };
});

export const until = (page, test, arg = null, timeout = 60000) => page.waitForFunction(test, arg, { timeout, polling: 100 }).then(() => true, () => false);

export const shot = (page, file) => page.screenshot({ path: file, timeout: 60000 });
