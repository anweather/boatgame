// The shaders of the city under the sea's page: every surface lit by the sun through the waves, the sky's light left at its depth and the lamps' laid in its corners; then the water between it and the eye, marched so that shafts, dark caves and lamps show in it; the sea's face and a bell's water from below and above.
export const water = `
uniform vec3 uFalls, uTakes, uSun, uSunLight, uSkyLight;
uniform float uTime, uClear;
uniform highp sampler2D uNets;
uniform highp sampler2DShadow uShade;
uniform mat4 uSunSees;
vec3 left(float depth) { return exp(-max(depth, 0.0) / uFalls); }
vec3 through(float m) { return exp(-uTakes * uClear * max(m, 0.0)); }
vec2 above(vec3 p) { return p.xz - uSun.xz / uSun.y * p.y; }
float nets(vec3 p) {
  vec2 q = above(p);
  float deep = -p.y, soft = clamp(deep / 9.0, 0.0, 3.2);
  float a = textureLod(uNets, q / 7.3 + vec2(0.021, 0.013) * uTime, soft).r, b = textureLod(uNets, q.yx / 9.1 - vec2(0.017, 0.019) * uTime, soft).r;
  float n = min(a, b) * 3.4;
  return mix(1.0, n, 0.9 * exp(-deep / 16.0));
}
float shafts(vec3 p) {
  vec2 q = above(p);
  float a = textureLod(uNets, q / 21.0 + vec2(0.006, 0.004) * uTime, 3.5).r, b = textureLod(uNets, q.yx / 15.0 - vec2(0.005, 0.007) * uTime, 3.0).r;
  float n = a * b * 9.0;
  return clamp(n * n * 0.75, 0.0, 3.0);
}
float shaded(vec3 p) {
  vec3 s = (uSunSees * vec4(p, 1.0)).xyz * 0.5 + 0.5;
  if (any(lessThan(s, vec3(0.0))) || any(greaterThan(s, vec3(1.0)))) return 1.0;
  return texture(uShade, vec3(s.xy, s.z));
}`;

const Lit = `
uniform sampler2D uGrain;
uniform float uLamps, uDay;
float grain(vec3 p, vec3 w) { return textureLod(uGrain, p.zy, 0.0).r * w.x + textureLod(uGrain, p.xz, 0.0).r * w.y + textureLod(uGrain, p.xy, 0.0).r * w.z; }
float at4(sampler2D t, vec3 p, vec3 w, int c) { return texture(t, p.zy)[c] * w.x + texture(t, p.xz)[c] * w.y + texture(t, p.xy)[c] * w.z; }
vec3 bumped(vec3 n, vec3 p, float h, float k) {
  vec3 dx = dFdx(p), dy = dFdy(p);
  float hx = dFdx(h), hy = dFdy(h);
  vec3 r1 = cross(dy, n), r2 = cross(n, dx);
  float d = dot(dx, r1);
  vec3 g = sign(d) * (hx * r1 + hy * r2);
  return normalize(max(abs(d), 1e-7) * n - k * g);
}
vec3 lit(vec3 albedo, vec3 n, vec3 p, float sky, vec3 lamps, float gives, float shine, vec3 eye) {
  float depth = -p.y;
  vec3 L = left(depth);
  float ndl = dot(n, uSun), face = max(ndl, 0.0) + gives * max(-ndl, 0.0);
  float sun = face > 0.001 ? shaded(p + n * 0.22) * mix(1.0, 2.3 * shafts(p), smoothstep(12.0, 26.0, depth)) : 0.0;
  vec3 direct = uSunLight * L * exp(-depth / 34.0) * sun * face * nets(p);
  vec3 around = 1.7 * uSkyLight * L * (0.08 + 1.4 * pow(sky, 0.72)) * (0.76 + 0.24 * mix(n.y, 1.0, gives));
  vec3 lamp = lamps * lamps * 4.0 * uLamps;
  vec3 c = albedo * (direct + around + lamp);
  vec3 v = normalize(eye - p), h = normalize(v + uSun);
  float rim = pow(1.0 - max(dot(n, v), 0.0), 4.0);
  c += shine * (direct * pow(max(dot(n, h), 0.0), 40.0) * 1.6 + (around + lamp) * rim * 0.35);
  return c;
}`;

