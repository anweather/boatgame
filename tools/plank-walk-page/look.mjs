// Pictures of the plank walk's page in a browser and a check that nothing fails in it. Usage: node tools/plank-walk-page/look.mjs <folder> [<place>/<light>,...] [--size 1280x720] [--clock 20] [--second] [--js "<said to the page before each picture, r is the page>"]. A place is its number, or along:side:up>along:side:up: metres along the walk, the share of its width from the rock (over 1 is out over the sea), metres over its boards.
import { mkdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const { chromium } = createRequire(import.meta.url)('playwright'), here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n, d) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : d), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0;
const [width, height] = taken('size', '1280x720').split('x').map(Number), clock = Number(taken('clock', 20)), js = taken('js', ''), second = flag('second'), [folder, asked = ''] = args;
mkdirSync(folder, { recursive: true });
const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), page = await browser.newPage({ viewport: { width, height } }), wrong = [];
page.on('console', (m) => m.type() === 'error' && wrong.push(m.text()));
page.on('pageerror', (e) => wrong.push(String(e)));
await page.goto(`file://${resolve(here, 'out/plank-walk.html')}`);
await page.waitForFunction(() => window.plank?.state?.drawn > 0 || document.querySelector('#wait')?.textContent.includes('not'), null, { timeout: 50000 }).catch(() => {});
const trouble = await page.evaluate(() => (window.plank?.state?.drawn ? '' : document.querySelector('#wait').textContent));
if (trouble) wrong.push(trouble);
const all = trouble ? [] : asked ? asked.split(',') : Array.from({ length: await page.evaluate(() => window.plank.told.places.length) }, (_, k) => `${k}/noon`);
for (const one of all) {
  const [where, light = 'noon'] = one.split('/');
  const data = await page.evaluate(async ({ where, light, clock, second, js }) => {
    const r = window.plank;
    r.state.held = true;
    await new Promise((done) => requestAnimationFrame(() => requestAnimationFrame(done)));
    const at = (v) => { const [s, side, up] = v.split(':').map(Number), floor = r.told.floors.filter((f) => f[6] && !f[7]).reduce((best, f) => { const n = r.line.Near({ x: (f[0][0] + f[1][0]) / 2, y: 0, z: (f[0][1] + f[1][1]) / 2 }), d = Math.abs(n.x - s) + (f[4] < 24 ? 50 : 0); return d < best[0] ? [d, f] : best; }, [99, null])[1], m = (k) => (floor[k][0] * 0.5 + floor[k + 1][0] * 0.5) * 0 + floor[k][0], p = [m(0) + (floor[3][0] - floor[0][0]) * side, floor[4] + up, floor[0][1] + (floor[3][1] - floor[0][1]) * side]; return p; };
    r.lit(light);
    r.stand(where.includes('>') ? { eye: at(where.split('>')[0]), at: at(where.split('>')[1]) } : r.told.places[Number(where)]);
    if (where.includes('>')) r.state.lifted = at(where.split('>')[0])[1] - r.me.at.y - 1.6;
    r.with(second);
    r.state.clock = clock;
    if (js) new Function('r', js)(r);
    r.draw(performance.now());
    r.draw(performance.now() + 16);
    return document.querySelector('#view').toDataURL('image/png');
  }, { where, light, clock, second, js });
  writeFileSync(join(folder, `${where.replace(/[^\w.-]+/g, '_')}-${light}.png`), Buffer.from(data.split(',')[1], 'base64'));
}
console.log(`${all.length} drawn; ${wrong.length ? [...new Set(wrong)].join('\n').slice(0, 3000) : 'nothing wrong'}`);
await browser.close();
if (wrong.length) process.exitCode = 1;
