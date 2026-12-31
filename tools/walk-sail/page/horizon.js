// What stands on the horizon from home and is sailed to or never reached (ports.js asks for this once home is reached). The towns one can sail to: each its own shape laid coarsely (kept/<town>-far.json, by far.mjs), at dusk the glow of its lamps, and where it burns its column of smoke. And a ship that goes along the edge of the sea, always farther than one gets: a sail by day, a lamp by night, the same for everybody at the same hour.
import { FarIsle } from './farisle.js';
import { linked, program, told } from './gl.js';
import { halo } from './shaders.js';

const Lit = 0.45, unpacked = (text) => Uint8Array.from(atob(text), (c) => c.charCodeAt(0));

export class Glows {
  constructor(gl) {
    Object.assign(this, { gl, s: linked(gl, program(gl, halo)), vao: gl.createVertexArray(), buffer: gl.createBuffer(), n: 0 });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    for (const [i, size, at] of [[0, 4, 0], [1, 3, 16]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 28, at);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
  }

  lays(all) {
    const { gl } = this;
    this.n = all.length;
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(all.flat()), gl.DYNAMIC_DRAW);
  }

  draw(all, shape, lit, counted) {
    const { gl, s } = this;
    if (!this.n || lit <= 0) return;
    gl.useProgram(s.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE);
    gl.depthMask(false);
    told(gl, s, { ...all, shape, lit });
    gl.bindVertexArray(this.vao);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.n);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += this.n * 2;
  }
}

export const shapeOf = ({ page: { canvas } }, fov) => {
  const t = 1 / Math.tan((fov * Math.PI) / 360);
  return [(t * canvas.height) / canvas.width, t];
};

export function lowered(seen, by) {
  const m = Float32Array.from(seen);
  for (let i = 0; i < 4; i++) m[12 + i] -= m[4 + i] * by;
  return m;
}

export const Whole = 340, Hidden = 600;
export const sinksBy = (low, far) => {
  const u = Math.max(0, Math.min(1, (far - Whole) / (Hidden - Whole)));
  return low * u * u * (3 - 2 * u);
};

function sunk(voyage, { low, head } = {}, drawn, eye) {
  if (!low || !eye) return drawn;
  const [x, z] = voyage.frame.world(eye[0], eye[2]), by = sinksBy(low, Math.hypot(x - head[0], z - head[1]));
  if (by < 0.01) return drawn;
  return { draw: (all, counted) => by < low && drawn.draw({ ...all, seen: lowered(all.seen, by), eye: [all.eye[0], all.eye[1] + by, all.eye[2]] }, counted) };
}

class Seen {
  constructor(voyage, key, { grain, from, at, tint, faces, lamps, tone, smoke = null }) {
    Object.assign(this, { voyage, own: voyage.frames[key], grain, from, lamps, tone, smoke, p: new Uint16Array(unpacked(at).buffer), c: unpacked(tint), f: new Uint16Array(unpacked(faces).buffer), all: new Map() });
  }

  laidIn(key) {
    const { p, c, f, own, grain, from, lamps, tone, smoke, voyage } = this, to = voyage.frames[key], at = new Float32Array(f.length * 3), tint = new Uint8Array(f.length * 3), { drawn, town } = voyage.places[key], { gl } = drawn, there = (x, z) => to.here(...own.world(x, z));
    f.forEach((v, i) => {
      const [x, y, z] = [0, 1, 2].map((k) => from[k] + p[v * 3 + k] * grain), [a, b] = there(x, z);
      at.set([a, y, b], i * 3);
      tint.set(c.subarray(v * 3, v * 3 + 3), i * 3);
    });
    const isle = new FarIsle(gl, { at, tint }), glows = new Glows(gl), fire = smoke ? [[smoke[0], smoke[1] + 16, smoke[2], 26, 3.4, 0.95, 0.22]] : [];
    glows.lays([...lamps.map(([x, y, z, much]) => [x, y, z, 0.6 + much * 0.25, ...tone]), ...fire].map(([x, y, z, ...rest]) => {
      const [a, b] = there(x, z);
      return [a, y, b, ...rest];
    }));
    if (smoke) {
      const [a, b] = there(smoke[0], smoke[2]);
      town.facts.smokes = [...(town.facts.smokes ?? []), [a, smoke[1], b, ...smoke.slice(3)]];
      drawn.drop(drawn.smokes);
      drawn.smokes = drawn.smokeLaid(town);
    }
    return { draw: (all, counted) => {
      isle.draw(all, counted);
      glows.draw(all, shapeOf(voyage, voyage.fov), all.lit - Lit, counted);
    } };
  }

