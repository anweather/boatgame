const Light_ = `
uniform vec3 sunWay, sunLight, skyLow, skyHigh, skyUnder, hazeLight, lampAt, lampLight, fireAt, fireLight;
uniform float hazeFar;
uniform vec3 eye;
uniform float clock;
uniform highp sampler2DShadow shade;
uniform mat4 toShade;
uniform vec3 shadeAt;
vec3 skyLight(vec3 n) {
  float up = clamp(n.y, -1.0, 1.0);
  return up > 0.0 ? mix(skyLow, skyHigh, sqrt(up)) : mix(skyLow, skyUnder, min(-up * 1.6, 1.0));
}
vec3 lampedBy(vec3 at, vec3 light, vec3 p, vec3 n, float wrap) {
  vec3 to = at - p;
  float d2 = dot(to, to), edge = max(1.0 - d2 / 260.0, 0.0);
  if (edge <= 0.0) return vec3(0.0);
  float facing = clamp((dot(n, to) / sqrt(max(d2, 1e-4)) + wrap) / (1.0 + wrap), 0.0, 1.0);
  return light * (edge * edge * edge / (d2 + 1.2) * facing * (1.0 + 0.03 * sin(clock * 10.7) + 0.02 * sin(clock * 23.1)));
}
vec3 lamped(vec3 p, vec3 n, float wrap) { return lampedBy(lampAt, lampLight, p, n, wrap) + (fireLight.r > 0.0 ? lampedBy(fireAt, fireLight, p, n, wrap) : vec3(0.0)); }
float sunned(vec3 p) {
  vec4 q = toShade * vec4(p, 1.0);
  vec3 s = q.xyz * 0.5 + 0.5;
  float far = length(p.xz - shadeAt.xz);
  if (far > 58.0 || s.z > 1.0) return 1.0;
  float lit = 0.0;
  lit += texture(shade, vec3(s.xy + vec2(0.00018, 0.00042), s.z - 0.0012));
  lit += texture(shade, vec3(s.xy + vec2(-0.00042, 0.00018), s.z - 0.0012));
  lit += texture(shade, vec3(s.xy + vec2(-0.00018, -0.00042), s.z - 0.0012));
  lit += texture(shade, vec3(s.xy + vec2(0.00042, -0.00018), s.z - 0.0012));
  return mix(lit * 0.25, 1.0, smoothstep(48.0, 58.0, far));
}
vec3 hazed(vec3 c, vec3 p) { return mix(c, hazeLight, 1.0 - exp(-distance(p, eye) / hazeFar)); }
vec3 toned(vec3 c) { return c; }
float hash(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.y); }
float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + 1.0), f.x), f.y);
}
`;

const Handed = `
#define saturate(x) clamp(x, 0.0, 1.0)
#define float2x2 mat2
#define mul(v, m) ((m) * (v))
#define _WorldSpaceCameraPos eye
#define ddx dFdx
#define ddy dFdy
#define SampleSH(n) skyLight(normalize(n))
#define TransformWorldToShadowCoord(p) vec4(p, 1.0)
#define AiredByAt(c, w) hazed(c, w)
#define Aired(c, p) hazed(c, p)
#define CloudShadow(p) 1.0
#define PeakClouded(c, p) (c)
#define _RiverClock clock
#define _GlintLess 0.0
#define _SunDirection vec4(sunWay, 0.0)
#define _ScaledScreenParams vec4(screen, 0.0, 0.0)
#define SAMPLE_TEXTURE2D(t, s, uv) texture(t, uv)
#define SAMPLE_TEXTURE2D_BIAS(t, s, uv, b) texture(t, uv, b)
#define SAMPLE_TEXTURE2D_LOD(t, s, uv, l) textureLod(t, uv, l)
#define SAMPLE_TEXTURE2D_X_LOD(t, s, uv, l) textureLod(t, uv, l)
#define FireLightOn(p, n, wrap, t) lamped(p, n, wrap)
uniform sampler2D _TornPicture, _CameraOpaqueTexture;
uniform vec2 screen;
struct Light { vec3 direction, color; float shadowAttenuation; };
Light GetMainLight(vec4 p) { return Light(sunWay, sunLight, sunned(p.xyz)); }
Light GetMainLight() { return Light(sunWay, sunLight, 1.0); }
`;

