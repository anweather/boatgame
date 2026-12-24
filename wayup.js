// The way up to the city above the clouds on the page (the place `the-way-up`): how high the cloud lies on a day and at an hour, and what that does to everything one sees, near and far, by one sum of the air (aired) laid into every shader of the page while one is here; the light from the rain at the quay to the sun over the cloud; the rain, one's breath, one's own shadow on the cloud; and the basket, which goes both ways and has a brake. The rock is page/gorge.js's, the far sea of cloud the game's own (page/heaven.js) and, until that has come, the page's (page/peak.js).
import { linked, program, told } from './gl.js';
import { Peak, Top as DrawnTop } from './peak.js';
import { shared } from './shaders.js';

const soft = (a, b, v) => {
  const u = Math.max(0, Math.min(1, (v - a) / (b - a)));
  return u * u * (3 - 2 * u);
}, mix = (a, b, t) => a + (b - a) * t, mixed = (a, b, t) => a.map((v, i) => mix(v, b[i], t));

export const TrueTop = 2190, Edge = 8, Thick = 0.36, Rises = 100, Foot = 150, DayLong = 86400000;
export const Days = [{ top: 345 }, { top: 372 }, { top: 318 }, { top: 356 }, { top: 392 }, { top: 304 }, { top: 338 }, { top: 330, clear: true }, { top: 364 }];
export const dayOf = (ms) => Math.floor(ms / DayLong) % Days.length;

export function cloudOn(day, t) {
  const own = Days[((day % Days.length) + Days.length) % Days.length], hour = t < 1 ? mix(6, -4, t) : mix(-4, -14, Math.min(1, t - 1));
  return { top: own.top + hour, foot: own.clear ? 236 : Foot, clear: !!own.clear };
}

export const aired = (text) => text.replace(/vec3 hazed\(vec3 c, vec3 at\) \{[\s\S]*?\n\}/, `uniform vec4 band, bandDim, bandLit;
uniform float bandFalls, bandBare, bandGone;
uniform highp sampler2D cloudSeen;
uniform vec3 cloudScreen;
float bandRamp(float y, float a, float b) {
  float u = clamp(y, a, b) - a;
  return u * u / (2.0 * (b - a)) + max(y - b, 0.0);
}
float bandSum(float y) { return bandRamp(y, band.x, band.x + band.w) - bandRamp(y, band.y - ${Edge.toFixed(1)}, band.y); }
vec3 bandColour(float y, vec3 way) {
  float deep = max(band.y - y, 0.0), light = exp(-deep / bandLit.w), toward = pow(max(dot(way, sunWay), 0.0), 6.0);
  return mix(bandDim.rgb, bandLit.rgb, light) + glow * light * light * (0.35 + 1.4 * toward) * bandDim.w;
}
vec3 banded(vec3 c, vec3 at, float most) {
  if (bandBare > 0.5 && most < 1e4) return c;
  vec3 to = at - eye;
  float away = min(length(to), most), over = bandFalls * smoothstep(band.y - ${Edge.toFixed(1)}, band.y - 0.5, eye.y);
  vec3 way = normalize(to);
  float drop = way.y + over * length(way.xz), y1 = eye.y + drop * away, a = bandSum(eye.y), b = bandSum(y1), rise = y1 - eye.y;
  float deep = band.z * away * (abs(rise) > 0.05 ? (b - a) / rise : clamp((eye.y - band.x) / band.w, 0.0, 1.0) * clamp((band.y - eye.y) / ${Edge.toFixed(1)}, 0.0, 1.0));
  float share = 1.0 - exp(-deep * (1.0 - 0.6 * over / max(bandFalls, 0.001)));
  vec3 cloud = bandColour(eye.y + drop * min(away, 9.0), way);
  if (over > 0.0) {
    over /= bandFalls;
    share = max(share, over * smoothstep(band.y + 6.0, band.y - 44.0, at.y + 34.0 * (noise(at.xz / 37.0) + noise(at.zy / 14.0) - 1.0)) * smoothstep(24.0, 110.0, away));
    if (cloudScreen.z > 0.0) cloud = mix(cloud, texture(cloudSeen, gl_FragCoord.xy / cloudScreen.xy).rgb, over * cloudScreen.z);
  }
  return mix(c, cloud, share * (1.0 - bandGone));
}
vec3 hazed(vec3 c, vec3 at) {
  vec3 to = at - eye;
  float away = length(to), far = 1.0 - exp(-max(away - haze.y, 0.0) / haze.x);
  c = mix(c, airOf(normalize(vec3(to.x, abs(to.y) * 0.25 + 0.001, to.z))), far);
  return banded(c, at, 1e5);
}
#define THROUGH
#define shownThrough(p) clamp(banded(vec3(1.0), p, 1e5).g - banded(vec3(0.0), p, 1e5).g, 0.0, 1.0)`).replace('n * (0.08 + 0.2 * lean) + sunWay * 0.12', 'n * (0.6 + 1.6 * lean) + sunWay * 1.6').replace('vec3 c = skyOf(normalize(way));', 'vec3 c = banded(skyOf(normalize(way)), eye + normalize(way) * 6000.0, 6000.0);');

