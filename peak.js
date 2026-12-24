// The city above the clouds on the page (the place `peak-hanging`): the sea of cloud under it, marched at half the picture's size and laid where nothing nearer stands, with other peaks' tips in it and a storm lit from inside at night; the grey when the eye itself is in the cloud; the water in the split-bamboo gutters, the nets that comb the cloud, the kites on their lines; and the lift: a basket that rises while a barrel of cloud water sinks. The clouds here are the page's own (Clouds) only until the game's stand (heaven.js, Peak.great), or for good with #own in the address. The rock is page/gorge.js's.
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';
import { Base } from './below.js';

const Wide = 512, Smooth = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v)), mix = (a, b, t) => a + (b - a) * t;
export const Top = -665, Falls = 9;
const GreatTop = -156;
const Rests = 4, Spans = [15500, 4700, 1240, 330], Highs = [230, 330, 92, 13], Storm = [-3300, -1700, 1350, 330], Drift = [3.1, 1.2];

const chance = (seed) => () => (seed = (seed * 16807) % 2147483647) / 2147483647;

let billowed = null;

function billows() {
  const data = new Uint8Array(Wide * Wide * 4), own = (cells, seed) => {
    const U = chance(seed), at = Array.from({ length: cells * cells }, () => [U(), U()]), out = new Float32Array(Wide * Wide);
    for (let j = 0; j < Wide; j++)
      for (let i = 0; i < Wide; i++) {
        const u = (i / Wide) * cells, v = (j / Wide) * cells, a = Math.floor(u), b = Math.floor(v);
        let best = 9;
        for (let q = -1; q < 2; q++)
          for (let p = -1; p < 2; p++) {
            const o = at[((b + q + cells) % cells) * cells + ((a + p + cells) % cells)], dx = a + p + o[0] - u, dz = b + q + o[1] - v, d = dx * dx + dz * dz;
            if (d < best) best = d;
          }
        out[j * Wide + i] = Math.max(0, 1 - best * 0.95);
      }
    return out;
  }, layers = [[5, 11], [13, 12], [31, 13], [67, 14], [4, 21], [9, 22]].map(([c, s]) => own(c, s)), put = (c, of) => {
    let lo = 1e9, hi = -1e9;
    const sum = new Float32Array(Wide * Wide);
    for (let k = 0; k < sum.length; k++) {
      for (const [l, w] of of) sum[k] += layers[l][k] * w;
      lo = Math.min(lo, sum[k]);
      hi = Math.max(hi, sum[k]);
    }
    for (let k = 0; k < sum.length; k++) data[k * 4 + c] = ((sum[k] - lo) / (hi - lo)) * 255;
  };
  put(0, [[0, 0.68], [1, 0.25], [2, 0.07]]);
  put(1, [[1, 0.62], [2, 0.28], [3, 0.1]]);
  put(2, [[4, 0.7], [5, 0.3]]);
  put(3, [[2, 0.55], [3, 0.45]]);
  return data;
}

const heights = `
uniform highp sampler2D billows;
uniform vec2 blown;
uniform vec4 stormAt;
uniform float swells;
const float Top = ${Top.toFixed(1)};
float highOf(vec2 p, float lod) {
  vec2 q = p + blown;
  float broad = textureLod(billows, q / ${Spans[0].toFixed(1)}, max(lod - 3.8, 0.0)).b, heads = textureLod(billows, q / ${Spans[1].toFixed(1)}, max(lod - 2.0, 0.0)).r, puffs = textureLod(billows, q / ${Spans[2].toFixed(1)}, lod).g;
  float grown = smoothstep(0.25, 0.8, broad), fine = lod < 2.5 ? textureLod(billows, q / ${Spans[3].toFixed(1)}, lod).a : 0.5;
  float h = Top - ${Highs[0].toFixed(1)} + ${Highs[0].toFixed(1)} * broad + ${Highs[1].toFixed(1)} * swells * heads * heads * (0.16 + 1.25 * grown) + ${Highs[2].toFixed(1)} * puffs * (0.35 + 0.8 * heads) + ${Highs[3].toFixed(1)} * fine * (0.5 + puffs);
  if (lod > 0.7) h += 1500.0 * smoothstep(0.7, 2.0, lod) * smoothstep(0.8, 1.0, textureLod(billows, q / 47000.0 + 0.37, max(lod - 5.4, 0.0)).b) * (0.35 + 0.75 * heads + 0.2 * puffs);
  vec2 s = (p - stormAt.xy) / stormAt.z;
  float r = dot(s, s);
  if (r < 6.0) h += stormAt.w * exp(-r * 1.3) * (0.6 + 0.75 * heads);
  return h;
}
float roughOf(vec2 p, float lod) {
  vec2 q = p + blown;
  float broad = textureLod(billows, q / ${Spans[0].toFixed(1)}, max(lod - 3.8, 0.0)).b, heads = textureLod(billows, q / ${Spans[1].toFixed(1)}, max(lod - 2.0, 0.0)).r, puffs = textureLod(billows, q / ${Spans[2].toFixed(1)}, lod).g;
  float h = Top - ${Highs[0].toFixed(1)} + ${Highs[0].toFixed(1)} * broad + ${Highs[1].toFixed(1)} * swells * heads * heads * (0.16 + 1.25 * smoothstep(0.25, 0.8, broad)) + ${Highs[2].toFixed(1)} * puffs * (0.35 + 0.8 * heads) + ${(Highs[3]*0.5).toFixed(1)} * (0.5 + puffs);
  if (lod > 0.7) h += 1500.0 * smoothstep(0.7, 2.0, lod) * smoothstep(0.8, 1.0, textureLod(billows, q / 47000.0 + 0.37, max(lod - 5.4, 0.0)).b) * (0.35 + 0.75 * heads + 0.2 * puffs);
  return h;
}`;

