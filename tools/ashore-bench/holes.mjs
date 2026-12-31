// The dots one sees through the land (#1804), counted in a picture drawn with nothing behind it (`bench.mjs draw ... --holes`): the empty dots of every opening that is closed in by land on all its sides and nowhere thicker than Slit dots, and apart from them the dots whose colour is not a number.
export const Empty = -1000, Slit = 2;

const thick = (cells, at, w) => cells.some((c) => {
  for (let j = 0; j <= Slit; j++) for (let i = 0; i <= Slit; i++) if (!at.has(c + j * w + i)) return false;
  return true;
});

export function holesIn(px, w, h) {
  const seen = new Uint8Array(w * h), bare = (c) => px[c * 4] < Empty / 2, dots = [];
  let wrong = 0;
  for (let c = 0; c < w * h; c++) {
    if (![px[c * 4], px[c * 4 + 1], px[c * 4 + 2]].every(Number.isFinite)) wrong++;
    if (seen[c] || !bare(c)) continue;
    const cells = [c];
    let open = false;
    seen[c] = 1;
    for (let k = 0; k < cells.length; k++) {
      const x = cells[k] % w, y = (cells[k] - x) / w;
      for (let j = Math.max(y - 1, 0); j <= Math.min(y + 1, h - 1); j++)
        for (let i = Math.max(x - 1, 0); i <= Math.min(x + 1, w - 1); i++) {
          const n = j * w + i;
          if (seen[n] || !bare(n)) continue;
          seen[n] = 1;
          cells.push(n);
        }
      open ||= x === 0 || y === 0 || x === w - 1 || y === h - 1;
    }
    if (!open && !thick(cells, new Set(cells), w)) for (const n of cells) dots.push([n % w, Math.floor(n / w)]);
  }
  return { holes: dots.length, wrong, dots };
}

export function blackened(px, dots, w) {
  const out = Float32Array.from(px, (v) => (v < Empty / 2 ? 0.5 : v));
  for (const [x, y] of dots) out.fill(0, (y * w + x) * 4, (y * w + x) * 4 + 3);
  return out;
}
