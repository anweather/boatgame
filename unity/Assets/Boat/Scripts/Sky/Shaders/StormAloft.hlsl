// A storm seen from over the clouds (StormAloft.cs; brief 354), compiled in by SKY_STORM_ALOFT alone, so from the sea nothing here is read: the same body as StormBody.hlsl draws, with the
// line of younger towers behind it and those that spring up ahead of it, an anvil that is thick, has an underside and frays downwind, no coarse heaps of the weather map standing round it,
// the floor of cloud heaved up in an arc before it and shaded by it, and lightning that lights it from within: the folds glow, the heads stand dark before them, and the floor round about
// takes the light.
#ifndef BOAT_STORM_ALOFT
#define BOAT_STORM_ALOFT

float4 _StormTurrets[8];
float4 _StormAloft;
float4 _FlashHearts[3];

static const int AloftTurrets = 8, AloftHearts = 3;
static const float AloftGoes = 42000.0, AloftGone = 56000.0, AloftWide = 4.6, AloftFloorWide = 2.6, AloftMapFrom = 300.0, AloftMapTo = 900.0, AloftClearsFrom = 2.2;
static const float AloftSoft = 45.0, AloftSoftAway = 0.005, AloftFinestTill = 30000.0, AloftFinest = 2.0, CrumbsWithin = 420.0, AloftNearTill = 9000.0, AloftNearWide = 165.0,
    AloftNearHigh = 110.0, FootSoft = 260.0, AloftTurretLeans = 0.35, AloftTurretJoins = 0.4, AloftTurretLumps = 2400.0;
static const float AnvilThin = 180.0, AnvilThickest = 950.0, AnvilDense = 0.5, AnvilLightThick = 0.14, AnvilPouch = 320.0, AnvilPouchWide = 1500.0, AnvilOver = 200.0, AnvilSpreads = 1.55;
static const float AloftStormy = 0.4, HeaveOver = 600.0, HeaveSwells = 14000.0, AloftShadeMost = 0.85;
static const float HeartWide = 850.0, HeartReach = 3000.0, HeartFold = 1.2, HeartHead = 0.6, HeartYoung = 0.14, CloudHeartHeld = 0.75, StormStarlit = 0.6, StormStarlitFoot = 0.4,
    HeartGain = 13.0, FloorHeartWide = 4500.0, FloorHeartReach = 14000.0, FloorHeartGain = 11.0;
static const float UnderWide = 400.0, UnderReach = 1500.0, UnderGain = 7.0, HeartHeld = 0.7, AloftBounce = 0.24;

static const float3 HeartSkirt = float3(0.82, 0.88, 1.14);

static const float3 FootGilt = float3(1.32, 0.96, 0.52);

static float AloftStands = 0.0, AloftYoung = 0.0, AloftKept = 1.0;
static bool AloftHere = false;

float AloftMarched(float away)
{
    return 1.0 - smoothstep(AloftGoes, AloftGone, away);
}

bool StormAloftNear(float3 p)
{
    bool near = false;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
    {
        float out_ = length(p.xz - _StormAfar[k].xy) / max(_StormAfar[k].z, 1.0);
        near = near || out_ < AloftFloorWide || (out_ < AloftWide && p.y > _CloudBase + AloftMapFrom);
    }
    return near;
}

float FloorHeave(float2 xz)
{
    float2 from = xz - _StormAfar[0].xy;
    float far = length(from), off = far / max(_StormAfar[0].z, 1.0), arc = (off - _StormAloft.z) / max(_StormAloft.w, 1e-3);
    return _StormAloft.x * exp(-arc * arc) * smoothstep(-0.2, 0.6, dot(from, _StormAfarWay.xy) / max(far, 1.0)) + _StormAloft.y * (1.0 - smoothstep(0.9, 2.1, off));
}

float FloorSunken(float2 with_)
{
    float heave = FloorHeave(with_ - _CloudWind.xz - _CloudBy.xz);
    [branch] if (heave > 5.0) heave *= saturate(0.25 + 1.5 * SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(with_.x / HeaveSwells, 0.19, with_.y / HeaveSwells), 0).r);
    return HeaveOver / (HeaveOver + heave);
}

float AloftTurretsAt(float body, float3 p, float joins, inout float lumpy, inout float young)
{
    [loop] for (int i = 0; i < AloftTurrets; i++)
    {
        float4 turret = _StormTurrets[i];
        float up = p.y - _CloudBase, reach = turret.z * 2.5 + 900.0;
        float2 from = p.xz - turret.xy - _StormAfarWay.xy * (up * AloftTurretLeans);
        [branch] if (turret.z >= 60.0 && dot(from, from) <= reach * reach)
        {
            float rise = saturate(up / max(turret.w - _CloudBase, 1.0)), before = body;
            body = AfarColumn(body, from, p.y, turret.z * lerp(1.5, 0.85, smoothstep(0.0, 0.6, rise)), turret.w, turret.z * 1.05, min(joins, turret.z * AloftTurretJoins));
            float share = saturate((before - body) / (0.5 * turret.z));
            young = max(young, share);
            lumpy = lerp(lumpy, saturate(turret.z / AloftTurretLumps) + 0.25, share);
        }
    }
    return body;
}

