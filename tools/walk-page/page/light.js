// The light of a town worked out from its facts: the hour between noon, a low sun and dusk; and the lamps' light and the open sky under the caps, laid once into a coarse box of air round the town so that the graphics card reads two samples a pixel instead of summing hundreds of lamps.
const mix = (a, b, t) => (Array.isArray(a) ? a.map((v, i) => v + (b[i] - v) * t) : a + (b - a) * t);
const rad = (d) => (d * Math.PI) / 180;
export const linear = (c) => (c <= 0.04045 ? c / 12.92 : ((c + 0.055) / 1.055) ** 2.4);

export function hourAt(hours, t) {
  const at = [...(hours.before ?? []).map((o) => [o.at, o]), [0, hours.noon], [0.5, hours.low], [1, hours.dusk], ...(hours.after ?? []).map((o) => [o.at, o])], i = Math.max(1, Math.min(at.length - 1, at.findIndex(([when]) => when >= t) === -1 ? at.length - 1 : at.findIndex(([when]) => when >= t)));
  const [[from, a], [to, b]] = [at[i - 1], at[i]], k = Math.max(0, Math.min(1, (t - from) / (to - from))), h = {}, s = k * k * (3 - 2 * k);
  for (const key of Object.keys(a)) if (key !== 'folk' && key !== 'sea' && key !== 'at' && b[key] !== undefined) h[key] = mix(a[key], b[key], s);
  const high = rad(mix(a.sunHigh, b.sunHigh, k)), side = rad(mix(a.sunFrom, b.sunFrom, k));
  h.sun = [Math.sin(side) * Math.cos(high), Math.sin(high), Math.cos(side) * Math.cos(high)];
  h.up = mix(a.sunHigh, b.sunHigh, k);
  h.folk = t > 0.7 ? hours.dusk.folk : hours.noon.folk;
  h.sea = a.sea ?? b.sea;
  return h;
}

export const Square = 1.2;

export function boxOf(town, step = Square) {
  if (town.airAt) return town.airAt;
  const { canopies, lamps } = town.facts, g = town.grids[0], from = [g.x, town.facts.aloft ? -3 : town.facts.water - 1, g.z];
  if (town.facts.aloft) step = 1.8;
  let top = 30;
  for (const c of canopies) top = Math.max(top, c[1] + 3);
  for (const l of lamps) top = Math.max(top, l.at[1] + 3);
  const size = [(g.wide - 1) * g.step, top - from[1], (g.deep - 1) * g.step], n = size.map((s) => Math.max(2, Math.ceil(s / step)));
  if (town.facts.flora) while (n[0] * n[1] * n[2] > 1.1e6) n.forEach((v, i) => (n[i] = Math.max(2, Math.floor(v * 0.94))));
  return (town.airAt = { from, size, n, each: size.map((s, i) => s / n[i]) });
}

export function lampSquares(town, l, told) {
  const { from, n, each } = boxOf(town), reach = l.wide ?? 4 + 7 * Math.min(l.size, 3), reach4 = reach ** 4, lo = [0, 0, 0], hi = [0, 0, 0];
  for (let a = 0; a < 3; a++) {
    lo[a] = Math.max(0, Math.floor((l.at[a] - reach - from[a]) / each[a]));
    hi[a] = Math.min(n[a] - 1, Math.floor((l.at[a] + reach - from[a]) / each[a]));
  }
  for (let k = lo[2]; k <= hi[2]; k++)
    for (let j = lo[1]; j <= hi[1]; j++)
      for (let i = lo[0]; i <= hi[0]; i++) {
        const px = from[0] + (i + 0.5) * each[0], py = from[1] + (j + 0.5) * each[1], pz = from[2] + (k + 0.5) * each[2], x = l.at[0] - px, y = l.at[1] - py, z = l.at[2] - pz, d2 = x * x + y * y + z * z, edge = 1 - (d2 * d2) / reach4;
        if (edge > 0) told(i, j, k, px, py, pz, Math.sqrt(d2), edge, reach);
      }
}

