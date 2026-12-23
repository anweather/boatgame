// The maps of how a town works, for the eye of somebody who reads nothing else: from the facts `cap-town <folder>` (core/Islands) writes, the key map (streets in their order, quarters, squares, water, greens, works, lamps, edge), the flow at dawn, noon and dusk with each way as wide as it is walked, and the walks from every home as a chart, each a PNG drawn by Chromium. Usage: node tools/kit-bench/town-maps.mjs <facts folder> <out folder> "<title>" [--before <facts folder>].
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';

const args = process.argv.slice(2), cut = args.indexOf('--before');
const [, earlier] = cut < 0 ? [] : args.splice(cut, 2);
const [from, out, title] = args;
if (!title) throw new Error('town-maps.mjs <facts folder> <out folder> "<title>" [--before <facts folder>]');
const t = JSON.parse(readFileSync(join(from, 'town.json'), 'utf8')), was = earlier ? JSON.parse(readFileSync(join(earlier, 'town.json'), 'utf8')) : null;
const ground = `data:image/png;base64,${readFileSync(join(from, 'ground.png')).toString('base64')}`;
mkdirSync(out, { recursive: true });

const ink = '#2b2320', soft = '#6f645d', paper = '#fbf9f5';
const quarters = { 'the landing': '#8fb7dd', 'the market yards': '#f2b56b', 'the family yards': '#a9cf8c', 'the high caps': '#c9a5dc', 'the Low Roots': '#b8a893', "the queen's ground": '#e79a94', 'the works shore': '#e8c93f', 'the hill gate': '#7fc4b4' };
const wayColours = { Quay: '#8a5a2b', Street: '#c2185b', Ring: '#d9763f', Lane: '#8d7b6d', Stem: '#8d7b6d', Crawl: '#5a4a40', Door: '#c9beb4' };
const n = (v) => Number(v.toFixed(2)), X = (x) => n(x - t.x0), Y = (z) => n(t.deep - (z - t.z0));
const pts = (line) => line.map(([x, z]) => `${X(x)},${Y(z)}`).join(' ');
const middle = (list) => [0, 1].map((k) => list.reduce((s, p) => s + p[k], 0) / list.length);
const esc = (s) => s.replaceAll('&', '&amp;').replaceAll('<', '&lt;');
const label = (x, z, text, size = 5, weight = 600, colour = ink, anchor = 'middle') => `<text x="${X(x)}" y="${Y(z)}" font-size="${size}" font-weight="${weight}" fill="${colour}" text-anchor="${anchor}" class="halo">${esc(text)}</text>`;
const line = (w, colour, wide, more = '') => `<polyline points="${pts(w.line)}" fill="none" stroke="${colour}" stroke-width="${wide}" stroke-linejoin="round" stroke-linecap="round" ${more}/>`;

const beside = { 'the spring': [-6, 6, 'middle'], 'the hill gate': [6.5, 1, 'start'], 'the lookout': [-6, -3, 'end'], 'the washing stones': [-5.5, 2, 'end'], 'the root green': [0, 11, 'middle'], 'the dye house': [6.5, 1, 'start'], 'the eel smokehouse': [-6, 1, 'end'], 'the boat slip': [-6.5, -4, 'end'], 'the eel landing': [6, -3, 'start'], 'the spore mill': [-6, 4, 'end'], 'the lantern works': [0, 8, 'middle'], 'the shore green': [0, -12, 'middle'], 'the cloth green': [9, 3, 'start'], 'the family green': [10, -3, 'start'], 'the high green': [-9.5, 0, 'end'] };

