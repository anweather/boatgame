float lerp(float a, float b, float t) { return mix(a, b, t); }
vec2 lerp(vec2 a, vec2 b, float t) { return mix(a, b, t); }
vec2 lerp(vec2 a, vec2 b, vec2 t) { return mix(a, b, t); }
vec2 lerp(float a, float b, vec2 t) { return mix(vec2(a), vec2(b), t); }
vec2 lerp(float a, vec2 b, float t) { return mix(vec2(a), b, t); }
vec2 lerp(vec2 a, float b, float t) { return mix(a, vec2(b), t); }
vec3 lerp(vec3 a, vec3 b, float t) { return mix(a, b, t); }
vec3 lerp(vec3 a, vec3 b, vec3 t) { return mix(a, b, t); }
vec3 lerp(float a, float b, vec3 t) { return mix(vec3(a), vec3(b), t); }
vec3 lerp(float a, vec3 b, float t) { return mix(vec3(a), b, t); }
vec3 lerp(vec3 a, float b, float t) { return mix(a, vec3(b), t); }
vec4 lerp(vec4 a, vec4 b, float t) { return mix(a, b, t); }
vec4 lerp(vec4 a, vec4 b, vec4 t) { return mix(a, b, t); }
vec4 lerp(float a, float b, vec4 t) { return mix(vec4(a), vec4(b), t); }
vec4 lerp(float a, vec4 b, float t) { return mix(vec4(a), b, t); }
vec4 lerp(vec4 a, float b, float t) { return mix(a, vec4(b), t); }
float dot_(vec2 a, vec2 b) { return dot(a, b); }
float dot_(vec2 a, float b) { return dot(a, vec2(b)); }
float dot_(float a, vec2 b) { return dot(vec2(a), b); }
float dot_(vec3 a, vec3 b) { return dot(a, b); }
float dot_(vec3 a, float b) { return dot(a, vec3(b)); }
float dot_(float a, vec3 b) { return dot(vec3(a), b); }
float dot_(vec4 a, vec4 b) { return dot(a, b); }
float dot_(vec4 a, float b) { return dot(a, vec4(b)); }
float dot_(float a, vec4 b) { return dot(vec4(a), b); }
#define AIR_LOOKS
#define _MAIN_LIGHT_SHADOWS_CASCADE 1
#define PEAK_CLOUD
struct Varyings { vec4 positionCS; vec4 run; vec4 more; vec3 world; vec4 place; vec2 froth;
vec3 cloud; vec3 clear; vec4 sky;
};


