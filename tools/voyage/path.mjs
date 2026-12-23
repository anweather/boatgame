// The way an eye goes in the voyage: through its keys at their shares of the shot, smooth and never stopping (monotone at the ends as it is cut in and out while moving), and any other number that changes along a shot.
export function curve(ts, vs) {
  const n = ts.length;
  if (n === 1) return () => vs[0];
  const slope = ts.map((_, i) => {
    const a = Math.max(0, i - 1), b = Math.min(n - 1, i + 1);
    return (vs[b] - vs[a]) / (ts[b] - ts[a]);
  });
  return (t) => {
    let i = 0;
    while (i < n - 2 && t > ts[i + 1]) i++;
    const h = ts[i + 1] - ts[i], u = Math.min(1, Math.max(0, (t - ts[i]) / h)), a = u * u * (3 - 2 * u);
    return vs[i] * (1 - a) + vs[i + 1] * a + h * (slope[i] * u * (1 - u) ** 2 - slope[i + 1] * u * u * (1 - u));
  };
}

export function pathOf(keys) {
  const ts = keys.map((k, i) => k.t ?? (keys.length > 1 ? i / (keys.length - 1) : 0));
  const lines = (name) => [0, 1, 2].map((c) => curve(ts, keys.map((k) => k[name][c])));
  const eye = lines('eye'), at = lines('at'), fov = keys[0].fov === undefined ? null : curve(ts, keys.map((k) => k.fov));
  const way = (share) => ({ eye: eye.map((f) => f(share)), at: at.map((f) => f(share)), fov: fov?.(share) });
  way.along = (list, share) => curve(list.map(([t]) => t), list.map(([, v]) => v))(share);
  return way;
}
