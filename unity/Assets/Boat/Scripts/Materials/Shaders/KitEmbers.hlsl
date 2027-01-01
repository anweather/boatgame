// The coals of the kit's fires giving light of their own: a colour whose alpha is nought (Kit/KitEmbers.cs), in a material told that such may lie in it (_DetailAlbedoMapScale 2,
// Kit/Drawn/KitGlows.cs), is a coal: dark by itself, glowing with ash over it as brightly as the fire it lies by burns (Light/EmberBook.cs), less by day. Of every other dot it asks
// one number.
#ifndef BOAT_KIT_EMBERS_INCLUDED
#define BOAT_KIT_EMBERS_INCLUDED

#define KIT_EMBER_FIRES 16
float4 _KitEmbers;
float4 _KitEmberFires[KIT_EMBER_FIRES];

static const half3 KitEmberHot = half3(1.0, 0.11, 0.008), KitEmberCoal = half3(0.05, 0.035, 0.03);
static const half KitEmberBright = 0.9;
static const float KitEmberWide = 1.4;

half3 KitEmberGlow(float3 positionWS)
{
    half burns = 1.0;
    int fires = (int)_KitEmbers.y;
    for (int i = 0; i < KIT_EMBER_FIRES; i++)
    {
        if (i >= fires) break;
        float3 off = positionWS - _KitEmberFires[i].xyz;
        if (dot(off, off) < KitEmberWide * KitEmberWide) burns = _KitEmberFires[i].w;
    }
    half ash = 0.4 + 1.2 * KitNoise(positionWS * 5.3);
    return KitEmberHot * (KitEmberBright * burns * ash * (1.0 - _KitEmbers.x) * KitEmberBreath(positionWS) / 13.0);
}

void ApplyKitEmbers(float3 positionWS, inout SurfaceData surface)
{
    half ember = (1.0 - surface.alpha) * (_DetailAlbedoMapScale - 1.0);
    [branch] if (ember <= 0.01) return;
    surface.emission = max(surface.emission, KitEmberGlow(positionWS) * ember);
    surface.albedo = lerp(surface.albedo, KitEmberCoal, ember);
    surface.alpha = 1.0;
}

#endif
