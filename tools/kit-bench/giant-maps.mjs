// The maps of how the giant landing works as a town, for the eye of somebody who reads nothing else: from the facts `giant-town <folder>` (core/Islands) writes, the key map (streets in their order, quarters, squares, water, greens, works, lamps, edge), the flow at dawn, noon and dusk with each way as wide as it is walked, and the walks from every home as a chart beside the town as it was, each a JPG drawn by Chromium. Usage: node tools/kit-bench/giant-maps.mjs <facts folder> <out folder> "<title>" [--before <facts folder>].
import { execFileSync } from 'node:child_process';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';

const args = process.argv.slice(2), cut = args.indexOf('--before');
const [, earlier] = cut < 0 ? [] : args.splice(cut, 2);
const [from, out, title] = args;
if (!title) throw new Error('giant-maps.mjs <facts folder> <out folder> "<title>" [--before <facts folder>]');
const read = (folder) => JSON.parse(readFileSync(join(folder, 'town.json'), 'utf8'));
const t = read(from), was = earlier ? read(earlier) : null;
const ground = `data:image/png;base64,${readFileSync(join(from, 'ground.png')).toString('base64')}`;
mkdirSync(out, { recursive: true });

const ink = '#2b2320', soft = '#6f645d', paper = '#fbf9f5';
const quarters = { 'the hand': ['#8fb7dd', 316, 178], 'the nape and the Fold': ['#b8a893', 212, 250], 'the near girths': ['#a9cf8c', 278, 317], 'the far girths': ['#f2b56b', 352, 317], 'the brow': ['#c9a5dc', 130, 292] };
const wayColours = { Quay: '#8a5a2b', Arm: '#c2185b', Nape: '#c2185b', Climb: '#c2185b', Spine: '#d9763f', Girth: '#8d6b4d', Ledge: '#8d7b6d', Fold: '#5a4a40', Hand: '#b08a55', Door: '#c9beb4' };
const n = (v) => Number(v.toFixed(2)), X = (x) => n(x - t.x0), Y = (z) => n(t.deep - (z - t.z0));
const pts = (line) => line.map(([x, z]) => `${X(x)},${Y(z)}`).join(' ');
const esc = (s) => s.replaceAll('&', '&amp;').replaceAll('<', '&lt;');
const label = (x, z, text, size = 4.6, weight = 600, colour = ink, anchor = 'middle') => `<text x="${X(x)}" y="${Y(z)}" font-size="${size}" font-weight="${weight}" fill="${colour}" text-anchor="${anchor}" class="halo">${esc(text)}</text>`;
const line = (w, colour, wide, more = '') => `<polyline points="${pts(w.line)}" fill="none" stroke="${colour}" stroke-width="${wide}" stroke-linejoin="round" stroke-linecap="round" ${more}/>`;
const round = (colour, inside, r = 4) => (x, y) => `<g transform="translate(${x},${y})"><circle r="${r}" fill="${colour}" stroke="#fff" stroke-width="0.8"/>${inside}</g>`;
const badge = {
  Water: round('#1f6fc4', '<path d="M0,-2.5 C1.8,0 2,1 2,1.2 A2,2 0 0 1 -2,1.2 C-2,1 -1.8,0 0,-2.5Z" fill="#fff"/>'),
  Washing: (x, y) => `<g transform="translate(${x},${y})"><circle r="3.4" fill="#fff" stroke="#1f6fc4" stroke-width="1.1"/><path d="M-2,-0.6 q1,-1.4 2,0 t2,0 M-2,1.2 q1,-1.4 2,0 t2,0" fill="none" stroke="#1f6fc4" stroke-width="0.8"/></g>`,
  Green: round('#2e7d32', '<circle cy="-1.6" r="1" fill="#fff"/><path d="M0,-0.6 V1.2 M-1.8,-0.4 L0,0.2 L1.8,-0.4 M0,1.2 L-1.3,2.9 M0,1.2 L1.3,2.9" stroke="#fff" stroke-width="0.8" fill="none" stroke-linecap="round"/>'),
  Work: (x, y) => `<g transform="translate(${x},${y})"><rect x="-3.7" y="-3.7" width="7.4" height="7.4" rx="1.2" fill="#3b3b45" stroke="#fff" stroke-width="0.8"/><path d="M-2.4,2.4 L1,-1 M-0.6,-2.6 L2.6,0.6 L1.3,1.9 L-1.9,-1.3Z" stroke="#fff" stroke-width="0.9" fill="#fff"/></g>`,
  Watch: round('#b71c1c', '<path d="M-2.8,0 Q0,-2.7 2.8,0 Q0,2.7 -2.8,0Z" fill="#fff"/><circle r="1" fill="#b71c1c"/>'),
  Gate: round('#4a3f7a', '<path d="M-2.1,2.3 V-1 Q0,-3 2.1,-1 V2.3" stroke="#fff" stroke-width="1" fill="none"/>'),
  Garden: round('#c5dfa6', '<path d="M0,1.6 V-0.4 M-1.4,-1 Q0,0.4 1.4,-1" stroke="#33691e" stroke-width="0.6" fill="none"/>', 2.6),
};
const of = (use) => t.places.filter((p) => p.use === use);

