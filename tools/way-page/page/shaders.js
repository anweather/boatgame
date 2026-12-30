// The page's own plain look of sky, sea, land and raft: a stand-in for the game's shaders, drawn from the numbers the game's rules give (the sun's way, the swell, the foam, how plainly each cloud stands).
const Common = `
uniform vec3 uSun; uniform float uNight, uOver, uMoon;
float hash(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float noise(vec2 p) { vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f); return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y); }
float rough(vec2 p) { return noise(p) * 0.5 + noise(p * 2.1 + 7.3) * 0.27 + noise(p * 4.3 + 3.1) * 0.15 + noise(p * 8.9 + 1.7) * 0.08; }
float dayOf() { return smoothstep(-0.16, 0.22, uSun.y); }
vec3 air(vec3 d) {
  float h = clamp(d.y, 0.0, 1.0), day = dayOf(), low = exp(-max(uSun.y - 0.02, 0.0) * max(uSun.y - 0.02, 0.0) * 22.0) * smoothstep(-0.26, 0.0, uSun.y);
  vec2 s = uSun.xz / max(length(uSun.xz), 0.001), v = d.xz / max(length(d.xz), 0.001);
  float near = clamp(dot(s, v) * 0.5 + 0.5, 0.0, 1.0), n4 = near * near * near * near, dark = 0.7 + 0.6 * uMoon;
  vec3 zenith = mix(vec3(0.010, 0.021, 0.056) * dark, vec3(0.095, 0.25, 0.56), day), line = mix(vec3(0.050, 0.075, 0.125) * dark, vec3(0.60, 0.72, 0.79), day);
  float k = 1.0 - h; k = k * k; k = k * k * mix(k, 1.0, 0.35);
  vec3 c = mix(zenith, line, k);
  c = mix(c, c * vec3(0.93, 0.70, 0.66), low * k * 0.7);
  c += vec3(1.05, 0.43, 0.13) * low * n4 * exp(-h * 6.0) * 0.85 + vec3(0.40, 0.17, 0.24) * low * exp(-h * 4.0) * 0.28;
  float grey = smoothstep(0.55, 0.95, uOver);
  return mix(c, mix(vec3(0.017, 0.022, 0.034), vec3(0.47, 0.52, 0.56), day) * (0.86 + 0.24 * k) + vec3(0.25, 0.10, 0.03) * low * n4 * 0.4, grey * 0.92);
}
vec3 toned(vec3 c) { c = max(c, vec3(0.0)); c = c * (1.0 + c * 0.12) / (1.0 + c * 0.55); return pow(max(c * 1.22, vec3(0.00001)), vec3(1.0 / 2.2)); }
`;

export const SkyVert = `
out vec2 vAt;
void main() { vec2 p = vec2(gl_VertexID == 1 ? 3.0 : -1.0, gl_VertexID == 2 ? 3.0 : -1.0); vAt = p; gl_Position = vec4(p, 0.99999, 1.0); }`;

