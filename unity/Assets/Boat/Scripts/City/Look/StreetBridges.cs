using System.Collections.Generic;
using UnityEngine;

// The bridges of a city made land first (#1794): where the plan carries a street over a stream (CityStreetKind.Bridge) long slabs of the city's own stone lie from pier to pier at the way's own height, a hand's breadth broader than the way; a paved street's flags go over them (PavedStreets), any other's walkers tread the slabs.
public static class StreetBridges
{
    public const string Name = "slab bridge";
    public const float Thick = 0.32f, Ledge = 0.28f, Under = 0.03f, PierFrom = 0.45f, PierLong = 0.7f, PierIn = 0.25f, Sunk = 0.35f, Joint = 0.03f, Bears = 0.15f;

    public static bool Is(CityPlan plan, CityStreet s) => plan.wornEdges && s.kind == CityStreetKind.Bridge && s.way.points.Count > 1;

    public static int Lay(CityPlan plan, CityBlocks blocks, CityUnderfoot underfoot, System.Func<Vector2, float> ground)
    {
        var kit = CityThemes.KitOf(plan.theme);
        var looks = kit?.earthwork ?? EarthworkLooks.Plain;
        int laid = 0;
        foreach (var s in plan.streets)
        {
            if (!Is(plan, s)) continue;
            One(s.way, kit, looks, blocks, underfoot, ground);
            laid++;
        }
        return laid;
    }

    static bool OnLand(Vector3 a, Vector3 b, System.Func<Vector2, float> ground)
    {
        for (float t = 0f; t <= 1f; t += 0.25f)
            if (Vector3.Lerp(a, b, t) is var p && ground(new Vector2(p.x, p.z)) < p.y - Bears) return false;
        return true;
    }

    static void One(Way way, KitCity kit, EarthworkLooks looks, CityBlocks blocks, CityUnderfoot underfoot, System.Func<Vector2, float> ground)
    {
        var pts = way.points;
        Vector3 from = pts[0];
        float broad = (way.halfWidth + Ledge) * 2f;
        string slab = looks.step ?? looks.coping, pier = looks.face ?? looks.stone;
        var r = new KitRecipe(kit?.id, Name, BuildingRole.Street, true, broad, (pts[^1] - from).magnitude, Mathf.RoundToInt(from.x * 7f + from.z)) { Bones = BoneForm.Plain, dressed = true };
        r.Begin(KitPart.Footing, slab);
        var turned = Quaternion.Euler(0f, 180f, 0f);
        Vector3 Own(Vector3 p) => Quaternion.Inverse(turned) * (p - from);
        for (int k = 1; k < pts.Count; k++)
        {
            Vector3 a = pts[k - 1], b = pts[k], along = b - a;
            var flat = new Vector2(along.x, along.z);
            if (flat.magnitude < 0.2f || OnLand(a, b, ground)) continue;
            float top = CityPaving.Above - Under;
            r.Add(SolidShape.Box, slab, Own((a + b) * 0.5f) + Vector3.up * (top - Thick * 0.5f), new Vector3(broad, Thick, along.magnitude - Joint), Quaternion.Inverse(turned) * Quaternion.LookRotation(along, Vector3.up));
            underfoot.Add(new Vector2(a.x, a.z), new Vector2(b.x, b.z), way.halfWidth, a.y + top, b.y + top);
            if (k == pts.Count - 1) continue;
            float foot = ground(new Vector2(b.x, b.z)), head = b.y + top - Thick;
            if (head - foot < PierFrom) continue;
            r.Add(SolidShape.Box, pier, Own(new Vector3(b.x, (head + foot - Sunk) * 0.5f, b.z)), new Vector3(broad - PierIn * 2f, head - foot + Sunk, PierLong), Quaternion.Inverse(turned) * Quaternion.LookRotation(new Vector3(flat.x, 0f, flat.y), Vector3.up));
        }
        r.Shut("a bridge of slabs: walked over");
        blocks.kits.Add(new CityBlocks.Laid(r, from, turned, false));
    }
}
