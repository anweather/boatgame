// The light of the cloud on an island's peak along one look through it, marched once for both its uses: PeakCap.shader draws it over what lies beyond
// it, and lays it in a small picture by direction that all that stands in the cloud takes its colour from (Air/Shaders/PeakCloud.hlsl), so the two
// can never differ. Included after SkyCommon.hlsl and PeakCapForm.hlsl.
#ifndef BOAT_PEAK_CAP_MARCH
#define BOAT_PEAK_CAP_MARCH

static const float CapNear = 4.0, CapEnds = 0.02, CapFound = 0.985;
static const float CapFine = 18.0, CapFineFar = 0.0015, CapStride = 3.0, CapSunFirst = 18.0, CapSunGrows = 2.4, CapLightLeast = 0.03;
static const float CapSkyKept = 0.85, CapDeepens = 2.5, CapSeeps = 0.4, CapFootShade = 0.62, CapRockShade = 0.02, CapPulled = 0.998;
static const float3 CapGrey = float3(0.84, 0.98, 1.2);
static const float CapGreyFoot = 0.52, CapGreyCrown = 0.95;
static const int CapSteps = 64, CapSunSteps = 3;
static const float CapSunLow = 0.45, CapSunLowWhole = 0.25;

bool CapOwnFront()
{
#ifdef SKY_POUR
    return true;
#else
    return _PeakCap.w > ClothCap;
#endif
}

float CapUnderCast()
{
    float whole;
    return SeaOfCloudSeen() ? 0.0 : CastShare(_PeakCapAt.xz, whole);
}

float CapToSun(float3 q, float3 toSun, float rock)
{
    float depth = 0.0, step = CapSunFirst, t = 0.0;
    int steps = toSun.y < CapSunLow ? CapSunSteps + 1 : CapSunSteps;
    [loop] for (int j = 0; j < steps; j++)
    {
        float local, whole = j < CapSunSteps ? 1.0 : smoothstep(CapSunLow, CapSunLowWhole, toSun.y);
        float3 at = q + toSun * (t + step * 0.5);
        float envelope = CapFormed(at, local);
        if (envelope >= CapLeast) depth += HeapStuff(envelope, local, CapFlowed(at) * CapGrain(), -1.0) * step * CapStuff(CapTail(at)) * whole;
        [branch] if (rock > 0.0) depth += (1.0 - CapGround(at)) * step * CapRockShade * rock * whole;
        t += step;
        step *= CapSunGrows;
    }
    return depth;
}

float3 CapLateLit(float3 l, float y, float3 d, float3 sun, float mu, float dist, float od, float local, float dens, float kept)
{
    [branch] if (_Afterglow.x > 0.0) l = GlowComesIn(l, (SeaOfCloudSeen()
        ? GlowFromAbove(GlowAllRound(d, sun), d, sun, float3(0.0, y, 0.0), dist, exp(-od), local, 0.0)
        : GlowOnCloud(d, sun, float3(0.0, y, 0.0), dist, od, local, 0.0)) * kept);
    [branch] if (Silver > 0.0) l = lerp(l, SilverCloud(mu, od, local, dens, SunAt(y, sun) * _CloudLight * kept), Silver);
    return l;
}

float3 CapLit(float y, float3 d, float3 sun, float mu, float od, float local, float cast)
{
    float phase = lerp(Phase(mu, -0.15), Phase(mu, 0.7), 0.45), body = lerp(1.0, LowSunBody, RaysShown(sun));
    float high = smoothstep(0.3, 0.7, sun.y), rim = _CloudRim.x * GlowLeaves() * smoothstep(0.2, 0.9, mu);
    float rimLobe = rim > 0.0 ? RimComesIn() * GlowLeaves() * _CloudRim.z * Phase(mu, _CloudRim.y) * smoothstep(0.2, 0.5, mu) : 0.0;
    float whole = od;
    od = lerp(od, min(od, FluffNoonDeepest), high) * (1.0 + CapDeepens * rim);
    float kept = 1.0 - (1.0 - RimBodyKept) * rim, gold = _CloudGold.x, front = FacesTheSun(mu) * gold, skyKept = lerp(1.0, lerp(CapSkyKept, FrontSkyKept, front), gold);
    float sunlit = lerp(max(exp(-od), FluffFloor * exp(-0.22 * od) * body * kept), GoldInFront(od), front) * phase + rimLobe * exp(-_CloudRim.w * od);
    sunlit = HighSunLit(sunlit, HighSunHeld(phase, sun), whole, HighSunIntoHeart(mu, sun), 0.0);
    float seep = (1.0 - exp(-0.5 * od)) / (1.0 + 0.35 * od) * CapSeeps;
    float3 ambient = lerp(_AmbientBottom, _AmbientTop, saturate(0.3 + local)) * lerp(CapFootShade, 1.0, saturate(local * 1.4))
        * (0.6 + 0.4 * exp(-0.3 * od)) * lerp(0.5, 1.0, _SunDim) * skyKept;
    float3 sunAtIt = SunAt(y, sun), sunHere = Golden(sunAtIt, gold, front);
    float neutral = FluffTopWhite * high;
    sunHere = lerp(sunHere, dot(sunHere, Luminance709), neutral);
    ambient = lerp(ambient, dot(ambient, Luminance709) * FluffShadeTint, neutral);
    float3 l = GoldHeld(sunHere * _CloudLight * (sunlit + seep * body * skyKept) + ambient, gold, front);
    l *= 1.0 + GatherTopLift * saturate(local * 1.6 - 0.5) * smoothstep(0.25, 0.6, sun.y);
    float3 grey = dot(_AmbientTop, Luminance709) * CapGrey * lerp(CapGreyFoot, CapGreyCrown, saturate(local + 0.4 * exp(-0.5 * od)));
    return lerp(l, grey, cast);
}