const over = {
  vert: `uniform mat4 back;
out vec3 way;
void main() {
  vec2 p = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0;
  way = back[0].xyz * p.x + back[1].xyz * p.y + back[3].xyz;
  gl_Position = vec4(p, 0.99999, 1.0);
}`,
  frag: `${shared.air}
in vec3 way;
out vec4 colour;
void main() {
  vec3 d = normalize(way), at = eye + d * 6000.0, none = banded(vec3(0.0), at, 6000.0), full = banded(vec3(1.0), at, 6000.0);
  float share = 1.0 - clamp(full.g - none.g, 0.0, 1.0);
  if (share < 0.004) discard;
  colour = vec4(toned(none / share).rgb, share);
}`,
};

const rain = {
  vert: `uniform mat4 seen;
uniform vec3 eye;
uniform float clock, wet, long_;
layout(location=0) in vec4 seed;
out float much;
out vec3 at;
void main() {
  int k = gl_VertexID % 6;
  vec2 c = vec2(k == 1 || k == 2 || k == 4 ? 1.0 : -1.0, k == 2 || k == 4 || k == 5 ? 1.0 : 0.0);
  const float Round = 9.0;
  float fast = 7.5 + 2.0 * seed.w;
  vec3 p = vec3(seed.x * 2.0 * Round, -fract(seed.y + clock * fast / 14.0) * 14.0, seed.z * 2.0 * Round);
  p.x += clock * 0.9;
  p.xz = mod(p.xz - eye.xz, 2.0 * Round) - Round + eye.xz;
  p.y += 8.0 + eye.y;
  vec3 down = normalize(vec3(0.12, -1.0, 0.02)), side = normalize(cross(down, eye - p));
  float far = distance(p, eye);
  at = p - down * c.y * long_ * (0.7 + 0.6 * seed.w) + side * c.x * max(0.0022, far * 0.0007);
  much = seed.w < wet ? smoothstep(0.5, 1.6, far) * smoothstep(Round, Round * 0.7, far) * (0.35 + 0.65 * c.y) : 0.0;
  gl_Position = much > 0.0 ? seen * vec4(at, 1.0) : vec4(2.0, 2.0, 2.0, 1.0);
}`,
  frag: `${shared.air}
in float much;
in vec3 at;
out vec4 colour;
void main() { colour = vec4(toned(skyLight(vec3(0.0, 1.0, 0.0)) * 1.35 + sunLight * 0.12).rgb, much * 0.3); }`,
};

