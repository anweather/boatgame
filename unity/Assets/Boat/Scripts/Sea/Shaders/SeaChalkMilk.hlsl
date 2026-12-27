// The sea made milky by a fresh fall of chalk (#1660): fine chalk hanging in the water before the scar, thickest at its fan and torn into tongues at its edge.
// _SeaChalkMilk is the middle (x, z), how far it reaches and how thick it is (LandPlan/MilkyFall). Compiled in (SEA_MET, LooksCompiled) only
// while something of the kind is about, and stepped over where there is no such scar.
#ifndef BOAT_SEA_CHALK_MILK
#define BOAT_SEA_CHALK_MILK

#ifdef SEA_MET
float4 _SeaChalkMilk;

static const half3 ChalkAbsorbs = half3(0.06, 0.06, 0.07), ChalkScatters = half3(0.2, 0.17, 0.14);

half SeaChalkMilk(float2 at, inout half3 absorbed, inout half3 scattered)
{
    float2 off = at - _SeaChalkMilk.xy;
    float far = length(off) / max(_SeaChalkMilk.z, 1.0);
    if (far > 1.5) return 0.0;
    float torn = 0.3 * WashNoise(off / 13.0, 3.0) + 0.14 * WashNoise(off / 4.7, 5.0);
    half milk = _SeaChalkMilk.w * smoothstep(1.0, 0.2, far + torn);
    absorbed += ChalkAbsorbs * milk;
    scattered += ChalkScatters * milk;
    return milk;
}
#endif

#endif