export const SkyFrag = `
in vec2 vAt; out vec4 colour;
uniform vec3 uRight, uUp, uAhead; uniform vec2 uWide; uniform vec2 uDrift; uniform float uSunSeen, uBank;
uniform vec4 uHeap[10]; uniform vec4 uMore[10];
${Common}
void main() {
  vec3 d = normalize(uAhead + uRight * vAt.x * uWide.x + uUp * vAt.y * uWide.y);
  vec3 c = air(d);
  float day = dayOf(), toSun = dot(d, uSun), low = smoothstep(0.35, 0.0, uSun.y), veil = 0.0;
  if (d.y > 0.015) {
    vec2 p = d.xz / (d.y + 0.05) * 1.5 + uDrift;
    float n = rough(p * vec2(0.9, 1.4)), cover = smoothstep(0.66 - 0.42 * uOver, 0.92 - 0.34 * uOver, n);
    float north = smoothstep(0.45, 1.0, d.z / max(length(d.xz), 0.001) + (n - 0.5) * 0.5) * smoothstep(0.62, 0.30, d.y) * smoothstep(0.52, 0.72, uBank);
    cover = max(cover, north * smoothstep(0.25, 0.5, n + north * 0.3));
    veil = cover * smoothstep(0.015, 0.12, d.y);
    vec3 lit = mix(vec3(0.022, 0.028, 0.042), vec3(0.93, 0.94, 0.95), day) * (0.72 + 0.34 * noise(p * 3.0)), warm = vec3(1.1, 0.55, 0.30) * smoothstep(-0.2, 0.05, uSun.y);
    lit = mix(lit, warm, low * 0.55 * (0.4 + 0.6 * clamp(toSun, 0.0, 1.0)));
    c = mix(c, mix(lit, air(vec3(d.x, 0.08, d.z)) * 0.96, smoothstep(0.6, 1.0, uOver) * 0.8), veil * 0.82);
  }
  float az = atan(d.x, d.z), up = asin(clamp(d.y, -1.0, 1.0));
  for (int i = 0; i < 10; i++) {
    vec4 h = uHeap[i], m = uMore[i];
    if (h.w < 0.01) continue;
    float x = az - h.x; x -= 6.2831853 * floor(x / 6.2831853 + 0.5); x /= h.z;
    float y = (up - h.y) / m.x;
    if (abs(x) > 1.5 || y < -0.3 || y > 1.7) continue;
    vec2 q = vec2(x * 2.2 + m.y * 17.0, y * 1.5 + m.y * 5.0);
    float n = noise(q * 1.3) * 0.55 + noise(q * 3.1 + 4.0) * 0.3 + noise(q * 7.0) * 0.15, tower = 1.0 - x * x * (1.0 + 0.7 * max(y, 0.0)) - 0.75 * max(y, 0.0);
    float body = tower + (n - 0.5) * 1.35, foot = smoothstep(-0.05, 0.10, y + (n - 0.5) * 0.10), thick = smoothstep(0.10, 0.34, body) * foot * h.w;
    float side = clamp(0.5 + 0.5 * (n - 0.5) * 3.0 + 0.35 * y, 0.0, 1.0);
    vec3 top = mix(vec3(0.030, 0.038, 0.058), vec3(1.10, 1.08, 1.04), day), belly = mix(vec3(0.016, 0.021, 0.034), vec3(0.50, 0.56, 0.62), day);
    top = mix(top, vec3(1.25, 0.62, 0.34), low * smoothstep(-0.2, 0.0, uSun.y) * (0.45 + 0.4 * clamp(toSun, 0.0, 1.0)));
    belly = mix(belly, vec3(0.16, 0.62, 0.46) * (0.35 + 0.75 * day), m.z * smoothstep(0.75, 0.1, y));
    vec3 lit = mix(belly, top, smoothstep(0.05, 0.85, side * 0.65 + y * 0.6));
    c = mix(c, mix(lit, air(vec3(d.x, 0.05, d.z)), m.w), thick);
    veil = max(veil, thick);
  }
  float disc = smoothstep(0.99990, 0.99996, toSun), ring = max(toSun, 0.0), open = uSunSeen * (1.0 - veil * 0.75);
  float r2 = ring * ring, r8 = r2 * r2 * r2 * r2, r64 = r8 * r8 * r8 * r8 * r8 * r8 * r8 * r8;
  c += mix(vec3(1.0, 0.93, 0.80), vec3(1.0, 0.50, 0.20), low) * (disc * 9.0 + r64 * r64 * r64 * 0.55 + r64 * 0.18) * open * step(-0.01, d.y);
  c = mix(c, air(vec3(d.x, 0.0, d.z)), smoothstep(0.0, -0.004, d.y));
  colour = vec4(toned(c + (hash(gl_FragCoord.xy) - 0.5) * 0.004), 1.0);
}`;

