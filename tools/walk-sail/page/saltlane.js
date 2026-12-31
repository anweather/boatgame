// How one learns of the White Salt City, which lies too low to be seen from home: a lane of slow salt barges that runs from home's dock out over the edge of the sea and back, five of them, always one near enough to follow, and each comes in as near as twenty metres off the dock before it goes out again; those that come in are heaped with white and those that go out are empty. They are where the sea's own clock has them, the same for everybody. And over the place they come from a white glare low in the sky by day, which goes as the towers rise out of it (horizon.js sinks them). Nobody sails into a barge: it keeps aside. And the city's brine: inside its dike no open sea runs, so that the pans lie still and pink.
import { again, texture } from './gl.js';
import { Glows, shapeOf } from './horizon.js';
import { nearly } from './saltlight.js';
import { boxed, heaped, rod, Shapes } from './shapes.js';

const Key = 'salt-quarter', Many = 5, Speed = 1.9, From = 42, Till = 70, Aside = 15, Keeps = 11, Seen = 720, Edge = 0.5, Lit = 0.45;
const Hull = [0.62, 0.55, 0.46], Tar = [0.09, 0.075, 0.065], Wood = [0.33, 0.23, 0.14], Salt = [1, 0.98, 0.96], Sail = [0.95, 0.72, 0.68], Skin = [0.3, 0.17, 0.09], Dress = [0.85, 0.83, 0.78], Hat = [0.7, 0.55, 0.3];

export function laneOf(home, head) {
  const way = [head[0] - home[0], head[1] - home[1]], l = Math.hypot(...way), f = way.map((v) => v / l), side = [f[1], -f[0]], long = l - From - Till, turn = Math.PI * Aside, round = 2 * (long + turn);
  return { round, at: (s) => {
    s = ((s % round) + round) % round;
    let along, off, yaw = Math.atan2(...f);
    if (s < long) [along, off] = [s, -Aside];
    else if (s < long + turn) {
      const a = (s - long) / Aside;
      [along, off] = [long + Math.sin(a) * Aside, -Math.cos(a) * Aside];
      yaw += a;
    } else if (s < 2 * long + turn) [along, off, yaw] = [2 * long + turn - s, Aside, yaw + Math.PI];
    else {
      const a = (s - 2 * long - turn) / Aside;
      [along, off] = [-Math.sin(a) * Aside, Math.cos(a) * Aside];
      yaw += Math.PI + a;
    }
    along += From;
    return { at: [home[0] + f[0] * along + side[0] * off, home[1] + f[1] * along + side[1] * off], yaw, loaded: s > long + turn / 2 };
  } };
}

export const bargesAt = (lane, clock) => Array.from({ length: Many }, (_, i) => lane.at(clock * Speed + (i * lane.round) / Many));

export function keptOff(at, raft) {
  if (!raft) return at;
  const by = [at[0] - raft[0], at[1] - raft[1]], far = Math.hypot(...by), k = far < Keeps ? Keeps / Math.max(0.5, far) : 1;
  return [raft[0] + by[0] * k, raft[1] + by[1] * k];
}

function barge(loaded) {
  const all = [boxed([0, 0.1, 0], [1.75, 0.55, 4.6], Tar), boxed([0, 0.68, 0], [1.9, 0.12, 4.9], Hull), boxed([0, 0.55, 5.1], [1.3, 0.3, 0.5], Hull), boxed([0, 0.6, -5.1], [1.4, 0.32, 0.4], Hull)];
  all.push(rod([0, 0.6, 2.7], [0, 7.2, 2.5], 0.09, Wood), rod([-2.3, 6.8, 2.6], [2.3, 6.8, 2.6], 0.06, Wood), rod([-2.2, 2.7, 2.7], [2.2, 2.7, 2.7], 0.05, Wood), boxed([0, 4.75, 2.72], [2.15, 2, 0.03], Sail));
  if (loaded) all.push(heaped([0, 0.75, -0.9], 1.75, 2, Salt, { deep: 2.8 }));
  else for (const [x, z] of [[-0.8, -0.4], [0.7, 0.3], [0.2, -1.8]]) all.push(rod([x, 0.75, z], [x, 1.25, z], 0.36, Hat, { to: 0.42, sides: 8 }));
  all.push(rod([0, 0.8, -4], [0, 1.65, -4], 0.24, Dress, { to: 0.19 }), rod([0, 1.65, -4], [0, 2.2, -4], 0.21, Dress), rod([0, 2.22, -4], [0, 2.52, -4], 0.12, Skin), rod([0, 2.45, -4], [0, 2.62, -4], 0.34, Hat, { to: 0.05, sides: 8 }), rod([0.2, 2.05, -4], [0.42, 2.75, -3.9], 0.05, Skin), rod([-0.2, 2, -4], [0.25, 1.5, -4.6], 0.05, Skin), rod([0.35, 1.5, -4.5], [0.6, 0, -6.6], 0.06, Wood), rod([-1.2, 0.8, -4.7], [-1.2, 2.5, -4.7], 0.04, Wood));
  return all;
}