const breath = {
  vert: `uniform mat4 seen;
uniform vec3 across, upward, from, on;
uniform float age;
layout(location=0) in vec4 seed;
out vec2 at;
out float much;
void main() {
  int k = gl_VertexID % 6;
  vec2 c = vec2(k == 1 || k == 2 || k == 4 ? 1.0 : -1.0, k == 2 || k == 4 || k == 5 ? 1.0 : -1.0);
  float own = clamp(age - 0.35 * abs(seed.w), 0.0, 3.0), far = 0.5 + 0.42 * (1.0 - exp(-own * 2.2));
  vec3 p = from + on * far + across * seed.x * 0.5 * own * 0.35 + upward * (seed.z * 0.3 * own * 0.3) + vec3(0.0, 0.05 * own, 0.0);
  p += (across * c.x + upward * c.y) * (0.05 + 0.12 * own);
  at = c;
  much = smoothstep(0.0, 0.25, own) * exp(-own * 1.5);
  gl_Position = seen * vec4(p, 1.0);
}`,
  frag: `in vec2 at;
in float much;
uniform vec3 pale;
uniform float cold;
out vec4 colour;
void main() {
  float r = dot(at, at);
  colour = vec4(pale, r < 1.0 ? (1.0 - r) * (1.0 - r) * much * 0.11 * cold : 0.0);
}`,
};

const shadow = {
  vert: over.vert.replace('0.99999', '0.995'),
  frag: `${shared.air}
uniform float own, below;
in vec3 way;
out vec4 colour;
float limb(vec2 p, vec2 a, vec2 b, float r) {
  vec2 q = p - a, l = b - a;
  return length(q - l * clamp(dot(q, l) / dot(l, l), 0.0, 1.0)) - r;
}
void main() {
  vec3 d = normalize(way), to = -sunWay;
  float facing = dot(d, to);
  if (facing < 0.9) discard;
  vec3 side = normalize(cross(vec3(0.0, 1.0, 0.0), to)), up = cross(to, side);
  vec2 p = vec2(dot(d, side), dot(d, up)) / facing * 10.0;
  float man = min(limb(p, vec2(0.0), vec2(0.0, -0.02), 0.12), min(limb(p, vec2(0.0, -0.36), vec2(0.0, -0.82), 0.3), min(limb(p, vec2(-0.1, -0.9), vec2(-0.2, -1.75), 0.09), limb(p, vec2(0.1, -0.9), vec2(0.2, -1.75), 0.09))));
  man = min(man, min(limb(p, vec2(-0.3, -0.36), vec2(-0.52, -0.95), 0.09), limb(p, vec2(0.3, -0.36), vec2(0.52, -0.95), 0.09)));
  float dark = smoothstep(0.16, -0.1, man), ray = 0.35 * exp(-max(man, 0.0) * 3.0) * smoothstep(0.35, 0.75, noise(vec2(atan(p.x, p.y) * 9.0, 2.0)));
  float away = acos(clamp(facing, -1.0, 1.0));
  vec3 x = away / (vec3(1.0, 0.82, 0.68) * 0.034), one = exp(-(x - 2.05) * (x - 2.05) * 5.0), two = 0.4 * exp(-(x - 3.75) * (x - 3.75) * 4.0);
  vec3 ringed = one + two + 0.35 * exp(-x * x * 0.8);
  float much = own * smoothstep(0.02, -0.06, d.y);
  colour = vec4(ringed * vec3(1.0, 0.92, 0.95) * much * 0.13 * below, clamp((dark * 0.6 + ray * 0.2) * much, 0.0, 0.7));
}`,
};

const Dim = 150, Far = 620, LoadedOne = 30, Drops = 2600, Puffs = 9, Breathes = 3.7;

const Turfs = [[0, [0.07, 0.1, 0.03]], [70, [0.065, 0.1, 0.028]], [90, [0.05, 0.062, 0.022]], [140, [0.05, 0.066, 0.02]], [165, [0.085, 0.13, 0.022]], [212, [0.09, 0.13, 0.025]], [240, [0.07, 0.085, 0.04]], [420, [0.12, 0.115, 0.06]]];
const keyed = (keys, v) => {
  const i = Math.max(1, keys.findIndex(([k]) => k >= v) === -1 ? keys.length - 1 : keys.findIndex(([k]) => k >= v)), [[a, from], [b, to]] = [keys[i - 1], keys[i]];
  return mixed(from, to, Math.max(0, Math.min(1, (v - a) / (b - a))));
};

