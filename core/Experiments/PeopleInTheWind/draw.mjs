// The one picture of people on foot in the great storm: lays the lists of story.json (the huts, the palms, the 24, the wind) over the ground pictures the program drew, with the line of how much of the island is still safe, and takes it as a PNG with the machine's Chromium. Usage: node draw.mjs <folder the program wrote> <out.png>.
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';

const [folder, out] = process.argv.slice(2);
const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
const drawn = resolve(folder, 'drawn');
const s = JSON.parse(readFileSync(join(drawn, 'story.json'), 'utf8'));
const png = (name) => `data:image/png;base64,${readFileSync(join(drawn, name)).toString('base64')}`;
const can = [['#dbe6bd', 'walk'], ['#f5c454', 'walk, leaning hard'], ['#de6b29', 'only crawl, or hold on'], ['#731a3d', 'be blown off their feet and carried']];
const W = 1860, gap = 18, tile = (W - 2 * gap) / 3;
const pct = (v) => `${Math.round(v * 100)}%`;
const told = [
  'No wind. A long swell on the beach, cloud thickening, the birds gone. The 24 are still at home.',
  'In half a minute it goes from a breeze to its full strength. It crosses the island in three minutes: the far side is still calm. The 24 have been in the hollow for ten minutes.',
  'The ridges throw a person down, open ground makes them crawl, the beach is under the sea. You can stand behind the hills and in the thicker palms.',
  'It does not ease first: it stops as it came. 330 palms are down, and what they sheltered is open.',
  'Calm again. Three of nine buildings, the dock and 330 palms are down, two more roofs gone. All 24 walk back to the beach.',
];
const legend = (n) => can.map(([c, w], i) => `<b style="background:${c}"></b>${pct(n[i])}`).join('');

function lay(m, k, box, w, h, close) {
  const at = ([x, y]) => [((x - box.from[0]) / box.size[0]) * w, h - ((y - box.from[1]) / box.size[1]) * h];
  const px = w / box.size[0];
  const parts = [];
  const len = Math.hypot(...s.way), way = [s.way[0] / len, s.way[1] / len];
  let up = '', down = '';
  for (const [x, y, goes] of s.palms) {
    const [u, v] = at([x, y]);
    if (u < 0 || v < 0 || u > w || v > h) continue;
    const r = close ? 4.2 : 1.15;
    if (goes > m.at) up += `M${(u - r).toFixed(1)} ${v.toFixed(1)}a${r} ${r} 0 1 0 ${2 * r} 0a${r} ${r} 0 1 0 ${-2 * r} 0`;
    else down += `M${u.toFixed(1)} ${v.toFixed(1)}l${(way[0] * (close ? 24 : 5)).toFixed(1)} ${(-way[1] * (close ? 24 : 5)).toFixed(1)}`;
  }
  parts.push(`<path d="${down}" stroke="#2b2118" stroke-width="${close ? 2 : 0.8}" fill="none" opacity=".75"/><path d="${up}" fill="#1f5b33" opacity="${close ? 0.95 : 0.8}"/>`);
  s.huts.forEach((b, i) => {
    const [u, v] = at(b.at), left = m.roofs[i], grow = close ? 1 : 1.9;
    const bw = b.wide * px * grow, bd = b.deep * px * grow, turn = (-Math.atan2(b.side[1], b.side[0]) * 180) / Math.PI;
    const fill = left ? 'none' : '#fff', line = '#1a1a1a', dash = left ? `stroke-dasharray="${close ? '5 4' : '2 1.6'}"` : '';
    parts.push(b.round
      ? `<circle cx="${u}" cy="${v}" r="${bw / 2}" fill="${fill}" stroke="${line}" stroke-width="${close ? 2.4 : 1.1}" ${dash}/>`
      : `<rect x="${-bw / 2}" y="${-bd / 2}" width="${bw}" height="${bd}" transform="translate(${u} ${v}) rotate(${turn})" fill="${fill}" stroke="${line}" stroke-width="${close ? 2.4 : 1.1}" ${dash}/>`);
  });
  for (const p of m.people) {
    const [u, v] = at(p);
    parts.push(`<circle cx="${u}" cy="${v}" r="${close ? 4.6 : 1.7}" fill="#1677ff" stroke="#fff" stroke-width="${close ? 1.4 : 0.5}"/>`);
  }
  return { svg: parts.join(''), at };
}