const Waves = `
uniform vec4 uWave[6]; uniform vec2 uPhase[6];
vec3 lifted(vec2 at, float far, out vec2 slope) {
  float y = 0.0; slope = vec2(0.0);
  for (int i = 0; i < 6; i++) {
    float keep = uWave[i].w * (1.0 - smoothstep(0.18, 0.6, far * uWave[i].z * 0.022)), a = dot(uWave[i].xy, at) * uWave[i].z + uPhase[i].x;
    y += keep * sin(a); slope += uWave[i].xy * (uWave[i].z * keep * cos(a));
  }
  return vec3(at.x, y, at.y);
}`;

export const SeaVert = `
layout(location = 0) in vec2 aAt;
uniform mat4 uSee; uniform vec2 uFrom;
out vec3 vAt; out vec2 vSlope;
${Waves}
void main() { vec2 at = aAt + uFrom; vAt = lifted(at, length(aAt), vSlope); gl_Position = uSee * vec4(vAt, 1.0); }`;

export const SeaFrag = `
in vec3 vAt; in vec2 vSlope; out vec4 colour;
uniform vec3 uEye; uniform vec2 uScroll; uniform vec3 uLine; uniform float uReach, uSunSeen, uTime, uInStream; uniform vec2 uGo, uSwell; uniform float uFlow;
${Common}
void main() {
  vec3 to = vAt - uEye; float far = length(to); vec3 d = to / far;
  vec2 w = vAt.xz + uScroll; float fine = 1.0 / (1.0 + far * 0.035), mid = 1.0 / (1.0 + far * 0.006);
  vec2 q = w * 0.55 + uGo * uTime * 0.7, e = vec2(0.35, 0.0);
  float n0 = rough(q), a = noise(q * 3.7 - uGo * uTime * 1.3), b = noise(q * 3.7 - uGo * uTime * 1.3 + e.xy * 1.2), g = noise(q * 3.7 - uGo * uTime * 1.3 + e.yx * 1.2);
  vec2 slope = vSlope + vec2(rough(q + e.xy) - n0, rough(q + e.yx) - n0) * 0.62 * mid + vec2(b - a, g - a) * 0.16 * fine;
  vec3 n = normalize(vec3(-slope.x, 1.0, -slope.y));
  float face = clamp(dot(n, -d), 0.02, 1.0), f1 = 1.0 - face, f2 = f1 * f1, fresnel = 0.02 + 0.98 * f2 * f2 * f1;
  fresnel *= mix(1.0, 0.62, smoothstep(40.0, 500.0, far));
  vec3 r = reflect(d, n); r.y = abs(r.y) + 0.02; r = normalize(r);
  float day = dayOf(), off = vAt.z - uLine.x - (vAt.x) * uLine.y, inside = mix(uInStream, smoothstep(-3.0, 3.0, off * uLine.z), step(abs(uLine.x), 900.0));
  vec3 deep = mix(vec3(0.010, 0.098, 0.128), vec3(0.004, 0.036, 0.112), inside) * (0.10 + 0.95 * day) * (0.75 + 0.25 * uSunSeen);
  deep += vec3(0.02, 0.12, 0.11) * day * max(vSlope.x * uSun.x + vSlope.y * uSun.z, 0.0) * 1.4;
  vec3 c = mix(deep, air(r) * mix(vec3(1.0), vec3(0.62, 0.72, 0.88), inside), fresnel);
  c *= clamp(1.0 + dot(vSlope, uSwell) * 7.0 * (1.0 - smoothstep(250.0, 1500.0, far)), 0.62, 1.4);
  vec3 half3 = normalize(uSun - d); float gl = max(dot(n, half3), 0.0), g2 = gl * gl, g8 = g2 * g2 * g2 * g2, g64 = g8 * g8 * g8 * g8 * g8 * g8 * g8 * g8;
  c += mix(vec3(1.0, 0.92, 0.78), vec3(1.0, 0.48, 0.18), smoothstep(0.35, 0.0, uSun.y)) * (g64 * g64 * 2.2 + g64 * 0.10) * uSunSeen * smoothstep(-0.02, 0.06, uSun.y);
  float cap = smoothstep(0.70, 0.86, rough(w * 0.16 + uGo * uTime * 0.12)) * smoothstep(0.03, 0.10, dot(vSlope, uGo) + n0 * 0.06) * mid, foam = cap * 0.5;
  if (abs(uLine.x) < 900.0) {
    float wander = (rough(vec2(w.x * 0.035, 3.0)) - 0.5) * 16.0, o = off + wander, band = exp(-o * o / 70.0), wide = exp(-o * o / 2600.0);
    float deepIn = max(off * uLine.z, 0.0), along = w.x - uFlow * uTime * 5.0, lace = rough(vec2(along * 0.22, off * 0.9)), comb = along - uFlow * deepIn * 2.6, strings = smoothstep(0.50, 0.66, rough(vec2(comb * 0.16, deepIn * 0.05 + 9.0))) * step(0.01, deepIn);
    foam = max(foam, band * smoothstep(0.30, 0.55, lace) * 1.05 + exp(-o * o / 4200.0) * strings * 0.80);
    float weed = smoothstep(0.74, 0.82, noise(vec2(comb * 0.30, off * 0.36))) * exp(-o * o / 300.0);
    c = mix(c, vec3(0.13, 0.10, 0.03) * (0.12 + day), weed * 0.8);
  }
  c = mix(c, mix(vec3(0.13, 0.20, 0.24), vec3(0.88, 0.92, 0.93), day) * (0.8 + 0.2 * n0), clamp(foam, 0.0, 1.0));
  float haze = 1.0 - exp(-far / (uReach * 0.55));
  c = mix(c, air(vec3(d.x, 0.0, d.z)), clamp(max(haze, smoothstep(2200.0, 3900.0, far)), 0.0, 1.0));
  colour = vec4(toned(c), 1.0);
}`;