export class WayUp extends Peak {
  constructor(gl, town, small) {
    super(gl, town, small);
    const said = town.facts.peak, seeds = new Float32Array(Drops * 4);
    for (let i = 0; i < seeds.length; i++) seeds[i] = (Math.sin(i * 91.7 + 3.1) * 47453.5453) % 1;
    for (let i = 0; i < Drops; i++) for (const c of [1, 3]) seeds[i * 4 + c] = Math.abs(seeds[i * 4 + c]);
    const vao = gl.createVertexArray(), buffer = gl.createBuffer();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
    gl.bufferData(gl.ARRAY_BUFFER, seeds, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 0, 0);
    gl.vertexAttribDivisor(0, 1);
    gl.bindVertexArray(null);
    Object.assign(this, { said, day: dayOf(Date.now()), drops: { vao, buffer }, pours: linked(gl, program(gl, rain)), breathes: linked(gl, program(gl, breath)), overs: linked(gl, program(gl, over)), casts: linked(gl, program(gl, shadow)) });
  }

  greys(h, eye, clock, t) {
    const [x, y] = eye, own = cloudOn(this.day, t), waves = 0.8 * Math.sin(clock * 0.21 + x * 0.03) + 0.5 * Math.sin(clock * 0.09 + 1.7), top = own.top + waves, sun = h.sunLight, mean = h.mean, bright = (mean[0] + mean[1] + mean[2]) / 3, out = soft(top - 9, top - 1, y), under = 1 - soft(own.foot, own.foot + 60, y);
    Object.assign(this, { top, y, own, t, out, under, night: soft(1, 1.7, t), swells: 0.62 });
    const white = [0, 1, 2].map((c) => mean[c] * 0.95 + sun[c] * 0.34), grey = [0.86, 0.95, 1.05].map((k) => k * (bright * 0.36 + 0.006)), dazzled = 1 + 0.55 * Math.exp(-(((y - (top - 4)) / 5) ** 2)) * (1 - this.night);
    this.air = { band: [own.foot, top, Thick, Rises], bandDim: [...grey.map((v, c) => v * mix(1, [1.12, 1.3, 1.04][c], soft(140, 175, y) * (1 - soft(208, 232, y)))), 0.5], bandLit: [...white.map((v) => v * dazzled), 34], bandFalls: 0.42, bandGone: 0, bandBare: own.clear && y < own.foot ? 1 : 0 };
    const clear = own.clear ? 1 : 0, wood = soft(76, 96, y) * (1 - soft(140, 175, y)), moss = soft(140, 175, y) * (1 - soft(205, 225, y)), light = Math.max(0, Math.exp(-(top - Math.min(y, top)) / 34));
    this.rains = clear ? 0 : 1;
    this.pouring = clear ? 0 : (1 - soft(8, 200, y)) * 0.8 * (1 - 0.72 * wood);
    if (out < 1) {
      const dim = mix(0.55 + 0.45 * clear, 1, light), k = dim * (1 + 0.18 * wood + 0.05 * moss), tint = [1 - 0.08 * wood - 0.1 * moss, 1, 0.98 - 0.14 * wood - 0.12 * moss];
      h.mean = mixed(mean.map((v, c) => v * k * tint[c] * (c === 2 ? 0.92 : 1)), mean, out);
      h.rise = mixed(h.rise.map((v) => v * 0.8 * k), h.rise, out);
      h.sunLight = sun.map((v) => v * mix(clear * under * 0.9 + 0.1 * light, 1, out));
      const lid = clear ? 0 : under;
      h.high = mixed(h.high, grey.map((v) => v * 1.12), lid);
      h.low = mixed(h.low, grey.map((v) => v * 1.12), lid);
      h.glow = h.glow.map((v) => v * mix(clear * under + 0.6 * light, 1, out));
      h.haze = [mix(h.haze[0], (this.small ? 130 : 320) - (this.small ? 40 : 190) * wood, lid), mix(h.haze[1], 14, lid)];
      if (h.stars) h.stars = h.stars.map((v) => v * mix(clear * under, 1, out));
      this.discs = out > 0.5 || (clear && under > 0.5);
    } else this.discs = true;
    this.inCloud = Math.max(1 - out, this.bank?.grey ?? 0);
    if (this.bank?.grey > 0) this.banks(h, eye, clock, this.bank);
    if (this.heaven) {
      Object.assign(this.heaven, { rests: y < top - 16, unseen: y < top - 9, bare: true, rim: 0.92, lift: (this.trueTop ?? TrueTop) - top, morning: t < 0 });
      if (this.heaven.clouds.mountain) this.heaven.clouds.mountain.top = 610 + this.heaven.lift;
    }
    return h;
  }

