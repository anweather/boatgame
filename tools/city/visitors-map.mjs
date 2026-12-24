// Draws the map of a city's clumsy visitors (brief 436) from what core/Islands' `visitors` wrote: from above and from the front, where they came, where nobody came, where they fell and where they were held. Usage: node tools/city/visitors-map.mjs <city.json> <picture.jpg> <notes.json> [scale]
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';

const { chromium } = createRequire(import.meta.url)('playwright');
const [from, to, notes, scale] = process.argv.slice(2);
const city = JSON.parse(readFileSync(from, 'utf8')), said = JSON.parse(readFileSync(notes, 'utf8'));

function draw({ city, said, scale }) {
  const wide = 2400, pad = 60, ink = '#22303a';
  const at = city.spots.concat(city.off);
  const span = (k) => {
    const v = at.map((p) => p[k]).sort((a, b) => a - b);
    return [v[Math.floor(v.length * 0.0005)] - 4, v[Math.floor(v.length * 0.9995)] + 4];
  };
  const [x0, x1] = span(0), [y0, y1] = span(1), [z0, z1] = span(2), k = scale || (wide - 2 * pad) / (x1 - x0);
  const top = 250, high = (z1 - z0) * k, front = top + high + 90, tall = (y1 - y0) * k;
  const rows = said.marks.length, c = document.createElement('canvas');
  c.width = wide;
  c.height = front + tall + 90 + rows * 44;
  document.body.append(c);
  const g = c.getContext('2d');
  const text = (s, x, y, size, colour = ink, bold = '') => {
    g.font = `${bold} ${size}px "Liberation Sans", Arial, sans-serif`;
    g.fillStyle = colour;
    g.fillText(s, x, y);
  };
  g.fillStyle = '#f7f5ef';
  g.fillRect(0, 0, c.width, c.height);
  text(said.title, pad, 78, 50, ink, 'bold');
  text(said.under, pad, 124, 29);
  const keys = [['#3b8ea5', 'they came here'], ['#f08a24', 'nobody ever came'], ['#b9c4c4', 'off the ways, after a fall or a leap'], ['#d1495b', 'they went over an edge here'], ['#6a0dad', 'held fast, or no way on']];
  let kx = pad;
  for (const [colour, what] of keys) {
    g.fillStyle = colour;
    g.fillRect(kx, 158, 28, 28);
    text(what, kx + 38, 182, 27);
    kx += 38 + g.measureText(what).width + 40;
  }
  const views = [[(p) => [pad + (p[0] - x0) * k, top + (z1 - p[2]) * k], 'seen from above', top], [(p) => [pad + (p[0] - x0) * k, front + (y1 - p[1]) * k], 'seen from the front', front]];
  const kinds = Object.entries(city.found);
  for (const [put, name, y] of views) {
    const dot = (p, r, colour) => {
      const [a, b] = put(p);
      if (a < pad - 20 || a > wide - pad + 20 || b < y - 20) return;
      g.fillStyle = colour;
      g.fillRect(a - r, b - r, 2 * r, 2 * r);
    };
    for (const p of city.off) dot([p[0] + 0.5, p[1], p[2] + 0.5], k * 0.5, '#b9c4c4');
    for (const p of city.spots.filter((s) => s[3])) dot(p, Math.max(1.4, k * said.spot), '#3b8ea5');
    for (const p of city.spots.filter((s) => !s[3])) dot(p, Math.max(1.8, k * said.spot), '#f08a24');
    g.globalAlpha = 0.75;
    for (const [kind, all] of kinds) if (kind.startsWith('fell')) for (const f of all) dot(f[1], 2.6, '#d1495b');
    g.globalAlpha = 1;
    for (const [kind, all] of kinds) if (/^(stuck|no way back|went through|out of)/.test(kind) && !kind.includes('set down')) for (const f of all) dot(f[0], 6, '#6a0dad');
    said.marks.forEach((m, i) => {
      const [a, b] = put(m.at);
      g.strokeStyle = '#111';
      g.lineWidth = 4;
      g.beginPath();
      g.arc(a, b, 24, 0, 7);
      g.stroke();
      g.fillStyle = '#fff';
      g.beginPath();
      g.arc(a + 30, b - 30, 20, 0, 7);
      g.fill();
      g.stroke();
      text(String(i + 1), a + 22, b - 20, 28, '#111', 'bold');
    });
    text(name, pad, y - 14, 30, ink, 'bold');
  }
  g.fillStyle = ink;
  g.fillRect(wide - pad - 20 * k, top - 24, 20 * k, 5);
  text('20 m', wide - pad - 20 * k, top - 32, 26);
  said.marks.forEach((m, i) => text(`${i + 1}  ${m.what}`, pad, front + tall + 70 + i * 44, 29));
  return c.toDataURL('image/jpeg', 0.88);
}

const browser = await chromium.launch();
const page = await browser.newPage();
const url = await page.evaluate(draw, { city, said, scale: Number(scale) || 0 });
await browser.close();
const { writeFileSync } = await import('node:fs');
writeFileSync(to, Buffer.from(url.split(',')[1], 'base64'));
