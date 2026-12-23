// The great storm from the side, for a painter: true to scale (a pixel is 12 m both ways) as it stands when its eye is over the village, so read left to right it is also the storm's hours there; the wind, the rain, the light and the roar of each hour under it (story.json's hours, from StormShape), and five small scenes from the beach. Usage: node draw-side.mjs <folder the program wrote> <out.png>.
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { join, resolve } from 'node:path';

const [folder, out] = process.argv.slice(2);
const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
const s = JSON.parse(readFileSync(join(resolve(folder, 'drawn'), 'story.json'), 'utf8'));
const W = 1860, from = -390, to = 1470, metre = 1 / 12, sea = 1090, X = (t) => ((t - from) / (to - from)) * W, Y = (m) => sea - m * metre;
let seed = 7;
const u = () => ((seed = (seed * 16807) % 2147483647) / 2147483647);
const [eyeFrom, eyeTo] = s.eye, middle = (eyeFrom + eyeTo) / 2;
const blob = (x, y, r, fill, o = 1) => `<ellipse cx="${x.toFixed(1)}" cy="${y.toFixed(1)}" rx="${r.toFixed(1)}" ry="${(r * 0.72).toFixed(1)}" fill="${fill}" opacity="${o}"/>`;
const mix = (a, b, k) => `rgb(${a.map((v, i) => Math.round(v + (b[i] - v) * Math.max(0, Math.min(1, k)))).join(',')})`;
const dark = [44, 52, 62], grey = [104, 116, 126], pale = [226, 230, 230];

function top(t) {
  if (t < 0) return 0;
  const nearEye = Math.min(Math.abs(t - eyeFrom), Math.abs(t - eyeTo));
  if (t > eyeFrom - 10 && t < eyeTo + 10) return 0;
  const tower = 10300 + 500 * Math.exp(-((nearEye / 90) ** 2));
  if (t < 60) return 5200 + (tower - 5200) * (t / 60) ** 0.6;
  if (t <= s.second) return tower;
  return 10300 - (10300 - 3000) * ((t - s.second) / (s.over - s.second)) ** 0.8;
}

function clouds() {
  let back = '', body = '', lit = '';
  for (let t = 0; t <= s.over + 20; t += 7) {
    const high = top(t);
    if (!high) continue;
    for (let m = 1500; m < high; m += 330) {
      const k = (m - 1500) / 9500, slope = t < middle ? (m / 11000) * 34 * Math.exp(-((t - eyeFrom) ** 2) / 9000) : -(m / 11000) * 34 * Math.exp(-((t - eyeTo) ** 2) / 9000);
      const x = X(t - slope) + (u() - 0.5) * 18, y = Y(m) + (u() - 0.5) * 18;
      body += blob(x, y, 26 + u() * 16, mix(dark, grey, k * 1.1 + u() * 0.16), 0.75);
    }
  }
  for (let t = 0; t <= s.over; t += 5) {
    const high = top(t);
    if (!high) continue;
    const slope = t < middle ? 34 * Math.exp(-((t - eyeFrom) ** 2) / 9000) : -34 * Math.exp(-((t - eyeTo) ** 2) / 9000);
    lit += blob(X(t - slope) + (u() - 0.5) * 14, Y(high) + u() * 34, 18 + u() * 16, mix(grey, pale, 0.55 + u() * 0.45), 0.8);
  }
  for (let t = -380; t < s.over + 100; t += 9) {
    if (t > eyeFrom - 45 && t < eyeTo + 45) continue;
    const out_ = t < 0 ? -t / 380 : t > s.second ? (t - s.second) / 520 : 0;
    if (out_ > 1) continue;
    back += blob(X(t), Y(10700 - out_ * 500 + u() * 420), 30 + u() * 22, mix(grey, pale, 0.6 + 0.4 * u()), 0.5 * (1 - out_ * 0.8));
  }
  return { back, body, lit };
}

