using System.Collections.Generic;
using UnityEngine;

// The village's lights as plain sums (D6, C149, R47, from Village): when its fires are lit, how much daylight stands in a long house, each hut's and room's box, doorway and hearth as the kit's indoor light reads them, the fire's glow seen from afar through clear air or fog, on a dark night until the world's edge hides it and not at a set distance (SeenFrom), and as wide as the brightest stars and more (Wide), the fires' flicker, the logs and sticks of the village fire, and the thatch's height over a hut.
public static class VillageLights
{
    public const float GlowHigh = 4f, ClearGlowHigh = 1f, ClearGlowLeast = 1.2f, ClearGlowWide = 0.0025f, GlowLowInFog = 1.2f, GlowRisesInFog = 0.3f;
    public const float HearthUp = 0.25f, DaylightFrom = 6.4f, DaylightTo = 17.6f, DaylightRises = 1.2f;
    public const float HearthEmbers = 0.12f, DoorIn = 0.3f, DoorEye = 1f, HutWallIn = 0.04f;

    public static bool Lit(float hour) => hour < 6.4f || hour > 17.6f;

    public const float CoalsLast = 1.2f, CoalsBanked = 0.3f, WashedOut = 0.08f;

    public static float Embers(float hour, bool burning) => burning || Lit(hour) ? 1f : Mathf.Max(CoalsBanked, Mathf.Exp((DaylightFrom - hour) / CoalsLast));

    public static float Day(float hour) => Mathf.Clamp01((hour - DaylightFrom) / DaylightRises) * Mathf.Clamp01((DaylightTo - hour) / DaylightRises);

    public static float Flicker(float t, int i) => 1f + 0.025f * Mathf.Sin(t * 10.7f + i * 2.3f) + 0.015f * Mathf.Sin(t * 23.1f + i * 1.1f) + 0.012f * Mathf.Sin(t * 4.3f + i * 0.7f);

    public const float SeenInTheDark = 5800f, WideInTheDark = 0.018f;

    public static float Wide(float usually, float far, bool darkNights) => darkNights ? Mathf.Max(usually, far * WideInTheDark) : usually;

    public static float SeenFrom(float usually, bool darkNights) => darkNights ? Mathf.Max(usually, SeenInTheDark) : usually;

    public static float ClearGlow(bool lit, float seenFrom, float far) => lit ? Mathf.Clamp01((seenFrom - far) / 400f) * Mathf.Clamp01((far - 80f) / 200f) : 0f;

    public static void Glow(float clear, float fogged, float wide, float held, float far, out float up, out float size)
    {
        float k = fogged / Mathf.Max(clear + fogged, 1e-4f);
        float high = Mathf.Lerp(ClearGlowHigh, GlowHigh, held), across = Mathf.Lerp(Mathf.Max(ClearGlowLeast, far * ClearGlowWide), Mathf.Max(4f, far * 0.022f), held);
        up = Mathf.Lerp(high, Mathf.Max(GlowLowInFog, wide * GlowRisesInFog), k);
        size = Mathf.Lerp(across, wide, k);
    }

    public static Color GlowColor(float shows, float t) => new Color(1f, 0.55f, 0.2f, shows * (0.8f + 0.2f * Mathf.Sin(t * 7.3f)));

    public static void FireLog(Vector3 middle, int i, out Vector3 from, out Vector3 to)
    {
        var along = Quaternion.Euler(0f, i * 60f, 72f) * Vector3.up * 0.55f;
        from = middle + Vector3.up * 0.22f - along;
        to = middle + Vector3.up * 0.22f + along;
    }

    public static void FireStick(int seed, int sticks, Vector3 middle, int i, out Vector3 from, out Vector3 to)
    {
        var round = Quaternion.Euler(0f, i * 360f / sticks + 25f * Hash(seed, 40 + i), 0f) * Vector3.forward;
        from = middle + round * (0.5f + 0.08f * Hash(seed, 50 + i)) + Vector3.up * 0.04f;
        to = middle + round * 0.07f + Vector3.up * (0.95f + 0.2f * Hash(seed, 60 + i));
    }

    static float Hash(int seed, int i) => Seeded.Sine(seed * 131 + i);

    public static float RoofAt(HutPlan.Hut h, float from)
    {
        float f = 1f - from / h.RoofReach;
        return h.middle.y + h.eaves + h.roofHigh * (f - ThatchShape.Sag * Mathf.Sin(f * Mathf.PI));
    }

    public static DarkAsk Dark(Vector4 at, Vector4 size, Vector4 door) => DarkRoom.Asked(at, size, new[] { new DarkOpening { at = door, wide = HutPlan.DoorWide, high = HutPlan.DoorHigh } });

    public static int Rooms(IReadOnlyList<HutPlan.Hut> huts, IReadOnlyList<VillageRoom> rooms, Vector4[] roomAt, Vector4[] roomSize, Vector4[] roomDoor, Vector4[] roomFire)
    {
        int roomsLit = 0;
        foreach (var h in huts)
        {
            if (roomsLit >= roomAt.Length) break;
            float floor = h.middle.y + HutPlan.FloorUp;
            var inward = (h.middle - h.Door).normalized;
            var door = h.Door + inward * DoorIn;
            roomAt[roomsLit] = new Vector4(h.middle.x, floor, h.middle.z, 1f);
            roomSize[roomsLit] = new Vector4(h.r - HutWallIn, h.peak + 0.5f, -1f, 0f);
            roomDoor[roomsLit] = new Vector4(door.x, floor + DoorEye, door.z, h.wall - HutPlan.FloorUp);
            roomFire[roomsLit] = new Vector4(h.middle.x, floor + HearthUp, h.middle.z, HearthEmbers);
            roomsLit++;
        }
        foreach (var r in rooms)
        {
            if (roomsLit >= roomAt.Length) break;
            float a = r.turn * Mathf.Deg2Rad;
            var inward = new Vector3(r.floor.x - r.door.x, 0f, r.floor.z - r.door.z).normalized;
            var door = r.door + inward * DoorIn;
            roomAt[roomsLit] = new Vector4(r.floor.x, r.floor.y, r.floor.z, Mathf.Cos(a));
            roomSize[roomsLit] = new Vector4(r.halfWide + HutWallIn, r.high + 0.5f, r.halfDeep + HutWallIn, -Mathf.Sin(a));
            roomDoor[roomsLit] = new Vector4(door.x, r.floor.y + DoorEye, door.z, r.wall);
            roomFire[roomsLit] = r.hearth ? new Vector4(r.fire.x, r.fire.y + HearthUp, r.fire.z, HearthEmbers) : Vector4.zero;
            roomsLit++;
        }
        return roomsLit;
    }
}
