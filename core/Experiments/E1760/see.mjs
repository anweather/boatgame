// Takes the page's pictures (#1760): `node core/Experiments/E1760/see.mjs <made page> <folder> [--views 1,2,...] [--lights 0,1,2] [--tides 1,0] [--kind broken|stacked] [--eye x,y,z:yaw,pitch:fov] [--size 1600x900] [--time]`, each named <view>-<light>-<tide>.png, and says what it drew.
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { createRequire } from 'node:module';
import { extname, join } from 'node:path';

const args = process.argv.slice(2), given = (n, or) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : or), [page_, folder] = args;
const kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css' };
const site = await new Promise((done) => {
  const s = createServer((q, r) => {
    const f = join(page_, new URL(q.url, 'http://x').pathname.replace(/\/$/, '/index.html'));
    if (!existsSync(f)) return void r.writeHead(404).end();
    r.writeHead(200, { 'content-type': kinds[extname(f)] ?? 'application/octet-stream' }).end(readFileSync(f));
  }).listen(0, '127.0.0.1', () => done(s));
});
const [wide, high] = given('size', '1600x900').split('x').map(Number), { chromium } = createRequire(import.meta.url)('playwright');
const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage({ viewport: { width: wide, height: high } });
page.on('console', (m) => ['error', 'warning'].includes(m.type()) && !m.text().includes('GPU stall') && console.log(m.text().slice(0, 1500)));
page.on('pageerror', (e) => {
  console.log(e.message.slice(0, 3000));
  process.exit(1);
});
mkdirSync(folder, { recursive: true });
await page.addInitScript(() => (window.requestAnimationFrame = () => 0));
await page.goto(`http://127.0.0.1:${site.address().port}/`);
await page.waitForFunction(() => window.shown?.ready, null, { timeout: 60000, polling: 200 }).catch((e) => console.log(e.message));
await page.addStyleTag({ content: '#keys{display:none}' });
const eye = given('eye', '');
for (const view of eye ? ['eye'] : given('views', '1,2,3,4,5,6,7').split(','))
  for (const light of given('lights', '0').split(',').map(Number))
    for (const tide of given('tides', '1').split(',').map(Number)) {
      const got = await page.evaluate(([view, light, tide, kind, eye, time]) => {
        const s = window.shown, c = document.getElementById('picture'), g = c.getContext('webgl2');
        Object.assign(s.state, { held: true, light, tide, wantsTide: tide, kind });
        if (eye) {
          const [at, way, fov] = eye.split(':').map((v) => v.split(',').map(Number));
          s.go(3);
          Object.assign(s.state, { on: 'fly', eye: at, yaw: (way[0] * Math.PI) / 180, pitch: (way[1] * Math.PI) / 180, fov: fov?.[0] ?? 60 });
        } else s.go(+view - 1);
        s.draw();
        const picture = c.toDataURL('image/png');
        const took = [];
        for (let k = 0; time && k < 3; k++) {
          const from = performance.now();
          s.draw();
          g.readPixels(0, 0, 1, 1, g.RGBA, g.UNSIGNED_BYTE, new Uint8Array(4));
          took.push(Math.round(performance.now() - from));
        }
        return { said: { ...s.cost, took: took.sort((a, b) => a - b)[1], eye: s.state.eye.map((v) => +v.toFixed(1)), way: +((s.state.yaw * 180) / Math.PI).toFixed(0) }, picture };
      }, [view, light, tide, given('kind', 'broken'), eye, args.includes('--time')]);
      const name = `${view}-${light}-${tide}${given('kind', 'broken') === 'broken' ? '' : '-stacked'}`;
      writeFileSync(join(folder, `${name}.png`), Buffer.from(got.picture.split(',')[1], 'base64'));
      console.log(name, JSON.stringify(got.said));
    }
await browser.close();
site.close();
