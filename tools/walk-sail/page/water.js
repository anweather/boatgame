// The open sea as the hull feels it: the very waves the rules float her on (their ways, lengths, heights and phases come from the worker each frame), summed at each corner of a round sheet that is fine at one's feet and coarse at the horizon, lower over a shoal as the hull's are, and turned to colour by the walk's own air. The wind is seen on it: where a gust is, the small ripples stand up and it goes dark.
import { Breakers } from './breakers.js';
import { again, linked, program, told } from './gl.js';
import { shared } from './shaders.js';

const Most = 64;
const sea = `
uniform vec4 wave[${Most}], size[${Most}];
uniform vec4 lies, middle;
uniform int many;
uniform float share;
vec2 worldOf(vec2 p) { vec2 v = p - middle.zw; return middle.xy + lies.xy * v.x + lies.zw * v.y; }
vec2 wayOf(vec2 w) { return vec2(dot(lies.xy, w), dot(lies.zw, w)); }`;
const vert = `${shared.heights}${sea}
uniform mat4 seen;
uniform vec3 eye;
layout(location=0) in vec3 place;
out vec3 at;
out vec2 wet, slope;
out float torn, up, bed;
void main() {
  vec2 rest = eye.xz + place.xy, w = worldOf(rest), shift = vec2(0.0), lean = vec2(0.0), end = grid.xy + (gridSize - 1.0) * grid.z;
  bool charted = all(greaterThan(rest, grid.xy)) && all(lessThan(rest, end));
  bed = charted ? heightAt(rest) : -30.0;
  float rough = share * mix(0.15, 1.0, clamp((-bed - 0.2) / 3.0, 0.0, 1.0)), high = 0.0, xx = 1.0, xz = 0.0, zz = 1.0;
  for (int i = 0; i < many; i++) {
    float shown = smoothstep(3.0, 7.0, 6.2831853 / (wave[i].z * place.z));
    if (shown <= 0.0) continue;
    float f = wave[i].z * dot(wave[i].xy, w) - wave[i].w, s = sin(f), c = cos(f), a = size[i].x * shown, q = size[i].y * shown;
    shift += wave[i].xy * (q * c);
    high += a * s;
    lean += wave[i].xy * (a * wave[i].z * c);
    float fold = q * wave[i].z * s;
    xx -= fold * wave[i].x * wave[i].x;
    xz -= fold * wave[i].x * wave[i].y;
    zz -= fold * wave[i].y * wave[i].y;
  }
  torn = mix(1.0, xx * zz - xz * xz, share);
  slope = wayOf(lean) * rough;
  up = high * rough;
  wet = w;
  at = vec3(rest.x, up, rest.y);
  at.xz += wayOf(shift) * rough;
  gl_Position = seen * vec4(at, 1.0);
  gl_Position.z = min(gl_Position.z, gl_Position.w * 0.99999);
}`;
const Ripples = Array.from({ length: 5 }).reduce(({ lines, wide, tall, turn }, _, k) => {
  const [c, s, each, runs] = [Math.cos(turn), Math.sin(turn), 6.2832 / wide, Math.sqrt((9.8 * 6.2832) / wide)].map((v) => v.toFixed(7));
  return { lines: [...lines, `  sum += rippled(p, vec2(blows.x * ${c} - blows.y * ${s}, blows.x * ${s} + blows.y * ${c}), ${(k * 1.9).toFixed(1)}, ${each}, ${runs}, ${tall.toFixed(7)}, ${(wide * 17).toFixed(5)} * near - 0.12);`], wide: wide * 0.6, tall: tall * 0.92, turn: -turn * 1.25 + 0.21 };
}, { lines: [], wide: 1.15, tall: 0.05, turn: -0.5 }).lines.join('\n');
const frag = `${shared.air}${shared.lit}${sea}
uniform vec4 gust[5], hull;
uniform vec2 wind, hullWay;
uniform vec3 shallow, deepest;
uniform float clearTo, fold, gusty;
uniform vec3 wakes[24];
uniform vec4 wakeIn;
#ifdef SQUALL
uniform vec4 squallAt, squallWay;
float squalled(vec2 p) {
  vec2 d = p - squallAt.xy;
  float across = d.x * squallWay.y - d.y * squallWay.x, up_ = -dot(d, squallWay.xy) - squallAt.z + 5.0 * sin(across * 0.071) + 2.5 * sin(across * 0.23 + 1.3) + 16.0 * (noise(p * 0.11) - 0.5);
  return smoothstep(-4.0, 15.0, up_) * (1.0 - smoothstep(squallWay.w - 26.0, squallWay.w, up_)) * (1.0 - smoothstep(squallWay.z * 0.35, squallWay.z, abs(across))) * min(squallAt.w, 1.0);
}
#endif
#ifdef PUFFS
uniform vec4 puff[4];
float puffed(vec2 p) {
  float most = 0.0;
  for (int i = 0; i < 4; i++) most = max(most, puff[i].w * (1.0 - smoothstep(0.55, 1.0, length(p - puff[i].xy) / max(puff[i].z, 0.1))));
  return most;
}
#endif
#ifdef REEF
uniform vec4 reef[12];
float reefed(vec2 p) {
  float rough = 3.4 * (noise(p * 0.3) - 0.5) + 1.8 * (noise(p * 1.1) - 0.5), most = 0.0;
  for (int i = 0; i < 12; i++) most = max(most, reef[i].z <= 0.0 ? 0.0 : 1.0 - smoothstep(-2.2, 2.6, length(p - reef[i].xy) - reef[i].z + rough));
  return most;
}
#endif
in vec3 at;
in vec2 wet, slope;
in float torn, up, bed;
out vec4 colour;
float gustAt(vec2 p) {
  float n = 0.0;
  for (int i = 0; i < 5; i++) n += gust[i].w * sin(dot(gust[i].xy, p) + gust[i].z);
  return clamp(n * 2.4, -1.0, 1.4);
}
vec2 rippled(vec2 p, vec2 way, float salt, float each, float runs, float tall, float shown) {
  if (shown <= 0.0) return vec2(0.0);
  return way * (cos(dot(p, way) * each + 1.5 * sin(dot(p, vec2(-way.y, way.x)) * each / 2.7 + salt) - clock * runs) * tall * min(shown, 1.0));
}
vec2 ripples(vec2 p, vec2 blows, float far, float much) {
  float near = 1.0 / max(far, 1.0);
  vec2 sum = vec2(0.0);
${Ripples}
  return sum * much;
}
void main() {
  vec3 to = at - eye;
  float far = length(to), deep = at.y - bed;
  if (deep < 0.0) discard;
  float blows = gustAt(wet), streaks = noise(vec2(dot(wet, vec2(-wind.y, wind.x)) * 0.22, dot(wet, wind) * 0.05 - clock * 0.35)), paw = smoothstep(0.15, 1.0, blows * 0.75 + 0.75 * (streaks - 0.45)) * gusty;
#ifdef SQUALL
  float dark = squalled(wet);
  paw = max(paw, dark * (0.8 + 0.5 * streaks));
#endif
#ifdef PUFFS
  float gusts_ = puffed(wet);
  paw = max(paw, gusts_ * (0.85 + 0.5 * streaks));
#endif
  vec2 fine = wayOf(ripples(wet, wind, far, 0.55 + 1.15 * paw));
  vec2 lean = slope + fine;
  vec3 n = normalize(vec3(-lean.x, 1.0, -lean.y)), ray = to / far;
  vec3 flipped = reflect(ray, n);
  flipped.y = abs(flipped.y);
  float facing = clamp(dot(-ray, n), 0.0, 1.0), rough = 0.05 + 0.11 * paw + clamp(far / 900.0, 0.0, 0.16), fresnel = 0.02 + 0.98 * pow(1.0 - facing, 5.0) / (1.0 + 7.0 * rough);
  vec3 seenIn = normalize(vec3(flipped.x, flipped.y + rough * 1.6, flipped.z));
  vec3 mirrored = airOf(seenIn) * (1.0 - 0.28 * paw);
  float sun = clamp(sunWay.y, 0.0, 1.0) * 0.6 + 0.25, through = pow(clamp(dot(ray, sunWay) * 0.5 + 0.5, 0.0, 1.0), 3.0) * clamp(up * 1.4 + 0.25, 0.0, 1.2);
  vec3 body = mix(shallow, deepest, 1.0 - exp(-2.3 * deep / clearTo)) * (sunLight * sun * 0.62 + low * 0.45);
  body += shallow * sunLight * through * 0.16;
#ifdef REEF
  float shoal = reefed(wet), coral = shoal > 0.0 ? noise(wet * 0.9) * 0.6 + noise(wet * 2.7) * 0.4 : 0.0;
  body = mix(body, mix(vec3(0.42, 0.78, 0.62), vec3(0.3, 0.24, 0.13), smoothstep(0.5, 0.75, coral)) * (sunLight * sun * 0.62 + low * 0.45), 0.85 * shoal);
  fresnel *= 1.0 - 0.6 * shoal;
#endif
  vec3 c = mix(body, mirrored, fresnel);
#ifdef SQUALL
  c *= 1.0 - 0.56 * dark * (0.75 + 0.5 * streaks);
#endif
#ifdef PUFFS
  c *= 1.0 - 0.52 * gusts_ * (0.7 + 0.5 * streaks);
#endif
  float glint = max(dot(normalize(vec3(flipped.x, max(flipped.y, 0.02), flipped.z)), sunWay), 0.0), tight = mix(900.0, 90.0, clamp(rough * 4.0, 0.0, 1.0));
  c += sunLight * (0.16 + 0.12 * tight / 300.0) * pow(glint, tight) * (0.6 + 0.8 * noise(wet * 2.7 + clock * 0.8));
  float foams = clamp((fold - torn) / fold, 0.0, 1.0), lace = foams > 0.0 || deep < 0.45 ? fbm(wet * 1.3 + vec2(clock * 0.05, 0.0)) : 0.0, white = foams * smoothstep(0.35, 0.65, lace + foams * 0.5);
  float trail = 0.0;
  if (all(greaterThan(at.xz, wakeIn.xy)) && all(lessThan(at.xz, wakeIn.zw))) for (int i = 0; i < 23; i++) {
    if (wakes[i + 1].z <= 0.0) break;
    vec2 leg = wakes[i + 1].xy - wakes[i].xy, off = at.xz - wakes[i].xy;
    float u = clamp(dot(off, leg) / max(dot(leg, leg), 1e-4), 0.0, 1.0), old = mix(wakes[i].z, wakes[i + 1].z, u), d = length(off - leg * u) / (0.75 + old * 0.12);
    trail = max(trail, (1.0 - old / 14.0) * smoothstep(1.0, 0.2, d) * 0.8);
  }
  if (trail > 0.0) white = max(white, trail * hullWay.x * smoothstep(0.5, 0.78, fbm(wet * 2.3 + clock * 0.12) + 0.2 * trail));
  vec2 local = vec2(dot(at.xz - hull.xy, vec2(hull.w, -hull.z)), dot(at.xz - hull.xy, hull.zw));
  vec2 off = max(abs(local) - vec2(1.2, 2.0), 0.0);
  float beside = length(off), churn = smoothstep(0.55, 0.05, beside) * (0.12 + 0.7 * clamp(hullWay.x, 0.0, 1.0)) * (0.45 + 0.55 * step(0.0, local.y));
  if (churn > 0.0 && hull.x != 0.0) white = max(white, churn * smoothstep(0.5, 0.75, fbm(wet * 4.0 - wind * clock * 0.4) + 0.2 * churn));
  float shore = smoothstep(0.45, 0.05, deep) * (0.35 + 0.65 * sin(clock * 0.7 + 3.0 * noise(wet * 0.2)));
  white = max(white, shore * smoothstep(0.45, 0.7, lace + 0.1));
#ifdef SQUALL
  float soft_ = clamp((far - 12.0) / 70.0, 0.0, 1.0);
  if (dark > 0.0) white = max(white, dark * mix(1.0, 0.3, soft_) * smoothstep(0.56 - 0.16 * soft_, 0.72 + 0.22 * soft_, fbm(vec2(dot(wet, vec2(-wind.y, wind.x)) * 0.5, dot(wet, wind) * 1.4 - clock * 1.6))));
#endif
#ifdef REEF
  if (shoal > 0.0) white = max(white, shoal * smoothstep(0.52, 0.74, fbm(wet * vec2(0.34, 0.34) + wind * clock * 0.25) + 0.2 * sin(clock * 0.8 + dot(wet, wind) * 0.35)));
#endif
  vec3 foam = vec3(0.84, 0.89, 0.9) * (skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * (0.2 + 0.5 * clamp(sunWay.y, 0.0, 1.0)));
  c = mix(c, foam, clamp(white, 0.0, 1.0) * 0.85);
  colour = toned(hazed(c, at));
  colour.a = mix(0.62, 1.0, clamp(max(deep / 2.2, white), 0.0, 1.0));
}`;