float Hash(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot_(p, p.yx + 33.33); return fract((p.x + p.y) * p.y); }
float Noise(vec2 p)
{
vec2 i = floor(p), f = fract(p);
f = f * f * (3.0 - 2.0 * f);
return lerp(lerp(Hash(i), Hash(i + vec2(1, 0)), f.x), lerp(Hash(i + vec2(0, 1)), Hash(i + 1.0), f.x), f.y);
}
vec3 NoiseLeans(vec2 p, vec2 scale)
{
p *= scale;
vec2 i = floor(p), f = fract(p), u = f * f * (3.0 - 2.0 * f), du = 6.0 * f * (1.0 - f);
float a = Hash(i), b = Hash(i + vec2(1, 0)), c = Hash(i + vec2(0, 1)), d = Hash(i + 1.0);
float x = b - a, y = c - a, xy = a - b - c + d;
return vec3(a + x * u.x + y * u.y + xy * u.x * u.y, du * vec2(x + xy * u.y, y + xy * u.x) * scale);
}
float Heaves(vec2 p, float churn, float deep)
{
vec2 q = p * 0.9;
return saturate(deep * 4.0) * churn * churn * (0.17 * Noise(q + _RiverClock * vec2(1.1, -0.7)) + 0.12 * Noise(q * 2.1 - _RiverClock * 1.7) - 0.08);
}
vec2 Hash2(vec2 p) { vec3 r = fract(p.xyx * vec3(0.1031, 0.1030, 0.0973)); r += dot_(r, r.yzx + 33.33); return fract((r.xx + r.yz) * r.zy); }
vec2 Bubble(vec2 q)
{
vec2 base = floor(q);
float near = 8.0, second = 8.0;
for (int k = 0; k < 9; k++)
{
vec2 c = base + vec2(k % 3 - 1, k / 3 - 1);
vec2 d = q - c - 0.5 - 0.7 * (Hash2(c + 3.7) - 0.5);
float far = dot_(d, d);
second = min(second, max(far, near));
near = min(near, far);
}
return vec2(sqrt(near), sqrt(second) - sqrt(near));
}
float Froth(vec2 q, float thick)
{
vec2 big = Bubble(q * 7.0), small = Bubble(q * 19.0 + 5.0);
float film = smoothstep(0.34, 0.06, big.y) * 0.55 + smoothstep(0.4, 0.05, small.y) * 0.45;
return saturate(film * (0.35 + 0.9 * thick) + smoothstep(0.45, 1.0, thick) * (0.55 + 0.45 * smoothstep(0.5, 0.1, small.x)));
}
float Ribs(vec2 q)
{
vec2 along = q + 0.42 * vec2(Noise(q * 0.55), Noise(q * 0.55 + 9.0));
float run = dot_(along, vec2(0.83, 0.56)) * 8.2 + 0.7 * Noise(q * 2.3);
float t = fract(run);
return smoothstep(0.0, 0.7, t) * smoothstep(1.0, 0.72, t);
}
#ifndef BOAT_TORN_FALL
#define BOAT_TORN_FALL
const float TornWhole = 24.0, TornPlain = 37.0, TornLeast = 0.012;
float TornNoise(vec2 p)
{
vec2 i = floor(p), f = p - i;
f = f * f * (3.0 - 2.0 * f);
vec2 x = vec2(i.x, i.x + 1.0) * 0.7548777, y = vec2(i.y, i.y + 1.0) * 0.5698403;
vec4 h = fract(x.xyxy + y.xxyy);
h *= h + 33.33;
h = fract(h * (h + h));
vec2 across = lerp(h.xz, h.yw, f.x);
return lerp(across.x, across.y, f.y);
}
float TornNear(vec3 p) { return smoothstep(TornPlain, TornWhole, distance(p, _WorldSpaceCameraPos)); }
vec3 TornPuff(vec3 centre, vec4 run, vec4 way, out float age)
{
age = fract(_RiverClock * (0.2 + 0.08 * run.z) + run.z * 7.3);
float size = way.w * (0.65 + 0.85 * age) * TornNear(centre);
centre += vec3(way.x, 0.0, way.y) * (0.7 * age) + vec3(0.0, way.w * (0.25 + 0.7 * age), 0.0);
return centre + UNITY_MATRIX_V[0].xyz * (run.x * size * 1.3) + UNITY_MATRIX_V[1].xyz * (run.y * size);
}
vec4 TornMist(Varyings i, vec3 sky, vec3 sunlight)
{
vec2 q = i.run.xy;
float age = i.more.w, round_ = saturate(1.0 - dot_(q, q));
if (round_ <= 0.0) return vec4(0.0);
float clump = TornNoise(q * 1.7 + i.run.z * 53.0 + vec2(0.0, -_RiverClock * 0.4));
float a = round_ * round_ * (0.35 + 0.9 * clump) * saturate(4.0 * age * (1.0 - age)) * lerp(0.24, 0.52, i.froth.x);
return vec4((1.35 * sky + sunlight * 0.22) * a, a);
}
vec4 TornWater(Varyings i)
{
vec3 sky = i.sky.rgb;
Light light = GetMainLight();
if (i.run.w > 1.0) return TornMist(i, sky, light.color);
float hangs = i.run.x, x = i.more.x, down = i.more.y, edge = i.more.z, struck = i.more.w, power = i.froth.x, let = _RiverClock - i.run.y;
float broad = fwidth(x), late = fwidth(i.run.y);
float fine = saturate(1.3 - max(broad * 12.0, late * 8.0)) * i.sky.w, finest = saturate(1.3 - max(broad * 32.0, late * 19.0)) * i.sky.w;
if (edge < -0.06 - 0.24 * fine) return vec4(0.0);
float fallen = smoothstep(0.05, lerp(0.7, 1.4, power), down), low = saturate(down * 0.22);
float sways = TornNoise(vec2(x * 1.9, let * 2.4)) - 0.5;
x += sways * (0.12 + 0.3 * low);
float threads = 0.0, beads = 0.0, drops = 0.0;
if (fine > 0.0) threads = (TornNoise(vec2(x * 8.3, let * 4.2)) - 0.5) * fine;
if (fine > 0.0) beads = (TornNoise(vec2(x * 25.0 + threads * 2.5, let * 9.0)) - 0.5) * fine;
if (finest > 0.0) drops = (TornNoise(vec2(x * 63.0 + beads * 2.0, let * 21.0)) - 0.5) * finest;
float field = hangs * 0.86 + fallen * (sways * 0.45 + threads * 0.75 + beads * (0.55 + 0.35 * low) + drops * 0.6) - 0.12 * struck;
float gap = lerp(-0.6, lerp(0.5, 0.42, power), fallen), body = smoothstep(gap, gap + lerp(0.6, 0.42, fallen), field);
float torn = edge + fallen * (threads * 0.35 + beads * 0.3), sides = smoothstep(-0.06, 0.16, torn);
float loose = smoothstep(0.2, 0.32, drops + 0.3 * threads) * smoothstep(0.1, 0.7, down) * (1.0 - body * sides) * smoothstep(-0.3, -0.05, edge) * 0.8;
float white = saturate(fallen * (0.12 + 1.05 * smoothstep(gap + 0.04, gap + 0.5, field)) + 0.4 * struck * body);
float veil = lerp(0.36, 0.08 + 0.12 * low + 0.22 * struck, fallen), over = saturate(i.run.y * 3.0 + 1.1);
float a = saturate(sides * max(veil, body * lerp(0.42, 0.94, white)) + loose) * over;
if (a < TornLeast) return vec4(0.0);
vec3 sun = normalize(_SunDirection.xyz), view = normalize(i.world - _WorldSpaceCameraPos);
vec3 sunlight = light.color * GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation;
vec3 n = normalize(vec3(i.place.z, 0.9 * (1.0 - fallen) + 0.15, i.place.w) + vec3(i.place.w, 0.0, -i.place.z) * (threads * 1.4 - i.froth.y * 0.8));
float faces = dot_(n, view);
n = faces > 0.0 ? -n : n;
float through = pow(saturate(dot_(view, sun)), 5.0);
vec3 c = vec3(0.86, 0.9, 0.91) * (sky * (0.68 + 0.7 * threads + 0.6 * beads + 0.5 * drops + 0.12 * hangs) + sunlight * (0.24 + 0.4 * saturate(dot_(n, sun)) + 0.35 * threads + 0.45 * beads + 0.4 * drops));
if (white < 0.97)
{
vec3 thrown = reflect(view, n);
float bright = 1.0 - abs(faces), fresnel = 0.04 + 0.7 * bright * bright * bright * bright;
vec3 glass = vec3(0.05, 0.09, 0.08) * (sky + sunlight * 0.5) + SampleSH(thrown) * fresnel + sunlight * (pow(saturate(dot_(thrown, sun)), 60.0) * 0.6);
c = lerp(glass, c, saturate(white + loose));
}
c += sunlight * (through * (0.9 - 0.45 * body));
return vec4(c * a, a);
}
#endif
struct Flow { float share, first, second; };
Flow FlowNow()
{
Flow f;
float turn = _RiverClock * 0.42;
f.first = fract(turn);
f.second = fract(turn + 0.5);
f.share = abs(f.first * 2.0 - 1.0);
return f;
}
const vec3 Finest = vec3(1.0, 0.8, 0.8);
vec3 Running(vec2 p)
{
vec3 long_ = NoiseLeans(p, vec2(1.7, 0.75)), short_ = NoiseLeans(p + vec2(7.0 / 4.1, 7.0 / 1.9), vec2(4.1, 1.9));
return long_ * 0.5 + short_ * 0.32 + NoiseLeans(p + vec2(3.0 / 9.0, 3.0 / 5.2), vec2(9.0, 5.2)) * Finest * 0.18;
}
vec3 Lapping(vec2 still)
{
float t = _RiverClock;
return NoiseLeans(still + t * (0.17 / 0.9), vec2(0.9)) * 0.5 + NoiseLeans(still - t * (0.29 / 2.3), vec2(2.3)) * 0.3 + NoiseLeans(still + t * (0.6 / 5.6), vec2(5.6)) * Finest * 0.2;
}
vec4 Frag(Varyings i)
{
vec4 fallen = TornWater(i);
if (fallen.a < 0.004) return vec4(0.0);
return vec4(vec3(AiredByAt(i.cloud + i.clear * i.clear * fallen.rgb / fallen.a, i.world)), fallen.a);
}