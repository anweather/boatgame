// The wind at a place as the sea draws it (experiments #1183 and #1295). PlaceWind.cs does the same sums on the same
// numbers, with WindShadow.At and WindShadow.Gust: change both. In the lee of each tall island near the view the wind is
// a share of itself and gusts harder at the lee's edge. Each calm disc near it takes the wind away to a sharp edge, its
// water glass as a calm's is (Oily). Sea.shader includes this and gets back the gust, the wind, the calm and how much is
// left of the white the wind makes. It asks only while a lee or a disc is near: without -wind-shadow and -calm-discs
// nothing sets these numbers and it is never asked.
#ifndef BOAT_SEA_PLACE_WIND
#define BOAT_SEA_PLACE_WIND

#define PLACES_MOST 4

float4 _SeaPlaceWay;
float4 _SeaPlaceLee;
float4 _SeaPlaceEdge;
float4 _SeaPlaceCalm;
float4 _SeaPlaceLees[PLACES_MOST];
float4 _SeaPlaceDiscs[PLACES_MOST];
static const float WhiteByWind = 3.41;

float2 LeeAt(float2 xz)
{
    float share = 1.0, edge = 0.0;
    int count = min((int)_SeaPlaceWay.z, PLACES_MOST);
    [loop] for (int i = 0; i < count; i++)
    {
        float4 lee = _SeaPlaceLees[i];
        float2 d = xz - lee.xy;
        float heights = dot(d, _SeaPlaceWay.xy) / lee.z;
        float along = smoothstep(0.0, _SeaPlaceLee.x, heights) * (1.0 - smoothstep(_SeaPlaceLee.y, _SeaPlaceLee.z, heights));
        float aside = abs(d.y * _SeaPlaceWay.x - d.x * _SeaPlaceWay.y);
        float soft = max(_SeaPlaceEdge.x * lee.w, 1.0);
        float inside = 1.0 - smoothstep(lee.w - soft, lee.w + soft, aside);
        share = min(share, 1.0 - _SeaPlaceLee.w * along * inside);
        edge = max(edge, 4.0 * inside * (1.0 - inside) * along);
    }
    return float2(share, edge);
}

float WindKept(float2 xz)
{
    float kept = 1.0;
    int count = min((int)_SeaPlaceWay.w, PLACES_MOST);
    [loop] for (int i = 0; i < count; i++)
    {
        float4 disc = _SeaPlaceDiscs[i];
        float inside = 1.0 - smoothstep(disc.z - _SeaPlaceCalm.w, disc.z + _SeaPlaceCalm.w, length(xz - disc.xy));
        kept *= 1.0 - inside * disc.w;
    }
    return kept;
}

float PlaceWind(float2 xz, float squalled, inout float gust, inout float wind, inout float calmLevel, inout float calmRatio)
{
    float2 lee = LeeAt(xz);
    float swung = clamp(1.0 + (gust - squalled - 1.0) * (1.0 + _SeaPlaceEdge.y * lee.y), _SeaPlaceEdge.z, _SeaPlaceEdge.w);
    gust = lee.x * swung + squalled;
    wind = _SeaWind.w * gust;
    float kept = WindKept(xz);
    float here = max(_SeaWind.w, 0.1);
    calmLevel = max(calmLevel, saturate(1.0 - kept));
    calmRatio *= max(here + _SeaPlaceCalm.x * (kept - _SeaPlaceCalm.y), _SeaPlaceCalm.z) / here;
    return pow(max(lee.x, 0.0), WhiteByWind);
}

#endif
