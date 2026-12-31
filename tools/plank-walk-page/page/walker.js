const Coat = [0.52, 0.4, 0.27], Shirt = [0.75, 0.7, 0.6], Skin = [0.72, 0.52, 0.4], Trews = [0.33, 0.36, 0.4], Boot = [0.24, 0.17, 0.12], Hat = [0.72, 0.6, 0.36];
function limbs(room) {
  const lathe = (rows, tint, flat = 1, sides = 14) => {
    const v = [], t = [];
    rows.forEach(([wide, up], r) => {
      const a = rows[Math.max(r - 1, 0)], b = rows[Math.min(r + 1, rows.length - 1)], l = Math.hypot(b[1] - a[1], a[0] - b[0]) || 1;
      for (let k = 0; k <= sides; k++) { const c = Math.cos(6.28318 * k / sides), s = Math.sin(6.28318 * k / sides); v.push([c * wide, up, s * wide * flat, c * (b[1] - a[1]) / l, (a[0] - b[0]) / l, s * (b[1] - a[1]) / l, ...tint]); }
    });
    for (let r = 0; r < rows.length - 1; r++) for (let k = 0; k < sides; k++) { const a = r * (sides + 1) + k; t.push(a, a + sides + 1, a + 1, a + 1, a + sides + 1, a + sides + 2); }
    return room(v, t);
  };
  return {
    coat: lathe([[0.02, 0.6], [0.12, 0.585], [0.19, 0.52], [0.2, 0.4], [0.17, 0.18], [0.19, 0.0], [0.215, -0.16], [0.245, -0.36], [0.23, -0.36], [0.15, 0]], Coat, 0.66),
    head: lathe([[0.01, -0.02], [0.05, 0], [0.055, 0.06], [0.085, 0.1], [0.1, 0.18], [0.098, 0.25], [0.06, 0.31], [0.01, 0.325]], Skin, 1.05),
    hair: lathe([[0.02, 0.05], [0.085, 0.085], [0.108, 0.16], [0.11, 0.24], [0.07, 0.31]], [0.3, 0.2, 0.13], 0.95), scarf: lathe([[0.05, -0.05], [0.095, -0.03], [0.1, 0.03], [0.06, 0.06]], [0.32, 0.42, 0.44]),
    hat: lathe([[0.27, 0.225], [0.24, 0.235], [0.115, 0.26], [0.105, 0.33], [0.06, 0.37], [0.01, 0.375]], Hat),
    thigh: lathe([[0.085, 0], [0.085, 0.1], [0.06, 0.45], [0.05, 0.46]], Trews), shin: lathe([[0.058, 0], [0.066, 0.08], [0.05, 0.3], [0.058, 0.4], [0.05, 0.46]], Boot),
    foot: lathe([[0.02, -0.08], [0.048, -0.06], [0.05, 0.08], [0.02, 0.19]], Boot, 0.75), upper: lathe([[0.055, -0.02], [0.06, 0.05], [0.045, 0.3], [0.03, 0.31]], Coat), lower: lathe([[0.046, -0.01], [0.044, 0.05], [0.034, 0.25], [0.025, 0.26]], Coat), hand: lathe([[0.022, 0], [0.042, 0.04], [0.04, 0.09], [0.012, 0.13]], Skin, 0.6),
  };
}
const ahead_ = (a, b) => b.map((v, k) => v - a[k]), plus = (a, b, s = 1) => a.map((v, k) => v + b[k] * s);
function along(from, to, front) {
  const y = norm(ahead_(from, to)), x = norm(cross(y, front)), z = cross(x, y);
  return Float32Array.from([...x, 0, ...y, 0, ...z, 0, ...from, 1]);
}
function bent(from, to, a, b, toward) {
  const d = ahead_(from, to), far = Math.min(Math.hypot(...d), a + b - 0.002), way = norm(d), c = (a * a - b * b + far * far) / (2 * far), h = Math.sqrt(Math.max(a * a - c * c, 0)), out = norm(plus(toward, way, -dot(toward, way)));
  return [plus(plus(from, way, c), out, h), plus(from, way, far)];
}
function posed(at, facing, phase, moves, reach, lean, swims) {
  const f = [Math.sin(facing), 0, Math.cos(facing)], r = [f[2], 0, -f[0]], up = [0, 1, 0], all = [], hip = plus(plus(at, up, 0.88 - 0.03 * moves + 0.022 * moves * Math.cos(phase * 12.566)), f, 0.03 * moves), trunk = norm(plus(plus(up, f, 0.06 + 0.07 * moves), lean));
  for (const side of [-1, 1]) {
    const own = (phase + (side > 0 ? 0.5 : 0)) % 1, swing = own < 0.5, s = own * 2 % 1, on = swing ? -0.3 + 0.6 * s : 0.3 - 0.6 * s, lift = swing ? 0.12 * Math.sin(3.14159 * s) : 0, h = plus(hip, r, side * 0.09), ankle = plus(plus(plus(at, r, side * 0.1), f, on * moves), up, 0.09 + lift * moves), [knee, end] = bent(h, ankle, 0.44, 0.44, f);
    all.push(['thigh', along(h, knee, f)], ['shin', along(knee, end, f)], ['foot', along(plus(end, up, -0.05), plus(plus(end, up, -0.05 + 0.03 * lift), f, 1), up)]);
    const shoulder = plus(plus(hip, trunk, 0.5), r, side * 0.2), free = plus(plus(plus(shoulder, up, -0.52), f, -on * 0.55 * moves + 0.04), r, side * 0.05), hand = reach && reach.side === side ? reach.at : free, [elbow, wrist] = bent(shoulder, hand, 0.3, 0.26, plus(plus(up, f, 0.4), up, -2));
    all.push(['upper', along(shoulder, elbow, f)], ['lower', along(elbow, wrist, f)], ['hand', along(wrist, plus(wrist, norm(ahead_(elbow, wrist)), 1), r)]);
  }
  const neck = plus(hip, trunk, 0.58);
  all.push(['coat', along(hip, plus(hip, trunk), f)], ['head', along(neck, plus(neck, plus(up, f, 0.05)), f)], ['hair', along(plus(neck, f, -0.022), plus(plus(neck, f, -0.022), plus(up, f, 0.05)), f)], ['scarf', along(neck, plus(neck, up), f)], ['hat', along(plus(neck, up, 0.01), plus(neck, plus(up, f, -0.06)), f)]);
  return swims ? all.filter(([n]) => /head|hat|upper|lower|hand/.test(n)) : all;
}
