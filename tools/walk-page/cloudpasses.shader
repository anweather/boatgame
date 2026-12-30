// The clouds' picture in three passes in place of the game's one (CloudPass.shader's Trace, whose sums these are, in its order), so no program is long for Windows' compiler: Airs, the air behind the clouds; Marches, the ray through them; Ends, the haze, the rain and the far storms over what the ray gathered. cloudkinds.mjs hands the ray's sums over in GatheredOnRay.
HLSLPROGRAM
#pragma fragment Airs

struct AirMet
{
    float4 air : SV_Target0;
    float4 breaks : SV_Target1;
};

AirMet Airs(Varyings i)
{
    AirMet o;
    Silver = _MoonSilver;
    float2 whole;
    float jitter;
    float3 d = TracedRay(floor(i.uv * TracedSize()), whole, jitter), sun = normalize(_SunDirection);
    DeckOnRay over;
    o.air.rgb = UnderDeck(d, Atmosphere(d, sun), sun, false, over);
    o.air.a = over.deck;
    o.breaks = float4(over.breaks, 0.0, 0.0, 1.0);
    return o;
}
ENDHLSL

HLSLPROGRAM
#pragma fragment Marches

TEXTURE2D(_CloudAirs); SAMPLER(sampler_CloudAirs);
TEXTURE2D(_CloudBreaks); SAMPLER(sampler_CloudBreaks);

struct Marched
{
    float4 light : SV_Target0;
    float4 rim : SV_Target1;
    float4 where_ : SV_Target2;
};

Marched Marches(Varyings i)
{
    Marched o;
    Silver = _MoonSilver;
    float2 whole;
    float jitter;
    float3 d = TracedRay(floor(i.uv * TracedSize()), whole, jitter);
    o.light = float4(0.0, 0.0, 0.0, 1.0);
    o.rim = 0.0;
    o.where_ = 0.0;
    if (UnderTheHorizon(d + float3(0.0, CloudsUnderTheHorizon, 0.0)) && !SeaOfCloudSeen()) return o;
    float4 air = 0.0;
    float breaks = 0.0;
    if (!SeaOfCloudSeen())
    {
        air = SAMPLE_TEXTURE2D_LOD(_CloudAirs, sampler_CloudAirs, i.uv, 0);
        breaks = SAMPLE_TEXTURE2D_LOD(_CloudBreaks, sampler_CloudBreaks, i.uv, 0).r;
    }
    GatheredOnRay = (CloudsGathered)0;
    GatheredOnRay.transmit = 1.0;
    Clouds(d, normalize(_SunDirection), whole + 0.5, jitter, air.rgb, air.a, breaks);
    CloudsGathered g = GatheredOnRay;
    o.light = float4(g.light, g.transmit);
    o.rim = float4(g.rim, g.weight);
    o.where_ = float4(g.far, g.high, SeaOfCloudSeen() ? g.floor : g.cast, g.storm);
    return o;
}
ENDHLSL

HLSLPROGRAM
#pragma fragment Ends

TEXTURE2D(_CloudAirs); SAMPLER(sampler_CloudAirs);
TEXTURE2D(_CloudBreaks); SAMPLER(sampler_CloudBreaks);
TEXTURE2D(_CloudLightMet); SAMPLER(sampler_CloudLightMet);
TEXTURE2D(_CloudRimMet); SAMPLER(sampler_CloudRimMet);
TEXTURE2D(_CloudWhereMet); SAMPLER(sampler_CloudWhereMet);

struct Ended
{
    float4 clouds : SV_Target0;
    float2 rays : SV_Target1;
};

float4 EndedOnRay(float2 uv, float3 d, float3 sun, float2 pixel, float jitter, float4 air)
{
    float4 light = SAMPLE_TEXTURE2D_LOD(_CloudLightMet, sampler_CloudLightMet, uv, 0), rim = SAMPLE_TEXTURE2D_LOD(_CloudRimMet, sampler_CloudRimMet, uv, 0);
    float4 where_ = SAMPLE_TEXTURE2D_LOD(_CloudWhereMet, sampler_CloudWhereMet, uv, 0);
    GatheredOnRay.light = light.rgb;
    GatheredOnRay.transmit = light.a;
    GatheredOnRay.rim = rim.rgb;
    GatheredOnRay.weight = rim.a;
    GatheredOnRay.far = where_.x;
    GatheredOnRay.high = where_.y;
    GatheredOnRay.cast = SeaOfCloudSeen() ? 0.0 : where_.z;
    GatheredOnRay.floor = SeaOfCloudSeen() ? where_.z : 0.0;
    GatheredOnRay.storm = where_.w;
    return Clouds(d, sun, pixel, jitter, air.rgb, air.a, SAMPLE_TEXTURE2D_LOD(_CloudBreaks, sampler_CloudBreaks, uv, 0).r);
}

Ended Ends(Varyings i)
{
    Ended o;
    Silver = _MoonSilver;
    float2 whole;
    float jitter;
    float3 d = TracedRay(floor(i.uv * TracedSize()), whole, jitter);
    o.clouds = float4(0.0, 0.0, 0.0, 1.0);
    o.rays = float2(1.0, CloudSeenNowhere * 0.001);
    bool below = UnderTheHorizon(d + float3(0.0, CloudsUnderTheHorizon, 0.0));
    if (below && !SeaOfCloudSeen()) return o;
    float3 sun = normalize(_SunDirection);
    float4 air = SAMPLE_TEXTURE2D_LOD(_CloudAirs, sampler_CloudAirs, i.uv, 0), clouds = EndedOnRay(i.uv, d, sun, whole + 0.5, jitter, air);
    [branch] if (!below && (clouds.a > CloudsLeftLeast || !SeaOfCloudSeen()))
    {
        float4 rain = Rain(d, jitter, air.rgb);
        clouds = SeaOfCloudSeen() ? float4(clouds.rgb + clouds.a * rain.rgb, rain.a * clouds.a) : float4(rain.rgb + rain.a * clouds.rgb, rain.a * clouds.a);
        clouds = BeforeStormsAfar(clouds, d, sun, air.rgb, air.a);
    }
    o.clouds = Sound(clouds);
    o.rays = float2(1.0, SeenThroughMist(CloudSeenAt, clouds.a) * 0.001);
    return o;
}
ENDHLSL