  banks(h, [x, y, z], clock, { grey, gold }) {
    const rolls = 0.5 + 0.3 * Math.sin(y / 6.1 + clock * 0.13) + 0.2 * Math.sin(y / 2.7 - clock * 0.31 + x + z), light = 0.52 + 0.48 * gold, lit = [0, 1, 2].map((c) => h.mean[c] * 0.79 * light + gold * h.sunLight[c] * 0.12);
    for (const k of ['high', 'low']) h[k] = mixed(h[k], lit, grey);
    h.glow = h.glow.map((v) => mix(v, v * 0.35 * gold, grey));
    h.sunLight = h.sunLight.map((v) => v * mix(1, 0.05 + 0.3 * gold, grey));
    h.haze = [mix(h.haze[0], 5 + 13 * rolls ** 2 + 26 * gold, Math.sqrt(grey)), mix(h.haze[1], 0.8, grey)];
    h.clouds = [h.clouds[0] * (1 - grey), ...h.clouds.slice(1)];
    if (h.stars) h.stars = h.stars.map((v) => v * (1 - grey));
    this.air.bandGone = grey;
    if (grey > 0.25) this.discs = false;
  }

  given(all) {
    const lit = [0, 1, 2].map((c) => 0.9 * (all.skyMean[c] * 0.85 + all.sunLight[c] * 0.3));
    Object.assign(all, this.air, { turf: keyed(Turfs, this.y), inCloud: this.inCloud, cloudTop: -4000, cloudLit: lit, ...this.seen_(all), disc: this.discs ? all.disc : 0 });
  }

  get fades() {
    return true;
  }

  hides(lo, hi, eye) {
    const { top, y } = this, foot = this.own.foot;
    const far = Math.hypot(...[0, 1, 2].map((c) => Math.max(lo[c] - eye[c], 0, eye[c] - hi[c])));
    if (y > top) return hi[1] < top - 75 || (this.small && far > Far);
    if (y > foot + 55 && y < top - 14) return far > 75;
    if (this.small && y < foot && !this.own.clear) return far > Dim;
    if (this.small && far > Far) return true;
    return y < foot && lo[1] > foot + 75 && far > 40;
  }

  seen_(all) {
    const made = this.heaven?.shows && this.heaven.clouds.targets?.toned;
    return made ? { cloudSeen: made.pictures[0], cloudScreen: [this.gl.canvas.width, this.gl.canvas.height, this.heaven.much] } : { cloudSeen: all.looks, cloudScreen: [1, 1, 0] };
  }

  get dayIs() {
    const { top, clear } = Days[this.day % Days.length];
    return clear ? 'the harbour lies in sun' : top < 325 ? 'the cloud lies low' : top > 360 ? 'the cloud lies high' : 'the cloud as it mostly lies';
  }

  under_([, y]) {
    return y > 76 && y < 216 ? 'moss' : 'tuff';
  }

