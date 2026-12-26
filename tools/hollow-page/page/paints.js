// How the hollow is painted, told to the graphics card: rock, flowstone, rubble, board and cloth from sums; the lamps' light as it was laid into every corner; the sun's one beam worked out at every dot from its true way through the hole, on whatever it meets and in the dust of the air; black water; and the eye's slow opening to the dark.
import { personBurning, personShade, foot } from './shaders.js';
import { Chaired } from './with.js';

export const Moments = 5;

const chaired = (text) => (Chaired ? text : '');

const sums = `
${chaired('uniform vec4 slit;')}
uniform vec3 eye, sunWay, sunTint, skyTint, mouth;
uniform vec4 beam;
uniform float clock, dims, under, coveDay;
uniform vec4 hand[4], handTint[4];
uniform float momentOf[5];
float squared(float v) { return v * v; }
vec3 sure_(vec3 v) { float l = dot(v, v); return l > 1e-12 && l < 1e12 ? v / sqrt(l) : vec3(0.0, 1.0, 0.0); }
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float hash3(vec3 p) { p = fract(p * 0.1031); p += dot(p, p.zyx + 31.32); return fract((p.x + p.y) * p.z); }
float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1, 0)), f.x), mix(hash(i + vec2(0, 1)), hash(i + 1.0), f.x), f.y);
}
float noise3(vec3 p) {
  vec3 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(mix(hash3(i), hash3(i + vec3(1, 0, 0)), f.x), mix(hash3(i + vec3(0, 1, 0)), hash3(i + vec3(1, 1, 0)), f.x), f.y), mix(mix(hash3(i + vec3(0, 0, 1)), hash3(i + vec3(1, 0, 1)), f.x), mix(hash3(i + vec3(0, 1, 1)), hash3(i + vec3(1, 1, 1)), f.x), f.y), f.z);
}
float logged(float v) { return v <= 0.0 ? 0.0 : exp2(v * 20.0 - 14.0); }
vec2 offBeam(vec3 p) {
  vec3 q = p + sunWay * ((mouth.y - p.y) / sunWay.y);
  return q.xz - mouth.xz;
}
float rimmed(vec2 q) {
  float a = atan(q.y, abs(q.x) + abs(q.y) < 1e-4 ? 1e-4 : q.x);
  return beam.x * (1.0 + 0.05 * sin(a * 3.0 + 1.0) + 0.035 * sin(a * 7.0 + 4.0) + 0.02 * sin(a * 13.0));
}
${chaired(`float slitted(vec2 q) {
  return smoothstep(slit.y + 0.1, slit.y - 0.1, abs(q.x - slit.x)) * smoothstep(slit.z - 0.1, slit.z + 0.1, q.y) * smoothstep(slit.w + 0.1, slit.w - 0.1, q.y);
}`)}
float inBeam(vec3 p) {
  if (beam.y <= 0.0) return 0.0;
  vec2 q = offBeam(p);
  float soft = max(0.03, (mouth.y - p.y) / sunWay.y * 0.00465);
  return beam.y * smoothstep(rimmed(q) + soft, rimmed(q) - soft, length(q))${chaired(' * slitted(q)')};
}
vec3 dust(vec3 at) {
  if (beam.y <= 0.0) return vec3(0.0);
  vec3 way = at - eye;
  float far = max(length(way), 1e-4);
  way /= far;
  vec2 a = offBeam(eye), b = way.xz - sunWay.xz * (way.y / sunWay.y);
  float k = max(dot(b, b), 1e-7), h = dot(a, b), d = h * h - k * (dot(a, a) - beam.x * beam.x);
  if (d <= 0.0) return vec3(0.0);
  d = sqrt(d);
  float t0 = max((-h - d) / k, eye.y < 0.0 ? -eye.y / max(way.y, 1e-4) : 0.0), t1 = min((-h + d) / k, far);
  if (way.y > 0.0) t1 = min(t1, (mouth.y - eye.y) / way.y);
  if (t1 <= t0) return vec3(0.0);
  float sum = 0.0, step_ = (t1 - t0) / 5.0;
  for (int i = 0; i < 5; i++) {
    vec3 p = eye + way * (t0 + step_ * (float(i) + 0.5));
    vec2 q = offBeam(p);
    float edge = (1.0 - smoothstep(0.55, 1.0, length(q) / beam.x))${chaired(' * slitted(q)')};
    sum += edge * (0.55 + 0.9 * noise3(vec3(p.x * 0.33, p.y * 0.2 - clock * 0.05, p.z * 0.33 + clock * 0.03)));
  }
  float toward = dot(way, sunWay), phase = 0.55 + 1.6 * pow(max(toward, 0.0), 6.0);
  return sunTint * (sum * step_ * beam.z * phase * beam.y);
}
vec3 handed(vec3 p, vec3 n) {
  vec3 sum = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    if (hand[i].w <= 0.0) continue;
    vec3 d = hand[i].xyz - p;
    float two = max(dot(d, d), 1e-5);
    sum += handTint[i].rgb * (hand[i].w * (0.94 + 0.06 * sin(clock * 11.0 + float(i) * 2.0) * sin(clock * 6.3)) * clamp(dot(n, d) / sqrt(two) * 0.85 + 0.15, 0.0, 1.0) / (two + 0.12));
  }
  return sum;
}
uniform highp sampler3D airLamp, airWay, airSpot;
uniform vec3 airFrom, airSize;
uniform float misty;
vec3 mist(vec3 at) {
  vec3 way = at - eye, sum = vec3(0.0);
  float far = max(length(way), 1e-4), most = min(far, 230.0);
  way *= most / far;
  float off = 0.38 + 0.24 * hash(gl_FragCoord.xy);
  for (int i = 0; i < 10; i++) {
    vec3 p = (eye + way * ((float(i) + off) / 10.0) - airFrom) / airSize;
    vec4 s = textureLod(airSpot, p, 0.0);
    sum += textureLod(airLamp, p, 0.0).rgb * dims + sunTint * 0.6 * (s.x * momentOf[0] + s.y * momentOf[1] + s.z * momentOf[2] + s.w * momentOf[3]);
  }
  return sum * (most / 10.0 * misty);
}
vec3 aired(vec3 c, vec3 at) {
  float far = distance(at, eye);
  return c * exp(-far / 620.0) + dust(at) + mist(at);
}`;

