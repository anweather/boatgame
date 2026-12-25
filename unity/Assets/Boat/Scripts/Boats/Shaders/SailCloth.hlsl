// A sail's cloth painted over its whole face (C180, C181, BoatRig's sails, _SailMetres from its renderer: its width and height in metres, its kind, its panels' width): a canvas sail as bolts of cloth sewn side by side down the sail with double-stitched seams, each bolt its own shade, a tabling round its edges, two reef bands with their eyelets and patches at its clews; a woven sail as strips of plaited mat sewn across; both weathered, sun-bleached at the head, stained and darker toward the foot, streaked where rain ran down from the yard, flecked with mildew; a canvas sail warm buff, its seams a broad shadow that still reads from 20 m, here and there a patch of older or newer cloth stitched on; the mat plaited of over-and-under straw strands, each strip's weave turned the other way so the strips read as chevrons from afar. A furled sail or anything else in the sail's material, with no _SailMetres, keeps its texture. A picture may be soaked into the cloth (_SailMark: the raft's mark, the ship's patches, bolts and greylag): _SailMarked says how much of its height the cloth shows, from the head, and is below zero where the cloth's port edge has gone over to starboard; _SailStained lets the sun behind the cloth take the picture's colour.
#ifndef BOAT_SAIL_CLOTH_INCLUDED
#define BOAT_SAIL_CLOTH_INCLUDED

float4 _SailMetres;
float _SailMarked;
float _SailStained;
TEXTURE2D(_SailMark); SAMPLER(sampler_SailMark);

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
static half3 sailStain = half3(1, 1, 1);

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
    float shade = 0.88 + 0.14 * SailHash(float2(bolt, 7.0));
    float farSeam = 1.0 - smoothstep(0.0, 0.035 + sailBlur, toSeam);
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
    half3 c = half3(0.9, 0.81, 0.64) * shade * weave;
    c *= 1.0 - 0.2 * farSeam;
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
    float flip = fmod(row, 2.0) < 1.0 ? 1.0 : -1.0;
    float a = (m.x * flip + m.y) * 22.0, b = (m.x * flip - m.y) * 22.0;
    float fa = frac(a), fb = frac(b);
    bool over = fmod(floor(a) + floor(b) + 1000.0, 2.0) < 1.0;
    float along = over ? fa : fb, across = over ? fb : fa;
    float strand = over ? floor(a) : floor(b);
    float round_ = sin(across * 3.1416);
    float gap = 1.0 - smoothstep(0.0, 0.12 + sailBlur * 22.0, min(across, 1.0 - across));
    float plait = (0.72 + 0.28 * round_) * (0.93 + 0.07 * sin(along * 3.1416)) * (1.0 - 0.45 * gap * saturate(0.03 / max(sailBlur, 1e-4)));
    float leaf = 0.86 + 0.2 * SailHash(float2(strand, row + (over ? 0.0 : 50.0)));
    float tone = 0.9 + 0.14 * SailHash(float2(row, 3.0));
    float chevron = 0.94 + 0.06 * (over ? 1.0 : -1.0);
    half3 straw = lerp(half3(0.78, 0.63, 0.38), half3(0.86, 0.75, 0.5), SailNoise(m * float2(1.5, 6.0)));
    half3 c = straw * plait * leaf * tone * chevron;
    c *= 1.0 - 0.4 * join;
    float edge = min(min(m.x, _SailMetres.x - m.x), min(m.y, _SailMetres.y - m.y));
    c *= 1.0 - 0.18 * (1.0 - smoothstep(0.04, 0.06, edge));
    return c;
}

half3 SailThrough(float3 positionWS, float3 normalWS)
{
    if (_SailMetres.x <= 0.0) return half3(0, 0, 0);
    Light sun = GetMainLight(TransformWorldToShadowCoord(positionWS));
    half behind = saturate(dot(-normalize(normalWS), sun.direction));
    return _BaseColor.rgb * sailStain * half3(0.95, 0.82, 0.6) * sun.color * behind * sun.shadowAttenuation * 0.3;
}

