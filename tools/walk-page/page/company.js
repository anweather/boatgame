// Who passes in a day above the clouds (day.js; when and where is dayplan.js's `companyAt`): a boy and his goats go up the street below at first light, somebody lets a kite up when the sun is high, two sit down beside one before the sunset, and one goes round with a light at dusk. The people are the town's own; the goats, the kite's hand and the small flames are here.
import { linked, program, told } from './gl.js';
import { Villager } from './life.js';
import { Stride } from './people.js';
import { shared } from './shaders.js';
import { companyAt, Lights, own } from './dayplan.js';

const goat = {
  vert: `uniform mat4 seen;
uniform vec4 moved;
uniform vec3 how;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec2 leg;
out vec3 at, normal;
out float dark;
void main() {
  vec3 p = place;
  p.z += leg.x * 0.17 * sin(how.y + leg.x * 3.14159 * step(0.0, leg.x)) * clamp(1.0 - p.y / 0.5, 0.0, 1.0) * step(0.5, abs(leg.x));
  p.y += 0.018 * sin(how.y * 2.0);
  p *= how.x;
  float s = sin(moved.w), c = cos(moved.w);
  at = vec3(p.x * c + p.z * s, p.y, p.z * c - p.x * s) + moved.xyz;
  normal = vec3(facing.x * c + facing.z * s, facing.y, facing.z * c - facing.x * s);
  dark = leg.y;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}
uniform vec3 how;
in vec3 at, normal;
in float dark;
out vec4 colour;
void main() {
  vec3 n = normalize(normal), own = mix(mix(vec3(0.62, 0.58, 0.5), vec3(0.2, 0.12, 0.07), how.z), vec3(0.09, 0.07, 0.05), dark);
  colour = toned(hazed(own * (skyLight(n) * 0.9 + sunLight * clamp(dot(n, sunWay), 0.0, 1.0)), at));
}`,
};

const flame = {
  vert: `uniform mat4 seen;
uniform vec3 eye;
uniform vec4 lies;
out vec2 on;
void main() {
  on = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  vec3 way = normalize(lies.xyz - eye), side = normalize(cross(vec3(0.0, 1.0, 0.0), way)), up = cross(way, side);
  gl_Position = seen * vec4(lies.xyz + (side * on.x + up * on.y) * lies.w, 1.0);
}`,
  frag: `uniform float much;
in vec2 on;
out vec4 colour;
void main() {
  float off = length(on), core = smoothstep(0.16, 0.05, off), halo = pow(max(0.0, 1.0 - off), 2.6);
  colour = vec4((vec3(1.0, 0.86, 0.55) * core + vec3(1.0, 0.55, 0.2) * halo * 0.42) * much, 1.0);
}`,
};

const Unseen = { herd: { goats: [{ at: [0, -900, 0], yaw: 0, aside: 0, size: 1, dark: 0, k: 0 }] }, kite: { much: 1, from: [0, -900, 0], blue: false } };

export const companySources = [goat, flame];

function goatMade() {
  const out = [], box = ([x, y, z], [w, h, d], leg = 0, dark = 0, tilt = 0) => {
    const c = Math.cos(tilt), s = Math.sin(tilt), lean = ([a, b, e]) => [a, b * c - e * s, e * c + b * s];
    for (const [n, a, b] of [[[1, 0, 0], [0, 1, 0], [0, 0, 1]], [[0, 1, 0], [1, 0, 0], [0, 0, 1]], [[0, 0, 1], [1, 0, 0], [0, 1, 0]]]) for (const e of [-1, 1]) for (const [i, j] of [[-1, -1], [1, -1], [1, 1], [-1, -1], [1, 1], [-1, 1]]) {
      const p = lean(n.map((v, k) => ((v * e + a[k] * i + b[k] * j) * [w, h, d][k]) / 2)), f = lean(n.map((v) => v * e));
      out.push(p[0] + x, p[1] + y, p[2] + z, ...f, leg, dark);
    }
  };
  box([0, 0.62, 0], [0.3, 0.34, 0.74]);
  box([0, 0.58, -0.1], [0.36, 0.3, 0.42]);
  box([0, 0.84, 0.42], [0.15, 0.4, 0.18], 0, 0, 0.5);
  box([0, 1.02, 0.6], [0.14, 0.16, 0.3], 0, 0, 0.35);
  box([0, 0.86, 0.7], [0.05, 0.14, 0.05], 0, 1);
  for (const e of [-1, 1]) {
    box([0.05 * e, 1.18, 0.47], [0.035, 0.26, 0.05], 0, 1, -0.5);
    box([0.12 * e, 1.04, 0.5], [0.12, 0.04, 0.07]);
    box([0.1 * e, 0.24, 0.27], [0.07, 0.5, 0.08], e, 0.5);
    box([0.1 * e, 0.24, -0.29], [0.07, 0.5, 0.08], -e, 0.5);
  }
  box([0, 0.8, -0.4], [0.07, 0.13, 0.06], 0, 0, -0.4);
  return new Float32Array(out);
}

export class Company {
  constructor(gl, { folk, facts, number, flier, before = null }) {
    Object.assign(this, { gl, flier, acts: folk.act, ...(before ? { ...before.drawn, drawn: before.drawn } : {}) });
    if (!before) this.readies();
    const grown = folk.looks.map((l, i) => i).filter((i) => !folk.looks[i].child), young = folk.looks.findIndex((l) => l.child), one = (n, l) => {
      const f = new Villager(folk, { k: 0, n: 5100 + 17 * number + n, l, at: [0, -999, 0], t: 0 }, 0, null, facts.cloths, facts.trims).figure;
      return Object.assign(f, { share: 1, went: 0 });
    }, pick = (n) => grown[Math.floor(own(number, 110 + n) * grown.length)];
    Object.assign(this, { boy: one(1, young < 0 ? pick(1) : young), two: [one(2, pick(2)), one(3, pick(3))], lights: one(4, pick(4)), flies: one(5, pick(5)) });
  }

