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
const ledUp = () => page.evaluate(() => {
  const r = window.river, end = r.told.way.at(-1), from = r.told.way[0];
  r.stand({ eye: [from[0], from[1] + 1.65, from[2]], at: [from[0], from[1] + 1.65, from[2] + 1] });
  document.querySelector('#led').click();
  let seconds = 0;
  while (r.state.led && seconds < 1800) {
    r.step(0.05);
    seconds += 0.05;
  }
  return { minutes: seconds / 60, from: Math.hypot(r.state.at[0] - end[0], r.state.at[2] - end[2]) };
});
const said = [];
for (const which of ['valley', 'other']) {
  if (which === 'other') {
    await page.evaluate((n) => document.querySelectorAll('#places button')[n].click(), places);
    await page.waitForFunction((n) => window.river.told.places.length !== n && window.river.state.drawn > 2, places, { timeout: 90000 });
    await page.screenshot({ path: join(folder, 'other-0.png') });
  }
  const led = await ledUp();
  if (led.from > 3) wrong.push(`led up the ${which} river, one does not come to its head: ${led.from.toFixed(1)} m from it`);
  said.push(`${which}: led up in ${led.minutes.toFixed(1)} minutes`);
}
console.log(`${said.join('; ')}; ${which.length} places; ${await page.evaluate(() => window.river ? document.querySelector('canvas').getContext('webgl2').getError() : 'not begun')}; ${wrong.length ? wrong.join('\n').slice(0, 3000) : 'nothing wrong'}`);
await browser.close();
if (wrong.length) process.exitCode = 1;
