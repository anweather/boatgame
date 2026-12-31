// Pictures of the great fall's page in a browser and a check that nothing fails in it. Usage: node tools/great-fall-page/look.mjs <folder> [<place>/<light>,... (every place by morning when none; a place is its number, or x:z:up>x:z:up in the fall's own metres, up from the pool)] [--size 1280x720] [--clock 20] [--lit (the old fire lit first by the game's rule)] [--led (walks the whole way too, by the page's own body, and says where it stops)].
import { mkdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const { chromium } = createRequire(import.meta.url)('playwright'), here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, d) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : d), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0;
const [width, height] = taken('size', '1280x720').split('x').map(Number), clock = Number(taken('clock', 20)), leads = flag('led'), lights = flag('lit'), [folder, asked = ''] = args;
mkdirSync(folder, { recursive: true });
const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), page = await browser.newPage({ viewport: { width, height } }), wrong = [];
page.on('console', (m) => m.type() === 'error' && wrong.push(m.text()));
page.on('pageerror', (e) => wrong.push(String(e)));
await page.goto(`file://${resolve(here, 'out/great-fall.html')}`);
await page.waitForFunction(() => window.river?.state?.drawn > 0 || document.querySelector('#wait')?.textContent.includes('not'), null, { timeout: 60000 }).catch(() => {});
const trouble = await page.evaluate(() => (window.river ? '' : document.querySelector('#wait').textContent));
if (trouble) wrong.push(trouble);
if (lights && !trouble) console.log(`lit: ${await page.evaluate(() => { let t = 0; while (!window.river.fire.burning && t < 60) { window.river.fire.step(0.25, true); t += 0.25; } window.river.burn(40); return `after ${t} s`; })}`);
const places = trouble ? 0 : await page.evaluate(() => window.river.told.places.length), all = asked ? asked.split(',') : Array.from({ length: places }, (_, k) => `${k}/day`);
for (const one of trouble ? [] : all) {
  const [where, light = 'day'] = one.split('/');
  const data = await page.evaluate(async ({ where, light, clock }) => {
    const r = window.river, f = r.told.fall, at = (v) => { const [x, z, up] = v.split(':').map(Number); return [f.at[0] - f.way[1] * x + f.way[0] * z, f.at[1] + up, f.at[2] + f.way[0] * x + f.way[1] * z]; };
    r.stand(where.includes('>') ? { eye: at(where.split('>')[0]), at: at(where.split('>')[1]) } : r.told.places[Number(where)]);
    [...document.querySelectorAll('#lights button')].find((b) => b.dataset.light === light).click();
    [r.state.clock, r.state.drawn] = [clock, 0];
    await new Promise((done) => { const waits = () => (r.state.drawn > 1 ? done() : requestAnimationFrame(waits)); waits(); });
    return new Promise((done) => requestAnimationFrame(() => { r.draw(performance.now()); done(document.querySelector('#view').toDataURL('image/png')); }));
  }, { where, light, clock });
  writeFileSync(join(folder, `${where.replace(/[^\w.-]+/g, '_')}-${light}.png`), Buffer.from(data.split(',')[1], 'base64'));
}
if (leads && !trouble) {
  const led = await page.evaluate(() => {
    const r = window.river, from = r.told.way[0], end = r.told.way.at(-1);
    r.stand({ eye: [from[0], from[1] + 1.65, from[2]], at: [from[0], from[1] + 1.65, from[2] + 1] });
    r.state.on = 0;
    r.led();
    let seconds = 0;
    while (r.state.led && seconds < 900) { r.step(0.05); seconds += 0.05; }
    return { seconds, off: Math.hypot(r.state.at[0] - end[0], r.state.at[2] - end[2]) };
  });
  console.log(`led for ${led.seconds.toFixed(0)} s, ${led.off.toFixed(1)} m from the way's end`);
  if (led.off > 3) wrong.push('the way is not walked to its end');
}
console.log(`${all.length} drawn; ${wrong.length ? [...new Set(wrong)].join('\n').slice(0, 3000) : 'nothing wrong'}`);
await browser.close();
if (wrong.length) process.exitCode = 1;