const marched = {
  vert: `
uniform mat4 back;
out vec3 way;
void main() {
  vec2 p = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0;
  way = back[0].xyz * p.x + back[1].xyz * p.y + back[3].xyz;
  gl_Position = vec4(p, 0.0, 1.0);
}`,
  frag: `${shared.air}${heights}
uniform vec4 flash, flashToo;
uniform vec4 tips[7];
uniform float steps, night, glory;
in vec3 way;
out vec4 colour;
const vec3 White = vec3(0.93, 0.945, 0.97);
vec3 litAt(vec3 p, vec3 ray, float h, float lod) {
  float e = 58.0 * exp2(0.8 * lod), hx = highOf(p.xz + vec2(e, 0.0), lod), hz = highOf(p.xz + vec2(0.0, e), lod);
  vec3 n = normalize(vec3(h - hx, e, h - hz));
  float over = 0.0;
  for (int k = 0; k < 4; k++) {
    float d = 95.0 * float(k + 1) * float(k + 1) * 0.7;
    vec3 q = p + sunWay * d;
    over += max(0.0, roughOf(q.xz, lod + 0.8 + 0.6 * float(k)) - q.y) / (95.0 + 0.35 * d);
  }
  float shade = exp(-0.85 * over), wrap = clamp(dot(n, sunWay) * 0.62 + 0.38, 0.0, 1.0), toward = max(dot(ray, sunWay), 0.0);
  float hollow = clamp((h - (Top - 90.0)) / 330.0, 0.0, 1.0), sky = mix(0.3, 0.78, hollow) * (0.7 + 0.3 * n.y);
  vec3 c = White * sunLight * (0.52 * shade * wrap + 0.06 * exp(-0.25 * over));
  c += White * sunLight * shade * pow(toward, 7.0) * 0.55 * (1.0 - 0.6 * wrap);
  c += White * (skyMean * 1.05 + skyRise * n.y * 0.8) * sky * 0.8 + glow * 0.16 * shade * (0.4 + 0.6 * pow(toward, 3.0));
  for (int k = 0; k < 2; k++) {
    vec4 f = k == 0 ? flash : flashToo;
    if (f.w <= 0.0) continue;
    vec3 to = f.xyz - p;
    float d = length(to);
    c += vec3(0.62, 0.72, 1.12) * f.w * exp(-d / 780.0) * (0.35 + 0.9 * clamp(dot(n, to / d) * -0.4 + 0.6, 0.0, 1.0)) * mix(1.25, 0.45, hollow);
  }
  return c;
}
void main() {
  vec3 ray = normalize(way);
  float T = 1.0, reach = 52000.0;
  colour = vec4(0.0);
  if (ray.y > 0.1 + max(0.0, -40.0 - eye.y) / 900.0) return;
  vec3 sum = vec3(0.0);
  float t = 0.0, tipAt = 1e9;
  vec3 tipSeen = vec3(0.0);
  vec2 flat_ = ray.xz / max(length(ray.xz), 1e-4);
  for (int k = 0; k < 7; k++) {
    vec2 to = tips[k].xy - eye.xz;
    float far = length(to);
    vec2 on = to / far;
    float facing = dot(flat_, on);
    if (facing < 0.5) continue;
    float s = far / (facing * max(length(ray.xz), 1e-4)), u = (flat_.x * on.y - flat_.y * on.x) * s * length(ray.xz), y = eye.y + ray.y * s, own = float(k) * 7.3;
    float edge = abs(u) * tips[k].w + 60.0 * (noise(vec2(u / 170.0 + own, own)) - 0.5) + 210.0 * abs(noise(vec2(u / 520.0 + own, 3.0)) - 0.5) * min(1.0, abs(u) / 300.0), up = tips[k].z - edge - y;
    if (up <= 0.0 || s > tipAt) continue;
    tipAt = s;
    float ridge = noise(vec2((u + 0.4 * up) / 140.0 + own, up / 330.0)), side = sign(u + 160.0 * (ridge - 0.5)), snow = smoothstep(0.42, 0.62, noise(vec2(u / 90.0, up / 60.0 + own)) + 0.25 - up / 2600.0);
    vec3 n = normalize(vec3(-on.x * 0.75, 0.55, -on.y * 0.75) + vec3(on.y, 0.0, -on.x) * side * -0.75);
    vec3 rock = mix(vec3(0.19, 0.165, 0.135) * (0.75 + 0.5 * ridge), vec3(0.72, 0.74, 0.78), snow * 0.75);
    tipSeen = rock * (sunLight * clamp(dot(n, sunWay), 0.0, 1.0) * 0.8 + skyLight(n) * 0.9);
  }
  if (t < reach) {
    float left = steps;
    for (int k = 0; k < 90; k++) {
      if (float(k) >= steps || t > reach || T < 0.05) break;
      vec3 p = eye + ray * t;
      float lod = clamp(log2(max(t, 1.0) / 2600.0), 0.0, 6.0), h = highOf(p.xz, lod), over = p.y - h, soft = 22.0 + 0.006 * t;
      if (tipAt < t) {
        float hazy = 1.0 - exp(-tipAt / 21000.0);
        sum += T * mix(tipSeen, airOf(vec3(ray.x, 0.02, ray.z)), hazy);
        T = 0.0;
        break;
      }
      if (over > soft) {
        t += max((over - soft * 0.5) / (max(-ray.y, 0.0) + 0.42 + 0.3 * smoothstep(5000.0, 14000.0, t)), 3.0 + 0.004 * t);
        continue;
      }
      float dens = smoothstep(soft, -soft * 0.6, over), step_ = 7.0 + 0.0062 * t, a = 1.0 - exp(-dens * step_ / (9.0 + 0.0032 * t));
      vec3 c = litAt(vec3(p.x, max(p.y, h - 30.0), p.z), ray, h, lod);
      float hazy = 1.0 - exp(-t / 24000.0);
      c = mix(c, airOf(vec3(ray.x, 0.015, ray.z)) + glow * 0.05, hazy);
      sum += T * a * c;
      T *= 1.0 - a;
      t += step_;
    }
    if (T > 0.05 && tipAt < 1e8) {
      sum += T * mix(tipSeen, airOf(vec3(ray.x, 0.02, ray.z)), 1.0 - exp(-tipAt / 21000.0));
      T = 0.0;
    }
    if (T > 0.0 && ray.y < -0.004) {
      sum += T * mix(airOf(vec3(ray.x, 0.015, ray.z)), White * (skyMean + sunLight * 0.3), exp(-t / 24000.0));
      T = 0.0;
    }
  }
  if (glory > 0.0 && T < 0.5) {
    float off = acos(clamp(dot(ray, -sunWay), -1.0, 1.0)) * 57.2958;
    if (off < 9.0) {
      vec3 rings = vec3(0.0);
      for (int k = 0; k < 3; k++) {
        vec3 r = (off - vec3(2.9, 2.5, 2.1) - vec3(2.5, 2.3, 2.1) * float(k)) / 0.42;
        rings += exp(-r * r) / (1.0 + 1.6 * float(k));
      }
      sum += rings * 0.2 * glory * sunLight.g + glory * 0.1 * exp(-off * off * 0.5);
    }
  }
  float a = 1.0 - T;
  colour = a > 0.002 ? vec4(toned(sum / a).rgb * a, a) : vec4(0.0);
}`,
};

