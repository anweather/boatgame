// Turns the curves (an SVG) into a picture by the browser. Usage: node tools/walk-sail/svg.mjs <in.svg> <out.png> [width, 1100]
import { createRequire } from 'node:module';
import { readFileSync } from 'node:fs';

const { chromium } = createRequire(import.meta.url)('playwright'), [from, to, wide = 1100] = process.argv.slice(2), browser = await chromium.launch(), page = await browser.newPage({ viewport: { width: Number(wide), height: 600 }, deviceScaleFactor: 1.5 });
await page.setContent(`<style>body{margin:0}svg{width:100%;display:block}</style>${readFileSync(from, 'utf8')}`);
await page.locator('svg').screenshot({ path: to });
await browser.close();
