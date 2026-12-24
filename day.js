// A whole day above the clouds, sat through (the page `a-day-above-the-clouds`): one sits on a bench at the crown beside somebody of the town while dayplan.js's hours go by in the game's own clouds and light; the head turns as far as a neck does and comes back; any walking key gets one up and stops the clock where it stands. Here are the bench, the one beside, the hour told to the clouds, the light and the town, the hole with its sail, the two shadows with the ring of colours, the white that passes through, and what is heard of them. It hangs on a place by `day` in places.json; a page without that never loads it.
import { ahead, linked, program, told } from './gl.js';
import { hourAt } from './light.js';
import { shared } from './shaders.js';
import { Villager } from './life.js';
import { beatsOf, Hummed } from './talk.js';
import { Company, companySources } from './company.js';
import { FromTown, needleSources, Needles, SeaUnder, Spires } from './needles.js';
import { clamp, dayAt, gazeAt, highOf, Long, looksAt, own, saidOn, soft, Turn, wayOf } from './dayplan.js';

export const Bench = { eye: [239.1, 0, 349.95], beside: [238.02, 0, 350.14], floor: 96.02, high: 0.44, faces: (200 * Math.PI) / 180 };
const EyeOver = 0.78, NeckSide = 1.25, NeckUp = 0.62, NeckDown = 0.75, NeedlesReach = 1500, LongestDark = 40, CloudsTop = 2190, LetsGo = 1.5, Rate = 24000;
const mix = (a, b, u) => a + (b - a) * u, turned = (a, b) => Math.atan2(Math.sin(b - a), Math.cos(b - a));
const blend = (a, b, u) => Object.fromEntries(Object.entries(a).map(([k, v]) => [k, typeof v === 'number' && typeof b[k] === 'number' ? mix(v, b[k], u) : Array.isArray(v) && Array.isArray(b[k]) ? v.map((x, i) => mix(x, b[k][i], u)) : v]));

export function lookAt(hours, sun, moon, morning) {
  const high = highOf(sun), of = (t) => hourAt(hours, t), keys = morning ? [[-15, 2], [-5, 1.3], [7, -0.5], [44, 0]] : [[-15, 2], [-5, 1.3], [4, 1], [15, 0.5], [44, 0]], i = Math.max(1, keys.findIndex(([at], k) => k === keys.length - 1 || at >= high)), [a, b] = [keys[i - 1], keys[i]], u = soft(a[0], b[0], high), h = blend(of(a[1]), of(b[1]), u), night = 1 - soft(-13, -7, high);
  h.sunLight = h.sunLight.map((v) => v * (night > 0 ? night * soft(1, 14, highOf(moon)) : soft(-1.7, 2.5, high)));
  h.sun = night > 0 ? moon : sun;
  h.up = high;
  return h;
}

const boards = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec3 tint;
out vec3 at, normal, own;
void main() {
  at = place;
  normal = facing;
  own = tint;
  gl_Position = seen * vec4(place, 1.0);
}`,
  frag: `${shared.air}
in vec3 at, normal, own;
out vec4 colour;
void main() {
  vec3 n = normalize(normal);
  float runs = own.r > own.b * 1.6 ? noise(vec2(at.x * 3.0, at.z * 90.0 + at.y * 60.0)) * 0.5 + noise(vec2(at.x * 9.0, at.z * 33.0 + at.y * 41.0)) * 0.5 : fbm(at.xz * 3.0 + at.y * vec2(2.3, 3.1)) * 1.1 + 0.25 * noise(at.xz * 60.0 + at.y * 47.0) - 0.05;
  vec3 c = own * (0.68 + 0.5 * runs) * (skyLight(n) * (n.y < -0.5 ? 0.35 : 0.9) + sunLight * clamp(dot(n, sunWay), 0.0, 1.0));
  colour = toned(hazed(c, at));
}`,
};

const near = {
  vert: `uniform mat4 back;
out vec3 way;
void main() {
  vec2 p = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0;
  way = back[0].xyz * p.x + back[1].xyz * p.y + back[3].xyz;
  gl_Position = vec4(p, 0.995, 1.0);
}`,
  frag: `${shared.air}