const stuffs = `
vec3 dressed(int stuff, vec3 p, inout vec3 n, vec3 albedo, out float shine, out float gives, out float glow, bool front, float far) {
  vec3 w = pow(abs(n), vec3(4.0));
  w /= w.x + w.y + w.z;
  shine = 0.02; gives = 0.0; glow = 0.0;
  float near = 1.0 - smoothstep(10.0, 34.0, far);
  if (stuff == 0) {
    float a = at4(uGrain, p * 0.21, w, 0), b = at4(uGrain, p * 0.9, w, 0), c = at4(uGrain, p * 1.7, w, 1);
    n = bumped(n, p, a * 0.34 + b * 0.085 * near + c * 0.018 * near, 1.0);
    albedo *= 0.78 + 0.6 * a + 0.4 * (b - 0.5);
    float crust = smoothstep(0.52, 0.66, at4(uGrain, p * 0.47 + 0.3, w, 0));
    albedo = mix(albedo, albedo * vec3(1.25, 0.86, 0.92), crust * 0.7);
    albedo *= mix(1.0, 0.72 + 0.5 * c, near);
  } else if (stuff == 1) {
    float r = sin(dot(p.xz, vec2(5.2, 2.6)) + 3.0 * textureLod(uGrain, p.xz * 0.06, 1.0).r * 6.28) * 0.5 + 0.5, g = texture(uGrain, p.xz * 2.7).r;
    n = bumped(n, p, (r * 0.035 + g * 0.006) * near, 1.0);
    albedo *= 0.9 + 0.13 * r * near + 0.12 * (g - 0.5);
    shine = 0.02;
  } else if (stuff == 2) {
    float a = at4(uGrain, p * 1.05, w, 1), b = at4(uGrain, p * 0.33, w, 0), c = at4(uGrain, p * 3.1, w, 1);
    n = bumped(n, p, a * 0.032 * near + b * 0.16 + c * 0.006 * near, 1.0);
    albedo *= mix(1.0, 0.74 + 0.5 * a, near) * (0.85 + 0.5 * b);
    shine = 0.05;
  } else if (stuff == 3) {
    float a = at4(uGrain, p * vec3(1.6, 0.4, 1.6), w, 0);
    n = bumped(n, p, a * 0.03 * near, 1.0);
    albedo *= 0.8 + 0.34 * a;
    shine = 0.12;
  } else if (stuff == 4) {
    float row = p.y / 0.27, seam = abs(fract(row) - 0.5) * 2.0, a = at4(uGrain, p * vec3(0.35, 3.0, 0.35), w, 0);
    n = bumped(n, p, (smoothstep(1.0, 0.9, seam) * 0.03 + a * 0.02) * near, 1.0);
    albedo *= (0.7 + 0.6 * a) * mix(1.0, smoothstep(1.0, 0.92, seam) * 0.75 + 0.25, near);
  } else if (stuff == 5) {
    float a = at4(uGrain, p * 2.4, w, 0);
    if (vColour.a < 0.75 * at4(uGrain, p * 1.3, w, 0) - 0.12) discard;
    albedo *= (0.85 + 0.3 * a) * (vColour.a < 0.62 && vColour.a > 0.4 ? 1.35 : 1.0) * (0.9 + 0.1 * sin(p.y * 90.0)); shine = 0.16; gives = 0.55;
  } else if (stuff == 6) {
    float a = at4(uGrain, p * vec3(3.0, 0.5, 3.0), w, 0);
    if (vColour.a < 0.5 * at4(uGrain, p * 1.9, w, 0) - 0.14) discard;
    albedo *= 0.55 + 0.9 * a; gives = 0.7; shine = 0.1;
  } else if (stuff == 7) {
    vec2 q = w.y > 0.6 ? p.xz : vec2(w.x > w.z ? p.z : p.x, p.y);
    vec2 k = abs(fract(vec2(q.x + q.y, q.x - q.y) * 3.2) - 0.5);
    float line = min(k.x, k.y), wide = mix(0.05, 0.14, smoothstep(6.0, 26.0, far));
    if (line > wide && far < 44.0) discard;
    gives = 0.5;
  } else if (stuff == 8) { shine = 0.1; }
  else if (stuff == 10) { shine = 0.5; }
  return albedo;
}`;

