// Turns, places and limbs as plain sums: quaternions as [x, y, z, w], the walk page's axes (x right, y up, z ahead).
export const add = (a, b) => [a[0] + b[0], a[1] + b[1], a[2] + b[2]];
export const less = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]];
export const by = (a, k) => [a[0] * k, a[1] * k, a[2] * k];
export const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
export const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
export const long = (a) => Math.hypot(a[0], a[1], a[2]);
export const unit = (a) => by(a, 1 / (long(a) || 1));
export const mix = (a, b, u) => a + (b - a) * u;
export const mixed = (a, b, u) => a.map((v, i) => v + (b[i] - v) * u);
export const soft = (u) => (u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u));
export const Still = [0, 0, 0, 1];

export const times = (a, b) => [a[3] * b[0] + a[0] * b[3] + a[1] * b[2] - a[2] * b[1], a[3] * b[1] - a[0] * b[2] + a[1] * b[3] + a[2] * b[0], a[3] * b[2] + a[0] * b[1] - a[1] * b[0] + a[2] * b[3], a[3] * b[3] - a[0] * b[0] - a[1] * b[1] - a[2] * b[2]];
export const back = (q) => [-q[0], -q[1], -q[2], q[3]];
export const about = (axis, angle) => {
  const h = Math.sin(angle / 2), u = unit(axis);
  return [u[0] * h, u[1] * h, u[2] * h, Math.cos(angle / 2)];
};
export const turned = (q, v) => {
  const t = by(cross(q, v), 2);
  return add(add(v, by(t, q[3])), cross(q, t));
};
export const between = (a, b, u) => {
  const s = a[0] * b[0] + a[1] * b[1] + a[2] * b[2] + a[3] * b[3] < 0 ? -1 : 1, q = a.map((v, i) => v * (1 - u) + b[i] * u * s), m = Math.hypot(...q) || 1;
  return q.map((v) => v / m);
};

export function facing(x, y, z) {
  const t = x[0] + y[1] + z[2];
  let q;
  if (t > 0) {
    const s = Math.sqrt(t + 1) * 2;
    q = [(y[2] - z[1]) / s, (z[0] - x[2]) / s, (x[1] - y[0]) / s, s / 4];
  } else if (x[0] > y[1] && x[0] > z[2]) {
    const s = Math.sqrt(1 + x[0] - y[1] - z[2]) * 2;
    q = [s / 4, (y[0] + x[1]) / s, (z[0] + x[2]) / s, (y[2] - z[1]) / s];
  } else if (y[1] > z[2]) {
    const s = Math.sqrt(1 + y[1] - x[0] - z[2]) * 2;
    q = [(y[0] + x[1]) / s, s / 4, (z[1] + y[2]) / s, (z[0] - x[2]) / s];
  } else {
    const s = Math.sqrt(1 + z[2] - x[0] - y[1]) * 2;
    q = [(z[0] + x[2]) / s, (z[1] + y[2]) / s, s / 4, (x[1] - y[0]) / s];
  }
  return q;
}

export function framed(along, aside) {
  const a = unit(along), b = unit(less(aside, by(a, dot(aside, a))));
  return facing(a, b, cross(a, b));
}

export function brought(along0, aside0, along, aside) {
  return times(framed(along, aside), back(framed(along0, aside0)));
}