const Shares = [0, 0.3, 0.55, 1];

function summed(town, l, sum, from, sign) {
  const { n } = boxOf(town), seen = town.facts.sections.lampseen ? town.section('lampseen') : null, strong = sign * l.much * (l.cast ?? 1) * (0.35 + 1.5 * Math.min(l.size, 3)), c = l.colour.map((v) => (0.65 * linear(v) + 0.2) * strong), bright = c[0] + c[1] + c[2];
  let at_ = from, bit = 0, left_ = 0;
  lampSquares(town, l, (i, j, k, px, py, pz, d, edge, reach) => {
    let shown = 1;
    if (seen) {
      if (!left_) {
        left_ = seen[at_] | (seen[at_ + 1] << 8) | (seen[at_ + 2] << 16) | (seen[at_ + 3] << 24);
        at_ += 4;
        bit = 0;
      }
      shown = Shares[(seen[at_ + (bit >> 2)] >> ((bit & 3) * 2)) & 3];
      bit++;
      if (!--left_) at_ += Math.ceil(bit / 4);
      if (!shown) return;
    }
    if (!sum) return;
    const falls = (shown * edge * edge) / (d * d + (l.wide ? 2.4 : 0.35) + 0.3 * Math.max(reach - 12, 0)), at = (k * n[0] * n[1] + j * n[0] + i) * 6, x = l.at[0] - px, y = l.at[1] - py, z = l.at[2] - pz;
    d ||= 1;
    sum[at] += c[0] * falls;
    sum[at + 1] += c[1] * falls;
    sum[at + 2] += c[2] * falls;
    sum[at + 3] += (x / d) * bright * falls;
    sum[at + 4] += (y / d) * bright * falls;
    sum[at + 5] += (z / d) * bright * falls;
  });
  return at_;
}

function brightened(sum, light, way, all) {
  for (let at = 0, s = 0; at < all * 4; at += 4, s += 6) {
    const bright = sum[s] + sum[s + 1] + sum[s + 2] || 1;
    for (let c = 0; c < 3; c++) {
      light[at + c] = Math.min(255, Math.sqrt(Math.max(0, sum[s + c]) / 8) * 255);
      way[at + c] = Math.max(0, Math.min(255, (sum[s + 3 + c] / bright) * 127 + 128));
    }
  }
}

export function housesOf(town) {
  const { names, lamps, sets } = town.facts, always = sets?.always ?? [], own = lamps.map((l) => {
    if (always.some(([x, z, r]) => Math.hypot(l.at[0] - x, l.at[2] - z) < r)) return -1;
    let best = -1, least = 30;
    names.forEach((o, i) => {
      const far = Math.hypot(l.at[0] - o.at[0], l.at[2] - o.at[2]);
      if (far < least) [best, least] = [i, far];
    });
    return best;
  }), order = [...new Set(own.filter((i) => i >= 0))].sort((a, b) => ((a * 7 + 3) % 11) - ((b * 7 + 3) % 11));
  return { many: order.length, of: own.map((i) => (i < 0 ? -1 : order.indexOf(i))) };
}

export function rekindled(town, box, lit) {
  const { lamps } = town.facts;
  let changed = false;
  lamps.forEach((l, i) => {
    const on = lit(box.houses.of[i]);
    if (on === box.on[i]) return;
    summed(town, l, box.sum, box.starts[i], on ? 1 : -1);
    box.on[i] = on;
    changed = true;
  });
  if (changed) brightened(box.sum, box.light, box.way, box.n[0] * box.n[1] * box.n[2]);
  return changed;
}