export const solid = {
  vert: `
layout(location=0) in vec3 aAt; layout(location=1) in vec2 aStuff; layout(location=2) in vec3 aOut; layout(location=3) in vec4 aColour; layout(location=4) in vec4 aLight;
uniform mat4 uSees; uniform vec3 uLo, uSize; uniform float uTime;
out vec3 vAt, vOut, vStill; out vec4 vColour, vLight; flat out int vStuff;
void main() {
  vec3 p = uLo + aAt * uSize;
  vStill = p;
  float g = aStuff.y / 255.0;
  p += g * vec3(sin(uTime * 0.9 + p.x * 0.6 + p.y * 0.8) * 0.34, sin(uTime * 1.3 + p.x) * 0.06, cos(uTime * 0.75 + p.z * 0.6 + p.y * 0.7) * 0.34);
  vAt = p; vOut = aOut; vColour = aColour; vLight = aLight; vStuff = int(aStuff.x + 0.5);
  gl_Position = uSees * vec4(p, 1.0);
}`,
  frag: `${water}${Lit}
in vec3 vAt, vOut, vStill; in vec4 vColour, vLight; flat in int vStuff;
${stuffs}
uniform vec3 uEye;
out vec4 o;
void main() {
  vec3 n = normalize(vOut);
  if (vStuff >= 5 && vStuff <= 7 && dot(n, uEye - vAt) < 0.0) n = -n;
  float shine, gives, glow;
  vec3 a = dressed(vStuff, vStill, n, pow(vColour.rgb, vec3(2.2)), shine, gives, glow, gl_FrontFacing, distance(uEye, vAt));
  o = vec4(lit(a, n, vAt, vLight.x, vLight.yzw, gives, shine, uEye), 1.0);
}`,
};

export const grown = {
  vert: `
layout(location=0) in vec3 aAt; layout(location=1) in vec3 aOut; layout(location=2) in vec3 aTint;
layout(location=3) in vec4 iAt; layout(location=4) in vec4 iUp; layout(location=5) in vec4 iColour; layout(location=6) in vec2 iLamp;
uniform mat4 uSees; uniform float uTime; uniform int uKind;
out vec3 vAt, vOut, vStill, vColour, vLamp; out float vSky, vGives; flat out int vStuff;
void main() {
  vec3 up = uKind == 1 ? vec3(0, 1, 0) : normalize(iUp.xyz), side = normalize(abs(up.y) > 0.99 ? vec3(1, 0, 0) : cross(vec3(0, 1, 0), up)), fore = cross(side, up);
  float c = cos(iUp.w), s = sin(iUp.w), size = iAt.w;
  mat3 m = mat3(side * c + fore * s, up, fore * c - side * s);
  vec3 q = aAt, n = aOut;
  if (uKind == 1) {
    float t = aTint.z;
    vec3 p = iAt.xyz + m * (q * size);
    float beat = uTime * 0.8 + iUp.w;
    p += iUp.xyz * size * 0.62 * t * t + vec3(sin(beat + t * 2.6), 0.0, cos(beat * 0.8 + t * 2.2)) * 0.075 * size * t;
    p.y -= size * 0.2 * t * t * length(iUp.xyz);
    vAt = p;
  } else {
    q += aTint.z * vec3(sin(uTime * 1.1 + iAt.x + q.y * 3.0), 0.0, cos(uTime * 0.9 + iAt.z + q.y * 3.0)) * 0.12;
    vAt = iAt.xyz + m * (q * size);
  }
  vOut = m * n; vStill = q * size + iAt.xyz;
  vColour = mix(iColour.rgb * aTint.x, vec3(0.95, 0.9, 0.78), aTint.y * 0.7);
  vSky = iColour.w * (0.55 + 0.45 * aTint.x); vGives = uKind == 1 ? 1.0 : 0.0;
  vLamp = vec3(mod(iLamp.x, 256.0), floor(iLamp.x / 256.0), iLamp.y) / 255.0;
  vStuff = uKind;
  gl_Position = uSees * vec4(vAt, 1.0);
}`,
  frag: `${water}${Lit}
in vec3 vAt, vOut, vStill, vColour, vLamp; in float vSky, vGives; flat in int vStuff;
uniform vec3 uEye; uniform float uRough;
out vec4 o;
void main() {
  vec3 n = normalize(vOut), a = pow(max(vColour, 0.0), vec3(2.2));
  if (dot(n, uEye - vAt) < 0.0) n = -n;
  if (vStuff == 2) { o = vec4(a * 2.6 * (0.8 + 0.2 * sin(uTime * 0.7 + vStill.x * 3.0)) * (0.35 + 0.65 * uLamps), 1.0); return; }
  if (vStuff == 0) {
    vec3 w = pow(abs(n), vec3(4.0)); w /= w.x + w.y + w.z;
    float near = 1.0 - smoothstep(4.0, 14.0, distance(uEye, vAt)), g = at4(uGrain, vStill * 4.0, w, 1);
    a *= mix(1.0, 0.7 + 0.5 * g, near * uRough);
    n = bumped(n, vStill, g * 0.009 * near * uRough, 1.0);
  }
  o = vec4(lit(a, n, vAt, vSky, vLamp, vGives * 0.8 + 0.12, 0.06, uEye), 1.0);
}`,
};

