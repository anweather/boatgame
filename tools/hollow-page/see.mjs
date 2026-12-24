// Takes the hollow's pictures at a person's eyes from the made page: node tools/hollow-page/see.mjs <folder> [--only name,name] [--size 1280x720] [--sheet file.jpg]; the views are views.json's: eye, at, hour (on the clock) and what each shows.
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { served } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined);
const only = taken('only')?.split(','), sheet = taken('sheet'), [wide, high] = (taken('size') ?? '1280x720').split('x').map(Number), folder = args[0];
mkdirSync(folder, { recursive: true });

export async function opened(size, hash = '#still') {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'out')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage({ viewport: { width: size[0], height: size[1] } }), said = [];
  page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
  page.on('pageerror', (e) => said.push(e.message));
  await page.goto(`${site.at}${hash}`);
  await page.waitForFunction(() => window.hollow || document.body.classList.contains('failed'), null, { timeout: 100000 }).catch(() => {});
  return { page, said, close: async () => (await browser.close(), site.close()) };
}

const views = JSON.parse(readFileSync(join(here, 'views.json'), 'utf8')).views.filter((v) => !only || only.some((o) => v.name === o || v.name.startsWith(`${o}-`)));

async function taking(mine) {
  const { page, said, close } = await opened([wide, high]);
  if (!(await page.evaluate(() => !!window.hollow))) {
    console.log(said.join('\n').slice(0, 3000));
    await close();
    process.exit(1);
  }
  for (const v of mine) {
    const seen = await page.evaluate(async (v) => {
      const { hall, state } = window.hollow, to = v.at.map((c, i) => c - v.eye[i]), far = Math.hypot(...to), { frame } = await import('./main.js');
      state.yaw = Math.atan2(to[0], to[2]);
      Object.assign(state, { held: { eye: v.eye, way: to.map((c) => c / far), fov: v.fov ?? 62, lamp: v.lamp }, hour: v.hour ?? 9, scale: 1, share: 1, clock: v.clock ?? 40 });
      for (let i = 0; i < 2; i++) frame(0.0001, true);
      return { ...hall.counted };
    }, v).catch((e) => ({ failed: e.message }));
    await page.screenshot({ path: join(folder, `${v.name}.png`), timeout: 90000 });
    console.log(`${v.name}: ${JSON.stringify(seen)}`);
  }
  if (said.length) console.log(said.join('\n').slice(0, 3000));
  await close();
}

await Promise.all([0, 1].map((k) => views.filter((_, i) => i % 2 === k)).filter((l) => l.length).map(taking));
if (sheet) execFileSync('python3', ['-c', 'import sys\nfrom PIL import Image\nn=3;a=[Image.open(f).convert("RGB") for f in sys.argv[2:]];w=640;a=[i.resize((w,int(i.height*w/i.width))) for i in a];h=a[0].height\nc=Image.new("RGB",(w*n,h*((len(a)+n-1)//n)))\nfor k,i in enumerate(a): c.paste(i,(k%n*w,k//n*h))\nc.save(sys.argv[1],quality=86)', sheet, ...views.map((v) => join(folder, `${v.name}.png`))]);
