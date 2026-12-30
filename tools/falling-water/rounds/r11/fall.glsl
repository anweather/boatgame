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


const float TornWhole = 24.0, TornPlain = 37.0, TornLeast = 0.012, TornLives = 0.42, TornSpeed = 1.25, TornSmall = 1.53, TornPull = 0.8;
const float2x2 TornTurned = float2x2(0.55, 0.27, -0.27, 0.55);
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
float clump = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, q * 0.13 + i.run.z * 5.3 + vec2(0.0, -_RiverClock * 0.03), 4.0).r;
float a = round_ * round_ * (0.35 + 0.9 * clump) * saturate(4.0 * age * (1.0 - age)) * lerp(0.24, 0.52, i.froth.x);
return vec4((dot_(sky, vec3(0.35, 0.45, 0.2)) * vec3(1.1, 1.08, 1.02) + sunlight * 0.16) * a, a);
}
float TornPath(float since)
{
float q = max(since, 0.0);
return TornSpeed * since + 4.905 * q * q;
}
vec4 TornWater(Varyings i)
{
vec3 sky = i.sky.rgb;
Light light = GetMainLight();
if (i.run.w > 1.5) return TornMist(i, sky, light.color);
float since = i.run.y, x = i.more.x, down = i.more.y, edge = i.more.z, peat = i.run.w, foot = i.froth.y;
if (edge < -0.6) return vec4(0.0);
vec4 slow = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, vec2(x * 0.19, (_RiverClock - since) * 0.74), 4.0);
vec2 stirs = vec2((slow.r - 0.5) * 2.4, (slow.g - 0.23) * 5.0);
vec4 rope = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, vec2(x * 0.31 + stirs.y * 0.05, (_RiverClock - since) * 1.55 + x * 0.05 + 0.4), 1.9);
float broad = max(fwidth(x), fwidth(down)), fallen = smoothstep(0.0, 0.7, down + 0.5 * stirs.y), low = saturate(down * 0.16);
x += stirs.x * (0.03 + 0.13 * low);
float hung = max(i.run.x * lerp(1.0, 0.3 + 1.15 * rope.r + 0.7 * stirs.x, fallen * 0.9) + clamp(i.run.z, -2.5, 2.5) * fallen * (stirs.y * (0.12 + 0.5 * low) + (rope.b - 0.5) * 0.7), 0.0);
if (hung < 0.02 && fallen > 0.9) return vec4(0.0);
float turn = _RiverClock / TornLives + i.more.x * 0.11, first = floor(turn), a = turn - first, second = floor(turn + 0.5), b = turn + 0.5 - second;
float wa = smoothstep(0.28, 0.72, 1.0 - abs(2.0 * a - 1.0)), wb = 1.0 - wa, even = 1.0 / sqrt(wa * wa + wb * wb);
wa *= even;
wb *= even;
vec2 atA = vec2(x, TornPull * TornPath(since - a * TornLives)), atB = vec2(x, TornPull * TornPath(since - b * TornLives));
vec2 offA = fract(first * vec2(0.7548777, 0.5698403)), offB = fract(second * vec2(0.7548777, 0.5698403) + 0.37);
float dots = log2(max(broad, 0.0001) * 256.0), coarse = dots - 1.4, close_ = dots - 0.9;
vec4 bigA = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, mul(atA, TornTurned) + offA, coarse), bigB = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, mul(atB, TornTurned) + offB, coarse);
float fine = saturate(1.35 - broad * 27.0);
vec4 smallA = vec4(0.5), smallB = vec4(0.5);
if (fine > 0.0)
{
smallA = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, atA * TornSmall + offB, close_);
smallB = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, atB * TornSmall + offA, close_);
}
vec4 big = (bigA - 0.5) * wa + (bigB - 0.5) * wb, small_ = (smallA - 0.5) * wa + (smallB - 0.5) * wb;
float whole = saturate(0.75 + 1.3 * stirs.x - 0.6 * low), soft = saturate(stirs.y * 1.6 + 0.9 * low - 0.35) * fallen, lumps = 0.5 + big.r * lerp(0.95, 0.2 + 1.0 * whole, fine) + small_.r * (1.1 - 0.85 * whole) * fine, drops = max(max(smallA.g, bigA.g) * saturate(wa * 1.6), max(smallB.g, bigB.g) * saturate(wb * 1.6));
hung *= smoothstep(-0.4, 0.3, edge + big.r * 0.5);
float amount = hung + fallen * (0.1 * big.r + clamp(abs(i.run.z), 0.0, 2.0) * (big.r * 0.24 + small_.r * 0.18));
float blur = 0.26 + 0.4 * soft + 0.2 * saturate(broad * 5.0), breaks = smoothstep(0.08, 0.75, down + 0.55 * stirs.y + 0.3 * (hung - 0.6));
float cover = smoothstep(1.0 - amount - blur, 1.0 - amount + blur, lumps) * breaks, thick = saturate((hung - 0.6) * 1.7);
float single = smoothstep(0.84 - 0.45 * amount - 0.06 * min(abs(i.run.z), 2.0), 0.94 - 0.3 * amount, drops) * smoothstep(0.0, 0.12, amount) * fallen;
float veil = saturate(hung * hung * 0.9 + 0.12 * hung) * (0.4 + 0.6 * lumps) * fallen + 0.3 * soft * saturate(hung * 1.5), shows = max(cover, single);
float a_ = max(1.0 - (1.0 - shows) * (1.0 - veil), thick * lerp(0.7, 0.94, breaks));
float mists = smoothstep(max(0.9, 0.17 * (foot + down)), 0.0, foot) * 0.7;
a_ = lerp(a_, saturate(hung * 0.9), mists);
float glassy = 0.0;
if (breaks < 1.0)
{
glassy = (1.0 - breaks) * (1.0 - cover) * max(smoothstep(fallen - 0.25, fallen + 0.1, lumps), thick);
a_ = max(a_, 0.55 * glassy);
}
if (a_ < TornLeast) return vec4(0.0);
vec3 sun = normalize(_SunDirection.xyz), view = normalize(i.world - _WorldSpaceCameraPos), side = vec3(i.place.w, 0.0, -i.place.z);
vec3 sunlight = light.color * GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation;
vec3 n = vec3(i.place.z, 0.35, i.place.w);
if (fine > 0.0)
{
vec2 leans = big.ba * 1.3 + small_.ba * 1.1;
n += vec3(0.0, leans.y + rope.a - 0.5, 0.0) - side * (leans.x + 1.5 * (rope.b - 0.5) + 0.45 * clamp(i.run.z, -1.5, 1.5));
}
n = normalize(n);
vec3 tint = lerp(vec3(0.95, 0.94, 0.9), lerp(vec3(0.95, 0.87, 0.66), vec3(1.06, 0.82, 0.4), smoothstep(0.35, 1.0, thick) * saturate(0.75 + 1.2 * stirs.x)), peat);
float lit = lerp(0.4, lerp(0.34 + 0.8 * lumps, 0.72 + 0.34 * lumps, thick), max(cover, thick * 0.8)) + single * (0.35 + 1.1 * smoothstep(0.7, 0.95, drops));
vec3 c = lit * lerp(1.0, 0.5 + 0.95 * rope.r, thick) * tint * (sky * (0.62 + 0.38 * n.y) + sunlight * (0.04 + 0.42 * saturate(0.2 + 0.8 * dot_(n, sun))));
float through = max(dot_(view, sun), 0.0);
c += tint * sunlight * (through * through * through * through * (0.9 - 0.45 * thick));
if (glassy > 0.004)
{
float rim = 1.0 - abs(dot_(n, view));
vec3 glass = lerp(vec3(0.04, 0.07, 0.06), vec3(0.09, 0.05, 0.015), peat) * (sky + sunlight * 0.5) + SampleSH(reflect(view, n)) * (0.08 + 0.5 * rim * rim * rim);
c = lerp(c, glass, glassy);
}
return vec4(c * a_, a_);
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