const Light_ = `
uniform vec3 sunWay, sunLight, skyLow, skyHigh, skyUnder;
uniform vec3 eye;
uniform float clock, haze;
vec3 skyLight(vec3 n) {
  float up = clamp(n.y, -1.0, 1.0);
  return up > 0.0 ? mix(skyLow, skyHigh, sqrt(up)) : mix(skyLow, skyUnder, min(-up * 1.6, 1.0));
}
vec3 hazed(vec3 c, vec3 p) { return mix(c, skyLow, 1.0 - exp(-distance(p, eye) / haze)); }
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
#define PeakClouded(c, p) (c)
#define _RiverClock clock
#define _GlintLess 0.0
#define _SunDirection vec4(sunWay, 0.0)
#define SAMPLE_TEXTURE2D(t, s, uv) texture(t, uv)
#define SAMPLE_TEXTURE2D_BIAS(t, s, uv, b) texture(t, uv, b)
#define SAMPLE_TEXTURE2D_LOD(t, s, uv, l) textureLod(t, uv, l)
struct Light { vec3 direction, color; float shadowAttenuation; };
Light GetMainLight(vec4 p) { return Light(sunWay, sunLight, 1.0); }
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

const fallLooks = (own) => {
  const torn = own.includes('TornWater'), constants = (own.match(/^const float Torn[^;]*;/gm) ?? []).join('\n'), picture = own.includes('_TornPicture') ? 'uniform sampler2D _TornPicture;\n' : '';
  return {
    vert: `layout(location=0) in vec3 at; layout(location=1) in vec4 run; layout(location=2) in vec4 more; layout(location=3) in vec4 way;
uniform mat4 seen, turnedView; uniform vec3 eye; uniform float clock, might, peat; uniform bool peaty;
out vec3 p; out vec4 run_; out vec4 more_; out vec4 way_; out float near_;
#define UNITY_MATRIX_V turnedView
#define _RiverClock clock
#define _WorldSpaceCameraPos eye
#define saturate(x) clamp(x, 0.0, 1.0)
#define float2x2 mat2
#define mul(v, m) ((m) * (v))
${constants}
${functionOf(own, 'TornNear')}
${functionOf(own, 'TornBulges') && `${functionOf(own, 'TornCell')}\n${functionOf(own, 'TornStrand')}\n${functionOf(own, 'TornBulges')}`}
${functionOf(own, 'TornPuff')}
void main() {
  p = at; run_ = run; more_ = more; way_ = way; near_ = 1.0;
  ${torn ? `float age = 0.0; ${functionOf(own, 'TornBulges') && 'if (run.w < 1.5) p += vec3(way.x, 0.0, way.y) * TornBulges(run, more, way); else '}if (run.w > 1.5 && run.w < 3.5) { p = TornPuff(p, run, way, age); more_.w = age; } near_ = TornNear(p); if (run.w < 1.5) run_.x *= might; if (peaty) run_.w = run.w < 1.5 ? peat : run.w < 3.5 ? 2.0 + peat : 4.0 + peat;` : ''}
  gl_Position = seen * vec4(p, 1.0);
}`,
    frag: `${Light_}${Handed}${picture}${torn ? own.replace(functionOf(own, 'TornPuff'), '').replace(functionOf(own, 'TornBulges'), '') : own}
in vec3 p; in vec4 run_; in vec4 more_; in vec4 way_; in float near_; out vec4 colour;
void main() {
  Varyings i; i.positionCS = gl_FragCoord; i.run = run_; i.more = more_; i.world = p; i.place = vec4(p.xz, way_.xy); i.froth = way_.zw;
  ${torn ? 'i.cloud = vec3(0.0); i.clear = vec3(1.0); i.sky = vec4(skyLight(vec3(0.0, 1.0, 0.0)), near_);' : ''}
  colour = Frag(i);
}`,
  };
};

const poolLooks = (own) => ({
  vert: `layout(location=0) in vec3 at; layout(location=1) in vec4 run; layout(location=2) in vec4 more; layout(location=3) in vec4 way; layout(location=4) in vec4 pool; uniform mat4 seen; uniform float clock; out vec3 p; out vec4 run_; out vec4 more_; out vec4 way_; out vec4 pool_;
void main() { p = at; p.y += more.w * more.w * 0.05 * sin(clock * 5.0 + at.x * 3.0) * sin(clock * 3.7 + at.z * 2.6); run_ = run; more_ = more; way_ = way; pool_ = pool; gl_Position = seen * vec4(p, 1.0); }`,
  frag: `${Light_}${Handed}uniform sampler2D _TornPicture;\n${own.replaceAll('i.world.y', '(i.world.y + 5.0)')}
in vec3 p; in vec4 run_; in vec4 more_; in vec4 way_; in vec4 pool_; uniform float peat; out vec4 colour;
void main() { Varyings i; i.positionCS = gl_FragCoord; i.run = run_; i.more = more_; i.world = p; i.place = vec4(p.xz, way_.xy); i.froth = way_.zw; i.pool = pool_;${own.includes('TornPeatStep') ? ' i.pool.w += TornPeatStep * floor(peat * 10.0 + 0.5);' : ''} colour = Frag(i); }`,
});

const looks = {
  sky: {
    vert: `uniform mat4 back; out vec3 way; void main() { vec2 p = vec2(gl_VertexID == 1 ? 3.0 : -1.0, gl_VertexID == 2 ? 3.0 : -1.0); way = (back * vec4(p, 0.0, 1.0)).xyz; gl_Position = vec4(p, 0.99999, 1.0); }`,
    frag: `${Light_} in vec3 way; out vec4 colour;