export const folk = {
  vert: `
layout(location=0) in vec3 aAt; layout(location=1) in vec3 aOut; layout(location=2) in vec4 aColour;
uniform mat4 uSees; uniform vec4 uPlace, uTurn; uniform float uTime, uBeat; uniform int uSwims;
out vec3 vAt, vOut, vStill; out vec3 vColour; flat out int vStuff;
void main() {
  vec3 q = aAt;
  float t = uTime * (uSwims == 1 ? 4.2 : 1.1) + uBeat;
  if (uSwims == 1) q.y += sin(t + q.z * 2.4) * 0.1 * smoothstep(0.3, -1.1, q.z);
  else if (uSwims == 0) q += vec3(sin(t + q.y * 2.0), 0.35 * sin(t * 0.8), cos(t * 0.83 + q.y * 2.0)) * 0.035 * smoothstep(0.35, -0.9, q.y) + vec3(0.0, sin(t * 0.8) * 0.025, 0.0);
  float s = sin(uTurn.x), c = cos(uTurn.x), sp = sin(uTurn.y), cp = cos(uTurn.y);
  mat3 m = mat3(c, 0, -s, 0, 1, 0, s, 0, c) * mat3(1, 0, 0, 0, cp, sp, 0, -sp, cp);
  vStill = q; vAt = uPlace.xyz + m * q * uPlace.w; vOut = m * aOut; vColour = aColour.rgb; vStuff = int(aColour.a * 255.0 + 0.5);
  gl_Position = uSees * vec4(vAt, 1.0);
}`,
  frag: `${water}${Lit}
in vec3 vAt, vOut, vStill, vColour; flat in int vStuff;
uniform vec3 uEye, uLamp; uniform float uSkyHere; uniform int uDry;
uniform vec3 uLampAt;
out vec4 o;
void main() {
  vec3 n = normalize(vOut), a = pow(vColour, vec3(2.2)), w = pow(abs(n), vec3(4.0));
  w /= w.x + w.y + w.z;
  float g = at4(uGrain, vStill * (vStuff == 8 ? 5.0 : 3.0), w, vStuff == 8 ? 1 : 0), near = 1.0 - smoothstep(2.0, 7.0, distance(uEye, vAt));
  if (vStuff != 10) { a *= mix(1.0, 0.82 + 0.3 * g, near); n = bumped(n, vStill, g * (vStuff == 5 ? 0.008 : 0.0016) * near, 1.0); }
  vec3 to = normalize(uLampAt - vAt);
  float face = 0.36 + 0.64 * max(dot(n, to), 0.0), deep = vStuff == 8 ? 0.25 : 0.0;
  face = mix(face, 0.5 + 0.5 * dot(n, to), deep);
  o = vec4(lit(a, n, vAt, uSkyHere, sqrt(uLamp * face / 4.0), 0.05, vStuff == 10 ? 1.4 : vStuff == 8 ? 0.1 : 0.05, uEye), 1.0);
  if (vStuff == 10) o.rgb += pow(max(dot(reflect(normalize(vAt - uEye), n), to), 0.0), 60.0) * uLamp * 6.0;
}`,
};

