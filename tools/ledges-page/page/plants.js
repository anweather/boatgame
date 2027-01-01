const seeded = (seed) => { let s = seed >>> 0; return () => { s = (s + 0x6D2B79F5) >>> 0; let t = Math.imul(s ^ (s >>> 15), 1 | s); t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t; return ((t ^ (t >>> 14)) >>> 0) / 4294967296; }; };

function painted(wide, high, draw) {
  const c = document.createElement('canvas');
  [c.width, c.height] = [wide, high];
  draw(c.getContext('2d'));
  return c;
}

function leaf(g, x, y, size, turn, colour, vein) {
  g.save();
  g.translate(x, y);
  g.rotate(turn);
  g.scale(size, size);
  g.beginPath();
  g.moveTo(0, -1);
  g.bezierCurveTo(0.42, -0.72, 0.62, -0.1, 0.34, 0.5);
  g.quadraticCurveTo(0.18, 0.86, 0, 1);
  g.quadraticCurveTo(-0.18, 0.86, -0.34, 0.5);
  g.bezierCurveTo(-0.62, -0.1, -0.42, -0.72, 0, -1);
  g.fillStyle = colour;
  g.fill();
  g.strokeStyle = vein;
  g.lineWidth = 0.045;
  g.beginPath();
  g.moveTo(0, -0.95);
  g.lineTo(0, 1.25);
  for (let k = -2; k < 3; k++) for (const s of [-1, 1]) { g.moveTo(0, k * 0.26 + 0.12); g.lineTo(s * 0.34, k * 0.26 - 0.12); }
  g.stroke();
  g.restore();
}

function oak(g, x, y, size, turn, colour, vein) {
  g.save();
  g.translate(x, y);
  g.rotate(turn);
  g.scale(size, size);
  g.beginPath();
  g.moveTo(0, -1);
  for (const s of [1, -1]) {
    const w = [0.34, 0.16, 0.56, 0.22, 0.48, 0.14, 0.2, 0], h = [-0.72, -0.5, -0.24, -0.02, 0.26, 0.46, 0.68, 1], order = s > 0 ? w.map((_, k) => k) : w.map((_, k) => 7 - k);
    for (const k of order) g.quadraticCurveTo(s * w[k] * 1.12, h[k] - s * 0.1, s * w[k], h[k]);
  }
  g.closePath();
  g.fillStyle = colour;
  g.fill();
  g.strokeStyle = vein;
  g.lineWidth = 0.05;
  g.beginPath();
  g.moveTo(0, -0.9);
  g.lineTo(0, 1.25);
  g.stroke();
  g.restore();
}

const sprays = (seed, tones) => painted(512, 512, (g) => {
  const r = seeded(seed);
  g.lineCap = 'round';
  for (let b = 0; b < 9; b++) {
    const a = r() * 6.28, far = 120 + 110 * r(), bend = (r() - 0.5) * 1.2;
    g.strokeStyle = '#3a2f22';
    g.lineWidth = 3;
    g.beginPath();
    g.moveTo(256, 256);
    g.quadraticCurveTo(256 + Math.cos(a + bend) * far * 0.5, 256 + Math.sin(a + bend) * far * 0.5, 256 + Math.cos(a) * far, 256 + Math.sin(a) * far);
    g.stroke();
    for (let k = 0; k < 15; k++) {
      const t = 0.2 + 0.8 * r(), x = 256 + Math.cos(a) * far * t + (r() - 0.5) * 70, y = 256 + Math.sin(a) * far * t + (r() - 0.5) * 70, tone = tones[Math.floor(r() * tones.length)];
      leaf(g, x, y, 17 + 10 * r(), a + 1.57 + (r() - 0.5) * 2.2, tone, 'rgba(210,225,140,0.35)');
    }
  }
});

const frond = () => painted(512, 256, (g) => {
  const r = seeded(5);
  g.strokeStyle = '#6d7a34';
  g.lineWidth = 4;
  g.beginPath();
  g.moveTo(0, 128);
  g.lineTo(505, 128);
  g.stroke();
  for (let k = 0; k < 34; k++) {
    const u = k / 34, x = 26 + u * 474, long = 118 * Math.sin(Math.min(1, (u + 0.12) * 1.9) * 1.57) * Math.pow(1 - u, 0.62) + 3;
    for (const s of [-1, 1]) {
      const tone = `hsl(${78 + r() * 18}, ${34 + r() * 14}%, ${20 + r() * 12}%)`;
      g.fillStyle = tone;
      for (let m = 0; m < 11; m++) {
        const v = m / 11, w = (1 - v) * 7.5 + 1.8, px = x + v * long * 0.34, py = 128 + s * v * long;
        g.beginPath();
        g.ellipse(px, py, w, long / 16 + 1.6, s * 0.35, 0, 6.3);
        g.fill();
      }
    }
  }
});

const Fallen = ['#7a4a2a', '#8a5a34', '#6a4430', '#94683c', '#5c4034', '#a07a4a', '#7f5038', '#5a3626', '#866a50', '#a8703a'];

