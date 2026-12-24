// The stone of the ways through the dark (CaveRock.shader): its patterns laid on it from three sides, its beds, and what became of it at a place.
#ifndef BOAT_CAVE_STONE
#define BOAT_CAVE_STONE

static const float CaveBack = 0.065, CaveSoft = 0.9, CaveEats = 75.0, CaveGlare = 0.5, CaveThrown = 0.24;
static const float CaveLittle = 0.95, CaveWide = 3.1, CaveFaces = 1.9, CaveGrain = 0.36, CaveBedsFrom = -14.0, CaveBedsHigh = 96.0;

float4 _CaveMiddle;
TEXTURE2D(_CaveHollows);
TEXTURE2D(_CaveBroken);
TEXTURE2D(_CaveGrit);
TEXTURE2D(_CaveBeds);
SAMPLER(sampler_CaveHollows);

struct CaveStone
{
    half3 colour;
    float3 bent, film;
    half wet, gloss;
};

float CaveHash(float3 c)
{
    c = frac(c * float3(0.1031, 0.1030, 0.0973));
    c += dot(c, c.yxz + 33.33);
    return frac((c.x + c.y) * c.z);
}

float CaveNoise(float3 p)
{
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float2 e = float2(0.0, 1.0);
    return lerp(lerp(lerp(CaveHash(i), CaveHash(i + e.yxx), f.x), lerp(CaveHash(i + e.xyx), CaveHash(i + e.yyx), f.x), f.y),
        lerp(lerp(CaveHash(i + e.xxy), CaveHash(i + e.yxy), f.x), lerp(CaveHash(i + e.xyy), CaveHash(i + e.yyy), f.x), f.y), f.z);
}

float4 CaveSheet(Texture2D sheet, float2 uv, float2 x, float2 y, float size) { return sheet.SampleGrad(sampler_CaveHollows, uv / size, x / size, y / size); }