export const fair = { vert, frag }, dark = { vert, frag: `#define SQUALL\n${frag}` }, reefs = { vert, frag: `#define REEF\n#define PUFFS\n${frag}` }, gusty = { vert, frag: `#define PUFFS\n${frag}` };

export class Water {
  constructor(gl, small) {
    Object.assign(this, { gl, small, wave: new Float32Array(Most * 4), size: new Float32Array(Most * 4), many: 0, trail: [], wakes: new Float32Array(72) });
    this.again();
    again(gl, this);
  }

  again() {
    Object.assign(this, { sheets: [], s: linked(this.gl, program(this.gl, fair)), dark: null, reefy: null, puffy: null, breaks: null });
  }

  laid(fineness) {
    const { gl, small } = this, which = small ? Math.round(fineness * 2) : 2;
    if (this.sheets[which]) return this.sheets[which];
    const at = [], tri = [], round = small ? [52, 68, 84][which] : 144, by = small ? [1.12, 1.095, 1.075][which] : 1.048, rings = [0];
    for (let r = 0.35; r < 45000; r *= r > 700 ? 1.35 : by) rings.push(r);
    rings.forEach((r, j) => {
      for (let i = 0; i < round; i++) {
        const a = ((i + (j & 1) * 0.5) / round) * Math.PI * 2;
        at.push(Math.sin(a) * r, Math.cos(a) * r, Math.max(0.12, (r * Math.PI * 2) / round, j ? r - rings[j - 1] : 0));
        if (!j) continue;
        const p = (j - 1) * round + i, q = (j - 1) * round + ((i + 1) % round), s = j * round + i, t = j * round + ((i + 1) % round);
        tri.push(...(j & 1 ? [p, s, q, q, s, t] : [p, s, t, p, t, q]));
      }
    });
    const vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(at), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 0, 0);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(tri), gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    return (this.sheets[which] = { vao, count: tri.length });
  }

  bank(waves) {
    this.many = waves.length;
    this.lowest = 2.2 + waves.reduce((sum, w) => sum + Math.abs(w[3]), 0);
    waves.forEach(([x, z, k, a, q], i) => (this.wave.set([x, z, k, 0], i * 4), this.size.set([a, q, 0, 0], i * 4)));
  }

  told({ phases, gusts, wind, frame, pose, speed, now, share = 1 }) {
    Object.assign(this, { share, beats: now % 3600 });
    for (let i = 0; i < this.many; i++) this.wave[i * 4 + 3] = phases[i];
    const blows = Math.hypot(wind[0], wind[2]) || 1, stern = pose.out([0, 0, -2]), last = this.trail[0];
    if (!last || Math.hypot(last[0] - stern[0], last[1] - stern[2]) > 0.9) this.trail.unshift([stern[0], stern[2], now]);
    if (this.trail.length > 24) this.trail.length = 24;
    this.wakes.fill(0);
    this.trail.forEach(([x, z, from], i) => now - from < 14 && this.wakes.set([x, z, Math.max(0.01, now - from)], i * 3));
    const run = this.trail.filter(([, , from]) => now - from < 14), [xs, zs] = [0, 1].map((k) => run.map((t) => t[k]));
    this.wakeIn = run.length > 1 ? [Math.min(...xs) - 2.6, Math.min(...zs) - 2.6, Math.max(...xs) + 2.6, Math.max(...zs) + 2.6] : [0, 0, 0, 0];
    Object.assign(this, { gusts, wind: [wind[0] / blows, wind[2] / blows], frame, hull: [pose.at[0], pose.at[2], Math.sin(pose.yaw), Math.cos(pose.yaw)], hullWay: [Math.min(1, speed / 3), 0] });
  }

  readies() {
    this.dark ??= program(this.gl, dark);
  }

  readiesPuffs() {
    this.puffy ??= program(this.gl, gusty);
  }

  readiesReef() {
    this.reefy ??= program(this.gl, reefs);
    this.breaks ??= new Breakers(this.gl);
  }

  shoalsIn(frame) {
    return Float32Array.from({ length: 48 }, (_, i) => {
      const shoal = this.reef[i >> 2];
      return !shoal || i % 4 === 3 ? 0 : i % 4 === 2 ? shoal[2] : frame.here(shoal[0], shoal[1])[i % 4];
    });
  }

  crossed() {
    this.trail = [];
  }

  draw(all, counted) {
    const squalls = !!this.squall;
    if (squalls) this.readies();
    if (this.squall && !this.dark.at) this.dark = linked(this.gl, this.dark);
    if (this.reef && !squalls) this.readiesReef();
    if (this.reef && !squalls && !this.reefy.at) this.reefy = linked(this.gl, this.reefy);
    const puffs = squalls ? null : this.puffs;
    if (puffs) this.readiesPuffs();
    if (puffs && !this.reef && !this.puffy.at) this.puffy = linked(this.gl, this.puffy);
    const { gl, frame: f, squall } = this, reef = squalls ? null : this.reef, s = squall ? this.dark : reef ? this.reefy : puffs ? this.puffy : this.s, sea = [0.2, 0.74, 0.7, 0.016, 0.2, 0.33].map((c) => c ** 2.2);
    if (!this.many || !f) return;
    gl.useProgram(s.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.disable(gl.CULL_FACE);
    if (reef || puffs) told(gl, s, { puff: Float32Array.from({ length: 16 }, (_, i) => puffs?.[i >> 2]?.[i % 4] ?? 0) });
    if (reef) told(gl, s, { reef: Float32Array.from({ length: 48 }, (_, i) => (i % 4 < 3 ? (reef[i >> 2]?.[i % 4] ?? 0) : 0)) });
    if (squall) told(gl, s, { squallAt: squall.at, squallWay: squall.way });
    told(gl, s, { ...all, heights: this.diked ?? all.heights, many: this.many, wave: this.wave, size: this.size, gust: this.gusts, wind: this.wind, hull: this.hull, hullWay: this.hullWay, wakes: this.wakes, wakeIn: this.wakeIn, fold: this.fold, gusty: this.share, share: this.share, lies: [f.side[0], f.side[1], f.ahead[0], f.ahead[1]], middle: [...f.at, ...f.middle], shallow: sea.slice(0, 3), deepest: sea.slice(3), clearTo: 9 });
    const { vao, count } = this.laid(all.fineness ?? 1);
    gl.bindVertexArray(vao);
    gl.drawElements(gl.TRIANGLES, count, gl.UNSIGNED_INT, 0);
    gl.bindVertexArray(null);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += count / 3;
    if (this.reef && !squalls) this.breaks.draw(all, counted, this.shoalsIn(f), this.beats);
    this.veil?.draw(all, counted);
    this.after?.drawsAfter(all, counted);
  }
}
