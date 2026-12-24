// Pictures of the people of the reef without Unity: serves the page's folder, opens it in headless Chromium and lets a small script place people and take pictures. Used by sheets.mjs and the tests; `opened(size)` gives { shot(script, args, file), run, said, close }.
import { createServer } from 'node:http';
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, extname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

export const here = dirname(fileURLToPath(import.meta.url));
const Kinds = { '.html': 'text/html', '.js': 'text/javascript', '.json': 'application/json', '.css': 'text/css', '.mp3': 'audio/mpeg' };

export function served(folder) {
  return new Promise((ready) => {
    const s = createServer((q, r) => {
      const name = decodeURIComponent(new URL(q.url, 'http://x').pathname), f = name === '/gl.js' ? join(here, '../walk-page/page/gl.js') : join(folder, name === '/' ? 'index.html' : name.replace(/\.\./g, ''));
      if (name === '/bare.html') return r.setHeader('content-type', 'text/html'), r.end('<!doctype html><style>body{margin:0;background:#123}canvas{display:block}</style><canvas id="c"></canvas>');
      if (!existsSync(f)) return (r.statusCode = 404), r.end();
      r.setHeader('content-type', Kinds[extname(f)] ?? 'application/octet-stream');
      r.end(readFileSync(f));
    }).listen(0, '127.0.0.1', () => ready({ at: `http://127.0.0.1:${s.address().port}/`, close: () => s.close() }));
  });
}

export async function opened([wide, high] = [900, 700], path = 'bare.html', { scale = 1, phone = false } = {}) {
  const { chromium } = createRequire(import.meta.url)('playwright'), site = await served(join(here, 'page')), browser = await chromium.launch({ args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), said = [];
  const page = await (await browser.newContext({ viewport: { width: wide, height: high }, deviceScaleFactor: scale, hasTouch: phone, isMobile: phone })).newPage();
  page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
  page.on('pageerror', (e) => said.push(e.message));
  await page.goto(site.at + path);
  if (path === 'bare.html') await page.evaluate(async ([w, h]) => {
    const { Stage } = await import('./stage.js'), { Person } = await import('./reef.js'), c = document.getElementById('c');
    [c.width, c.height] = [w, h];
    window.stage = await Stage.made(c);
    await stage.folk.joined('people/', 'ideas');
    window.Person = Person;
    window.taken = (w2, h2) => {
      if (w2 && (c.width !== w2 || c.height !== h2)) [c.width, c.height] = [w2, h2];
      stage.draw(window.people);
      return c.toDataURL('image/png').split(',')[1];
    };
  }, [wide, high]).catch((e) => said.push(e.message));
  return {
    page, said,
    run: (f, a) => page.evaluate(f, a),
    shot: async (f, a, file) => {
      const png = await page.evaluate(f, a);
      writeFileSync(file, Buffer.from(png, 'base64'));
      return file;
    },
    close: async () => (await browser.close(), site.close()),
  };
}