export const fish = {
  vert: grown.vert.replace('vAt = iAt.xyz + m * (q * size);\n  }', 'q.x += sin(uTime * 9.0 + iColour.w * 40.0 + q.z * -5.0) * 0.09 * aTint.z; vAt = iAt.xyz + m * (q * size);\n  }').replace('normalize(abs(up.y) > 0.99 ? vec3(1, 0, 0) : cross(vec3(0, 1, 0), up))', 'vec3(1, 0, 0)').replace('fore = cross(side, up)', 'fore = vec3(0, 0, 1)').replace('normalize(iUp.xyz)', 'vec3(0, 1, 0)').replace('mat3(side * c + fore * s, up, fore * c - side * s)', 'mat3(c, 0, -s, 0, 1, 0, s, 0, c) * mat3(1, 0, 0, 0, cos(iUp.x), sin(iUp.x), 0, -sin(iUp.x), cos(iUp.x))').replace('vSky = iColour.w * (0.55 + 0.45 * aTint.x)', 'vSky = iUp.y'),
  frag: grown.frag,
};

export const shade = {
  solid: { vert: solid.vert, frag: `in vec3 vStill; in vec3 vOut; flat in int vStuff; void main() { if (vStuff == 7) discard; }` },
  grown: { vert: grown.vert, frag: `void main() {}` },
};

export const face = {
  vert: `layout(location=0) in vec2 aAt; uniform mat4 uSees; uniform vec4 uDisc; out vec3 vAt; out vec2 vOn; void main() { vOn = aAt; vAt = vec3(uDisc.x + aAt.x * uDisc.w, uDisc.y, uDisc.z + aAt.y * uDisc.w); gl_Position = uSees * vec4(vAt, 1.0); }`,
  frag: `${water}
in vec3 vAt; in vec2 vOn; uniform vec3 uEye, uSunAir, uSkyHigh, uSkyLow, uLamp; uniform int uBell; uniform float uDay;
out vec4 o;
float h(vec2 q) { return textureLod(uNets, q, 2.0).r; }
void main() {
  if (uBell == 1 && dot(vOn, vOn) > 1.0) discard;
  float far = distance(uEye, vAt), k = 1.0 / (1.0 + far * 0.03);
  vec2 q = vAt.xz;
  vec2 s = vec2(0.0);
  for (int i = 0; i < 5; i++) {
    float f = 0.35 * pow(1.75, float(i)), a = float(i) * 1.9 + 0.6;
    vec2 d = vec2(cos(a), sin(a));
    s += d * cos(dot(q, d) * f + uTime * sqrt(9.8 * f) * 0.55 + sin(dot(q, d.yx) * f * 0.6)) * 0.075;
  }
  if (uBell == 1) { s *= 0.05; s += (vec2(h(q * 0.21 + uTime * 0.012), h(q.yx * 0.23 - uTime * 0.01)) - 0.24) * 0.16; } else s *= k;
  vec3 n = normalize(vec3(-s.x, 1.0, -s.y)), v = normalize(vAt - uEye);
  if (uBell == 1 && uEye.y > vAt.y) {
    float f = 0.03 + 0.97 * pow(1.0 - max(-dot(v, n), 0.0), 5.0);
    vec3 r = reflect(v, n);
    vec3 c = uLamp * (0.045 + 0.1 * max(r.y, 0.0) + 3.0 * pow(max(r.y, 0.0), 50.0)) + vec3(0.001, 0.004, 0.005);
    o = vec4(c, clamp(f + 0.05, 0.0, 1.0)); return;
  }
  vec3 up = refract(v, -n, 1.333);
  if (uBell == 1) {
    float f = dot(up, up) < 0.01 ? 1.0 : 0.25;
    o = vec4(uLamp * 0.035 + uSkyLight * left(-vAt.y) * 0.3, mix(0.22, 0.75, f)); return;
  }
  vec3 mirror = uSkyLight * left(14.0) * 0.55 + uSunLight * left(18.0) * 0.12;
  vec3 c = mirror;
  if (dot(up, up) > 0.01) {
    float f = 0.02 + 0.98 * pow(1.0 - max(dot(up, n), 0.0), 5.0);
    vec3 sky = mix(uSkyLow, uSkyHigh, pow(max(up.y, 0.0), 0.5));
    sky += uSunLight * (pow(max(dot(up, uSunAir), 0.0), 900.0) * 60.0 + pow(max(dot(up, uSunAir), 0.0), 24.0) * 1.3);
    c = mix(sky, mirror, clamp(f, 0.0, 1.0));
  }
  o = vec4(c * (1.0 - smoothstep(55.0, 100.0, far)), 1.0);
}`,
};