const town = `
uniform highp sampler2D looks;
uniform vec3 lo;
uniform float unit;
uniform mat4 seen;
layout(location=0) in uvec3 place;
layout(location=1) in uvec2 made;
layout(location=2) in vec3 facing;
layout(location=3) in float open;
layout(location=4) in vec4 lamp;
layout(location=5) in vec3 from;
layout(location=6) in float day;
layout(location=7) in vec2 grain;
layout(location=8) in vec4 spotA;
layout(location=9) in float spotB;`;

export const hall = {
  vert: `${sums.replace('gl_FragCoord.xy', 'vec2(0.0)')}${town}
centroid out vec3 at, normal, lampLit, lampWay, along;
centroid out vec4 more;
flat out vec4 own;
flat out vec4 is;
void main() {
  at = lo + vec3(place) * unit;
  normal = facing;
  vec4 look = texelFetch(looks, ivec2(int(made.x), 0), 0);
  is = texelFetch(looks, ivec2(int(made.x), 1), 0);
  own = vec4(look.rgb, float(made.y) / 255.0);
  lampLit = lamp.rgb * logged(lamp.a);
  lampWay = from;
  along = vec3(grain.x, sqrt(max(0.0, 1.0 - dot(grain, grain))), grain.y);
  more = vec4(open, logged(day), logged(spotA.x) * momentOf[0] + logged(spotA.y) * momentOf[1] + logged(spotA.z) * momentOf[2] + logged(spotA.w) * momentOf[3] + logged(spotB) * momentOf[4], float(made.y) / 255.0);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${sums}
uniform highp sampler2DShadow shade;
uniform mat4 shadeAt;
centroid in vec3 at, normal, lampLit, lampWay, along;
centroid in vec4 more;
flat in vec4 own;
flat in vec4 is;
out vec4 colour;
float sunned(vec3 p, vec3 n) {
  float b = inBeam(p);
  if (b <= 0.0) return 0.0;
  vec3 q = (shadeAt * vec4(p + n * 0.05, 1.0)).xyz * 0.5 + 0.5;
  if (any(lessThan(q, vec3(0.0))) || any(greaterThan(q, vec3(1.0)))) return b;
  float s = 0.0;
  for (int i = 0; i < 4; i++) s += texture(shade, q + vec3((float(i & 1) - 0.5) * 0.0007, (float(i >> 1) - 0.5) * 0.0007, -0.0006));
  return b * s * 0.25;
}
vec3 bent(vec3 n, float h, float far) {
  vec3 dx = dFdx(at), dy = dFdy(at), a = cross(dy, n), b = cross(n, dx);
  float d = dot(dx, a);
  vec3 g = (a * dFdx(h) + b * dFdy(h)) * sign(d);
  vec3 r = abs(d) * n - g;
  return dot(r, r) > 1e-20 ? normalize(r) : n;
}
float walked(vec2 p, vec2 a, vec2 b) {
  vec2 d = b - a;
  float t = clamp(dot(p - a, d) / dot(d, d), 0.0, 1.0);
  return 1.0 - smoothstep(0.7, 2.6, length(p - a - d * t) + 1.1 * (noise(p * 0.5) - 0.5));
}
vec2 flagMiddle;
vec2 flagsBent(vec2 p, float wide) {
  vec2 q = p / wide;
  q.x += 0.3 * sin(p.y * 2.7 + 1.3);
  q.y += 0.3 * sin(q.x * 0.97);
  return q;
}
vec2 flagsStraight(vec2 q, float wide) {
  float y = (q.y - 0.3 * sin(q.x * 0.97)) * wide;
  return vec2((q.x - 0.3 * sin(y * 2.7 + 1.3)) * wide, y);
}
vec2 pavedSlope(vec2 p, float edge) {
  vec2 px = dFdx(p), py = dFdy(p), e = vec2(dFdx(edge), dFdy(edge));
  float whole = px.x * py.y - px.y * py.x;
  vec2 slope = vec2(e.x * py.y - e.y * px.y, e.y * px.x - e.x * py.x) / (abs(whole) < 1e-12 ? 1e-12 : whole);
  return slope / max(1.0, length(slope));
}
vec3 flagged(vec2 k, out float stone, float seen_) {
  vec2 i = floor(k), f = fract(k), who = vec2(0.0);
  float one = 9.0, two = 9.0;
  for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) {
    vec2 o = vec2(float(x), float(y)), r = o + 0.18 + 0.64 * vec2(hash(i + o), hash(i + o + 7.7)) - f;
    float d = max(abs(r.x + 0.25 * r.y), abs(r.y - 0.25 * r.x)) * 0.6 + length(r) * 0.4;
    if (d < one) { two = one; one = d; who = i + o; flagMiddle = k + r; } else two = min(two, d);
  }
  float foot = min(length(fwidth(k)), 1.0), rim = smoothstep(0.015, 0.075 + foot, two - one), cut_ = 1.0 - smoothstep(0.02, 0.06, foot);
  stone = hash(who + 2.0);
  return vec3(mix(0.86, mix(0.55, 0.7 + 0.42 * stone, rim), seen_), (rim * 0.02 + stone * 0.009) * seen_ * cut_, rim);
}
void main() {
  if (at.y < under) discard;
  vec3 n = sure_(normal), to = eye - at;
  float far = max(length(to), 1e-3);
  vec3 v = to / far;
  int kind = int(is.x + 0.5);
  float smooth_ = is.y, h = 0.0, near = clamp(1.0 - far / 38.0, 0.0, 1.0), close = clamp(1.0 - far / 9.0, 0.0, 1.0);
  vec3 c = own.rgb;
  float tint = own.a;
  bool thin = kind == 5 || kind == 10;
  if (dot(n, v) < 0.0 && (thin || kind == 9)) n = -n;
  vec3 side = normalize(abs(n.y) > 0.95 ? vec3(1.0, 0.0, 0.0) : cross(vec3(0.0, 1.0, 0.0), n));
  float across = dot(at, side), up = at.y;
  float edge = along.x * 2.0;
  vec2 edgeSlope = pavedSlope(at.xz, edge);
  if (kind == 0 || kind == 1) {
    vec3 p = at;
    float share = kind == 1 ? 1.0 : more.w, big = noise3(p * 0.23), mid = noise3(p * 0.9 + 7.0), small = noise3(p * 3.7), fine = near > 0.0 ? noise3(p * 14.0) : 0.5, grit = close > 0.0 ? noise3(p * 47.0) : 0.5;
    float torn = share < 0.5 ? smoothstep(0.12, 0.88, share * 2.0 + (noise3(vec3(p.x * 0.55, up * 0.07, p.z * 0.55) + 40.0) - 0.5) * 0.9) : 1.0;
    bool flags = kind == 0 && edge > -0.85;
    float bed = noise(vec2(up * 2.3 + 1.6 * mid, (p.x + p.z) * 0.07)), layer = up * 1.15 + 1.1 * big + 0.35 * mid + 0.1 * (p.x - p.z), step_ = fract(layer), own_ = hash(vec2(floor(layer), 7.0)), joint = abs(fract(dot(p.xz, vec2(0.83, 0.55)) * 0.36 + own_ * 5.0 + 0.25 * mid) - 0.5), split = abs(fract(dot(p.xz, vec2(-0.6, 0.8)) * 0.29 + own_ * 3.0 + 0.2 * small) - 0.5), crack = (smoothstep(0.09, 0.0, step_) * 0.9 + smoothstep(0.025, 0.0, joint) * step(0.35, own_) + smoothstep(0.02, 0.0, split) * step(own_, 0.6)) * clamp(1.0 - far / 48.0, 0.0, 1.0);
    vec3 dark = c * mix(0.5, 1.4, big * 0.35 + mid * 0.25 + bed * 0.15 + own_ * 0.25) * (0.72 + 0.56 * small) * (1.0 - 0.6 * crack);
    dark = mix(dark, dark * vec3(1.25, 0.94, 0.68), smoothstep(0.55, 0.8, noise3(p * 0.4 + 11.0)) * 0.7);
    dark *= mix(1.0, (0.55 + 0.6 * fine) * (0.7 + 0.6 * grit), 0.85 * near);
    float wet = mix(0.25, 0.9, smoothstep(0.42, 0.7, noise3(p * vec3(0.5, 0.16, 0.5) + 23.0)));
    dark *= mix(1.0, 0.68, wet);
    float streak = smoothstep(0.58, 0.78, noise3(vec3(p.x * 2.6, up * 0.09, p.z * 2.6) + 60.0));
    wet = max(wet, streak);
    dark *= 1.0 - 0.45 * streak;
    float darkHigh = ((smoothstep(0.0, 0.22, step_) - 0.6 * step_) * (0.05 + 0.09 * own_) * clamp(1.0 - far / 60.0, 0.0, 1.0)) + (big * 0.6 + mid * 0.24 + small * 0.08 + bed * 0.13 - crack * 0.08 + (fine * 0.05 + grit * 0.012 * close) * near) * (0.3 + 0.7 * clamp(1.0 - far / 170.0, 0.0, 1.0));
    float steep = 1.0 - smoothstep(0.35, 0.8, abs(n.y)), runs = noise3(vec3(p.x * 0.8 + mid, up * 0.13, p.z * 0.8)), folds = noise3(vec3(p.x * 2.3 + mid, up * 0.24 + 9.0, p.z * 2.3)), steps_ = pow(fract(up * 2.4 + 1.2 * mid + 0.7 * folds), 0.6), pleat = 1.0 - abs(noise3(vec3(p.x * 1.7, up * 0.1 + 2.0, p.z * 1.7)) * 2.0 - 1.0), pan = noise(p.xz * 0.8), ridge = 1.0 - abs(noise(p.xz * 2.3 + pan) * 2.0 - 1.0);
    vec3 cream = kind == 1 ? c : vec3(0.52, 0.5, 0.455);
    cream *= mix(0.72, 1.12, mix(pan * 0.5 + mid * 0.5, runs * 0.6 + folds * 0.4, steep)) * (0.86 + 0.28 * small);
    cream = mix(cream, cream * vec3(0.84, 0.6, 0.36), smoothstep(0.48, 0.85, mix(noise(p.xz * 0.35 + 5.0), noise3(vec3(p.x * 0.5, up * 0.08 + 3.0, p.z * 0.5)), steep)) * 0.7);
    cream = mix(cream, cream * vec3(0.5, 0.49, 0.47), smoothstep(0.4, 0.9, noise3(p * vec3(0.3, 0.07, 0.3) + 31.0)) * 0.7);
    cream *= mix(1.0, 0.72 + 0.36 * fine + 0.2 * grit, 0.7 * near);
    cream *= mix(1.0, at.x > 90.0 && at.z > 0.0 ? 1.25 : 0.62, smoothstep(20.0, 60.0, up));
    cream *= mix(1.0, (0.62 + 0.42 * steps_) * (0.78 + 0.34 * pleat), steep * clamp(1.0 - far / 30.0, 0.0, 1.0));
    float creamHigh = mix(mid * 0.05 + ridge * ridge * ridge * 0.008 + small * 0.012, runs * 0.22 + folds * 0.07 + mid * 0.1 + pleat * pleat * pleat * 0.12 + steps_ * 0.022 * near, steep) + (fine * 0.012 + grit * 0.003 * close) * near, creamSmooth = 0.45 + 0.4 * pleat * steep + 0.3 * smoothstep(0.5, 0.75, pan) * (1.0 - steep);
    c = mix(dark, cream, torn);
    if (at.z < -138.0 && up > -0.2) c = mix(c * 0.8, vec3(0.09, 0.17, 0.045) * (0.45 + 0.7 * small + 0.5 * fine), smoothstep(0.42, 0.52, mid * 0.45 + big * 0.35 + small * 0.2 + 0.2 * n.y - 0.02) * smoothstep(-0.2, 1.5, up));
    h = mix(darkHigh, creamHigh, torn);
    smooth_ = mix(wet, creamSmooth, torn);
    if (flags) {
      float r;
      float middle = smoothstep(0.6, 0.95, share * 2.0 - 1.0), side = 1.0 - smoothstep(0.52, 0.66, share * 2.0 - 1.0);
      bool square = p.x > -9.0 && p.x < 30.0 && p.z > 10.0 && p.z < 40.0 && up < 4.0;
      float patch_ = square ? smoothstep(0.5, 0.53, noise(p.xz * 0.17 + 4.0) + 0.05 * (small - 0.5)) : 0.0, trod = 0.0;
      if (square) {
        trod = max(walked(p.xz, vec2(-9.0, 23.0), vec2(8.0, 40.0)), max(walked(p.xz, vec2(-9.0, 23.0), vec2(30.0, 24.0)), max(walked(p.xz, vec2(5.0, 11.0), vec2(8.0, 40.0)), walked(p.xz, vec2(17.0, 36.0), vec2(30.0, 24.0)))));
        middle = trod;
        side = 0.0;
      }
      float wide = mix(0.31, 0.19, step(0.5, patch_));
      vec3 f = flagged(flagsBent(p.xz, wide), r, clamp(1.0 - far / 44.0, 0.0, 1.0));
      vec2 stood = flagsStraight(flagMiddle, wide);
      float within = edge + dot(edgeSlope, stood - p.xz) + 0.1 * (sin(stood.x * 2.3 + 1.0) + sin(stood.y * 1.9 + stood.x * 0.7)), foot = max(length(fwidth(p.xz)), 0.012);
      bool held = within > mix(-0.46, 0.12, fract(r * 57.3));
      if (!held) f = vec3(0.55, 0.0, 0.0);
      float open_ = smoothstep(0.2, -0.1, within) * (1.0 - f.z), paved = max(f.z, smoothstep(-foot, foot, edge + 0.38 + 0.6 * (noise(p.xz * 0.9 + 4.0) - 0.5) + 0.32 * (fine - 0.5)));
      vec3 set = vec3(0.35, 0.335, 0.31) * f.x * (0.55 + 0.4 * small + 0.4 * noise(p.xz * 0.45)) * (0.72 + 0.56 * fine) * (0.9 + 0.2 * grit) * (1.0 + 0.3 * middle * f.z);
      float dirt = clamp(side * (0.4 + 0.9 * mid) + (1.0 - f.z) * 0.55, 0.0, 1.0) * step(0.02, share);
      set = mix(set, vec3(0.105, 0.085, 0.065) * (0.6 + 0.8 * fine), dirt * 0.8);
      set = mix(set, mix(vec3(0.165, 0.142, 0.112) * (0.6 + 0.8 * fine), vec3(0.24, 0.225, 0.2), smoothstep(0.68, 0.76, fine)), open_);
      set *= mix(vec3(1.0), vec3(0.74, 0.72, 0.74), patch_) * (1.0 + 0.45 * trod);
      if (square) set = mix(set, set * vec3(0.6, 0.54, 0.46), (1.0 - trod) * smoothstep(0.35, 0.75, noise(p.xz * 0.4 + 9.0)) * 0.8);
      ${chaired('float track = (1.0 - smoothstep(1.1, 2.0, abs(p.z - 22.1) + 0.5 * (noise(p.xz * 0.8) - 0.5))) * smoothstep(-19.0, -15.0, p.x) * (1.0 - smoothstep(25.0, 27.0, p.x)) * step(up, 4.0); set = mix(set, vec3(0.6, 0.575, 0.52) * (0.62 + 0.38 * f.x) * (0.9 + 0.2 * fine), track * 0.72);')}
      c = mix(c, set, paved);
      h = mix(h, f.y * (1.0 - 0.45 * middle) + small * 0.004 + fine * 0.004 * near, paved);
      smooth_ = mix(smooth_, mix(0.2, 0.72, middle * f.z) * (1.0 - 0.7 * dirt) + 0.15 * noise(p.xz * 0.6)${chaired(' + 0.35 * track')}, paved);
    }
  } else if (kind == 2) {
    vec2 q = abs(n.y) > 0.7 ? at.xz * 3.4 : vec2(across * 3.1, up * 5.4);
    float grit = noise3(at * 11.0), r, seen_ = clamp(1.0 - far / 55.0, 0.0, 1.0);
    vec3 f = flagged(q + 0.25 * vec2(noise(q), noise(q + 9.0)), r, seen_);
    c *= mix(0.8, f.x * f.x * 1.15, seen_) * (0.8 + 0.4 * grit);
    c = mix(c, c * vec3(1.2, 0.96, 0.74), step(0.62, r) * 0.7);
    h = f.y * 1.2 + grit * 0.012 * seen_;
  } else if (kind == 3) {
    float m = noise3(at * 1.3), s = noise3(at * vec3(5.0, 2.0, 5.0)), f = noise3(at * 17.0);
    c *= 0.8 + 0.22 * m + 0.12 * s + 0.07 * f;
    c = mix(c, c * vec3(0.62, 0.55, 0.47), smoothstep(0.55, 0.9, noise3(at * vec3(0.8, 0.5, 0.8) + 4.0)) * 0.6);
    h = s * 0.022 + f * 0.004 * near + m * 0.02;
  } else if (kind == 4) {
    vec3 g = sure_(along + 1e-4), e1 = normalize(abs(g.y) > 0.9 ? cross(g, vec3(1.0, 0.0, 0.0)) : cross(g, vec3(0.0, 1.0, 0.0))), e2 = cross(g, e1);
    float a = dot(at, g), p = dot(at, e1), q = dot(at, e2), wave = noise(vec2(a * 1.4 + tint * 40.0, (p + q) * 5.0)), line_ = noise(vec2(a * 1.1 + tint * 90.0, (p + q * 1.3) * 62.0 + 3.0 * wave)), wide = noise(vec2(a * 0.6 + tint * 17.0, (p + q) * 17.0));
    c *= (0.68 + 0.64 * tint) * mix(1.0, 0.62 + 0.76 * line_, near) * (0.8 + 0.4 * wide);
    c = mix(c, c * vec3(1.1, 0.95, 0.82), wave * 0.5);
    h = line_ * 0.0035 * close + wide * 0.004;
  } else if (kind == 5) {
    c *= (0.84 + 0.3 * tint) * (0.88 + 0.24 * noise3(at * 2.6)) * mix(1.0, 0.8 + 0.4 * noise3(at * vec3(70.0, 9.0, 70.0)), clamp(1.0 - far / 3.0, 0.0, 1.0));
    h = noise3(at * 7.0) * 0.006;
  } else if (kind == 6 || kind == 13) {
    float twist = kind == 6 ? 0.5 + 0.5 * sin((up + across) * 210.0) : noise(vec2(across * 30.0, up * 90.0)) ;
    c *= mix(0.85, 0.55 + 0.75 * twist, close) * (0.8 + 0.4 * tint);
  } else if (kind == 14) {
    vec2 q = abs(n.y) > 0.6 ? at.xz : vec2(across, up * 2.0);
    float g = noise(q * 6.0), worn = noise(q * 0.5), r;
    vec3 f = flagged(q / 0.52, r, clamp(1.0 - far / 60.0, 0.0, 1.0));
    c *= f.x * (0.85 + 0.3 * g);
    h = f.y + g * 0.006;
    smooth_ *= 0.5 + 0.9 * worn;
  } else {
    if (kind == 12) c *= 0.3;
    c *= 0.72 + 0.56 * tint;
    if (kind == 8 || kind == 11) c *= 0.86 + 0.28 * noise3(at * 9.0);
  }
  vec3 b = h != 0.0 ? bent(n, h, far) : n;
  if (dot(b, v) < 0.0) b = sure_(b - v * dot(b, v) * 1.02);
  float sure = length(lampWay);
  vec3 way = sure > 1e-3 ? lampWay / sure : n;
  float turned = mix(1.0, clamp((max(dot(b, way), 0.0) + 0.12) / (max(dot(n, way), 0.0) + 0.12), 0.08, 2.4), clamp(sure, 0.0, 1.0)), hollow = mix(0.55, 1.0, more.x);
  vec3 lamps_ = max(lampLit, 0.0) * dims, light = lamps_ * turned;
  light += handed(at, b) * hollow;
  light += skyTint * more.y * (0.75 + 0.25 * dot(b, vec3(0.0, 1.0, 0.0)));
  light += sunTint * more.z * (0.8 + 0.2 * dot(b, n));
  float direct = sunned(at, n), face = dot(kind < 2 ? mix(n, b, 0.4) : b, sunWay);
  if (kind == 5) light += sunTint * direct * (max(face, 0.0) + 0.42 * max(-dot(n, sunWay), 0.0) + 0.1);
  else light += sunTint * direct * max(face, 0.0);
  float outdoors = 1.0 - smoothstep(-152.0, -134.0, at.z);
  if (outdoors > 0.0) light += outdoors * coveDay * vec3(1.0, 0.96, 0.86) * (max(dot(b, normalize(vec3(0.35, 0.8, -0.45))), 0.0) * 0.7 + 0.55) * (0.1 + 4.2 * min(more.y, 0.45));
  if (at.y > 64.0) light += skyTint * 0.2 * squared((at.y - 64.0) / 86.0) * more.x;
  vec3 lit = c * light;
  float tight = exp2(3.0 + 6.0 * smooth_), away = pow(1.0 - clamp(dot(b, v), 0.0, 1.0), 4.0), glint = smooth_ * smooth_ * (0.05 + 0.6 * away) * (tight + 8.0) * 0.045;
  if (kind < 2) glint *= smoothstep(0.35, 0.8, noise3(at * 4.3)) * (0.06 + 0.94 * clamp(1.0 - far / 45.0, 0.0, 1.0));
  if (glint > 0.001) {
    lit += lamps_ * sure * glint * pow(max(dot(b, sure_(way + v)), 0.0), tight) * (kind == 7 ? own.rgb * 9.0 : vec3(1.0));
    lit += sunTint * direct * glint * 0.6 * pow(max(dot(b, sure_(sunWay + v)), 0.0), tight);
    lit += (lamps_ + sunTint * more.z) * smooth_ * away * (kind < 2 ? 0.05 : 0.18);
    if (kind == 7) lit += own.rgb * (lamps_ + sunTint * more.z) * 0.5 * (0.4 + 0.6 * away);
  }
  if (is.z > 0.0) {
    float burns = kind == 9 ? (is.z > 2.0 ? 0.75 + 0.5 * noise3(at * 7.0 + vec3(0.0, -clock * 2.0, clock)) : 1.0) : 1.0;
    lit = own.rgb * own.rgb * is.z * burns * (is.z > 2.0 ? 1.0 : dims) * (1.25 + 1.6 * max(dot(n, v), 0.0));
  }
  colour = vec4(aired(min(lit, vec3(80.0)), at), 1.0);
  if (!(dot(colour, colour) < 1e9)) colour = vec4(0.0, 0.0, 0.0, 1.0);
}`,
};