const badge = {
  Water: (x, y) => `<g transform="translate(${x},${y})"><circle r="4.4" fill="#1f6fc4" stroke="#fff" stroke-width="0.9"/><path d="M0,-2.6 C1.9,0 2,1 2,1.2 A2,2 0 0 1 -2,1.2 C-2,1 -1.9,0 0,-2.6Z" fill="#fff"/></g>`,
  Washing: (x, y) => `<g transform="translate(${x},${y})"><circle r="3.6" fill="#fff" stroke="#1f6fc4" stroke-width="1.2"/><path d="M-2,-0.6 q1,-1.4 2,0 t2,0 M-2,1.2 q1,-1.4 2,0 t2,0" fill="none" stroke="#1f6fc4" stroke-width="0.8"/></g>`,
  Green: (x, y) => `<g transform="translate(${x},${y})"><circle r="4.4" fill="#2e7d32" stroke="#fff" stroke-width="0.9"/><circle cy="-1.7" r="1.05" fill="#fff"/><path d="M0,-0.6 V1.2 M-1.8,-0.4 L0,0.2 L1.8,-0.4 M0,1.2 L-1.3,3 M0,1.2 L1.3,3" stroke="#fff" stroke-width="0.8" fill="none" stroke-linecap="round"/></g>`,
  Work: (x, y) => `<g transform="translate(${x},${y})"><rect x="-4" y="-4" width="8" height="8" rx="1.2" fill="#3b3b45" stroke="#fff" stroke-width="0.9"/><path d="M-2.4,2.4 L1,-1 M-0.6,-2.6 L2.6,0.6 L1.3,1.9 L-1.9,-1.3Z" stroke="#fff" stroke-width="0.9" fill="#fff"/></g>`,
  Watch: (x, y) => `<g transform="translate(${x},${y})"><circle r="4.2" fill="#b71c1c" stroke="#fff" stroke-width="0.9"/><path d="M-2.9,0 Q0,-2.8 2.9,0 Q0,2.8 -2.9,0Z" fill="#fff"/><circle r="1" fill="#b71c1c"/></g>`,
  Gate: (x, y) => `<g transform="translate(${x},${y})"><rect x="-4" y="-4" width="8" height="8" rx="4" fill="#4a3f7a" stroke="#fff" stroke-width="0.9"/><path d="M-2.2,2.4 V-1 Q0,-3 2.2,-1 V2.4" stroke="#fff" stroke-width="1" fill="none"/></g>`,
  Garden: (x, y) => `<g transform="translate(${x},${y})"><circle r="2.6" fill="#c5dfa6" stroke="#558b2f" stroke-width="0.6"/><path d="M0,1.6 V-0.4 M-1.4,-1 Q0,0.4 1.4,-1" stroke="#33691e" stroke-width="0.6" fill="none"/></g>`,
  Seats: (x, y) => `<rect x="${x - 1.5}" y="${y - 0.7}" width="3" height="1.4" rx="0.5" fill="#7b5a3a"/>`,
};

function base(strong) {
  const s = [`<image href="${ground}" x="0" y="0" width="${t.wide}" height="${t.deep}" preserveAspectRatio="none"/>`];
  if (strong) {
    for (const q of t.quarters) {
      const own = t.buildings.filter((b) => b.quarter === q && b.name !== 'the queen cap hall');
      const rounds = q === "the queen's ground" ? `<circle cx="${X(t.queen.at[0])}" cy="${Y(t.queen.at[1])}" r="31"/>` : own.map((b) => `<circle cx="${X(b.at[0])}" cy="${Y(b.at[1])}" r="10.5"/>`).join('') + t.caps.filter((c) => own.some((b) => Math.hypot(b.at[0] - c.at[0], b.at[1] - c.at[1]) < 14.5)).map((c) => `<circle cx="${X(c.at[0])}" cy="${Y(c.at[1])}" r="10"/>`).join('');
      s.push(`<g fill="${quarters[q] ?? '#ccc'}" opacity="0.62">${rounds}</g>`);
    }
  }
  s.push(`<polyline points="${pts(t.brook)}" fill="none" stroke="#7fb3cf" stroke-width="2.4" stroke-linejoin="round" stroke-linecap="round"/><circle cx="${X(t.pool[0])}" cy="${Y(t.pool[1])}" r="16" fill="#a9cddd"/>`);
  for (const c of [...t.caps, { at: t.queen.at, reach: t.queen.reach, round: 6 }]) s.push(`<circle cx="${X(c.at[0])}" cy="${Y(c.at[1])}" r="${c.reach}" fill="none" stroke="#b5574a" stroke-width="0.45" stroke-dasharray="1.6 1.4" opacity="${strong ? 0.75 : 0.35}"/>`);
  return s;
}

