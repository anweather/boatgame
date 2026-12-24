// The plan of the way in from above with the walks of those who went through it for the first time laid on it, a dot a minute. Usage: node tools/hollow-way-page/plan.mjs <out.jpg> <name>=<walk.json> ...
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), [to, ...walks] = process.argv.slice(2), { HollowWayIn$, PassageRock$ } = await import(pathToFileURL(join(here, 'build/rules.js'))), net = PassageRock$.make(HollowWayIn$.Make()).net;
const at = (x, z) => `${(x * 5.4 + 40).toFixed(1)},${(930 - z * 5.4).toFixed(1)}`, tints = ['#ffb24a', '#5fd0ff', '#ff6f91', '#9be36b'], parts = [];
for (const h of net.halls) if (h.at.x < 320) parts.push(`<ellipse cx="${at(h.at.x, 0).split(',')[0]}" cy="${at(0, h.at.z).split(',')[1]}" rx="${h.acrossX * 5.4}" ry="${h.acrossZ * 5.4}" fill="#3a352e"/>`);
for (const p of net.passages) if (!['the mouth', 'the slit'].includes(p.name)) parts.push(`<polyline points="${p.points.filter((q) => q.at.x < 320).map((q) => at(q.at.x, q.at.z)).join(' ')}" fill="none" stroke="${p.right ? '#5d5345' : '#38332c'}" stroke-width="${Math.max(6, p.points[p.points.length >> 1].wide * 5.4)}" stroke-linecap="round" stroke-linejoin="round"/>`);
for (const [name, x, z] of [['the sea', -4, 12], ['the dive', 28, -9], ['the grey hall', 40, 19], ['the canyon', 70, 38], ['the squeeze, the crawl', 104, 74], ['the pit', 133, 46], ['the black hall', 168, 101], ['the fork', 206, 72], ['the low arch', 226, 62], ['the chimney', 246, 47], ['the breathing crack', 262, 41], ['the ledge', 300, 62], ['the wide way', 206, 122], ['the still pool', 238, 168], ['the long way, its ring', 262, 143], ['the high way', 176, 140], ['the old one', 172, 173]]) parts.push(`<text x="${at(x, z).split(',')[0]}" y="${at(x, z).split(',')[1]}" fill="#b7a88f">${name}</text>`);
walks.forEach((w, i) => {
  const [name, file] = w.split('='), all = JSON.parse(readFileSync(file, 'utf8')).filter((s) => !s.inTown), off = (i - walks.length / 2) * 0.35;
  parts.push(`<polyline points="${all.map((s) => at(s.at[0] + off, s.at[2] + off)).join(' ')}" fill="none" stroke="${tints[i]}" stroke-width="2" opacity="0.9"/>`);
  for (let m = 1, k = 0; k < all.length; k++) if (all[k].clock >= m * 60) {
    const [x, y] = at(all[k].at[0] + off, all[k].at[2] + off).split(',');
    parts.push(`<circle cx="${x}" cy="${y}" r="4" fill="${tints[i]}"/><text x="${Number(x) + 6}" y="${Number(y) - 5}" fill="${tints[i]}" font-size="13">${m}</text>`);
    m = Math.floor(all[k].clock / 60) + 1;
  }
  parts.push(`<rect x="60" y="${40 + i * 26}" width="26" height="4" fill="${tints[i]}"/><text x="96" y="${48 + i * 26}" fill="${tints[i]}">${name}</text>`);
});
const { chromium } = createRequire(import.meta.url)('playwright'), browser = await chromium.launch(), page = await browser.newPage({ viewport: { width: 1820, height: 1010 } });
await page.setContent(`<body style="margin:0;background:#15120f"><svg width="1820" height="1010" font-family="Georgia" font-size="17">${parts.join('')}</svg>`);
await page.screenshot({ path: to, type: 'jpeg', quality: 88 });
await browser.close();
