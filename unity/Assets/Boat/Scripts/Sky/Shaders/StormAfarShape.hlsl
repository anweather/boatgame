// The shape of a storm far off (StormAfar.hlsl, whose numbers it uses): the tower, its shoulders and its anvil, worked out once a storm (AfarStormOf),
// how deep a point is in it (AfarBody) and how its heads stand out of that (AfarSkin). By day the Day numbers have their share in it.
#ifndef BOAT_STORM_AFAR_SHAPE
#define BOAT_STORM_AFAR_SHAPE

struct AfarStorm
{
    float2 way;
    float radius, top, slice, pixel, full, iced, rains, day;
    float marched, tall, joins, anvilJoins, anvilOut, anvilHigh, lumpy;
    float2 round_, over;
    float3 wides, roofs, lens;
    float4 trunk;
};

float AfarFull(float away)
{
    return lerp(AfarFullLeast, AfarFullMost, smoothstep(AfarFullFrom, AfarFullWhole, away));
}

AfarStorm AfarStormOf(int k)
{
    AfarStorm s;
    s.day = AfarDay(normalize(_SunDirection));
    s.full = max(AfarFull(length(_StormAfar[k].xy - _WorldSpaceCameraPos.xz)), DayFullLeast * s.day);
    s.radius = _StormAfar[k].z;
    s.way = _StormAfarWay.xy;
    s.top = _CloudBase + StormTall(k) * lerp(1.0, 0.94, s.full);
    s.iced = _StormAfarLife[k].z;
    s.rains = _StormAfarLife[k].y;
    s.slice = frac(dot(_StormAfar[k].xy, float2(1.3e-6, 2.1e-6)) + k * 0.37);
    s.pixel = 15.0;
    s.marched = StormMarchedShare(k);
    s.tall = s.top - _CloudBase;
    s.joins = s.radius * AfarJoins;
    s.anvilJoins = s.joins * lerp(1.0, DayAnvilJoins, s.day);
    s.round_ = float2(cos(s.slice * 6.283), sin(s.slice * 6.283)) * s.radius;
    s.over = float2(-s.round_.y, s.round_.x);
    s.trunk = float4(s.radius * lerp(0.92, 1.04, s.full), s.radius * lerp(0.24, 0.42, s.full) * lerp(1.0, DayPinch, s.day), lerp(0.6, 0.95, s.full), s.radius * lerp(0.14, 0.06, s.full));
    s.wides = s.radius * lerp(float3(0.5, 0.48, 0.42), float3(0.56, 0.58, 0.54), s.full);
    s.roofs = _CloudBase + s.tall * (lerp(float3(0.72, 0.54, 0.33), float3(0.72, 0.66, 0.5), s.full) + float3(DayShoulders, DayShoulders, 0.0) * s.day);
    s.anvilOut = s.radius * lerp(AfarAnvilOut, DayAnvilOut, s.day) * lerp(0.15, 1.0, s.iced);
    float thick = s.tall * AfarAnvilThick * lerp(1.0, DayAnvilThin, s.day);
    s.anvilHigh = s.top - thick;
    s.lens = float3(s.radius * lerp(AfarAnvilLong, 0.95, s.full) * lerp(1.0, DayAnvilLong, s.day), thick, s.radius * lerp(AfarAnvilWide, 0.75, s.full)) * lerp(0.45, 1.0, s.iced);
    s.lumpy = lerp(AfarLumpsSmall, 1.0, smoothstep(AfarShowerWide, AfarTowerWide + 700.0, s.radius)) * lerp(1.0, AfarLumpsFull, s.full) * lerp(1.0, DayLumps, s.day);
    return s;
}

float AfarHeadsOf(float3 p, float size, float pixel)
{
    return SAMPLE_TEXTURE3D_LOD(_CloudDetail, sampler_CloudDetail, p / size, max(log2(pixel * AfarTexels / size), 0.0)).r - AfarHeadsMiddle;
}

float AfarColumn(float before, float2 from, float y, float wide, float roof, float cap, float joins)
{
    float deep = (length(float2(length(from) / wide, max(y - roof + cap, 0.0) / cap)) - 1.0) * wide, share = saturate(0.5 + 0.5 * (before - deep) / joins);
    return lerp(before, deep, share) - joins * share * (1.0 - share);
}

float AfarBody(AfarStorm s, float3 p)
{
    float rise = saturate((p.y - _CloudBase) / s.tall);
    float2 from = p.xz - s.way * (rise * AfarLeans);
    float out_ = AfarColumn(1e6, from, p.y, s.trunk.x - s.trunk.y * smoothstep(0.0, s.trunk.z, rise) + s.trunk.w * smoothstep(0.7, 0.98, rise), s.top, s.tall * 0.2, s.joins);
    out_ = AfarColumn(out_, from - 0.58 * s.round_, p.y, s.wides.x, s.roofs.x, s.tall * 0.3, s.joins);
    out_ = AfarColumn(out_, from + 0.5 * s.round_ - 0.4 * s.over, p.y, s.wides.y, s.roofs.y, s.tall * 0.26, s.joins);
    out_ = AfarColumn(out_, from + 0.3 * s.round_ + 0.7 * s.over, p.y, s.wides.z, s.roofs.z, s.tall * 0.2, s.joins);
#ifdef SKY_STORM_ALOFT
    return out_;
#else
    float2 lies = from - s.way * s.anvilOut;
    float3 in_ = float3(dot(lies, s.way), p.y - s.anvilHigh, lies.y * s.way.x - lies.x * s.way.y);
    float far = length(in_ / s.lens), anvil = far * (far - 1.0) / max(length(in_ / (s.lens * s.lens)), 1e-6);
    anvil = s.day > 0.0 ? max(anvil, -s.lens.y) : anvil;
    float share = saturate(0.5 + 0.5 * (out_ - anvil) / s.anvilJoins);
    return lerp(out_, anvil, share) - s.anvilJoins * share * (1.0 - share);
#endif
}

float AfarLumpy(AfarStorm s, float y)
{
    return s.lumpy * lerp(1.0, AfarLumpsIced, smoothstep(0.68, 0.9, (y - _CloudBase) / s.tall));
}

float AfarLumps(AfarStorm s, float3 p)
{
    return AfarHeadsHigh * AfarHeadsOf(p + s.slice * AfarHeads, AfarHeads, s.pixel) + AfarHeadsFineHigh * AfarHeadsOf(p.zxy, AfarHeadsFine, s.pixel);
}

float AfarSkin(AfarStorm s, float3 p)
{
    float body = AfarBody(s, p), held = lerp(1.0, smoothstep(DayHeadsTill, 0.0, body), s.day);
    return body - AfarLumpy(s, p.y) * held * AfarLumps(s, p);
}

#endif