float AloftAnvil(AfarStorm s, float3 q)
{
    float roof = s.top - AnvilOver;
    if (s.iced <= 0.0 || q.y > roof + 260.0 || q.y < roof - AnvilThickest - AnvilPouch - 300.0) return 0.0;
    float thick, spread = AfarIceAt(q.xz - s.way * AfarLeans, s.way, s.radius * AnvilSpreads, s.slice, s.pixel, thick) / AfarIceMost;
    if (spread <= 0.01) return 0.0;
    float2 pouch = SAMPLE_TEXTURE2D_LOD(_CloudFoot, sampler_CloudFoot, q.xz / (AnvilPouchWide * 4.0), 1.0).rg;
    float under = roof - lerp(AnvilThin, AnvilThickest, smoothstep(0.0, 0.55, spread * thick)) - AnvilPouch * spread * spread * (1.0 - (1.0 - pouch.r) * (1.0 - pouch.r));
    return s.iced * AnvilDense * spread * (0.35 + 0.65 * thick) * smoothstep(under - 70.0, under + 160.0, q.y) * smoothstep(roof + 160.0 * thick, roof - 140.0, q.y);
}

StormHere StormAloftAt(float3 p, float dist)
{
    StormHere here;
    [flatten] if (dist >= 0.0) StormFolds = 1.0;
    here.kept = 1.0;
    here.thick = 0.0;
    here.local = 1.0;
    here.storm = 0.0;
    [loop] for (int k = 0; k < (int)_StormAfarWay.w; k++)
    {
        float2 off = p.xz - _StormAfar[k].xy;
        float out_ = length(off) / _StormAfar[k].z, grown = _StormAfar[k].w;
        if (out_ >= AloftWide) continue;
        here.kept = min(here.kept, min(StormKeptBy(k, out_), 1.0 - grown * (1.0 - smoothstep(AloftClearsFrom, AloftWide, out_)) * smoothstep(_CloudBase + AloftMapFrom, _CloudBase + AloftMapTo, p.y)));
        float marched = AloftMarched(length(_StormAfar[k].xy - _WorldSpaceCameraPos.xz)), shown = dist < 0.0 ? grown : exp(-BodyComesByFar * (1.0 - marched) - BodyComesByAge * (1.0 - grown));
        if (marched <= 0.0 || grown <= 0.0) continue;
        AfarStorm s = AfarStormOf(k);
        s.pixel = dist < 0.0 ? 90.0 : max(dist * 0.002, 12.0);
        float3 q = float3(off.x, p.y, off.y);
        float lumpy = AfarLumpy(s, p.y), body = out_ < AfarClearsTo ? AfarBody(s, q) : 1e6, loose = 1e6, young = 0.0;
        [branch] if (k == 0) body = AloftTurretsAt(body, p, s.radius * AfarJoins, lumpy, young);
        [branch] if (body < AfarBareUpTo * lumpy)
        {
            loose = body - lumpy * AfarHeadsHigh * (1.0 - 0.8 * young) * AfarHeadsOf(q + s.slice * AfarHeads, AfarHeads, s.pixel);
            loose -= lumpy * AfarHeadsFineHigh * (1.0 + young) * AfarHeadsOf(q.zxy, AfarHeadsFine, s.pixel) * saturate(1.0 - loose / CrumbsWithin);
            [branch] if (loose < 500.0 && dist >= 0.0)
            {
                lumpy *= saturate(1.0 - loose / (0.6 * CrumbsWithin));
                loose -= AloftFinest * (1.0 + 0.6 * young) * AfarHeadsFinestHigh * lumpy * AfarHeadsOf(q.yzx, AfarHeadsFinest, s.pixel);
                [branch] if (dist < AloftFinestTill) loose -= BodyFinestHigh * lumpy * (1.0 - dist / AloftFinestTill) * AfarHeadsOf(q, BodyFinest, s.pixel);
                [branch] if (dist < AloftNearTill) loose -= AloftNearHigh * lumpy * (1.0 - dist / AloftNearTill) * AfarHeadsOf(q.zxy, AloftNearWide, s.pixel);
            }
        }
        float soft = AloftSoft + max(dist, 0.0) * AloftSoftAway + FootSoft * (1.0 - smoothstep(_CloudBase + 700.0, _CloudBase + 1700.0, p.y)), whole = smoothstep(soft * 0.4, -soft, loose),
            ice = AloftAnvil(s, q);
        float thick = shown * (dist < 0.0 ? max(BodyLightThick * smoothstep(120.0, -500.0, loose), ice * AnvilLightThick) : max(BodyThick * whole, ice));
        [branch] if (thick > here.thick)
        {
            float stands = (body - loose) / max(lumpy, 0.3);
            here.thick = thick;
            [flatten] if (dist >= 0.0)
            {
                StormFolds = ice > BodyThick * whole ? 1.0 : lerp(FoldsDark, 1.0, smoothstep(-650.0, 500.0, stands));
                AloftStands = ice > BodyThick * whole ? 0.0 : stands * (1.0 + 0.6 * young);
                AloftYoung = young;
            }
            here.storm = lerp(AloftStormy, StormyLeast, smoothstep(StormyLow, StormyTill, p.y - _CloudBase));
            here.local = saturate(0.25 + 0.6 * smoothstep(0.0, 0.8, (p.y - _CloudBase) / (s.top - _CloudBase)) + stands / 900.0 * 0.5);
        }
    }
    return here;
}