const houses = (plain) => t.buildings.map((b) => {
  const big = b.kit === 'queen cap', turn = (-Math.atan2(b.across[1], b.across[0]) * 180) / Math.PI;
  const fill = plain ? (b.lived ? '#9a8d83' : '#5c534d') : b.lived ? (b.kit === 'cap inn' ? '#ffb300' : '#7a3b2e') : big ? '#8e1b2a' : '#3b3b45';
  return big ? `<circle cx="${X(b.at[0])}" cy="${Y(b.at[1])}" r="10.5" fill="${fill}"/>` : `<rect x="${-b.wide / 2 + 0.6}" y="${-b.deep / 2 + 0.6}" width="${b.wide - 1.2}" height="${b.deep - 1.2}" rx="1.9" transform="translate(${X(b.at[0])},${Y(b.at[1])}) rotate(${n(turn)})" fill="${fill}" stroke="#fff" stroke-width="0.4"/>`;
}).join('');

const scale = (x, y) => `<g transform="translate(${x},${y})"><path d="M0,0 H50 M0,-1.5 V1.5 M25,-1 V1 M50,-1.5 V1.5" stroke="${ink}" stroke-width="0.6"/><text x="0" y="-3" font-size="4.6" fill="${ink}">0</text><text x="50" y="-3" font-size="4.6" fill="${ink}" text-anchor="middle">50 m</text></g>`;

