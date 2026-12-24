// The worn gorge on the page (the place `the-gorge`): its rock a chunk at a time, near ones fine and far ones coarse; its stream, falls and spray, what people made there, and the rope bridge, which hangs and swings by the game's own rule (RopeBridge, out of rules.js) from where everybody's feet are. Painted by the game's own shaders (gorgeshaders.js, made by hlsl.mjs), handed the page's sun, sky and air here. Told by Isle/GorgeTold.cs.
import { linked, program, told, within } from './gl.js';
import { shared } from './shaders.js';
import * as paint from './gorgeshaders.js';
import { BridgeCrew$, RopeBridge$, Vector3$ } from './rules.js';

const Cells = 32, Within = [Infinity, 380, 120, 30], Few = [Infinity, 170, 40, 11], FewPools = [Infinity, 60, 24, 8], Corner = 16, Every = [0, 1, 2, 3, 4, 5, 6, 7];
const High = 1.35, Leaps = 4.1, Falls = 12, LandsFor = 0.1;
const vec = (v) => Vector3$.make_Single_Single_Single(v[0], v[1], v[2]);
const plainly = (p) => [p.x, p.y, p.z];

const handed = (at) => `#define saturate(x) clamp(x, 0.0, 1.0)
#define _WorldSpaceCameraPos eye
#define _MainLightColor vec4(sunLight, 1.0)
#define SampleSH(n) skyLight(normalize(n))
#define TransformWorldToShadowCoord(p) vec4(p, 1.0)
#define AiredBy(c, f) hazed(c, ${at})
#define Aired(c, p) hazed(c, p)
#define CloudShadow(p) 1.0
struct Light { vec3 direction, color; float shadowAttenuation; };
Light GetMainLight(vec4 p) { return Light(sunWay, sunLight, sunned(p.xyz, shadedBy)); }
`;
const begun = 'vec3 shadedBy = vec3(0.0, 1.0, 0.0);\n', wet = (text) => text.replace(/float _FallsClock;\n/, '#define _FallsClock clock\n').replace(/vec4 _FallsFoot, _SunDirection;/, 'uniform vec4 _FallsFoot;\n#define _SunDirection vec4(sunWay, 0.0)').replace(/vec4 _SunDirection;/, '#define _SunDirection vec4(sunWay, 0.0)').replace(/vec4 _Night;/, '');

const placed = `uniform mat4 seen;
uniform vec3 from;
uniform float unit;
layout(location=0) in uvec4 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 look;`;

const Beds = `float laidIn(vec3 p, float across, float each, float wide, float salt, float seen, inout vec3 n, float far) {
  float bent = 1.3 * each * (noise(vec2(across / (each * 6.0) + salt, p.y / (each * 5.0))) - 0.5) + 0.25 * each * noise(vec2(across / (each * 0.9), salt)), q = (p.y + 0.09 * p.x + bent) / each, whole = floor(q), cut = 0.3 + 0.4 * hash(vec2(whole, salt + 1.0)), part_ = step(cut, q - whole), bed = whole * 2.0 + part_, f = part_ > 0.5 ? (q - whole - cut) / (1.0 - cut) : (q - whole) / cut, own = hash(vec2(bed, salt));
  float runs = smoothstep(0.32, 0.62, noise(vec2(across / (each * 3.4) + bed * 7.7, bed + salt)) * 0.75 + 0.3 * own), c = across / (wide * (0.5 + 1.3 * own)) + own * 9.0 + 0.16 * noise(vec2(p.y / (each * 0.3), bed)), block = floor(c), g = c - block, tone = hash(vec2(block + bed * 17.0, salt + 3.0)), ragged = noise(vec2(across / (each * 0.3), p.y / (each * 0.3) + salt));
  float under = smoothstep(0.2 * ragged, 0.0, f) * runs, beside = smoothstep(0.05 * ragged, 0.0, min(g, 1.0 - g)) * smoothstep(0.55, 0.8, tone) * smoothstep(0.35, 0.6, ragged);
  n = normalize(n + vec3(0.0, seen * runs * (0.8 * smoothstep(0.75, 1.0, f) - 0.6 * smoothstep(0.26, 0.0, f)), 0.0) + vec3(-n.z, 0.0, n.x) * (tone - 0.5) * 0.36 * seen);
  return mix(1.0, (0.86 + 0.26 * mix(own, tone, 0.4)) * (1.0 - 0.42 * under) * (1.0 - 0.3 * beside), seen);
}
float bedded(vec3 p, inout vec3 n, float kind) {
  vec3 w = normalize(n);
  float steep = 1.0 - smoothstep(0.5, 0.85, abs(w.y));
  if (steep <= 0.0 || kind > 0.1) return 1.0;
  float far = distance(p, eye), across = abs(w.z) > abs(w.x) ? p.x : p.z, much = 1.0;
  much *= laidIn(p, across, 5.3, 9.0, 1.0, steep * smoothstep(1600.0, 500.0, far), n, far);
  much *= laidIn(p, across, 1.55, 3.1, 5.0, steep * smoothstep(420.0, 90.0, far), n, far);
  if (far < 70.0) much *= laidIn(p, across, 0.42, 1.1, 9.0, steep * 0.6 * smoothstep(70.0, 16.0, far), n, far);
  return much;
}
`;