void ApplySailCloth(float2 uv, inout SurfaceData s)
{
    if (_SailMetres.x <= 0.0) return;
    float2 m = saturate(uv) * _SailMetres.xy;
    sailBlur = max(fwidth(m.x), fwidth(m.y));
    half3 c = _SailMetres.z > 0.5 ? SailMat(uv, m) : SailCanvas(uv, m, max(_SailMetres.w, 0.3));
    float stain = SailNoise(m * 1.3 + 11.0) * 0.6 + SailNoise(m * 4.1) * 0.4;
    float streak = SailNoise(m * float2(3.5, 0.35) + 5.0) * smoothstep(0.35, 1.0, uv.y + 0.3 * SailNoise(m * 0.8));
    float2 cellAt = floor(m / 1.3);
    float2 inCell = m - cellAt * 1.3;
    float patchOn = step(_SailMetres.z, 0.5) * step(0.8, SailHash(cellAt + 31.0)) * step(0.5, min(m.y, _SailMetres.y - m.y)) * step(0.5, min(m.x, _SailMetres.x - m.x));
    float2 patchLow = 0.15 + 0.35 * float2(SailHash(cellAt + 3.0), SailHash(cellAt + 9.0));
    float2 patchSize = 0.35 + 0.4 * float2(SailHash(cellAt + 17.0), SailHash(cellAt + 23.0));
    float2 toPatch = min(inCell - patchLow, patchLow + patchSize - inCell);
    float inPatch = patchOn * step(0.0, min(toPatch.x, toPatch.y));
    float patchStitch = inPatch * SailBand(min(toPatch.x, toPatch.y) - 0.02, 0.004);
    half3 patchTone = SailHash(cellAt + 41.0) > 0.5 ? half3(1.06, 1.03, 0.94) : half3(0.82, 0.76, 0.66);
    float foot = 1.0 - smoothstep(0.0, 0.45, uv.y);
    float bleach = smoothstep(0.55, 1.0, uv.y);
    float mildew = smoothstep(0.82, 0.9, SailNoise(m * 26.0)) * (0.4 + 0.6 * foot) * smoothstep(0.45, 0.7, stain);
    half3 dirt = half3(0.7, 0.6, 0.45);
    c *= lerp(half3(1, 1, 1), dirt, saturate(0.45 * foot + 0.4 * smoothstep(0.5, 0.85, stain) + 0.3 * smoothstep(0.55, 0.9, streak)));
    c = lerp(c, c * patchTone, inPatch);
    c *= 1.0 - 0.3 * patchStitch - 0.1 * inPatch * (1.0 - smoothstep(0.0, 0.03 + sailBlur, min(toPatch.x, toPatch.y)));
    c = lerp(c, c * half3(1.04, 1.04, 1.06), 0.5 * bleach);
    c *= 1.0 - 0.4 * mildew;
    [branch] if (_SailMarked != 0.0)
    {
        float2 inPicture = float2(_SailMarked < 0.0 ? 1.0 - uv.x : uv.x, 1.0 - (1.0 - uv.y) * abs(_SailMarked));
        half4 mark = SAMPLE_TEXTURE2D(_SailMark, sampler_SailMark, inPicture);
        float worn = 0.93 - 0.3 * smoothstep(0.45, 0.9, SailNoise(m * 7.0)) * SailNoise(m * float2(60.0, 60.0));
        c = lerp(c, mark.rgb * (0.35 + 0.95 * dot(c, half3(0.3, 0.6, 0.1))), mark.a * worn);
        sailStain = lerp(half3(1, 1, 1), mark.rgb, mark.a * worn * _SailStained);
    }
    s.albedo = s.albedo * 0.0 + _BaseColor.rgb * 0.92 * c;
    s.smoothness = min(s.smoothness, 0.12);
}

#endif