const base = () => [`<image href="${ground}" x="0" y="0" width="${t.wide}" height="${t.deep}" preserveAspectRatio="none"/>`];
const houses = (plain) => t.buildings.map((b) => {
  const turn = (-Math.atan2(b.across[1], b.across[0]) * 180) / Math.PI;
  const fill = plain ? (b.lived ? '#9a8d83' : '#5c534d') : b.kit === 'eye-watch hall' ? '#8e1b2a' : b.kit === 'lashed inn' ? '#ffb300' : b.kit === 'ringed blowhole' ? '#1f6fc4' : b.kit === 'lashed flank hut' ? '#6d5b3a' : b.lived ? '#2f7f78' : '#3b3b45';
  return `<rect x="${n(-b.wide / 2)}" y="${n(-b.deep / 2)}" width="${n(b.wide)}" height="${n(b.deep)}" rx="${b.kit === 'ringed blowhole' ? 5 : 1.4}" transform="translate(${X(b.at[0])},${Y(b.at[1])}) rotate(${n(turn)})" fill="${fill}" stroke="#fff" stroke-width="0.4"/>`;
}).join('');
const scale = (x, y) => `<g transform="translate(${x},${y})"><path d="M0,0 H50 M0,-1.5 V1.5 M25,-1 V1 M50,-1.5 V1.5" stroke="${ink}" stroke-width="0.6"/><text x="0" y="-3" font-size="4.6" fill="${ink}">0</text><text x="50" y="-3" font-size="4.6" fill="${ink}" text-anchor="middle">50 m</text></g>`;

