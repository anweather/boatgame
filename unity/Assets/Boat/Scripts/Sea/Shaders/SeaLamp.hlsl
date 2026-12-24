// A raft's lamp in the water round her on a dark night (SeaLamp.cs, SEA_ALL_STARS_LAMP): its warm light goes in, loses its red on the way down and back, and comes up green round the logs;
// it lies on the small waves as a broken path toward the eye, and on foam as it is. It falls by the square of the distance and is gone at LampReach. Nothing of it is compiled into the sea
// drawn when no lamp burns.
#ifndef BOAT_SEA_LAMP
#define BOAT_SEA_LAMP

float4 _SeaLamp;
static const half3 LampWarm = half3(1.0, 0.57, 0.22);
static const float LampReach = 9.0, LampPathDown = 5.0, LampComesBack = 0.3, LampBrightest = 5.0;

float LampFalls(float d2)
{
    float share = d2 / (LampReach * LampReach), edge = saturate(1.0 - share * share);
    return _SeaLamp.w * edge * edge / max(d2, 0.09);
}

half3 LampOn(float3 p, float3 n)
{
    float3 to = _SeaLamp.xyz - p;
    float d2 = dot(to, to);
    [branch] if (d2 >= LampReach * LampReach) return 0.0;
    return LampWarm * (LampFalls(d2) * saturate(dot(n, to * rsqrt(d2)) * 0.8 + 0.2));
}

half3 LampInTheSea(float3 p, float3 n, float3 v, float rough, half3 absorbed)
{
    float3 to = _SeaLamp.xyz - p;
    float d2 = dot(to, to);
    [branch] if (d2 >= LampReach * LampReach) return 0.0;
    float3 l = to * rsqrt(d2), h = normalize(l + v);
    float falls = LampFalls(d2), nl = saturate(dot(n, l)), nh = saturate(dot(n, h)), lh = saturate(dot(l, h));
    float goesIn = nl * (1.0 - pow(1.0 - nl, 5.0)), comesOut = 1.0 - pow(1.0 - saturate(dot(n, v)), 5.0);
    half3 green = LampWarm * exp(-absorbed * LampPathDown) * (falls * goesIn * comesOut * LampComesBack);
    float d = nh * nh * (rough - 1.0) + 1.0;
    float shine = rough / (PI * d * d) * (0.02 + 0.98 * pow(1.0 - lh, 5.0)) * nl;
    return green + LampWarm * min(falls * shine, LampBrightest);
}

#endif