  meets(life, [, y], clock) {
    const him = life?.all.find((v) => v.n === LoadedOne);
    if (!him) return;
    if (y < 200 || y > 330) this.metOn = null;
    if (y > 226 && y < 292 && !this.metOn) this.metOn = clock;
    const { way } = this.said, line = [];
    if (this.metOn && !him.way) {
      for (let k = 0; k < way.length; k += 3) if (way[k + 1] < 300 && way[k + 1] > 160) {
        const n = Math.min(way.length - 6, k), dx = way[n + 3] - way[n], dz = way[n + 5] - way[n + 2], far = Math.hypot(dx, dz) || 1;
        line.unshift([way[k] + (dz / far) * 0.45, way[k + 1] + 0.05, way[k + 2] - (dx / far) * 0.45]);
      }
      const along = [0];
      for (let i = 1; i < line.length; i++) along.push(along[i - 1] + Math.hypot(line[i][0] - line[i - 1][0], line[i][2] - line[i - 1][2]));
      Object.assign(him, { way: line, along, long: along.at(-1), pace: 0.95, act: 'carrying a basket', once: clock, behind: 0, circle: -99, last: undefined });
    } else if (!this.metOn && him.way) Object.assign(him, { way: undefined, once: undefined, last: undefined, beat: undefined });
  }

  shifts(from, kind) {
    return kind === 'basket' && this.lift ? from.map((v, i) => v + this.lift.off[i]) : from;
  }

  draw(all, screen, counted, over = 0) {
    if (this.out <= 0.001 || (this.heaven?.shows && this.heaven.much >= 1)) return;
    const world = all.eye[1] + over - this.top, high = [all.eye[0], DrawnTop - 40 + world * 3.2 + 150 * soft(4, 44, world), all.eye[2]];
    this.clouds.draw({ ...all, eye: high, inCloud: this.inCloud, ...this.air, bandLit: [1, 1, 1, 34], band: [0, -9e5, 0, 85] }, screen, counted, this);
  }

  whole(s, all, more, counted, instances = 0) {
    const { gl } = this;
    gl.useProgram(s.p);
    told(gl, s, { ...all, ...more });
    gl.bindVertexArray(this.drops.vao);
    if (instances) gl.drawArraysInstanced(gl.TRIANGLES, 0, 6, instances);
    else gl.drawArrays(gl.TRIANGLES, 0, 3);
    counted.draws++;
  }

  fogs(all, counted) {
    if (this.out >= 1 && this.y > this.top + 40) return;
    const { gl } = this;
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    this.whole(this.overs, all, {}, counted);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }

  casts_(all, counted) {
    const { gl } = this, much = soft(this.top - 4, this.top - 0.5, this.y) * (1 - 0.8 * soft(this.top + 30, this.top + 90, this.y));
    if (much <= 0.01) return;
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    this.whole(this.casts, all, { own: much, below: 1 - 0.55 * this.night }, counted);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }

  runs(all, eye, counted, cam, way) {
    super.runs(all, eye, counted);
    this.falls(all, eye, counted, cam, way);
  }

  falls(all, eye, counted, cam, way) {
    const { gl } = this;
    gl.disable(gl.CULL_FACE);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    if (this.pouring > 0.02) this.whole(this.pours, all, { wet: this.pouring, long_: 0.34 }, counted, this.small ? Drops / 2 : Drops);
    const cold = soft(110, 200, this.y) * (1 - 0.6 * this.out);
    if (cold > 0.05 && cam) this.whole(this.breathes, all, { across: cam.r, upward: cam.u, from: eye.map((v, i) => v - (i === 1 ? 0.13 : 0)), on: way, age: all.clock % Breathes, cold, pale: [0.93, 0.95, 0.97].map((v) => v * Math.min(1, 0.45 + 0.6 * Math.exp(-(this.top - Math.min(this.y, this.top)) / 40) - 0.35 * this.night)) }, counted, Puffs);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    gl.bindVertexArray(null);
  }