export const specks = {
  vert: `layout(location=0) in vec3 aAt; layout(location=1) in float aBright; uniform mat4 uSees; uniform vec3 uEye; out float vB; out vec3 vAt; void main() { vAt = aAt; float m = distance(aAt, uEye); vB = aBright * smoothstep(0.3, 1.2, m) / (1.0 + m * m * 0.012); gl_Position = uSees * vec4(aAt, 1.0); }`,
  frag: `${water}
in float vB; in vec3 vAt; uniform vec3 uEye; uniform highp sampler3D uAir; uniform vec3 uAirLo, uAirSize; uniform float uLamps; out vec4 o;
void main() { vec4 a = texture(uAir, (vAt - uAirLo) / uAirSize); vec3 c = (uSkyLight * left(-vAt.y) * (0.1 + a.a) + a.rgb * a.rgb * 4.0 * uLamps); o = vec4(c * through(distance(uEye, vAt)) * vB, 0.0); }`,
};

const whole = `out vec2 vOn; void main() { vec2 p = vec2((gl_VertexID << 1) & 2, gl_VertexID & 2); vOn = p; gl_Position = vec4(p * 2.0 - 1.0, 0.0, 1.0); }`;

const back = `
uniform highp sampler2D uDepth; uniform mat4 uBack; uniform vec3 uEye; uniform vec2 uNearFar; uniform vec4 uAirPocket;
vec3 looked(vec2 on) { return (uBack * vec4(on * 2.0 - 1.0, 0.0, 1.0)).xyz; }
float metres(float z) { float n = uNearFar.x, f = uNearFar.y; return 2.0 * n * f / (f + n - (z * 2.0 - 1.0) * (f - n)); }
float dryFor(vec3 way, float far) { return uAirPocket.w < 0.5 ? 0.0 : way.y < 0.0 ? min(far, (uEye.y - uAirPocket.y) / -way.y) : far; }`;

