// The one long way up the island of pools: from the raft a few hundred metres off, on to the sand, barefoot from pool to pool (slower in water), by the row under the drip to the spring; the hour goes with one's height and it is evening once one stands at the top, and only then may one choose a place or the hour. The raft's sums and her paint are the page's own.
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';
import { raft as shape } from './raftshape.js';

export const Raft = { off: 330, sails: 3.1, hurries: 8, turns: 0.34, gathers: 0.5, bow: 4.7, stern: -2.4, beside: 1.15, eye: 1.62, deck: 0.42, grounds: -0.45, wades: 0.62 };
const clamp = (v, a, b) => Math.min(b, Math.max(a, v)), soft = (t) => t * t * (3 - 2 * t);

const paint = {
  vert: `uniform mat4 seen, own;
layout(location=0) in vec3 place;
layout(location=1) in vec4 way;
layout(location=2) in vec4 look;
out vec3 at_, normal_;
out vec4 look_;
void main() {
  at_ = (own * vec4(place, 1.0)).xyz;
  normal_ = mat3(own) * way.xyz;
  look_ = look;
  gl_Position = seen * vec4(at_, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
in vec3 at_, normal_;
in vec4 look_;
out vec4 colour;
void main() {
  vec3 n = normalize(normal_), own = pow(look_.rgb * (0.9 + 0.2 * noise(at_.xy * 3.0)), vec3(2.2));
  float lit = max(dot(n, sunWay), look_.a * 0.55 * max(dot(-n, sunWay), 0.0));
  colour = toned(hazed(own * (skyLight(n) + sunLight * lit), at_));
}`,
};

class Drawn {
  constructor(gl) {
    const { corners, tris } = shape(), vao = gl.createVertexArray();
    Object.assign(this, { gl, s: linked(gl, program(gl, paint)), vao, count: tris.length });
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, corners, gl.STATIC_DRAW);
    for (const [i, size, from] of [[0, 3, 0], [1, 4, 3], [2, 4, 7]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 44, from * 4);
    }
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, tris, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
  }

  draw(all, own, counted) {
    const { gl, s } = this;
    gl.disable(gl.CULL_FACE);
    gl.useProgram(s.p);
    told(gl, s, { ...all, own });
    gl.bindVertexArray(this.vao);
    gl.drawElements(gl.TRIANGLES, this.count, gl.UNSIGNED_SHORT, 0);
    gl.bindVertexArray(null);
    counted.triangles += this.count / 3;
    counted.draws++;
  }
}

export class Barefoot {
  constructor(town, way, { touch = false, been = false } = {}) {
    const { landing, sea, top } = way;
    Object.assign(this, { town, way, touch, been, top, landing, clock: 0, pace: Raft.sails, afloat: true, aground: 0, high: 0, said: 0, turns: 0 });
    this.at = [landing[0] + sea[0] * Raft.off, landing[2] + sea[1] * Raft.off];
    this.yaw = Math.atan2(-sea[0], -sea[1]);
  }

  fwd(far) {
    return [this.at[0] + Math.sin(this.yaw) * far, this.at[1] + Math.cos(this.yaw) * far];
  }

  deep(far) {
    const [x, z] = this.fwd(far);
    return this.town.heightAt(x, z);
  }

  stone(solid, far) {
    const [x, z] = this.fwd(far);
    return solid.over(x, z, -0.5, 9) > -0.5;
  }

  get rides() {
    const t = this.clock;
    return { y: 0.1 * Math.sin(t * 0.9) + 0.05 * Math.sin(t * 1.7 + 1), pitch: 0.022 * Math.sin(t * 0.9 + 0.8), roll: 0.028 * Math.sin(t * 0.67) };
  }

  sails(dt, side, ahead, hurries, solid) {
    this.clock += dt;
    const before = this.yaw, wants = this.aground ? 0 : ahead < -0.3 ? -0.9 : hurries ? Raft.hurries : Raft.sails;
    this.yaw += clamp(side, -1, 1) * Raft.turns * dt * (this.aground ? 0 : 1);
    this.turns = this.yaw - before;
    this.pace += (wants - this.pace) * (1 - Math.exp(-dt * Raft.gathers * (this.pace > wants ? 3 : 1)));
    const from = [...this.at], step = this.pace * dt;
    this.at = this.fwd(step);
    if (this.pace > 0 && this.stone(solid, Raft.bow)) {
      this.at = from;
      this.pace = -0.7;
      return 'stone';
    }
    if (this.aground || (this.deep(Raft.bow) > Raft.grounds && this.pace >= 0)) {
      this.at = from;
      this.pace = 0;
      this.aground = ahead < -0.3 ? 0 : this.aground + dt;
    }
    return this.aground > 0.35 && (ahead > 0.3 || this.aground > 2.5) ? 'ashore' : null;
  }

  steps() {
    this.afloat = false;
    const [x, z] = this.fwd(Raft.bow + 0.7);
    return [x, Math.max(this.town.heightAt(x, z), -0.4) + 0.1, z];
  }

  feet() {
    const [x, z] = this.fwd(Raft.stern), { y, pitch } = this.rides;
    return [x + Math.cos(this.yaw) * Raft.beside, y + Raft.deck - pitch * Raft.stern, z - Math.sin(this.yaw) * Raft.beside];
  }

  own() {
    const { y, pitch, roll } = this.rides, s = Math.sin(this.yaw), c = Math.cos(this.yaw), low = this.afloat ? y : -0.12, p = this.afloat ? pitch : 0.02, r = this.afloat ? roll : 0.015;
    return new Float32Array([c, r, -s, 0, p * s - r * c, 1, p * c + r * s, 0, s, -p, c, 0, this.at[0], low, this.at[1], 1]);
  }

  draw(all, counted, drawn) {
    this.drawn ??= new Drawn(drawn.gl);
    this.drawn.draw(all, this.own(), counted);
  }

  wades(body) {
    const under = body.water - body.at[1];
    return body.swims || under < 0.12 ? 1 : 1 - (1 - Raft.wades) * clamp(under / 0.6, 0.35, 1);
  }

  climbs(dt, at) {
    const share = clamp((at[1] - 2) / (this.top[1] - 2), 0, 1);
    this.high = Math.max(this.high, share);
    const there = Math.hypot(at[0] - this.top[0], at[2] - this.top[2]) < 24 && at[1] > this.top[1] - 2.5, came = there && !this.been;
    this.been ||= there;
    if (this.been) this.dusk = Math.min(1, (this.dusk ?? 0) + dt / 55);
    return came;
  }

  hour(was) {
    if (this.free) return was;
    const going = 0.1 + 0.3 * soft(this.high);
    return Math.max(was, going + (0.86 - going) * soft(this.dusk ?? 0));
  }

  says(at) {
    const { way, said } = this, near = (p, far) => Math.hypot(at[0] - p[0], at[2] - p[2]) < far && Math.abs(at[1] - p[1]) < 5;
    if (said < 1 && this.high > 0.02) return this.tells(1, 'Up, from pool to pool');
    if (said < 2 && near(way.row, 7)) return this.tells(2, 'Somebody hung these here. The water has turned them to stone. One peg is free.');
    if (said < 3 && this.been && near(way.rim, 3)) return this.tells(3, 'All of this the water has laid down, a hair at a time.');
    return null;
  }

  tells(n, words) {
    this.said = n;
    return words;
  }
}
