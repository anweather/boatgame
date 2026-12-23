// The maps of how the city of lashed ships works as a town, from the facts `hulk-town <folder>` (core/Islands) writes: the key map (streets in their order, quarters, squares, water, greens, works, lamps, the edge), the flow with each way as wide as it is walked at dawn, noon and dusk, and every home's walks as a chart, before and now side by side; each a PNG drawn by Chromium. Usage: node tools/kit-bench/lashed-maps.mjs <facts before> <facts now> <out folder>.
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';
import { execFileSync } from 'node:child_process';

const [was, now, out] = process.argv.slice(2);
if (!out) throw new Error('lashed-maps.mjs <facts before> <facts now> <out folder>');
const read = (f) => JSON.parse(readFileSync(join(f, 'town.json'), 'utf8')), sets = [['Before', read(was)], ['Now', read(now)]];
mkdirSync(out, { recursive: true });
const ink = '#2b2320', soft = '#6f645d', K = 5, X0 = 236, Z1 = 384, W = 150, H = 212;
const X = (x) => ((x - X0) * K).toFixed(1), Y = (z) => ((Z1 - z) * K).toFixed(1), pts = (l) => l.map(([x, z]) => `${X(x)},${Y(z)}`).join(' ');
const quarters = { 'the landing': '#8fb7dd', 'the ranks': '#a9845f', 'the high sterns': '#b48fc9', 'Pump Lane': '#8fa38a', 'the smoky hulls': '#c0714a', 'the flagship': '#b3262a' };
const ways = { Quay: '#caa25a', Street: '#c2185b', Ring: '#e58a5b', Row: '#efe3c8', Lane: '#cbbfae', Squeeze: '#f0b04a', Low: '#7d9a7a', Fire: '#d9603f', Door: '#cbbfae', Gangway: '#ff9d1e', Deck: '#f6e27a', Bridge: '#ffe23c' };
const uses = { Water: ['#1f6fc4', 'W'], Wash: ['#35a3c9', 'w'], Green: ['#2e8b3d', 'G'], Garden: ['#86b84a', 'g'], Works: ['#33333d', 'X'], Watch: ['#a3161a', 'L'], Gate: ['#4a3b7a', 'D'], Square: ['#c2185b', 'S'] };
const text = (x, y, s, size = 15, fill = ink, weight = 700, anchor = 'middle') => `<text x="${x}" y="${y}" font-size="${size}" font-weight="${weight}" fill="${fill}" text-anchor="${anchor}" paint-order="stroke" stroke="#fbf9f5" stroke-width="4">${s}</text>`;
const base = (t, quiet) => {
  const land = t.shore.filter(([, z]) => z > 0);
  return `<rect width="${W * K}" height="${H * K}" fill="#a9c9d8"/><polygon points="${pts([...land, [land.at(-1)[0], 480], [land[0][0], 480]])}" fill="#ece4cf"/>`
    + [...t.ways].sort((a, b) => a.half - b.half).filter((w) => !['Deck', 'Bridge', 'Gangway'].includes(w.kind) || w.name === 'the grass ship').map((w) => `<polyline points="${pts(w.line)}" fill="none" stroke="${quiet ? '#dfe3dd' : w.name === 'the grass ship' ? '#7fbf62' : ways[w.kind]}" stroke-width="${2 * w.half * K}" stroke-linecap="round" stroke-linejoin="round"/>`).join('')
    + t.hulls.map((h) => `<polygon points="${pts(h.outline)}" fill="${quarters[h.quarter]}" opacity="${quiet ? 0.35 : 1}" stroke="${ink}" stroke-width="0.8"/>`).join('')
    + (quiet ? '' : t.ways.filter((w) => ['Bridge', 'Gangway'].includes(w.kind)).map((w) => `<polyline points="${pts(w.line)}" fill="none" stroke="${ways[w.kind]}" stroke-width="${w.kind === 'Gangway' ? 9 : 5}"/>`).join(''));
};
const marks = (t) => t.posts.map(([x, z]) => `<circle cx="${X(x)}" cy="${Y(z)}" r="3.6" fill="#ffd23c" stroke="#7a5a00"/>`).join('')
  + t.places.map((p) => `<circle cx="${X(p.at[0])}" cy="${Y(p.at[1])}" r="12" fill="${uses[p.use][0]}" stroke="#fff" stroke-width="2.5"/><text x="${X(p.at[0])}" y="${Number(Y(p.at[1])) + 5}" font-size="14" font-weight="700" fill="#fff" text-anchor="middle">${uses[p.use][1]}</text>`).join('');
