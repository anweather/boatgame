// The hands, the friends and the small things of the test ground as shapes made by sums (rock.mjs): a hand open, hooked over an edge and closed round a bar; a sleeve, a head, a tunic, a leg, a boot; a torch, a lamp, a rung. Each is made once, at its real size, and laid by the page where the body's joints are. Usage: node tools/cave-page/shapes.mjs (writes page/shapes.json)
import { writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { clamp, cut, joined, mix, noise, skin, slope } from './rock.mjs';

const here = dirname(fileURLToPath(import.meta.url)), Unit = 1 / 32000;
const limb = (a, b, ra, rb = ra) => {
  const d = b.map((v, i) => v - a[i]), long = d.reduce((n, v) => n + v * v, 0) || 1;
  return (x, y, z) => {
    const t = clamp(((x - a[0]) * d[0] + (y - a[1]) * d[1] + (z - a[2]) * d[2]) / long);
    return Math.hypot(x - a[0] - d[0] * t, y - a[1] - d[1] * t, z - a[2] - d[2] * t) - mix(ra, rb, t);
  };
};
const ball = (c, r) => (x, y, z) => (Math.hypot((x - c[0]) / r[0], (y - c[1]) / r[1], (z - c[2]) / r[2]) - 1) * Math.min(...r);
const slab = (c, half, r) => (x, y, z) => {
  const q = [Math.abs(x - c[0]) - half[0] + r, Math.abs(y - c[1]) - half[1] + r, Math.abs(z - c[2]) - half[2] + r];
  return Math.hypot(...q.map((v) => Math.max(v, 0))) + Math.min(Math.max(...q), 0) - r;
};
const all = (k, ...fs) => (x, y, z) => fs.reduce((d, f) => (d === null ? f(x, y, z) : joined(d, f(x, y, z), k)), null);

function hand(bends, thumb, off) {
  const fingers = [];
  [-0.032, -0.011, 0.0105, 0.031].forEach((x, i) => {
    let at = [x, [0.002, 0.009, 0.008, 0][i], 0], a = 0;
    const long = [0.036, 0.044, 0.041, 0.033][i];
    [long, long * 0.66, long * 0.55].forEach((l, k) => {
      a += bends[k];
      const to = [at[0] * (k ? 1 : 1.06), at[1] + Math.cos(a) * l, at[2] - Math.sin(a) * l], r = 0.0098 - 0.0011 * k - (i === 0 ? 0.001 : 0);
      fingers.push(limb(at, to, r, r - 0.0008));
      at = to;
    });
  });
  const thumbs = thumb.slice(1).map((p, i) => limb(thumb[i], p, 0.0125 - 0.0018 * i, 0.0112 - 0.0018 * i));
  const f = (x, y, z) => {
    let d = joined(slab([0, -0.04, 0.001], [0.041, 0.047, 0.0135], 0.0125)(x, y, z), slab([0, -0.095, 0], [0.028, 0.03, 0.019], 0.018)(x, y, z), 0.03);
    d = joined(d, limb([0, -0.1, 0], [0, -0.17, 0], 0.024, 0.028)(x, y, z), 0.02);
    let tips = Infinity;
    for (const g of fingers) tips = joined(tips, g(x, y, z), 0.004);
    d = joined(d, tips, 0.011);
    return joined(d, all(0.006, ...thumbs)(x, y, z), 0.016);
  };
  return (x, y, z) => f(x + off[0], y + off[1], z + off[2]);
}

const skull = all(0.05, ball([0, 0.13, -0.005], [0.078, 0.1, 0.095]), ball([0, 0.06, 0.035], [0.058, 0.068, 0.062]), limb([0, 0.02, -0.02], [0, -0.09, -0.035], 0.05, 0.058));
const face = (x, y, z) => {
  let d = skull(x, y, z);
  d = joined(d, limb([0, 0.118, 0.084], [0, 0.076, 0.108], 0.008, 0.013)(x, y, z), 0.014);
  const ax = Math.abs(x);
  d = cut(d, -ball([0.031, 0.108, 0.1], [0.019, 0.013, 0.02])(ax, y, z), 0.014);
  d = joined(d, ball([0.031, 0.107, 0.071], [0.0125, 0.0105, 0.0125])(ax, y, z), 0.003);
  d = joined(d, limb([0.012, 0.13, 0.089], [0.045, 0.128, 0.074], 0.007, 0.006)(ax, y, z), 0.012);
  d = joined(d, limb([0, 0.043, 0.094], [0.017, 0.042, 0.086], 0.0065, 0.004)(ax, y, z), 0.008);
  d = joined(d, ball([0, 0.015, 0.075], [0.022, 0.015, 0.018])(x, y, z), 0.018);
  return joined(d, ball([0.08, 0.095, -0.005], [0.01, 0.029, 0.018])(ax, y, z), 0.01);
};
const hair = (x, y, z) => {
  const strand = 0.004 * noise(x * 90, y * 14, z * 90) + 0.006 * noise(x * 28, y * 9, z * 28);
  const cap = ball([0, 0.142, -0.02], [0.091, 0.105, 0.105])(x, y, z) + strand, front = (0.075 - 0.75 * Math.max(0, 0.19 - y)) - z;
  return Math.min(cut(cap, -front, 0.012), all(0.03, ball([0, 0.05, -0.085], [0.06, 0.07, 0.045]), ball([0, -0.02, -0.09], [0.035, 0.05, 0.03]))(x, y, z) + strand);
};
const folds = (x, y, z, n, deep) => deep * Math.sin(Math.atan2(x, z) * n + 5 * noise(x * 9, y * 6, z * 9)) * (0.6 + 0.4 * noise(x * 7, y * 5, z * 7));
const Shapes = {
  open: { f: hand([0.22, 0.24, 0.16], [[0.03, -0.075, -0.004], [0.056, -0.038, -0.016], [0.066, -0.01, -0.024]], [0, 0, 0]), lo: [-0.07, -0.19, -0.09], hi: [0.09, 0.13, 0.05], step: 0.0034, look: 'skin' },
  hook: { f: hand([0.42, 1.05, 0.5], [[0.03, -0.075, -0.006], [0.054, -0.036, -0.022], [0.05, -0.012, -0.042]], [0, 0.022, -0.05]), lo: [-0.07, -0.22, -0.09], hi: [0.09, 0.09, 0.09], step: 0.0034, look: 'skin' },
  fist: { f: hand([1.25, 1.62, 1.05], [[0.03, -0.075, -0.006], [0.045, -0.04, -0.035], [0.018, -0.022, -0.056]], [0, -0.012, -0.03]), lo: [-0.07, -0.18, -0.07], hi: [0.09, 0.09, 0.08], step: 0.0034, look: 'skin' },
  sleeve: { f: (x, y, z) => limb([0, 0.03, 0], [0, 0.97, 0], 0.036, 0.052)(x, y, z) + folds(x, y * 0.3, z, 3, 0.004) + 0.004 * Math.sin(y * 26 + 4 * noise(x * 20, y * 4, z * 20)), lo: [-0.08, -0.05, -0.08], hi: [0.08, 1.05, 0.08], step: 0.011, look: 'cloth' },
  leg: { f: (x, y, z) => limb([0, 0, 0], [0, 1, 0], 0.075, 0.055)(x, y, z) + folds(x, y * 0.4, z, 4, 0.005), lo: [-0.1, -0.1, -0.1], hi: [0.1, 1.08, 0.1], step: 0.014, look: 'cloth' },
  shin: { f: (x, y, z) => limb([0, 0, 0], [0, 1, 0], 0.058, 0.042)(x, y, z) + 0.006 * Math.sin(y * 40 + 2 * x * 30), lo: [-0.08, -0.08, -0.08], hi: [0.08, 1.08, 0.08], step: 0.012, look: 'wrap' },
  boot: { f: all(0.04, limb([0, 0.09, -0.02], [0, 0.03, -0.03], 0.048, 0.042), limb([0, 0.035, -0.03], [0, 0.03, 0.13], 0.04, 0.038)), lo: [-0.07, -0.03, -0.1], hi: [0.07, 0.16, 0.19], step: 0.009, look: 'leather', floor: -0.008 },
  chest: { f: (x, y, z) => all(0.09, ball([0, 0.36, 0], [0.19, 0.16, 0.125]), limb([-0.15, 0.44, 0], [0.15, 0.44, 0], 0.062), limb([0, 0.1, 0], [0, 0.3, 0], 0.125, 0.13), limb([0, 0.48, -0.01], [0, 0.56, -0.02], 0.062, 0.058))(x * 0.93, y, z) + folds(x, y, z, 5, 0.006), lo: [-0.28, -0.08, -0.2], hi: [0.28, 0.66, 0.2], step: 0.013, look: 'cloth' },
  skirt: { f: (x, y, z) => cut(limb([0, 0.12, 0], [0, -0.3, 0], 0.13, 0.19)(x * 0.92, y, z) + folds(x, y, z, 7, 0.011), -0.3 - y, 0.02), lo: [-0.28, -0.36, -0.26], hi: [0.28, 0.28, 0.26], step: 0.014, look: 'cloth' },
  face: { f: face, lo: [-0.11, -0.13, -0.13], hi: [0.11, 0.26, 0.15], step: 0.0055, look: 'skin', b: (x, y, z) => (Math.abs(ball([0.031, 0.107, 0.071], [0.0125, 0.0105, 0.0125])(Math.abs(x), y, z)) < 0.0025 && z > 0.078 ? (Math.hypot(Math.abs(x) - 0.031, y - 0.106) < 0.006 ? 1 : 0.6) : Math.hypot((Math.abs(x)) / 0.02, (y - 0.043) / 0.008) < 1 && z > 0.08 ? 0.3 : 0) },
  hair: { f: hair, lo: [-0.12, -0.09, -0.15], hi: [0.12, 0.27, 0.12], step: 0.0062, look: 'hair' },
  stick: { f: (x, y, z) => limb([0, -0.14, 0], [0, 0.36, 0], 0.0125, 0.015)(x, y, z) + 0.002 * noise(x * 60, y * 20, z * 60), lo: [-0.03, -0.17, -0.03], hi: [0.03, 0.39, 0.03], step: 0.0065, look: 'wood' },
  head: { f: (x, y, z) => ball([0, 0.375, 0], [0.026, 0.055, 0.026])(x, y, z) + 0.004 * Math.sin(y * 190 + Math.atan2(x, z) * 2) + 0.004 * noise(x * 60, y * 60, z * 60), lo: [-0.05, 0.3, -0.05], hi: [0.05, 0.46, 0.05], step: 0.006, look: 'ember' },
  lamp: { f: (x, y, z) => cut(all(0.02, ball([0, 0.03, 0], [0.06, 0.035, 0.06]), limb([0.04, 0.035, 0], [0.085, 0.045, 0], 0.017, 0.012))(x, y, z), 0.028 - Math.hypot(x, (y - 0.065) * 1.2, z), 0.01), lo: [-0.08, -0.02, -0.08], hi: [0.12, 0.09, 0.08], step: 0.006, look: 'clay' },
  log: { f: (x, y, z) => limb([0, 0, 0], [0, 1, 0], 0.03, 0.027)(x, y, z) + 0.005 * noise(x * 40, y * 5, z * 40), lo: [-0.05, -0.05, -0.05], hi: [0.05, 1.05, 0.05], step: 0.011, look: 'wood' },
  stone: { f: (x, y, z) => ball([0, 0.12, 0], [0.3, 0.3, 0.26])(x, y, z) + 0.07 * noise(x * 5, y * 5, z * 5) + 0.02 * noise(x * 14, y * 14, z * 14), lo: [-0.42, -0.3, -0.4], hi: [0.42, 0.5, 0.4], step: 0.028, look: 'rock' },
};

const out = {};
let sum = 0;
for (const [name, s] of Object.entries(Shapes)) {
  const { at, tri } = skin(s.f, s.lo, s.hi, s.step * (s.look === 'skin' ? 1.4 : 1.9)), n = at.length / 3, u = new Int16Array(n * 3), normal = new Int8Array(n * 3), shade = new Uint8Array(n * 3), big = Math.max(...s.hi.map((v, i) => v - s.lo[i])), scale = big > 1 ? 1 / 24000 : Unit;
  for (let i = 0; i < n; i++) {
    const p = [at[i * 3], at[i * 3 + 1], at[i * 3 + 2]], g = slope(s.f, ...p, s.step * 0.6);
    let open = 0;
    for (const e of [1.5, 3, 6]) open += clamp(s.f(...p.map((v, k) => v + g[k] * e * s.step)) / (e * s.step)) / 3;
    p.forEach((v, k) => (u[i * 3 + k] = Math.round(v / scale)));
    g.forEach((v, k) => (normal[i * 3 + k] = Math.round(v * 127)));
    shade[i * 3] = Math.round(255 * clamp(open * open * 1.1));
    shade[i * 3 + 1] = 0;
    shade[i * 3 + 2] = s.b ? Math.round(255 * s.b(...p)) : 0;
  }
  const pack = (a) => Buffer.from(a.buffer, a.byteOffset, a.byteLength).toString('base64');
  out[name] = { look: s.look, unit: scale, n, at: pack(u), normal: pack(normal), shade: pack(shade), tri: pack(new Uint16Array(tri)) };
  if (n > 65535) throw new Error(`${name}: ${n} corners`);
  sum += tri.length / 3;
}
const text = JSON.stringify(gzipSync(JSON.stringify(out), { level: 9 }).toString('base64'));
writeFileSync(join(here, 'page/shapes.json'), text);
console.log(`${Object.keys(out).length} shapes, ${sum} triangles, ${text.length} bytes`);