export const cast = {
  vert: `
uniform mat4 seen;
uniform vec3 lo;
uniform float unit;
layout(location=0) in uvec3 place;
void main() { gl_Position = seen * vec4(lo + vec3(place) * unit, 1.0); }`,
  frag: 'void main() {}',
};

const air = `
vec3 airLight(vec3 p, vec3 n) {
  vec3 at = (p + n * 0.35 - airFrom) / airSize;
  vec4 l = texture(airLamp, at), w = texture(airWay, at), s = texture(airSpot, at);
  float sure = length(w.xyz);
  vec3 way = sure > 1e-3 ? w.xyz / sure : vec3(0.0, 1.0, 0.0);
  vec3 sum = l.rgb * dims * mix(1.0, 0.18 + 1.7 * max(dot(n, way), 0.0), min(sure * 1.1, 1.0));
  sum += skyTint * l.a * (0.7 + 0.3 * n.y);
  float spot = s.x * momentOf[0] + s.y * momentOf[1] + s.z * momentOf[2] + s.w * momentOf[3] + w.w * momentOf[4];
  return sum + sunTint * spot * (0.8 - 0.25 * n.y) + handed(p, n);
}`;

const shaded = `
uniform highp sampler2DShadow shade;
uniform mat4 shadeAt;
float sunned(vec3 p, vec3 n) {
  float b = inBeam(p);
  if (b <= 0.0) return 0.0;
  vec3 q = (shadeAt * vec4(p + n * 0.05, 1.0)).xyz * 0.5 + 0.5;
  if (any(lessThan(q, vec3(0.0))) || any(greaterThan(q, vec3(1.0)))) return b;
  return b * texture(shade, q - vec3(0.0, 0.0, 0.0008));
}`;

