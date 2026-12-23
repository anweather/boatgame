// The sums of steady.mjs: a picture as the mean colour of its parts, 6 across and 10 down, in CIE Lab, and of its ten bands from the top of the sky down to the raft; how far apart two pictures are, at the one that moved most; which hours are still to be drawn (between two that differ by more than the limit and what a slow drift of one limit in twenty seconds makes of the time between them); and the steps between neighbours, the quickest first, each as what half a second of the even sun makes of it.
export const Across = 6, Down = 10, HalfSecond = 0.01, DriftOver = 40;

const linear = (v) => (v <= 0.04045 ? v / 12.92 : ((v + 0.055) / 1.055) ** 2.4);
const bent = (v) => (v > 0.008856 ? Math.cbrt(v) : 7.787 * v + 16 / 116);

export function lab([r, g, b]) {
  const [x, y, z] = [0.4124 * r + 0.3576 * g + 0.1805 * b, 0.2126 * r + 0.7152 * g + 0.0722 * b, 0.0193 * r + 0.1192 * g + 0.9505 * b];
  const [fx, fy, fz] = [bent(x / 0.95047), bent(y), bent(z / 1.08883)];
  return [116 * fy - 16, 500 * (fx - fy), 200 * (fy - fz)];
}

export function parts(rgb, width, height) {
  const out = [];
  for (let row = 0; row < Down; row++)
    for (let col = 0; col < Across; col++) {
      const sum = [0, 0, 0];
      let n = 0;
      for (let y = Math.floor((row * height) / Down); y < Math.floor(((row + 1) * height) / Down); y++)
        for (let x = Math.floor((col * width) / Across); x < Math.floor(((col + 1) * width) / Across); x++, n++)
          for (let c = 0; c < 3; c++) sum[c] += linear(rgb[(y * width + x) * 3 + c] / 255);
      out.push(lab(sum.map((v) => v / n)).map((v) => Math.round(v * 100) / 100));
    }
  return out;
}

export function apart(a, b) {
  let most = 0, part = 0;
  a.forEach((p, i) => {
    const off = Math.hypot(...p.map((v, c) => v - b[i][c]));
    if (off > most) [most, part] = [off, i];
  });
  return { most, part };
}

export function bands(all) {
  return Array.from({ length: Down }, (_, row) => [0, 1, 2].map((c) => all.slice(row * Across, (row + 1) * Across).reduce((sum, p) => sum + p[c] / Across, 0)));
}

export function between(hours, off, limit) {
  const all = [...hours].sort((a, b) => a - b), out = [];
  for (let i = 1; i < all.length; i++)
    if (all[i] - all[i - 1] > HalfSecond * 1.001 && off(all[i - 1], all[i]) > limit * (1 + (all[i] - all[i - 1]) / HalfSecond / DriftOver)) out.push((all[i - 1] + all[i]) / 2);
  return out;
}

export function steps(hours, partsAt) {
  return hours.slice(1).map((to, i) => {
    const from = hours[i], wasParts = partsAt(from), isParts = partsAt(to), a = bands(wasParts), b = bands(isParts), { most, part } = apart(a, b), patch = apart(wasParts, isParts);
    return { from, to, half: most * Math.min(1, HalfSecond / (to - from)), whole: most, where: part + 1, patch: patch.most * Math.min(1, HalfSecond / (to - from)), was: a[part], is: b[part] };
  }).sort((a, b) => b.half - a.half);
}
