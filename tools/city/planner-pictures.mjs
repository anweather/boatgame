// Pictures of the paper map (C132, C133): `node tools/city/planner-pictures.mjs <out folder> [today|layout|both] [export folder]` serves the repository on a local port, opens tools/city/planner.html in headless Chromium (Playwright) on the export, and saves the whole page and the map alone, of today's plan on the ground as laid today and of the layout.json beside the export on the island before the city, with their checks' counts and the five as text (counts.json); with both, the two maps side by side (side-by-side.png).
import { createServer } from 'node:http';
import { createRequire } from 'node:module';
import { readFile, mkdir, writeFile } from 'node:fs/promises';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { root } from '../lib/machine.mjs';

const types = { '.html': 'text/html', '.json': 'application/json', '.png': 'image/png', '.js': 'text/javascript' };

export function serve(dir) {
  const server = createServer(async (req, res) => {
    const p = path.normalize(decodeURIComponent(new URL(req.url, 'http://x').pathname)).replace(/^([/\\])+/, '');
    const file = path.join(dir, p);
    if (!file.startsWith(dir)) { res.writeHead(403); res.end(); return; }
    try {
      const body = await readFile(file);
      res.writeHead(200, { 'content-type': types[path.extname(file)] ?? 'application/octet-stream' });
      res.end(body);
    } catch {
      res.writeHead(404);
      res.end();
    }
  });
  return new Promise((resolve) => server.listen(0, '127.0.0.1', () => resolve(server)));
}

async function shoot(browser, url, out, stem) {
  const page = await browser.newPage({ viewport: { width: 1500, height: 1050 }, deviceScaleFactor: 2 });
  const errors = [];
  page.on('pageerror', (e) => errors.push(String(e)));
  await page.goto(url);
  await page.waitForFunction(() => window.planner && window.planner.ready, null, { timeout: 60000 });
  await page.waitForTimeout(400);
  await page.screenshot({ path: path.join(out, `${stem}.png`), scale: 'css' });
  await page.locator('#mapwrap').screenshot({ path: path.join(out, `${stem}-map.png`) });
  const said = await page.evaluate(() => ({ from: window.planner.from, ground: document.getElementById('groundFor').value, counts: window.planner.result.counts, five: window.planner.result.five, flags: window.planner.result.flags.map((f) => f.text) }));
  await page.close();
  if (errors.length) throw new Error(errors.join('\n'));
  return said;
}

async function main() {
  const [out, which = 'today', exportFolder = 'world/cities/bone/plan'] = process.argv.slice(2);
  if (!out || out === '--help') {
    console.log('node tools/city/planner-pictures.mjs <out folder> [today|layout|both] [export folder]');
    return;
  }
  const { chromium } = createRequire(import.meta.url)('playwright');
  await mkdir(out, { recursive: true });
  const server = await serve(root);
  const base = `http://127.0.0.1:${server.address().port}/tools/city/planner.html?export=${encodeURIComponent('/' + exportFolder.replace(/\\/g, '/').replace(/\/?$/, '/'))}`;
  const browser = await chromium.launch();
  const said = {};
  try {
    if (which !== 'layout') said.today = await shoot(browser, `${base}&layout=today`, out, 'today');
    if (which !== 'today') said.layout = await shoot(browser, `${base}`, out, 'layout');
    if (which === 'both') {
      const page = await browser.newPage({ viewport: { width: 2000, height: 1000 }, deviceScaleFactor: 1 });
      const img = async (f) => 'data:image/png;base64,' + (await readFile(path.join(out, f))).toString('base64');
      await page.setContent(`<body style="margin:0;display:flex;gap:8px;background:#222;font:600 22px system-ui;color:#eee"><figure style="margin:0;flex:1"><figcaption style="padding:6px">Today's plan, on the ground as laid today</figcaption><img style="width:100%" src="${await img('today-map.png')}"></figure><figure style="margin:0;flex:1"><figcaption style="padding:6px">The proposal, on the island before the city</figcaption><img style="width:100%" src="${await img('layout-map.png')}"></figure></body>`);
      await page.screenshot({ path: path.join(out, 'side-by-side.png'), fullPage: true });
    }
  } finally {
    await browser.close();
    server.close();
  }
  await writeFile(path.join(out, 'counts.json'), JSON.stringify(said, null, 2) + '\n');
  for (const [k, v] of Object.entries(said)) console.log(`${k} (${v.from}, ${v.ground}): ${JSON.stringify(v.counts)}\n  ${v.five.map((f) => `${f.ok ? 'yes' : 'NO'} ${f.key}: ${f.text}`).join('\n  ')}`);
}

if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main().catch((e) => { console.error(e.message); process.exit(1); });