export function airBox(town) {
  const { canopies, lamps } = town.facts, { from, size, n, each } = boxOf(town), all = n[0] * n[1] * n[2], sum = new Float32Array(all * 6), light = new Uint8Array(all * 4), way = new Uint8Array(all * 4).fill(255), starts = [];
  let next = 0;
  for (const l of lamps) {
    starts.push(next);
    next = summed(town, l, sum, next, 1);
  }
  brightened(sum, light, way, all);
  const caps = canopies.map((c) => [c[0] - from[0], c[1] - from[1], c[2] - from[2], c[3]]), rough = 2, m = [Math.ceil(n[0] / rough) + 1, Math.ceil(n[1] / rough) + 1, Math.ceil(n[2] / rough) + 1], open = new Float32Array(m[0] * m[1] * m[2]);
  for (let k = 0, o = 0; k < m[2]; k++)
    for (let j = 0; j < m[1]; j++)
      for (let i = 0; i < m[0]; i++, o++) {
        const x = i * rough * each[0], y = j * rough * each[1], z = k * rough * each[2];
        let left = 1;
        for (const c of caps) {
          const up = c[1] - y;
          if (up < 0.05) continue;
          const dx = c[0] - x, dz = c[2] - z, d = dx * dx + dz * dz, r2 = c[3] * c[3];
          if (d > r2 * 40) continue;
          const h = up * up, s = h + d + r2, hidden = 0.5 * (1 - (h + d - r2) / Math.sqrt(Math.max(s * s - 4 * r2 * d, 1e-4)));
          left *= 1 - Math.min(1, Math.max(0, hidden));
        }
        open[o] = left;
      }
  for (let k = 0; k < n[2]; k++)
    for (let j = 0; j < n[1]; j++)
      for (let i = 0; i < n[0]; i++) {
        const at = k * n[0] * n[1] + j * n[0] + i;
        const u = (i + 0.5) / rough, v = (j + 0.5) / rough, w = (k + 0.5) / rough, a = u | 0, b = v | 0, d = w | 0, e = u - a, f = v - b, h = w - d;
        let left = 0;
        for (let q = 0; q < 8; q++) left += open[(d + (q >> 2)) * m[0] * m[1] + (b + ((q >> 1) & 1)) * m[0] + a + (q & 1)] * (q & 1 ? e : 1 - e) * ((q >> 1) & 1 ? f : 1 - f) * (q >> 2 ? h : 1 - h);
        light[at * 4 + 3] = left * 255;
      }
  return { from, size, n, light, way, ...(town.facts.sets ? { sum, starts, on: lamps.map(() => true), houses: housesOf(town) } : {}) };
}

export function roomsOf(town) {
  const by = new Map();
  for (const r of town.facts.rooms) {
    if (!by.has(r.building)) by.set(r.building, []);
    by.get(r.building).push(r);
  }
  const roomed = town.facts.names.map((n) => ({ rooms: [], at: n.at }));
  for (const list of by.values()) {
    const a = list[0].at;
    let best = 0;
    roomed.forEach((r, i) => {
      const s = town.boundsOf(town.shapes[town.facts.parts[i][0]]), p = town.facts.parts[i], far = Math.hypot(p[1] - a[0], p[3] - a[2]) + Math.abs(p[2] - a[1]);
      r.far = r.rooms.length || s.lo[0] > s.hi[0] ? 1e9 : far;
      if (r.far < roomed[best].far) best = i;
    });
    roomed[best].rooms = list.slice(0, 4);
  }
  return roomed;
}

export function halved({ n, way }) {
  const m = n.map((v) => Math.max(1, v >> 1)), data = new Uint8Array(m[0] * m[1] * m[2] * 4);
  for (let k = 0, o = 0; k < m[2]; k++)
    for (let j = 0; j < m[1]; j++)
      for (let i = 0; i < m[0]; i++, o += 4)
        for (let c = 0; c < 4; c++) {
          let sum = 0;
          for (let q = 0; q < 8; q++) sum += way[((k * 2 + (q >> 2)) * n[0] * n[1] + (j * 2 + ((q >> 1) & 1)) * n[0] + i * 2 + (q & 1)) * 4 + c];
          data[o + c] = sum / 8;
        }
  return { wide: m[0], deep: m[1], high: m[2], data };
}
