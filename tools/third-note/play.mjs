// Plays the made page as somebody at a computer would, with a real mouse, then with a finger, then two windows side by side (brief 351): does a held button hum, does the beat slow, does the child laugh, does the sound run, does a friend come in and go. Exits 1 on what does not. Usage: node tools/third-note/play.mjs
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out')), faults = [];
const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', '--autoplay-policy=no-user-gesture-required'] }), size = { width: 240, height: 140 };
const says = (ok, what) => (console.log(`${ok ? 'ok  ' : 'NOT '} ${what}`), ok || faults.push(what));
async function begun(context, hash = '') {
  const page = await context.newPage();
  page.on('pageerror', (e) => says(false, `an error: ${e.stack}`));
  page.on('console', (m) => m.type() === 'error' && !/404/.test(m.text()) && says(false, m.text().slice(0, 600)));
  await page.goto(`${site.at}${hash}`);
  await page.waitForFunction(() => window.deep?.state.frames > 1 && window.deep.state.third, null, { timeout: 90000 });
  return page;
}
const own = (page) => page.evaluate(() => {
  const t = window.deep.state.third, o = t.third.own;
  return { ratio: o.ratio, loud: o.loud, beat: t.third.child.left.beat, gives: t.third.child.left.gives, told: t.third.told, friends: [...t.third.friends.values()].map((f) => f.loud), voices: Boolean(t.voices), clock: t.heard.air?.currentTime ?? 0 };
});

async function mouse() {
  const page = await begun(await browser.newContext({ viewport: size }));
  await page.mouse.move(120, 70);
  await page.mouse.down();
  await page.waitForFunction(() => window.deep.state.third.third.own.loud > 0.8, null, { timeout: 20000 }).then(() => says(true, 'a held button hums'), () => says(false, 'a held button hums'));
  await page.waitForFunction(() => window.deep.state.third.third.child.left.gives > 0.5, null, { timeout: 15000 }).catch(() => {});
  const first = await own(page);
  says(first.beat > 0.3 && first.gives > 0.5, `it beats at the first hum: ${first.beat.toFixed(1)} a second`);
  await page.evaluate(() => {
    const s = window.deep.state;
    window.finds = setInterval(() => {
      const l = s.third.third.child.left;
      if (l.gives > 0.1 && l.beat > 0.2) s.pitch -= 0.004 * Math.sign(s.third.third.own.ratio - 1.5);
    }, 30);
  });
  await page.waitForFunction(() => window.deep.state.third.third.told.includes('child'), null, { timeout: 40000 }).then(() => says(true, 'the child laughs'), () => says(false, 'the child laughs'));
  await page.mouse.up();
  await page.waitForFunction(() => window.deep.state.third.third.own.loud < 0.05, null, { timeout: 10000 }).then(() => says(true, 'an open hand is silent'), () => says(false, 'an open hand is silent'));
  const last = await own(page);
  says(last.voices && last.clock > 1, `the sound runs: ${last.clock.toFixed(1)} s`);
}

async function finger() {
  const context = await browser.newContext({ viewport: { width: 180, height: 320 }, hasTouch: true, isMobile: true }), page = await begun(context), touch = await context.newCDPSession(page), at = [{ x: 130, y: 160 }], from = Date.now() / 1000, sent = (type, touchPoints, after) => touch.send('Input.dispatchTouchEvent', { type, touchPoints, timestamp: from + after });
  await page.evaluate(() => (window.deep.state.stopped = true));
  await sent('touchStart', at, 0);
  await sent('touchEnd', [], 0.08);
  await sent('touchStart', at, 0.25);
  says(await page.evaluate(() => window.deep.state.hand), 'a tap and then a finger that stays is a closed hand');
  await sent('touchEnd', [], 3);
  says(!(await page.evaluate(() => window.deep.state.hand)), 'lifted, it opens');
}

async function friends() {
  const context = await browser.newContext({ viewport: size }), a = await begun(context, '#friend'), b = await begun(context, '#friend');
  await a.evaluate(() => (window.deep.state.hand = true));
  await b.waitForFunction(() => [...window.deep.state.third.third.friends.values()].some((f) => f.loud > 0.5), null, { timeout: 25000 }).then(() => says(true, 'a friend\'s hum comes over'), () => says(false, 'a friend\'s hum comes over'));
  await a.close({ runBeforeUnload: false });
  await b.waitForFunction(() => window.deep.state.third.third.friends.size === 0, null, { timeout: 15000 }).then(() => says(true, 'and goes when they leave'), () => says(false, 'and goes when they leave'));
}

await Promise.all([mouse(), finger(), friends()]);
await browser.close();
site.close();
process.exit(faults.length ? 1 : 0);
