const Shared = `
uniform mat4 uSee, uShade;
uniform vec3 uEye, uSun, uSunny, uSky, uSoil, uHaze, uGlow, uBlue;
uniform vec4 uGrid;
uniform float uThick, uClock;
uniform highp sampler2DShadow uDark;
uniform highp sampler3D uNoise;
uniform sampler2D uLies, uLitter;
vec4 n3(vec3 p) { return texture(uNoise, p / 32.0) * 2.0 - 1.0; }
float shade(vec3 at, vec3 n) {
  vec4 q = uShade * vec4(at + n * 0.05, 1.0);
  vec3 c = q.xyz * 0.5 + 0.5;
  if (c.x < 0.002 || c.y < 0.002 || c.x > 0.998 || c.y > 0.998 || c.z > 1.0) return 1.0;
  float sum = 0.0, by = 1.0 / float(textureSize(uDark, 0).x);
  for (int i = 0; i < 8; i++) {
    float a = float(i) * 2.4 + 0.4, r = sqrt(float(i) + 0.5) * 0.75;
    sum += texture(uDark, vec3(c.xy + vec2(cos(a), sin(a)) * r * by, c.z - 0.0006));
  }
  return sum / 8.0;
}
vec4 lies(vec2 at) { return texture(uLies, (at - uGrid.xy) / uGrid.zw); }
vec3 seen(vec3 c) {
  c = c * (2.51 * c + 0.03) / (c * (2.43 * c + 0.59) + 0.14);
  return pow(clamp(c, 0.0, 1.0), vec3(1.0 / 2.2));
}
vec3 aired(vec3 c, vec3 at) {
  vec3 way = at - uEye;
  float far = length(way);
  way /= max(far, 1e-3);
  float low = exp(-max(at.y - 2.0, 0.0) * 0.045), gone = 1.0 - exp(-far * uThick * mix(0.35, 1.0, low) * smoothstep(2.0, 40.0, far));
  vec3 air = uHaze + uGlow * pow(max(dot(way, uSun), 0.0), 6.0);
  return mix(c, air, gone);
}
vec3 lit(vec3 colour, vec3 at, vec3 n, float sky, float rough) {
  float sun = max(dot(n, uSun), 0.0) * shade(at, n), up = n.y * 0.5 + 0.5;
  vec3 dim = mix(uSoil, uSky, up) * (0.12 + 0.88 * sky) / (0.45 + 1.05 * sky);
  vec3 h = normalize(uSun + normalize(uEye - at));
  float shine = pow(max(dot(n, h), 0.0), 24.0) * (1.0 - rough) * sun;
  return colour * (uSunny * sun + dim + uSunny * 0.06 * sky * sky) + uSunny * shine * 0.25;
}
vec3 turnedBy(vec3 n, vec3 slope, float much) { return normalize(n - (slope - n * dot(slope, n)) * much); }
`;