export const person = {
  vert: Chaired ? personBurning.vert.replaceAll('lifted(at)', 'at').replace('out float burns;', 'out float burns, skin;').replace('  burns = ', '  skin = 1.0 - step(0.5, abs(texelFetch(colours, ivec2(int(corner.w), int(one.x)), 0).a * 255.0 - 1.0));\n  burns = ') : personBurning.vert.replaceAll('lifted(at)', 'at'),
  frag: `${sums}${air}${shaded}
in vec3 at, normal, own;
in float burns${chaired(', skin')};
out vec4 colour;
void main() {
  if (at.y < under) discard;
  vec3 n = sure_(normal), v = sure_(eye - at);
  if (dot(n, v) < 0.0) n = -n;
  vec3 worn = own;
  vec3 light = airLight(at, n);
  if (coveDay > 0.0 && at.z < -138.0) light += vec3(coveDay * (0.6 + 0.5 * max(n.y, 0.0)));
  float direct = sunned(at, n);
  light += sunTint * direct * max(dot(n, sunWay), 0.0);
  ${chaired(`float bathed = inBeam(at), turned = dot(n, sunWay);
  light += sunTint * bathed * vec3(0.1, 0.082, 0.056) * (0.75 - 0.35 * n.y);
  light += skin * sunTint * direct * vec3(0.2, 0.07, 0.03) * squared(clamp((turned + 0.55) / 1.1, 0.0, 1.0)) * (1.0 - 0.6 * max(turned, 0.0));
  light += skin * sunTint * direct * 0.14 * pow(max(dot(n, sure_(sunWay + v)), 0.0), 22.0);
  light *= 1.0 - 0.36 * skin * bathed;`)}
  vec3 c = worn * light + worn * light * 0.25 * pow(1.0 - clamp(dot(n, v), 0.0, 1.0), 3.0);
  c = mix(c, vec3(1.0, 0.6, 0.3) * 1.9 * dims, burns);
  colour = vec4(aired(c, at), 1.0);
  if (!(dot(colour, colour) < 1e9)) colour = vec4(0.0, 0.0, 0.0, 1.0);
}`,
};