uniform float glory, passes, white, gold;
in vec3 way;
out vec4 colour;
float limb(vec2 p, vec2 a, vec2 b, float r) {
  vec2 q = p - a, l = b - a;
  return length(q - l * clamp(dot(q, l) / dot(l, l), 0.0, 1.0)) - r;
}
float sitter(vec2 p) {
  float s = min(limb(p, vec2(0.0), vec2(0.0, -0.03), 0.125), min(limb(p, vec2(-0.13, -0.38), vec2(-0.1, -0.86), 0.17), limb(p, vec2(0.13, -0.38), vec2(0.1, -0.86), 0.17)));
  s = min(s, min(limb(p, vec2(-0.29, -0.36), vec2(-0.36, -0.8), 0.07), limb(p, vec2(0.29, -0.36), vec2(0.36, -0.8), 0.07)));
  return min(s, min(limb(p, vec2(-0.12, -0.95), vec2(-0.14, -1.45), 0.1), limb(p, vec2(0.12, -0.95), vec2(0.14, -1.45), 0.1)));
}
void main() {
  vec3 d = normalize(way), to = -sunWay;
  float facing = dot(d, to), about = atan(d.x, -d.z);
  vec2 drift = vec2(about * 3.0 - passes * 0.05, d.y * 5.0 + passes * 0.012);
  float wisps = fbm(drift + 0.6 * fbm(drift * 2.0 - passes * 0.03)), thick = glory * smoothstep(0.02, -0.16, d.y) * smoothstep(0.12, 0.5, wisps + 0.42 * smoothstep(0.75, 0.97, facing));
  if (white > 0.0) {
    float runs = fbm(vec2(about * 4.0 - passes * 0.35, d.y * 7.0) + 0.7 * wisps);
    colour = vec4(toned((skyMean * 1.1 + skyLight(vec3(0.0, 1.0, 0.0)) * 0.6) * (0.62 + 0.85 * runs)).rgb, white * clamp(0.52 + 0.55 * runs, 0.0, 0.88));
    return;
  }
  if (gold > 0.0) {
    float off = acos(clamp(dot(d, sunWay), -1.0, 1.0)), veil = smoothstep(0.3, 0.62, fbm(vec2(about * 5.0 - passes * 0.06, d.y * 13.0 + passes * 0.01) + 0.7 * wisps)) * smoothstep(0.34, 0.05, off) * smoothstep(-0.05, 0.03, d.y);
    vec3 y = off / (vec3(1.12, 1.0, 0.86) * 0.052), hoop = exp(-(y - 1.55) * (y - 1.55) * 7.0) + 0.45 * exp(-(y - 2.7) * (y - 2.7) * 6.0) + 0.6 * exp(-y * y * 1.1);
    vec3 warm = sunLight * (vec3(1.0, 0.8, 0.5) * 0.16 + hoop * vec3(1.1, 0.8, 0.46) * 0.6) * (0.55 + 0.6 * veil);
    float much_ = gold * clamp(0.13 * veil + dot(hoop, vec3(0.33)) * (0.16 + 0.42 * veil) * smoothstep(0.018, 0.05, off), 0.0, 0.62);
    if (much_ < 0.004) discard;
    colour = vec4(toned(warm + skyMean * 0.25).rgb, much_);
    return;
  }
  if (thick < 0.003) discard;
  vec3 lit = skyMean * 0.95 + sunLight * 0.36;
  lit = mix(lit, vec3(dot(lit, vec3(0.3, 0.5, 0.2))) * vec3(1.03, 1.0, 0.98), 0.6) * (0.86 + 0.3 * wisps);
  float dark = 0.0;
  vec3 ring = vec3(0.0);
  if (facing > 0.8) {
    vec3 side = normalize(cross(vec3(0.0, 1.0, 0.0), to)), up = cross(to, side);
    vec2 p = vec2(dot(d, side), dot(d, up)) / facing * 7.6;
    float all = min(min(sitter(p), sitter(p * 1.04 + vec2(-0.86, 0.05))), limb(p, vec2(-0.55, -0.98), vec2(1.45, -0.98), 0.045)), off = acos(clamp(facing, -1.0, 1.0));
    dark = smoothstep(0.1, -0.07, all) * 0.62 + 0.2 * exp(-max(all, 0.0) * 2.6) * smoothstep(0.35, 0.75, noise(vec2(atan(p.x, p.y) * 9.0, passes * 0.05)));
    vec3 x = off / (vec3(1.0, 0.82, 0.68) * 0.044);
    ring = exp(-(x - 2.05) * (x - 2.05) * 5.0) + 0.4 * exp(-(x - 3.75) * (x - 3.75) * 4.0) + 0.3 * exp(-x * x * 0.8);
  }
  vec3 c = lit * mix(vec3(1.0), vec3(0.36, 0.43, 0.56), dark) + ring * sunLight * 0.2;
  colour = vec4(toned(c).rgb, clamp(thick * mix(0.8, 1.3, smoothstep(0.88, 0.975, facing)), 0.0, mix(0.92, 0.985, smoothstep(0.88, 0.975, facing))));
}`,
};

const Shades = 12, Grown = '2.60';

const Sees = `uniform vec4 sail;
uniform float hoops;
uniform vec3 moonWay;
uniform float silver;
uniform vec4 tower;
vec3 sailed(vec3 seen, vec3 d, float t) {
  if (sail.w <= 0.0 || t > 14000.0) return seen;
  vec2 at = (d.xz * t - sail.xy) / ${Grown}, along = vec2(sin(sail.z), cos(sail.z)), across = vec2(along.y, -along.x);
  float back = -dot(at, along), aside = abs(dot(at, across)), wake = smoothstep(10.0, 40.0, back) * exp(-back / 230.0) * (0.5 * smoothstep(9.0 + back * 0.045, 3.0 + back * 0.03, aside) + 0.5 * smoothstep(9.0, 1.0, abs(aside - 6.0 - back * 0.13)) * (0.6 + 0.8 * grain(at / 90.0)));
  vec2 to = normalize(sail.xy), beside = vec2(to.y, -to.x);
  float far = length(sail.xy), high = (d.y * far / max(length(d.xz), 1e-4) + _WorldSpaceCameraPos.y) / ${Grown}, off = dot(d.xz * far / max(dot(d.xz, to), 1e-4), beside) / ${Grown};
  float cloth = step(3.0, high) * smoothstep(1.0, 0.0, (abs(off - 2.0) - 15.0 * (1.0 - high / 46.0)) / 3.0) * step(high, 46.0), hull = step(abs(off), 17.0) * step(-3.0, high) * step(high, 4.0);
  vec3 lit = _AmbientTop * 0.7 + _SunColor * 0.5;
  seen = mix(seen, lit * 0.75, clamp(wake, 0.0, 0.7) * sail.w);
  seen = mix(seen, vec3(0.05, 0.035, 0.025) * lit, hull * sail.w);
  return mix(seen, lit * vec3(1.05, 1.0, 0.9), cloth * sail.w);
}
vec3 seaSeen(`;

const Opens = `uniform vec4 gap, gapWay;
float roundAt(vec2 p) {
  vec2 q = p - gap.xy;
  return length(vec2(dot(q, gapWay.xy) / gap.z, dot(q, vec2(gapWay.y, -gapWay.x)) / gap.w));
}
float openAt(vec2 p, vec2 bent) {
  vec2 e = p + _WorldSpaceCameraPos.xz + bent;
  return roundAt(p) + 0.7 * grain(e / 5200.0) + 0.34 * grain(e.yx / 1900.0 + 0.4) + 0.1 * grain(e / 800.0);
}
vec4 parted(vec4 c, vec3 d) {
  if (d.y > -0.1) return c;
  float hit = min(farAt(far, uv), (_WorldSpaceCameraPos.y - 2130.0) / -d.y), low = (_WorldSpaceCameraPos.y - 1940.0) / -d.y;
  if (min(roundAt(d.xz * hit), min(roundAt(d.xz * low), roundAt(d.xz * (hit + low) * 0.5))) > gapWay.z + 0.75) return c;
  vec2 w = d.xz * hit + _WorldSpaceCameraPos.xz, bent = 170.0 * vec2(grain(w / 3100.0 + 0.2), grain(w.yx / 3100.0 + 0.7));
  float on = 1.0, first = 0.0, late = fract(52.9829189 * fract(dot(gl_FragCoord.xy, vec2(0.06711056, 0.00583715))));
  vec3 wall = vec3(0.0), own = c.rgb / max(1.0 - c.a, 0.05);
  own = mix(own, vec3(dot(own, vec3(0.3, 0.5, 0.2))), 0.35);
  for (int k = 0; k < 11; k++) {
    float u = k == 0 ? 0.0 : (float(k) - 0.5 + 0.8 * late) / 11.0, t = max(hit, (_WorldSpaceCameraPos.y - mix(2130.0, 1940.0, u)) / -d.y);
    vec2 p = d.xz * (k == 0 ? hit : t), q = normalize(p - gap.xy + 0.01);
    float r = openAt(p, bent) + 0.2 * u * u, closed = smoothstep(gapWay.z - 0.42, gapWay.z + 0.12, r);
    if (k == 0) first = closed;
    float held = k == 0 ? closed : closed * mix(0.13, 0.42, closed), faces = 0.5 - 0.5 * dot(q, normalize(_SunDirection.xz + 1e-4));
    vec3 lit = own * mix(vec3(0.6, 0.72, 0.92), vec3(1.12, 1.05, 0.92), faces) + _SunColor * vec3(0.34, 0.25, 0.14) * smoothstep(0.35, 1.0, faces) * smoothstep(0.15, 0.7, u) * (1.0 - closed * 0.5);
    wall += on * held * (k == 0 ? own : lit);
    on *= 1.0 - held;
  }
  float cover = (1.0 - on) * (1.0 - c.a);
  return vec4(wall / max(1.0 - on, 1e-3) * cover, 1.0 - cover);
}
`;

const Rounds = `vec4 rounded(vec4 c) {
  vec2 texel = 1.0 / vec2(textureSize(clouds, 0));
  vec4 all = c;
  float least = c.a, most = c.a;
  for (int k = 1; k < 17; k++) {
    float turn = float(k) * 2.4;
    vec4 o = held(uv + texel * 1.15 * sqrt(float(k)) * vec2(cos(turn), sin(turn)));
    all += o;
    least = min(least, o.a);
    most = max(most, o.a);
  }
  return mix(c, all / 17.0, smoothstep(0.08, 0.4, most - least));
}
`;

export const rounding = (text) => {
  const main = 'void main() {', made = 'softened(), come)';
  if (!text.includes(main) || !text.includes(made)) throw new Error('the clouds come another way now');
  return text.replace(made, 'heaped(rounded(softened())), come)').replace(main, Rounds + Heaped + main);
};

export const parting = (text) => {
  const made = withSail(text), reads = 'vec4 c = texture(clouds, uv);', main = 'void main() {';
  if (!made.includes(reads)) throw new Error('the clouds\' layer reads its clouds another way now');
  const ends = 'return mix(haze, seen, exp(-t / 26000.0));';
  return made.replace(ends, 'return mix(dot(haze, vec3(0.3, 0.5, 0.2)) * vec3(0.5, 0.78, 1.12), seen * vec3(1.0, 1.35, 1.5), exp(-t / 34000.0));').replace(reads, `${reads}\n  c = parted(c, d);`).replace(main, Opens + main);
};

const Heaped = `uniform vec4 heap, eyeHigh;
uniform vec3 _CloudViewRight, _CloudViewUp, _CloudViewForward;
uniform vec2 _CloudViewTan;
vec4 heaped(vec4 c) {
  if ((heap.w >= 1.0 && eyeHigh.y <= 0.0) || heap.x * heap.x + heap.y * heap.y < 0.5) return c;
  vec2 n = uv * 2.0 - 1.0;
  vec3 d = normalize(_CloudViewForward + n.x * _CloudViewTan.x * _CloudViewRight + n.y * _CloudViewTan.y * _CloudViewUp);
  float high = d.y + sqrt(1e-6 * max(eyeHigh.x, 0.0)), within_ = smoothstep(heap.z - 0.03, heap.z, dot(normalize(d.xz), heap.xy)), foot = eyeHigh.y * within_ * smoothstep(-0.034, -0.02, high) * smoothstep(0.008, -0.001, high);
  if (foot > 0.0) c = mix(c, held(uv - vec2(0.0, 0.021 / _CloudViewTan.y)), foot);
  float stands = within_ * smoothstep(-0.002, 0.006, high), kept = mix(1.0, heap.w, stands);
  return vec4(c.rgb * kept, 1.0 - (1.0 - c.a) * kept);
}
`;

const Bladed = `uniform vec4 blades[${Shades}];
float bladed(vec3 p) {
  float shut = 0.0;
  vec3 s = _SunDirection;
  if (s.y < 0.004) return 0.0;
  float flat_ = length(s.xz);
  vec2 w = s.xz / flat_;
  for (int k = 0; k < ${Shades}; k++) {
    vec2 to = blades[k].xy - p.xz;
    float along = dot(to, w), high = p.y + along * s.y / flat_, over = blades[k].z - high, wide = blades[k].w * (0.35 + 0.0034 * clamp(over, 0.0, 700.0)) * (1.0 + 0.22 * sin(high * 0.021 + float(k) * 2.0)), off = abs(dot(to, vec2(w.y, -w.x)) + 0.12 * blades[k].w * sin(high * 0.013 + float(k))), soft = 9.0 + 0.0052 * along;
    shut = max(shut, step(0.0, along) * smoothstep(-soft, soft, wide - off) * smoothstep(-soft, 30.0 + soft, over));
  }
  return shut;
}
`;

export const withSail = (text) => {
  const from = 'vec3 seaSeen(', ends = 'return mix(haze, seen, exp(-t / 26000.0));';
  if (!text.includes(from) || !text.includes(ends)) throw new Error('the clouds\' layer draws its sea another way now');
  const twice = 'if (rim > 0.0) seen = mix(seen, texture(sky, uv + vec2(0.0, 0.05 / _CloudViewTan.y)).rgb, rim * ';
  if (!text.includes(twice)) throw new Error('the clouds\' layer lays its far edge another way now');
  const own = 'c.rgb *= 1.0 + paler;';
  if (!text.includes(own)) throw new Error('the clouds\' layer makes them paler another way now');
  const dark = 'c.rgb = c.rgb * mix(vec3(1.0), vec3(0.78, 0.9, 1.12), 1.0 - shade) * shade;', edge = 'soft = 25.0 + 0.0047 * u;';
  if (!text.includes(dark) || !text.includes(edge)) throw new Error('the mountain\'s shadow is laid another way now');
  const blue = 'c.rgb = mix(c.rgb, dot(c.rgb, vec3(0.3, 0.5, 0.2)) * vec3(0.4, 0.56, 0.95) + thick * _AmbientTop * vec3(0.1, 0.16, 0.3), (1.0 - shade) / 0.72 * 0.88);';
  const shade = 'float shade = shadowed(p);';
  if (!text.includes(shade)) throw new Error('the mountain\'s shadow is asked another way now');
  const first = 'float thick = 1.0 - c.a,';
  if (!text.includes(first)) throw new Error('the clouds\' layer reads its clouds another way now');
  const hoop = 'if (away < 0.16) c.rgb += thick * ringed(away) * ';
  if (!text.includes(hoop)) throw new Error('the ring is laid another way now');
  const lit = 'min(t, 60000.0) - length(to)';
  if (!text.includes(lit)) throw new Error('the clouds\' layer lights a flash another way now');
  const shines = 'float off = acos(clamp(dot(d, _SunDirection), -1.0, 1.0));\n  seen *= 1.0 + 1.6 * exp(-off * 26.0) + 0.45 * exp(-off * 7.0);\n  ';
  return text.replace(hoop, `${hoop}hoops * `).replace(shade, 'float shade = min(shadowed(p), 1.0 - 0.72 * bladed(p));').replace('float shadowed(vec3 p) {', `${Bladed}float shadowed(vec3 p) {`).replace(first, shines + first).replace(lit, 'min(t, length(to)) - length(to)').replace(dark, blue).replace(edge, 'soft = 60.0 + 0.026 * u;').replace(own, `${own}\n    c.rgb = mix(c.rgb, dot(c.rgb, vec3(0.3, 0.5, 0.2)) * mix(vec3(0.94, 1.0, 1.14), vec3(0.72, 0.96, 1.6), clamp(silver * 2.0 - 1.0, 0.0, 1.0)), silver);`).replace(twice, 'vec3 above = normalize(look + 0.1 * _CloudViewUp);\n  float discs = 1.0 - smoothstep(0.05, 0.1, acos(clamp(max(dot(above, _SunDirection), dot(above, moonWay)), -1.0, 1.0)));\n  vec2 beside = vec2(uv.x > 0.5 ? -0.12 : 0.12, 0.05) / _CloudViewTan;\n  if (rim > 0.0) seen = mix(seen, mix(texture(sky, uv + vec2(0.0, 0.05 / _CloudViewTan.y)).rgb, texture(sky, uv + beside).rgb, discs), (1.0 - smoothstep(0.2, 0.8, thick) * smoothstep(26000.0, 18000.0, t) * min(tower.w, 1.0) * smoothstep(tower.z, tower.z + 0.012, dot(normalize(d.xz), tower.xy)) * max(tower.w - 1.0, smoothstep(0.012, 0.04, d.y + dip))) * rim * ').replace(from, Sees).replace(ends, `seen = sailed(seen, d, t);\n  ${ends}`);
};

function benchMade(floor) {
  const out = [], [x0, z0] = [0, 2].map((k) => (Bench.eye[k] + Bench.beside[k]) / 2), along = Math.atan2(Bench.eye[2] - Bench.beside[2], Bench.eye[0] - Bench.beside[0]), spun = ([p, q, r], a) => [p * Math.cos(a) + r * Math.sin(a), q, r * Math.cos(a) - p * Math.sin(a)];
  const box = ([x, y, z], half, turn, tint) => {
    const put = (n, a, b) => {
      for (const [i, j] of [[-1, -1], [1, -1], [1, 1], [-1, -1], [1, 1], [-1, 1]]) {
        const at = spun(spun(n.map((v, k) => (v + a[k] * i + b[k] * j) * half[k]), turn).map((v, k) => v + [x, y, z][k]), -along);
        out.push(at[0] + x0, at[1] + floor, at[2] + z0, ...spun(n, turn - along), ...tint);
      }
    };
    for (const e of [-1, 1]) {
      put([e, 0, 0], [0, 1, 0], [0, 0, 1]);
      put([0, e, 0], [1, 0, 0], [0, 0, 1]);
      put([0, 0, e], [1, 0, 0], [0, 1, 0]);
    }
  };
  box([0, Bench.high - 0.035, -0.1], [1.25, 0.035, 0.095], 0.01, [0.2, 0.135, 0.085]);
  box([0.03, Bench.high - 0.04, 0.11], [1.21, 0.035, 0.1], -0.008, [0.17, 0.115, 0.075]);
  for (const e of [-0.86, 0.9]) box([e, 0.18, 0], [0.17, 0.2, 0.18], 0.2 * e, [0.24, 0.21, 0.17]);
  for (const [x, z, w, d, turn, down] of [[-0.8, -0.22, 0.62, 0.66, 0.05, 0], [0.5, -0.2, 0.68, 0.7, -0.04, 0.012], [-0.15, 0.62, 1.1, 0.34, 0.03, 0.03]]) box([x, -0.5 - down, z], [w, 0.5, d], turn, [0.25, 0.22, 0.175]);
  return new Float32Array(out);
}

export class Day {
  constructor({ number, second = 0, words }) {
    Object.assign(this, { number, s: second, words, sits: false, begun: false, turn: [0, 0], turnedAt: -99, clock: 0, spoke: new Set(), rest: null, held: null, plan: dayAt(number, second) });
  }

  async gathers(gl) {
    await ahead(gl, [boards, near, ...needleSources, ...companySources]);
    this.needles = new Needles(gl, [Bench.eye[0], Bench.floor + 1.2, Bench.eye[2]]);
    await this.needles.makes();
  }

  joins({ mountain, piece, folk, data }) {
    const { drawn, town } = piece, { gl } = drawn, floor = Bench.floor;
    Object.assign(this, { mountain, piece, gl, floor, data, boards: linked(gl, program(gl, boards)), near: linked(gl, program(gl, near)), empty: gl.createVertexArray(), hours: { ...town.facts.hours } });
    const made = benchMade(floor), vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, made, gl.STATIC_DRAW);
    for (const k of [0, 1, 2]) {
      gl.enableVertexAttribArray(k);
      gl.vertexAttribPointer(k, 3, gl.FLOAT, false, 36, k * 12);
    }
    gl.bindVertexArray(null);
    this.bench = { vao, n: made.length / 9, draw: (all, counted) => this.benched(all, counted) };
    const last = drawn.lastOf.bind(drawn);
    drawn.lastOf = (eye, seen) => Math.max(last(eye, seen), NeedlesReach);
    for (const p of mountain.pieces) this.tells(p);
    this.seats(folk);
    const bank = mountain.bank.bind(mountain);
    mountain.bank = (eye) => (this.leads && this.plan.white > 0 ? { grey: this.plan.white, gold: 0.92 } : bank(eye));
    const { way } = mountain, casts = way.casts_.bind(way);
    way.casts_ = (all, counted) => {
      casts(all, counted);
      this.needles.pours(all, counted, { much: this.leads ? (this.dark ? 0.021 : this.plan.pours) : 0, dims: 1, cloudTop: this.cloudTop, mist: this.piece.drawn.crown.mist });
      if (this.leads) {
        this.company.draw(all, counted, this.dark);
        this.company.glows(all, counted);
        this.glories(all, counted);
      }
    };
  }

  tells(piece) {
    piece.town.facts.hours = { ...piece.town.facts.hours, told: () => (this.leads ? this.look : null) };
    if (piece.drawn.crown) piece.drawn.crown.risesTo = () => (this.leads ? this.plan.fog : null);
  }

  seats(folk) {
    const grown = folk.looks.map((l, i) => [l, i]).filter(([l]) => !l.child), [look, i] = grown[Math.floor(own(this.number, 40) * grown.length)], { cloths, trims } = this.piece.town.facts, at = [Bench.beside[0], this.floor, Bench.beside[2]];
    this.beside = new Villager(folk, { k: 1, n: 700 + this.number, l: i, at, t: Bench.faces }, 0, null, cloths, trims);
    this.folk = folk;
    const f = this.beside.figure;
    f.does('hands in the lap, on a seat', 0, Bench.high);
    Object.assign(f, { hat: false, at, yaw: Bench.faces + 0.1, share: 1, build_: look.build });
    this.figure = f;
    const { way } = this.mountain, { gl } = this;
    this.company = new Company(gl, { folk, facts: this.piece.town.facts, number: this.number, before: this.company, flier: (kite, all, counted) => way.flies.call({ gl, said: { kites: [kite] }, kites: way.kites, strings: way.strings, kite: way.kite, string: way.string }, all, all.eye, counted) });
  }

  get figures() {
    return [this.figure, ...(this.leads ? (this.company.figures ?? []) : [])];
  }

  get leads() {
    return this.sits || !!this.stopped;
  }

  get gone() {
    return this.s % Long;
  }

  sit() {
    this.dark = !this.mountain.heaven?.stands;
    if (this.dark && this.mountain.heaven) Object.assign(this.mountain.heaven, { unseen: false, much: 0 });
    Object.assign(this, { sits: true, stopped: false, turn: [0, 0], rest: gazeAt(this.gone) });
  }

  rises() {
    Object.assign(this, { sits: false, stopped: true });
    return this.eye(0);
  }

  frees() {
    this.stopped = false;
  }

  turns(dx, dy, now) {
    this.turn = [clamp(this.turn[0] + dx, -NeckSide, NeckSide), clamp(this.turn[1] + dy, -NeckDown, NeckUp)];
    this.turnedAt = now;
  }

  step(dt, now) {
    this.waited = this.dark && this.sits ? (this.waited ?? 0) + dt : 0;
    if (this.dark && (this.mountain.heaven?.stands || this.waited > LongestDark)) this.dark = false;
    if (this.sits && !this.dark) {
      const was = this.gone;
      this.s += dt;
      if (this.gone < was) {
        this.number++;
        this.spoke.clear();
        this.seats(this.folk);
      }
    }
    this.plan = dayAt(this.number, this.gone);
    const clouds = this.mountain.heaven?.clouds, moon = clouds?.file ? this.page(clouds.at(((this.plan.hour % 24) + 24) % 24)._MoonDir) : [0.5, 0.5, -0.7];
    this.look = lookAt(this.hours, this.plan.sun, moon, this.plan.hour < 12 || this.plan.hour > 24);
    this.silver = (1 - soft(-24, -14, highOf(this.plan.sun))) * soft(12, 30, highOf(moon)) * soft(306, 326, this.gone);
    if (this.mountain.heaven) this.leadsThe(this.mountain.heaven);
    if (this.sits) this.speaks(now);
    this.moves(dt, now);
    this.company.steps(this.number, this.gone, this.sits ? dt : 0);
    this.hears(now);
  }

  page([x, y, z]) {
    const s = Math.sin(Turn), c = Math.cos(Turn);
    return [x * c - z * s, y, z * c + x * s];
  }

  leadsThe(heaven) {
    const { clouds } = heaven, at = (from, away) => clouds.turnedBy(Turn, [Math.sin(from) * away, 0, Math.cos(from) * away]);
    heaven.led = this.leads ? () => ({ hour: this.plan.hour, turn: Turn }) : null;
    heaven.clock = this.leads ? () => this.plan.clouds : null;
    clouds.paler = this.leads ? 1.2 * this.silver - 0.3 * soft(22, 48, highOf(this.plan.sun)) : 0;
    clouds.opens = () => this.leads && (this.dark || this.plan.hole.much > 0);
    clouds.leads = !this.leads ? null : (from) => {
      const { storm, hole, sail } = this.plan, s = at(storm.from, storm.away), h = at(hole.from, hole.away), b = at(sail.from, sail.away), [wx, , wz] = at(hole.from, 1);
      clouds.stormAt = [from[0] + s[0], from[2] + s[2]];
      Object.assign(clouds, { flashesOf: storm.flashes, flashClock: this.number * 400 + this.plan.s, flashMuch: 0.95 });
      clouds.tells = { eyeHigh: [from[1], this.gone < 205 ? 1 : 0, 0, 0], heap: [s[0] / storm.away, s[2] / storm.away, Math.cos(Math.atan((2.1 * storm.wide + 1500) / storm.away)), storm.shown], hoops: [soft(0.5, 5, highOf(this.plan.sun))], blades: this.bladesNow((v) => clouds.turnedBy(Turn, v)), silver: [Math.max(0.5 * (this.silver ?? 0), 0.86 * this.plan.blue)], sail: [b[0], b[2], sail.heads + Turn, sail.much], gap: [h[0], h[2], hole.long, hole.wide], gapWay: [wx, wz, hole.much, 0], tower: [s[0] / storm.away, s[2] / storm.away, Math.cos(Math.atan((1.12 * storm.wide) / storm.away) + 0.02), this.gone > 200 ? storm.shown * (1 + soft(282, 290, this.gone)) : 0], moonWay: clouds.at(((this.plan.hour % 24) + 24) % 24)._MoonDir.slice(0, 3) };
      return { _StormAfar: [from[0] + s[0], from[2] + s[2], storm.wide, storm.much, ...Array(12).fill(0)] };
    };
    if (!this.leads) Object.assign(clouds, { stormAt: null, flashesOf: null, flashClock: null, flashMuch: null, tells: null });
  }

  eye(dt) {
    const [yaw, pitch] = gazeAt(this.gone), breath = Math.sin(this.clock * 1.35) * 0.004;
    this.clock += dt;
    if (this.clock - this.turnedAt > LetsGo) this.turn = this.turn.map((v) => v * Math.exp(-dt / 1.5));
    const side = clamp(turned(Bench.faces, yaw) + this.turn[0], -NeckSide - 0.2, NeckSide + 0.3), way = [Bench.faces + side, clamp(pitch + this.turn[1], -NeckDown - 0.2, NeckUp)], s = Math.sin(way[0]), c = Math.cos(way[0]);
    return { eye: [Bench.eye[0] + s * 0.09, this.floor + Bench.high + EyeOver + breath, Bench.eye[2] + c * 0.09], way: wayOf(way[1], way[0]), yaw: way[0], pitch: way[1] };
  }

  moves(dt) {
    const f = this.figure, [yaw, pitch] = looksAt(this.gone), breath = (k, much) => much * Math.sin(this.clock * k), to = this.greets > 0 || (this.plan.white > 0.75 && this.gone > 189 && this.gone < 194) ? [Math.PI / 2 - 0.2, 0.02] : [yaw, pitch];
    this.greets = Math.max(0, (this.greets ?? 0) - dt);
    f.time += dt;
    f.share = Math.min(1, f.share + dt / 0.9);
    const by = 1 - Math.exp(-dt * 1.6);
    f.headYaw += (clamp(turned(f.yaw, to[0]) + breath(0.31, 0.03), -1.2, 1.2) - f.headYaw) * by;
    f.headPitch += (clamp(to[1] + breath(0.43, 0.02), -0.5, 0.4) - f.headPitch) * by;
    const act = this.talks > 0 ? 'talking, on a seat' : this.plan.white > 0.5 ? 'hands on the knees, on a seat' : this.gone > 140 && this.gone < 172 ? 'a cup in the hand, on a seat' : 'hands in the lap, on a seat';
    if (this.folk.act[act]) f.does(act, f.time, Bench.high);
    this.talks = Math.max(0, (this.talks ?? 0) - dt);
  }

  speaks() {
    for (const [k, said] of saidOn(this.number).entries()) {
      if (this.spoke.has(k) || this.gone < said.at || this.gone > said.at + 6) continue;
      this.spoke.add(k);
      this.greets = 2.4;
      const { murmur } = this.data, made = beatsOf(said.text, murmur, 0, this.number * 3 + k), voice = new Hummed(made.beats, { build: this.figure.build % 10, seed: 700 + this.number });
      voice.run();
      this.talks = made.seconds;
      this.says(said.text, Math.max(4.5, made.seconds + 2.2));
      this.plays(voice.data, [Bench.beside[0], this.floor + 1.25, Bench.beside[2]], 0.85, Rate);
    }
  }

  says(text, seconds) {
    this.words.said.textContent = text;
    this.words.said.classList.toggle('on', this.words.on());
    clearTimeout(this.words.waits);
    this.words.waits = setTimeout(() => this.words.said.classList.remove('on'), seconds * 1000);
  }

  plays(data, at, loud, rate) {
    const { context: c, ears } = window.townSound ?? {};
    if (!c || c.state !== 'running') return;
    const b = c.createBuffer(1, data.length, rate), source = c.createBufferSource(), gain = c.createGain(), turns = c.createPanner(), dulls = c.createBiquadFilter();
    b.copyToChannel(data, 0);
    source.buffer = b;
    gain.gain.value = loud;
    dulls.type = 'lowpass';
    dulls.frequency.value = loud < 0.3 ? 2600 : 9000;
    Object.assign(turns, { panningModel: 'HRTF', rolloffFactor: 0 });
    for (const [k, v] of [['positionX', at[0]], ['positionY', at[1]], ['positionZ', -at[2]]]) turns[k].value = v;
    source.connect(dulls).connect(gain).connect(turns).connect(ears?.all ?? c.destination);
    source.start();
  }

  hears() {
    const ears = window.townSound?.ears, { context } = window.townSound ?? {};
    if (!ears || context.state !== 'running') return;
    ears.all.gain.setTargetAtTime(ears.hushed ? 0 : 1 - 0.72 * (this.leads ? this.plan.white : 0), context.currentTime, 0.4);
  }

  get cloudTop() {
    return CloudsTop - (this.mountain.heaven?.lift ?? 1830) - this.mountain.at(this.piece)[1];
  }

  bladesNow(turnedBy) {
    const { eye } = this.eye(0), over = this.mountain.at(this.piece)[1] + this.mountain.heaven.lift + SeaUnder + FromTown[1];
    return Spires.map((s, k) => [s, k]).filter(([s]) => s[2] > 2280).slice(0, 16).sort((a, b) => b[0][2] * b[0][3] - a[0][2] * a[0][3]).slice(0, Shades).flatMap(([[x, z, top, round, fin]]) => {
      const [a, , b] = turnedBy([x + FromTown[0] - eye[0], 0, z + FromTown[2] - eye[2]]);
      return [a, b, top + over, round * (0.6 + 0.3 * fin)];
    });
  }

  benched(all, counted) {
    const { gl } = this;
    this.needles.draw(all, counted, { cloudTop: this.cloudTop, dims: 1 });
    gl.useProgram(this.boards.p);
    gl.disable(gl.CULL_FACE);
    told(gl, this.boards, all);
    gl.bindVertexArray(this.bench.vao);
    gl.drawArrays(gl.TRIANGLES, 0, this.bench.n);
    gl.bindVertexArray(null);
    counted.draws++;
  }

  glories(all, counted) {
    if (!this.dark && this.plan.glory <= 0 && this.plan.white <= 0 && this.plan.gold <= 0) return;
    const { gl } = this;
    gl.useProgram(this.near.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    told(gl, this.near, { ...all, glory: this.plan.glory, white: this.plan.white, gold: this.plan.gold, passes: this.plan.s });
    gl.bindVertexArray(this.empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    if (this.plan.white > 0) {
      gl.disable(gl.DEPTH_TEST);
      told(gl, this.near, { white: 0.6 * this.plan.white });
      gl.drawArrays(gl.TRIANGLES, 0, 3);
      gl.enable(gl.DEPTH_TEST);
    }
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
  }
}
