// The whole game as one line, evening by evening, before and after: how much is new, how much is at stake, how far from home (docs/design/studies/ship-to-the-door/line.png). From the kept crews of ShipToTheDoor: `node core/Experiments/ShipToTheDoor/line.mjs <kept folder> <raft evenings' table> <out.png>`; before is every crew as built, after the crews whose second half took the middle number of evenings, so that every point is the same crews.
import { readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { resolve } from 'node:path';

const [folder, raftTable, out] = process.argv.slice(2);
const crewsOf = (rule) => readdirSync(folder).filter((f) => f.endsWith(`-${rule}.json`)).flatMap((f) => JSON.parse(readFileSync(`${folder}/${f}`, 'utf8'))).filter((c) => typeof c.launched === 'number');
const mean = (v) => v.reduce((a, b) => a + b, 0) / v.length;
const middle = (v) => [...v].sort((a, b) => a - b)[Math.floor(v.length / 2)];
const shown = 12;
const of = (crews, evenings) => Array.from({ length: evenings }, (_, k) => {
  const n = crews.map((c) => c.evenings[k]).filter(Boolean);
  return { fresh: mean(n.map((e) => e.firsts.length)), stake: mean(n.map((e) => e.stake)), km: mean(n.map((e) => e.farKm)) };
});
const before = of(crewsOf(0), shown);
const ended = crewsOf(8).filter((c) => c.at['the lamp at the Door']);
const long = middle(ended.map((c) => c.evenings.length));
const same = ended.filter((c) => c.evenings.length === long);
const after = of(same, long);
const raft = readFileSync(raftTable, 'utf8').split('\n').filter((l) => /^\| \d/.test(l)).slice(0, 3).map((l) => l.split('|').map((x) => x.trim())).map((f) => ({ fresh: Number(f[4]), stake: 0, km: Number(f[8]) }));

const W = 1180, left = 250, right = 1010, high = 150, gap = 62, top = 128, evenings = raft.length + shown;
const x = (k) => left + ((right - left) * k) / (evenings - 1);
const strips = [
  { key: 'fresh', name: 'How much is new', said: ['things of a kind they', 'have not met before,', 'an evening'], most: 18, ticks: [0, 9, 18] },
  { key: 'stake', name: 'What could be lost', said: ['0 nothing', '2 a guest is aboard', '4 the storm is on the village', '5 all 24 are at sea'], most: 5, ticks: [0, 2, 4, 5] },
  { key: 'km', name: 'How far from home', said: ['the farthest point', 'of the evening, km'], most: 100, ticks: [0, 50, 100] },
];
const text = (x0, y, s, size = 14, more = '') => `<text x="${x0}" y="${y}" font-size="${size}" ${more}>${s}</text>`;
const svg = [`<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${top + 3 * (high + gap) + 40}" font-family="system-ui, -apple-system, Segoe UI, sans-serif" fill="#0b0b0b"><rect width="100%" height="100%" fill="#fcfcfb"/>`];
svg.push(text(28, 40, 'The whole game, evening by evening', 24, 'font-weight="600"'));
svg.push(text(28, 66, `The average of the crews played in code. After: the ${same.length} crews of ${ended.length} whose second half took ${long} evenings, the middle number.`, 14, 'fill="#52514e"'));
strips.forEach((s, i) => {
  const y0 = top + i * (high + gap), y = (v) => y0 + high - (high * Math.min(v, s.most)) / s.most;
  svg.push(text(28, y0 + 16, s.name, 16, 'font-weight="600"'));
  s.said.forEach((l, k) => svg.push(text(28, y0 + 38 + k * 18, l, 13, 'fill="#52514e"')));
  for (const t of s.ticks) svg.push(`<line x1="${left}" x2="${right}" y1="${y(t)}" y2="${y(t)}" stroke="#e1e0d9"/>`, text(left - 12, y(t) + 4, t, 12, 'text-anchor="end" fill="#898781"'));
  const drawn = (points, colour, from) => {
    svg.push(`<polyline fill="none" stroke="${colour}" stroke-width="2" stroke-linejoin="round" points="${points.map((p, k) => `${x(from + k)},${y(p[s.key])}`).join(' ')}"/>`);
    points.forEach((p, k) => svg.push(`<circle cx="${x(from + k)}" cy="${y(p[s.key])}" r="4.5" fill="${colour}" stroke="#fcfcfb" stroke-width="2"/>`));
  };
  drawn([raft.at(-1), ...before], '#eb6834', raft.length - 1);
  drawn([...raft, ...after], '#2a78d6', 0);
  const last = raft.length + after.length - 1;
  if (i === 0) svg.push(text(x(evenings - 1) + 14, y(before.at(-1)[s.key]) + 4, 'as built: it goes on'), text(x(last) + 12, y(after.at(-1)[s.key]) - 8, 'the lamp at the Door'));
});
const foot = top + 3 * (high + gap) - gap + 24;
for (let k = 0; k < evenings; k++) svg.push(text(x(k), foot, k + 1, 13, 'text-anchor="middle" fill="#52514e"'));
svg.push(text(28, foot, 'the evening', 13, 'fill="#52514e"'));
svg.push(`<line x1="${x(raft.length - 0.5)}" x2="${x(raft.length - 0.5)}" y1="${top - 14}" y2="${foot - 18}" stroke="#898781" stroke-dasharray="3 4"/>`, text(x(raft.length - 0.5) - 8, top - 18, 'the raft', 13, 'text-anchor="end" fill="#52514e"'), text(x(raft.length - 0.5) + 8, top - 18, 'the ship', 13, 'fill="#52514e"'));
svg.push(`<circle cx="${left + 420}" cy="${top - 22}" r="5" fill="#eb6834"/>`, text(left + 432, top - 18, 'as built'), `<circle cx="${left + 510}" cy="${top - 22}" r="5" fill="#2a78d6"/>`, text(left + 522, top - 18, 'the one way'));
svg.push('</svg>');
const require = createRequire(import.meta.url), { chromium } = require('playwright');
const browser = await chromium.launch(), page = await browser.newPage({ viewport: { width: W, height: top + 3 * (high + gap) + 40 }, deviceScaleFactor: 2 });
await page.setContent(`<body style="margin:0">${svg.join('\n')}</body>`);
await page.screenshot({ path: resolve(out) });
await browser.close();
console.log(JSON.stringify({ long, same: same.length, ended: ended.length, raft, before, after }));