function rain() {
  let r = '';
  for (const [t, blow, wet] of s.hours) {
    if (wet <= 0.02) continue;
    const away = t < middle ? -1 : 1;
    for (let k = 0; k < 9; k++) {
      const x = X(t + u() * 10), lean = away * (18 + 100 * blow) * (0.8 + 0.4 * u()), y = Y(1700) + u() * 30;
      r += `<path d="M${x.toFixed(1)} ${y.toFixed(1)}L${(x + lean * 0.6).toFixed(1)} ${sea}" stroke="#c9d6dd" stroke-width="${(0.6 + wet).toFixed(2)}" opacity="${(0.5 * wet).toFixed(2)}"/>`;
    }
  }
  return r;
}

function wall(t, away) {
  let w = '';
  for (let k = 0; k < 70; k++) w += blob(X(t) + away * (u() - 0.25) * 26, Y(u() * 1500), 9 + u() * 12, mix(dark, grey, u() * 0.5), 0.55);
  for (let k = 0; k < 26; k++) w += blob(X(t) - away * (u() * 26 - 6), sea - 3 - u() * 11, 4 + u() * 8, '#f4f8f8', 0.85);
  return w;
}

const island = () => {
  const home = X(middle), px = metre, pts = [[-60, 0], [0, 4], [60, 8], [110, 24], [170, 12], [420, 60], [700, 190], [980, 314], [1180, 230], [1450, 60], [1660, 0]];
  return `<path d="M${pts.map(([d, m]) => `${(home - d * px).toFixed(1)} ${(Y(m)).toFixed(1)}`).join('L')}Z" fill="#33402d"/><path d="M${home - 4} ${Y(8)}v-13" stroke="#fff" stroke-width="2"/>`;
};

const call = (x, y, words, tx = x, ty = y, anchor = 'start') => `<path d="M${x + 40} ${y + words.length * 10.5 + 4}L${tx} ${ty}" stroke="#fff" stroke-width="1.6"/><circle cx="${tx}" cy="${ty}" r="3.4" fill="#fff"/>${words.map((w, i) => `<text x="${x + (anchor === 'start' ? 6 : -6)}" y="${y + i * 21 - (words.length - 1) * 10 + 5}" text-anchor="${anchor}" class="w">${w}</text>`).join('')}`;
const arrow = (x, y, long, words) => `<path d="M${x} ${y}h${long}m${long > 0 ? -16 : 16} -9l${long > 0 ? 16 : -16} 9l${long > 0 ? -16 : 16} 9" fill="none" stroke="#ffd36b" stroke-width="5" stroke-linejoin="round"/><text x="${x + long / 2}" y="${y - 14}" text-anchor="middle" class="gold">${words}</text>`;

