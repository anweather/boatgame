// The stone warm water lays down and the limestone it comes out of (brief 419, _ROCK_POOLS of BrokenCliff.shader; the sea bench draws by it too).
// Each corner says how wet the stone is (under DryStone no water comes any more), how old it looks, which part it is (0 a wall that hangs under a
// rim, 1 a rim or a floor, 2 the slope between the basins, 3 the limestone) and how open it lies. New stone is white, slow water leaves cream, ochre
// and rust, dry stone goes grey; the walls hang in curtains and organ folds, the slopes carry rims a hand high. What is too fine for the eye is left
// out before it is asked for.
#ifndef BOAT_POOL_ROCK
#define BOAT_POOL_ROCK

static const float DryStone = 0.2;
static const float3 NewStone = float3(0.86, 0.835, 0.77), CreamStone = float3(0.76, 0.655, 0.49), OchreStone = float3(0.54, 0.31, 0.105);
static const float3 UnderRim = float3(0.66, 0.84, 1.1);
static const float3 RustStone = float3(0.3, 0.125, 0.045), GreyStone = float3(0.34, 0.32, 0.28), StainedStone = float3(0.13, 0.12, 0.1);

float PoolHash(float3 p)
{
    p = frac(p * float3(0.1031, 0.1030, 0.0973));
    p += dot(p, p.yxz + 33.33);
    return frac((p.x + p.y) * p.z);
}

float PoolNoise(float3 p)
{
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float4 low = float4(PoolHash(i), PoolHash(i + float3(1, 0, 0)), PoolHash(i + float3(0, 1, 0)), PoolHash(i + float3(1, 1, 0)));
    float4 high = float4(PoolHash(i + float3(0, 0, 1)), PoolHash(i + float3(1, 0, 1)), PoolHash(i + float3(0, 1, 1)), PoolHash(i + float3(1, 1, 1)));
    float4 at = lerp(low, high, f.z);
    float2 y = lerp(at.xz, at.yw, f.x);
    return lerp(y.x, y.y, f.y) * 2.0 - 1.0;
}

float PoolSeen(float across, float footprint)
{
    return saturate(across / max(footprint, 1e-4) * 0.5 - 0.5);
}

float PoolFolds(float3 p, float footprint)
{
    float bent = 0.5 * PoolNoise(p * float3(0.5, 0.25, 0.5));
    float broad = PoolSeen(0.9, footprint), fine = PoolSeen(0.28, footprint), sum = 0.0;
    [branch] if (broad > 0.0) sum += broad * 0.16 * (1.0 - abs(PoolNoise(float3(p.x * 1.5 + bent, p.y * 0.16, p.z * 1.5 - bent))) * 2.0);
    [branch] if (fine > 0.0) sum += fine * 0.045 * (1.0 - abs(PoolNoise(float3(p.x * 4.7 + bent, p.y * 0.13, p.z * 4.7))) * 2.0);
    return sum;
}

float PoolRims(float3 p, float footprint)
{
    float each = 0.34, seen = PoolSeen(each, footprint), small = PoolSeen(0.1, footprint), sum = 0.0;
    [branch] if (seen <= 0.0) return 0.0;
    [branch] if (small > 0.0)
    {
        float g = frac(p.y / 0.085 + 1.3 * PoolNoise(p * float3(2.6, 0.0, 2.6)) + 0.6 * PoolNoise(p * float3(8.0, 0.0, 8.0)));
        sum = small * 0.018 * smoothstep(0.0, 0.8, g) * smoothstep(1.0, 0.86, g);
    }
    float q = p.y / each + 1.6 * PoolNoise(float3(p.x, 0.0, p.z) * 0.7) + 0.5 * PoolNoise(float3(p.x, 3.0, p.z) * 2.3);
    float f = frac(q);
    return sum + seen * 0.05 * smoothstep(0.0, 0.82, f) * smoothstep(1.0, 0.9, f);
}

float PoolGrain(float3 p, float footprint)
{
    float seen = PoolSeen(0.12, footprint);
    [branch] if (seen <= 0.0) return 0.0;
    return seen * (0.004 * PoolNoise(p * 11.0) + 0.002 * PoolNoise(p * 31.0));
}

float PoolHigh(float3 p, float hangs, float slopes, float footprint)
{
    return PoolFolds(p, footprint) * hangs + PoolRims(p, footprint) * slopes + PoolGrain(p, footprint);
}

float PoolFlash(float3 n, float3 toSun, float3 toEye)
{
    return 0.4 * pow(saturate(dot(n, normalize(toSun + toEye))), 14.0) * saturate(toSun.y * 6.0);
}

