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


const float TornWhole = 24.0, TornPlain = 37.0, TornLeast = 0.03, TornLives = 0.42, TornSpeed = 1.25, TornSmall = 1.53, TornPull = 0.8;
const float2x2 TornTurned = float2x2(0.55, 0.27, -0.27, 0.55);
float TornCell(float high) { return 0.42 + 0.4 * sqrt(high * 0.2039); }
vec3 TornStrand(float x, float wide, float since, float own)
{
float cell = floor(x / wide), h = fract(cell * 0.7548777 + own), g = fract(cell * 0.5698403 + own * 1.7), from = _RiverClock - since;
vec2 bends = sin(from * (vec2(7.0, 17.0) + vec2(3.0, 6.0) * h) + 40.0 * g);
float thick = min((0.1 + 0.3 * g * g + 0.03 * bends.y) * (1.0 + 0.25 * since), 0.42), room = 0.47 - thick, sways = (bends.x + 0.6 * bends.y) * (0.05 + 0.13 * since);
return vec3((x / wide - cell - 0.5 - clamp((h - 0.5) * 0.3 + sways, -room, room)) / thick, thick * wide, h);
}
float TornBulges(vec4 run, vec4 more, vec4 way)
{
float cell = TornCell(way.w + more.y), since = max(run.y, 0.0);
vec3 one = TornStrand(more.x, cell, since, 0.13), two = TornStrand(more.x + 0.37 * cell, cell * 0.71, since, 0.61);
return max(one.y * saturate(1.0 - one.x * one.x), two.y * saturate(1.0 - two.x * two.x)) * saturate(since * 4.0) * (0.4 + 0.5 * min(run.x, 1.2)) * (1.0 - more.w);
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
float clump = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, q * 0.13 + i.run.z * 5.3 + vec2(0.0, -_RiverClock * 0.03), 4.0).r;
float a = round_ * round_ * (0.35 + 0.9 * clump) * saturate(4.0 * age * (1.0 - age)) * lerp(0.24, 0.52, i.froth.x) * (1.0 + 0.1 * i.more.z);
return vec4((dot_(sky, vec3(0.35, 0.45, 0.2)) * lerp(vec3(1.1, 1.08, 1.02), vec3(1.12, 1.0, 0.76), i.run.w - 2.0) + sunlight * 0.16) * a, a);
}
void TornLumps(vec2 at, vec2 off, vec2 other, float share, float even, float dots, float fine, float finer, inout vec4 big, inout vec4 small_, inout float drops)
{
vec4 one = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, mul(at, TornTurned) + off, dots - 1.4);
big += (one - 0.5) * (share * even);
float drop = one.g;
if (fine > 0.0)
{
vec4 less = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, at * finer + other, dots - 0.9 + log2(finer * 0.65));
small_ += (less - 0.5) * (share * even);
drop = max(drop, less.g);
}
drops = max(drops, drop * saturate(share * even * 1.6));
}
vec4 TornSplash(Varyings i, vec3 sky, vec3 sunlight)
{
float x = i.more.x, up = i.run.z, high = i.more.w, cell = TornCell(i.more.y);
vec3 one = TornStrand(x, cell, i.run.y, 0.13), two = TornStrand(x + 0.37 * cell, cell * 0.71, i.run.y, 0.61);
float under = max(saturate(1.25 - 0.4 * one.x * one.x), saturate(1.25 - 0.4 * two.x * two.x) * 0.9) * smoothstep(0.0, 0.35, i.run.x);
float great = i.froth.y, falls = saturate(i.run.x * 1.5 - 0.15), heaves = 0.0;
if (great > 0.0) heaves = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, vec2(x * 0.13, _RiverClock * 0.11), 3.5).r;
under = lerp(under, falls * (0.25 + 0.75 * falls) * (0.15 + 1.9 * heaves * heaves + 0.3 * heaves), great) * smoothstep(-0.15, 0.05, i.more.z);
float share = up / high, thins = 1.0 - share, amount = under * thins * lerp(thins, 1.0, great) * 1.35;
if (amount < 0.03) return vec4(0.0);
float thrown = sqrt(19.62 * high), lives = thrown / 9.81, turn = _RiverClock / lives + x * 0.37, first = fract(turn), second = fract(turn + 0.5), a = first * lives, b = second * lives;
vec2 from = fract(vec2(floor(turn), floor(turn + 0.5) + 0.37) * 0.7548777);
vec4 dropsA = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, vec2(x * 1.3 + from.x, (up - thrown * a + 4.905 * a * a) * 1.1)), dropsB = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, vec2(x * 1.3 + from.y, (up - thrown * b + 4.905 * b * b) * 1.1));
float shareA = 1.0 - abs(2.0 * first - 1.0), lumps = max(dropsA.r * saturate(shareA * 1.6), dropsB.r * saturate(1.6 - shareA * 1.6));
float covers = smoothstep(1.0 - amount, 1.12 - 0.8 * amount, lumps) * lerp(0.95, 0.7, share) * (1.0 - 0.35 * great), slow = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, vec2(x * 0.21, up * 0.17 - _RiverClock * 0.21), 4.0).r, haze = saturate(under * 1.4) * thins * lerp(thins, 1.0, great) * saturate(up * 9.0) * saturate(lerp(slow * 2.2 - 0.45, slow * 1.5 + 0.5 * lumps - 0.3, great));
covers = 1.0 - (1.0 - covers) * (1.0 - lerp(0.72, 0.9, great) * haze);
return vec4((0.55 + 0.5 * lumps) * lerp(vec3(0.96, 0.95, 0.92), vec3(0.96, 0.9, 0.76), i.run.w - 4.0) * (sky * 0.85 + sunlight * 0.4) * covers, covers);
}
struct TornBody { vec4 holds, tears, looks, grain; vec2 fine; };
TornBody TornRopes(float x, float since, float down, float high, float narrow, float edge, float hangs, float thicker, vec2 stirs, float low, float broad, float away)
{
TornBody m;
float cell = TornCell(high), hung = max(hangs * (1.0 + 0.3 * stirs.x * low) + thicker * stirs.y * (0.1 + 0.55 * low), 0.0), torn = saturate(down * 0.36 + 0.35 * stirs.y - 0.05), film = 0.9 - down - 0.7 * stirs.y, second = saturate(3.0 - away * 0.28);
if (narrow > 0.0)
{
torn = lerp(torn, saturate(down * 0.42 + 0.15 * stirs.y - 0.14), narrow);
film = lerp(film, 0.9 - 3.0 * down - 0.6 * stirs.y, narrow);
second *= 1.0 - narrow;
}
hung *= max(smoothstep(-0.25, 0.3, edge + 0.2 * stirs.x), narrow);
float swells = (0.72 + 0.28 * second + 0.63 * narrow) / (0.55 + 0.5 * min(hung, 1.4));
vec3 one = TornStrand(x, cell, since, 0.13), two = vec3(9.0, 0.0, 0.0);
if (second > 0.0) two = TornStrand(x + 0.37 * cell, cell * 0.71, since, 0.61);
one.x *= swells;
two.x *= swells;
if (narrow > 0.0) one.x += narrow * (one.z - 0.5) * 0.34 * since / one.y;
float over = saturate(1.0 - one.x * one.x), under = saturate(1.0 - two.x * two.x) * second, hidden = two.y * under * second, front = one.y * over - hidden, halo = saturate(1.4 - 0.55 * min(abs(one.x), abs(two.x))), rope = max(over, under), lies = saturate(film);
float full = saturate(hung * 1.5), soft = saturate(stirs.x * 1.6 + 0.6 * low + 0.35 * torn - 0.3) * (1.0 - 0.75 * saturate(hung - 0.5));
m.holds = vec4(hung, max(0.3 * hung + rope, hung * lies * lies * (3.0 - 2.0 * lies)) - 0.42 - 0.08 * torn, halo * full * torn, full * torn * halo * halo);
m.tears = vec4((0.225 + 1.025 * torn) * (1.0 + 0.5 * soft), 0.05 + 0.14 * torn + 0.2 * saturate(broad * 5.0) + 0.22 * soft, torn, 1.3 * soft);
m.looks = vec4(rope, 0.9 * saturate(rope * 3.0) * clamp(front > 0.0 ? one.x : two.x, -1.2, 1.2), (1.0 - 0.45 * saturate(min(hidden * 14.0, 1.0 - abs(front) * 30.0))) * (1.0 - saturate(hung * 1.4 - 0.6) * (0.45 - 0.55 * rope)), 0.3);
m.grain = vec4(0.75, 0.5, 1.0, 1.2);
m.fine = vec2(saturate(2.5 - 0.25 * away), TornSmall);
return m;
}
TornBody TornCurtain(float x, float since, float down, float edge, float hangs, float thicker, vec2 stirs, float low, float broad, float away)
{
TornBody m;
vec4 clot = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, vec2(x * 0.31 + stirs.y * 0.05, (_RiverClock - since) * 1.55 + x * 0.05 + 0.4), 1.9);
float fallen = smoothstep(0.0, 0.7, down + 0.5 * stirs.y), frays = abs(thicker) * fallen;
float thrown = max(hangs + thicker * fallen * (stirs.y * (0.16 + 0.4 * low) + (clot.r - 0.5) * (0.5 + 0.5 * low) + (clot.b - 0.5) * 1.8), 0.0), hung = thrown * lerp(1.0, 0.45 + 0.9 * clot.r + 0.5 * stirs.x, fallen * 0.85) * smoothstep(-0.4, 0.35, edge + 0.4 * (clot.r - 0.5));
float dense = saturate((0.55 * hung + 0.45 * thrown - 0.6) * 2.0), soft = saturate(stirs.y * 1.4 + 0.5 * low - 0.2 + 0.6 * dense);
m.holds = vec4(thrown, hung * 0.95 + 0.95 * dense - 0.56 + 0.8 * saturate(hangs * 2.2 - 0.2) * smoothstep(1.5, 0.1, down + 0.5 * stirs.y), saturate(0.25 + 1.3 * hung + 0.25 * frays) * saturate(hung * 14.0) * fallen, saturate(1.6 * thrown * hung * (0.6 + 0.6 * low) - 0.06 + 0.45 * low * saturate(thrown * 3.0 - 0.3) * clot.r * smoothstep(-0.1, 0.8, edge)) * fallen);
m.tears = vec4(1.0 + 0.35 * min(frays, 1.0) - 0.45 * dense, 0.16 + 0.12 * dense + 0.15 * saturate(broad * 5.0) + 0.22 * soft, saturate(down * 1.3 + 0.6 * stirs.y + 0.3 * (thrown - 0.6)), 1.2 * soft - 0.55 + 0.6 * low);
m.looks = vec4(dense, (clot.b - 0.5) * 2.2 * dense, lerp(1.0, 0.34 + 0.9 * clot.r + 0.34 * saturate(0.5 + stirs.x), max(dense, 0.35)), 0.8);
m.grain = vec4(0.95 - 0.3 * low, 0.62, 0.35 + 0.35 * low, 0.0);
m.fine = vec2(smoothstep(26.0, 14.0, away), TornSmall * (1.15 + 0.65 * smoothstep(9.0, 4.0, away)));
return m;
}
vec4 TornWater(Varyings i)
{
vec3 sky = i.sky.rgb;
Light light = GetMainLight();
if (i.run.w > 3.5) return TornSplash(i, sky, light.color * GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation);
if (i.run.w > 1.5) return TornMist(i, sky, light.color);
float since = i.run.y, x = i.more.x, down = i.more.y, edge = i.more.z, great = i.more.w, peat = i.run.w, foot = i.froth.y, thicker = clamp(i.run.z, -2.5, 2.5);
if (edge < -0.6) return vec4(0.0);
vec4 slow = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, vec2(x * 0.19, (_RiverClock - since) * 0.74), 4.0);
vec2 stirs = vec2((slow.r - 0.5) * 2.4, (slow.g - 0.23) * 5.0);
vec3 seen = i.world - _WorldSpaceCameraPos;
float broad = max(fwidth(x), fwidth(down)), low = saturate(down * 0.16), away = length(seen), narrow = smoothstep(0.4, 0.2, i.froth.x);
x += stirs.x * (0.03 + 0.13 * low);
TornBody m = TornBody(vec4(0.0), vec4(0.0), vec4(0.0), vec4(0.0), vec2(0.0));
if (great < 1.0) m = TornRopes(x, since, down, foot + down, narrow, edge, i.run.x, thicker, stirs, low, broad, away);
if (great > 0.0)
{
TornBody g = TornCurtain(x, since, down, edge, i.run.x, thicker, stirs, low, broad, away);
m.holds = lerp(m.holds, g.holds, great);
m.tears = lerp(m.tears, g.tears, great);
m.looks = lerp(m.looks, g.looks, great);
m.grain = lerp(m.grain, g.grain, great);
m.fine = lerp(m.fine, g.fine, great);
}
float hung = m.holds.x, near_ = m.holds.z, blur = m.tears.y, torn = m.tears.z, rope = m.looks.x, fine = m.fine.x;
if (max(m.holds.y + 0.32 * m.tears.x + blur, m.holds.w * great - TornLeast) < 0.0 && near_ < 0.2 || hung < 0.02 && down > 0.7) return vec4(0.0);
float turn = _RiverClock / TornLives + i.more.x * 0.11, first = floor(turn), a = turn - first, second = floor(turn + 0.5), b = turn + 0.5 - second;
float wa = smoothstep(0.28, 0.72, 1.0 - abs(2.0 * a - 1.0)), wb = 1.0 - wa, even = 1.0 / sqrt(wa * wa + wb * wb);
vec2 since2 = since - TornLives * vec2(a, b), late = max(since2, 0.0), path = TornPull * (TornSpeed * since2 + 4.905 * late * late);
vec2 offA = fract(first * vec2(0.7548777, 0.5698403)), offB = fract(second * vec2(0.7548777, 0.5698403) + 0.37);
float dots = log2(max(broad, 0.0001) * 256.0) + m.tears.w, drops = 0.0;
vec4 big = vec4(0.0, 0.0, 0.0, 0.0), small_ = vec4(0.0, 0.0, 0.0, 0.0);
if (wa > 0.0) TornLumps(vec2(x, path.x), offA, offB, wa, even, dots, fine, m.fine.y, big, small_, drops);
if (wb > 0.0) TornLumps(vec2(x, path.y), offB, offA, wb, even, dots, fine, m.fine.y, big, small_, drops);
float lumps = 0.5 + big.r * m.grain.x + small_.r * m.grain.y * fine;
float full = m.holds.y + (lumps - 0.5) * m.tears.x, cover = smoothstep(-blur, blur, full);
float single = m.grain.z * smoothstep(0.9 - 0.4 * near_, 0.97 - 0.28 * near_, drops) * saturate(near_ * 6.0 - m.grain.w);
float stirred = 0.9 * (lumps - 0.5) + 0.5 * stirs.y + 0.35 * (hung - 0.6), clearest = 0.62;
if (narrow > 0.0)
{
stirred *= lerp(1.0, smoothstep(0.1, 0.5, torn), narrow);
clearest = lerp(0.62, 0.45, narrow);
}
float air = saturate(torn * 1.5 - 0.25 + stirred), amber = hung - 0.35 + 0.4 * stirs.x, lit = lerp(0.28 + 0.85 * lumps, 0.95, single);
vec3 pale = vec3(0.95, 0.85, 0.6);
if (great > 0.0)
{
air = lerp(air, torn, great);
amber = lerp(amber, 2.6 * hung - 1.95 + 0.25 * stirs.x, great);
lit = lerp(lit, lerp(lerp(0.34 + 0.85 * lumps, 0.72 + 0.36 * lumps, rope), 0.5 + 0.7 * smoothstep(0.7, 0.95, drops), single), great);
pale = lerp(pale, vec3(0.98, 0.9, 0.72), great);
}
float veil = m.holds.w * (0.2 + 0.35 * lumps + 0.25 * stirs.x + 0.3 * great);
float body = cover * lerp(clearest, 0.72 + 0.27 * saturate(full * 4.0), air), a_ = max(body + saturate(veil) * (1.0 - body), single * 0.9);
a_ *= saturate(foot * 5.0);
if (a_ < TornLeast) return vec4(0.0);
vec3 sun = normalize(_SunDirection.xyz), view = seen / away;
vec3 sunlight = light.color * GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation;
float bulge = m.looks.y - m.looks.w * clamp(i.run.z, -1.5, 1.5);
vec2 leans = big.ba * 1.1 + small_.ba * 0.9 * fine;
if (narrow > 0.0) leans *= lerp(1.0, 0.25 + 0.75 * air, narrow);
bulge -= leans.x;
vec3 n = normalize(vec3(i.place.z + i.place.w * bulge, 0.3 + leans.y, i.place.w - i.place.z * bulge));
vec3 tint = lerp(vec3(0.95, 0.94, 0.9), lerp(pale, vec3(1.08, 0.74, 0.25), saturate(amber)), peat);
lit *= m.looks.z;
vec3 white = lit * tint * (sky * (0.55 + 0.45 * n.y) + sunlight * (0.05 + 0.5 * saturate(0.2 + 0.8 * dot_(n, sun))));
float through = dot_(view, sun);
if (through > 0.25)
{
through *= through;
white += tint * sunlight * (through * through * (0.9 - 0.45 * rope));
}
vec3 c = white;
float clear_ = (1.0 - air) * (1.0 - single);
if (clear_ > 0.01)
{
float rim = 1.0 - abs(dot_(n, view));
vec3 mirrored = reflect(view, n);
vec3 glass = lerp(vec3(0.05, 0.08, 0.07), vec3(0.13, 0.07, 0.02), peat) * (sky + sunlight * 0.5) + SampleSH(mirrored) * (0.1 + 0.6 * rim * rim * rim);
float shine = pow(saturate(dot_(mirrored, sun)), 16.0);
c = lerp(white, glass + sunlight * shine * 0.9, clear_);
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