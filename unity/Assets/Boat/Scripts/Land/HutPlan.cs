using System.Collections.Generic;
using UnityEngine;

// The village's huts as numbers (B234; the user: "walk into huts", "make the huts bigger"): six round huts in a ring about the clearing, their doors to the fire, open toward the sea; each 6.5 to 8 m across, its wall 2.45 to 2.6 m, the thatch resting on the wall top and hanging 0.6 m past it to eaves over 2.1 m, its peak 5 to 6 m up; a doorway 1 m wide and 1.85 m high; each hut's inner edge where the smaller huts' was, so the clearing and the paths are as they were. Inside is under the roof within the wall; the wall is solid 0.6 m through, so a long step (a slow frame, a run) never passes it. From the village's seed (D2). Village builds them from the kit; HutTests (core) proves it. All gives the huts play has: these six, or the new village's round huts where its face is filled (VillageHomes, C149). A hut may carry its own beds (the new village's round huts: the plan's sleeping mats, C149), else it has three laid by VillageLayout.
public static class HutPlan
{
    public const int Huts = 6;
    public const float DoorWide = 1f, DoorHigh = 1.85f, Overhang = 0.6f, FloorUp = 0.1f, WallSolid = 0.6f, Sweep = 260f, RingWas = 11.2f;

    public readonly struct Hut
    {
        public readonly Vector3 middle;
        public readonly float r, wall, roofHigh, eaves, peak, doorTo;
        public readonly IReadOnlyList<(Vector3 at, float facing)> beds;

        public Hut(Vector3 middle, float r, float wall, float roofHigh, float eaves, float doorTo, IReadOnlyList<(Vector3 at, float facing)> beds = null)
        {
            this.beds = beds;
            this.middle = middle;
            this.r = r;
            this.wall = wall;
            this.roofHigh = roofHigh;
            this.eaves = eaves;
            peak = eaves + roofHigh;
            this.doorTo = doorTo;
        }

        public float Across => r * 2f;
        public float RoofReach => r + Overhang;
        public Vector3 Door => middle + Quaternion.Euler(0f, doorTo, 0f) * Vector3.forward * r;
    }

    public static float Hash(int seed, int i) => Seeded.Sine(seed * 131 + i);

    public static Hut Of(int seed, Vector3 clearing, float facing, int i)
    {
        float a = facing + 50f + i * (Sweep / (Huts - 1));
        var out_ = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
        float was = Mathf.Lerp(2.1f, 2.7f, Hash(seed, i));
        float r = Mathf.Lerp(3.25f, 4f, Hash(seed, i));
        float ring = RingWas + Hash(seed, i + 20) * 1.2f + (r - was);
        float wall = Mathf.Lerp(2.45f, 2.6f, Hash(seed, i + 60));
        float roof = Mathf.Lerp(2.9f, 3.4f, Hash(seed, i + 80));
        float f = Overhang / (r + Overhang);
        float drop = roof * (f - ThatchShape.Sag * Mathf.Sin(f * Mathf.PI));
        return new Hut(clearing + out_ * ring, r, wall, roof, wall - drop, a + 180f);
    }

    public static IReadOnlyList<Hut> All(int seed, Vector3 clearing, float facing)
    {
        if (VillageHomes.Laid?.Huts(seed) is { } laid) return laid;
        var six = new Hut[Huts];
        for (int i = 0; i < Huts; i++) six[i] = Of(seed, clearing, facing, i);
        return six;
    }

    public static int Panels(float r) => Mathf.CeilToInt(Mathf.PI / Mathf.Asin(DoorWide * 0.5f / r));

    public static bool Inside(Hut h, Vector3 p)
    {
        var flat = new Vector2(p.x - h.middle.x, p.z - h.middle.z);
        return flat.magnitude < h.r - 0.05f && p.y > h.middle.y - 0.5f && p.y < h.middle.y + h.peak;
    }
}