float3 PoolColour(float old)
{
    float3 c = lerp(NewStone, CreamStone, smoothstep(0.12, 0.42, old));
    c = lerp(c, OchreStone, smoothstep(0.42, 0.7, old));
    return lerp(c, RustStone, smoothstep(0.66, 0.98, old));
}

BrokenRock PoolRockOf(BrokenStone stone, float3 local, float3 n, float wet, float old, float part, float lies, float footprint)
{
    BrokenRock rock;
    rock.colour = half3(0.0, 0.0, 0.0);
    rock.bump = float3(0.0, 0.0, 0.0);
    rock.wet = 0.0;
    bool crag = part > 2.5;
    float steep = 1.0 - smoothstep(0.45, 0.85, n.y), hangs = crag ? 0.0 : steep, slopes = crag ? 0.0 : part > 1.5 ? 1.0 : part > 0.5 ? 0.25 : 0.55 * smoothstep(0.28, 0.5, n.y);
    float e = max(0.03, footprint * 0.6), here = PoolHigh(local, hangs, slopes, footprint);
    float east = PoolHigh(local + float3(e, 0, 0), hangs, slopes, footprint), up = PoolHigh(local + float3(0, e, 0), hangs, slopes, footprint);
    rock.bump = (float3(east, up, PoolHigh(local + float3(0, 0, e), hangs, slopes, footprint)) - here) / e;
    float broad = PoolNoise(local / 9.0), runs = PoolNoise(float3(local.x * 0.9, local.y * 0.09, local.z * 0.9)), small = PoolSeen(0.5, footprint) * PoolNoise(local * float3(2.1, 0.5, 2.1));
    [branch] if (crag)
    {
        float beds = PoolNoise(float3(local.x * 0.03, local.y * 0.55, local.z * 0.03)), stain = saturate(runs * 1.6 - 0.25);
        float3 c = lerp(stone.old, stone.pale, saturate(0.45 + 0.5 * old * broad + 0.35 * beds));
        c = lerp(c, stone.dark, 0.75 * stain * steep);
        c = lerp(c, OchreStone * 0.8, 0.8 * smoothstep(0.1, 0.7, wet + 0.3 * runs));
        float grows = smoothstep(0.62, 0.8, n.y + 0.12 * broad) * (1.0 - smoothstep(0.2, 0.5, wet));
        rock.colour = lerp(c, lerp(stone.turfDeep, stone.turfPale, saturate(0.5 + 0.5 * broad)), grows) * (1.0 + 0.12 * small);
        rock.bump += 0.5 * PoolSeen(1.2, footprint) * float3(PoolNoise(local * float3(0.8, 0.3, 0.8)), beds, PoolNoise(local * float3(0.8, 0.3, 0.8) + 9.0)) * steep;
        rock.wet = 0.25 + 0.6 * smoothstep(0.3, 0.8, wet);
        return rock;
    }
    float dry = 1.0 - smoothstep(DryStone - 0.04, DryStone + 0.05, wet + 0.03 * broad);
    float bare = part > 0.5 && part < 1.5 ? 0.1 : 0.0, streaks = (0.22 * max(runs, 0.0) + 0.07 * small) * lerp(0.25, 1.0, steep);
    float aged = saturate(old * 0.72 + 0.09 * broad + streaks + 0.05 * steep - bare);
    float3 laid = PoolColour(aged);
    float3 grey = lerp(GreyStone * (1.0 + 0.25 * broad), StainedStone, saturate(0.15 + 0.7 * runs * steep + 0.08 * small));
    grey = lerp(grey, float3(0.16, 0.17, 0.07), 0.55 * smoothstep(0.1, 0.55, broad) * smoothstep(0.6, 0.9, n.y));
    rock.colour = lerp(laid, grey, dry) * (1.0 - 0.35 * saturate(0.03 - here) / 0.1 * hangs);
    float film = (1.0 - dry) * saturate(0.35 + 0.9 * wet + 0.5 * runs);
    float under = steep * smoothstep(0.985, 0.8, lies) * (1.0 - dry), threads = smoothstep(0.25, 0.75, runs + 0.4 * small) * steep * (1.0 - dry);
    rock.colour = lerp(rock.colour, rock.colour * UnderRim, under * 0.75);
    rock.colour = lerp(rock.colour, NewStone * 1.04, 0.55 * threads * smoothstep(0.7, 0.2, aged));
    rock.wet = lerp(0.12, 1.6, film * lerp(0.5, 1.0, steep));
    return rock;
}

#endif