const rockShader = (small, high) => ({
  vert: `${placed}
out vec3 at_, normal_, share_, turf_;
out float open_;
out vec2 damp_;
flat out float kind_;
flat out vec3 look_;
void main() {
  at_ = from + vec3(place.xyz) * unit;
  normal_ = facing;
  look_ = turf_ = look.rgb;
  open_ = look.a;
  bool soil = look.b > 0.1 && look.b < 0.3;
  damp_ = vec2(look.r, soil ? 0.5 : look.g);
  kind_ = float(place.w);
  share_ = vec3(soil ? look.g : 0.0, look.b > 0.3 && look.b < 0.7 ? 1.0 : 0.0, look.b > 0.7 ? 1.0 : 0.0);
  gl_Position = seen * vec4(at_, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
#define _ROCK_GORGE
${small ? '#define _ROCK_PLAIN\n' : ''}${begun}${handed('at_')}
#define StandInClip(a, b)
#define GroundShadeAt(p) 1.0
#define FireLightShadowedOn(a, b, c, d, e) vec3(0.0)
#define LowSunGrazing(a, b) 0.0
#define DulledFar(c, p, x) (c)
#define _SeaUnder 0.0
#define UnderWater(a, b) vec3(0.0)
#define AirSeen(a) 1.0
#define _SeaLevel 0.0
uniform vec4 _RockOld, _RockDark, _RockFresh, _RockSoft, _RockTurf;
uniform float under;
in vec3 at_, normal_, share_, turf_;
in float open_;
in vec2 damp_;
flat in float kind_;
flat in vec3 look_;
out vec4 colour;
${high ? 'uniform float cloudTop;\nuniform vec3 cloudLit;\n' : ''}${high ? paint.rock.replace(/float sea = [^;]*;/, 'float sea = 0.0;').replace(/float splits = [^;]*;/, 'float splits = 0.0;').replace(/mix\(0\.115, 0\.055, soaked\)/, 'mix(0.115, 0.055, soaked) * (1.0 - 0.8 * smoothstep(0.55, 0.9, n.y))') : paint.rock}
${high ? Beds : ''}vec3 turfed(vec3 own) {
  vec3 n = normalize(normal_);
  float far = length(at_ - eye), fine = noise(at_.xz / 0.09), mid = noise(at_.xz / 0.35), wide = noise(at_.xz / 3.0);
  own = pow(max(own * (1.0 + 0.14 * (wide - 0.5) + 0.16 * (mid - 0.5) + 0.12 * (fine - 0.5) * clamp(1.0 - far / 40.0, 0.0, 1.0)), 0.0), vec3(2.2));
  return hazed(surfaced(own, 0.05, at_, n, open_, vec3(0.0), sunned(at_, n)), at_);
}
void main() {
  if (at_.y < under) discard;
  shadedBy = normalize(normal_)${high ? ' * 2.6' : ''};
  if (kind_ > 1.5) {
    colour = toned(turfed(turf_));
    return;
  }
  Varyings v;
  v.positionCS = gl_FragCoord;
  v.positionWS = v.local = at_;
  v.normalWS = normal_;
${high ? '  float beds = bedded(at_, v.normalWS, look_.b);\n' : ''}  v.kind = look_;
  v.open = open_;
  v.plain = kind_;
  v.damp = damp_;
  v.shares = share_;
  vec3 seen_ = Frag(v, gl_FrontFacing).rgb;
${high ? '  seen_ = seen_ * beds + lampsAt(at_, normalize(normal_)).rgb * lamps * vec3(0.3, 0.255, 0.19) * beds;\n  seen_ = mix(seen_, cloudLit, smoothstep(cloudTop + 95.0, cloudTop - 20.0, at_.y + 70.0 * (noise(at_.xy / 60.0) + noise(at_.zy / 23.0) - 1.0)));\n' : ''}  colour = toned(seen_);
}`,
});

