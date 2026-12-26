// Pictures of the erosion page (#1770), drawn in Chromium with no graphics card. Usage: node tools/erosion-page/look.mjs <made page> <folder> <picture ...> [--size 1280x800] [--sharp 1], a picture being name:view[:key=value,...]: years, rock, weather, kept, island set the dials, frame the storm's moment (0 before, 20 its height, 27 six days after), beside, bare (no dials), notrees, phone.
import { createServer } from 'node:http';
import { mkdirSync, readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const Kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json' };

export async function served(folder) {
  const s = createServer((q, a) => {
    try {
      const f = join(folder, q.url.split('?')[0] === '/' ? 'index.html' : q.url.split('?')[0]);
      a.setHeader('content-type', Kinds[extname(f)] ?? 'application/octet-stream');
      a.end(readFileSync(f));
    } catch {
      a.statusCode = 404;
      a.end();
    }
  });
  await new Promise((r) => s.listen(0, '127.0.0.1', r));
  return { at: `http://127.0.0.1:${s.address().port}/`, close: () => s.close() };
}

export async function opened(folder, { size = [1280, 800], sharp = 1, before } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(folder), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const page = await browser.newPage({ viewport: { width: size[0], height: size[1] }, deviceScaleFactor: sharp }), wrong = [];
  page.on('pageerror', (e) => wrong.push(e.message));
  page.on('console', (m) => m.type() === 'error' && wrong.push(m.text()));
  await page.addInitScript(() => { window.requestAnimationFrame = () => 0; });
  if (before) await page.addInitScript(before);
  await page.goto(site.at);
  await page.waitForFunction(() => window.page?.ready || window.page?.wrong, null, { timeout: 60000, polling: 100 }).catch((e) => wrong.push(e.message));
  return { page, wrong, close: async () => { await browser.close(); site.close(); } };
}

export async function taken(page, view, dials = {}) {
  await page.evaluate(async ({ view, dials }) => {
    const $ = (id) => document.getElementById(id), p = window.page;
    let asks = false;
    for (const id of ['island', 'years', 'rock', 'weather', 'kept']) {
      if (dials[id] === undefined || $(id).value === String(dials[id])) continue;
      $(id).value = dials[id];
      $(id).oninput?.();
      p.ready = false;
      $(id).onchange();
      while (!p.ready && !p.wrong) await new Promise((r) => setTimeout(r, 30));
      asks = true;
    }
    $('beside').checked = !!dials.beside;
    $('beside').onchange();
    $('trees').checked = !dials.notrees;
    $('panel').hidden = $('folds').hidden = !!dials.bare;
    Object.assign(p.state, { mixes: 1, frame: Math.min(27, Number(dials.frame ?? 0)), plays: false, time: 3 });
    p.seen(view);
    for (const k of ['far', 'yaw', 'pitch']) if (dials[k]) p.state[k] = Number(dials[k]);
    p.draw();
  }, { view, dials });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), said = (n, d) => (args.includes(n) ? args.splice(args.indexOf(n), 2)[1] : d), size = said('--size', '1280x800').split('x').map(Number), sharp = Number(said('--sharp', 1)), [made, folder, ...all] = args;
  mkdirSync(folder, { recursive: true });
  const { page, wrong, close } = await opened(made, { size, sharp });
  for (const one of all) {
    const [name, view, more = ''] = one.split(':'), dials = Object.fromEntries(more.split(',').filter(Boolean).map((v) => [v.split('=')[0], v.split('=')[1] ?? true]));
    await taken(page, view, dials);
    await page.screenshot({ path: join(folder, `${name}.jpg`), quality: 88, type: 'jpeg' });
  }
  console.log(wrong.length ? wrong.join('\n') : `${all.length} pictures`, await page.evaluate(() => window.page.wrong ?? document.getElementById('said').textContent));
  await close();
}