export const personCast = personShade;
export const footprint = { vert: foot.vert.replace('vec4(lifted(', 'vec4(('), frag: foot.frag };

export const loose = {
  vert: `${sums.replace('gl_FragCoord.xy', 'vec2(0.0)')}
uniform highp sampler2D looks;
uniform mat4 seen;
uniform vec4 stands;
uniform float lifts;
layout(location=0) in vec3 place;
layout(location=1) in uvec2 made;
layout(location=2) in vec3 facing;
out vec3 at, normal, own_;
flat out vec4 own, is;
void main() {
  float s = sin(stands.w), c = cos(stands.w);
  vec3 p = place * 32767.0 / 4000.0;
  at = stands.xyz + vec3(p.x * c + p.z * s, p.y, p.z * c - p.x * s);
  normal = vec3(facing.x * c + facing.z * s, facing.y, facing.z * c - facing.x * s);
  own_ = p;
  own = vec4(texelFetch(looks, ivec2(int(made.x), 0), 0).rgb, float(made.y) / 255.0);
  is = texelFetch(looks, ivec2(int(made.x), 1), 0);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${sums}${air}${shaded}
in vec3 at, normal, own_;
flat in vec4 own, is;
out vec4 colour;
void main() {
  if (at.y < under) discard;
  vec3 n = sure_(normal), v = sure_(eye - at), c = own.rgb * (0.72 + 0.56 * own.a);
  if (dot(n, v) < 0.0) n = -n;
  if (is.x == 4.0) c *= 0.72 + 0.56 * noise(vec2(own_.x * 3.0, (own_.y + own_.z) * 45.0));
  ${chaired('if (is.x == 3.0) c *= 0.74 + 0.24 * noise3(own_ * 1.7) + 0.16 * noise3(own_ * vec3(7.0, 2.4, 7.0)) + 0.12 * noise3(own_ * 26.0);')}
  if (is.z > 0.0) {
    colour = vec4(aired(own.rgb * own.rgb * is.z * (1.25 + 1.6 * max(dot(n, v), 0.0)), at), 1.0);
    return;
  }
  float direct = sunned(at, n), face = dot(n, sunWay);
  vec3 light = airLight(at, n) + sunTint * direct * (max(face, 0.0) + (is.x == 5.0 ? 0.42 * max(-face, 0.0) : 0.0));
  colour = vec4(aired(c * light, at), 1.0);
  if (!(dot(colour, colour) < 1e9)) colour = vec4(0.0, 0.0, 0.0, 1.0);
}`,
};

