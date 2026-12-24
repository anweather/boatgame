// Looks at the made page (make.mjs) through a real browser: serves the folder, opens a place in headless Chromium with a software WebGL2, and takes the place's own views (its study's views.json) in their lights, each beside the kept picture of the same view when there is one. Usage: node tools/walk-page/look.mjs <key> <folder> [--only landing-low,market-dusk] [--size 1280x720] [--out made page's folder] [--plain (ours alone)] [--start (where one begins, as the page itself shows it)].
import { execFileSync } from 'node:child_process';
import { createServer } from 'node:http';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..');
const kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json', '.jpg': 'image/jpeg', '.webp': 'image/webp' };

export function served(folder) {
  return new Promise((done) => {
    const s = createServer((q, r) => {
      const file = join(folder, decodeURIComponent(new URL(q.url, 'http://x').pathname).replace(/\/$/, '/index.html'));
      if (!existsSync(file)) return void r.writeHead(404).end();
      r.writeHead(200, { 'content-type': kinds[extname(file)] ?? 'application/octet-stream' }).end(readFileSync(file));
    }).listen(0, '127.0.0.1', () => done({ at: `http://127.0.0.1:${s.address().port}/`, close: () => s.close() }));
  });
}

export async function opened(folder, key, { size = [1280, 720], phone = false, standin = null, tabs = 1, scale = 1, light = false, great = false, screen = null } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(folder);
  const browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const context = await browser.newContext({ viewport: { width: size[0], height: size[1] }, hasTouch: phone, isMobile: phone, deviceScaleFactor: scale, ...(screen ? { screen } : {}) }), said = [], pages = [];
  if (standin) await context.addInitScript(`window.standin=${JSON.stringify(standin)};\n${readFileSync(join(here, 'standin/room.js'), 'utf8')}`);
  for (let i = 0; i < tabs; i++) {
    const page = await context.newPage();
    pages.push(page);
    if (light) await page.route('**/clouds/**', (r) => r.abort());
    page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
    page.on('pageerror', (e) => said.push(e.message));
    await page.goto(`${site.at}${key ? `#${key}#debug${great ? '#great' : ''}` : ''}`);
    if (key) await page.waitForFunction(() => (window.walk?.state.walking && (window.walk.state.share = 0.2) && window.walk.folk && !window.walk.drawn.town.shapes.some((s) => s.late) && (!window.walk.drawn.town.facts.paint || window.walk.drawn.paint)) || document.getElementById('trouble').classList.contains('on'), null, { timeout: 90000 }).catch((e) => said.push(e.message));
    if (key) await page.evaluate(() => window.walk && (window.walk.state.share = 1));
  }
  return { page: pages[0], pages, said, close: async () => (await browser.close(), site.close()) };
}

async function main() {
  const args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0, taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined);
  const plain = flag('plain'), start = flag('start'), only = taken('only')?.split(','), size = (taken('size') ?? '1280x720').split('x').map(Number), out = resolve(taken('out') ?? join(here, 'out')), [key, folder] = args;
  const place = JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places.find((p) => p.key === key), views = JSON.parse(readFileSync(join(root, place.views), 'utf8')), kept = join(root, dirname(place.views));
  mkdirSync(folder, { recursive: true });
  const { page, said, close } = await opened(out, key, { size, phone: size[0] < 600 });
  if (!start) await page.addStyleTag({ content: '#birds{display:none!important}' });
  if (said.length) console.log(`look: ${said.join('\n').slice(0, 3000)}`);
  console.log(`look: ${await page.textContent('#debug')}`);
  if (start) await page.screenshot({ path: join(folder, 'start.png'), timeout: 60000 });
  await page.addStyleTag({ content: '#bar,#hint,#debug{display:none!important}' });
  const at = { noon: 0, low: 0.5, dusk: 1 }, shots = (views.views ?? []).filter((v) => (v.key ?? key) === key).flatMap((v) => (v.lights ?? [v.light]).map((l) => ({ ...v, light: l, file: v.lights ? `${v.name}-${l}` : v.name })));
  for (const v of shots.filter((s) => (only ? only.includes(s.file) : false))) {
    const facts = await page.evaluate(async ([v, t]) => {
      const w = window.walk, town = w.drawn.town, up = (p) => {
        const h = Math.max(town.heightAt(p[0], p[2]), town.facts.water);
        return [p[0], h + p[1], p[2]];
      };
      const own = v.in ? town.facts.parts[town.facts.names.findIndex((n) => n.name === v.in)] : null, within = ([x, y, z]) => {
        const s = 2 * own[5] * own[7], c = 1 - 2 * own[5] * own[5];
        return [own[1] + x * c + z * s, own[2] + y, own[3] + z * c - x * s];
      }, laid = own ? within : town.facts.aloft ? (p) => p : up;
      const eye = laid(v.eye), to = laid(v.at), way = to.map((c, i) => c - eye[i]), far = Math.hypot(...way);
      w.state.held = { eye, way: way.map((c) => c / far), fov: innerHeight > innerWidth ? Math.max(v.fov, 76) : v.fov };
      w.state.t = w.state.want = t;
      w.state.shared = v.shared ?? null;
      w.state.share = 0.12;
      const turn = () => new Promise((r) => requestAnimationFrame(r));
      for (let i = 0, still = 0; i < 400 && still < 5; i++) {
        await turn();
        still = i > 4 && !w.state.left && !w.drawn.opening ? still + 1 : 0;
      }
      for (let i = 0; i < 3; i++) await turn();
      w.state.share = 1;
      for (let i = 0; i < 2; i++) await turn();
      return { ...w.drawn.counted, left: w.state.left };
    }, [v, v.t ?? at[v.light] ?? (v.light === 'morning' ? 0 : 0.5)]);
    const file = join(folder, `${v.file}.png`), other = ['', 'pictures', '..'].map((f) => join(kept, f, `${v.file}.jpg`)).find((f) => existsSync(f)) ?? '';
    await page.evaluate(() => (window.walk.state.walking = false));
    await page.screenshot({ path: file, timeout: 60000 });
    await page.evaluate(() => (window.walk.state.walking = true));
    if (!plain && existsSync(other)) execFileSync('python3', ['-c', 'import sys\nfrom PIL import Image\na=Image.open(sys.argv[1]).convert("RGB");b=Image.open(sys.argv[2]).convert("RGB");w=a.width;b=b.resize((w,int(b.height*w/b.width)));c=Image.new("RGB",(w,a.height+b.height+6));c.paste(a,(0,0));c.paste(b,(0,a.height+6));c.save(sys.argv[3],quality=88)', file, other, join(folder, `${v.file}-beside.jpg`)]);
    console.log(`look: ${v.file}: ${Math.round(facts.triangles).toLocaleString('en')} triangles, ${facts.draws} draws`);
  }
  await close();
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