export const veil = {
  vert: whole,
  frag: `${water}${back}
in vec2 vOn; uniform highp sampler3D uAir; uniform vec3 uAirLo, uAirSize; uniform float uLamps, uTurn; uniform int uSteps; out vec4 o;
float hash(vec2 p) { return fract(52.9829189 * fract(dot(p, vec2(0.06711056, 0.00583715)))); }
void main() {
  vec3 w = looked(vOn);
  float far = min(metres(textureLod(uDepth, vOn, 0.0).r) * length(w), 110.0);
  w = normalize(w);
  if (w.y > 0.0) far = min(far, -uEye.y / w.y);
  float dry = dryFor(w, far), long_ = far - dry, n = float(uSteps), j = hash(gl_FragCoord.xy + uTurn * 5.588238);
  float toward = max(dot(w, uSun), 0.0), phase = 0.35 + 1.5 * pow(toward, 5.0) + 0.5 * pow(toward, 1.5);
  vec3 sum = vec3(0.0), b = vec3(0.0105, 0.0165, 0.0195) * uClear * 1.35;
  float was = 0.0;
  for (int i = 0; i < uSteps; i++) {
    float t = (float(i) + 1.0) / n, now = long_ * (0.35 * t + 0.65 * t * t), step_ = now - was, mid = was + step_ * j;
    was = now;
    vec3 p = uEye + w * (dry + mid);
    vec4 a = textureLod(uAir, (p - uAirLo) / uAirSize, 0.0);
    if (p.z > uAirLo.z + uAirSize.z || p.x < uAirLo.x || p.x > uAirLo.x + uAirSize.x) a = vec4(0.0, 0.0, 0.0, 1.0);
    float depth = -p.y, open = a.a;
    vec3 L = left(depth);
    vec3 e = uSkyLight * L * (0.05 + 0.95 * open * open) * 0.9 + uSunLight * L * exp(-depth / 34.0) * shaded(p) * mix(1.0, shafts(p), 0.85) * phase * 1.15 + a.rgb * a.rgb * 4.0 * uLamps * 1.5;
    sum += e * b * through(mid) * step_;
  }
  o = vec4(sum, far);
}`,
};

export const shown = {
  vert: whole,
  frag: `${water}${back}
in vec2 vOn; uniform highp sampler2D uSeen, uVeil; uniform float uExposed, uBreath, uAdapt; uniform vec3 uHere; uniform vec2 uVeilDot; out vec4 o;
vec3 film(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
  vec3 w = looked(vOn);
  float far = min(metres(textureLod(uDepth, vOn, 0.0).r) * length(w), 110.0);
  w = normalize(w);
  if (w.y > 0.0) far = min(far, max(-uEye.y / w.y, 0.0));
  vec4 v = vec4(0.0);
  float s = 0.0;
  for (int i = 0; i < 9; i++) {
    vec4 t = textureLod(uVeil, vOn + vec2(i % 3 - 1, i / 3 - 1) * uVeilDot, 0.0);
    float k = 1.0 / (0.02 + abs(t.a - far) / (1.0 + far * 0.25));
    v += t * k; s += k;
  }
  v /= s;
  vec3 c = textureLod(uSeen, vOn, 0.0).rgb * through(far - dryFor(w, far)) + v.rgb;
  c *= uExposed;
  vec3 tint = uHere / dot(uHere, vec3(0.25, 0.55, 0.2));
  c /= mix(vec3(1.0), max(tint, vec3(0.25)), uAdapt);
  vec2 q = vOn - 0.5;
  c *= 1.0 - dot(q, q) * 0.45;
  c = mix(vec3(dot(c, vec3(0.25, 0.6, 0.15))), c, 0.86);
  c = pow(film(c), vec3(1.0 / 2.2));
  float ring = smoothstep(0.15 + uBreath * 0.75, 0.05 + uBreath * 0.5, length(q));
  c *= uBreath >= 1.0 ? 1.0 : mix(0.0, 1.0, ring);
  c += (fract(sin(dot(gl_FragCoord.xy, vec2(12.9898, 78.233))) * 43758.5453) - 0.5) / 255.0;
  o = vec4(c, 1.0);
}`,
};

export const halo = {
  vert: `layout(location=0) in vec2 aAt; layout(location=1) in vec3 iAt; layout(location=2) in vec3 iLight; uniform mat4 uSees; uniform vec3 uRight, uUp, uEye; out vec2 vOn; out vec3 vLight, vAt; void main() { vOn = aAt; vLight = iLight; vec3 to = normalize(uEye - iAt); vAt = iAt; gl_Position = uSees * vec4(iAt + to * 0.25 + (uRight * aAt.x + uUp * aAt.y) * (1.2 + distance(uEye, iAt) * 0.05), 1.0); }`,
  frag: `${water} in vec2 vOn; in vec3 vLight, vAt; uniform vec3 uEye; uniform float uLamps; out vec4 o; void main() { float r = length(vOn); if (r > 1.0) discard; float g = (1.0 - r) * (1.0 - r) * 0.1 / (0.03 + r * r * 2.0); o = vec4(vLight * g * 0.55 * uLamps, 0.0); }`,
};