const Pans = [60, 143, 383, 440], Shallow = -0.6, Lifted = 3;
export function dikedOf({ x, z, step, wide, heights }) {
  const [x0, z0, x1, z1] = Pans;
  return heights.map((h, i) => {
    const [a, b] = [x + (i % wide) * step, z + Math.floor(i / wide) * step];
    return h > Shallow && a > x0 && a < x1 && b > z0 && b < z1 ? h + Lifted : h;
  });
}

class Diked {
  constructor(gl, grid) {
    Object.assign(this, { gl, grid, data: Float32Array.from(dikedOf(grid)) });
    this.again();
    again(gl, this);
  }

  again() {
    const { gl, grid: g, data } = this;
    this.picture = texture(gl, { wide: g.wide, deep: g.deep, inside: gl.R32F, format: gl.RED, type: gl.FLOAT, data, filter: gl.NEAREST });
  }
}

export class Lane {
  constructor(voyage) {
    Object.assign(this, { voyage, lane: laneOf(voyage.crossing.home.dockHead, voyage.headOf(Key)), glares: new Map() });
  }

  dikes(grid) {
    return (this.diked ??= new Diked(this.voyage.hers.gl, grid)).picture;
  }

  glareIn(key, gl) {
    if (this.glares.has(key)) return this.glares.get(key);
    const { voyage: v } = this, [a, b] = v.headOf(Key), [h, k] = v.crossing.home.dockHead, l = Math.hypot(a - h, b - k), f = [(a - h) / l, (b - k) / l], glows = new Glows(gl), to = v.frames[key];
    glows.lays([-210, -140, -70, 0, 70, 140, 210].flatMap((off) => {
      const [x, z] = to.here(a + f[0] * 90 + f[1] * off, b + f[1] * 90 - f[0] * off), much = 1.5 - Math.abs(off) / 210;
      return [[x, 4, z, 74, 0.95 * much, 0.93 * much, 0.9 * much]];
    }));
    this.glares.set(key, glows);
    return glows;
  }

  in(key, eye) {
    const { voyage: v } = this, { gl } = v.hers, frame = v.frames[key];
    if (!eye) return [];
    this.shapes ??= [false, true].map((loaded) => new Shapes(gl).lays(barge(loaded)));
    this.lamps ??= new Glows(gl);
    const raft = v.row ? [v.row[0], v.row[2]] : null, swims = v.on === 'sea' ? v.sea : null, { yaw } = v.page.state, look = [Math.sin(yaw), Math.cos(yaw)], seen = [], lamps = [];
    bargesAt(this.lane, v.time ?? 0).forEach((b, i) => {
      const [wx, wz] = keptOff(keptOff(b.at, raft), swims), [x, z] = frame.here(wx, wz), far = Math.hypot(x - eye[0], z - eye[2]);
      if (far > Seen || (far > 12 && ((x - eye[0]) * look[0] + (z - eye[2]) * look[1]) / far < Edge)) return;
      const y = far < 160 ? v.heightFor(`barge ${i}`, wx, wz) * 0.6 : 0, turn = b.yaw - frame.turn, s = Math.sin(turn), c = Math.cos(turn), rolls = 0.03 * Math.sin(v.clock * 0.9 + i * 2);
      seen.push([b.loaded ? 1 : 0, new Float32Array([c, rolls, -s, 0, -rolls * c, 1, rolls * s, 0, s, 0, c, 0, x, y, z, 1])]);
      lamps.push([x - c * 1.2 - s * 4.7, y + 2.7, z + s * 1.2 - c * 4.7, 0.35, 3.2, 1.9, 0.8]);
    });
    this.lamps.lays(lamps);
    const all = [{ draw: (all, counted) => {
      for (const [i, m] of seen) this.shapes[i].drawAt(m, all, counted);
      this.lamps.draw(all, shapeOf(v, v.fov), Math.max(0, all.lit - Lit), counted);
    } }];
    const [ex, ez] = frame.world(eye[0], eye[2]), [a, b] = v.headOf(Key), much = key === Key ? 0 : 1 - nearly(Math.hypot(ex - a, ez - b));
    if (much > 0.02) all.push({ draw: () => {}, late: (all, counted) => this.glareIn(key, gl).draw(all, shapeOf(v, v.fov), much * Math.max(0, 1 - Math.max(0, all.lit - 0.3) * 1.1), counted) });
    return all;
  }
}
