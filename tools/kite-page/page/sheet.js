// A wet sheet pegged to a bar by its upper edge, as a small cloth of threads: heavy till it is dry, then what the wind there is makes of it. Whether it streams, is lost, or how dry it is, is said by the game's rule (kite-rules.js, TomorrowsKite); this only moves the threads.
const Across = 9, Down = 7, Step = 1 / 90, Heavy = 9.8, Pulls = 3.4;
export const Corners = (Across - 1) * (Down - 1) * 6, Wide = 1.08, Deep = 1.16;

export class Sheet {
  constructor(pins, tint, deep = Deep) {
    Object.assign(this, { tint, deep, left: 0, loose: null, points: [], was: [], held: [] });
    for (let j = 0; j < Down; j++)
      for (let i = 0; i < Across; i++) {
        const p = pins(i / (Across - 1)), at = [p[0], p[1] - (j / (Down - 1)) * deep, p[2]];
        this.points.push(at);
        this.was.push([...at]);
        this.held.push(j === 0);
      }
    this.pins = pins;
    this.corners = new Float32Array((Across - 1) * (Down - 1) * 6 * 8);
  }

  lets(share) {
    for (let i = 0; i < Across; i++) this.held[i] = i / (Across - 1) > share;
  }

  step(dt, wind, dry, gusts, floor, clock) {
    this.left = Math.min(0.05, this.left + dt);
    while (this.left >= Step) {
      this.left -= Step;
      clock += Step;
      this.once(wind, dry, gusts, floor, clock);
    }
  }

  once(wind, dry, gusts, floor, clock) {
    const { points, was, held } = this, at = (i, j) => points[Math.min(Down - 1, Math.max(0, j)) * Across + Math.min(Across - 1, Math.max(0, i))], fast = Math.hypot(...wind), Most = 0.09;
    for (let j = 0; j < Down; j++)
      for (let i = 0; i < Across; i++) {
        const n = j * Across + i, p = points[n], o = was[n];
        if (held[n]) {
          const to = this.pins(i / (Across - 1));
          for (let c = 0; c < 3; c++) o[c] = p[c] = to[c];
          continue;
        }
        const a = at(i + 1, j), b = at(i - 1, j), d = at(i, j + 1), e = at(i, j - 1), u = [a[0] - b[0], a[1] - b[1], a[2] - b[2]], v = [d[0] - e[0], d[1] - e[1], d[2] - e[2]];
        const nx = u[1] * v[2] - u[2] * v[1], ny = u[2] * v[0] - u[0] * v[2], nz = u[0] * v[1] - u[1] * v[0], l = Math.hypot(nx, ny, nz) || 1, gust = 1 + (0.12 + gusts * 0.5) * Math.sin(clock * 5.3 + i * 0.5 + j * 0.9) + 0.18 * Math.sin(clock * 11.7 - j * 1.4 + i * 0.3), lift = fast * (0.24 * Math.sin(clock * 7.1 - j * 1.1) + (held[Across - 1] ? 0 : 0.35));
        const wx = wind[0] * gust - (p[0] - o[0]) / Step, wy = lift - (p[1] - o[1]) / Step, wz = wind[2] * gust - (p[2] - o[2]) / Step, on = ((wx * nx + wy * ny + wz * nz) / l) * Pulls * (0.12 + 0.88 * dry), drag = 0.5 * (0.2 + dry);
        const pull = [(on * nx) / l + wx * drag, (on * ny) / l + wy * drag - Heavy, (on * nz) / l + wz * drag];
        for (let c = 0; c < 3; c++) {
          const goes = Math.max(-Most, Math.min(Most, (p[c] - o[c]) * 0.992 + pull[c] * Step * Step));
          o[c] = p[c];
          p[c] += goes;
        }
        const g = floor(p[0], p[2]);
        if (p[1] < g && p[1] > g - 0.6) {
          p[1] = g;
          o[0] = p[0] - (p[0] - o[0]) * 0.6;
          o[2] = p[2] - (p[2] - o[2]) * 0.6;
        }
      }
    const ties = (n, m, long) => {
      const p = points[n], q = points[m], d = [q[0] - p[0], q[1] - p[1], q[2] - p[2]], l = Math.hypot(...d) || 1e-6, off = (l - long) / l, a = held[n] ? 0 : held[m] ? 1 : 0.5;
      for (let c = 0; c < 3; c++) {
        p[c] += d[c] * off * a;
        q[c] -= d[c] * off * (held[m] ? 0 : 1 - a);
      }
    };
    for (let k = 0; k < 5; k++)
      for (let j = 0; j < Down; j++)
        for (let i = 0; i < Across; i++) {
          const n = j * Across + i;
          if (j) ties(n - Across, n, this.deep / (Down - 1));
          if (i) ties(n - 1, n, Wide / (Across - 1));
        }
  }

  laid() {
    const { corners, points } = this, at = (i, j) => points[Math.min(Down - 1, Math.max(0, j)) * Across + Math.min(Across - 1, Math.max(0, i))], ways = points.map((_, n) => {
      const i = n % Across, j = Math.floor(n / Across), u = at(i + 1, j).map((v, c) => v - at(i - 1, j)[c]), v = at(i, j + 1).map((w, c) => w - at(i, j - 1)[c]);
      return [u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0]];
    });
    let to = 0;
    for (let j = 1; j < Down; j++)
      for (let i = 1; i < Across; i++) {
        const n = j * Across + i;
        for (const m of [n - Across - 1, n - Across, n, n - Across - 1, n, n - 1]) {
          corners.set(points[m], to);
          corners.set(ways[m], to + 3);
          corners[to + 6] = (m % Across) / (Across - 1);
          corners[to + 7] = Math.floor(m / Across) / (Down - 1);
          to += 8;
        }
      }
    return corners;
  }

  get middle() {
    return this.points[3 * Across + 4];
  }
}
