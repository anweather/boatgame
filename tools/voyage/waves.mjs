// The waves the voyage's raft rides, running: each [way, length, height, phase] of raft.mjs moved on by the speed deep water gives it; and the easings its people and light move by.
export const running = (list, t) => list.map(([way, long, high, phase]) => [way, long, high, phase - Math.sqrt((9.81 * 2 * Math.PI) / long) * t]);
export const soft = (a, b, t) => {
  const u = Math.min(1, Math.max(0, (t - a) / (b - a)));
  return u * u * (3 - 2 * u);
};
export const mix = (a, b, u) => (Array.isArray(a) ? a.map((v, i) => mix(v, b[i], u)) : a + (b - a) * u);
