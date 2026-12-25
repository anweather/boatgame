// Takes the page's pictures (#1759): `node core/Experiments/E1759/see.mjs <made page> <folder> [--views name=x,z:x,z,up:fov;...] [--places 0,1] [--lights 0,1,2] [--modes 1,2] [--lift] [--cost] [--size 1600x900]`, each named <place>-<light>-<mode>.png, and says what each costs.
import { existsSync, mkdirSync, readFileSync } from 'node:fs';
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
page.on('console', (m) => ['error', 'warning'].includes(m.type()) && console.log(m.text().slice(0, 1500)));
page.on('pageerror', (e) => {
  console.log(e.message.slice(0, 3000));
  process.exit(1);
});
mkdirSync(folder, { recursive: true });
await page.addInitScript(() => (window.requestAnimationFrame = () => 0));
await page.goto(`http://127.0.0.1:${site.address().port}/`);
await page.waitForFunction(() => window.shown?.ready, null, { timeout: 60000, polling: 200 }).catch((e) => console.log(e.message));
await page.addStyleTag({ content: '#keys{display:none}' });
const views = given('views', '')?.split(';').filter(Boolean).map((v) => {
  const [name, rest] = v.split('='), [eye, at, fov] = rest.split(':');
  return { name, eye: eye.split(',').map(Number), at: at.split(',').map(Number), fov: +(fov ?? 62) };
});
for (const place of views?.length ? views : given('places', '0,1,2,3,4').split(',').map(Number))
  for (const light of given('lights', '0').split(',').map(Number))
    for (const mode of given('modes', '1,2').split(',').map(Number)) {
      const said = await page.evaluate(([place, light, mode, lift, cost]) => {
        const s = window.shown;
        s.state.held = true;
        if (typeof place === 'number') s.go(place, light);
        else {
          s.go(0, light);
          s.state.eye = [place.eye[0], 0, place.eye[1]];
          const from = s.standsOn(...place.eye) + 1.65, x = place.at[0] - place.eye[0], z = place.at[1] - place.eye[1], y = s.standsOn(place.at[0], place.at[1]) + place.at[2] - from;
          Object.assign(s.state, { yaw: Math.atan2(x, z), pitch: Math.atan2(y, Math.hypot(x, z)), fov: place.fov });
        }
        s.state.mode = mode;
        s.state.lift = lift;
        s.draw();
        const t = document.getElementById('picture').toDataURL('image/png');
        return { cost: { ...s.cost, ...(cost ? { buried: s.buried(), alone: s.alone() } : {}) }, t };
      }, [place, light, mode, args.includes('--lift') ? 1 : 0, args.includes('--cost')]);
      const name = `${typeof place === 'number' ? place : place.name}-${light}-${mode}${args.includes('--lift') ? '-lift' : ''}`;
      (await import('node:fs')).writeFileSync(join(folder, `${name}.png`), Buffer.from(said.t.split(',')[1], 'base64'));
      console.log(name, JSON.stringify(said.cost));
    }
await browser.close();
site.close();