function side() {
  const c = clouds();
  const cut = (a, b) => (a + b) / 2;
  return `<svg width="${W}" height="1160"><defs>
  <linearGradient id="sky" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#3f6d94"/><stop offset=".7" stop-color="#8fb0c0"/><stop offset="1" stop-color="#c8cdbf"/></linearGradient>
  <linearGradient id="beam" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff4cf" stop-opacity="0"/><stop offset=".35" stop-color="#fff4cf" stop-opacity=".3"/><stop offset="1" stop-color="#fff4cf" stop-opacity=".5"/></linearGradient>
  <filter id="soft"><feGaussianBlur stdDeviation="5"/></filter><filter id="soft2"><feGaussianBlur stdDeviation="2.2"/></filter></defs>
  <rect width="${W}" height="1160" fill="url(#sky)"/>
  <g filter="url(#soft)">${c.back}</g>
  <path d="M${X(eyeFrom + 5)} 60L${X(eyeTo - 5)} 60L${X(eyeTo - 5)} ${sea}L${X(eyeFrom + 5)} ${sea}Z" fill="url(#beam)" filter="url(#soft)"/>
  <g filter="url(#soft)">${c.body}</g><g filter="url(#soft2)">${c.lit}</g>${rain()}
  <g filter="url(#soft2)">${wall(0, -1)}${wall(eyeTo + 25, 1)}</g>
  ${island()}
  <path d="M0 ${sea}H${W}V1160H0Z" fill="#28465a"/><path d="M${X(eyeFrom)} ${sea}H${X(eyeTo)}V1160H${X(eyeFrom)}Z" fill="#4c86a0"/>
  <text x="${X(middle)}" y="${sea + 27}" text-anchor="middle" class="w">the village, under the eye</text><text x="${X(middle)}" y="${sea + 48}" text-anchor="middle" class="w small">island 1.7 km long, 314 m high</text>
  ${arrow(X(cut(0, eyeFrom)) + 70, Y(620), -150, 'the wind off the sea, 36 m/s')}${arrow(X(cut(eyeTo, s.second)) - 40, Y(620), 130, 'the wind back')}
  ${arrow(190, 60, -130, 'the storm travels, 10 m/s')}
  ${call(20, Y(4300), ['The wall: a dark curtain from', 'the cloud to the sea, 1.5 km tall,', 'white water along its foot.', 'A line on the sea from 6 km off;', 'whole at 3 km, five minutes away.'], X(0) - 6, Y(900))}
  ${call(X(130), Y(6900), ['The height: black under it.', 'Rain level with the ground,', 'thicker in each great push.'], X(200), Y(1900))}
  ${call(X(middle) - 58, Y(8100), ['The eye:', '1.8 km wide,', 'open sky,', 'sun straight', 'down, a ring', 'of cloud', '11 km tall'], X(middle), Y(5200))}
  ${call(X(eyeTo + 90), Y(6900), ['The second wall:', 'as hard as the first,', 'over the hill'], X(eyeTo + 25), Y(1000))}
  ${call(X(1010), Y(3900), ['The tail: the cloud lowers and', 'breaks, the wind eases first,', 'soft rain outlasts it'], X(1130), Y(1500))}
  <text x="${W - 14}" y="30" text-anchor="end" class="w small">tops 10 to 11 km; cloud base 1.5 km; true to scale, no stretch</text></svg>`;
}

function strip() {
  const h = 330, rows = [['wind', 1, '#1c2b33'], ['rain', 2, '#4b7fa6'], ['light', 3, '#d99a1c'], ['roar', 4, '#a2402d']], each = 66;
  const spans = [[0, s.rise, 'the wall, and the rise'], [s.rise, eyeFrom, 'the height: three pushes'], [eyeFrom, eyeTo, 'the eye'], [eyeTo, s.second, 'the second height: two'], [s.second, s.over, 'the tail']];
  const bands = spans.map(([a, b, w], i) => `<rect x="${X(a)}" y="0" width="${X(b) - X(a)}" height="${rows.length * each + 26}" fill="${i === 2 ? '#cfe8f2' : i % 2 ? '#e4dfd2' : '#ece8dd'}"/><text x="${(X(a) + X(b)) / 2}" y="18" text-anchor="middle" class="b">${w}</text>`).join('');
  const lines = rows.map(([name, col, ink], i) => {
    const y0 = 26 + (i + 1) * each - 6;
    const d = s.hours.filter((q) => q[0] >= from).map((q, k) => `${k ? 'L' : 'M'}${X(q[0]).toFixed(1)} ${(y0 - (name === 'light' ? (q[0] < 0 ? 0.55 + 0.3 * Math.max(0, -q[0] / 300) : Math.max(q[3], q[0] > s.second ? 0.75 * ((q[0] - s.second) / (s.over - s.second)) ** 1.6 : 0.06)) : q[col]) * (each - 14)).toFixed(1)}`).join('');
    return `<path d="${d}L${X(1500)} ${y0}L${X(-300)} ${y0}Z" fill="${ink}" opacity=".18"/><path d="${d}" fill="none" stroke="${ink}" stroke-width="3"/><text x="10" y="${y0 - 14}" class="b" style="fill:${ink}">${name}</text>`;
  }).join('');
  const ticks = [-5, 0, 3, 5, 8, 11, 15, 22].map((m) => `<text x="${X(m * 60)}" y="${h - 14}" text-anchor="middle">${m < 0 ? `${-m} min before` : m === 0 ? 'the wall strikes' : `${m} min`}</text>`).join('');
  return `<svg width="${W}" height="${h}">${bands}${lines}${ticks}</svg>`;
}