const litter = () => painted(1024, 1024, (g) => {
  const r = seeded(11);
  g.fillStyle = '#4a3429';
  g.fillRect(0, 0, 1024, 1024);
  for (let k = 0; k < 2600; k++) {
    const x = r() * 1024, y = r() * 1024, size = 13 + 15 * r(), turn = r() * 6.28, dark = k < 1500 ? 0.62 : 1, tone = Fallen[Math.floor(r() * 10)], how = r() < 0.55 ? leaf : oak;
    for (const dx of [-1024, 0, 1024]) for (const dy of [-1024, 0, 1024]) {
      if (x + dx < -40 || x + dx > 1064 || y + dy < -40 || y + dy > 1064) continue;
      g.globalAlpha = 0.5;
      how(g, x + dx + 3, y + dy + 4, size * 1.05, turn, '#1c120c', 'rgba(0,0,0,0)');
      g.globalAlpha = 1;
      how(g, x + dx, y + dy, size, turn, tone, 'rgba(225,190,140,0.3)');
      if (dark < 1) { g.globalAlpha = 0.45; how(g, x + dx, y + dy, size, turn, '#20150f', 'rgba(0,0,0,0)'); g.globalAlpha = 1; }
    }
  }
  g.strokeStyle = '#3a2a20';
  for (let k = 0; k < 90; k++) { const x = r() * 960 + 30, y = r() * 960 + 30, a = r() * 6.28, l = 12 + 40 * r(); g.lineWidth = 1.5 + 2 * r(); g.beginPath(); g.moveTo(x, y); g.lineTo(x + Math.cos(a) * l * 0.6, y + Math.sin(a) * l * 0.6); g.stroke(); }
});

const deadLeaves = () => painted(512, 256, (g) => {
  for (let k = 0; k < 8; k++) (k % 2 ? oak : leaf)(g, 64 + (k % 4) * 128, 64 + Math.floor(k / 4) * 128, 52, 0, Fallen[k], 'rgba(60,35,20,0.6)');
});

function trunk(seed, high, thick) {
  const r = seeded(seed), at = [], up = [], on = [], tris = [], Round = 11, leans = [(r() - 0.5) * 0.05, (r() - 0.5) * 0.05];
  const tube = (line, wide, round, flares) => {
    const first = at.length / 3;
    line.forEach((p, i) => {
      const n = line[Math.min(i + 1, line.length - 1)].map((v, a) => v - line[Math.max(i - 1, 0)][a]), l = norm(n), s = norm(cross(Math.abs(l[1]) > 0.8 ? [1, 0, 0] : [0, 1, 0], l)), u = cross(l, s);
      for (let j = 0; j <= round; j++) {
        const a = j / round * 6.2832, w = wide[i] * (1 + (flares ? 0.5 * Math.pow(Math.max(0, 1 - p[1] / 1.5), 2) * (1.1 + Math.sin(a * 5 + seed)) : 0) + 0.06 * Math.sin(a * 3 + p[1])), d = [0, 1, 2].map((k) => s[k] * Math.cos(a) + u[k] * Math.sin(a));
        at.push(...p.map((v, k) => v + d[k] * w));
        up.push(...d);
        on.push(j / round * Math.max(1, Math.round(wide[0] * 6)), p[1]);
      }
    });
    for (let i = 0; i + 1 < line.length; i++) for (let j = 0; j < round; j++) { const a = first + i * (round + 1) + j, c = a + round + 1; tris.push(a, a + 1, c, a + 1, c + 1, c); }
  };
  const line = [-0.5, 0.15, 0.5, 1.2, 3, 7, 12, high].map((y) => [leans[0] * y + 0.12 * Math.sin(y * 0.3 + seed), y, leans[1] * y + 0.12 * Math.cos(y * 0.27 + seed)]);
  tube(line, line.map((p) => thick * Math.pow(1 - Math.max(p[1], 0) / high, 0.62) + 0.03), Round, true);
  const ends = [];
  for (let b = 0; b < 13; b++) {
    const y = high * (0.36 + 0.6 * (b + r()) / 13), a = b * 2.4 + r(), far = (1.02 - y / high) * high * 0.36 + 0.8, from = [leans[0] * y, y, leans[1] * y], rise = far * (0.25 + 0.4 * r()), pts = [0, 0.35, 0.7, 1].map((t) => [from[0] + Math.cos(a + t * 0.3) * far * t, y + rise * t * (1.3 - 0.4 * t), from[2] + Math.sin(a + t * 0.3) * far * t]);
    tube(pts, pts.map((_, i) => thick * 0.22 * (1 - i * 0.27) * (1.2 - y / high)), 5, false);
    ends.push(...pts.slice(1));
  }
  return { at, up, on, tris, ends, high };
}