export const held = {
  vert: `${sums.replace('gl_FragCoord.xy', 'vec2(0.0)')}
uniform mat4 seen;
uniform vec3 corner[4];
uniform float sags;
layout(location=0) in vec2 place;
out vec3 at, normal;
vec3 laid(vec2 u) {
  vec3 p = mix(mix(corner[0], corner[1], u.x), mix(corner[3], corner[2], u.x), u.y);
  p.y -= sags * (1.0 - squared(2.0 * u.x - 1.0)) * (1.0 - squared(2.0 * u.y - 1.0)) + 0.03 * sin(u.x * 11.0 + clock * 1.3) * sin(u.y * 9.0 - clock);
  return p;
}
void main() {
  at = laid(place);
  normal = normalize(cross(laid(place + vec2(0.0, 0.02)) - at, laid(place + vec2(0.02, 0.0)) - at));
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${sums}${air}${shaded}
in vec3 at, normal;
out vec4 colour;
void main() {
  if (at.y < under) discard;
  vec3 n = sure_(normal), v = sure_(eye - at), c = vec3(0.78, 0.74, 0.64) * (0.92 + 0.16 * noise(at.xz * 60.0));
  float side = dot(n, v) < 0.0 ? -1.0 : 1.0, direct = sunned(at, vec3(0.0, 0.4, 0.0));
  vec3 light = airLight(at, n * side) + sunTint * direct * (side * n.y > 0.0 ? abs(dot(n, sunWay)) : 0.5);
  colour = vec4(aired(c * light, at), 1.0);
  if (!(dot(colour, colour) < 1e9)) colour = vec4(0.0, 0.0, 0.0, 1.0);
}`,
};