CaveStone CaveStoneOf(float3 at, float3 n, half4 look, half4 work, float far)
{
    float3 dx = ddx(at) * 1.2, dy = ddy(at) * 1.2;
    float big = CaveNoise(at * 0.35), mid = CaveNoise(at * float3(1.4, 1.9, 1.4)), small = CaveNoise(at * 5.1), near = exp(-far * 0.22);
    float side = 1.0 - smoothstep(0.55, 0.85, abs(n.y));
    float white = smoothstep(0.25, 0.75, look.r + (mid - 0.5) * 0.7), mud = smoothstep(0.42, 0.56, work.b + (small - 0.5) * 0.5), worn = saturate(look.a * 1.25 - 0.12 + (small - 0.5) * 0.3);
    float3 kinds = float3(work.r, work.g * (1.0 - work.r), 0.0);
    kinds.z = max(1.0 - kinds.x - kinds.y, 0.0);
    kinds *= (1.0 - 0.85 * white) * (1.0 - 0.8 * mud) * (1.0 - 0.75 * worn);
    float3 weigh = n * n;
    weigh *= weigh * abs(n);
    weigh /= weigh.x + weigh.y + weigh.z;
    weigh = max(weigh - 0.08, 0.0);
    weigh /= weigh.x + weigh.y + weigh.z;
    float3 slope = 0.0;
    float cavity = 0.0, paint = 0.0, fine = 0.0, vein = 0.0;
    [unroll] for (int k = 0; k < 3; k++)
    {
        float w = weigh[k];
        [branch] if (w > 0.0)
        {
            float3 u = k == 0 ? float3(0.0, 0.0, 1.0) : float3(1.0, 0.0, 0.0), v = k == 1 ? float3(0.0, 0.0, 1.0) : float3(0.0, 1.0, 0.0);
            float2 uv = float2(dot(at, u), dot(at, v)), x = float2(dot(dx, u), dot(dx, v)), y = float2(dot(dy, u), dot(dy, v)), lean = 0.0;
            [branch] if (kinds.x + kinds.y > 0.04)
            {
                bool little = kinds.x > kinds.y;
                float4 t = CaveSheet(_CaveHollows, uv, x, y, little ? CaveLittle : CaveWide);
                float much = kinds.x + kinds.y;
                lean += (t.rg - 0.5) * 2.2 * much;
                cavity += t.b * much * w;
                paint += t.a * much * w;
            }
            [branch] if (kinds.z > 0.04)
            {
                float4 t = CaveSheet(_CaveBroken, uv, x, y, CaveFaces);
                lean += (t.rg - 0.5) * 2.3 * kinds.z;
                cavity += t.b * kinds.z * w;
                paint += t.a * kinds.z * w;
            }
            float4 g = CaveSheet(_CaveGrit, uv.yx + 0.37, x.yx, y.yx, CaveGrain * 4.3), t = CaveSheet(_CaveGrit, uv, x, y, CaveGrain);
            lean += (t.rg - 0.5) * 1.1 * near + (g.gr - 0.5) * (0.9 + 0.9 * near);
            fine += (t.b * 0.6 + g.b * 0.4) * w;
            vein += lerp(g.a, t.a, 0.4 * near) * w;
            slope += (u * lean.x + v * lean.y) * w;
        }
    }
    float bare = (1.0 - white) * (1.0 - mud) * (1.0 - 0.6 * worn), off = at.y + (small - 0.5) * 0.05 + (mid - 0.5) * 0.08;
    float4 bed = _CaveBeds.Load(int3(clamp((at.y - CaveBedsFrom) / CaveBedsHigh * 2048.0, 0.0, 2047.0), 0, 0));
    float lowGap = off - bed.x, highGap = bed.y - off, gap = min(abs(lowGap), abs(highGap)), parts = lowGap < highGap ? step(2.0, bed.z) : step(2.0, bed.w), tone = fmod(bed.z, 2.0);
    float slot = parts * side * bare * smoothstep(0.42, 0.62, mid * 0.65 + small * 0.4), mouth = 0.003 + 0.013 * small * small, seam = slot * smoothstep(mouth + 0.006 + far * 0.0015, mouth, gap);
    slope.y += slot * (lowGap < highGap ? 1.0 : -1.0) * smoothstep(mouth * 3.0, mouth, gap) * 0.8;
    float ribs = sin(at.y * 46.0 + mid * 6.0 + small * 1.6) * white * side;
    slope *= lerp(1.0, lerp(0.7, 0.35, side), white) * (1.0 - 0.6 * worn);
    slope.y -= ribs * 0.22 * exp(-far * 0.3);
    float over = work.a * 4.0 - 1.0, edge = over + 0.11 * (small - 0.5), river = step(work.a, 0.995);
    float below = smoothstep(1.17, 1.07, edge) * river, soaked = smoothstep(0.24, 0.03, edge) * river;
    float runs = CaveNoise(at * float3(3.1, 0.22, 3.1)), seep = look.g * 0.55 + runs * 0.45 * side + (mid - 0.5) * 0.16 + (big - 0.5) * 0.3;
    CaveStone s;
    s.wet = saturate(max(smoothstep(0.4, 0.58, seep), soaked) + 0.25 * below);
    float3 worked = slope - n * dot(slope, n);
    s.film = normalize(n - worked * lerp(0.9, 0.55, s.wet));
    s.bent = normalize(n - worked);
    float3 own = float3(0.155, 0.16, 0.168) * lerp(1.0, lerp(0.72, 1.25, tone), side) * (0.72 + 0.56 * mid) * (0.78 + 0.44 * paint) * (0.62 + 0.76 * fine);
    own = lerp(own, float3(0.42, 0.42, 0.41), smoothstep(0.62, 0.82, vein) * 0.7 * bare);
    own = lerp(own, float3(0.3, 0.295, 0.28) * (0.8 + 0.4 * fine), worn * 0.75);
    own = lerp(own, float3(0.074, 0.062, 0.05) * (0.7 + 0.6 * paint) * (0.8 + 0.4 * fine), mud);
    own = lerp(own, float3(0.47, 0.455, 0.42) * (0.72 + 0.4 * mid), white);
    own *= (1.0 - 0.94 * seam) * lerp(0.62, 1.1, lerp(1.0, saturate(cavity), saturate(kinds.x + kinds.y + kinds.z)));
    own = lerp(own, own * float3(0.6, 0.55, 0.47), 0.75 * below * (1.0 - 0.5 * white));
    own *= 1.0 - 0.45 * smoothstep(0.05, 0.0, abs(edge - 1.12)) * river;
    own *= lerp(1.0, lerp(lerp(0.36, 0.56, smoothstep(0.5, 0.9, n.y)), 0.75, white), s.wet * (1.0 - 0.5 * worn));
    s.colour = lerp(own, float3(0.016, 0.017, 0.014), 0.7 * soaked);
    s.gloss = max(s.wet, worn * 0.55) * (1.0 - 0.45 * mud) * (1.0 + 0.9 * fine);
    return s;
}

void CaveWeathered(inout CaveStone s, float3 at, float3 n, half sky)
{
    [branch] if (sky < 0.12) return;
    half out_ = smoothstep(0.12, 0.4, sky);
    float patch = CaveNoise(at * 0.9) * 0.6 + CaveNoise(at * 4.7) * 0.4, grows = smoothstep(0.35, 0.75, n.y + (patch - 0.5) * 0.9);
    s.colour = lerp(s.colour, s.colour * 1.5 + half3(0.085, 0.076, 0.056), out_ * 0.8);
    s.colour = lerp(s.colour, half3(0.062, 0.078, 0.032) * (0.6 + 0.9 * patch), out_ * grows * 0.85);
    s.gloss *= 1.0 - 0.8 * out_;
}

#endif