const functionOf = (text, name) => {
  const at = text.search(new RegExp(`(float|vec[234]) ${name}\\(`));
  if (at < 0) return '';
  let k = text.indexOf('{', at), deep = 0;
  do {
    deep += text[k] === '{' ? 1 : text[k] === '}' ? -1 : 0;
    k++;
  } while (deep);
  return text.slice(at, k);
};

const looks = {
  sky: {
    vert: `uniform mat4 back; out vec3 way; void main() { vec2 p = vec2(gl_VertexID == 1 ? 3.0 : -1.0, gl_VertexID == 2 ? 3.0 : -1.0); vec4 w = back * vec4(p, 0.0, 1.0); way = w.xyz; gl_Position = vec4(p, 0.99999, 1.0); }`,
    frag: `${Light_} in vec3 way; out vec4 colour;
uniform vec3 zenith; uniform float night;
void main() {
  vec3 v = normalize(way);
  float up = max(v.y, 0.0);
  vec3 c = mix(hazeLight, zenith, pow(up, 0.5));
  vec2 q = v.xz / (up + 0.12) * 1.3 + clock * 0.002;
  float cloud = noise(q * 1.1) * 0.5 + noise(q * 2.7) * 0.28 + noise(q * 6.3) * 0.14 + noise(q * 14.0) * 0.08;
  float near = max(dot(v, sunWay), 0.0);
  c += sunLight * (0.06 * pow(near, 6.0) + 0.1 * pow(near, 40.0));
  c = mix(c, skyLow * 1.1 + sunLight * (0.2 + 0.25 * pow(near, 4.0)), smoothstep(0.52, 0.8, cloud) * smoothstep(0.03, 0.2, up) * 0.8);
  if (night > 0.0) { vec2 g = v.xz / (up + 0.4) * 60.0, i = floor(g); float own = hash(i); c += night * smoothstep(0.975, 1.0, own) * smoothstep(0.35, 0.0, length(fract(g) - 0.5)) * vec3(0.35, 0.38, 0.42) * smoothstep(0.02, 0.2, up); }
  c += sunLight * smoothstep(0.99994, 0.99997, dot(v, sunWay)) * 30.0;
  colour = vec4(c, 1.0);
}`,
  },
  ground: {
    vert: `layout(location=0) in vec3 at; layout(location=1) in vec4 facing; layout(location=2) in vec4 look; layout(location=3) in vec4 kinds;
uniform mat4 seen; out vec3 p; out vec3 n; out vec4 colour_; out vec4 kind;
void main() { p = at; n = facing.xyz; colour_ = look; kind = kinds; gl_Position = seen * vec4(at, 1.0); }`,
    frag: `${Light_} in vec3 p; in vec3 n; in vec4 colour_; in vec4 kind; out vec4 colour;
vec4 stones(vec2 q, float size, float salt, float share, float pixel) {
  vec2 g = q / size, base = floor(g);
  vec4 best = vec4(0.0, 0.0, 0.0, 0.5);
  for (int k = 0; k < 9; k++) {
    vec2 c = base + vec2(float(k % 3) - 1.0, float(k / 3) - 1.0);
    float own = hash(c + salt);
    vec2 d = g - c - 0.5 - 0.6 * (vec2(hash(c + salt + 3.1), hash(c.yx + salt + 7.7)) - 0.5);
    float turn = own * 40.0, wide = 0.3 + 0.24 * hash(c + salt + 11.0);
    d = vec2(d.x * cos(turn) - d.y * sin(turn), (d.x * sin(turn) + d.y * cos(turn)) * 1.45);
    float r = length(d) / wide, on = own < share ? smoothstep(1.0, 0.85 - pixel / size, r) : 0.0;
    if (on > best.x) best = vec4(on, vec2(d.x * cos(turn) + d.y * sin(turn), -d.x * sin(turn) + d.y * cos(turn)) / wide * r, hash(c + salt + 19.0));
  }
  return best;
}
void main() {
  vec3 N = normalize(n);
  float far = distance(p, eye), pixel = length(fwidth(p.xz)), close = clamp(1.4 - pixel * 14.0, 0.0, 1.0);
  vec3 turf = colour_.rgb * colour_.rgb;
  float broad = noise(p.xz * 0.045) * 0.6 + noise(p.xz * 0.21) * 0.4, grain = noise(p.xz * 1.7) * 0.5 + noise(p.xz * 6.1) * 0.5;
  float sandy = smoothstep(0.35, 0.65, kind.z + 0.18 * (noise(p.xz * 0.9) - 0.5));
  vec3 grass = turf * mix(vec3(0.5, 0.5, 0.36), vec3(0.86, 0.74, 0.62), broad) * (0.55 + 0.6 * grain) * mix(1.0, 0.7 + 0.6 * noise(p.xz * 23.0), close);
  float steep = 1.0 - N.y, rocky = clamp(colour_.a + 0.0, 0.0, 1.0);
  vec3 earth = vec3(0.115, 0.078, 0.047) * (0.6 + 0.8 * noise(p.xz * 3.0 + p.y * 5.0)) * (0.85 + 0.3 * noise(vec2(p.y * 7.0, p.x + p.z))) * mix(1.0, (0.62 + 0.76 * noise((p.xz + p.y) * 17.0)) * (0.8 + 0.4 * noise(vec2(p.x + p.z, p.y) * 41.0)), close);
  float chip = smoothstep(0.8, 0.86, noise(vec2((p.x - p.z) * 9.0, p.y * 13.0))) * close;
  earth = mix(earth, vec3(0.3, 0.27, 0.22), chip);
  float bare = smoothstep(0.24, 0.4, steep + 0.12 * (noise(p.xz * 2.3) - 0.5)) * kind.w;
  vec3 c = mix(grass, earth, bare * (1.0 - rocky));
  float side = noise(vec2((p.x + p.z) * 0.35, p.y * 0.12)) * 0.6 + noise(vec2((p.x - p.z) * 1.3, p.y * 0.5)) * 0.4;
  vec3 rock = vec3(0.19, 0.18, 0.155) * (0.5 + 0.95 * side);
  rock *= 0.62 + 0.55 * noise(vec2((p.x + p.z) * 0.13, p.y * 1.7 + 1.5 * noise(p.xz * 0.11))) + 0.25 * noise(vec2((p.x - p.z) * 0.5, p.y * 5.3));
  float slants = p.y + 0.06 * (p.x + p.z) + 0.9 * noise((p.xz + p.y) * 0.09), layer = floor(slants / 1.7 + 0.6 * noise(vec2((p.x - p.z) * 0.06, slants * 0.2))), within = fract(slants / 1.7 + 0.6 * noise(vec2((p.x - p.z) * 0.06, slants * 0.2)));
  float block = (p.x - p.z) * (0.16 + 0.12 * hash(vec2(layer, 3.0))) + 0.35 * slants * (hash(vec2(layer, 9.0)) - 0.4) + 7.0 * hash(vec2(layer, 5.0));
  rock *= (0.72 + 0.4 * hash(vec2(layer, 1.0)) + 0.14 * hash(vec2(layer, floor(block)))) * (1.0 - 0.5 * smoothstep(0.3, 0.0, within + 0.25 * (side - 0.5))) * (1.0 - 0.2 * smoothstep(0.05, 0.0, abs(fract(block + 0.4 * side) - 0.5)));
  float cliff = max(rocky * smoothstep(0.12, 0.42, steep + 0.25 * (side - 0.5)), smoothstep(0.42, 0.56, steep) * (1.0 - kind.w));
  if (close > 0.0 && cliff > 0.0) {
    vec2 face = vec2((p.x + p.z) * 0.7, p.y);
    float bed = noise(vec2(face.x * 0.5, face.y * 2.3 + 0.9 * noise(face * 0.7))), chips = noise(vec2(face.x * 2.1, face.y * 6.0)) * 0.5 + noise(vec2(p.x - p.z, p.y) * 17.0) * 0.5, crack = smoothstep(0.0, 0.05, abs(noise(vec2(face.x * 1.3, face.y * 2.9) + 7.0) - 0.5));
    rock = mix(rock, rock * (0.62 + 0.7 * bed) * (0.55 + 0.9 * chips) * mix(0.55, 1.0, crack), close);
    rock = mix(rock, vec3(0.06, 0.1, 0.02) * (0.6 + 0.8 * chips), close * 0.75 * smoothstep(0.45, 0.7, noise(p.xz * 0.8 + p.y) + 0.35 * N.y - 0.2) * kind.w);
  }
  c = mix(c, rock, cliff);
  vec3 sand = vec3(0.56, 0.46, 0.29) * (0.88 + 0.12 * grain + 0.12 * broad);
  float reach = p.y + 0.22 * (noise(p.xz * 0.13) - 0.5) + 0.07 * (noise(p.xz * 0.9) - 0.5), wrack = smoothstep(0.05, 0.0, abs(reach - 0.62)) + 0.4 * smoothstep(0.03, 0.0, abs(reach - 0.42));
  sand *= mix(1.0, 0.52, smoothstep(0.34, 0.12, reach));
  sand *= 1.0 + 0.1 * close * (noise(vec2(dot(p.xz, vec2(0.8, 0.6)) * 9.0 + 3.0 * noise(p.xz * 0.6), dot(p.xz, vec2(-0.6, 0.8)) * 0.8)) - 0.5) * 2.0;
  sand = mix(sand, vec3(0.1, 0.075, 0.04), clamp(wrack, 0.0, 1.0) * smoothstep(0.42, 0.66, noise(p.xz * 5.0) * 0.6 + noise(p.xz * 17.0) * 0.4 + 0.25 * (1.0 - close)) * 0.8);
  c = mix(c, sand, sandy * (1.0 - cliff));
  float ragged = (noise(p.xz * 1.3) - 0.5) * 0.45 + (noise(p.xz * 4.7) - 0.5) * 0.25;
  float gravel = smoothstep(0.28, 0.5, kind.x * 2.0 + ragged * step(0.02, kind.x)) * (1.0 - sandy), mud = smoothstep(0.35, 0.6, kind.y + ragged * step(0.02, kind.y)) * (1.0 - gravel * 0.7);
  if (gravel > 0.01) {
    vec3 bed = vec3(0.17, 0.138, 0.1) * (0.7 + 0.5 * grain);
    vec2 lean = vec2(0.0);
    for (int k = 0; k < 3; k++) {
      float size = k == 0 ? 0.075 : k == 1 ? 0.16 : 0.31;
      vec4 s = stones(p.xz + float(k) * 0.37, size, float(k) * 17.0, k == 2 ? 0.22 + 0.5 * clamp(kind.x * 2.0 - 1.0, 0.0, 1.0) : 0.8 - 0.15 * float(k), pixel);
      float on = s.x * clamp(1.3 - pixel / size * 3.0, 0.0, 1.0);
      bed = mix(bed, mix(vec3(0.15, 0.142, 0.13), vec3(0.4, 0.34, 0.26), s.w), on);
      lean = mix(lean, s.yz * 0.8, on);
    }
    c = mix(c, bed, gravel);
    N = normalize(N + vec3(lean.x, 0.0, lean.y) * gravel * close);
  }
  c = mix(c, vec3(0.105, 0.085, 0.055) * (0.8 + 0.4 * grain), mud);
  float lit = max(dot(N, sunWay), 0.0) * sunned(p + n * 0.05);
  c *= sunLight * lit + skyLight(N) * 0.92 + lamped(p, N, 0.25);
  colour = vec4(toned(hazed(c, p)), 1.0);
}`,
  },
  things: {
    vert: `layout(location=0) in vec3 at; layout(location=1) in vec4 facing; layout(location=2) in vec4 tint; layout(location=3) in vec4 more;
uniform mat4 seen; out vec3 p; out vec3 n; out vec4 tint_; out vec4 more_;
void main() { p = at; n = facing.xyz; tint_ = tint; more_ = more; gl_Position = seen * vec4(at, 1.0); }`,
    frag: `${Light_}${Handed}\n${paint.things}
in vec3 p; in vec3 n; in vec4 tint_; in vec4 more_; out vec4 colour;
void main() { Varyings i; i.positionCS = gl_FragCoord; i.normal = n; i.tint = tint_; i.more = more_; i.world = p; i.place = p; vec4 c = Frag(i); colour = vec4(toned(c.rgb), 1.0); }`,
  },
  plants: {
    vert: `layout(location=0) in vec3 at; layout(location=1) in vec4 facing; layout(location=2) in vec4 tint; layout(location=3) in vec2 leaf; layout(location=4) in vec3 a; layout(location=5) in vec3 b; layout(location=6) in vec3 c; layout(location=7) in vec3 d;
uniform mat4 seen; uniform float clock; out vec3 p; out vec3 n; out vec3 tint_; out vec2 leaf_; out float open; uniform float cut;
void main() { mat3 m = mat3(a, b, c); p = m * at + d; float s = tint.a * 0.05; p.xz += s * vec2(sin(clock * 1.3 + d.x + at.y), cos(clock * 1.1 + d.z)); n = m * facing.xyz; tint_ = tint.rgb * tint.rgb; vec2 whole = cut > 0.5 ? floor(leaf) : vec2(0.0); leaf_ = leaf - whole; open = cut > 0.5 ? clamp(whole.x / 15.0, 0.0, 1.0) : 1.0; float own = fract(sin(dot(d.xz, vec2(12.9898, 78.233))) * 43758.5453); tint_ *= mix(0.86, 1.14, own); gl_Position = seen * vec4(p, 1.0); }`,
    frag: `${Light_} uniform sampler2D leaves; uniform float cut; in vec3 p; in vec3 n; in vec3 tint_; in vec2 leaf_; in float open; out vec4 colour;
void main() {
  vec3 c = tint_;
  if (cut > 0.5) { vec4 s = texture(leaves, leaf_); if (s.a < 0.42) discard; c *= pow(s.rgb, vec3(2.2)); }
  vec3 N = normalize(n), v = normalize(eye - p);
  if (!gl_FrontFacing) N = mix(N, -N, 0.5);
  float lit = sunned(p), front = max(dot(N, sunWay), 0.0), through = pow(max(dot(-v, sunWay), 0.0), 3.0) * 0.5 + 0.22;
  c *= sunLight * lit * (front * 0.85 + through * 0.6) + skyLight(normalize(N + vec3(0.0, 0.6, 0.0))) * (0.45 + 0.55 * open) + lamped(p, N, 0.8);
  colour = vec4(toned(hazed(c, p)), 1.0);
}`,
  },
  blades: {
    vert: `layout(location=0) in vec4 blade; layout(location=1) in vec4 root;
uniform mat4 seen; uniform float clock; uniform vec3 eye; out vec3 p; out float up; out float own;
void main() {
  own = fract(root.w); float turn = root.w * 6.2831853 + blade.w * 2.4, tall = (0.13 + 0.17 * fract(root.w * 7.3)) * smoothstep(17.0, 11.0, distance(root.xz, eye.xz));
  vec2 way = vec2(cos(turn), sin(turn)), bend = way.yx * vec2(1.0, -1.0);
  float sway = 0.03 * sin(clock * 1.7 + root.x * 0.6 + root.z * 0.4);
  p = root.xyz + vec3(blade.z * 0.11 * way.x, 0.0, blade.z * 0.11 * way.y) + vec3(way.x, 0.0, way.y) * blade.x * 0.012;
  p.xz += bend * blade.y * blade.y * tall * (0.35 + 0.4 * fract(own * 13.0)) + blade.y * blade.y * sway; p.y += blade.y * tall - 0.02; up = blade.y; gl_Position = seen * vec4(p, 1.0);
}`,
    frag: `${Light_} in vec3 p; in float up; in float own; out vec4 colour;
void main() {
  vec3 c = mix(vec3(0.035, 0.06, 0.012), mix(vec3(0.1, 0.145, 0.035), vec3(0.2, 0.19, 0.065), own * own), up) * (0.75 + 0.5 * noise(p.xz * 0.21));
  c *= sunLight * sunned(p) * 0.72 + skyLight(vec3(0.0, 1.0, 0.0)) * (0.5 + 0.5 * up) + lamped(p, vec3(0.0, 1.0, 0.0), 0.8);
  colour = vec4(toned(hazed(c, p)), 1.0);
}`,
  },
  pool: {
    vert: `layout(location=0) in vec3 at; layout(location=1) in vec4 run; layout(location=2) in vec4 more; layout(location=3) in vec4 way; layout(location=4) in vec4 pool;
uniform mat4 seen; uniform float clock; out vec3 p; out vec4 run_; out vec4 more_; out vec4 way_; out vec4 pool_;
float hash(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.y); }
float noise(vec2 p) { vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f); return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + 1.0), f.x), f.y); }
void main() { p = at; p.y += clamp(more.x * 4.0, 0.0, 1.0) * more.w * more.w * (0.17 * noise(p.xz * 0.9 + clock * vec2(1.1, -0.7)) + 0.12 * noise(p.xz * 1.89 - clock * 1.7) - 0.08); run_ = run; more_ = more; way_ = way; pool_ = pool; gl_Position = seen * vec4(p, 1.0); }`,
    frag: `${Light_}${Handed}\n${paint.pool}
in vec3 p; in vec4 run_; in vec4 more_; in vec4 way_; in vec4 pool_; out vec4 colour;
void main() { Varyings i; i.positionCS = gl_FragCoord; i.run = run_; i.more = more_; i.world = p; i.place = vec4(p.xz, way_.xy); i.froth = way_.zw; i.pool = pool_; vec4 c = Frag(i); colour = c; }`,
  },
  falls: {
    vert: `layout(location=0) in vec3 at; layout(location=1) in vec4 run; layout(location=2) in vec4 more; layout(location=3) in vec4 way;
uniform mat4 seen, turnedView; uniform vec3 eye; uniform float clock; uniform vec4 _SeaWind;
out vec3 p; out vec4 run_; out vec4 more_; out vec4 way_; out float near_;
#define UNITY_MATRIX_V turnedView
#define _RiverClock clock
#define _WorldSpaceCameraPos eye
#define saturate(x) clamp(x, 0.0, 1.0)
${(paint.falls.match(/^const float (?:Torn|GreatPlume)[^;]*;/gm) ?? []).join('\n')}
${['TornNear', 'TornCell', 'TornStrand', 'TornBulges', 'TornPuff', 'GreatPlumeHigh', 'GreatPlumeFar', 'GreatPlumeSeen', 'GreatPlume'].map((n) => functionOf(paint.falls, n)).join('\n')}
void main() {
  p = at; run_ = run; more_ = more; way_ = way;
  float age = 0.0;
  if (run.w < 1.5) p += vec3(way.x, 0.0, way.y) * TornBulges(run, more, way);
  else if (run.w < 3.5 && way.w > GreatPlumeFrom) { p = GreatPlume(p, run, way, age); more_.w = age; }
  else if (run.w < 3.5) { p = TornPuff(p, run, way, age); more_.w = age; }
  near_ = TornNear(p);
  gl_Position = seen * vec4(p, 1.0);
}`,
    frag: `${Light_}${Handed}${paint.falls.replace(functionOf(paint.falls, 'TornPuff'), '').replace(functionOf(paint.falls, 'TornBulges'), '').replace(functionOf(paint.falls, 'GreatPlume'), '')}
in vec3 p; in vec4 run_; in vec4 more_; in vec4 way_; in float near_; out vec4 colour;
void main() {
  Varyings i; i.positionCS = gl_FragCoord; i.run = run_; i.more = more_; i.world = p; i.place = vec4(p.xz, way_.xy); i.froth = way_.zw; i.shone = GreatShone(p);
  i.cloud = vec3(0.0); i.clear = vec3(1.0); i.sky = vec4(skyLight(vec3(0.0, 1.0, 0.0)), near_);
  vec4 c = Frag(i);
  colour = c;
}`,
  },
  tone: {
    vert: `void main() { vec2 p = vec2(gl_VertexID == 1 ? 3.0 : -1.0, gl_VertexID == 2 ? 3.0 : -1.0); gl_Position = vec4(p, 0.0, 1.0); }`,
    frag: `uniform sampler2D lit; uniform float bright; out vec4 colour; void main() { vec3 c = max(texelFetch(lit, ivec2(gl_FragCoord.xy), 0).rgb, vec3(0.0)) * bright; c = clamp(c * (2.51 * c + 0.03) / (c * (2.43 * c + 0.59) + 0.14), 0.0, 1.0); colour = vec4(pow(c, vec3(1.0 / 2.2)), 1.0); }`,
  },
  sea: {
    vert: `uniform mat4 seen; uniform vec3 eye; out vec3 p; void main() { vec2 q = vec2(float(gl_VertexID % 2) * 2.0 - 1.0, float(gl_VertexID / 2) * 2.0 - 1.0) * 5000.0; p = vec3(q.x + eye.x, 0.0, q.y + eye.z); gl_Position = seen * vec4(p, 1.0); }`,
    frag: `${Light_} uniform highp sampler2D depths; in vec3 p; out vec4 colour;
void main() {
  float far = distance(p, eye), fine = clamp(1.2 - far / 160.0, 0.0, 1.0);
  vec2 q = p.xz; float t = clock;
  vec2 lean = vec2(noise(q * 0.7 + t * 0.5) - noise(q * 0.7 + vec2(0.4, 0.0) + t * 0.5), noise(q * 0.8 - t * 0.4) - noise(q * 0.8 + vec2(0.0, 0.4) - t * 0.4)) * 0.5 * fine;
  vec3 N = normalize(vec3(lean.x, 1.0, lean.y)), v = normalize(p - eye), r = reflect(v, N); r.y = abs(r.y);
  float f = 0.02 + 0.98 * pow(1.0 - max(dot(-v, N), 0.0), 5.0);
  vec3 c = mix(vec3(0.05, 0.36, 0.38) * skyLow, skyLight(r), min(f, 0.7)) + sunLight * pow(max(dot(r, sunWay), 0.0), 240.0);
  colour = vec4(toned(hazed(c, p)), 0.84);
}`,
  },
  flame: {
    vert: `uniform mat4 seen; uniform vec3 fireAt, eye; uniform float clock, burns; out vec2 q; out float own;
void main() {
  int card = gl_VertexID / 6, c = gl_VertexID % 6; q = vec2(c == 1 || c == 2 || c == 4 ? 1.0 : -1.0, c == 2 || c == 4 || c == 5 ? 1.0 : 0.0); own = float(card) * 0.37;
  vec2 to = normalize(eye.xz - fireAt.xz), side = vec2(-to.y, to.x); float turn = float(card) * 2.4, size = (card == 0 ? 1.0 : 0.55 + 0.2 * sin(turn * 3.1)) * (0.45 + 0.55 * burns);
  vec3 p = fireAt + vec3(cos(turn), 0.0, sin(turn)) * (card == 0 ? 0.0 : 0.12) - vec3(0.0, 0.3, 0.0); p.xz += side * q.x * 0.26 * size; p.y += q.y * 0.85 * size; gl_Position = seen * vec4(p, 1.0);
}`,
    frag: `${Light_} uniform float burns; in vec2 q; in float own; out vec4 colour;
void main() {
  float t = clock * 1.9 + own * 11.0, lick = noise(vec2(q.x * 1.7 + own * 9.0, q.y * 2.2 - t)) * 0.65 + noise(vec2(q.x * 4.1 - own, q.y * 5.0 - t * 1.9)) * 0.35;
  float wide = (1.0 - q.y) * (0.35 + 0.65 * smoothstep(0.0, 0.25, q.y)) + 0.12, body = 1.0 - abs(q.x + (lick - 0.5) * 0.7 * q.y) / wide, heat = smoothstep(0.1, 0.75, body * (0.55 + 0.8 * lick) - 0.35 * q.y * q.y) * smoothstep(0.0, 0.08, q.y);
  if (heat < 0.01) discard;
  colour = vec4(mix(vec3(1.5, 0.28, 0.03), vec3(3.4, 1.9, 0.6), heat * heat) * heat * burns, 1.0);
}`,
  },
  shadow: { vert: `layout(location=0) in vec3 at; uniform mat4 seen; void main() { gl_Position = seen * vec4(at, 1.0); }`, frag: `void main() {}` },
  shadowPlants: {
    vert: `layout(location=0) in vec3 at; layout(location=3) in vec2 leaf; layout(location=4) in vec3 a; layout(location=5) in vec3 b; layout(location=6) in vec3 c; layout(location=7) in vec3 d; uniform mat4 seen; uniform float cut; out vec2 leaf_; void main() { leaf_ = cut > 0.5 ? leaf - floor(leaf) : leaf; gl_Position = seen * vec4(mat3(a, b, c) * at + d, 1.0); }`,
    frag: `uniform sampler2D leaves; uniform float cut; in vec2 leaf_; void main() { if (cut > 0.5 && texture(leaves, leaf_).a < 0.42) discard; }`,
  },
};

