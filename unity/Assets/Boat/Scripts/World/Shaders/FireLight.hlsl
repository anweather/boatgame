// The fires' light on the ground, its grass and the smoke (X32, FireLights.cs): up to eight fires, each a place, a reach and a
// colour, falling off as a lamp as wide as the fire does and gone at its reach, wrapped round so a blade or a puff lit from the side still takes
// some, and flickering by each fire's own beat.
#ifndef BOAT_FIRE_LIGHT
#define BOAT_FIRE_LIGHT

float4 _FireLightAt[8];
float4 _FireLightOf[8];
float _FireLightSoft[8];

float FireLightFlicker(float slot, float t)
{
    return 0.78 + 0.12 * sin(t * 10.7 + slot * 2.3) + 0.07 * sin(t * 23.1 + slot * 1.1) + 0.06 * sin(t * 4.3 + slot * 0.7) + 0.04 * sin(t * 37.0 + slot);
}

half3 FireLightOn(float3 p, float3 n, float wrap, float t)
{
    half3 sum = half3(0.0, 0.0, 0.0);
    [unroll] for (int i = 0; i < 8; i++)
    {
        float reach = _FireLightAt[i].w;
        [branch] if (reach > 0.0)
        {
            float3 to = _FireLightAt[i].xyz - p;
            float d2 = dot(to, to);
            float r2 = reach * reach;
            [branch] if (d2 < r2)
            {
                float edge = 1.0 - d2 / r2;
                float facing = saturate((dot(n, to * rsqrt(max(d2, 1e-4))) + wrap) / (1.0 + wrap));
                sum += _FireLightOf[i].rgb * (edge * edge * facing * FireLightFlicker(_FireLightOf[i].w, t) / (d2 + max(_FireLightSoft[i], 1.0)));
            }
        }
    }
    return sum;
}

#endif