function keyMap() {
  const s = base();
  for (const [q, [colour]] of Object.entries(quarters)) s.push(`<g fill="${colour}" opacity="0.62">${t.buildings.filter((b) => b.quarter === q).map((b) => `<circle cx="${X(b.at[0])}" cy="${Y(b.at[1])}" r="${b.wide > 9 ? 17 : 11}"/>`).join('')}</g>`);
  for (const r of t.ropes) s.push(line(r, '#c99a2e', n(Math.max(0.35, r.round * 1.6)), 'opacity="0.7"'));
  s.push(`<circle cx="${X(t.market[0])}" cy="${Y(t.market[1])}" r="${t.marketReach}" fill="#fff3d6" stroke="#c2185b" stroke-width="0.7"/>`);
  for (const p of of('Square')) s.push(`<circle cx="${X(p.at[0])}" cy="${Y(p.at[1])}" r="${p.reach}" fill="#fff3d6" stroke="#c2185b" stroke-width="0.6"/>`);
  for (const p of of('Green')) s.push(`<circle cx="${X(p.at[0])}" cy="${Y(p.at[1])}" r="${p.reach}" fill="#7cc36a" stroke="#2e7d32" stroke-width="0.6"/>`);
  for (const k of ['Door', 'Ledge', 'Fold', 'Girth', 'Hand', 'Spine', 'Climb', 'Nape', 'Arm', 'Quay']) for (const w of t.ways.filter((w) => w.kind === k && w.name !== 'the Palm' && w.name !== 'the forecourt')) s.push(line(w, k === 'Climb' && !w.main ? wayColours.Ledge : wayColours[k], n(k === 'Door' ? 0.7 : 1.7 * w.half)));
  if (t.pipe.length) s.push(`<polyline points="${pts(t.pipe)}" fill="none" stroke="#1f6fc4" stroke-width="1.1" stroke-dasharray="2.4 1.3"/>`);
  s.push(houses(false), t.stalls.map((p) => `<circle cx="${X(p[0])}" cy="${Y(p[1])}" r="1" fill="#7b2d8b"/>`).join(''), t.boats.map((p) => `<circle cx="${X(p[0])}" cy="${Y(p[1])}" r="1" fill="#fff" stroke="${ink}" stroke-width="0.3"/>`).join(''));
  s.push(t.posts.map((p) => `<circle cx="${X(p[0])}" cy="${Y(p[1])}" r="1.05" fill="#ffd54f" stroke="#7a5b00" stroke-width="0.35"/>`).join(''));
  for (const p of t.places.filter((p) => badge[p.use])) s.push(badge[p.use](X(p.at[0]), Y(p.at[1])));
  for (const [q, [, x, z]] of Object.entries(quarters)) s.push(label(x, z, q, 6.4, 800));
  for (const p of t.places.filter((p) => !['Water', 'Garden', 'Washing'].includes(p.use) || p.use === 'Water' && of('Water').length === 1)) s.push(label(p.at[0], p.at[1] + (p.name === 'the Drum' || p.name === "the back's watch" ? 8 : p.name === 'the Shoulder' ? 8 : -(p.use === 'Green' || p.use === 'Square' ? p.reach + 4 : 8)), p.name, 3.8, 700, p.use === 'Square' ? '#8e0e40' : ink));
  s.push(label(t.market[0], t.market[1] + 14.5, 'the market', 5, 800, '#8e0e40'), label(130, 246, 'the brow house', 4.4, 700), label(243, 76, 'the quay', 5, 700), scale(t.wide - 62, t.deep - 8));
  const row = (mark, text, sub = '') => `<div class="row"><svg viewBox="-6 -6 12 12" width="34" height="34">${mark}</svg><div><b>${text}</b>${sub ? `<span>${sub}</span>` : ''}</div></div>`;
  const stroke = (k, w) => `<path d="M-6,2 Q-1,-4 6,-1" stroke="${wayColours[k]}" stroke-width="${w}" fill="none"/>`;
  const need = (u, text, sub) => row(of(u).length ? badge[u](0, 0) : `<g opacity="0.25">${badge[u](0, 0)}</g><path d="M-5,5 L5,-5" stroke="#b71c1c" stroke-width="1.2"/>`, of(u).length ? `${text} (${of(u).length})` : `${text}: <i>none</i>`, sub);
  return page(`<div class="map"><svg viewBox="0 0 ${t.wide} ${t.deep}" width="1560" height="${Math.round((1560 * t.deep) / t.wide)}">${s.join('')}</svg></div>
  <div class="side"><h2>Streets, in their order</h2>
  ${row(stroke('Arm', 4.6), 'The main street', 'the Arm, Nape Way, the Brow Climb: quay to market to hall')}${row(stroke('Spine', 3.8), 'The Spine Walk', 'along the top of the back')}${row(stroke('Girth', 3.4), 'The girths', 'down the flank between two great ropes')}${row(stroke('Ledge', 2), 'Ledges', 'house to house along the flank')}${row(stroke('Fold', 1.5), 'The Fold', 'the narrow way of the poor')}
  <h2>What a town needs</h2>
  ${need('Water', 'Fresh water', t.pipe.length ? 'dashed blue: the line the full skins slide down' : '')}${need('Washing', 'Where clothes are washed')}${need('Green', "Children's greens")}${need('Work', 'Works')}${need('Garden', 'Gardens')}${need('Watch', 'Watches')}${need('Gate', 'Gates at its edge')}${row('<circle r="4" fill="#fff3d6" stroke="#c2185b" stroke-width="0.9"/>', `Squares (${of('Square').length} and the market)`)}${row('<circle r="2.6" fill="#ffd54f" stroke="#7a5b00" stroke-width="0.7"/>', `Street lamps (${t.posts.length})`)}${row('<circle r="2.4" fill="#7b2d8b"/>', `Stalls (${t.stalls.length})`)}
  <h2>Buildings (${t.buildings.length})</h2>
  ${row('<rect x="-3.4" y="-3" width="6.8" height="6" rx="1.4" fill="#2f7f78"/>', `${t.homes} homes`, `${t.grown} grown people, ${t.children} children`)}${row('<rect x="-3.4" y="-3" width="6.8" height="6" rx="1.4" fill="#6d5b3a"/>', 'The huts of the poor')}${row('<rect x="-3.4" y="-3" width="6.8" height="6" rx="1.4" fill="#ffb300"/>', 'The inn')}</div>`, 1950);
}

