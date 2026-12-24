// A computer or a phone for somebody who cannot hold one: keeps the first ten minutes open and does what a file of deeds says, time standing still between them, so that one can think; the seconds in between are passed step by step and only the last is drawn. Usage: node tools/walk-sail/strangers.mjs <folder> [--phone] [--was (as the game is without the mends)] [--last (only the last stretch, the mast just gone)] [--sails (from 300 m off, under sail, before the squall)] [--from <folder> (a page made before, in place of out/)] (then write a deed into <folder>/do.json; see.png and done.json answer; an empty file named stop ends it). What was done when, and where they stood still, is kept in <folder>/watched.json for whoever set the trial.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join } from 'node:path';
import { served } from './see.mjs';

const args = process.argv.slice(2), phone = args.includes('--phone'), folder = args[0], until = Date.now() + 110 * 60e3, last = args.includes('--last'), sails = args.includes('--sails'), size = phone ? [390, 844] : [1280, 720], Most = 30000, Each = 50;
mkdirSync(folder, { recursive: true });
const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(args.includes('--from') ? args[args.indexOf('--from') + 1] : undefined), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, hasTouch: phone, isMobile: phone }), page = await context.newPage(), said = [];
page.on('pageerror', (e) => said.push(`${e.message} ${e.stack?.split('\n')[1] ?? ''}`));
await page.addInitScript((locks) => {
  const g = WebGL2RenderingContext.prototype;
  for (const k of ['drawArrays', 'drawElements', 'drawArraysInstanced', 'drawElementsInstanced', 'clear']) {
    const really = g[k];
    g[k] = function (...a) {
      return window.blind ? undefined : really.apply(this, a);
    };
  }
  let next = null, now = 1000;
  const real = window.requestAnimationFrame.bind(window);
  window.requestAnimationFrame = (f) => (f.name === 'frame' ? ((next = f), 1) : real(f));
  if (locks) {
    let locked = null;
    Object.defineProperty(Document.prototype, 'pointerLockElement', { get: () => locked });
    Element.prototype.requestPointerLock = function () {
      locked = this;
      return Promise.resolve();
    };
    Document.prototype.exitPointerLock = () => (locked = null);
  }
  window.passes = async (ms) => {
    const answers = async () => {
      for (let i = 0; window.walk.voyage?.waits && window.walk.voyage.askedOnce && i < 4000; i++) await new Promise((r) => setTimeout(r, 0));
    };
    for (let gone = 0; gone < ms; gone += 50) {
      await answers();
      window.blind = gone + 50 < ms;
      const f = next;
      next = null;
      f?.((now += 50));
    }
    await answers();
  };
}, !phone);
await page.goto(`${site.at}#the-cay,watched${args.includes('--was') ? ',was' : ''}`);
await page.waitForFunction(() => window.walk?.state.walking || document.getElementById('trouble').classList.contains('on'), null, { timeout: 60000, polling: 100 });
await page.waitForTimeout(2500);
await page.evaluate((s) => Object.defineProperty(window.walk.state, 'share', { get: () => s, set: () => {} }), phone ? 0.8 : 0.7);
if (last || sails) {
  await page.evaluate(async (off) => {
    const { voyage: v } = window.walk, { morning: m, crossing: { home: { dockHead: [hx, hz] }, told } } = v, l = Math.hypot(told[10] - hx, told[11] - hz), k = off / l;
    m.stood_();
    m.up = true;
    Object.assign(window.walk.state, { wakes: null, rises: null, low: 1.6 });
    await window.passes(200);
    v.boards(v.pose.out([0.3, 0.02, -1.3]), [0.3, 0.02, -1.3]);
    v.climb = null;
    await window.passes(200);
    v.uses();
    v.worker.postMessage({ puts: [hx + (told[10] - hx) * k, hz + (told[11] - hz) * k, told[12]] });
    for (let i = 0; i < 400 && !v.places['home-village']?.far; i++) await new Promise((r) => setTimeout(r, 50));
    m.gone = 420;
    if (off > 250) return void (await window.passes(500));
    for (let i = 0; i < 160 && !m.mastless; i++) await window.passes(500);
    await window.passes(4000);
  }, sails ? 310 : 194);
}
const cdp = await context.newCDPSession(page), held = new Map(), fingers = new Map(), send = (type, ids) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: ids.map((id) => ({ id: Number(id), x: fingers.get(id)[0], y: fingers.get(id)[1] })) });
let n = 0, at = [size[0] / 2, size[1] / 2], locked = false;