function panel(k) {
  const m = s.moments[k], h = (tile * s.size[1]) / s.size[0];
  const { svg, at } = lay(m, k, s, tile, h, false);
  const middle = m.people.reduce((a, p) => [a[0] + p[0] / 24, a[1] + p[1] / 24], [0, 0]);
  const [u, v] = at(middle), [ru, rv] = [Math.min(u - 30, tile - 76), v + 74];
  const arrow = m.wind > 5 ? `<g transform="translate(${tile - 24} 34) rotate(${(-Math.atan2(s.way[1], s.way[0]) * 180) / Math.PI})"><path d="M0 0H78M62 -10L80 0L62 10" stroke="#fff" stroke-width="5" fill="none" stroke-linejoin="round"/></g>` : '';
  const who = k === 0 ? 'the 24, at home' : k === 4 ? 'the 24, on the beach' : 'the 24, in a hollow';
  const minutes = Math.round(m.at / 60);
  return `<section><h2><i>${k + 1}</i>${m.words[0].toUpperCase() + m.words.slice(1)} <em>${minutes < 0 ? `${-minutes} min before` : `${minutes} min ${k === 4 ? 'from its first gust' : 'in'}`}</em><span>${m.wind > 5 ? `wind ${m.wind} m/s, gusts ${m.gust}` : 'still air'}</span></h2>
  <div class="map" style="height:${h}px"><img src="${png(`moment-${k}.png`)}"><svg width="${tile}" height="${h}">${svg}${arrow}
  <path d="M${ru + 6} ${rv - 14}L${u} ${v + 6}" stroke="#0b2f66" stroke-width="1.6"/><text x="${ru}" y="${rv}" class="tag" text-anchor="middle">${who}</text></svg></div>
  <p class="shares">${legend(m.shares)}</p><p>${told[k]}</p></section>`;
}

function near() {
  const m = s.moments[2], box = s.near, h = (tile * s.size[1]) / s.size[0];
  const w = tile, tall = (w * box.size[1]) / box.size[0];
  const { svg, at } = lay(m, 2, box, w, tall, true);
  const [fu, fv] = at(s.fire), [ru, rv] = at(s.refuge);
  return `<section><h2><i>3</i>The village at the height, close <em>300 m across</em></h2>
  <div class="map" style="height:${h}px"><div style="margin-top:${(h - tall) / 2}px;position:relative;height:${tall}px"><img src="${png('village.png')}"><svg width="${w}" height="${tall}">${svg}
  <text x="${ru}" y="${rv - 44}" class="tag big" text-anchor="middle">where the 24 sit it out</text><text x="${fu + 6}" y="${fv + 5}" class="tag big" text-anchor="middle">the fire</text></svg></div></div>
  <p class="shares key"><b style="background:#1677ff;border-radius:9px"></b>a person<b style="background:#fff"></b>a home with a roof<b style="border-style:dashed;background:none"></b>one without<b style="background:#1f5b33;border-radius:9px"></b>a palm<u></u>a palm down</p>
  <p>At the fire you crawl. Behind a home you can still lean. Where the 24 sit, 150 m off behind the first ridge, the gusts are about 15 m/s: a grown person keeps their feet.</p></section>`;
}