function flow() {
  const hours = [['Dawn', 'to the water, then to work'], ['Noon', 'home and back, children out, goods to the quay and the market'], ['Dusk', 'everyone to the market, some on to the inn']];
  const most = Math.max(...[t, was].filter(Boolean).flatMap((o) => Object.values(o.feet).flat().map((f) => f[4])));
  const hue = (k) => `hsl(${n(205 + 8 * (k / most))} 75% ${n(62 - 40 * Math.sqrt(k / most))}%)`, thick = (k) => n(0.5 + (9 * k) / most);
  const panels = hours.map(([key, what]) => {
    const s = base();
    for (const w of t.ways.filter((w) => w.kind !== 'Door')) s.push(line(w, '#d8cfc6', n(1.6 * w.half)));
    s.push(houses(true));
    for (const [a, b, c, d, k] of [...t.feet[key]].sort((p, q) => p[4] - q[4])) s.push(`<line x1="${X(a)}" y1="${Y(b)}" x2="${X(c)}" y2="${Y(d)}" stroke="${hue(k)}" stroke-width="${thick(k)}" stroke-linecap="round"/>`);
    const uses = { Dawn: ['Water', 'Work'], Noon: ['Green', 'Work'], Dusk: [] }[key];
    for (const p of t.places.filter((p) => uses.includes(p.use))) s.push(badge[p.use](X(p.at[0]), Y(p.at[1])));
    s.push(label(t.market[0], t.market[1] + 13, 'market', 8, 800, '#8e0e40'), label(262, 84, 'quay', 8, 800));
    return `<div class="panel"><h2>${key}</h2><p>${what}</p><svg viewBox="0 0 ${t.wide} ${t.deep}" width="800" height="${Math.round((800 * t.deep) / t.wide)}">${s.join('')}</svg></div>`;
  });
  const key = [5, 25, 50, 100, 150].filter((k) => k <= most).map((k) => `<span class="k"><svg viewBox="0 -6 20 12" width="52" height="31"><line x1="2" x2="18" y1="0" y2="0" stroke-linecap="round" stroke="${hue(k)}" stroke-width="${thick(k)}"/></svg>${k} walks</span>`).join('');
  return page(`<div class="three">${panels.join('')}</div><p class="keys">Each way is drawn as wide as it is walked: ${key}</p>`, 2480);
}

function walks() {
  const rows = [['Water', 'to fresh water', 100], ['Green', "to a children's green", 0], ['Market', 'to the market', 0], ['Work', 'to work', 0], ['Landing', 'to the landing', 0]];
  const sets = was ? [[was, 'before', '#a8998d'], [t, 'now', '#2a78d6']] : [[t, '', '#2a78d6']], most = 350, px = (v) => 330 + (v / most) * 1000;
  let y = 60;
  const s = [0, 50, 100, 150, 200, 250, 300, 350].map((v) => `<line x1="${px(v)}" x2="${px(v)}" y1="40" y2="${60 + rows.length * (sets.length * 44 + 26)}" stroke="#e6e0d8"/><text x="${px(v)}" y="30" text-anchor="middle" font-size="18" fill="${soft}">${v} m</text>`);
  for (const [key, text, bar] of rows) {
    const top = y;
    for (const [o, when, colour] of sets) {
      const w = o.walks.find((k) => k.walk === key), mid = y + 20;
      if (when) s.push(`<text x="316" y="${mid + 6}" text-anchor="end" font-size="17" fill="${soft}">${when}</text>`);
      s.push(`<line x1="${px(w.median)}" x2="${px(w.worst)}" y1="${mid}" y2="${mid}" stroke="${colour}" stroke-width="3" opacity="0.6"/><circle cx="${px(w.median)}" cy="${mid}" r="10" fill="${colour}"/><circle cx="${px(w.worst)}" cy="${mid}" r="7" fill="${paper}" stroke="${colour}" stroke-width="3"/><text x="${px(w.median) - 17}" y="${mid + 6}" font-size="18" font-weight="700" text-anchor="end" fill="${ink}" class="halo2">${Math.round(w.median)}</text><text x="${px(w.worst) + 14}" y="${mid + 6}" font-size="18" fill="${ink}" class="halo2">${Math.round(w.worst)}</text>`);
      y += 44;
    }
    s.push(`<text x="0" y="${(top + y) / 2 + 2}" font-size="20" font-weight="700" fill="${ink}">${esc(text)}</text>`);
    if (bar) s.push(`<line x1="${px(bar)}" x2="${px(bar)}" y1="${top - 6}" y2="${y + 2}" stroke="#b71c1c" stroke-width="2.5" stroke-dasharray="7 5"/>`);
    y += 26;
  }
  const f = (o) => [`${Math.round(o.loops * 100)}%`, `${Math.round(o.browSeen * 100)}%`, `${Math.round(o.gap)} m`, `${Math.round(o.lit * 100)}%`, `${o.atHome} of ${o.grown}`], said = ['of the ways lie on a loop, not a dead end', 'of the places on the ways see the hall on the brow', 'the longest walk between lamps on the main street', 'of the main street is lit at night', 'grown people work at home (under a third wanted)'];
  return page(`<div class="walks"><p>From every door, along the ways. A filled dot is the middle home, an open dot the farthest; the red line is the 100 m a home should carry its water.</p><svg viewBox="0 0 1500 ${y}" width="1500" height="${y}">${s.join('')}</svg><table>${said.map((text, i) => `<tr><td class="n">${was ? `<em>${f(was)[i]}</em> ` : ''}${f(t)[i]}</td><td>${text}</td></tr>`).join('')}</table></div>`, 1560);
}