function scene(i) {
  const w = 356, h = 236, y = 158;
  const skies = [['#5c6f7e', '#b9b9a4'], ['#20262d', '#3a444c'], ['#5fa3cf', '#e9efe6'], ['#2b323a', '#5a6468'], ['#87939a', '#d9d6c6']][i], seas = ['#3d5d6b', '#4a5558', '#5b9fb4', '#444f55', '#7d949b'][i];
  const lean = [-6, -46, 0, 44, 10][i];
  let g = '';
  if (i === 0) {
    g += `<path d="M0 34Q${w / 2} 8 ${w} 34V${y}H0Z" fill="#262e37"/>`;
    for (let k = 0; k < 46; k++) g += `<path d="M${u() * w} 40v${y - 40}" stroke="#4e5b66" stroke-width="${1 + u() * 5}" opacity=".5"/>`;
    for (let k = 0; k < 60; k++) g += blob(u() * w, y - 2 - u() * 7, 4 + u() * 9, '#f4f8f8', 0.9);
  }
  if (i === 2) {
    for (let k = 0; k < 90; k++) { const x = u() * w, e = Math.abs(x / w - 0.5) * 2; g += blob(x, y - 22 - u() * (34 + 76 * e * e), 13 + u() * 15, mix(grey, pale, 0.35 + 0.65 * u()), 0.9); }
    g += `<rect y="${y - 14}" width="${w}" height="14" fill="#59656e"/>`;
  }
  if (i === 4) for (let k = 0; k < 40; k++) g += blob(u() * w, 14 + u() * 70, 22 + u() * 26, mix(grey, pale, 0.4 + 0.4 * u()), 0.55);
  let fore = `<path d="M0 ${h}V${y + 34}Q${w * 0.5} ${y + 22} ${w} ${y + 44}V${h}Z" fill="${['#8b8468', '#4a4a42', '#c9bd8f', '#4d4d45', '#8f8a74'][i]}"/>`;
  const palm = (x, tall, down) => down ? `<path d="M${x} ${y + 52}l${down * tall} -7" stroke="#2c241b" stroke-width="5"/>` : `<path d="M${x} ${y + 48}q${lean * 0.2} ${-tall * 0.6} ${lean} ${-tall}" stroke="#2c241b" stroke-width="5" fill="none"/>${[-70, -35, 0, 35, 70, 110, -110].map((a) => { const swept = i === 1 ? 180 + a * 0.22 : i === 3 ? a * 0.22 : a - 90, r = (swept * Math.PI) / 180; return `<path d="M${x + lean} ${y + 48 - tall}q${Math.cos(r) * 16} ${Math.sin(r) * 16 - 5} ${Math.cos(r) * 34} ${Math.sin(r) * 34 + 9}" stroke="#24401f" stroke-width="5" fill="none"/>`; }).join('')}`;
  fore += palm(70, 92) + (i < 2 ? palm(300, 80) : palm(300, 80, -1)) + (i > 2 ? palm(210, 62, 1) : '');
  if (i > 0) fore += `<path d="M150 ${y + 44}v-26M196 ${y + 44}v-26M146 ${y + 20}h54" stroke="#2c241b" stroke-width="4"/>${i === 1 ? `<path d="M142 ${y + 20}l30 -24l32 24z" fill="#7d6a3f"/>` : `<path d="M150 ${y + 18}l22 -18l24 18" stroke="#2c241b" stroke-width="3" fill="none"/>`}`;
  const drops = [40, 260, 0, 260, 90][i], run = [-14, -46, 0, 46, 5][i], fall = [12, 9, 0, 9, 18][i];
  for (let k = 0; k < drops; k++) { const x = u() * w, r = u() * h; fore += `<path d="M${x.toFixed(0)} ${r.toFixed(0)}l${run} ${fall}" stroke="#dde6ea" stroke-width="1.3" opacity=".5"/>`; }
  if (i === 2) fore += `<path d="M120 0L236 0L300 ${h}L60 ${h}Z" fill="#fff4cf" opacity=".3"/>`;
  return `<svg width="${w}" height="${h}"><defs><linearGradient id="k${i}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="${skies[0]}"/><stop offset="1" stop-color="${skies[1]}"/></linearGradient></defs><rect width="${w}" height="${y}" fill="url(#k${i})"/>${g}<rect y="${y}" width="${w}" height="${h - y}" fill="${seas}"/>${fore}</svg>`;
}

