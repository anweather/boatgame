// A building's rooms lit from within (C66, the owner: "Darker away from the door"): a face the kit drew as indoors carries its shade in its renderer's rendering layers (KitDrawn: near, far or farthest from a doorway), and the sky's light on it is that shade of what it would be; inside one of the rooms the city has near the view (CityIndoorsShown: a box a room, its doorways, its hearth and a lamp) the sky's light instead falls off from the nearest doorway to the room's deepest (C69, the owner: "dim room, bright by the door": as the square of a light's fall-off, so the room is dim past a pool of daylight by the door and the hearth lights what is near it, not the whole room), the daylight through the doorway lights what faces it, and the hearth and the lamp light what is round them, warm and falling off with no shadow, the hearth's embers also glowing faintly as far as the room's back (C73, the owner: "a little lighter at the back"; _KitHearthGlow: its reach, its share, and the brightest hearth that glows so, the day's embers: a hearth burning brighter after dark lights only what is near it); a face drawn outdoors is lit as Lit lights it. A renderer carrying KitRoomed (the starting village's homes, C149: the round huts and the long houses) has no shade of its own: a face of it is lit as indoors where it lies in one of the rooms (a box, or a circle where the room's size.z is below zero, its radius size.x) and below the wall's top (the door's w) more than KitRoomBand in from the wall, or within KitRoomBand of the wall or above its top and facing the room's middle at eye height; any other face of it is outdoors; in such a room the sunlit ground's warm light comes in at the door and falls off as the sky's does (KitDoorBounce), so the room's front is warm and its back cooler; where the open shade is darkened (_KitRoomsLifted, how many times, -shade-kept, #1644) a room is lifted by as much, never past the open shade, so it stays as bright as it was; the kit's thatch (the plants' shader, its roofs drawn carrying KitRoomed) is lit so too where its underside lies in a room. A room may also have up to KIT_PANES windows (_KitRoomPane: where each is, w its width as a share of a doorway's; the stilt quarter's homes), each letting the sky in as a doorway does but less far; none are read while _KitPanes is zero, so a room that hands none is lit as it was.
#ifndef BOAT_KIT_INDOORS_INCLUDED
#define BOAT_KIT_INDOORS_INCLUDED

#define KIT_ROOMS 16
#define KIT_PANES 4

float4 _KitRoomAt[KIT_ROOMS];
float4 _KitRoomSize[KIT_ROOMS];
float4 _KitRoomDoor[KIT_ROOMS];
float4 _KitRoomDoorTwo[KIT_ROOMS];
float4 _KitRoomFire[KIT_ROOMS];
float4 _KitRoomLamp[KIT_ROOMS];
float4 _KitRoomPane[KIT_ROOMS * KIT_PANES];
float _KitPanes;
float _KitRooms;
float4 _KitIndoorShades;
float4 _KitIndoorReach;
float4 _KitHearthGlow;
float _KitRoomsLifted;

static const uint KitIndoorNear = 256u;
static const uint KitIndoorFar = 512u;
static const uint KitIndoorFarthest = 1024u;
static const half3 KitFireColour = half3(1.0, 0.52, 0.22);
static const half3 KitLampColour = half3(1.0, 0.7, 0.4);

half KitFalls(float d, float reach)
{
    float r = d / max(reach, 1e-3);
    return 1.0 / (1.0 + r * r);
}

half KitFallsSteep(float d, float reach)
{
    half f = KitFalls(d, reach);
    return f * f;
}

half3 KitGlow(float3 p, half3 n, float4 fire)
{
    float3 to = fire.xyz - p;
    float d = length(to);
    half facing = saturate((dot(n, to / max(d, 1e-3)) + 0.6) / 1.6);
    return KitFireColour * ((fire.w <= _KitHearthGlow.z ? fire.w : 0.0) * _KitHearthGlow.y * KitFalls(d, _KitHearthGlow.x) * facing);
}

half3 KitWarm(float3 p, half3 n, float4 light, float reach, half3 colour)
{
    float3 to = light.xyz - p;
    float d = length(to);
    half facing = saturate((dot(n, to / max(d, 1e-3)) + 0.35) / 1.35);
    return colour * (light.w * KitFallsSteep(d, reach) * facing);
}

static const uint KitRoomed = 8192u;
static const float KitRoomBand = 0.25;
static const half3 KitDoorBounce = half3(0.30, 0.20, 0.11);

#if defined(DARK_PLACES)
static half3 kitRoomFires = half3(0.0, 0.0, 0.0);
#endif

half RoomLifted(half shade) { return min(shade * max(_KitRoomsLifted, 1.0), max(shade, 1.0)); }