export const SolidVert = `
layout(location = 0) in vec3 aAt; layout(location = 1) in vec3 aOut; layout(location = 2) in vec4 aHue;
uniform mat4 uSee, uLaid; out vec3 vOut, vAt; out vec4 vHue; out vec3 vOwn;
void main() { vec4 at = uLaid * vec4(aAt, 1.0); vAt = at.xyz; vOwn = aAt; vOut = mat3(uLaid) * aOut; vHue = aHue; gl_Position = uSee * at; }`;

export const SolidFrag = `
in vec3 vOut, vAt, vOwn; in vec4 vHue; out vec4 colour;
uniform vec3 uEye; uniform float uSunSeen;
${Common}
void main() {
  vec3 n = normalize(vOut); if (dot(n, uEye - vAt) < 0.0) n = -n;
  float day = dayOf(), low = smoothstep(0.35, 0.0, uSun.y), lit = max(dot(n, uSun), 0.0) * uSunSeen * smoothstep(-0.02, 0.08, uSun.y);
  if (vHue.a > 1.5) lit = max(lit, max(dot(-n, uSun), 0.0) * 0.55 * uSunSeen * smoothstep(-0.02, 0.08, uSun.y));
  vec3 sky = mix(vec3(0.055, 0.070, 0.115) * (0.7 + 0.6 * uMoon), vec3(0.42, 0.50, 0.58), day) * (0.68 + 0.32 * n.y), sea = mix(vec3(0.01, 0.016, 0.028), vec3(0.08, 0.13, 0.15), day) * (0.5 - 0.5 * n.y);
  float cloth = step(1.5, vHue.a), grain = mix(noise(vec2(vOwn.x * 46.0 + vOwn.y * 31.0, vOwn.z * 3.1 + vOwn.y * 2.0)) * 0.5 + noise(vOwn.xz * 13.0 + vOwn.y * 9.0) * 0.5, 0.35 + 0.3 * noise(vOwn.xy * vec2(5.0, 1.3)) + 0.2 * noise(vOwn.xy * vec2(90.0, 14.0)), cloth);
  vec3 c = vHue.rgb * (0.76 + 0.46 * grain * step(0.5, vHue.a) + 0.2 * step(vHue.a, 0.5)) * (sky + sea + mix(vec3(1.32, 1.22, 1.05), vec3(1.35, 0.72, 0.38), low) * lit);
  colour = vec4(toned(c), 1.0);
}`;