function page(body, width) {
  return { width, html: `<!doctype html><meta charset="utf-8"><style>*{box-sizing:border-box}body{margin:0;padding:34px;background:${paper};color:${ink};font-family:"DejaVu Sans","Liberation Sans",Arial,sans-serif;width:${width + 68}px}h1{font-size:34px;margin:0 0 18px}h2{font-size:21px;margin:20px 0 8px}.halo{paint-order:stroke;stroke:#fffdf8;stroke-width:1.3px;stroke-linejoin:round}.halo2{paint-order:stroke;stroke:${paper};stroke-width:6px}.map svg,.panel svg{border:1px solid #d8cfc6;border-radius:8px;display:block}.body{display:flex;gap:28px;flex-wrap:wrap}.side{width:352px}.side h2:first-child{margin-top:0}.row{display:flex;gap:12px;align-items:center;margin:5px 0;font-size:17px;line-height:1.25}.row svg{flex:none}.row span{display:block;color:${soft};font-size:15px}.row i{color:#b71c1c}.three{display:flex;gap:40px}.panel h2{font-size:27px;margin:0}.panel p{font-size:18px;color:${soft};margin:4px 0 12px}.keys{font-size:19px;display:flex;align-items:center;gap:20px;margin:22px 0 0}.k{display:flex;align-items:center;gap:6px}.walks p{font-size:18px;color:${soft};margin:0 0 18px}table{border-collapse:collapse;margin-top:14px;font-size:19px}td{padding:8px 18px 8px 0;border-top:1px solid #e6e0d8}.n{font-weight:800;font-size:23px;white-space:nowrap}.n em{font-style:normal;color:#a8998d;font-weight:600;margin-right:16px}</style><h1>TITLE</h1><div class="body">${body}</div>` };
}

const { chromium } = createRequire(import.meta.url)('playwright');
const browser = await chromium.launch();
for (const [name, made, more] of [['key-map', keyMap(), ''], ['flow', flow(), ': where everyone walks'], ['walks', walks(), ': how far from home']]) {
  const shown = await browser.newPage({ viewport: { width: made.width + 68, height: 400 } });
  await shown.setContent(made.html.replace('TITLE', esc(title + more)));
  await shown.screenshot({ path: resolve(out, `${name}.jpg`), type: 'jpeg', quality: 88, fullPage: true });
  console.log(`giant-maps: ${resolve(out, `${name}.jpg`)}`);
}
await browser.close();
writeFileSync(join(out, 'walks.json'), JSON.stringify({ walks: t.walks, loops: t.loops, browSeen: t.browSeen, gap: t.gap, lit: t.lit, lanesLit: t.lanesLit, atHome: t.atHome, grown: t.grown, children: t.children, homes: t.homes }, null, 1) + '\n');