const Stony = `
uniform vec3 uBedUp;
float opened(vec3 at) { return smoothstep(-9.0, -1.0, dot(at.xz - vec2(27.5, 36.2), vec2(0.86, 0.51)) + n3(at * 0.3).g * 2.0) * step(8.0, at.y); }
float strata(vec3 p, float v) {
  float bend = n3(p * 0.7).a * 0.25;
  float a = n3(vec3(p.x * 0.6, (v + bend) * 9.0, p.z * 0.6)).r, b = n3(vec3(p.x * 2.1 + 7.0, (v + bend) * 31.0, p.z * 2.1)).g, c = n3(p * 4.3 + 3.0).b, d = n3(p * 13.0).a, f = n3(p * 37.0).r, e = n3(p * vec3(1.9, 1.3, 1.9) + 11.0).r;
  float pits = smoothstep(0.2, 0.5, n3(p * vec3(8.0, 11.0, 8.0) + 21.0).g) * smoothstep(-0.1, 0.3, e), crack = smoothstep(0.09, 0.0, abs(n3(vec3(p.x * 0.9, v * 0.6, p.z * 0.9) + 50.0).b + 0.12 * c));
  float grit = abs(n3(p * 6.1 + 40.0).r), bite = 1.0 - abs(n3(p * vec3(2.7, 4.4, 2.7) + 70.0).g);
  return a * 0.5 + b * 0.4 + c * 0.5 + d * 0.42 + f * 0.3 + e * 0.4 + grit * 0.9 - 0.3 - bite * bite * bite * 0.9 - pits * 0.9 - crack * 1.1 + n3(p * 83.0).g * 0.16;
}
vec3 stoneOf(vec3 at, inout vec3 n, float tone, float damp, float crease, float sky, float mossy, float near) {
  float v = dot(at, uBedUp), e = 0.007 + near * 0.0025;
  float h = strata(at, v);
  vec3 slope = vec3(strata(at + vec3(e, 0.0, 0.0), v + uBedUp.x * e), strata(at + vec3(0.0, e, 0.0), v + uBedUp.y * e), strata(at + vec3(0.0, 0.0, e), v + uBedUp.z * e)) - h;
  vec3 broad = n;
  n = turnedBy(n, slope / e, 0.027 / (1.0 + near * 0.03));
  vec4 wide = n3(at * 0.55 + 4.0), mid = n3(at * 1.7 + 9.0), fine = n3(at * 11.0);
  vec3 c = mix(vec3(0.115, 0.115, 0.1), vec3(0.3, 0.292, 0.25), clamp(tone * 0.75 + 0.2 + wide.r * 0.3 + h * 0.14, 0.0, 1.0));
  c = mix(c, vec3(0.27, 0.2, 0.135), smoothstep(0.3, 0.8, wide.g + mid.r * 0.4) * 0.4);
  float run = n3(vec3(at.x * 2.2, at.y * 0.22, at.z * 2.2) + 15.0).r;
  c = mix(c, vec3(0.085, 0.08, 0.075), smoothstep(0.1, 0.65, run + 0.35 * wide.b) * 0.6 * step(-0.2, broad.y));
  c *= mix(0.2, 1.0, smoothstep(0.0, 0.62, crease)) * clamp(1.0 + 0.55 * h, 0.22, 1.6);
  float grey = smoothstep(0.16, 0.42, mid.g + fine.r * 0.3 + wide.a * 0.4) * smoothstep(0.3, 0.75, sky + crease * 0.4);
  c = mix(c, vec3(0.35, 0.385, 0.31) * (0.85 + 0.3 * fine.g), grey * 0.55);
  c = mix(c, c * vec3(0.7, 0.71, 0.73), opened(at));
  c = mix(c, vec3(0.5, 0.33, 0.07), opened(at) * smoothstep(0.55, 0.68, mid.a + fine.b * 0.45) * 0.6);
  float lies = broad.y * 0.95 + n.y * 0.3 + wide.b * 0.42 + mid.b * 0.38 + fine.b * 0.16 + (damp - 0.45) * 0.7 + (mossy - 0.5) * 1.1 - opened(at) * 1.75 + n3(at * 27.0).g * 0.12 + (1.0 - crease) * 0.25;
  float moss = smoothstep(0.4, 0.62, lies + n3(at * 9.0 + 3.0).r * 0.22 + h * 0.12) * smoothstep(0.08, 0.32, sky), thin = smoothstep(0.12, 0.5, lies) * smoothstep(0.08, 0.35, sky);
  vec3 green = mix(vec3(0.04, 0.058, 0.014), vec3(0.185, 0.215, 0.045), clamp(0.5 + mid.a * 0.45 + fine.a * 0.5 + n3(at * 33.0).b * 0.4, 0.0, 1.0));
  c = mix(c, vec3(0.17, 0.21, 0.085) * clamp(0.75 + 0.6 * fine.g + 0.4 * h, 0.3, 1.5), thin * 0.6);
  c = mix(c, green, moss);
  vec3 tuft = vec3(n3(at * 21.0).rg, n3(at * 21.0 + 5.0).b);
  n = normalize(mix(n, normalize(broad + tuft * 0.55), moss * 0.85));
  return c;
}`;