const laid = {
  vert: `void main() { gl_Position = vec4(vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0, 1.0, 1.0); }`,
  frag: `uniform highp sampler2D made;
uniform vec2 screen;
out vec4 colour;
void main() {
  colour = texture(made, gl_FragCoord.xy / screen);
  colour.rgb += (fract(sin(dot(gl_FragCoord.xy, vec2(127.1, 311.7))) * 43758.5453) - 0.5) / 255.0;
}`,
};

export const strip = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec4 told_;
out vec3 at;
out vec4 more;
void main() {
  at = place;
  more = told_;
  gl_Position = seen * vec4(place, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
in vec3 at;
in vec4 more;
out vec4 colour;
void main() {
  float s = more.x - clock * (0.7 + 1.1 * more.z), fast = more.z;
  float a = noise(vec2(s * 5.0, more.y * 2.2 + 3.0)), b = noise(vec2(s * 13.0, more.y * 5.0)), c = noise(vec2(s * 5.4, more.y * 2.2 + 3.0));
  vec3 way = normalize(cross(dFdx(at), dFdy(at)) + vec3(0.0, 1e-9, 0.0));
  if (way.y < 0.0) way = -way;
  vec3 n = normalize(way + vec3((a - 0.5) * 0.7 + (b - 0.5) * 0.5, 0.0, (a - c) * 2.0 + (b - 0.5) * 0.5)), ray = normalize(at - eye), back_ = reflect(ray, n);
  back_.y = abs(back_.y);
  float glance = 0.06 + 0.94 * pow(1.0 - clamp(dot(-ray, n), 0.0, 1.0), 4.0), lit_ = sunned(at, way), white = smoothstep(0.62, 0.85, b * 0.6 + a * 0.45) * fast;
  vec3 seen_ = airOf(back_) * glance * 1.15 + sunLight * lit_ * pow(max(dot(back_, sunWay), 0.0), 90.0) * 3.0 + vec3(0.05, 0.07, 0.075) * skyLight(vec3(0.0, 1.0, 0.0)) + lampsAt(at, way).rgb * lamps * 0.25;
  seen_ += white * (skyLight(n) + sunLight * lit_ * 0.7) * 0.55;
  colour = vec4(toned(hazed(seen_, at)).rgb, 0.62 + 0.3 * white);
}`,
};

export const net = {
  vert: `uniform mat4 seen;
uniform float clock;
layout(location=0) in vec3 place;
layout(location=1) in vec4 told_;
layout(location=2) in vec3 across_;
out vec3 at;
out vec2 on;
void main() {
  float loose = told_.z, b = sin(clock * 1.3 + told_.x * 0.7 + told_.w) + 0.5 * sin(clock * 2.7 + told_.x * 1.9 - told_.y);
  at = place + across_ * loose * (0.55 + 0.17 * b);
  on = told_.xy;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
in vec3 at;
in vec2 on;
out vec4 colour;
void main() {
  float far = length(at - eye), wide = max(length(fwidth(on)), 1e-4), each = 0.11;
  vec2 q = abs(fract(on / each) - 0.5) * each;
  float thread = 0.006, line_ = max(smoothstep(thread + wide, thread, q.x), smoothstep(thread + wide, thread, q.y)), veil = smoothstep(0.02, 0.09, wide), much = mix(line_ * 0.85, 0.3, veil);
  float drop = step(0.72, hash(floor(on / each))) * smoothstep(0.03, 0.008, length(fract(on / each) - 0.5) * each) * (1.0 - veil), lit_ = sunned(at, vec3(0.0, 1.0, 0.0)), toward = pow(max(dot(normalize(at - eye), sunWay), 0.0), 5.0);
  vec3 c = vec3(0.5, 0.49, 0.46) * (skyLight(vec3(0.0, 0.4, 0.0)) * 0.9 + sunLight * lit_ * (0.35 + 1.5 * toward)) + drop * (sunLight * lit_ * 1.2 + 0.4 * airOf(vec3(0.0, 0.3, 1.0)));
  float dew = veil * step(0.93, hash(floor(on / 0.35) + floor(clock * 0.8 + hash(floor(on / 0.35)) * 9.0))) * lit_ * smoothstep(0.34, 0.08, length(fract(on / 0.35) - 0.5));
  c += dew * sunLight * 0.8;
  colour = vec4(toned(hazed(c, at)).rgb, clamp(much + drop + dew * 0.4, 0.0, 0.92));
}`,
};

const kite = {
  vert: `uniform mat4 seen;
uniform vec3 base, along, sideways, upward;
uniform float size;
layout(location=0) in vec4 corner;
out vec3 at;
out vec3 part;
void main() {
  at = base + (sideways * corner.x + upward * corner.y + along * corner.z) * size;
  part = vec3(corner.xy, corner.w);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
uniform vec3 tint;
uniform float trail;
in vec3 at, part;
out vec4 colour;
void main() {
  vec3 n = normalize(cross(dFdx(at), dFdy(at)) + vec3(0.0, 1e-9, 0.0));
  if (dot(n, eye - at) < 0.0) n = -n;
  float through = clamp(-dot(n, sunWay), 0.0, 1.0), rib = trail > 0.5 ? 0.0 : max(smoothstep(0.03, 0.012, abs(part.x)), smoothstep(0.035, 0.015, abs(part.y - 0.18)));
  vec3 own = mix(tint, vec3(0.16, 0.12, 0.08), rib * 0.8);
  vec3 c = own * (skyLight(n) + sunLight * (clamp(dot(n, sunWay), 0.0, 1.0) + 0.55 * through));
  colour = vec4(toned(hazed(c, at)).rgb, 1.0);
}`,
};

const string = {
  vert: `uniform mat4 seen;
uniform vec3 eye;
layout(location=0) in vec3 place;
layout(location=1) in vec4 other;
out vec3 at;
void main() {
  vec3 way = normalize(other.xyz - place + 1e-5), side = normalize(cross(way, eye - place) + vec3(0.0, 1e-6, 0.0)), p = place + side * other.w * max(0.012, distance(eye, place) * 0.00055);
  at = p;
  gl_Position = seen * vec4(p, 1.0);
}`,
  frag: `${shared.air}
in vec3 at;
out vec4 colour;
void main() { colour = vec4(toned(hazed(vec3(0.34, 0.3, 0.23) * (skyLight(vec3(0.0, 0.5, 0.0)) + sunLight * 0.4), at)).rgb, 0.8); }`,
};

function strips(runnels) {
  const at = [];
  for (const { round, line } of runnels) {
    let run = 0;
    for (let i = 1; i < line.length; i++) {
      const [a, b] = [line[i - 1], line[i]], way = b.map((v, k) => v - a[k]), far = Math.hypot(...way), flat = Math.hypot(way[0], way[2]) || 1, side = [way[2] / flat, 0, -way[0] / flat], fast = Math.min(1, Math.max(0.08, (-way[1] / far) * 1.6)), P = (u, s) => [...a.map((v, k) => v + way[k] * u + side[k] * s * round * 0.84 - (k === 1 ? round * 0.42 : 0)), run + far * u, s, fast, 0];
      at.push(...P(0, -1), ...P(1, -1), ...P(1, 1), ...P(0, -1), ...P(1, 1), ...P(0, 1));
      run += far;
    }
  }
  return at;
}

function sheets(nets) {
  const at = [], N = 14, M = 8;
  nets.forEach(({ a, b, drop }, n) => {
    const way = b.map((v, k) => v - a[k]), far = Math.hypot(...way), across = [way[2] / far, 0, -way[0] / far], P = (i, j) => {
      const u = i / N, v = j / M, sag = 0.5 * u * (1 - u);
      return [...a.map((c, k) => c + way[k] * u - (k === 1 ? drop * v + sag : 0)), u * far, v * drop, Math.sin(Math.PI * u) * Math.sin(Math.PI * Math.min(1, v * 0.9 + 0.05)), n * 2.1, ...across];
    };
    for (let i = 0; i < N; i++) for (let j = 0; j < M; j++) at.push(...P(i, j), ...P(i + 1, j), ...P(i + 1, j + 1), ...P(i, j), ...P(i + 1, j + 1), ...P(i, j + 1));
  });
  return at;
}

function buffered(gl, data, sizes, use = gl.STATIC_DRAW) {
  const vao = gl.createVertexArray(), buffer = gl.createBuffer(), each = sizes.reduce((a, b) => a + b, 0);
  gl.bindVertexArray(vao);
  gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
  gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(data), use);
  sizes.reduce((from, size, i) => {
    gl.enableVertexAttribArray(i);
    gl.vertexAttribPointer(i, size, gl.FLOAT, false, each * 4, from * 4);
    return from + size;
  }, 0);
  gl.bindVertexArray(null);
  return { vao, buffer, n: data.length / each };
}

export class Clouds {
  constructor(gl, small) {
    Object.assign(this, { gl, small, drift: Drift, data: (billowed ??= billows()), soon: program(gl, marched), told: gl.getExtension('KHR_parallel_shader_compile'), laid: linked(gl, program(gl, laid)), empty: gl.createVertexArray(), tips: [[-6200, 5600, -170, 0.95], [-11800, 1900, 60, 0.72], [-7900, -8800, -240, 0.9], [2900, -9900, -90, 0.86], [12800, -11800, 190, 0.62], [14500, 2600, 20, 0.8], [-19500, -6900, 320, 0.55]] });
    const t = (this.picture = gl.createTexture());
    gl.bindTexture(gl.TEXTURE_2D, t);
    gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, Wide, Wide, 0, gl.RGBA, gl.UNSIGNED_BYTE, this.data);
    gl.generateMipmap(gl.TEXTURE_2D);
    for (const [k, v] of [[gl.TEXTURE_WRAP_S, gl.REPEAT], [gl.TEXTURE_WRAP_T, gl.REPEAT], [gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  }

  read(x, z, span, c) {
    const u = ((((x / span) % 1) + 1) % 1) * Wide, v = ((((z / span) % 1) + 1) % 1) * Wide, i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j, at = (p, q) => this.data[((q % Wide) * Wide + (p % Wide)) * 4 + c] / 255;
    return mix(mix(at(i, j), at(i + 1, j), a), mix(at(i, j + 1), at(i + 1, j + 1), a), b);
  }

  blown(clock) {
    return this.drift.map((v) => v * clock);
  }

  high(x, z, clock, swells) {
    const qx = x + this.drift[0] * clock, qz = z + this.drift[1] * clock, broad = this.read(qx, qz, Spans[0], 2), heads = this.read(qx, qz, Spans[1], 0), puffs = this.read(qx, qz, Spans[2], 1);
    return Top - Highs[0] + Highs[0] * broad + Highs[1] * swells * heads * heads * (0.16 + 1.25 * Smooth((broad - 0.25) / 0.55)) + Highs[2] * puffs * (0.35 + 0.8 * heads) + Highs[3] * 0.5;
  }

  into(wide, deep) {
    if (this.wide === wide && this.deep === deep) return;
    const { gl } = this;
    if (this.made) {
      gl.deleteTexture(this.made);
      gl.deleteFramebuffer(this.frame);
    }
    Object.assign(this, { wide, deep, made: gl.createTexture(), frame: gl.createFramebuffer() });
    gl.bindTexture(gl.TEXTURE_2D, this.made);
    gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, wide, deep, 0, gl.RGBA, gl.UNSIGNED_BYTE, null);
    for (const [k, v] of [[gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE], [gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.frame);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, this.made, 0);
  }

  strikes(clock, night) {
    const beat = (k) => {
      const each = 4.3 + 2.1 * k, n = Math.floor((clock + k * 1.7) / each), at = clock + k * 1.7 - n * each, U = (s) => {
        const v = Math.sin(n * 127.1 + s * 311.7 + k * 74.7) * 43758.5453;
        return v - Math.floor(v);
      }, begin = 0.4 + U(1) * 2.2, d = at - begin, pulse = d < 0 ? 0 : Math.exp(-d * 5.5) * (0.55 + 0.45 * Math.sign(Math.sin(d * 46))) + 0.35 * Math.exp(-Math.abs(d - 0.32) * 13);
      return [Storm[0] + (U(2) - 0.5) * 1900, Top + 60 + U(3) * 260, Storm[1] + (U(4) - 0.5) * 1700, night * (0.07 + pulse) * (3.2 + 3.2 * U(5))];
    };
    return [beat(0), beat(1)];
  }

  ready() {
    if (this.marched) return true;
    if (this.told && !this.gl.getProgramParameter(this.soon, this.told.COMPLETION_STATUS_KHR)) return false;
    this.marched = linked(this.gl, this.soon);
    return true;
  }

  marches(all, swells, night, one, two) {
    const { gl } = this;
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.frame);
    gl.viewport(0, 0, this.wide, this.deep);
    gl.disable(gl.DEPTH_TEST);
    gl.disable(gl.BLEND);
    gl.useProgram(this.marched.p);
    told(gl, this.marched, { ...all, billows: this.picture, blown: this.blown(all.clock), glory: this.glory ?? 0, stormAt: [Storm[0], Storm[1], Storm[2], Storm[3] * (0.3 + 0.7 * swells)], swells, flash: one, flashToo: two, tips: this.tips.flat(), steps: this.small ? 38 : 64, night });
    gl.bindVertexArray(this.empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
  }

  draw(all, [wide, deep], counted, { swells, night }) {
    if (!this.ready()) return;
    const { gl } = this, share = this.small ? 0.4 : 0.44 - 0.06 * night, [one, two] = this.strikes(all.clock, night);
    if (all.inCloud > 0.985) return;
    this.into(Math.round(wide * share), Math.round(deep * share));
    const now = [...all.back, ...all.eye, all.sunLight[0], one[3], two[3], this.wide], still = this.was?.length === now.length && now.every((v, i) => Math.abs(v - this.was[i]) < (i > now.length - 4 ? 0.08 : 2e-4));
    if (!still || ++this.waited >= Rests) {
      Object.assign(this, { was: now, waited: 0 });
      this.marches(all, swells, night, one, two);
    }
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    gl.viewport(0, 0, wide, deep);
    gl.enable(gl.DEPTH_TEST);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.useProgram(this.laid.p);
    told(gl, this.laid, { made: this.made, screen: [wide, deep] });
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws += 2;
  }

  gone() {
    const { gl } = this;
    for (const t of [this.picture, this.made]) gl.deleteTexture(t);
    gl.deleteFramebuffer(this.frame);
    for (const p of [this.soon, this.laid.p]) gl.deleteProgram(p);
  }
}

const Blue = [0.035, 0.085, 0.3], Pale = [0.62, 0.58, 0.49];

export const peakSources = [marched, laid, strip, net, kite, string];

export class Peak {
  constructor(gl, town, small) {
    const said = town.facts.peak, faces = [[0, 0.72, 0], [-0.5, 0.18, -0.1], [0, 0.18, 0.05], [0.5, 0.18, -0.1], [0, -0.62, 0.02]], tri = [[0, 1, 2], [0, 2, 3], [1, 4, 2], [2, 4, 3]];
    Object.assign(this, { gl, said, small, down: 0, clouds: new Clouds(gl, small), wet: linked(gl, program(gl, strip)), nets: linked(gl, program(gl, net)), kites: linked(gl, program(gl, kite)), strings: linked(gl, program(gl, string)), water: buffered(gl, strips(said.runnels), [3, 4]), sheets: buffered(gl, sheets(said.nets), [3, 4, 3]), kite: buffered(gl, tri.flat().flatMap((i) => [...faces[i], 0]), [4]), string: buffered(gl, new Array(7 * 6 * 26 * said.kites.length).fill(0), [3, 4], gl.DYNAMIC_DRAW) });
  }

  greys(h, eye, clock, t) {
    const [x, y, z] = eye;
    this.swells = 0.62 + 0.5 * Smooth(t * 1.4) - 0.25 * Smooth((t - 1.2) / 0.6);
    this.night = Smooth((t - 1) / 0.7);
    const flown = this.heaven?.shows, top = flown ? this.heaven.top(y) : this.great ? GreatTop : this.clouds.high(x, z, clock, this.swells), floor = this.below ? Smooth((y - (Base - 46 + 22 * Math.sin(x / 31 + z / 47))) / 78) : 1, deep = Math.max(flown ? this.heaven.within : Smooth((top + 26 - y) / 62), flown ? Smooth((Base + 190 - y) / 90) : 0) * floor, light = 0.52 + 0.48 * Smooth((y - (top - 78)) / 72);
    this.inCloud = deep;
    this.top = top;
    this.under = !!this.below && y < (flown ? Base + 60 : Math.min(Base + 60, top));
    if (this.under) this.below.light(h);
    if (deep <= 0) return h;
    if (this.below) return this.whites(h, deep, Smooth((y - Base) / Math.max(120, top - Base)), x, y, z, clock);
    const lit = [0, 1, 2].map((c) => h.mean[c] * 0.79 * light), gold = Smooth((y - (top - 60)) / 60);
    this.grey = lit.map((v, c) => v + gold * h.sunLight[c] * 0.12);
    for (const k of ['high', 'low']) h[k] = h[k].map((v, c) => mix(v, lit[c] + gold * h.sunLight[c] * 0.12, deep));
    h.glow = h.glow.map((v) => mix(v, v * 0.35 * gold, deep));
    h.sunLight = h.sunLight.map((v) => v * mix(1, 0.05 + 0.3 * gold, deep));
    h.haze = [mix(h.haze[0], 4.5 + 26 * gold, Math.sqrt(deep)), mix(h.haze[1], 0.8, deep)];
    h.clouds = [h.clouds[0] * (1 - deep), ...h.clouds.slice(1)];
    if (h.stars) h.stars = h.stars.map((v) => v * (1 - deep));
    return h;
  }

  whites(h, deep, up, x, y, z, clock) {
    const rolls = 0.5 + 0.28 * Math.sin(x / 17 + z / 23 + y / 9) + 0.22 * Math.sin(x / 7.3 - y / 5.1 + clock * 0.4), gold = up ** 3, low = [0.4 + 0.42 * up + 0.16 * gold, 0.43 + 0.41 * up + 0.05 * gold, 0.47 + 0.4 * up - 0.08 * gold].map((v) => v * (0.9 + 0.12 * rolls)), high = low.map((v, c) => v * [1.32, 1.3, 1.27][c] + 0.03);
    for (const [k, to] of [['high', high], ['low', low]]) h[k] = h[k].map((v, c) => mix(v, to[c], deep));
    h.glow = h.glow.map((v, c) => mix(v, [0.3, 0.24, 0.15][c] * (0.25 + up), deep));
    h.mean = h.mean.map((v, c) => mix(v, low[c] * 0.62, deep));
    h.sunLight = h.sunLight.map((v) => v * mix(1, 0.05 + 0.3 * gold, deep));
    h.haze = [mix(h.haze[0], 7 + 13 * rolls + 30 * gold, Math.sqrt(deep)), mix(h.haze[1], 1.5, deep)];
    h.clouds = [h.clouds[0] * (1 - deep), ...h.clouds.slice(1)];
    if (h.stars) h.stars = h.stars.map((v) => v * (1 - deep));
    return h;
  }

  flying(below) {
    this.below = below;
    this.clouds.drift = [-6.4, -1.1];
    this.clouds.glory = 1;
    this.said = { ...this.said, kites: [] };
  }

  given(all) {
    const lit = [0, 1, 2].map((c) => mix(0.93 * (all.skyMean[c] * 0.85 + all.sunLight[c] * 0.3), this.grey?.[c] ?? 0, this.inCloud));
    const clearOf = this.heaven?.shows ? -5000 : this.great ? (this.inCloud > 0 ? GreatTop - 500 * (1 - this.inCloud) : -5000) : this.below ? this.clouds.high(40, 90, all.clock, this.swells) : this.top;
    Object.assign(all, { ...(this.below && this.inCloud > 0.25 ? { disc: 0 } : {}), inCloud: this.inCloud, cloudTop: clearOf, melts: this.below && !this.heaven?.shows ? 1 : 0, cloudLit: this.below ? [0, 1, 2].map((c) => mix(0.93 * (all.skyMean[c] * 0.7 + all.sunLight[c] * 0.28), all.low[c], Math.min(1, this.inCloud * 3))) : lit });
  }

  stands(eye) {
    return Math.max(0, ...this.said.kites.map((k) => Math.hypot(...k.from.map((v, i) => v - eye[i])) + k.length + 20 * k.size));
  }

  shifts(from, kind) {
    return kind === 'basket' ? [from[0], from[1] - this.down, from[2]] : [from[0], from[1] - ((this.hoist ? 120 : Rise) - this.down), from[2]];
  }

  draw(all, screen, counted) {
    if (this.heaven?.shows) {
      this.heaven.behind(all);
      return void counted.draws++;
    }
    if (!this.great) this.clouds.draw(all, screen, counted, this);
  }

  runs(all, eye, counted) {
    const { gl } = this;
    gl.disable(gl.CULL_FACE);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    for (const [s, piece] of [[this.wet, this.water], [this.nets, this.sheets]]) {
      gl.useProgram(s.p);
      told(gl, s, all);
      gl.bindVertexArray(piece.vao);
      gl.depthMask(piece === this.water);
      gl.drawArrays(gl.TRIANGLES, 0, piece.n);
      counted.triangles += piece.n / 3;
      counted.draws++;
    }
    gl.depthMask(true);
    this.flies(all, eye, counted);
    gl.disable(gl.BLEND);
    gl.bindVertexArray(null);
  }

  flies(all, eye, counted) {
    if (!this.said.kites.length) return;
    const { gl, said } = this, clock = all.clock, lines = [], placed = said.kites.map((k, i) => {
      const a = Math.sin(clock * 0.31 + i * 2.1), b = Math.sin(clock * 0.53 + i * 1.3), c = Math.sin(clock * 1.9 + i), way = [k.way[0] + 0.13 * a, k.way[1] + 0.08 * b, k.way[2] + 0.1 * b * a], far = Math.hypot(...way), at = k.from.map((v, q) => v + (way[q] / far) * k.length), along = way.map((v) => v / far), side0 = [along[2], 0, -along[0]], l = Math.hypot(...side0), roll = 0.22 * a + 0.1 * c, side = side0.map((v) => v / l), up0 = [along[1] * side[2] - along[2] * side[1], along[2] * side[0] - along[0] * side[2], along[0] * side[1] - along[1] * side[0]], up = up0[1] < 0 ? up0.map((v) => -v) : up0, sideways = side.map((v, q) => v * Math.cos(roll) + up[q] * Math.sin(roll)), high = up.map((v, q) => v * Math.cos(roll) - side[q] * Math.sin(roll)), upward = high.map((v, q) => v * 0.8 - along[q] * 0.6), P = (u) => k.from.map((v, q) => mix(v, at[q], u) - (q === 1 ? k.length * 0.1 * 4 * u * (1 - u) : 0));
      const put = (p, q) => {
        for (const [e, o, s] of [[p, q, -1], [q, p, 1], [q, p, -1], [p, q, -1], [q, p, -1], [p, q, 1]]) lines.push(...e, ...o, s);
      };
      for (let n = 0; n < 16; n++) put(P(n / 16), P((n + 1) / 16));
      const T = (n) => at.map((v, q) => v - upward[q] * k.size * 0.62 - (q === 1 ? n * 0.42 * k.size * 0.5 : 0) + along[q] * n * 0.16 * k.size + side[q] * 0.13 * k.size * n * 0.3 * Math.sin(clock * 2.3 - n * 0.75 + i));
      for (let n = 0; n < 10; n++) put(T(n), T(n + 1));
      return { k, at, along, sideways, upward };
    });
    gl.useProgram(this.kites.p);
    told(gl, this.kites, { ...all, trail: 0 });
    gl.bindVertexArray(this.kite.vao);
    for (const { k, at, along, sideways, upward } of placed) {
      told(gl, this.kites, { base: at, along, sideways, upward, size: k.size, tint: k.blue ? Blue : Pale });
      gl.drawArrays(gl.TRIANGLES, 0, this.kite.n);
      counted.draws++;
    }
    gl.useProgram(this.strings.p);
    told(gl, this.strings, all);
    gl.bindVertexArray(this.string.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.string.buffer);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, new Float32Array(lines));
    gl.drawArrays(gl.TRIANGLES, 0, lines.length / 7);
    counted.draws++;
  }

  gone() {
    const { gl } = this;
    this.clouds.gone();
    for (const p of [this.water, this.sheets, this.kite, this.string]) {
      gl.deleteVertexArray(p.vao);
      gl.deleteBuffer(p.buffer);
    }
    for (const s of [this.wet, this.nets, this.kites, this.strings]) gl.deleteProgram(s.p);
  }
}

export const Rise = 742, Lasts = 74, Grey = 26;

export const Outward = [Math.atan2(-94, -42), 0.1], turnsTo = (left) => Smooth((7 - left) / 6);

export class Lift {
  constructor(said) {
    Object.assign(this, { said, s: 0, away: false });
  }

  get down() {
    const u = Math.min(1, this.s / Lasts), slow = Grey / Lasts, first = 0.12;
    return Rise * (1 - (u < slow ? first * (u / slow) : first + (1 - first) * Smooth((u - slow) / (1 - slow))));
  }

  get there() {
    return this.s >= Lasts;
  }

  get left() {
    return Lasts - this.s;
  }

  step(dt, body, [vx, vz]) {
    const { basketAt: o, half } = this.said, reach = half - 0.32;
    this.s += dt;
    const x = Math.max(-reach, Math.min(reach, body.at[0] - o[0] + vx * dt)), z = Math.max(-reach, Math.min(reach, body.at[2] - o[2] + vz * dt)), sway = 0.05 * Math.sin(this.s * 0.9) * Math.min(1, this.down / 40);
    body.at = [o[0] + x + sway, o[1] - this.down, o[2] + z];
    Object.assign(body, { up: 0, stands: true, swims: false, kept: [...o] });
  }
}
