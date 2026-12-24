// A computer or a phone for somebody who cannot hold one: keeps the first ten minutes open and does what a file of deeds says, time standing still between them, so that one can think; the seconds in between are passed step by step and only the last is drawn. Usage: node tools/walk-sail/strangers.mjs <folder> [--phone] [--was (as the game is without the mends)] (then write a deed into <folder>/do.json; see.png and done.json answer; an empty file named stop ends it). What was done when, and where they stood still, is kept in <folder>/watched.json for whoever set the trial.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join } from 'node:path';
import { served } from './see.mjs';

const args = process.argv.slice(2), phone = args.includes('--phone'), folder = args[0], until = Date.now() + 110 * 60e3, size = phone ? [390, 844] : [1280, 720], Most = 30000, Each = 50;
mkdirSync(folder, { recursive: true });
const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, hasTouch: phone, isMobile: phone }), page = await context.newPage(), said = [];
page.on('pageerror', (e) => said.push(`${e.message} ${e.stack?.split('\n')[1] ?? ''}`));
await page.addInitScript((locks) => {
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
    const { state } = window.sailing, answers = async () => {
      for (let i = 0; state.waits && state.asked && i < 4000; i++) await new Promise((r) => setTimeout(r, 0));
    };
    for (let gone = 0; gone < ms; gone += 50) {
      await answers();
      state.blind = gone + 50 < ms;
      const f = next;
      next = null;
      f?.((now += 50));
    }
    await answers();
  };
}, !phone);
await page.goto(`${site.at}#watched${args.includes('--was') ? ',was' : ''}`);
await page.waitForFunction(() => !document.getElementById('go').disabled || document.getElementById('trouble').classList.contains('on'), null, { timeout: 60000, polling: 100 });
await page.waitForTimeout(2500);
await page.evaluate((s) => Object.assign(window.sailing.state, { share: s, fixed: true }), phone ? 0.8 : 0.7);
const cdp = await context.newCDPSession(page), held = new Map(), fingers = new Map(), send = (type, ids) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: ids.map((id) => ({ id: Number(id), x: fingers.get(id)[0], y: fingers.get(id)[1] })) });
let n = 0, at = [size[0] / 2, size[1] / 2], locked = false;

async function seen(trouble = '') {
  await page.evaluate((e) => window.passes(e), Each * 2);
  await page.screenshot({ path: join(folder, 'see.png'), timeout: 60000 });
  await page.screenshot({ path: join(folder, `see-${String(n).padStart(3, '0')}.jpg`), type: 'jpeg', quality: 55, timeout: 60000 });
  writeFileSync(join(folder, 'watched.json'), JSON.stringify({ deeds: n, errors: said, ...(await page.evaluate(() => window.sailing.morning.watched.said())), ended: await page.evaluate(() => !!window.sailing.morning.done) }));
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
  if (tap) return void (await page.touchscreen.tap(...tap), await page.evaluate((m) => window.passes(m), Math.max(100, ms)));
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