const Earthy = `
vec3 earthOf(vec3 at, inout vec3 n, float trod, float sky, out float damp) {
  vec4 a = n3(at * 1.4 + 2.0), b = n3(at * 6.0), d = n3(at * 19.0);
  vec3 soil = mix(vec3(0.075, 0.05, 0.042), vec3(0.17, 0.115, 0.092), clamp(0.5 + a.r * 0.5 + b.r * 0.35 + d.r * 0.25, 0.0, 1.0));
  vec3 worn = mix(vec3(0.115, 0.082, 0.07), vec3(0.215, 0.16, 0.13), clamp(0.5 + a.g * 0.6 + d.g * 0.3, 0.0, 1.0));
  vec3 one = texture(uLitter, at.xz * 0.42).rgb, two = texture(uLitter, at.zx * vec2(0.31, -0.31) + 0.37).rgb;
  float airy = opened(at), heap = smoothstep(-0.3, 0.45, -airy * 0.55 + a.b + b.g * 0.35 - trod * 1.15 + 0.12 - (1.0 - smoothstep(0.55, 0.85, n.y)) * 1.5);
  vec3 c = mix(mix(soil, worn, trod), mix(one, two, step(0.0, a.a)) * vec3(0.6, 0.55, 0.55), heap * 0.9);
  damp = 1.0 - trod;
  n = turnedBy(n, vec3(b.r + d.r, 0.0, b.b + d.b), 0.12 + 0.16 * heap);
  return c * mix(0.75, 1.0, sky);
}`;

const plainVert = (more, does) => `${Shared}${more}\nvoid main() {\n${does}\n}`;

