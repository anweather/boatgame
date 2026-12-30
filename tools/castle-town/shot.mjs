// Pictures of the castle town's page (#1824) without a screen. Usage: node tools/castle-town/shot.mjs <folder with the page> <folder for pictures> [--size 1280x720] [--only "The market,From above"] [--spots <file.json>: a list of {name, at:[x,y,z], yaw, pitch, fly, hour, fov, step, up}] [--from <page.html>] [--bare (no numbers before the names, no weights.json)]
import { createServer } from 'node:http';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { extname, join, resolve } from 'node:path';
import { createRequire } from 'node:module';

const args = process.argv.slice(2), taken = (name) => { const i = args.indexOf(name); return i < 0 ? undefined : args.splice(i, 2)[1]; };
const [wide, tall] = (taken('--size') ?? '1280x720').split('x').map(Number), only = taken('--only')?.split(','), spots = taken('--spots'), first = taken('--from') ?? 'index.html', bare = args.includes('--bare') && args.splice(args.indexOf('--bare'), 1), [from, to] = args.map((a) => resolve(a));
const Kinds = { '.html': 'text/html', '.js': 'text/javascript', '.json': 'application/json' };
const server = createServer((q, r) => { const f = join(from, decodeURIComponent(new URL(q.url, 'http://x').pathname)); if (!existsSync(f)) { r.writeHead(404).end(); return; } r.writeHead(200, { 'content-type': Kinds[extname(f)] ?? 'application/octet-stream' }).end(readFileSync(f)); });
await new Promise((done) => server.listen(0, '127.0.0.1', done));
const { chromium } = createRequire(import.meta.url)('playwright');
const browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
const tab = await browser.newPage({ viewport: { width: wide, height: tall } });
tab.on('console', (m) => { if (m.type() === 'error') console.error(m.text().slice(0, 1500)); });
tab.on('pageerror', (e) => { console.error(e.message); process.exit(1); });
await tab.goto(`http://127.0.0.1:${server.address().port}/${first}?still`);
await tab.waitForFunction(() => window.page?.ready || window.page?.wrong, null, { timeout: 120000 });
const wrong = await tab.evaluate(() => window.page.wrong);
if (wrong) { console.error(wrong); process.exit(1); }
mkdirSync(to, { recursive: true });
const places = spots ? JSON.parse(readFileSync(spots, 'utf8')) : await tab.evaluate(() => window.page.town.more.places);
const told = [];
for (const [k, p] of places.entries()) {
  if (only && !only.includes(p.name)) continue;
  const r = await tab.evaluate((q) => {
    const w = window.page, s = w.state;
    w.sharp = 1;
    if (q.fly) w.fly(...q.at, q.yaw, q.pitch); else w.stand(q.at[0], q.at[2], q.yaw, q.pitch, q.at[1] || null);
    Object.assign(s, { hour: q.hour ?? 1, fov: q.fov ?? 62, step: q.step ?? 5, leaf: q.leaf ?? (q.up ? 0 : 1), up2: q.up ?? false, time: q.time ?? 20 });
    s.up = s.feet;
    w.draw();
    return { png: document.getElementById('view').toDataURL('image/jpeg', 0.93), weight: w.weight, feet: s.feet };
  }, p);
  const name = `${bare ? '' : `${String(k + 1).padStart(2, '0')}-`}${p.name.toLowerCase().replace(/[^a-z0-9]+/g, '-')}`;
  writeFileSync(join(to, `${name}.jpg`), Buffer.from(r.png.split(',')[1], 'base64'));
  told.push({ name: p.name, ...r.weight, feet: r.feet });
  console.log(`${name}: ${(r.weight.triangles / 1000).toFixed(0)} thousand in shapes, ${(r.weight.trees / 1000).toFixed(0)} in trees, ${(r.weight.folk / 1000).toFixed(0)} in people, ${r.weight.calls} draws${p.fly ? '' : `, feet at ${r.feet.toFixed(1)}`}`);
}
if (!bare) writeFileSync(join(to, 'weights.json'), JSON.stringify(told, null, 1));
await browser.close();
server.close();