async function seen(trouble = '') {
  await page.evaluate((e) => window.passes(e), Each * 2);
  await page.screenshot({ path: join(folder, 'see.png'), timeout: 60000 });
  await page.screenshot({ path: join(folder, `see-${String(n).padStart(3, '0')}.jpg`), type: 'jpeg', quality: 55, timeout: 60000 });
  writeFileSync(join(folder, 'watched.json'), JSON.stringify({ deeds: n, errors: said, ...(await page.evaluate(() => window.walk.voyage.morning.watched.said())), ended: await page.evaluate(() => !!window.walk.voyage.morning.done) }));
  writeFileSync(join(folder, 'done.json'), JSON.stringify({ n, trouble }));
}

async function computer({ keys = [], look, mouse, click, button = 'left', ms = 300 }) {
  if (click && !locked) {
    await page.mouse.click(...click);
    locked = await page.evaluate(() => !!document.pointerLockElement);
  } else {
    if (look) await page.evaluate(([x, y]) => {
      for (let i = 0; i < 8; i++) window.dispatchEvent(new PointerEvent('pointermove', { pointerId: 1, pointerType: 'mouse', movementX: x / 8, movementY: y / 8, clientX: innerWidth / 2, clientY: innerHeight / 2 }));
    }, look);
    if (mouse === 'press' || click) await page.mouse.down({ button });
    if (mouse === 'let go') await page.mouse.up({ button });
  }
  for (const k of keys) await page.keyboard.down(k);
  await page.evaluate((m) => window.passes(m), Math.min(Most, Math.max(100, ms)));
  for (const k of keys) await page.keyboard.up(k);
  if (click && locked) await page.mouse.up({ button }).catch(() => {});
}

async function phoned({ down = {}, move = {}, up = [], tap, ms = 300 }) {
  if (tap) {
    fingers.set('9', tap);
    await send('touchStart', [...fingers.keys()]);
    await page.evaluate(() => window.passes(50));
    fingers.delete('9');
    await send('touchEnd', [...fingers.keys()]);
  }
  for (const [id, p] of Object.entries(down)) {
    fingers.set(id, p);
    await send('touchStart', [...fingers.keys()]);
  }
  const from = new Map([...fingers].map(([k, v]) => [k, [...v]]));
  for (let i = 1; i <= 5 && Object.keys(move).length; i++) {
    for (const [id, p] of Object.entries(move)) if (from.has(id)) fingers.set(id, [0, 1].map((k) => from.get(id)[k] + ((p[k] - from.get(id)[k]) * i) / 5));
    await send('touchMove', [...fingers.keys()]);
    await page.evaluate(() => window.passes(50));
  }
  await page.evaluate((m) => window.passes(m), Math.min(Most, Math.max(100, ms)));
  for (const id of up) {
    fingers.delete(String(id));
    await send('touchEnd', [...fingers.keys()]);
  }
}

await seen();
while (Date.now() < until && !existsSync(join(folder, 'stop'))) {
  const file = join(folder, 'do.json');
  if (!existsSync(file)) {
    await new Promise((r) => setTimeout(r, 60));
    continue;
  }
  let trouble = '';
  try {
    await new Promise((r) => setTimeout(r, 30));
    const deed = JSON.parse(readFileSync(file, 'utf8'));
    rmSync(file);
    if (deed.js) writeFileSync(join(folder, 'js.json'), JSON.stringify((await page.evaluate(deed.js)) ?? null));
    await (phone ? phoned : computer)(deed);
  } catch (e) {
    trouble = e.message.slice(0, 300);
    if (existsSync(file)) rmSync(file);
  }
  n++;
  await seen(trouble);
}
await browser.close();
site.close();