const looks = {
  rock: {
    vert: plainVert(`layout(location=0) in vec4 aAt; layout(location=1) in vec4 aUp; layout(location=2) in vec4 aTold; layout(location=3) in vec2 aBed; out vec3 vAt, vUp; out vec4 vTold;`, `vAt = aAt.xyz * 65.534; vUp = aUp.xyz; vTold = aTold; gl_Position = uSee * vec4(vAt, 1.0);`),
    frag: `${Shared}${Stony}${Earthy}
in vec3 vAt, vUp; in vec4 vTold; out vec4 oSeen;
void main() {
  vec3 n = normalize(vUp);
  float near = length(uEye - vAt);
  float side = n3(vAt * 0.21).r;
  float mossy = 0.36 + 0.62 * smoothstep(-0.2, 0.9, vUp.x * -0.8 + side * 0.5) + 0.12 * vTold.r;
  vec3 broad = n, c = stoneOf(vAt, n, vTold.r, vTold.g, vTold.b, vTold.a, mossy, near);
  float ledge = smoothstep(0.62, 0.9, broad.y) * smoothstep(0.1, 0.5, n3(vAt * 0.8 + 30.0).g + 0.2 * (1.0 - vTold.b)) * (1.0 - opened(vAt));
  float damp;
  vec3 m = broad, litter = earthOf(vAt, m, 0.0, 1.0, damp);
  c = mix(c, litter, ledge);
  n = normalize(mix(n, m, ledge));
  float sky = vTold.a * mix(0.6, 1.0, vTold.b);
  oSeen = vec4(seen(aired(lit(c, vAt, n, sky, 0.9), vAt)), 1.0);
}`,
  },
  ground: {
    vert: plainVert(`layout(location=0) in vec3 aAt; layout(location=1) in vec3 aUp; out vec3 vAt, vUp;`, `vAt = aAt; vUp = aUp; gl_Position = uSee * vec4(vAt, 1.0);`),
    frag: `${Shared}${Stony}${Earthy}
uniform vec4 uHole;
in vec3 vAt, vUp; out vec4 oSeen;
void main() {
  if (uHole.z > 0.0 && vAt.x > uHole.x && vAt.z > uHole.y && vAt.x < uHole.x + uHole.z && vAt.z < uHole.y + uHole.w) discard;
  vec4 l = lies(vAt.xz);
  bool far = uHole.z > 0.0;
  if (far) l = vec4(0.55, 1.0, 1.0, 0.0);
  vec3 n = normalize(vUp);
  float edge = l.g * 5.0 + n3(vAt * 1.7).r * 0.22 + n3(vAt * 5.0).g * 0.09, trod = 1.0 - smoothstep(0.55, 1.05, edge), damp;
  vec3 broad = n, c = earthOf(vAt, n, trod, l.r, damp);
  float open = smoothstep(-9.0, 1.0, dot(vAt.xz - vec2(27.5, 36.2), vec2(0.86, 0.51)) + n3(vAt * 0.3).g * 4.0);
  float moss = smoothstep(0.1, 0.5, n3(vAt * 0.9 + 8.0).r + n3(vAt * 3.0).g * 0.4 - 0.12) * smoothstep(0.9, 1.6, edge) * (1.0 - open);
  vec4 f = n3(vAt * 13.0);
  c = mix(c, mix(vec3(0.045, 0.07, 0.018), vec3(0.15, 0.185, 0.045), 0.5 + 0.5 * f.r), moss * 0.85);
  vec3 turf = mix(vec3(0.09, 0.11, 0.035), vec3(0.23, 0.22, 0.085), clamp(0.5 + n3(vAt * 0.9).b * 0.5 + f.g * 0.4 + n3(vAt * 41.0).a * 0.35, 0.0, 1.0));
  c = mix(c, turf, open * (1.0 - trod * 0.7) * smoothstep(-0.5, 0.0, n3(vAt * 0.7 + 3.0).a));
  float steep = smoothstep(0.86, 0.66, broad.y);
  if (steep > 0.01) { vec3 m = broad; c = mix(c, stoneOf(vAt, m, 0.5, 0.4, 0.8, l.r, 0.45, length(uEye - vAt)), steep); }
  oSeen = vec4(seen(aired(lit(c, vAt, n, l.r * l.r * 0.6 + l.r * 0.4, 0.95), vAt)), 1.0);
}`,
  },
  steps: {
    vert: plainVert(`layout(location=0) in vec3 aAt; layout(location=1) in vec3 aUp; layout(location=2) in vec4 aTold; layout(location=3) in vec2 aGrain; out vec3 vAt, vUp; out vec4 vTold; out vec2 vGrain;`, `vAt = aAt; vUp = aUp; vTold = aTold; vGrain = aGrain; gl_Position = uSee * vec4(vAt, 1.0);`),
    frag: `${Shared}${Stony}${Earthy}
uniform float uStuff, uAge;
in vec3 vAt, vUp; in vec4 vTold; in vec2 vGrain; out vec4 oSeen;
float grained(vec2 g, float own) { return n3(vec3(g.x * 1.6, g.y * 26.0, own * 31.0)).r * 0.6 + n3(vec3(g.x * 4.0 + 5.0, g.y * 70.0, own * 17.0)).g * 0.4; }
void main() {
  vec3 n = normalize(vUp), broad = n;
  float l = lies(vAt.xz).r, near = length(uEye - vAt), damp, what = vTold.a;
  vec3 c;
  if (what < 0.12) {
    float trod = clamp(vTold.b * 1.25 - 0.1 + 0.2 * n3(vAt * 3.0).r, 0.0, 1.0);
    c = earthOf(vAt, n, trod, l, damp);
    float stone = smoothstep(0.5, 0.62, n3(vAt * 2.7 + 40.0).b);
    c = mix(c, vec3(0.3, 0.28, 0.25) * (0.9 + 0.3 * n3(vAt * 17.0).r), stone * 0.5);
  } else if (what > 0.37 && what < 0.62) {
    c = stoneOf(vAt + (uStuff > 2.5 && uStuff < 3.5 ? 0.0 : vTold.r * 13.0), n, vTold.r * 0.6, 0.4, 1.0, l, 0.12 + vTold.g * 0.95, near);
    c = mix(c, vec3(0.33, 0.3, 0.26) * (0.9 + 0.25 * n3(vAt * 9.0).r + 0.2 * n3(vAt * 31.0).g), vTold.b * 0.45);
  } else {
    bool root = what > 0.62;
    float g = grained(vGrain, vTold.r), e = 0.004, gx = grained(vGrain + vec2(0.0, e), vTold.r) - g;
    vec3 fresh = mix(vec3(0.22, 0.145, 0.09), vec3(0.34, 0.24, 0.15), vTold.r), old = mix(vec3(0.09, 0.07, 0.06), vec3(0.2, 0.165, 0.145), vTold.r);
    if (uStuff > 3.5) { fresh = vec3(0.4, 0.35, 0.28); old = mix(vec3(0.3, 0.285, 0.26), vec3(0.47, 0.45, 0.41), vTold.r); }
    if (root) { fresh = vec3(0.17, 0.12, 0.085); old = vec3(0.2, 0.15, 0.115); }
    if (vGrain.x < -0.5) {
      float ring = sin(vGrain.y * 420.0 + n3(vAt * 8.0).r * 3.0);
      c = mix(fresh, old, 0.4 + 0.4 * uAge) * (0.82 + 0.16 * ring);
      c *= 1.0 - 0.6 * smoothstep(0.5, 0.7, n3(vec3(atan(vAt.y, vAt.x) * 5.0, 1.0, vTold.r * 9.0)).r);
    } else {
      c = mix(fresh, old, clamp(0.3 + uAge * 0.8 + 0.2 * n3(vAt * 1.9).r, 0.0, 1.0));
      if (uStuff < 0.5 && !root) {
        float bark = smoothstep(0.75, 0.2, uAge + n3(vAt * 2.6).g * 0.5 + vTold.b * 0.6);
        c = mix(c, vec3(0.105, 0.082, 0.066) * (1.0 + 0.7 * n3(vec3(vGrain.x * 9.0, vGrain.y * 34.0, 3.0)).r), bark);
      }
      float split = smoothstep(0.42, 0.6, n3(vec3(vGrain.x * 0.55, vGrain.y * 15.0, vTold.r * 40.0)).b);
      c *= (0.86 + 0.34 * g) * (1.0 - 0.7 * split);
      n = turnedBy(n, vec3(0.0, gx, gx * 0.4) / e, 0.006);
    }
    float mud = smoothstep(0.0, 0.7, vTold.b + 0.4 * n3(vAt * 4.0).r - 0.2);
    c = mix(c, vec3(0.17, 0.125, 0.1) * (0.9 + 0.3 * g), mud * 0.5 * float(!root));
    float moss = smoothstep(0.32, 0.62, vTold.g + 0.35 * n3(vAt * 6.0).g + 0.2 * n3(vAt * 19.0).r);
    c = mix(c, mix(vec3(0.05, 0.075, 0.018), vec3(0.18, 0.215, 0.045), 0.5 + 0.5 * n3(vAt * 15.0).b), moss);
  }
  float low = 1.0;
  oSeen = vec4(seen(aired(lit(c, vAt, n, l * low, 0.85), vAt)), 1.0);
}`,
  },
  wood: {
    vert: plainVert(`layout(location=0) in vec3 aAt; layout(location=1) in vec3 aUp; layout(location=2) in vec2 aOn; layout(location=4) in vec4 aPlace; layout(location=5) in vec2 aTurn; out vec3 vAt, vUp; out vec2 vOn; flat out float vOwn;`,
      `vec2 t = vec2(cos(aTurn.x), sin(aTurn.x)); vec3 p = aAt * aPlace.w; p = vec3(p.x * t.x - p.z * t.y, p.y, p.x * t.y + p.z * t.x); vAt = p + aPlace.xyz; vUp = vec3(aUp.x * t.x - aUp.z * t.y, aUp.y, aUp.x * t.y + aUp.z * t.x); vOn = aOn; vOwn = aTurn.y; gl_Position = uSee * vec4(vAt, 1.0);`),
    frag: `${Shared}
in vec3 vAt, vUp; in vec2 vOn; flat in float vOwn; out vec4 oSeen;
float bark(vec2 g) { vec3 p = vec3(g.x * 7.0, g.y * 0.9, vOwn * 20.0); return abs(n3(p * 1.6).r) * 0.7 + abs(n3(p * vec3(3.7, 4.0, 1.0)).g) * 0.4; }
void main() {
  vec3 n = normalize(vUp);
  float h = bark(vOn), e = 0.02;
  vec3 side = normalize(cross(vec3(0.0, 1.0, 0.0), n) + 1e-4);
  n = normalize(n - side * (bark(vOn + vec2(e, 0.0)) - h) * 1.5);
  vec3 c = mix(vec3(0.1, 0.082, 0.068), vec3(0.27, 0.235, 0.2), h) * (0.8 + 0.5 * vOwn);
  float moss = smoothstep(0.15, 0.6, n3(vAt * 0.9).g + 0.5 - vOn.y * 0.22 + 0.3 * n.x);
  c = mix(c, vec3(0.13, 0.17, 0.05) * (0.7 + 0.7 * h), moss * 0.7);
  oSeen = vec4(seen(aired(lit(c, vAt, n, 0.62, 0.95), vAt)), 1.0);
}`,
  },
  leaves: {
    vert: plainVert(`layout(location=0) in vec3 aAt; layout(location=1) in vec3 aUp; layout(location=2) in vec2 aOn; layout(location=4) in vec4 aPlace; layout(location=5) in vec2 aTurn; layout(location=6) in vec3 aLean; out vec3 vAt, vUp; out vec2 vOn; flat out float vOwn;`,
      `vec2 t = vec2(cos(aTurn.x), sin(aTurn.x)); vec3 p = aAt * aPlace.w; p = vec3(p.x * t.x - p.z * t.y, p.y, p.x * t.y + p.z * t.x);
  vec3 u = normalize(aLean), r = normalize(cross(u, vec3(0.02, 0.03, 1.0))), f = cross(r, u); p = r * p.x + u * p.y + f * p.z;
  vAt = p + aPlace.xyz; vUp = vec3(aUp.x * t.x - aUp.z * t.y, aUp.y, aUp.x * t.y + aUp.z * t.x);
  vAt.xz += sin(uClock * vec2(0.9, 1.3) + vAt.x * 0.7 + vAt.y) * 0.012 * length(aAt.xz);
  vOn = aOn; vOwn = aTurn.y; gl_Position = uSee * vec4(vAt, 1.0);`),
    frag: `${Shared}
uniform sampler2D uLeaf; uniform float uLow;
in vec3 vAt, vUp; in vec2 vOn; flat in float vOwn; out vec4 oSeen;
void main() {
  vec4 t = texture(uLeaf, vOn);
  if (t.a < 0.42) discard;
  vec3 n = normalize(vUp), c = pow(t.rgb / max(t.a, 0.42), vec3(2.2)) * mix(vec3(0.8, 0.9, 0.75), vec3(1.2, 1.08, 0.85), vOwn);
  float dark = shade(vAt, n * 0.5), through = 0.35 + 0.65 * abs(dot(n, uSun)), sky = uLow > 0.5 ? lies(vAt.xz).r * 0.9 + 0.1 : 0.75;
  vec3 light = uSunny * dark * through * 0.85 + mix(uSoil, uSky, n.y * 0.4 + 0.6) * sky;
  float back = pow(max(dot(normalize(vAt - uEye), uSun), 0.0), 3.0) * dark;
  c = c * light + c * vec3(1.1, 1.25, 0.35) * uSunny * back * 0.7;
  oSeen = vec4(seen(aired(c, vAt)), 1.0);
}`,
  },
  sea: {
    vert: plainVert(`layout(location=0) in vec3 aAt; out vec3 vAt;`, `vAt = aAt; gl_Position = uSee * vec4(vAt, 1.0);`),
    frag: `${Shared}
in vec3 vAt; out vec4 oSeen;
void main() {
  vec3 way = vAt - uEye; float far = length(way); way /= far;
  float calm = 1.0 / (1.0 + far * 0.012);
  vec3 p = vec3(vAt.xz * 0.35, uClock * 0.25), q = vec3(vAt.zx * 0.09, uClock * 0.12);
  vec2 w = (n3(p).rg * 0.6 + n3(p * 2.7).ba * 0.4) * 0.2 * calm + n3(q).rg * 0.05 * (0.4 + calm);
  vec3 n = normalize(vec3(w.x, 1.0, w.y));
  float f = 0.02 + 0.98 * pow(1.0 - max(dot(n, -way), 0.0), 5.0);
  vec3 up = reflect(way, n), sky = mix(uHaze * 1.05, uBlue * 0.9, clamp(up.y * 1.6, 0.0, 1.0));
  float land = smoothstep(60.0, 10.0, length(vAt.xz - vec2(20.0, 25.0)) - 50.0);
  vec3 c = mix(mix(vec3(0.012, 0.075, 0.105), vec3(0.03, 0.2, 0.2), land) * (0.3 + 0.7 * length(uBlue)), sky, f);
  c += uSunny * pow(max(dot(up, uSun), 0.0), 260.0) * 3.0 + uSunny * pow(max(dot(up, uSun), 0.0), 40.0) * 0.12;
  float haze = 1.0 - exp(-far * 0.00055);
  c = mix(c, uHaze + uGlow * pow(max(dot(way, uSun), 0.0), 6.0), haze);
  oSeen = vec4(seen(c), 1.0);
}`,
  },
  sky: {
    vert: plainVert(`layout(location=0) in vec3 aAt; out vec3 vAt;`, `vAt = aAt; vec4 p = uSee * vec4(uEye + aAt * 900.0, 1.0); gl_Position = vec4(p.xy, p.w * 0.99999, p.w);`),
    frag: `${Shared}
in vec3 vAt; out vec4 oSeen;
void main() {
  vec3 way = normalize(vAt);
  float up = max(way.y, 0.0), to = max(dot(way, uSun), 0.0);
  vec3 c = mix(uHaze * 1.05, uBlue * 1.05, pow(up, 0.45));
  if (way.y > 0.01) {
    vec2 q = way.xz / (way.y + 0.12);
    float d = texture(uNoise, vec3(q * 0.045, 0.2)).r * 0.6 + texture(uNoise, vec3(q * 0.12, 0.5)).g * 0.28 + texture(uNoise, vec3(q * 0.35, 0.7)).b * 0.12;
    c = mix(c, uSunny * 0.42 + uBlue * 0.7, smoothstep(0.52, 0.72, d) * smoothstep(0.01, 0.2, way.y) * 0.75);
  }
  c += uGlow * pow(to, 6.0) + uSunny * pow(to, 900.0) * 4.0;
  oSeen = vec4(seen(c), 1.0);
}`,
  },
};

const darkFrag = (cut) => `uniform sampler2D uLeaf; in vec2 vOn; void main() { ${cut ? 'if (texture(uLeaf, vOn).a < 0.42) discard;' : ''} }`;