export const lake = {
  vert: `
uniform mat4 seen;
layout(location=0) in vec2 place;
out vec3 at;
void main() {
  at = vec3(place.x, 0.0, place.y);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${sums}
uniform sampler2D mirror;
uniform vec2 screen;
uniform vec4 wakes[4];
in vec3 at;
out vec4 colour;
void main() {
  vec3 to = at - eye;
  float far = length(to);
  vec3 ray = to / far;
  vec2 slope = vec2(0.0);
  float turn = 0.6, wide = 2.7;
  for (int k = 0; k < 5; k++) {
    vec2 w = vec2(cos(turn), sin(turn));
    slope += w * cos(dot(at.xz, w) * 6.2832 / wide + 1.6 * sin(dot(at.zx, w) * 1.7 / wide + float(k)) - clock * (0.55 + 0.2 * float(k))) * 0.0042 * clamp(wide * 60.0 / far, 0.0, 1.0);
    turn += 2.17;
    wide *= 0.62;
  }
  slope *= 0.35 + 1.3 * noise(at.xz * 0.06 + clock * 0.01);
  for (int i = 0; i < 7; i++) {
    vec2 drop = vec2(-92.0 + 23.0 * float(i) + 9.0 * sin(float(i) * 5.0), 6.0 - 34.0 * hash(vec2(float(i), 4.0)));
    float t = fract(clock * (0.09 + 0.02 * float(i)) + hash(vec2(float(i), 2.0))) * 11.0, d = distance(at.xz, drop), ring = (d - t * 0.85) * 5.0;
    slope += normalize(at.xz - drop + 1e-4) * sin(ring * 3.0) * exp(-ring * ring * 0.35) * 0.05 / (1.0 + t);
  }
  for (int i = 0; i < 4; i++) {
    if (wakes[i].w <= 0.0) continue;
    vec2 d = at.xz - wakes[i].xy, f = vec2(sin(wakes[i].z), cos(wakes[i].z));
    float back = -dot(d, f), aside = abs(dot(d, vec2(f.y, -f.x)));
    if (back > -2.0 && back < 26.0) slope += vec2(f.y, -f.x) * sign(dot(d, vec2(f.y, -f.x))) * sin((aside - back * 0.33) * 5.0) * exp(-squared(aside - 0.7 - back * 0.33) * 1.6) * 0.09 * exp(-back / 11.0) * wakes[i].w;
  }
  vec3 n = normalize(vec3(-slope.x, 1.0, -slope.y));
  vec2 uv = gl_FragCoord.xy / screen + n.xz * vec2(0.55, 1.1) / (1.0 + far * 0.012);
  vec3 m = texture(mirror, clamp(uv, 0.002, 0.998)).rgb;
  float facing = clamp(-ray.y, 0.0, 1.0), much = 0.36 + 0.64 * pow(1.0 - facing, 3.0);
  vec3 body = vec3(0.0008, 0.0016, 0.0017);
  float direct = inBeam(at);
  body += sunTint * direct * vec3(0.016, 0.052, 0.044);
  float outside = 1.0 - smoothstep(-152.0, -136.0, at.z);
  body = mix(body, vec3(0.004, 0.05, 0.034) * coveDay, outside);
  body += vec3(0.01, 0.12, 0.07) * coveDay * 0.5 * (1.0 - smoothstep(-140.0, -112.0, at.z)) * step(90.0, at.x) * (1.0 - outside);
  vec3 c = mix(body, m, much);
  vec3 flipped = reflect(ray, n);
  c += sunTint * direct * pow(max(dot(flipped, sunWay), 0.0), 260.0) * 2.0;
  colour = vec4(aired(c, at), 1.0);
  if (!(dot(colour, colour) < 1e9)) colour = vec4(0.0, 0.0, 0.0, 1.0);
}`,
};

export const sky = {
  vert: `
uniform mat4 back;
out vec3 way;
void main() {
  vec2 p = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0;
  way = back[0].xyz * p.x + back[1].xyz * p.y + back[3].xyz;
  gl_Position = vec4(p, 0.99999, 1.0);
}`,
  frag: `${sums}
in vec3 way;
uniform vec3 skySeen;
out vec4 colour;
void main() {
  vec3 w = normalize(way);
  if (w.y <= 0.0) { colour = vec4(aired(vec3(0.0), eye + w * 200.0), 1.0); return; }
  vec2 hole = eye.xz + w.xz * ((mouth.y - eye.y) / w.y) - mouth.xz, bay = eye.xz + w.xz * ((44.0 - eye.y) / w.y) - vec2(142.0, -168.0);
  if (length(hole) > 9.0 && (length(bay) > 32.0 || eye.z > -60.0)) { colour = vec4(aired(vec3(0.0), eye + w * 200.0), 1.0); return; }
  float cloud = smoothstep(0.5, 0.75, noise(w.xz / max(w.y, 0.1) * 2.0) * 0.7 + 0.3 * noise(w.xz / max(w.y, 0.1) * 6.0));
  vec3 c = skySeen * mix(vec3(1.0), vec3(1.6, 1.5, 1.4), cloud * 0.6) + beam.y * vec3(30.0, 26.0, 20.0) * smoothstep(0.9975, 0.9995, dot(w, sunWay));
  colour = vec4(aired(c, eye + w * 260.0), 1.0);
  if (!(dot(colour, colour) < 1e9)) colour = vec4(0.0, 0.0, 0.0, 1.0);
}`,
};

export const glow = {
  vert: `${sums.replace('gl_FragCoord.xy', 'vec2(0.0)')}
uniform mat4 seen;
uniform vec2 shape, dot_;
layout(location=0) in vec4 lamp;
layout(location=1) in vec4 tint;
out vec2 uv;
out vec3 own;
void main() {
  uv = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  vec3 to = eye - lamp.xyz;
  float far = length(to), size = lamp.w * 4.2 + 0.1, least = far * dot_.x * 2.6, wide = max(size, least), flick = 0.93 + 0.07 * sin(clock * 9.0 + lamp.x * 13.0) * sin(clock * 5.1 + lamp.z * 7.0);
  gl_Position = seen * vec4(lamp.xyz + to / far * min(lamp.w * 1.3 + 0.03, far * 0.4), 1.0);
  gl_Position.xy += uv * shape * wide;
  if (lamp.y < under) gl_Position = vec4(2.0, 2.0, 2.0, 1.0);
  own = tint.rgb * tint.a * dims * flick * mix(0.07, 0.9, clamp((least - size) / (3.0 * size) + 0.2 * least / size, 0.0, 1.0)) * smoothstep(0.3, 1.4, far) * exp(-far / 500.0);
}`,
  frag: `
in vec2 uv;
in vec3 own;
out vec4 colour;
void main() {
  float d = dot(uv, uv);
  if (d > 1.0) discard;
  colour = vec4(own * (0.75 * exp(-d * 7.0) + 0.25 * (1.0 - sqrt(d)) * (1.0 - sqrt(d))), 0.0);
}`,
};