  in(key) {
    if (!this.all.has(key)) this.all.set(key, this.laidIn(key));
    return this.all.get(key);
  }
}

const Round = 1200, Least = 900, Lasts = 1500, Between = [50, 80], Large = 1.7, Sail = [250, 243, 226], Hull = [70, 56, 46];
export function shipAt(clock, home, at) {
  const u = (((clock / Lasts) % 2) + 2) % 2, k = u < 1 ? u : 2 - u, b = ((Between[0] + (Between[1] - Between[0]) * k) * Math.PI) / 180, x = home[0] + Math.sin(b) * Round, z = home[1] + Math.cos(b) * Round, far = Math.hypot(x - at[0], z - at[1]), off = Math.max(1, Least / far);
  return { at: [at[0] + (x - at[0]) * off, at[1] + (z - at[1]) * off], way: (u < 1 ? 1 : -1) * 1, turn: b };
}

function sails() {
  const at = [], tint = [], put = (c, ...p) => p.forEach((v) => (at.push(...v), tint.push(...c)));
  for (const [x, wide, low, high] of [[-7, 9, 5, 20], [5, 11, 5, 26]]) for (const z of [-0.6, 0.6]) put(Sail, [x - wide / 2, low, z], [x + wide / 2, low, z], [x + wide * 0.36, high, z], [x - wide / 2, low, z], [x + wide * 0.36, high, z], [x - wide * 0.36, high, z]);
  for (const z of [-3, 3]) put(Hull, [-15, 4.6, z], [16, 5.2, z], [13, -1, z], [-15, 4.6, z], [13, -1, z], [-13, -1, z]);
  return { at, tint };
}

export class Horizon {
  constructor(voyage, towns, lane = null) {
    Object.assign(this, { voyage, towns: new Map(towns.map(({ key, told }) => [key, new Seen(voyage, key, told)])), shape: sails(), ship: null, lane, lies: new Map(towns.map(({ key, low, head }) => [key, { low, head }])) });
  }

  forgets(key) {
    for (const t of this.towns.values()) t.all.delete(key);
  }

  sailing(key) {
    const { voyage: v, shape } = this, to = v.frames[key], { eye } = v.page, { gl } = v.places[key].drawn;
    if (this.ship?.key !== key || Math.abs(v.clock - this.ship.laid) > 2) {
      const { at: [x, z], way, turn } = shipAt(v.time ?? 0, v.crossing.home.dockHead, to.world(eye?.[0] ?? 0, eye?.[2] ?? 0)), c = Math.cos(turn) * way * Large, s = -Math.sin(turn) * way * Large, at = new Float32Array(shape.at.length), there = (a, b) => to.here(x + c * a - s * b, z + s * a + c * b);
      for (let i = 0; i < at.length; i += 3) {
        const [a, b] = there(shape.at[i], shape.at[i + 2]);
        at.set([a, shape.at[i + 1] * Large, b], i);
      }
      const { isle, glows } = this.ship ?? { isle: new FarIsle(gl, { at, tint: Uint8Array.from(shape.tint) }), glows: new Glows(gl) }, [a, b] = there(-13, 0);
      isle.moves(at);
      glows.lays([[a, 14, b, 3, 34, 19, 7]]);
      this.ship = { key, laid: v.clock, isle, glows };
    }
    return this.ship;
  }

  in(key, eye) {
    const towns = [...this.towns].filter(([k]) => k !== key).map(([k, t]) => sunk(this.voyage, this.lies.get(k), t.in(key), eye)), { isle, glows } = this.sailing(key), { voyage } = this;
    return [...towns, ...(this.lane?.in(key, eye) ?? []), { draw: (all, counted) => {
      isle.draw(all, counted);
      glows.draw(all, shapeOf(voyage, voyage.fov), all.lit - Lit, counted);
    } }];
  }
}
