// Every round sign the game can show, each alone in a square with a number, as one sheet: with its word or without (for a stranger who is to guess), and in an order of its own. Usage: node tools/web-game/site/signsheet.mjs <picture.png> [--bare (no words)] [--key (the names as numbers)] [--from <another checkout's tools folder>]
import { copyFileSync, existsSync, mkdtempSync, readFileSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { Says } from '../../walk-page/page/says.js';

const args = process.argv.slice(2), tools = args.includes('--from') ? resolve(args[args.indexOf('--from') + 1]) : fileURLToPath(new URL('../..', import.meta.url)), bare = args.includes('--bare'), folder = mkdtempSync(join(tmpdir(), 'signsheet-'));
writeFileSync(join(folder, 'package.json'), '{"type":"module"}');
for (const f of ['walk-sail/page/ring.js', 'walk-sail/page/signs.js', 'walk-page/page/says.js', 'walk-page/page/screen.js', 'web-game/site/page/beside.js']) if (existsSync(join(tools, f))) copyFileSync(join(tools, f), join(folder, f.split('/').at(-1)));
for (const [f, name] of [['ring.js', 'Marks'], ['beside.js', 'Icons']]) writeFileSync(join(folder, f), readFileSync(join(folder, f), 'utf8').replace(`\nconst ${name} = {`, `\nexport const ${name} = {`));
globalThis.innerWidth = 390;
const { Marks } = await import(pathToFileURL(join(folder, 'ring.js')).href), { Icons } = await import(pathToFileURL(join(folder, 'beside.js')).href), css = ['walk-page/page/page.css', 'walk-sail/page/morning.css', 'web-game/site/page/site.css'].map((f) => readFileSync(join(tools, f), 'utf8')).join('\n');
const all = Object.entries({ ...Marks, meets: Icons.meets, gives: Icons.gives }).filter(([k]) => k !== 'points'), order = bare ? all.map((o, i) => [(i * 17 + 5) % 97, o]).sort((a, b) => a[0] - b[0]).map(([, o]) => o) : all;
const cell = ([k, picture], i) => `<div class="cell"><b class="n">${args.includes('--key') || bare ? i + 1 : ''}</b><div id="rings"><b id="ring" class="on"><svg viewBox="${k === 'helm' ? '-30 -30 60 60' : '-14 -14 28 28'}">${picture}</svg>${bare ? '' : `<span>${Says.signs[k] ?? ''}</span>`}</b></div></div>`;
const html = `<!DOCTYPE html><meta charset="utf-8"><style>${css}
html, body { position: static !important; height: auto !important; overflow: visible !important; background: #5d7b86; } main { display: grid; grid-template-columns: repeat(7, 150px); gap: 8px; padding: 10px; }
.cell { position: relative; height: 112px; border-radius: 8px; background: #46626d; } .n { position: absolute; left: 8px; top: 3px; font: 600 17px system-ui; } .cell #rings { position: absolute !important; inset: 0; overflow: visible; } .cell #ring { left: 75px !important; top: 40px !important; }
*, *::before { animation-play-state: paused !important; animation-delay: -0.75s !important; }
</style><main>${order.map(cell).join('')}</main>`;
const { chromium } = createRequire(import.meta.url)('playwright'), browser = await chromium.launch(), page = await browser.newPage({ viewport: { width: 1130, height: 400 }, deviceScaleFactor: 1.5 });
await page.setContent(html);
await page.screenshot({ path: args[0], fullPage: true });
await browser.close();
if (bare) console.log(order.map(([k], i) => `${i + 1} ${k}: ${Says.signs[k] ?? ''}`).join('\n'));
