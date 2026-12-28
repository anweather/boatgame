// Pictures of the test ground from a person's eyes, taken by playing it: each view is a place to begin, then what is held and pressed for how long. Usage: node tools/cave-page/see.mjs <folder> [names, commas] [--size 1280x720] [--two (at twice the dots)]
import { createServer } from 'node:http';
import { readFileSync, mkdirSync } from 'node:fs';
import { createRequire } from 'node:module';
import { extname, join, dirname } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), { chromium } = createRequire(import.meta.url)('playwright');
export const Views = {
  begin: { at: [0.6, 0, 3.6], look: [-0.1, 0, -1], go: [[0, 0, -1], 1.2] },
  lowering: { at: [-7.4, 0, 0.4], look: [-1, -0.05, -0.1], go: [[-1, 0, -0.05], 1.4] },
  belly: { at: [-12.4, 0, -0.35], look: [-1, 0.02, 0.1], go: [[-1, 0, 0.1], 5] },
  water: { at: [-15.4, -0.34, 6.1], look: [1, -0.02, 0.12], go: [[1, 0, 0.12], 3] },
  crack: { at: [8.6, 0, 1.35], look: [1, 0, -0.35], go: [[1, 0, -0.3], 2.4] },
  shaft: { at: [18.2, 0, -1.7], look: [0, 0.25, -1], then: [{ left: true, right: true, look: [0, 0.75, -0.66], s: 3 }] },
  wall: { at: [-1.4, 0, -3.4], look: [0, 0.1, -1], go: [[0, 0, -1], 1.2], then: [{ left: true, right: true, look: [0.05, 0.62, -0.78], s: 1.7 }, { left: true, right: true, look: [0.1, 0.42, -0.9], s: 0.7 }] },
  down: { at: [-1.4, 0, -3.4], look: [0, 0.1, -1], go: [[0, 0, -1], 1.2], then: [{ left: true, right: true, look: [0, 0.6, -0.8], s: 3 }, { left: true, look: [0.45, -0.85, -0.2], s: 0.8 }] },
  pit: { at: [5.3, 0, -1.6], look: [-0.62, -0.78, 0], go: [[-1, 0, 0], 0.8] },
  rope: { at: [5.3, 0, -1.6], look: [-0.5, -0.86, 0], go: [[-1, 0, 0], 0.6], then: [{ left: true, right: true, look: [-0.5, -0.86, 0], s: 2 }, { left: true, right: true, look: [-0.1, -1, 0], s: 3 }, { left: true, right: true, look: [0.25, 0.75, 0.1], s: 1.5 }] },
  shelf: { at: [-4.6, 0, -2.4], look: [-0.8, 0.5, -0.35], go: [[-1, 0, -0.4], 0.8], then: [{ look: [-0.75, 0.62, -0.2], s: 2.5 }] },
  hand: { at: [-5.4, 0, -3.1], look: [-0.6, 0.8, -0.05], then: [{ look: [-0.5, 0.8, 0], s: 2.5 }, { left: true, right: false, look: [-0.4, 0.85, 0], s: 1 }] },
  letdown: { at: [1.6, 0, -3], look: [0, 0.6, -0.8], then: [{ look: [0, 0.6, -0.8], s: 5 }] },
  friend: { at: [2.4, 3.9, -6.9], look: [-0.9, -0.08, 0.35], then: [{ look: [-0.9, -0.06, 0.35], s: 1 }] },
  balcony: { at: [-0.5, 3.9, -6], look: [0.2, -0.35, 1], then: [{ look: [0.2, -0.35, 1], s: 0.5 }] },
  feet: { at: [0.6, 0, 1.6], look: [0.1, -0.86, -0.5], go: [[0, 0, -1], 1] },
};

export async function opened(size = [1280, 720], scale = 1) {
  const kinds = { '.html': 'text/html', '.js': 'text/javascript', '.css': 'text/css', '.json': 'application/json' };
  const server = createServer((q, r) => {
    try {
      const f = q.url.split(/[?#]/)[0].slice(1) || 'index.html', body = readFileSync(join(here, 'page', f));
      r.writeHead(200, { 'content-type': kinds[extname(f)] ?? 'text/plain' }).end(body);
    } catch {
      r.writeHead(404).end();
    }
  });
  await new Promise((done) => server.listen(0, '127.0.0.1', done));
  const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), page = await browser.newPage({ viewport: { width: size[0], height: size[1] }, deviceScaleFactor: scale }), said = [];
  page.on('console', (m) => m.type() === 'error' && said.push(m.text()));
  page.on('pageerror', (e) => said.push(e.message));
  await page.goto(`http://127.0.0.1:${server.address().port}/`);
  await page.waitForFunction(() => window.cave || document.getElementById('go').textContent.startsWith('That'), null, { timeout: 60000 });
  await page.evaluate(() => document.getElementById('door').classList.add('away'));
  return { page, said, close: async () => (await browser.close(), server.close()) };
}

export const plays = (page, v) => page.evaluate((view) => {
  const c = window.cave, unit = (a) => a.map((x) => x / Math.hypot(...a)), run = (s, input) => {
    for (let i = 0; i < s * 60; i++) {
      Object.assign(c.input, { left: false, right: false, wish: [0, 0, 0], runs: false }, input);
      c.step(1 / 60);
      if (i > s * 60 - 14) c.draw();
    }
  };
  c.begins(view.at);
  c.input.look = unit(view.look);
  c.hands = [null, null];
  run(0.4, {});
  if (view.go) run(view.go[1], { wish: unit(view.go[0]) });
  for (const t of view.then ?? []) run(t.s, { left: !!t.left, right: !!t.right, look: unit(t.look), wish: t.wish ?? [0, 0, 0] });
  c.draw();
  const b = c.me.body;
  return `at ${[b.at.x, b.at.y, b.at.z].map((n) => n.toFixed(2))} tall ${b.tall.toFixed(2)} turned ${b.turned.toFixed(2)} close ${c.me.felt.close.toFixed(2)}${c.me.hands.climbs ? ' climbs' : ''}, ${Math.round(c.drawing.drawn / 1000)} thousand triangles`;
}, v);

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  const [folder, names] = process.argv.slice(2).filter((a) => !a.startsWith('--')), at = process.argv.indexOf('--size'), size = at > 0 ? process.argv[at + 1].split('x').map(Number) : [1280, 720];
  mkdirSync(folder, { recursive: true });
  const { page, said, close } = await opened(size, process.argv.includes('--two') ? 2 : 1);
  for (const name of names && !names.includes('x') ? names.split(',') : Object.keys(Views)) {
    console.log(name, await plays(page, Views[name]).catch((e) => e.message.slice(0, 300)));
    await page.screenshot({ path: join(folder, `${name}.png`) });
  }
  if (said.length) console.log([...new Set(said)].slice(0, 5).join('\n'));
  await close();
}