float StormShadeOnFloor(float3 p, float3 sun)
{
    float2 from = p.xz - _StormAfar[0].xy;
    float flat = max(length(sun.xz), 1e-3), radius = _StormAfar[0].z, top = _StormAfarWay.z;
    float2 way = sun.xz / flat;
    float toward = -dot(from, way), aside = abs(from.x * way.y - from.y * way.x), climbs = max(sun.y, 0.012) / flat;
    float tower = smoothstep(1.15 * radius, 0.7 * radius, aside) * smoothstep(-0.4 * radius, 0.6 * radius, toward) * smoothstep(top, top - 2200.0, p.y + (toward - 0.5 * radius) * climbs);
    float2 lies = from + way * ((top - p.y) / climbs) - _StormAfarWay.xy * AfarLeans;
    float along = dot(lies, _StormAfarWay.xy), across = lies.y * _StormAfarWay.x - lies.x * _StormAfarWay.y, part = along / (AnvilSpreads * radius * (along > 0.0 ? AfarIceReach : AfarIceBack));
    float ice = (1.0 - smoothstep(0.5, 1.0, length(float2(part, across / (AnvilSpreads * radius * AfarIceWide))))) * _StormAfarLife[0].z;
    return AloftShadeMost * _StormAfar[0].w * max(tower, 0.8 * ice);
}

float3 HeartsHeld(float lit)
{
    return _FlashColor.rgb * lerp(HeartSkirt, 1.0, saturate(lit)) * (lit / (1.0 + lit * HeartHeld));
}

float3 HeartWay(float3 p)
{
    float3 way = 0.0;
    [loop] for (int k = 0; k < AloftHearts; k++) way += (_FlashHearts[k].xyz - p) * (_FlashHearts[k].w / max(dot(_FlashHearts[k].xyz - p, _FlashHearts[k].xyz - p), 1.0));
    return normalize(float3(way.x, max(way.y, 0.08 * length(way.xz)), way.z) + float3(0.0, 1e-6, 0.0));
}

float3 HeartsInCloud(float3 p)
{
    float lit = 0.0;
    [loop] for (int k = 0; k < AloftHearts; k++)
    {
        float away = length(p - _FlashHearts[k].xyz);
        lit += _FlashHearts[k].w * exp(-away / HeartReach) / (1.0 + away * away / (HeartWide * HeartWide));
    }
    lit *= HeartGain * lerp(1.0, HeartYoung * exp(-max(p.y - _CloudBase - 700.0, 0.0) / 900.0) * 1.6, AloftYoung);
    return _FlashColor.rgb * lerp(HeartSkirt, 1.0, saturate(lit)) * (lit / (1.0 + lit * CloudHeartHeld) * lerp(HeartFold, HeartHead, smoothstep(-1400.0, 1500.0, AloftStands)));
}

float3 HeartsOnFloor(float3 p, float thin, float faces)
{
    float lit = 0.0;
    [loop] for (int k = 0; k < AloftHearts; k++)
    {
        float3 to = _FlashHearts[k].xyz - p;
        float away = length(to), over = smoothstep(-200.0, 900.0, to.y);
        float from = saturate(to.y / away * 0.6 + 0.3) * faces * exp(-away / FloorHeartReach) / (1.0 + away * away / (FloorHeartWide * FloorHeartWide));
        float under = thin * thin * exp(-away / UnderReach) / (1.0 + away * away / (UnderWide * UnderWide));
        lit += _FlashHearts[k].w * lerp(under * UnderGain, from * FloorHeartGain, over);
    }
    return HeartsHeld(lit);
}

#endif
