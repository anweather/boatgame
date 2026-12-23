// How near people come to the eye that looks at them, as plain sums: who walks slows and stands before they are upon somebody, who stands gives half a step once to the side that is free, who sits leans back; the one who looks is stopped by nobody and slides round them, at an arm's length where there is room and closer where there is not; and a head the eye has come into is not drawn. life.js, main.js and the tests hold to these.
export const Arm = 0.75, Stops = 1.2, Slows = 1.75, Clears = 0.9, Gives = 0.9, Half = 0.45, Back = 1.75, Inside = 0.35, Tight = 0.46, Nearer = 0.56, Nose = 0.12, Spare = 0.06;
const clamp = (v, lo = 0, hi = 1) => Math.max(lo, Math.min(hi, v));

export const front = (f) => {
  const a = f.yaw + f.headYaw;
  return [f.head[0] + Math.sin(a) * Nose * f.size, f.head[1] - 0.06, f.head[2] + Math.cos(a) * Nose * f.size];
};

export const eyesOf = (c) => [c.at[0], c.at[1] + (c.low ?? 1.6), c.at[2]];

export function goesOn(p, dir, pace, comer) {
  const dx = comer.at[0] - p[0], dz = comer.at[2] - p[2], far = Math.hypot(dx, dz);
  if (far > Slows + 0.6 || Math.abs(comer.at[1] - p[1]) > 1.6) return 1;
  const on = dx * dir[0] + dz * dir[1];
  if (on <= 0) return 1;
  const aside = Math.abs(dx * dir[1] - dz * dir[0]);
  if (aside >= Clears) return 1;
  return clamp((far - Stops - pace * 0.03) / (Slows - Stops));
}

export function givesTo(p, comer, free) {
  const away = Math.atan2(p[0] - comer.at[0], p[2] - comer.at[2]);
  for (const far of [Half, 0.3]) for (const a of [0, 0.6, -0.6, 1.15, -1.15, 1.6, -1.6]) {
    const x = Math.sin(away + a) * far, z = Math.cos(away + a) * far;
    if (Math.hypot(p[0] + x - comer.at[0], p[2] + z - comer.at[2]) > Math.hypot(p[0] - comer.at[0], p[2] - comer.at[2]) + 0.04 && free(p[0] + x * 0.5, p[2] + z * 0.5) && free(p[0] + x, p[2] + z)) return [x, z];
  }
  return null;
}

export function need(eye, f, share) {
  const h = front(f), up = h[1] - eye[1], flat = Math.sqrt(Math.max(0, Arm * Arm - up * up)), close = Nearer * Math.min(1, flat / Arm);
  return { x: f.head[0], z: f.head[2], far: share >= 0 ? close + (flat + Nose + Spare - close) * share : close * (1 + share) };
}

export function opens(body, way) {
  const [x, y, z] = body.at, long = Math.hypot(way[0], way[1]) || 1;
  let up = y;
  for (const far of [0.35, 0.7, 1.05, 1.4]) {
    const px = x + (way[0] / long) * far, pz = z + (way[1] / long) * far, on = body.floor(px, pz, up + 0.45);
    if (on < up - 0.6 || body.held(px, on, pz).deep > 0.03) return false;
    up = on;
  }
  return true;
}

export class Slides {
  constructor() {
    this.of = new Map();
  }

  step(body, eye, wish, dt, people, moved) {
    const pace = Math.hypot(wish[0], wish[1]), low = eye[1] - body.at[1], met = [];
    for (const v of people) {
      const f = v.figure;
      if (!v.last || !f.head || v.kind === 'swim' || Math.abs(v.last[1] - body.at[1]) > 1.4) continue;
      let o = this.of.get(v);
      if (Math.min(Math.hypot(f.head[0] - body.at[0], f.head[2] - body.at[2]), Math.hypot(v.last[0] - body.at[0], v.last[2] - body.at[2])) > 1.7) {
        if (o) this.of.delete(v);
        continue;
      }
      if (!o) this.of.set(v, (o = { room: 1, side: 0, stuck: 0, least: 1 }));
      o.in = false;
      met.push([v, o]);
    }
    for (let turn = 0; pace > 0.1 && turn < 3; turn++) {
      const vx = (body.at[0] - moved[0]) / dt, vz = (body.at[2] - moved[2]) / dt;
      let x = 0, z = 0;
      for (const [v, o] of met) {
        const n = need([body.at[0], body.at[1] + low, body.at[2]], v.figure, o.room);
        for (const [cx, cz, r] of [[n.x, n.z, n.far], [v.last[0], v.last[2], Tight * (o.room >= 0 ? 1 : 1 + o.room)]]) {
          const dx = body.at[0] - cx, dz = body.at[2] - cz, d = Math.hypot(dx, dz) || 1e-3, into = -(vx * dx + vz * dz) / d;
          if (d >= r) continue;
          const wishes = -(wish[0] * dx + wish[1] * dz) / d, out = Math.min(r - d, Math.max(0, into) * dt + (turn ? 0 : 2 * dt)), tx = -dz / d, tz = dx / d, along = wish[0] * tx + wish[1] * tz;
          if (wishes > 0 || into > 0) o.in = true;
          if (!o.side) o.side = Math.abs(along) > 0.02 * pace ? Math.sign(along) : v.n % 2 ? 1 : -1;
          const goes = turn || wishes <= 0 ? 0 : Math.max(0, Math.min(wishes, Math.max(1.1, pace * 0.8)) - Math.max(0, along * o.side) * 0.5) * dt * o.side;
          x += (dx / d) * out + tx * goes;
          z += (dz / d) * out + tz * goes;
        }
      }
      if (Math.abs(x) + Math.abs(z) < 1e-6) break;
      this.pushed(body, x, z);
    }
    const slow = pace > 0.1 && Math.hypot(body.at[0] - moved[0], body.at[2] - moved[2]) < pace * dt * 0.3;
    for (const [, o] of met) {
      if (o.in && slow) {
        o.stuck += dt;
        if (o.stuck > 0.1 && !o.turned) Object.assign(o, { turned: true, side: -o.side, stuck: 0 });
        else if (o.turned && opens(body, wish)) {
          o.room = Math.max(-1, o.room - dt / (o.room > 0 ? 0.16 : 0.1));
          o.least = Math.min(o.least, o.room);
        }
      } else if (!o.in) {
        o.room = Math.min(1, o.room + dt / 1.2);
        o.stuck = 0;
      }
    }
  }

  pushed(body, x, z) {
    const was = [...body.at], stands = body.stands;
    body.move(x, z);
    if (!stands) return;
    const [nx, ny, nz] = body.at;
    if (body.floor(nx, nz, ny + 0.1) < ny - 0.5) Object.assign(body, { at: was });
  }
}