function line() {
  const w = W, h = 300, left = 62, right = 40, top = 34, bottom = 36;
  const from = -65 * 60, to = 45 * 60;
  const X = (t) => left + ((t - from) / (to - from)) * (w - left - right), Y = (v) => top + (1 - v) * (h - top - bottom);
  const pts = s.line.map((l) => [X(l.t), Y(l.n[0] + l.n[1])]);
  const d = pts.map(([x, y], i) => `${i ? 'L' : 'M'}${x.toFixed(1)} ${y.toFixed(1)}`).join('');
  const least = Math.min(...s.line.map((l) => l.n[0] + l.n[1]));
  const ticks = [-60, -45, -30, -15, 0, 15, 30, 45].map((t) => `<text x="${X(t * 60)}" y="${h - 12}" text-anchor="middle">${t === 0 ? 'the wind strikes' : t < 0 ? `${-t} min before` : `${t} min`}</text>`).join('');
  const grid = [0, 0.25, 0.5, 0.75, 1].map((v) => `<path d="M${left} ${Y(v)}H${w - right}" stroke="#d5d3cb"/><text x="${left - 10}" y="${Y(v) + 5}" text-anchor="end">${pct(v)}</text>`).join('');
  const marks = s.moments.map((m, i) => {
    const l = s.line.reduce((a, b) => (Math.abs(b.t - m.at) < Math.abs(a.t - m.at) ? b : a)), x = X(m.at), y = Y(l.n[0] + l.n[1]);
    return `<circle cx="${x}" cy="${y}" r="13" fill="#1c2b33"/><text x="${x}" y="${y + 5}" text-anchor="middle" style="fill:#fff;font-weight:700">${i + 1}</text>`;
  }).join('');
  return `<section class="line"><h2>How much of the island a person can still stand on</h2><svg width="${w}" height="${h}">
  <rect x="${X(0)}" y="${top}" width="${X(s.over) - X(0)}" height="${h - top - bottom}" fill="#e4dfd2"/>${grid}
  <path d="${d}L${X(to)} ${Y(0)}L${X(from)} ${Y(0)}Z" fill="#8fae5d" opacity=".35"/><path d="${d}" fill="none" stroke="#4c6b22" stroke-width="4"/>
  <text x="${X(s.over / 2)}" y="${Y(least) + 40}" text-anchor="middle" class="strong">${pct(least)} at the least</text>${ticks}${marks}</svg></section>`;
}

const html = `<!doctype html><meta charset="utf-8"><style>
*{box-sizing:border-box}body{margin:0;width:${W + 80}px;padding:34px 40px 26px;background:#f6f4ee;color:#1c2b33;font:17px/1.42 "Liberation Sans",Arial,sans-serif}
h1{font-size:40px;line-height:1.1;margin:0 0 8px;letter-spacing:-.5px}header p{font-size:20px;margin:0 0 14px;max-width:1500px}
.legend{display:flex;gap:26px;font-size:19px;margin:0 0 20px;align-items:center}.legend b{display:inline-block;width:30px;height:20px;border:1px solid #0005;margin-right:9px;vertical-align:-4px}
main{display:grid;grid-template-columns:repeat(3,${tile}px);gap:22px ${gap}px}h2{font-size:21px;margin:0 0 7px;display:flex;align-items:center;gap:8px}h2 em{font-style:normal;font-weight:400;color:#5a6870;font-size:16px}h2 span{margin-left:auto;font-weight:400;font-size:16px}
h2 i{font-style:normal;background:#1c2b33;color:#fff;border-radius:50%;width:27px;height:27px;display:inline-grid;place-items:center;font-size:16px}
.map{position:relative;overflow:hidden;background:#5b6b75}.map img{width:100%;display:block}.map svg{position:absolute;left:0;top:0}
section p{margin:7px 0 0}.shares{display:flex;gap:0;align-items:center;font-weight:700}.shares b{width:22px;height:15px;border:1px solid #0006;margin:0 7px 0 18px}.shares b:first-child{margin-left:0}.key{font-weight:400;font-size:15px}.key b{width:15px}.key u{width:20px;border-top:3px solid #2b2118;margin:0 7px 0 18px}
text{font:15px "Liberation Sans",Arial,sans-serif;fill:#1c2b33}.tag{font-size:14px;font-weight:700;paint-order:stroke;stroke:#fff;stroke-width:4px}.tag.big{font-size:17px}.strong{font-size:17px;font-weight:700}.line{margin-top:20px}
</style><header><h1>The great storm on foot: where on the home island could you stand?</h1>
<p>The island from above, 1.7 km across, coloured by what a grown person standing in the open there could do. The storm comes off the sea from the right, onto the village's own shore.</p>
<div class="legend">${can.map(([c, w]) => `<span><b style="background:${c}"></b>${w}</span>`).join('')}<span><b style="background:#59676f"></b>the sea under the storm</span></div></header>
<main>${panel(0)}${panel(1)}${panel(2)}${near()}${panel(3)}${panel(4)}</main>${line()}`;

const browser = await chromium.launch();
const page = await browser.newPage({ viewport: { width: W + 80, height: 1000 }, deviceScaleFactor: 2 });
await page.setContent(html);
await page.screenshot({ path: out, fullPage: true });
await browser.close();