const poolShader = (small) => {
  const s = rockShader(small, false);
  return { vert: s.vert, frag: s.frag.replace('#define _ROCK_GORGE\n', '#define _ROCK_POOLS\n').replace(paint.rock, paint.pools).replace('colour = toned(seen_)', 'colour = toned(seen_ * Bright)').replace('void main() {', 'const float Bright = 0.7;\nvoid main() {').replace(/ {2}v\.(plain|damp|shares) = [^\n]*\n/g, '') };
};

const poolWater = (small) => ({
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec2 across_;
layout(location=2) in vec4 told_;
out vec3 world_;
out vec4 water_;
void main() {
  world_ = place;
  water_ = vec4(told_.xy, across_);
  gl_Position = seen * vec4(place, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
${small ? '#define _ROCK_PLAIN\n' : ''}${begun}${handed('i.world')}
#define clip(x) if ((x) < 0.0) discard
#define GlossyEnvironmentReflection(way, p, rough, much) (airOf(way) + sunSeen(way))
in vec3 world_;
in vec4 water_;
out vec4 colour;
${wet(paint.poolwater)}
void main() {
  vec4 lit_ = Frag(Varyings(gl_FragCoord, world_, water_, world_.xz));
  colour = toned(lit_.rgb * 0.8);
}`,
});

const flowing = (text, small) => ({
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec2 across_;
layout(location=2) in vec4 told_;
out vec3 world_;
out vec2 uv_;
out vec4 more_;
void main() {
  world_ = place;
  uv_ = across_;
  more_ = told_;
  gl_Position = seen * vec4(place, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
${small ? '#define _ROCK_PLAIN\n' : ''}${begun}${handed('i.world')}
in vec3 world_;
in vec2 uv_;
in vec4 more_;
out vec4 colour;
${wet(text)}
void main() {
  vec4 c = Frag(Varyings(gl_FragCoord, uv_, more_, world_));
  colour = vec4(toned(c.rgb).rgb, c.a);
}`,
});

const mistShader = {
  vert: `uniform mat4 seen;
uniform vec3 across, upward;
uniform float clock;
layout(location=0) in vec3 place;
layout(location=1) in vec2 corner;
layout(location=2) in vec4 told_;
layout(location=3) in float thick;
out vec3 world_;
out vec2 uv_;
out vec4 tint_;
out float seed_;
void main() {
  float age = fract(clock / told_.z + told_.x);
  world_ = place + vec3(0.0, told_.w * sqrt(age), 0.0) + (across * corner.x + upward * corner.y) * told_.y * (0.45 + 0.9 * age);
  uv_ = corner;
  tint_ = vec4(1.0, 1.0, 1.0, thick * sin(age * 3.14159265) * clamp(age * 6.0, 0.0, 1.0));
  seed_ = fract(told_.x + mod(floor(clock / told_.z + told_.x), 512.0) * 0.137);
  gl_Position = seen * vec4(world_, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
${begun}${handed('i.world').replace('vec4(sunLight, 1.0)', 'vec4(sunLight * sunny_, 1.0)')}
float sunny_ = 1.0;
in vec3 world_;
in vec2 uv_;
in vec4 tint_;
in float seed_;
out vec4 colour;
${wet(paint.mist)}
void main() {
  sunny_ = max(0.35, sunned(world_, vec3(0.0, 1.0, 0.0)));
  vec4 c = Frag(Varyings(gl_FragCoord, tint_, uv_, world_, seed_, skyLight(vec3(0.0, 1.0, 0.0)) * 1.1));
  colour = vec4(toned(c.rgb).rgb, c.a);
}`,
};

const hung = `uniform vec4 _BridgeFrom, _BridgeWay, _BridgeGive, _BridgeSwing;
void hung(inout vec3 p, inout vec3 n, float along) {
  if (along < 0.0) return;
  float u = clamp(along / _BridgeWay.w, 0.0, 1.0), s1 = sin(3.14159265 * u), s2 = sin(6.2831853 * u), s3 = sin(9.424778 * u);
  float swing = _BridgeSwing.x * s1 + _BridgeSwing.y * s2, turn = _BridgeSwing.z * s1 - 0.22 * swing, c = cos(turn), s = sin(turn);
  vec3 way = vec3(-_BridgeWay.z, 0.0, _BridgeWay.x);
  float rest = mix(_BridgeFrom.y, _BridgeFrom.w, u) - _BridgeWay.y * 4.0 * u * (1.0 - u), side = dot(p - _BridgeFrom.xyz, way), up = p.y - rest;
  p += way * (side * c - up * s + swing - side);
  p.y = rest + _BridgeGive.x * s1 + _BridgeGive.y * s2 + _BridgeGive.z * s3 + 0.18 * swing * swing + side * s + up * c;
  float ns = dot(n, way), nu = n.y;
  n += way * (ns * c - nu * s - ns);
  n.y = ns * s + nu * c;
}`;

const thingsShader = {
  vert: `uniform mat4 seen;
${hung}
layout(location=0) in vec3 place;
layout(location=1) in vec2 across_;
layout(location=2) in vec4 told_;
layout(location=3) in vec4 tint;
out vec3 world_, normal_;
out vec2 uv_, kind_;
void main() {
  world_ = place;
  normal_ = tint.rgb * 2.0 - 1.0;
  hung(world_, normal_, tint.a > 0.5 ? told_.x : -1.0);
  uv_ = across_;
  kind_ = told_.yz;
  gl_Position = seen * vec4(world_, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
${begun}${handed('i.world')}
uniform vec4 _CaveAt;
in vec3 world_, normal_;
in vec2 uv_, kind_;
out vec4 colour;
${paint.things}
void main() {
  shadedBy = normalize(normal_);
  colour = toned(Frag(Varyings(gl_FragCoord, normal_, uv_, kind_, world_), gl_FrontFacing).rgb);
}`,
};

const rockCast = {
  vert: `${placed}
void main() { gl_Position = seen * vec4(from + vec3(place.xyz) * unit, 1.0); }`,
  frag: 'void main() {}',
};

const thingsCast = {
  vert: `uniform mat4 seen;
${hung}
layout(location=0) in vec3 place;
layout(location=2) in vec4 told_;
layout(location=3) in vec4 tint;
void main() {
  vec3 p = place, n = vec3(0.0, 1.0, 0.0);
  hung(p, n, tint.a > 0.5 ? told_.x : -1.0);
  gl_Position = seen * vec4(p, 1.0);
}`,
  frag: 'void main() {}',
};

const nameOf = (level, x, y, z) => `${level} ${x} ${y} ${z}`;

export class GorgeKept {
  constructor(town) {
    this.town = town;
    this.said = town.facts.gorge;
    this.chunks = new Map();
    this.cells = [];
    const b = this.said.bridge;
    if (b || this.said.pools) {
      this.hole = town.section('gorge-hole');
      this.levels = town.section('gorge-level');
    }
    if (b) {
      this.bridge = RopeBridge$.make(vec(b.a), vec(b.b), b.seed);
      this.crew = BridgeCrew$.fresh();
    }
    for (const l of [0, 1, 2]) this.takes(l);
    this.squared();
  }

  takes(level) {
    for (const c of this.chunks.values()) c.finer = null;
    const { chunks } = this.said.packs[level], bytes = this.town.section(`gorge-rock-${level}`), n = chunks.reduce((sum, c) => sum + c.corners, 0), rows = (k) => bytes.subarray(k * n, (k + 1) * n), names = bytes.subarray(14 * n), un = (v) => (v >>> 1) ^ -(v & 1), wide = (v) => ((v << 2) | (v >> 4)) & 255;
    const cols = Array.from({ length: 14 }, (_, k) => rows(k));
    let first = 0, h = 0;
    for (const c of chunks) {
      const corners = new ArrayBuffer(c.corners * Corner), at = new Uint16Array(corners), way = new Int8Array(corners), look = new Uint8Array(corners), tri = new Uint32Array(c.tris * 3), was = new Int32Array(11);
      for (let i = 0; i < c.corners; i++) {
        for (let k = 0; k < 3; k++) at[i * 8 + k] = was[k] += un(cols[k][first + i] | (cols[k + 3][first + i] << 8));
        for (let k = 0; k < 8; k++) was[k + 3] += un(cols[k + 6][first + i]);
        at[i * 8 + 3] = was[10];
        for (let k = 0; k < 3; k++) way[i * Corner + 8 + k] = was[k + 3] * 2;
        for (let k = 0; k < 4; k++) look[i * Corner + 12 + k] = wide(was[k + 6]);
      }
      for (let t = 0, seen = 0; t < tri.length; t++) {
        let back = 0, up = 0, b;
        do {
          b = names[h++];
          back |= (b & 127) << up;
          up += 7;
        } while (b & 128);
        tri[t % 3 ? t - 1 : t + 2] = seen - back;
        if (!back) seen++;
      }
      first += c.corners;
      this.chunks.set(nameOf(level, ...c.at), { ...c, level, corners, tri, box: c.from.map((v) => v + c.unit * 64 * 40), size: c.unit * 64 * Cells });
    }
  }

  finer(c) {
    return (c.finer ??= Every.map((k) => this.chunks.get(nameOf(c.level + 1, 2 * c.at[0] + (k & 1), 2 * c.at[1] + ((k >> 1) & 1), 2 * c.at[2] + (k >> 2)))).filter(Boolean));
  }

  picked(eye, reach = Within) {
    const out = [], shows = (c) => {
      const under = this.finer(c), far = Math.hypot(...[0, 1, 2].map((a) => Math.max(c.box[a] - eye[a], 0, eye[a] - c.box[a] - c.size)));
      if (under.length && far < reach[c.level + 1]) under.forEach(shows);
      else out.push({ c, far });
    };
    for (const c of this.chunks.values()) if (c.level === 0) shows(c);
    return out.sort((a, b) => a.far - b.far);
  }

  squared() {
    this.cells.length = 0;
    for (const c of this.chunks.values()) if ((c.level > 0 || this.said.pools) && !this.finer(c).length) this.cells.push({ rock: c, lo: c.lo, hi: c.hi, parts: [] });
    return this.cells;
  }

  triangles({ rock: c }) {
    const at = new Uint16Array(c.corners), out = new Float32Array(c.tri.length * 3);
    for (let i = 0; i < c.tri.length; i++) for (let a = 0; a < 3; a++) out[i * 3 + a] = c.from[a] + at[c.tri[i] * 8 + a] * c.unit;
    return out;
  }

  open(x, z) {
    if (!this.hole) return false;
    const { wide, step, x: x0, z: z0 } = this.said.hole, i = Math.floor((x - x0) / step), j = Math.floor((z - z0) / step);
    return i >= 0 && j >= 0 && i < wide && j < wide && this.hole[j * wide + i] > 0;
  }

  underfoot([x, , z]) {
    if (!this.hole) return null;
    if (this.said.pools) return arguments[0][1] < (this.water(x, z) ?? 0) - 0.06 ? 'wade' : this.town.heightAt(x, z) > arguments[0][1] - 0.25 ? null : 'tuff';
    if (this.on) return 'boards';
    const g = this.town.grids[0], i = Math.round((x - g.x) / g.step), j = Math.round((z - g.z) / g.step);
    return this.open(x, z) && !(g.colours[(j * g.wide + i) * 4 + 3] > 60) ? 'tuff' : null;
  }

  water(x, z) {
    if (!this.hole) return null;
    const { wide, deep, x: x0, z: z0 } = this.said.level, i = Math.round(x - x0), j = Math.round(z - z0), k = (j * wide + i) * 2;
    if (i < 0 || j < 0 || i >= wide || j >= deep) return null;
    const v = this.levels[k] | (this.levels[k + 1] << 8);
    return v ? (v - 1) / 200 : null;
  }

  over(p) {
    const along = {}, side = {};
    return this.bridge.Over(vec(p), along, side) ? { along: along.v, side: side.v } : null;
  }

  place(along, side) {
    return plainly(this.bridge.Place_Single_Single_Single(along, side, 0));
  }

  hangs(clock, feet, dt) {
    if (!this.bridge) return;
    this.crew.Begin();
    feet.forEach((f, i) => this.crew.Take(this.bridge, i, vec(f), dt));
    this.crew.End();
    this.bridge.Until(clock, this.crew.loads, 4);
  }

  walks(dt, vx, vz, leaps, body) {
    const b = this.bridge, was = this.on;
    if (!b) return false;
    if (!was) {
      const met = this.over(body.at);
      if (!met || (!body.stands && body.up > 0) || Math.abs(body.at[1] - this.place(met.along, met.side)[1]) > 0.4 || !b.Holds(met.along, met.side)) return false;
      this.on = { along: met.along, side: met.side, high: 0, up: 0 };
      return this.walks(dt, vx, vz, leaps, body);
    }
    was.along += (vx * b.way.x + vz * b.way.y) * dt;
    was.side = b.KeptBetweenTheRopes(was.side + (vx * b.across.x + vz * b.across.y) * dt);
    if (leaps && was.high === 0) was.up = Leaps;
    was.up -= Falls * dt;
    was.high = Math.max(0, was.high + was.up * dt);
    if (was.high === 0) was.up = 0;
    const off = was.along < 0 || was.along > b.length, falls = !off && was.high === 0 && !b.Holds(was.along, was.side), at = this.place(Math.min(b.length, Math.max(0, was.along)), was.side);
    if (off) {
      const past = was.along < 0 ? was.along : was.along - b.length;
      body.set(at[0] + b.way.x * past, at[1] + 0.35, at[2] + b.way.y * past);
      this.on = null;
      return false;
    }
    body.at = [at[0], at[1] + was.high, at[2]];
    Object.assign(body, { up: falls ? 0 : was.up, stands: !falls && was.high === 0, swims: false });
    if (body.stands) body.kept = [...body.at];
    if (falls) this.on = null;
    return !falls;
  }
}

const columns = [['place', 3], ['uv', 2], ['more', 4], ['tint', 4]];

export class Gorge {
  constructor(gl, town, small) {
    const kept = town.gorge, g = kept.said;
    const c = (v) => [...v, 1], stone = { _RockOld: c(g.stone.old), _RockDark: c(g.stone.dark), _RockFresh: c(g.stone.pale), _RockSoft: c(g.stone.rust), _RockTurf: c(g.stone.turf) };
    Object.assign(this, { gl, kept, small, reach: (small ? (g.pools ? FewPools : Few) : Within).map((r) => r * (small ? (g.bridge || g.pools ? 1 : 0.8) : g.nearer ?? 1)), buffers: [], made: new Map(), rocky: linked(gl, program(gl, g.pools ? poolShader(small) : rockShader(small, !g.bridge))), casts_: linked(gl, program(gl, rockCast)), own: stone });
    if (g.pools) Object.assign(this, { still: linked(gl, program(gl, poolWater(small))), stream: this.piece(town.section('gorge-stream'), g.pieces.stream, true), spray: linked(gl, program(gl, mistShader)), mist: this.piece(town.section('gorge-mist'), g.pieces.mist) });
    if (!g.bridge) return;
    Object.assign(this, { flows: linked(gl, program(gl, flowing(paint.water, small))), falls: linked(gl, program(gl, flowing(paint.falls, small))), spray: linked(gl, program(gl, mistShader)), wood: linked(gl, program(gl, thingsShader)), woodCast: linked(gl, program(gl, thingsCast)) });
    for (const name of ['stream', 'sheet', 'mist', 'things']) this[name] = this.piece(town.section(`gorge-${name}`), g.pieces[name]);
    this.own = { ...stone, _FallsFoot: [g.foot[0], g.foot[2], g.white, g.foot[1]], _CaveAt: [...g.slab, g.caveDeep] };
  }

  tiled(floats, order) {
    const Tile = 48, at = new Float32Array(floats.buffer), by = new Map(), out = new Uint32Array(order.length), tiles = [];
    for (let t = 0; t < order.length; t += 3) {
      const c = order[t] * 13, key = `${Math.floor(at[c] / Tile)} ${Math.floor(at[c + 2] / Tile)}`;
      by.has(key) ? by.get(key).push(t) : by.set(key, [t]);
    }
    let n = 0;
    for (const list of by.values()) {
      const tile = { from: n, count: list.length * 3, lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9] };
      for (const t of list) for (let k = 0; k < 3; k++) {
        const c = (out[n++] = order[t + k]) * 13;
        for (let a = 0; a < 3; a++) {
          tile.lo[a] = Math.min(tile.lo[a], at[c + a]);
          tile.hi[a] = Math.max(tile.hi[a], at[c + a]);
        }
      }
      tiles.push(tile);
    }
    return { order: out, tiles };
  }

  tiles(piece, eye, seen, counted) {
    this.gl.bindVertexArray(piece.vao);
    for (const t of piece.tiles) {
      const above = eye[1] < t.lo[1] && Math.hypot(...[0, 2].map((a) => Math.max(t.lo[a] - eye[a], 0, eye[a] - t.hi[a]))) > 90;
      if (above || !within(seen, t.lo, t.hi)) continue;
      this.gl.drawElements(this.gl.TRIANGLES, t.count, this.gl.UNSIGNED_INT, t.from * 4);
      counted.triangles += t.count / 3;
      counted.draws++;
    }
  }

  piece(bytes, { corners, tris }, apart = false) {
    const { gl } = this, floats = new Uint8Array(corners * 13 * 4), order = new Uint32Array(tris * 3), vao = gl.createVertexArray(), held = gl.createBuffer(), names = gl.createBuffer();
    for (let c = 0; c < 13; c++) for (let h = 0; h < 4; h++) for (let i = 0, o = (c * 4 + h) * corners; i < corners; i++) floats[(i * 13 + c) * 4 + h] = bytes[o + i];
    for (let t = 0, was = 0, o = corners * 52; t < order.length; t++, o += 2) order[t] = was += ((bytes[o] | (bytes[o + 1] << 8)) << 16) >> 16;
    const cut = apart ? this.tiled(floats, order) : { order };
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, held);
    gl.bufferData(gl.ARRAY_BUFFER, floats, gl.STATIC_DRAW);
    let from = 0;
    columns.forEach(([, size], i) => {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, i === 3 && tris * 2 === corners ? 1 : size, gl.FLOAT, false, 52, (from + (i === 3 && tris * 2 === corners ? 3 : 0)) * 4);
      from += size;
    });
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, names);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, cut.order, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    this.buffers.push(held, names);
    return { vao, count: order.length, tiles: cut.tiles };
  }

  mesh(c) {
    if (this.made.has(c)) return this.made.get(c);
    const { gl } = this, vao = gl.createVertexArray(), corners = gl.createBuffer(), order = gl.createBuffer();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, corners);
    gl.bufferData(gl.ARRAY_BUFFER, c.corners, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribIPointer(0, 4, gl.UNSIGNED_SHORT, Corner, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 3, gl.BYTE, true, Corner, 8);
    gl.enableVertexAttribArray(2);
    gl.vertexAttribPointer(2, 4, gl.UNSIGNED_BYTE, true, Corner, 12);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, order);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, c.tri, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    this.buffers.push(corners, order);
    this.made.set(c, vao);
    return vao;
  }

  gone() {
    for (const b of this.buffers) this.gl.deleteBuffer(b);
    for (const v of [...this.made.values(), ...['stream', 'sheet', 'mist', 'things'].flatMap((n) => (this[n] ? [this[n].vao] : []))]) this.gl.deleteVertexArray(v);
    for (const s of [this.rocky, this.casts_, this.flows, this.falls, this.spray, this.wood, this.woodCast, this.still]) if (s) this.gl.deleteProgram(s.p);
  }

  forgets() {
    this.pickedAt = null;
  }

  picks(eye, tight) {
    if (this.pickedAt && this.tight === tight && Math.hypot(...eye.map((v, i) => v - this.pickedAt[i])) < 1) return this.now;
    this.pickedAt = [...eye];
    this.tight = tight;
    return (this.now = this.kept.picked(eye, this.reach.map((r) => r * tight)));
  }

  rocks(s, list, seen, counted) {
    const { gl } = this;
    for (const { c } of list) {
      if (!within(seen, c.lo, c.hi)) continue;
      const vao = this.mesh(c);
      told(gl, s, { from: c.from, unit: c.unit });
      gl.bindVertexArray(vao);
      gl.drawElements(gl.TRIANGLES, c.tri.length, gl.UNSIGNED_INT, 0);
      counted.triangles += c.tri.length / 3;
      counted.draws++;
    }
  }

  pose() {
    const b = this.kept.bridge, p = b.Pose;
    return { _BridgeFrom: [b.a.x, b.a.y, b.a.z, b.b.y], _BridgeWay: [b.way.x, 1.7, b.way.y, b.length], _BridgeGive: [p.give1, p.give2, p.give3, 0], _BridgeSwing: [p.swing1, p.swing2, p.twist, 0] };
  }

  whole(piece, counted) {
    this.gl.bindVertexArray(piece.vao);
    this.gl.drawElements(this.gl.TRIANGLES, piece.count, this.gl.UNSIGNED_INT, 0);
    counted.triangles += piece.count / 3;
    counted.draws++;
  }

  casts(seen, middle, near, counted) {
    const { gl } = this;
    gl.disable(gl.CULL_FACE);
    gl.useProgram(this.casts_.p);
    told(gl, this.casts_, { seen });
    this.rocks(this.casts_, this.kept.picked(middle, near ? this.reach : this.small ? [Infinity, 200, 0, 0] : [Infinity, 380, 120, 0]), seen, counted);
    if (near && this.wood) {
      gl.useProgram(this.woodCast.p);
      told(gl, this.woodCast, { seen, ...this.pose() });
      this.whole(this.things, counted);
    }
    gl.bindVertexArray(null);
  }

  draw(all, eye, seen, counted, tight = 1) {
    const { gl } = this;
    gl.disable(gl.CULL_FACE);
    gl.useProgram(this.rocky.p);
    told(gl, this.rocky, { ...all, ...this.own });
    this.rocks(this.rocky, this.picks(eye, tight), seen, counted);
    if (this.still) {
      gl.useProgram(this.still.p);
      told(gl, this.still, { ...all, clock: all.clock % 4096 });
      this.tiles(this.stream, eye, seen, counted);
    }
    if (this.wood && Math.hypot(...this.kept.said.bridge.a.map((v, i) => v - eye[i])) < (this.small ? 150 : 420)) {
      gl.useProgram(this.wood.p);
      told(gl, this.wood, { ...all, ...this.own, ...this.pose() });
      this.whole(this.things, counted);
    }
    gl.bindVertexArray(null);
  }

  runs(all, cam, counted) {
    const { gl } = this;
    if (!this.spray) return;
    gl.disable(gl.CULL_FACE);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    for (const [s, piece] of this.flows ? [[this.flows, this.stream], [this.falls, this.sheet], [this.spray, this.mist]] : [[this.spray, this.mist]]) {
      gl.useProgram(s.p);
      told(gl, s, { ...all, ...this.own, clock: all.clock % 4096, across: cam.r, upward: cam.u });
      this.whole(this.small && piece === this.mist ? { ...piece, count: Math.floor(piece.count / 6 / 2.5) * 6 } : piece, counted);
    }
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }
}
