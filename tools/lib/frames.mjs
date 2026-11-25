// Reads the film's frames.csv (FrameMeter.Record) and says where the picture jumped and came straight back (tools/views/film.mjs), and lays out a CSV table in columns (tools/measure/bench.mjs).
export function csvRows(text) {
  const [head, ...rest] = text.split(/\r?\n/).filter((l) => l.length > 0);
  const keys = head.split(',');
  return rest.map((l) => {
    const v = l.split(',');
    const cells = v.length > keys.length ? [...v.slice(0, keys.length - 1), v.slice(keys.length - 1).join(',')] : v;
    return Object.fromEntries(cells.map((c, i) => [keys[i], c]));
  });
}

export function median(values) {
  const s = [...values].sort((a, b) => a - b);
  const m = s.length >> 1;
  return s.length % 2 ? s[m] : (s[m - 1] + s[m]) / 2;
}

const pyFloat = (x) => (Number.isInteger(x) ? x.toFixed(1) : String(x));

export function filmSummary(text) {
  const rows = csvRows(text);
  const lines = [];
  const steps = [];
  for (let i = 1; i < rows.length; i++) if (rows[i].origin_x !== rows[i - 1].origin_x || rows[i].origin_z !== rows[i - 1].origin_z) steps.push(i);
  const longest = rows.slice(3).reduce((m, r) => Math.max(m, parseFloat(r.dt_ms)), -Infinity);
  lines.push(`${rows.length} frames; longest ${pyFloat(longest)} ms; the sea mesh stepped ${steps.length} times`);
  for (const k of ['near', 'far', 'sky']) {
    const v = rows.map((r) => parseFloat(r[k]));
    const d = v.slice(1).map((x, i) => x - v[i]);
    const med = median(d.map(Math.abs));
    const mark = Math.max(6 * med, 0.6);
    const big = d.map((_, i) => i).filter((i) => Math.abs(d[i]) > mark);
    const back = big.filter((i) => i > 0 && d[i] * d[i - 1] < 0 && Math.abs(d[i - 1]) > mark).length;
    const at = steps.map((i) => Math.abs(d.at(i - 1)));
    lines.push(`${k}: usual change ${med.toFixed(2)}; ${big.length} big changes, ${back} of them straight back again (a flicker); at the mesh's steps ${(at.length ? median(at) : 0).toFixed(2)}`);
  }
  return lines;
}

export function columns(text) {
  const rows = text.split(/\r?\n/).filter((l) => l.length > 0).map((l) => l.split(','));
  const widths = [];
  for (const r of rows) r.forEach((c, i) => { widths[i] = Math.max(widths[i] ?? 0, c.length); });
  return rows.map((r) => r.map((c, i) => (i < r.length - 1 ? c.padEnd(widths[i]) : c)).join('  ').trimEnd());
}
