// The page of finding the way played by words, for whoever cannot hold a mouse: a player says what the hands do and gets a picture from the eye, and no number a player at the page would not have; the end tells how it went. Usage: node tools/way-page/play.mjs serve <port> <folder> <world> <passage>; then: node tools/way-page/play.mjs do <port> "look 40 5; turn left 1.5; run 10; board; turn right 1; cut; friend; point; sit; walk ahead 1; shot; over"
import { mkdirSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:http';
import { createRequire } from 'node:module';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), [what, port, ...rest] = process.argv.slice(2);
const Ways = { ahead: 'KeyW', back: 'KeyS', left: 'KeyA', right: 'KeyD' };

async function serve(folder, seed, number) {
  const { chromium } = createRequire(import.meta.url)('playwright'), to = resolve(folder), browser = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), page = await browser.newPage({ viewport: { width: 1100, height: 620 } });
  mkdirSync(to, { recursive: true });
  await page.goto(pathToFileURL(join(here, 'out/finding-the-way.html')).href);
  await page.evaluate(([seed, number]) => { window.sharp = 1; way.still(); document.body.classList.add('bare'); const slip = { id: 'slip', name: '', seed, number, moored: true }; way.opens(slip); }, [seed, number]);
  let shots = 0, log = [];
  const does = async (line) => {
    const [verb, a, b] = line.trim().split(/\s+/), n = Number(b ?? a);
    log.push(line.trim());
    if (verb === 'look') await page.evaluate(([y, p]) => { way.me.yaw = y; if (p !== null) way.me.pitch = (p * Math.PI) / 180; }, [Number(a), b === undefined ? null : Number(b)]);
    else if (verb === 'turn' || verb === 'walk') await page.evaluate(([key, s]) => { way.keys.add(key); way.runs(s); way.keys.delete(key); }, [verb === 'turn' ? (a === 'left' ? 'ArrowLeft' : 'ArrowRight') : Ways[a], n]);
    else if (verb === 'run') await page.evaluate((s) => way.runs(s), Math.min(n, 60));
    else if (verb === 'shot') { const f = join(to, `${String(++shots).padStart(3, '0')}.png`); await page.evaluate(() => way.draws()); await page.screenshot({ path: f }); return f; }
    else if (['board', 'cut', 'friend', 'point', 'sit', 'over', 'go'].includes(verb)) await page.evaluate((v) => way.does[v](), verb);
    else return `no such thing: ${verb}`;
    return null;
  };
  const says = async () => page.evaluate(() => { const n = way.now, h = way.held; return n.ended ? `OVER: ${document.getElementById('how').textContent}; ${(n.signs.landAway / 1000).toFixed(1)} km from its shore after ${Math.round(n.seconds / 60)} minutes, ${(n.run / 1000).toFixed(1)} km sailed; it lay ${(n.length / 1000).toFixed(1)} km off` : `${n.moored ? 'at the slip; ' : ''}you look ${Math.round(way.me.yaw)} degrees off the bow${h.board ? '; the board is in your hand' : ''}${h.sits ? '; sitting' : ''}`; });
  createServer((q, r) => { let body = ''; q.on('data', (d) => { body += d; }).on('end', async () => { const out = []; try { for (const line of body.split(';').filter((l) => l.trim())) { const t = await does(line); if (t) out.push(t); } out.push(await says()); } catch (e) { out.push(e.message); } const all = out.join('\n'); writeFileSync(join(to, 'log.txt'), log.join('\n')); if (all.includes('OVER')) { await page.evaluate(() => document.body.classList.remove('bare')); await page.screenshot({ path: join(to, 'over.png') }); } r.end(all); }); }).listen(Number(port), '127.0.0.1', () => console.log(`playing on ${port}`));
}

if (what === 'serve') await serve(rest[0], Number(rest[1]), Number(rest[2]));
else console.log(await (await fetch(`http://127.0.0.1:${port}/`, { method: 'POST', body: rest.join(' ') })).text());
