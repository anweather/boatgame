// The light of a town under great caps (the town in the caps), handed on by World/CanopyLight.cs and all nothing until a town is shown:
// how much of the sky the caps over a place leave open (each cap a round lid, its share of the sky the view of a lid from a level
// ground), the lamps near it from a grid of cells so a place reads only the few that reach it, and, in a room, that room's own small
// lights and windows and no other's. Lifted from the kit bench's stand-in light (tools/kit-bench), so the game looks as its pictures do.
#ifndef BOAT_CANOPY_LIGHT_INCLUDED
#define BOAT_CANOPY_LIGHT_INCLUDED

#include "LampShade.hlsl"

#define CANOPIES_MOST 72
#define CANOPY_ROOMS 16

float4 _Canopies[CANOPIES_MOST];
float4 _CanopyShade;
float4 _CanopyPlace;
float4 _CanopyBurns;
float4 _CanopyDay;
float4 _CanopyGrid;
float4 _CanopyRoomAt[CANOPY_ROOMS];
float4 _CanopyRoomSize[CANOPY_ROOMS];
Texture2D<float4> _CanopyCells;
Texture2D<float4> _CanopyLamps;

bool CanopiesHere() { return _CanopyShade.x >= 1.0 || _CanopyBurns.w >= 1.0; }

half CanopyOpen(float3 positionWS, half3 normalWS)
{
    int count = (int)_CanopyShade.x;
    if (count < 1) return 1.0;
    float3 at = positionWS - _CanopyPlace.xyz;
    float open = 1.0;
    [loop] for (int k = 0; k < count; k++)
    {
        float3 to = _Canopies[k].xyz - at;
        float r = _Canopies[k].w;
        if (to.y < 0.05) continue;
        float d = dot(to.xz, to.xz), h = to.y * to.y, s = h + d + r * r;
        float hidden = 0.5 * (1.0 - (h + d - r * r) / sqrt(max(s * s - 4.0 * r * r * d, 1e-4)));
        open *= 1.0 - saturate(hidden);
    }
    return lerp(_CanopyShade.y, 1.0, open) * lerp(1.0, _CanopyShade.z, saturate(-normalWS.y));
}

float CanopyRoomOf(float3 positionWS)
{
    int count = (int)_CanopyPlace.w;
    [loop] for (int k = 0; k < count; k++)
    {
        float4 at = _CanopyRoomAt[k], size = _CanopyRoomSize[k];
        float3 d = positionWS - at.xyz;
        float2 way = float2(cos(at.w), sin(at.w));
        if (abs(d.x * way.x + d.z * way.y) > size.x || abs(d.z * way.x - d.x * way.y) > size.z) continue;
        if (d.y < -0.4 || d.y > size.y) continue;
        return size.w;
    }
    return -1.0;
}

half3 CanopyLamps(float3 positionWS, half3 normalWS, float room)
{
    half3 sum = room > 0.5 ? half3(1.0, 0.84, 0.68) * (_CanopyDay.w * (0.8 + 1.6 * saturate(-normalWS.y))) : half3(0.0, 0.0, 0.0);
    float3 at = positionWS - _CanopyPlace.xyz;
    float2 cell = floor((at.xz - _CanopyGrid.xy) * _CanopyShade.w);
    if (any(cell < 0.0) || any(cell >= _CanopyGrid.zw)) return sum;
    int most = (int)_CanopyBurns.w;
    float bounced = room > 0.5 ? 0.42 : 0.25, least = room > 0.5 ? 0.24 : 0.0;
    [loop] for (int k = 0; k < most; k++)
    {
        float which = _CanopyCells.Load(int3((int)cell.x * most + k, (int)cell.y, 0)).r;
        if (which < 0.5) break;
        float4 lamp = _CanopyLamps.Load(int3((int)(which - 0.5), 0, 0));
        float4 burns = _CanopyLamps.Load(int3((int)(which - 0.5), 1, 0));
        float of = floor(burns.w * 0.25), kind = burns.w - 4.0 * of;
        if (abs(of - room) > 0.5) continue;
        float3 to = lamp.xyz - at;
        float d2 = dot(to, to), reach2 = lamp.w * lamp.w, edge = saturate(1.0 - d2 * d2 / (reach2 * reach2));
        if (edge <= 0.0) continue;
        bool daylit = kind > 0.5 && kind < 1.5;
        float back = daylit ? 0.1 : bounced;
        half facing = max(saturate(dot(normalWS, to / sqrt(max(d2, 1e-4))) * (1.0 - back) + back), daylit ? 0.04 : least);
        #if defined(LAMP_SHADE)
        [branch] if (!daylit && facing > 0.0) facing *= lerp(0.5 * back, 1.0, LampShadeAt(lamp.xyz + _CanopyPlace.xyz, positionWS));
        #endif
        half3 strength = kind < 0.5 ? _CanopyBurns.xxx : kind < 1.5 ? _CanopyDay.rgb : _CanopyBurns.yyy;
        sum += burns.rgb * strength * (facing * edge * edge / (daylit ? 1.2 * d2 + 1.6 : room > 0.5 ? 1.5 * d2 + 0.8 : d2 + 0.35));
    }
    return sum;
}

#endif
