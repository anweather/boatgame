// Pictures of the made page from its own places, and what it said while it ran: node tools/stem-page/see.mjs <folder> [--only hole.day,brim.rain] [--size 960x540] [--phone]. Drawn by Chromium with no graphics card, so it says nothing of how fast the page is.
import { createServer } from 'node:http';
import { mkdirSync, readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), args = process.argv.slice(2), value = (name, otherwise) => (args.includes(`--${name}`) ? args[args.indexOf(`--${name}`) + 1] : otherwise);
const { chromium } = createRequire(import.meta.url)('playwright');
const Views = ['sea.day', 'brim.day', 'foot.day', 'half.day', 'wood.day', 'hole.day', 'brim.evening', 'sea.evening', 'brim.rain'], lights = { day: 'hour=10', evening: 'hour=18.1', rain: 'hour=11&rain' };
const kinds = { '.js': 'text/javascript', '.css': 'text/css', '.html': 'text/html', '.json': 'application/json' };
export const served = () => new Promise((done) => {
  const s = createServer((q, a) => {
    const file = join(out, q.url.split(/[?#]/)[0].replace(/\/$/, '/index.html'));
    try { const body = readFileSync(file); a.writeHead(200, { 'content-type': kinds[extname(file)] ?? 'application/octet-stream' }); a.end(body); } catch { a.writeHead(404); a.end(); }
  }).listen(0, '127.0.0.1', () => done(s));
});

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const to = resolve(args[0]), [width, height] = value('size', '960x540').split('x').map(Number), only = value('only', '').split(',').filter(Boolean), server = await served();
  mkdirSync(to, { recursive: true });
  const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  for (const view of Views.filter((v) => !only.length || only.includes(v))) {
    const [at, light] = view.split('.'), page = await browser.newPage({ viewport: { width, height }, ...(args.includes('--phone') ? { isMobile: true, hasTouch: true, deviceScaleFactor: 1 } : {}) });
    page.on('console', (m) => ['error', 'warning'].includes(m.type()) && console.log(`${view}: ${m.text().slice(0, 400)}`));
    page.on('pageerror', (e) => console.log(`${view}: ${String(e).slice(0, 600)}`));
    await page.goto(`http://127.0.0.1:${server.address().port}/#see&still&at=${at}&${lights[light]}${args.includes('--phone') ? '&phone' : ''}`);
    await page.waitForFunction(() => document.documentElement.dataset.whole && window.stem.spent.draws > 0, null, { timeout: 100000 });
    await page.waitForTimeout(700);
    await page.evaluate(() => { document.getElementById('bar').style.display = document.getElementById('hands').style.display = 'none'; });
    await page.screenshot({ path: join(to, `${view}.png`), timeout: 100000 });
    console.log(`${view}: ${JSON.stringify(await page.evaluate(() => ({ thousands: Math.round(window.stem.spent.tris / 1000), draws: window.stem.spent.draws })))}`);
    await page.close();
  }
  await browser.close();
  server.close();
}