const lights = {
  day: { said: 'Morning', sunWay: [0.72, 0.66, 0.2], sunLight: [1.95, 1.75, 1.42], skyLow: [0.36, 0.44, 0.52], skyHigh: [0.13, 0.24, 0.46], skyUnder: [0.09, 0.095, 0.06], hazeLight: [0.62, 0.74, 0.84], zenith: [0.09, 0.2, 0.5], hazeFar: 2600, bright: 0.98, _SeaWind: [0.93, 0.37, 0, 4], lampLight: [0, 0, 0], night: 0 },
  low: { said: 'Low sun', sunWay: [0.74, 0.27, 0.6], sunLight: [2.15, 1.28, 0.62], skyLow: [0.38, 0.34, 0.34], skyHigh: [0.13, 0.19, 0.33], skyUnder: [0.07, 0.06, 0.04], hazeLight: [0.72, 0.6, 0.5], zenith: [0.12, 0.2, 0.42], hazeFar: 1500, bright: 1.0, _SeaWind: [0.5, 0.87, 0, 3], lampLight: [0, 0, 0], night: 0 },
  night: { said: 'Night, with a lamp', sunWay: [0.35, 0.6, 0.72], sunLight: [0.05, 0.062, 0.085], skyLow: [0.012, 0.017, 0.028], skyHigh: [0.008, 0.012, 0.024], skyUnder: [0.002, 0.003, 0.003], hazeLight: [0.014, 0.02, 0.034], zenith: [0.004, 0.007, 0.017], hazeFar: 2600, bright: 2.2, _SeaWind: [0.83, -0.55, 0, 3], lampLight: [7.5, 4.7, 2.3], night: 1 },
};
