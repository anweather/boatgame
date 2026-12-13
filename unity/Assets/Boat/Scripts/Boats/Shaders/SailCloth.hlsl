// A sail's cloth painted over its whole face (C180, BoatRig's sails, _SailMetres from its renderer: its width and height in metres, its kind, its panels' width): a canvas sail as bolts of cloth sewn side by side down the sail with double-stitched seams, each bolt its own shade, a tabling round its edges, two reef bands with their eyelets and patches at its clews; a woven sail as strips of plaited mat sewn across; both weathered, sun-bleached at the head, stained and darker toward the foot, flecked with mildew. A furled sail or anything else in the sail's material, with no _SailMetres, keeps its texture.
#ifndef BOAT_SAIL_CLOTH_INCLUDED
#define BOAT_SAIL_CLOTH_INCLUDED

float4 _SailMetres;

float SailHash(float2 p)
{
    return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
}

float SailNoise(float2 p)
{
    float2 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(SailHash(i), SailHash(i + float2(1, 0)), f.x), lerp(SailHash(i + float2(0, 1)), SailHash(i + float2(1, 1)), f.x), f.y);
}

static float sailBlur = 0.0;

float SailBand(float d, float half)
{
    float w = max(half, sailBlur);
    return (1.0 - smoothstep(w * 0.6, w + sailBlur, abs(d))) * saturate(half / max(sailBlur, 1e-5));
}

half3 SailCanvas(float2 uv, float2 m, float panel)
{
    float p = m.x / panel;
    float bolt = floor(p);
    float inBolt = (p - bolt) * panel;
    float toSeam = min(inBolt, panel - inBolt);
    float seam = SailBand(toSeam - 0.012, 0.004) + SailBand(toSeam - 0.032, 0.004);
    float lap = 1.0 - smoothstep(0.035, 0.045, toSeam);
    float shade = 0.94 + 0.08 * SailHash(float2(bolt, 7.0));
    float edge = min(min(m.x, _SailMetres.x - m.x), min(m.y, _SailMetres.y - m.y));
    float tabling = 1.0 - smoothstep(0.07, 0.085, edge);
    float tablingStitch = SailBand(edge - 0.075, 0.004);
    float reef = 0.0, eyelet = 0.0;
    [unroll] for (int r = 0; r < 2; r++)
    {
        float rowAt = (r == 0 ? 0.14 : 0.27) * _SailMetres.y;
        float d = m.y - rowAt;
        reef = max(reef, 1.0 - smoothstep(0.03, 0.04, abs(d)));
        float ex = frac(m.x / 0.32 + 0.5) - 0.5;
        eyelet = max(eyelet, (1.0 - smoothstep(0.008, 0.016 + sailBlur, length(float2(ex * 0.32, d)))) * saturate(0.012 / max(sailBlur, 1e-5)));
    }
    float clew = 0.0;
    float fromLeft = m.x + m.y, fromRight = (_SailMetres.x - m.x) + m.y;
    float fromTopLeft = m.x + (_SailMetres.y - m.y), fromTopRight = (_SailMetres.x - m.x) + (_SailMetres.y - m.y);
    float cornerReach = min(0.45, 0.12 * _SailMetres.x);
    clew = 1.0 - smoothstep(cornerReach * 0.95, cornerReach, min(min(fromLeft, fromRight), min(fromTopLeft, fromTopRight)));
    float weave = 0.97 + 0.03 * SailNoise(m * float2(140.0, 9.0)) + 0.02 * (SailNoise(m * float2(9.0, 160.0)) - 0.5);
    float thick = max(max(lap * 0.6, tabling * 0.8), max(reef * 0.8, clew));
    half3 c = half3(0.93, 0.89, 0.79) * shade * weave;
    c *= 1.0 - 0.07 * thick;
    c *= 1.0 - 0.32 * saturate(seam + tablingStitch);
    c *= 1.0 - 0.55 * eyelet;
    return c;
}

half3 SailMat(float2 uv, float2 m)
{
    float strip = max(_SailMetres.w, 0.1);
    float s = m.y / strip;
    float row = floor(s);
    float inStrip = (s - row) * strip;
    float join = SailBand(min(inStrip, strip - inStrip), 0.006);
    float a = (m.x + m.y) * 28.0, b = (m.x - m.y) * 28.0;
    float plait = frac(a) < 0.5 == frac(b) < 0.5 ? 0.93 + 0.07 * sin(frac(a) * 6.2832) : 0.86 + 0.07 * sin(frac(b) * 6.2832);
    float tone = 0.9 + 0.14 * SailHash(float2(row, 3.0));
    half3 straw = half3(0.8, 0.66, 0.42);
    half3 c = straw * plait * tone;
    c *= 1.0 - 0.35 * join;
    float edge = min(min(m.x, _SailMetres.x - m.x), min(m.y, _SailMetres.y - m.y));
    c *= 1.0 - 0.18 * (1.0 - smoothstep(0.04, 0.06, edge));
    return c;
}

void ApplySailCloth(float2 uv, inout SurfaceData s)
{
    if (_SailMetres.x <= 0.0) return;
    float2 m = saturate(uv) * _SailMetres.xy;
    sailBlur = max(fwidth(m.x), fwidth(m.y));
    half3 c = _SailMetres.z > 0.5 ? SailMat(uv, m) : SailCanvas(uv, m, max(_SailMetres.w, 0.3));
    float stain = SailNoise(m * 1.3 + 11.0) * 0.6 + SailNoise(m * 4.1) * 0.4;
    float foot = 1.0 - smoothstep(0.0, 0.45, uv.y);
    float bleach = smoothstep(0.55, 1.0, uv.y);
    float mildew = smoothstep(0.82, 0.9, SailNoise(m * 26.0)) * (0.4 + 0.6 * foot) * smoothstep(0.45, 0.7, stain);
    half3 dirt = half3(0.78, 0.7, 0.56);
    c *= lerp(half3(1, 1, 1), dirt, saturate(0.35 * foot + 0.3 * smoothstep(0.55, 0.85, stain)));
    c = lerp(c, c * half3(1.04, 1.04, 1.06), 0.5 * bleach);
    c *= 1.0 - 0.4 * mildew;
    s.albedo = s.albedo * 0.0 + _BaseColor.rgb * 0.92 * c;
    s.smoothness = min(s.smoothness, 0.12);
}

#endif
