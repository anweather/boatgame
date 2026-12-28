// Small sums for the drawing: vectors as three numbers, matrices as sixteen, column by column.
export const add = (a, b, k = 1) => [a[0] + b[0] * k, a[1] + b[1] * k, a[2] + b[2] * k];
export const sub = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]];
export const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
export const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
export const long = (a) => Math.hypot(a[0], a[1], a[2]);
export const unit = (a) => {
  const l = long(a) || 1;
  return [a[0] / l, a[1] / l, a[2] / l];
};
export const mix = (a, b, t) => a + (b - a) * t;
export const lerp = (a, b, t) => [mix(a[0], b[0], t), mix(a[1], b[1], t), mix(a[2], b[2], t)];
export const clamp = (v, a = 0, b = 1) => Math.min(b, Math.max(a, v));
export const soft = (from, to, v) => {
  const t = clamp((v - from) / (to - from));
  return t * t * (3 - 2 * t);
};
export function times(a, b) {
  const o = new Float32Array(16);
  for (let c = 0; c < 4; c++) for (let r = 0; r < 4; r++) o[c * 4 + r] = a[r] * b[c * 4] + a[4 + r] * b[c * 4 + 1] + a[8 + r] * b[c * 4 + 2] + a[12 + r] * b[c * 4 + 3];
  return o;
}
export function lens(high, wide, near, far) {
  const f = 1 / Math.tan(high / 2);
  return new Float32Array([f / wide, 0, 0, 0, 0, f, 0, 0, 0, 0, (far + near) / (near - far), -1, 0, 0, (2 * far * near) / (near - far), 0]);
}
export function seen(eye, x, y, z) {
  return new Float32Array([x[0], y[0], z[0], 0, x[1], y[1], z[1], 0, x[2], y[2], z[2], 0, -dot(x, eye), -dot(y, eye), -dot(z, eye), 1]);
}
export const laid = (at, x, y, z) => new Float32Array([x[0], x[1], x[2], 0, y[0], y[1], y[2], 0, z[0], z[1], z[2], 0, at[0], at[1], at[2], 1]);
export function along(a, b, front, wide = 1) {
  const y = sub(b, a), u = unit(y), x = unit(cross(u, front)), z = cross(x, u);
  return laid(a, x.map((v) => v * wide), y, z.map((v) => v * wide));
}
export function facing(at, up, front, k = 1) {
  const y = unit(up), x = unit(cross(y, front)), z = cross(x, y);
  return laid(at, x.map((v) => v * k), y.map((v) => v * k), z.map((v) => v * k));
}
export function bent(a, c, one, two, pole) {
  const d = sub(c, a), far = clamp(long(d), 1e-3, (one + two) * 0.999), u = unit(d), out = (one * one - two * two + far * far) / (2 * far), off = Math.sqrt(Math.max(0, one * one - out * out));
  const side = unit(sub(pole, u.map((v) => v * dot(pole, u))));
  return add(add(a, u, out), side, off);
}