export const StarVert = `
layout(location = 0) in vec3 aWay; layout(location = 1) in vec4 aHue;
uniform mat4 uSee; uniform vec3 uEye, uTurnX, uTurnY, uTurnZ; uniform float uShown, uSize, uClock, uBank; uniform vec4 uHeap[10], uMore[10]; out vec4 vHue;
void main() {
  vec3 d = uTurnX * aWay.x + uTurnY * aWay.y + uTurnZ * aWay.z;
  float dim = clamp(d.y * 6.0 + 0.30, 0.0, 1.0), blink = 1.0 + 0.16 * sin(uClock * 5.0 + aWay.x * 900.0) * (1.0 - d.y);
  float az = atan(d.x, d.z), up = asin(clamp(d.y, -1.0, 1.0)), open = 1.0 - smoothstep(0.75, 1.0, d.z / max(length(d.xz), 0.001)) * smoothstep(0.62, 0.40, d.y) * smoothstep(0.55, 0.72, uBank);
  for (int i = 0; i < 10; i++) {
    float x = az - uHeap[i].x; x = (x - 6.2831853 * floor(x / 6.2831853 + 0.5)) / uHeap[i].z;
    float y = (up - uHeap[i].y) / uMore[i].x;
    open *= 1.0 - uHeap[i].w * smoothstep(0.0, 0.3, 1.0 - x * x - 0.75 * max(y, 0.0)) * smoothstep(-0.08, 0.05, y);
  }
  gl_Position = uSee * vec4(uEye + d * 3000.0, 1.0);
  gl_PointSize = uSize * clamp(1.3 + sqrt(max(aHue.a, 0.0)) * 1.5, 1.9, 6.4);
  vHue = vec4(aHue.rgb, clamp(aHue.a * 0.62 + 0.24, 0.0, 2.2) * dim * uShown * blink * open * step(0.0, d.y));
}`;

export const StarFrag = `
in vec4 vHue; out vec4 colour;
void main() { vec2 p = gl_PointCoord * 2.0 - 1.0; float r = clamp(1.0 - dot(p, p), 0.0, 1.0); colour = vec4(vHue.rgb * vHue.a * r * r, 0.0); }`;

export const FarVert = `
layout(location = 0) in vec3 aAt; layout(location = 1) in vec4 aHue;
uniform mat4 uSee; uniform vec3 uEye; out vec4 vHue; out vec3 vWay;
void main() { vHue = aHue; vWay = aAt - uEye; gl_Position = uSee * vec4(aAt, 1.0); }`;

export const FarFrag = `
in vec4 vHue; in vec3 vWay; out vec4 colour;
${Common}
void main() {
  vec3 d = normalize(vWay); float day = dayOf();
  vec3 c = vHue.rgb * mix(vec3(0.045, 0.06, 0.10), vec3(1.0), day) * mix(vec3(1.0), vec3(1.1, 0.72, 0.52), smoothstep(0.35, 0.0, uSun.y) * day);
  c += vec3(0.11, 0.15, 0.17) * step(0.84, vHue.r) * step(vHue.r, 1.0) * (1.0 - day) + max(vHue.rgb - 1.0, vec3(0.0));
  colour = vec4(toned(mix(air(vec3(d.x, max(d.y, 0.0), d.z)), c, clamp(vHue.a, 0.0, 1.0))), 1.0);
}`;