  gone() {
    super.gone();
    const { gl } = this;
    gl.deleteVertexArray(this.drops.vao);
    gl.deleteBuffer(this.drops.buffer);
    for (const s of [this.pours, this.breathes, this.overs, this.casts]) gl.deleteProgram(s.p);
  }
}

export const RideLasts = 240, HidesAt = 190, ShowsAt = 176, WaitsFor = 1.6, StopsIn = 1.4;

export class Basket {
  constructor(said) {
    const foot = said.basketAt, head = said.headAt;
    Object.assign(this, { said, foot, head, long: HidesAt - foot[1] + ShowsAt, gone: 0, end: 'foot', speed: 0, rides: false, waits: 0, held: 0 });
  }

  at(gone = this.gone) {
    const up = this.foot[1] + gone;
    return up < HidesAt ? [this.foot[0], up, this.foot[2]] : [this.head[0], this.head[1] - (this.long - gone), this.head[2]];
  }

  get off() {
    return this.at().map((v, i) => v - this.foot[i]);
  }

  rests(high) {
    if (this.rides) return;
    this.end = high > 240 ? 'head' : 'foot';
    this.gone = this.end === 'head' ? this.long : 0;
  }

  takes(at) {
    if (this.rides) return false;
    this.rests(at[1]);
    const o = this.at(), near = this.end === 'foot' ? this.said.half - 0.1 : this.said.half + 0.45;
    if (Math.abs(at[0] - o[0]) > near || Math.abs(at[2] - o[2]) > near || Math.abs(at[1] - o[1]) > 1.2) return false;
    Object.assign(this, { rides: true, waits: 0, speed: 0, held: 0, to: this.end === 'foot' ? 1 : -1 });
    return true;
  }

  step(dt, body, [vx, vz], brakes = false) {
    const reach = this.said.half - 0.3, was = this.at(), x = Math.max(-reach, Math.min(reach, body.at[0] - was[0] + vx * dt)), z = Math.max(-reach, Math.min(reach, body.at[2] - was[2] + vz * dt)), leans = brakes || (x > reach - 0.12 && vx > 0.3), pace = this.long / (RideLasts - 14), left = this.to > 0 ? this.long - this.gone : this.gone, begins = this.to > 0 ? this.gone : this.long - this.gone;
    this.waits += dt;
    this.held += ((leans ? 1 : 0) - this.held) * Math.min(1, dt * 5);
    const wants = this.waits < WaitsFor || leans ? 0 : pace * Math.min(1, 0.15 + begins / 9, 0.1 + left / 9);
    this.speed += Math.max(-dt * pace * StopsIn, Math.min((dt * pace) / 3, wants - this.speed));
    this.gone = Math.max(0, Math.min(this.long, this.gone + this.to * this.speed * dt));
    const now = this.at(), sway = 0.025 * Math.sin(this.waits * 1.1) * (this.speed / pace);
    body.at = [now[0] + x + sway, now[1] + 0.04, now[2] + z];
    Object.assign(body, { up: 0, stands: true, swims: false });
    const there = left < 0.02 && this.waits > WaitsFor + 1, out = this.to > 0 ? [-0.7071, 0.7071] : [-1, 0];
    if (there && vx * out[0] + vz * out[1] > 0.5) {
      Object.assign(this, { rides: false, end: this.to > 0 ? 'head' : 'foot' });
      const o = this.at(), far = this.to > 0 ? 2.2 : 1.75;
      body.set(o[0] + out[0] * far, o[1] + 0.3, o[2] + out[1] * far);
      return false;
    }
    if (this.waits < WaitsFor && this.gone === (this.to > 0 ? 0 : this.long) && vx * -1 > 0.5 && x <= -reach + 0.02 && this.to > 0) {
      this.rides = false;
      body.set(now[0] - 1.75, now[1] + 0.3, now[2] + z);
      return false;
    }
    return true;
  }
}