const feet = (t, hour) => Object.entries(t.feet).filter(([h]) => h === hour).flatMap(([, l]) => l).map(([a, b, [n]]) => `<line x1="${X(a[0])}" y1="${Y(a[1])}" x2="${X(b[0])}" y2="${Y(b[1])}" stroke="${n > 60 ? '#b3121f' : n > 25 ? '#e0662a' : '#e8a33d'}" stroke-width="${Math.max(1, n / 7).toFixed(1)}" stroke-linecap="round"/>`).join('');
const page = (w, h, body) => `<svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${h}" font-family="DejaVu Sans, sans-serif"><rect width="${w}" height="${h}" fill="#fbf9f5"/>${body}</svg>`;
const at = (x, y, body, w = W * K, h = H * K) => `<svg x="${x}" y="${y}" width="${w}" height="${h}" viewBox="0 0 ${W * K} ${H * K}">${body}</svg>`;

const legend = [...Object.entries(uses).map(([k, [c, l]]) => [c, `${l}  ${{ Water: 'fresh water', Wash: 'washing', Green: "children's green", Garden: 'gardens', Works: 'works', Watch: 'the watch', Gate: 'way to the island', Square: 'square' }[k]}`]), ['#ffd23c', 'street lamp'], ['#c2185b', 'Hawser Street'], ['#ff9d1e', 'gangway'], ['#ffe23c', 'deck plank'], ...Object.entries(quarters).map(([k, c]) => [c, k])];
const key = page(1840, 1240, sets.map(([name, t], i) => text(20 + i * 770, 40, `${name}: ${t.people.homes} homes, ${t.places.filter((p) => p.use === 'Water').length} fresh waters, ${t.places.filter((p) => p.use === 'Green').length} greens`, 21, ink, 700, 'start') + at(20 + i * 770, 60, base(t) + marks(t))).join('')
  + legend.map(([c, s], k) => `<rect x="1565" y="${80 + 32 * k}" width="22" height="22" rx="4" fill="${c}"/>${text(1598, 97 + 32 * k, s, 16, ink, 400, 'start')}`).join('') + text(20, 1170, 'North up, the open sea to the south, the wind from the west. 10 m:', 15, soft, 400, 'start') + `<rect x="560" y="1162" width="${10 * K}" height="6" fill="${ink}"/>`);
const flow = page(1500, 1500, sets.map(([name, t], j) => ['Dawn', 'Noon', 'Dusk'].map((h, i) => text(20 + i * 495, 40 + j * 735, `${name}, ${h.toLowerCase()}`, 20, ink, 700, 'start') + at(20 + i * 495, 55 + j * 735, base(t, true) + feet(t, h), 470, 665)).join('')).join(''));
const kinds = ['Water', 'Green', 'Market', 'Work', 'Landing'], far = 300;
const chart = page(1300, 640, text(30, 40, "How far each home walks, in metres: a dot a home, the bar the middle one", 21, ink, 700, 'start') + kinds.map((k, i) => text(30, 118 + i * 105, k.toLowerCase(), 19, ink, 700, 'start') + sets.map(([name, t], j) => {
  const y = 98 + i * 105 + j * 36, all = t.walks.map((h) => h.walks[k]).filter((v) => v != null).sort((a, b) => a - b), px = (v) => 260 + (v / far) * 940;
  return text(240, y + 5, name.toLowerCase(), 14, soft, 400, 'end') + `<line x1="260" x2="1200" y1="${y}" y2="${y}" stroke="#ddd5c8"/>` + (all.length ? all.map((v) => `<circle cx="${px(v)}" cy="${y}" r="6" fill="${j ? '#1f6fc4' : '#b9a48f'}" opacity="0.55"/>`).join('') + `<rect x="${px(all[Math.floor(all.length / 2)]) - 2}" y="${y - 13}" width="4" height="26" fill="${ink}"/>` + text(px(all[Math.floor(all.length / 2)]), y - 15, Math.round(all[Math.floor(all.length / 2)]), 13) : text(270, y + 5, 'none there was', 14, soft, 400, 'start'));
}).join('')).join('') + [0, 100, 200, 300].map((v) => `<line x1="${260 + (v / far) * 940}" x2="${260 + (v / far) * 940}" y1="78" y2="575" stroke="${v === 100 ? '#c2185b' : '#e6dfd3'}" stroke-dasharray="4 4"/>` + text(260 + (v / far) * 940, 600, v, 14, soft, 400)).join(''));

const require = createRequire(import.meta.url), { chromium } = (() => { try { return require('playwright'); } catch { return require(join(execFileSync('npm', ['root', '-g'], { encoding: 'utf8' }).trim(), 'playwright')); } })();
const browser = await chromium.launch();
for (const [name, svg] of [['key-map', key], ['flow', flow], ['walks', chart]]) {
  const [, w, h] = svg.match(/width="(\d+)" height="(\d+)"/).map(Number), tab = await browser.newPage({ viewport: { width: w, height: h } });
  await tab.setContent(`<body style="margin:0">${svg}</body>`);
  writeFileSync(join(out, `${name}.png`), await tab.screenshot());
  console.log(resolve(out, `${name}.png`));
}
await browser.close();