void main() { vec3 v = normalize(way); vec2 q = v.xz / (max(v.y, 0.0) + 0.15); float cloud = noise(q * 1.1) * 0.5 + noise(q * 2.7) * 0.3 + noise(q * 6.3) * 0.2; vec3 c = mix(skyLow * 1.5, skyHigh * 1.5, sqrt(max(v.y, 0.0))); colour = vec4(mix(c, skyLow * 2.1 + sunLight * 0.12, smoothstep(0.45, 0.75, cloud) * 0.8) + sunLight * 5.0 * pow(max(dot(v, sunWay), 0.0), 900.0), 1.0); }`,
  },
  rock: {
    vert: `layout(location=0) in vec3 at; layout(location=1) in vec3 facing; layout(location=2) in vec2 told; uniform mat4 seen; out vec3 p; out vec3 n; out vec2 told_; void main() { p = at; n = facing; told_ = told; gl_Position = seen * vec4(at, 1.0); }`,
    frag: `${Light_} in vec3 p; in vec3 n; in vec2 told_; out vec4 colour;
void main() {
  vec3 N = normalize(n);
  vec2 face = vec2(p.x + p.z * 0.6, p.y);
  float fine = clamp(1.4 - length(fwidth(face)) * 9.0, 0.0, 1.0);
  float bed = noise(vec2(face.x * 0.4, face.y * 2.1 + 0.9 * noise(face * 0.7))), chips = noise(vec2(face.x * 2.1, face.y * 6.0)) * 0.5 + noise(face * 17.0) * 0.5;
  vec3 rock = mix(vec3(0.05, 0.045, 0.036), vec3(0.17, 0.13, 0.09), bed) * mix(0.8, 0.4 + 1.1 * chips, fine);
  float wet = told_.x, moss = smoothstep(0.42, 0.68, noise(face * 0.55 + 3.0) * 0.6 + noise(face * 2.7) * 0.4 + 0.3 * N.y - 0.05);
  rock *= mix(1.0, 0.42, wet);
  rock = mix(rock, vec3(0.03, 0.055, 0.012) * (0.5 + chips), moss * (0.75 - 0.35 * wet));
  float leaf = noise(p.xz * 1.7 + p.y * 2.3) * 0.5 + noise(p.xz * 5.1 - p.y * 4.7) * 0.5;
  vec3 green = mix(vec3(0.012, 0.022, 0.006), vec3(0.075, 0.12, 0.025), leaf * leaf);
  float grown = told_.y;
  vec3 c = mix(rock, green, grown);
  N = normalize(N + vec3(chips - 0.5, bed - 0.5, 0.0) * 0.7 * fine);
  c *= sunLight * max(dot(N, sunWay), 0.0) * (0.75 - 0.35 * wet) + skyLight(N) * 0.8;
  colour = vec4(hazed(c, p), 1.0);
}`,
  },
  pool: {
    vert: `layout(location=0) in vec3 at; layout(location=1) in vec4 run; layout(location=2) in vec4 more; layout(location=3) in vec4 way; uniform mat4 seen; uniform float clock; out vec3 p; out vec4 run_; out vec4 more_; out vec4 way_;
void main() { p = at; p.y += more.w * more.w * 0.05 * sin(clock * 5.0 + at.x * 3.0) * sin(clock * 3.7 + at.z * 2.6); run_ = run; more_ = more; way_ = way; gl_Position = seen * vec4(p, 1.0); }`,
    frag: `${Light_}${Handed}${waterShader.replaceAll('i.world.y', '(i.world.y + 5.0)')}
in vec3 p; in vec4 run_; in vec4 more_; in vec4 way_; out vec4 colour;
void main() { Varyings i; i.positionCS = gl_FragCoord; i.run = run_; i.more = more_; i.world = p; i.place = vec4(p.xz, way_.xy); i.froth = way_.zw; colour = Frag(i); }`,
  },
  tone: {
    vert: `void main() { vec2 p = vec2(gl_VertexID == 1 ? 3.0 : -1.0, gl_VertexID == 2 ? 3.0 : -1.0); gl_Position = vec4(p, 0.0, 1.0); }`,
    frag: `uniform sampler2D lit; uniform float bright; out vec4 colour; void main() { vec3 c = texelFetch(lit, ivec2(gl_FragCoord.xy), 0).rgb * bright; c = clamp(c * (2.51 * c + 0.03) / (c * (2.43 * c + 0.59) + 0.14), 0.0, 1.0); colour = vec4(pow(c, vec3(1.0 / 2.2)), 1.0); }`,
  },
};

const lights = {
  soft: { said: 'The photograph\'s light', sunWay: [0.5, 0.75, 0.42], sunLight: [1.12, 1.0, 0.74], skyLow: [0.27, 0.27, 0.22], skyHigh: [0.24, 0.25, 0.22], skyUnder: [0.03, 0.032, 0.018], haze: 900, bright: 0.86 },
  noon: { said: 'Noon', sunWay: [0.42, 0.72, 0.55], sunLight: [1.75, 1.6, 1.32], skyLow: [0.34, 0.4, 0.44], skyHigh: [0.2, 0.27, 0.4], skyUnder: [0.05, 0.055, 0.035], haze: 2600, bright: 0.95 },
  low: { said: 'Low sun', sunWay: [-0.72, 0.2, -0.32], sunLight: [1.75, 0.95, 0.42], skyLow: [0.34, 0.28, 0.26], skyHigh: [0.1, 0.15, 0.27], skyUnder: [0.03, 0.028, 0.02], haze: 1600, bright: 1.1 },
  moon: { said: 'Moon', sunWay: [0.5, 0.7, 0.45], sunLight: [0.05, 0.062, 0.085], skyLow: [0.012, 0.017, 0.028], skyHigh: [0.007, 0.011, 0.022], skyUnder: [0.002, 0.003, 0.003], haze: 2600, bright: 2.6 },
};