float CapMarched(float3 d, float3 sun, float turn, float cast, bool grounded, out float3 light, out float begins)
{
    float3 along, aside, o, l;
    float start, end, transmit = 1.0;
    light = 0.0;
    CapAlong(d, along, aside, o, l, start, end);
    begins = end;
    if (end <= start) return 1.0;
    float3 lightFrom = _Afterglow.x > 0.0 ? GlowWay(sun, false) : sun, toSun = float3(dot(lightFrom, aside), lightFrom.y, dot(lightFrom, along));
    float fine = max(CapFine + start * CapFineFar, (end - start) / (CapSteps * (_PeakCap.w > ClothCap ? ClothFiner : 1.8))), t = start + fine * turn, mu = dot(d, sun);
    float3 last = 0.0;
    float unlit = 0.0;
    bool lit = false, found = false;
    float first = t;
    int close = 0;
    [loop] for (int k = 0; k < CapSteps; k++)
    {
        if (t > end || transmit < CapEnds) break;
        float local;
        float3 q = o + l * t;
        float envelope = CapFormed(q, local);
        [branch] if (envelope < CapLeast)
        {
            t += close > 0 ? fine : fine * CapStride;
            close--;
            continue;
        }
        [branch] if (close <= 0 && t > first)
        {
            close = (int)CapStride;
            t = max(t - fine * (CapStride - 1.0), first);
            continue;
        }
        close = (int)CapStride;
        float ground = grounded ? CapGround(q) : 1.0;
        if (ground <= 0.0) break;
        float dens = HeapStuff(envelope, local, CapFlowed(q) * CapGrain(), t * CapNear) * ground;
        [branch] if (dens > 0.001)
        {
            float tr = exp(-dens * CapStuff(CapTail(q)) * fine), share = transmit * (1.0 - tr);
            unlit += share;
            [branch] if (!lit || unlit >= CapLightLeast)
            {
                unlit = 0.0;
                float y = q.y + _PeakCapAt.y, rock = smoothstep(0.2, 0.9, mu) * RaysShown(sun) * CapGround(q), od = CapToSun(q, toSun, rock);
                last = CapLateLit(CapLit(y, d, sun, mu, od, local, cast), y, d, sun, mu, t, od, local, dens, 1.0 - cast);
                lit = true;
            }
            light += share * last;
            transmit *= tr;
            [branch] if (!found && transmit < CapFound)
            {
                begins = CapOwnFront() ? t : end;
                found = true;
            }
        }
        t += fine;
    }
    float through = HighSunThrough(saturate((transmit - CapEnds) / (1.0 - CapEnds)), lerp(Phase(mu, -0.15), Phase(mu, 0.7), 0.45)) * HighSunBeside(mu, sun);
    light += dot(SunAt(_PeakCapAt.y + _PeakCapAt.w, sun), Luminance709) * _CloudLight * through * (1.0 - cast);
    return transmit;
}

float CapCovers(float transmit)
{
    return saturate((1.0 - transmit) / (1.0 - CapEnds));
}

float3 CapByNight(float3 seen, float3 d, float3 sun)
{
    [branch] if (StarlitShare() > 0.0) seen = Starlit(seen, Atmosphere(d, sun) + NightGlowAt(d));
    return seen;
}

#endif
