// Pictures of the river's page in a browser, one a place, and a check that nothing fails in it. Usage: node tools/river-page/look.mjs <folder> [<place>,<place> ... (all when none)] [--size 1280x720].
import { mkdirSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const { chromium } = createRequire(import.meta.url)('playwright'), here = dirname(fileURLToPath(import.meta.url));
const [folder, asked = ''] = process.argv.slice(2), size = (process.argv[process.argv.indexOf('--size') + 1] ?? '').match(/^(\d+)x(\d+)$/), [width, height] = size ? [Number(size[1]), Number(size[2])] : [1280, 720];
mkdirSync(folder, { recursive: true });
const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), page = await browser.newPage({ viewport: { width, height } }), wrong = [];
page.on('console', (m) => m.type() === 'error' && wrong.push(m.text()));
page.on('pageerror', (e) => wrong.push(String(e)));
await page.goto(`file://${resolve(here, 'out/river-to-follow.html')}`);
await page.waitForFunction(() => window.river?.state?.drawn > 1 || document.querySelector('#wait')?.textContent.includes('not'), null, { timeout: 90000 });
const places = await page.evaluate(() => window.river?.told.places.length ?? 0), which = /^[\d,]+$/.test(asked) ? asked.split(',').map(Number) : Array.from({ length: places }, (_, k) => k);
for (const k of which) {
  await page.evaluate((n) => { window.river.stand(window.river.told.places[n]); window.river.state.drawn = 0; }, k);
  await page.waitForFunction(() => window.river.state.drawn > 2, null, { timeout: 60000 });
  await page.screenshot({ path: join(folder, `place-${k}.png`) });
}
const led = await page.evaluate(() => {
  const r = window.river, end = r.told.way.at(-1);
  r.stand(r.told.places[0]);
  document.querySelector('#led').click();
  let seconds = 0;
  while (r.state.led && seconds < 1800) {
    r.step(0.05);
    seconds += 0.05;
  }
  return { minutes: seconds / 60, from: Math.hypot(r.state.at[0] - end[0], r.state.at[2] - end[2]) };
});
if (led.from > 3) wrong.push(`led, one does not come to the spring: ${led.from.toFixed(1)} m from it`);
console.log(`led from the mouth to the spring in ${led.minutes.toFixed(1)} minutes; ${which.length} places; ${await page.evaluate(() => window.river ? document.querySelector('canvas').getContext('webgl2').getError() : 'not begun')}; ${wrong.length ? wrong.join('\n').slice(0, 3000) : 'nothing wrong'}`);
await browser.close();
if (wrong.length) process.exitCode = 1;