function cards(places, size, seed, middle) {
  const r = seeded(seed), at = [], up = [], on = [], tris = [];
  for (const p of places) {
    const a = r() * 6.28, tilt = (r() - 0.5) * 1.5, w = size * (0.75 + 0.5 * r()), s = [Math.cos(a), 0.15 * (r() - 0.5), Math.sin(a)], u = [-Math.sin(a) * Math.cos(tilt), Math.sin(tilt) * 0.9 + 0.1, Math.cos(a) * Math.cos(tilt)], first = at.length / 3, out = norm([p[0] - middle[0], (p[1] - middle[1]) * 0.9 + 1.5, p[2] - middle[2]]);
    for (const [x, y] of [[-1, -1], [1, -1], [1, 1], [-1, 1]]) {
      at.push(...[0, 1, 2].map((k) => p[k] + (s[k] * x + u[k] * y) * w * 0.5));
      up.push(...out);
      on.push(x * 0.5 + 0.5, y * 0.5 + 0.5);
    }
    tris.push(first, first + 1, first + 2, first, first + 2, first + 3);
  }
  return { at, up, on, tris };
}

function tree(seed, high, thick, size) {
  const wood = trunk(seed, high, thick), r = seeded(seed + 9), places = [];
  for (const e of wood.ends) for (let k = 0; k < 3; k++) places.push(e.map((v, a) => v + (r() - 0.5) * (a === 1 ? 1.3 : 2.4)));
  return { wood, leaves: cards(places, size, seed + 3, [0, high * 0.62, 0]) };
}

function bush(seed) {
  const r = seeded(seed), places = [];
  for (let k = 0; k < 17; k++) { const a = r() * 6.28, f = Math.sqrt(r()) * 0.7; places.push([Math.cos(a) * f, 0.15 + r() * 1.0, Math.sin(a) * f]); }
  return cards(places, 0.85, seed + 1, [0, 0.2, 0]);
}

function fern(seed, many) {
  const r = seeded(seed), at = [], up = [], on = [], tris = [];
  for (let f = 0; f < many; f++) {
    const a = f / many * 6.283 + r() * 0.7, long = 0.75 + 0.45 * r(), rise = 0.55 + 0.6 * r(), d = [Math.cos(a), Math.sin(a)], first = at.length / 3, roll = (r() - 0.5) * 0.5;
    for (let i = 0; i <= 7; i++) {
      const u = i / 7, out = long * u * (1 - 0.12 * u), y = rise * u * 1.15 - (rise * 1.1 + 0.16) * u * u, w = 0.24 * long;
      for (const s of [-1, 1]) {
        at.push(d[0] * out - d[1] * s * w, y - 0.045 * (1 - u) + s * roll * w * u - 0.03, d[1] * out + d[0] * s * w);
        up.push(-d[0] * (u - 0.3) * 0.9, 1, -d[1] * (u - 0.3) * 0.9);
        on.push(0.02 + u * 0.97, s * 0.5 + 0.5);
      }
      if (i) { const b = first + i * 2; tris.push(b - 2, b - 1, b, b - 1, b + 1, b); }
    }
  }
  return { at, up, on, tris };
}

function deadLeaf(k) {
  const at = [], up = [], on = [], tris = [], u0 = (k % 4) / 4, v0 = Math.floor(k / 4) / 2;
  for (let i = 0; i < 3; i++) for (let j = 0; j < 3; j++) {
    const x = i - 1, y = j - 1;
    at.push(x * 0.5, 0.05 + 0.16 * (x * x) * (k % 3 ? 1 : 0.3) + 0.12 * y * y * (k % 2), y * 0.5);
    up.push(-x * 0.5, 1, -y * 0.3);
    on.push(u0 + (i * 0.5) / 4, v0 + (j * 0.5) / 2);
  }
  for (const [i, j] of [[0, 0], [1, 0], [0, 1], [1, 1]]) { const a = i * 3 + j; tris.push(a, a + 1, a + 3, a + 1, a + 4, a + 3); }
  return { at, up, on, tris };
}

const grass = () => painted(256, 256, (g) => {
  const r = seeded(21);
  for (let k = 0; k < 46; k++) {
    const x = 30 + r() * 196, lean = (r() - 0.5) * 110, high = 90 + 150 * r(), w = 2.5 + 3 * r();
    g.fillStyle = `hsl(${46 + r() * 30}, ${24 + r() * 14}%, ${22 + r() * 24}%)`;
    g.beginPath();
    g.moveTo(x - w, 256);
    g.quadraticCurveTo(x - w * 0.6, 256 - high * 0.6, x + lean, 256 - high);
    g.quadraticCurveTo(x + w * 0.8, 256 - high * 0.5, x + w, 256);
    g.fill();
  }
});

function turf(seed) {
  const r = seeded(seed), at = [], up = [], on = [], tris = [];
  for (let k = 0; k < 5; k++) {
    const a = r() * 6.28, x = (r() - 0.5) * 0.9, z = (r() - 0.5) * 0.9, c = Math.cos(a) * 0.6, s = Math.sin(a) * 0.6, first = at.length / 3;
    at.push(x - c, 0, z - s, x + c, 0, z + s, x + c, 1.05, z + s, x - c, 1.05, z - s);
    for (let n = 0; n < 4; n++) up.push(0, 1, 0);
    on.push(0, 1, 1, 1, 1, 0, 0, 0);
    tris.push(first, first + 1, first + 2, first, first + 2, first + 3);
  }
  return { at, up, on, tris };
}