export const smoke = {
  vert: `${sums.replace('gl_FragCoord.xy', 'vec2(0.0)')}
uniform mat4 seen;
uniform vec3 foot;
uniform vec2 shape;
layout(location=0) in float puff;
out vec2 uv;
out vec3 at;
out float thick;
void main() {
  uv = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  float t = fract(puff + clock * 0.012), up = t * 122.0, wide = 0.45 + 5.0 * pow(t, 0.8);
  vec3 lean = mix(vec3(0.0), vec3(mouth.x, 0.0, mouth.z + 8.0) - vec3(foot.x, 0.0, foot.z), smoothstep(0.45, 1.0, t));
  at = foot + vec3(sin(up * 0.12 + puff * 40.0 + clock * 0.1) * (0.2 + 1.3 * t), up, cos(up * 0.1 + puff * 23.0) * (0.2 + 1.3 * t)) + lean;
  thick = smoothstep(0.0, 0.04, t) * smoothstep(1.0, 0.8, t) * 0.085 / (0.4 + 1.4 * t);
  gl_Position = seen * vec4(at, 1.0);
  gl_Position.xy += uv * shape * wide;
}`,
  frag: `${sums}${air}
in vec2 uv;
in vec3 at;
in float thick;
out vec4 colour;
void main() {
  if (at.y < under) discard;
  float d = dot(uv, uv);
  if (d > 1.0) discard;
  float a = thick * (1.0 - d) * (0.5 + 1.0 * noise(uv * 2.5 + at.y * 0.3));
  vec3 fire = vec3(1.0, 0.4, 0.12) * 5.0 / (4.0 + squared(at.y - 11.0));
  colour = vec4((airLight(at, vec3(0.0, 1.0, 0.0)) * 0.8 + fire + sunTint * inBeam(at) * 0.6 + skyTint * 0.0006 * smoothstep(60.0, 100.0, at.y)) * a, a);
  if (!(dot(colour, colour) < 1e9)) colour = vec4(0.0);
}`,
};

const whole = `
out vec2 uv;
void main() {
  uv = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2));
  gl_Position = vec4(uv * 2.0 - 1.0, 0.0, 1.0);
}`;

export const smaller = {
  vert: whole,
  frag: `
in vec2 uv;
uniform sampler2D picture;
uniform vec2 dot_;
uniform float first;
out vec4 colour;
vec3 at(vec2 o) { vec3 c = texture(picture, uv + o * dot_).rgb; if (!(dot(c, c) < 1e9)) c = vec3(0.0); return first > 0.5 ? min(c, vec3(60.0)) / (1.0 + 0.04 * max(c.r, c.g)) : c; }
void main() {
  vec3 c = at(vec2(0.0)) * 4.0 + at(vec2(-1.0, -1.0)) + at(vec2(1.0, -1.0)) + at(vec2(-1.0, 1.0)) + at(vec2(1.0, 1.0));
  colour = vec4(c / 8.0, 1.0);
}`,
};

export const larger = {
  vert: whole,
  frag: `
in vec2 uv;
uniform sampler2D picture;
uniform vec2 dot_;
uniform float share;
out vec4 colour;
void main() {
  vec3 c = vec3(0.0);
  for (int i = 0; i < 4; i++) {
    vec2 o = vec2(float(i & 1) * 2.0 - 1.0, float(i >> 1) * 2.0 - 1.0);
    c += texture(picture, uv + o * dot_).rgb * 2.0 + texture(picture, uv + vec2(o.x, 0.0) * dot_ * 2.0 * step(o.y, 0.0) + vec2(0.0, o.x) * dot_ * 2.0 * step(0.0, o.y)).rgb;
  }
  colour = vec4(c / 12.0, share);
}`,
};

export const measured = {
  vert: whole,
  frag: `
uniform sampler2D picture, before;
uniform float share;
out vec4 colour;
void main() {
  float sum = 0.0;
  for (int j = 0; j < 9; j++) for (int i = 0; i < 16; i++) {
    vec3 c = textureLod(picture, vec2((float(i) + 0.5) / 16.0, (float(j) + 0.5) / 9.0), 0.0).rgb;
    if (!(dot(c, c) < 1e9)) c = vec3(0.0);
    float l = dot(c, vec3(0.3, 0.6, 0.1));
    sum += log2(clamp(l, 0.0015, 6.0));
  }
  float now = sum / 144.0, was = texelFetch(before, ivec2(0), 0).r;
  if (!(abs(was) < 99.0)) was = now;
  colour = vec4(share >= 1.0 ? now : mix(was, now, share), 0.0, 0.0, 1.0);
}`,
};

export const shown = {
  vert: whole,
  frag: `
in vec2 uv;
uniform sampler2D picture, bloom, measure;
uniform float opens, clock;
out vec4 colour;
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
vec3 filmed(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  float mean = exp2(texelFetch(measure, ivec2(0), 0).r), open_ = clamp(0.125 / (mean + 0.022), 0.3, 3.6) * opens;
  vec3 own = texture(picture, uv).rgb;
  if (!(dot(own, own) < 1e9)) own = vec3(0.0);
  vec3 c = mix(own, texture(bloom, uv).rgb, 0.085) * open_;
  float m = max(c.r, max(c.g, c.b));
  c = mix(c, vec3(dot(c, vec3(0.35, 0.5, 0.15))), smoothstep(1.2, 9.0, m) * 0.55);
  vec2 q = uv - 0.5;
  c *= mix(vec3(0.72, 1.02, 1.5), vec3(1.0, 1.0, 1.04), smoothstep(0.0, 0.16, dot(c, vec3(0.35, 0.5, 0.15))));
  c = filmed(c * 0.82) * (1.0 - 0.5 * dot(q, q));
  c = pow(c, vec3(1.0 / 2.2)) + (hash(gl_FragCoord.xy + fract(clock) * 61.0) - 0.5) / 190.0;
  colour = vec4(c, 1.0);
}`,
};