const notes = [
  ['1. The wall', 'Seaward from the beach, a minute before. A dark cliff the width of the horizon, white at its foot, the light behind you still yellow. Colours: slate, bone white, sick yellow.', 'You hear one low note that only grows.'],
  ['2. The height', 'Nearly night at noon. Rain runs sideways, inland. Palm heads all swept one way. In a push the far palms vanish; in a lull they come back.', 'You hear nothing but roar, higher before each push.'],
  ['3. The eye', 'Washed blue overhead, hot white light, a ring of cloud on every side. The sea still heaves and breaks with no wind. Half the thatch is gone. Everything drips.', 'You hear water, and someone calling.'],
  ['4. The second wall', 'From behind you, over the hill. The same dark, but the rain and the palms now go out to sea. What leaned goes over.', 'You hear the hill roar a minute before you feel it.'],
  ['5. The tail', 'The cloud lifts and tears, pearl grey, a pale line at the horizon. The rain falls straight. Wreckage lies both ways.', 'You hear rain, then drips, then the surf.'],
];

const html = `<!doctype html><meta charset="utf-8"><style>
*{box-sizing:border-box}body{margin:0;width:${W + 80}px;padding:34px 40px 28px;background:#f6f4ee;color:#1c2b33;font:17px/1.42 "Liberation Sans",Arial,sans-serif}
h1{font-size:40px;line-height:1.1;margin:0 0 8px;letter-spacing:-.5px}header p{font-size:20px;margin:0 0 16px;max-width:1650px}svg{display:block}
text{font:15px "Liberation Sans",Arial,sans-serif;fill:#1c2b33}.w{fill:#fff;font-size:17px;font-weight:700;paint-order:stroke;stroke:#1d2730;stroke-width:4px}.small{font-size:14px;font-weight:400}.gold{fill:#ffd36b;font-size:17px;font-weight:700;paint-order:stroke;stroke:#1d2730;stroke-width:4px}.b{font-weight:700}
.five{display:grid;grid-template-columns:repeat(5,356px);gap:20px;margin-top:14px}h2{font-size:21px;margin:10px 0 4px}.five p{margin:0 0 6px;font-size:16px}.five p+p{color:#a2402d}
</style><header><h1>The great storm from the side</h1><p>As it stands at the moment its eye is over the village. It travels to the left, so everything right of the village is still to come: read from left to right, it is also the storm's 22 minutes there.</p></header>
${side()}${strip()}<div class="five">${notes.map(([t, p, q], i) => `<div>${scene(i)}<h2>${t}</h2><p>${p}</p><p>${q}</p></div>`).join('')}</div>`;

const browser = await chromium.launch();
const page = await browser.newPage({ viewport: { width: W + 80, height: 1000 }, deviceScaleFactor: 2 });
await page.setContent(html);
await page.screenshot({ path: out, fullPage: true });
await browser.close();