void KitRoomLit(int i, float3 p, half3 n, bool bounced, out half sky, out half3 lit)
{
    float4 door = _KitRoomDoor[i];
    float near = distance(p, door.xyz);
    half from = KitFallsSteep(near, _KitIndoorReach.x);
    float3 toDoor = (door.xyz - p) / max(near, 1e-3);
    if (_KitRoomDoorTwo[i].w > 0.5)
    {
        float other = distance(p, _KitRoomDoorTwo[i].xyz);
        half fromOther = KitFallsSteep(other, _KitIndoorReach.x);
        if (fromOther > from)
        {
            from = fromOther;
            toDoor = (_KitRoomDoorTwo[i].xyz - p) / max(other, 1e-3);
        }
    }
    sky = lerp(RoomLifted(_KitIndoorShades.w), 1.0, from);
    lit = SampleSH(toDoor) * (_KitIndoorReach.w * from * saturate(dot(n, toDoor)));
    if (bounced) lit += KitDoorBounce * (from * dot(SampleSH(half3(0.0, 1.0, 0.0)), half3(0.3, 0.59, 0.11)));
    for (int k = 0; k < KIT_PANES; k++)
    {
        if (_KitPanes < 0.5) break;
        float4 pane = _KitRoomPane[i * KIT_PANES + k];
        if (pane.w <= 0.0) break;
        float away = distance(p, pane.xyz);
        half through = KitFallsSteep(away, _KitIndoorReach.x * pane.w);
        half3 toPane = (pane.xyz - p) / max(away, 1e-3);
        sky += (1.0 - sky) * through;
        lit += SampleSH(toPane) * (_KitIndoorReach.w * min(pane.w, 1.0) * through * saturate(dot(n, toPane)));
    }
    lit *= max(_KitRoomsLifted, 1.0);
    #if defined(DARK_PLACES)
    kitRoomFires = KitWarm(p, n, _KitRoomFire[i], _KitIndoorReach.y, KitFireColour) + KitGlow(p, n, _KitRoomFire[i]) + KitWarm(p, n, _KitRoomLamp[i], _KitIndoorReach.z, KitLampColour);
    #endif
    lit += KitWarm(p, n, _KitRoomFire[i], _KitIndoorReach.y, KitFireColour);
    lit += KitGlow(p, n, _KitRoomFire[i]);
    lit += KitWarm(p, n, _KitRoomLamp[i], _KitIndoorReach.z, KitLampColour);
}

bool KitInRoom(int i, float3 p, half3 n)
{
    float4 at = _KitRoomAt[i];
    float4 size = _KitRoomSize[i];
    float3 d = p - at.xyz;
    float round = size.x + abs(size.z) + 2.0 * KitRoomBand;
    [branch] if (d.y < -0.4 || d.y > size.y || dot(d.xz, d.xz) > round * round) return false;
    float across = d.x * at.w + d.z * size.w;
    float along = d.z * at.w - d.x * size.w;
    float past = size.z < 0.0 ? length(d.xz) - size.x : max(abs(across) - size.x, abs(along) - size.z);
    if (past > KitRoomBand) return false;
    if (past < -KitRoomBand && d.y < _KitRoomDoor[i].w) return true;
    return dot(n, at.xyz + float3(0.0, 1.0, 0.0) - p) > 0.0;
}

bool KitIndoors(float3 p, half3 n, out half sky, out half3 lit)
{
    sky = 1.0;
    lit = half3(0.0, 0.0, 0.0);
    uint layers = GetMeshRenderingLayer();
    int rooms = (int)_KitRooms;
    if ((layers & (KitIndoorNear | KitIndoorFar | KitIndoorFarthest)) == 0u)
    {
        if ((layers & KitRoomed) == 0u) return false;
        for (int r = 0; r < KIT_ROOMS; r++)
        {
            if (r >= rooms) break;
            if (!KitInRoom(r, p, n)) continue;
            KitRoomLit(r, p, n, true, sky, lit);
            return true;
        }
        return false;
    }
    sky = RoomLifted((layers & KitIndoorNear) != 0u ? _KitIndoorShades.x : (layers & KitIndoorFar) != 0u ? _KitIndoorShades.y : _KitIndoorShades.z);
    for (int i = 0; i < KIT_ROOMS; i++)
    {
        if (i >= rooms) break;
        float4 at = _KitRoomAt[i];
        float4 size = _KitRoomSize[i];
        float3 d = p - at.xyz;
        float across = d.x * at.w + d.z * size.w;
        float along = d.z * at.w - d.x * size.w;
        if (abs(across) > size.x || abs(along) > size.z || d.y < -0.4 || d.y > size.y) continue;
        KitRoomLit(i, p, n, false, sky, lit);
        return true;
    }
    return true;
}

#endif
