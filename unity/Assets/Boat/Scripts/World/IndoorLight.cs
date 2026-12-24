using UnityEngine;

// The light of the rooms near the view as the building kit's shader reads it (C66, Shaders/KitIndoors.hlsl): how dark the sky's light is on a face drawn indoors by its shade (near, far, farthest from a doorway, and the deepest of a lit room) and how far the doorway's daylight, a hearth's and a lamp's light reach and the hearth's faint glow to the room's back (Reaches, set by the city's look with its first material); and up to Rooms rooms, each a box, its doorways, its hearth and its lamp with how bright each burns (Lit, set by the city's rooms a few times a second), or none (None), with up to Panes windows each (Windows: Rooms times Panes of them, a room's together, where each is and its width as a share of a doorway's, zero for none); how many times the open shade outside has been darkened (Lifted, from the sky, #1644), so a room is lifted by as much and stays as bright as it was; a renderer carrying Roomed in its rendering layers is lit as indoors only where its faces lie inside one of those rooms (the starting village's homes, C149: a room a box, or round where its size's z is below zero).
public static class IndoorLight
{
    public const int Rooms = 16, Panes = 4;
    public const uint Roomed = 1u << 13;

    static readonly int ShadesId = Shader.PropertyToID("_KitIndoorShades"), ReachId = Shader.PropertyToID("_KitIndoorReach"), GlowId = Shader.PropertyToID("_KitHearthGlow"), LiftedId = Shader.PropertyToID("_KitRoomsLifted");
    static readonly int AtId = Shader.PropertyToID("_KitRoomAt"), SizeId = Shader.PropertyToID("_KitRoomSize"), DoorId = Shader.PropertyToID("_KitRoomDoor"), DoorTwoId = Shader.PropertyToID("_KitRoomDoorTwo"), FireId = Shader.PropertyToID("_KitRoomFire"), LampId = Shader.PropertyToID("_KitRoomLamp"), CountId = Shader.PropertyToID("_KitRooms"), PaneId = Shader.PropertyToID("_KitRoomPane"), PanesId = Shader.PropertyToID("_KitPanes");

    public static void Reaches(Vector4 shades, Vector4 reach, Vector4 glow)
    {
        Shader.SetGlobalVector(ShadesId, shades);
        Shader.SetGlobalVector(ReachId, reach);
        Shader.SetGlobalVector(GlowId, glow);
    }

    public static void Lit(Vector4[] at, Vector4[] size, Vector4[] door, Vector4[] doorTwo, Vector4[] fire, Vector4[] lamp, int count)
    {
        Shader.SetGlobalVectorArray(AtId, at);
        Shader.SetGlobalVectorArray(SizeId, size);
        Shader.SetGlobalVectorArray(DoorId, door);
        Shader.SetGlobalVectorArray(DoorTwoId, doorTwo);
        Shader.SetGlobalVectorArray(FireId, fire);
        Shader.SetGlobalVectorArray(LampId, lamp);
        Shader.SetGlobalFloat(CountId, count);
        lit = (fire, lamp, count);
    }

    static (Vector4[] fires, Vector4[] lamps, int count) lit;

    public static void Burning(System.Collections.Generic.List<LampShades.Lamp> into, float reach)
    {
        for (int i = 0; i < lit.count; i++)
        {
            if (lit.fires[i].w > 0f) into.Add(new LampShades.Lamp(new Vector3(lit.fires[i].x, lit.fires[i].y, lit.fires[i].z), reach, lit.fires[i].w, LampShades.FireStirs));
            if (lit.lamps[i].w > 0f) into.Add(new LampShades.Lamp(new Vector3(lit.lamps[i].x, lit.lamps[i].y, lit.lamps[i].z), reach, lit.lamps[i].w));
        }
    }

    public static void Windows(Vector4[] panes)
    {
        Shader.SetGlobalVectorArray(PaneId, panes);
        Shader.SetGlobalFloat(PanesId, 1f);
    }

    public static void Lifted(float by) => Shader.SetGlobalFloat(LiftedId, by);

    public static void None()
    {
        Shader.SetGlobalFloat(CountId, 0f);
        lit = default;
    }
}