function keyMap() {
  const s = base(true), order = ['Door', 'Stem', 'Lane', 'Crawl', 'Ring', 'Street', 'Quay'];
  if (t.stones.length) s.push(t.stones.map((p) => `<rect x="${X(p[0]) - 1}" y="${Y(p[1]) - 1.3}" width="2" height="2.6" rx="0.7" fill="#4a3f7a"/>`).join(''));
  s.push(`<circle cx="${X(t.market[0])}" cy="${Y(t.market[1])}" r="${t.marketReach}" fill="#fff3d6" stroke="#c2185b" stroke-width="0.7"/><circle cx="${X(t.square[0])}" cy="${Y(t.square[1])}" r="9" fill="#fff3d6" stroke="#c2185b" stroke-width="0.7"/>`);
  for (const p of t.places.filter((p) => p.use === 'Green')) s.push(`<circle cx="${X(p.at[0])}" cy="${Y(p.at[1])}" r="${p.reach}" fill="#7cc36a" stroke="#2e7d32" stroke-width="0.6"/>`);
  for (const p of t.places.filter((p) => p.use === 'Garden')) s.push(`<circle cx="${X(p.at[0])}" cy="${Y(p.at[1])}" r="${p.reach}" fill="#d9ebbd" stroke="#7a9a4c" stroke-width="0.4"/>`);
  for (const k of order) for (const w of t.ways.filter((w) => w.kind === k)) s.push(line(w, wayColours[k], n(k === 'Door' ? 0.7 : 2 * w.half * (k === 'Street' || k === 'Quay' ? 1 : 0.9))));
  if (t.pipe.length) s.push(`<polyline points="${pts(t.pipe)}" fill="none" stroke="#1f6fc4" stroke-width="1.1" stroke-dasharray="2.4 1.3"/>`);
  for (const [a, b, c, d] of t.spans) s.push(`<line x1="${X(a)}" y1="${Y(b)}" x2="${X(c)}" y2="${Y(d)}" stroke="#3a2413" stroke-width="0.7" stroke-dasharray="0.9 0.7"/>`);
  s.push(houses(false), t.stalls.map((p) => `<circle cx="${X(p[0])}" cy="${Y(p[1])}" r="1.1" fill="#7b2d8b"/>`).join(''));
  s.push(t.posts.map((p) => `<circle cx="${X(p[0])}" cy="${Y(p[1])}" r="1.15" fill="#ffd54f" stroke="#7a5b00" stroke-width="0.35"/>`).join(''));
  const works = t.buildings.filter((b) => !b.lived && b.kit !== 'queen cap').map((b) => ({ use: 'Work', at: b.at }));
  for (const p of [...t.places, ...works].sort((a, b) => (a.use === 'Garden') - (b.use === 'Garden') || (a.use === 'Seats') - (b.use === 'Seats')).reverse()) s.push(badge[p.use](X(p.at[0]), Y(p.at[1])));
  for (const q of t.quarters) {
    const own = t.buildings.filter((b) => b.quarter === q).map((b) => b.at);
    if (!own.length) continue;
    const [x] = middle(own), spots = { 'the landing': [360, 129], 'the market yards': [352, 205], 'the family yards': [232, 291], 'the high caps': [392, 266], 'the Low Roots': [184, 200], "the queen's ground": [318, 325], 'the works shore': [200, 150], 'the hill gate': [250, 356] };
    const at = spots[q] ?? [x, own[0][1]];
    s.push(label(at[0], at[1], q, 6.6, 800));
  }
  s.push(label(t.market[0] + 12.5, t.market[1] - 6, 'the market', 5, 800, '#8e0e40', 'start'), label(t.queen.at[0], t.queen.at[1] + 12.5, 'the queen cap hall', 4.6, 700), label(t.square[0] + 10, t.square[1] - 7, 'the square', 4.4, 700, '#8e0e40', 'start'), label(300, 88, 'the quay', 5, 700), scale(t.wide - 62, t.deep - 8));
  for (const b of t.buildings.filter((b) => !b.lived && b.kit !== 'queen cap')) {
    const [dx, dz, anchor] = beside[b.name] ?? [0, -9.5, 'middle'];
    s.push(label(b.at[0] + dx, b.at[1] + dz, b.name, 4.2, 700, ink, anchor));
  }
  for (const p of t.places.filter((p) => ['Washing', 'Green', 'Watch', 'Gate', 'Work'].includes(p.use) || t.places.filter((o) => o.use === 'Water').length === 1 && p.use === 'Water' || p.name === 'the spring')) {
    const [dx, dz, anchor] = beside[p.name] ?? [0, p.use === 'Green' ? -p.reach - 4 : -8.2, 'middle'];
    s.push(label(p.at[0] + dx, p.at[1] + dz, p.name, 4, 600, soft, anchor));
  }
  const row = (mark, text, sub = '') => `<div class="row"><svg viewBox="-6 -6 12 12" width="34" height="34">${mark}</svg><div><b>${text}</b>${sub ? `<span>${sub}</span>` : ''}</div></div>`;
  const stroke = (k, w) => `<path d="M-6,2 Q-1,-4 6,-1" stroke="${wayColours[k]}" stroke-width="${w}" fill="none"/>`;
  const has = (u) => t.places.some((p) => p.use === u);
  const count = (u) => t.places.filter((p) => p.use === u).length;
  const none = (u, text, sub) => row(has(u) || u === 'Work' ? badge[u](0, 0) : `<g opacity="0.25">${badge[u](0, 0)}</g><path d="M-5,5 L5,-5" stroke="#b71c1c" stroke-width="1.2"/>`, has(u) || u === 'Work' ? text : `${text}: <i>none</i>`, sub);
  return page(`<div class="map"><svg viewBox="0 0 ${t.wide} ${t.deep}" width="1500" height="${Math.round((1500 * t.deep) / t.wide)}">${s.join('')}</svg></div>
  <div class="side"><h2>Streets, in their order</h2>
  ${row(stroke('Street', 5), 'Stem Street, the main street', 'quay to market to hall, 6 m')}${row(stroke('Ring', 3.8), 'The Ring', 'round the queen cap, 4.6 m')}${row(stroke('Lane', 2.3), 'Lanes', 'to each cap and round each stem, 2 to 3 m')}${row(stroke('Crawl', 1.6), 'The Crawl', 'the narrow way of the poor, 1.7 m')}${row('<path d="M-6,1 L6,-2" stroke="#3a2413" stroke-width="1" stroke-dasharray="1.4 1"/>', 'Rope bridges', 'overhead, cap to cap')}
  <h2>What a town needs</h2>
  ${none('Water', `Fresh water (${count('Water')})`, has('Washing') ? 'a dashed blue line: the water pipe' : '')}${has('Washing') ? none('Washing', 'Where clothes are washed') : ''}${none('Green', `Children's greens${has('Green') ? ` (${count('Green')})` : ''}`)}${none('Work', `Works (${works.length + count('Work')})`)}${none('Garden', `Gardens${has('Garden') ? ` (${count('Garden')})` : ''}`)}${none('Watch', 'A lookout over the sea')}${none('Gate', 'A gate to the land', t.stones.length ? `in a row of ${t.stones.length} standing stones` : 'and no edge')}${row('<circle r="2.6" fill="#ffd54f" stroke="#7a5b00" stroke-width="0.7"/>', `Street lamps (${t.posts.length})`)}${row('<circle r="2.6" fill="#7b2d8b"/>', `Market stalls (${t.stalls.length})`)}
  <h2>Buildings (${t.buildings.length})</h2>
  ${row('<rect x="-3.4" y="-3" width="6.8" height="6" rx="1.8" fill="#7a3b2e"/>', `${t.homes} homes`, `${t.grown} grown people, ${t.children} children`)}${row('<rect x="-3.4" y="-3" width="6.8" height="6" rx="1.8" fill="#ffb300"/>', 'The inn')}${row('<circle r="5" fill="none" stroke="#b5574a" stroke-width="0.7" stroke-dasharray="1.6 1.2"/>', 'How far a giant cap reaches')}</div>`, 1500 + 380);
}

function flow() {
  const hours = [['Dawn', 'Dawn', 'to the water, then to work'], ['Noon', 'Noon', 'home and back, children out, goods to the quay and the market'], ['Dusk', 'Dusk', 'everyone to the market, some on to the inn']];
  const most = Math.max(...[t, was].filter(Boolean).flatMap((o) => Object.values(o.feet).flat().map((f) => f[4])));
  const panels = hours.map(([key, name, what]) => {
    const s = base(false);
    for (const w of t.ways.filter((w) => w.kind !== 'Door')) s.push(line(w, '#d8cfc6', n(1.6 * w.half)));
    s.push(houses(true));
    for (const [a, b, c, d, k] of [...t.feet[key]].sort((p, q) => p[4] - q[4])) s.push(`<line x1="${X(a)}" y1="${Y(b)}" x2="${X(c)}" y2="${Y(d)}" stroke="hsl(${n(205 + 8 * (k / most))} 75% ${n(62 - 40 * Math.sqrt(k / most))}%)" stroke-width="${n(0.5 + (10 * k) / most)}" stroke-linecap="round"/>`);
    const uses = key === 'Dawn' ? ['Water', 'Work'] : key === 'Noon' ? ['Water', 'Green', 'Work'] : [];
    for (const p of t.places.filter((p) => uses.includes(p.use))) s.push(badge[p.use](X(p.at[0]), Y(p.at[1])));
    if (key !== 'Dusk') for (const b of t.buildings.filter((b) => !b.lived && b.kit !== 'queen cap')) s.push(badge.Work(X(b.at[0]), Y(b.at[1])));
    s.push(`<circle cx="${X(t.market[0])}" cy="${Y(t.market[1])}" r="6" fill="none" stroke="#c2185b" stroke-width="1.6"/>`, label(t.market[0] + 9, t.market[1] - 7, 'market', 8, 800, '#8e0e40', 'start'), label(300, 86, 'quay', 8, 800));
    const inside = [138, 78, 290, 320];
    return `<div class="panel"><h2>${name}</h2><p>${what}</p><svg viewBox="${X(inside[0])} ${Y(inside[1] + inside[3])} ${inside[2]} ${inside[3]}" width="800" height="${Math.round((800 * inside[3]) / inside[2])}">${s.join('')}</svg></div>`;
  });
  const key = [5, 25, 50, 100].filter((k) => k <= most).map((k) => `<span class="k"><svg viewBox="0 -6 20 12" width="${20 * 2.76}" height="${12 * 2.76}"><line x1="2" x2="18" y1="0" y2="0" stroke-linecap="round" stroke="hsl(${n(205 + 8 * (k / most))} 75% ${n(62 - 40 * Math.sqrt(k / most))}%)" stroke-width="${n(0.5 + (10 * k) / most)}"/></svg>${k} walks</span>`).join('');
  return page(`<div class="three">${panels.join('')}</div><p class="keys">Each way is drawn as wide as it is walked: ${key}</p>`, 2480);
}

function walks() {
  const rows = [['Water', 'to fresh water', 100], ['Green', "to a children's green", 0], ['Market', 'to the market', 0], ['Work', 'to work, those who go out', 0], ['Landing', 'to the landing', 0]];
  const sets = was ? [[was, 'before', '#a8998d'], [t, 'now', '#2a78d6']] : [[t, '', '#2a78d6']], most = 350, px = (v) => 330 + (v / most) * 1000;
  let y = 60;
  const s = [0, 50, 100, 150, 200, 250, 300, 350].map((v) => `<line x1="${px(v)}" x2="${px(v)}" y1="40" y2="${60 + rows.length * sets.length * 44 + rows.length * 26}" stroke="#e6e0d8"/><text x="${px(v)}" y="30" text-anchor="middle" font-size="18" fill="${soft}">${v} m</text>`);
  for (const [key, text, bar] of rows) {
    const top = y;
    for (const [o, when, colour] of sets) {
      const w = o.walks.find((k) => k.walk === key), mid = y + 20;
      if (sets.length > 1) s.push(`<text x="316" y="${mid + 6}" text-anchor="end" font-size="17" fill="${soft}">${when}</text>`);
      if (w.median < 0) s.push(`<text x="${px(0) + 8}" y="${mid + 6}" font-size="19" font-weight="700" fill="#b71c1c">there is none</text>`);
      else s.push(`<line x1="${px(w.median)}" x2="${px(w.worst)}" y1="${mid}" y2="${mid}" stroke="${colour}" stroke-width="3" opacity="0.6"/><circle cx="${px(w.median)}" cy="${mid}" r="10" fill="${colour}"/><circle cx="${px(w.worst)}" cy="${mid}" r="7" fill="${paper}" stroke="${colour}" stroke-width="3"/><text x="${px(w.median) - 17}" y="${mid + 6}" font-size="18" font-weight="700" text-anchor="end" fill="${ink}" class="halo2">${Math.round(w.median)}</text><text x="${px(w.worst) + 14}" y="${mid + 6}" font-size="18" fill="${ink}" class="halo2">${Math.round(w.worst)}${sets.length > 1 ? '' : `  ${esc(w.whose)}`}</text>`);
      y += 44;
    }
    s.push(`<text x="0" y="${(top + y) / 2 + 6 - (sets.length > 1 ? 4 : 0)}" font-size="20" font-weight="700" fill="${ink}">${esc(text)}</text>`);
    if (bar) s.push(`<line x1="${px(bar)}" x2="${px(bar)}" y1="${top - 6}" y2="${y + 2}" stroke="#b71c1c" stroke-width="2.5" stroke-dasharray="7 5"/>`);
    y += 26;
  }
  const f = (o) => [`${Math.round(o.loops * 100)}%`, `${Math.round(o.queenSeen * 100)}%`, `${Math.round(o.gap)} m`, `${o.atHome} of ${o.grown}`, `${o.buildings.length}`], said = ['of the ways lie on a loop, not a dead end', 'of the places on the ways see the queen cap', 'the longest walk between lamps on the main street', 'grown people work at home (under a third wanted)', 'buildings'];
  const facts = said.map((text, i) => `<tr><td class="n">${was ? `<em>${f(was)[i]}</em> ` : ''}${f(t)[i]}</td><td>${text}</td></tr>`).join('');
  return page(`<div class="walks"><p>From every door, along the ways. A filled dot is the middle home, an open dot the farthest; the red line is the 100 m a home should carry its water.</p><svg viewBox="0 0 1560 ${y}" width="1560" height="${y}">${s.join('')}</svg><table>${facts}</table></div>`, 1600);
}

function page(body, width) {
  return { width, html: `<!doctype html><meta charset="utf-8"><style>*{box-sizing:border-box}body{margin:0;padding:34px;background:${paper};color:${ink};font-family:"DejaVu Sans","Liberation Sans",Arial,sans-serif;width:${width + 68}px}h1{font-size:34px;margin:0 0 18px}h2{font-size:21px;margin:20px 0 8px}.halo{paint-order:stroke;stroke:#fffdf8;stroke-width:1.3px;stroke-linejoin:round}.halo2{paint-order:stroke;stroke:${paper};stroke-width:6px;stroke-linejoin:round}.map svg,.panel svg{border:1px solid #d8cfc6;border-radius:8px;display:block}.body{display:flex;gap:28px;flex-wrap:wrap}.map{flex:none}.side{width:352px;flex:none}.side h2:first-child{margin-top:0}.row{display:flex;gap:12px;align-items:center;margin:5px 0;font-size:17px;line-height:1.25}.row svg{flex:none}.row span{display:block;color:${soft};font-size:15px}.row i{color:#b71c1c}.three{display:flex;gap:40px}.panel h2{font-size:27px;margin:0}.panel p{font-size:18px;color:${soft};margin:4px 0 12px;height:46px}.keys{font-size:19px;display:flex;align-items:center;gap:20px;margin:22px 0 0}.k{display:flex;align-items:center;gap:6px}.keys{position:relative}.walks p{font-size:18px;color:${soft};margin:0 0 18px}table{border-collapse:collapse;margin-top:14px;font-size:19px}td{padding:8px 18px 8px 0;border-top:1px solid #e6e0d8}.n{font-weight:800;font-size:23px;white-space:nowrap}.n em{font-style:normal;color:#a8998d;font-weight:600;margin-right:16px}</style><h1>TITLE</h1><div class="body">${body}</div>` };
}

const { chromium } = createRequire(import.meta.url)(join(execFileSync('npm', ['root', '-g']).toString().trim(), 'playwright'));
const browser = await chromium.launch();
for (const [name, made, more] of [['key-map', keyMap(), ''], ['flow', flow(), ': where everyone walks'], ['walks', walks(), ': how far from home']]) {
  const shown = await browser.newPage({ viewport: { width: made.width + 68, height: 400 } });
  await shown.setContent(made.html.replace('TITLE', esc(title + more)));
  await shown.screenshot({ path: resolve(out, `${name}.png`), fullPage: true });
  console.log(`town-maps: ${resolve(out, `${name}.png`)}`);
}
await browser.close();
writeFileSync(join(out, 'walks.json'), JSON.stringify({ walks: t.walks, loops: t.loops, queenSeen: t.queenSeen, gap: t.gap, lit: t.lit, lanesLit: t.lanesLit, atHome: t.atHome, grown: t.grown, children: t.children, homes: t.homes, work: t.work }, null, 1) + '\n');