  readies() {
    const { gl } = this, made = goatMade(), vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, made, gl.STATIC_DRAW);
    [[3, 0], [3, 12], [2, 24]].forEach(([size, from], k) => {
      gl.enableVertexAttribArray(k);
      gl.vertexAttribPointer(k, size, gl.FLOAT, false, 32, from);
    });
    gl.bindVertexArray(null);
    this.drawn = { goat: linked(gl, program(gl, goat)), flame: linked(gl, program(gl, flame)), empty: gl.createVertexArray(), vao, n: made.length / 8 };
    Object.assign(this, this.drawn, { drawn: this.drawn });
  }

  walks(f, now, dt, act = 'walking') {
    const far = Math.hypot(now.at[0] - f.at[0], now.at[2] - f.at[2]);
    f.at = [...now.at];
    f.yaw = f.went ? f.yaw + Math.atan2(Math.sin(now.yaw - f.yaw), Math.cos(now.yaw - f.yaw)) * (1 - Math.exp(-dt * 5)) : now.yaw;
    f.does(act, f.time);
    f.time += far < 3 ? (far * this.acts[act].seconds) / (Stride * f.frame.share * f.size) : 0;
    f.share = Math.min(1, f.share + dt / 0.6);
    f.went = 1;
    return f;
  }

  rests(f, act, yaw, dt, look = null) {
    f.does(act, f.time, 0.1);
    f.yaw += Math.atan2(Math.sin(yaw - f.yaw), Math.cos(yaw - f.yaw)) * (1 - Math.exp(-dt * 2.4));
    f.time += dt;
    f.share = Math.min(1, f.share + dt / 1.1);
    if (look !== null) f.headYaw += (Math.max(-1.1, Math.min(1.1, Math.atan2(Math.sin(look - f.yaw), Math.cos(look - f.yaw)))) - f.headYaw) * (1 - Math.exp(-dt * 1.4));
    return f;
  }

  steps(day, s, dt) {
    const now = (this.now = companyAt(day, s)), out = [];
    this.clock = (this.clock ?? 0) + dt;
    if (now.herd && !now.herd.boy.there) out.push(this.walks(this.boy, now.herd.boy, dt));
    now.two.forEach((p, k) => {
      const f = this.two[k];
      if (p.sits) f.at = [...p.at];
      out.push(p.sits ? this.rests(f, k ? 'arms round the knees, knees up' : 'hands in the lap, on the ground', 3.72 + 0.16 * k, dt, s % 23 < 5 ? 3.7 + (k ? -1.3 : 1.3) : 4.3) : this.walks(f, p, dt));
    });
    if (now.lamplighter) out.push(this.walks(this.lights, now.lamplighter, dt));
    if (now.kite.much > 0.01) {
      this.flies.at = [now.kite.from[0], 60, now.kite.from[2]];
      out.push(this.rests(this.flies, 'hauling', 3.9, dt));
    }
    return (this.figures = out);
  }

  draw(all, counted, first = false) {
    const { gl } = this, now = first && this.now ? { ...this.now, ...Unseen } : this.now;
    if (!now) return;
    if (now.herd) {
      gl.useProgram(this.goat.p);
      gl.disable(gl.CULL_FACE);
      told(gl, this.goat, all);
      gl.bindVertexArray(this.vao);
      for (const g of now.herd.goats) {
        const x = g.at[0] + Math.cos(g.yaw) * g.aside, z = g.at[2] - Math.sin(g.yaw) * g.aside;
        told(gl, this.goat, { moved: [x, g.at[1] + 0.05, z, g.yaw + 0.25 * Math.sin(this.clock * 0.8 + g.k * 2)], how: [g.size, (this.clock * 7.4) / g.size + g.k * 1.7, g.dark < 0.4 ? 1 : 0.1 * g.dark] });
        gl.drawArrays(gl.TRIANGLES, 0, this.n);
        counted.draws++;
      }
      gl.bindVertexArray(null);
    }
    if (now.kite.much > 0.03) {
      const reach = 6 + 90 * now.kite.much, drift = 0.1 * Math.sin(this.clock * 0.21), way = [-0.32 + drift, 0.44, -0.86], from = [now.kite.from[0], now.kite.from[1] + 0.2, now.kite.from[2]];
      this.flier({ from, way, length: reach, size: 6.4, blue: now.kite.blue }, all, counted);
    }
  }

  glows(all, counted) {
    const { gl, now } = this, flames = now ? [...Lights.map((l, k) => [...l, now.lit[k]]), ...(now.lamplighter ? [[now.lamplighter.at[0] + 0.3, now.lamplighter.at[1] + 1.1, now.lamplighter.at[2], 0.9]] : [])].filter((l) => l[3] > 0.01) : [];
    if (!flames.length) return;
    gl.useProgram(this.flame.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE);
    gl.depthMask(false);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.empty);
    told(gl, this.flame, all);
    flames.forEach(([x, y, z, much], k) => {
      told(gl, this.flame, { lies: [x, y, z, 1.9], much: much * (0.88 + 0.08 * Math.sin(this.clock * 6.1 + k * 2) + 0.06 * Math.sin(this.clock * 13.7 + k)) });
      gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
      counted.draws++;
    });
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }
}
