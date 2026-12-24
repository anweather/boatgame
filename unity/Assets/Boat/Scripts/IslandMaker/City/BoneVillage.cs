using System.Collections.Generic;
using UnityEngine;

// The bone city's village (C96, the user: "Yes, city pieces"): a village on the hinterland made of the city's own pieces and plan, eight to fifteen houses (rib houses of the city's four forms, and kelp huts toward its downwind end, as the city's poor live low and downwind) along a short spine street with rib lanes off it every RibEvery metres bending back toward its tail as the city's ribs do, round a small play green with the city's play things and a rib fence, a bone midden downwind of its last house and kelp racks beside it; its road from the city comes in at the spine's foot. In four layouts (Layouts), each laid either hand. Its frame: x across the spine, z up the spine from where its road comes in (z = 0). Plan gives the streets and the pieces in that frame for a wind blowing toward `downwind` (in the frame), Make draws it as one recipe for the pictures, and play lays the houses and huts as plots and the rest as the city's front pieces (CityVillages). The layout is any city's (C110): Piece asks the city's kit for each piece, its houses and huts by role, its play things its own (KitBuildings.Play) and the rest by settlement role (KitBuildings.Settlement), so a kit without one draws the missing look, never bone's.
public enum VillagePiece { House, Hut, Play, Fence, Midden, Rack }

public sealed class VillageThing
{
    public VillagePiece piece;
    public Vector2 at, front;
    public float frontage, depth;
    public int form;
    public string thing;

    public float Turn => Mathf.Atan2(-front.x, -front.y) * Mathf.Rad2Deg;
}

public sealed class VillageStreet
{
    public bool spine;
    public readonly List<Vector2> points = new();

    public float Half => spine ? BoneVillage.SpineHalf : BoneVillage.LaneHalf;
}

public sealed class VillagePlan
{
    public int layout;
    public readonly List<VillageStreet> streets = new();
    public readonly List<VillageThing> parts = new();
    public Vector2 greenMin, greenMax;

    public Vector2 GreenMiddle => (greenMin + greenMax) * 0.5f;

    public int Count(VillagePiece piece)
    {
        int n = 0;
        foreach (var p in parts) if (p.piece == piece) n++;
        return n;
    }
}

public static class BoneVillage
{
    public const string Name = "village", City = "bone", Sand = "bone.bonesand";
    public const int Layouts = 4, BothSides = 0, OneSide = 1, GreenAtTheFoot = 2, Alternate = 3, FewestHouses = 8, MostHouses = 15, HousesFrom = 9600, FormsFrom = 9610;
    public const float Wide = 90f, Deep = 110f, SpineHalf = 3f, LaneHalf = 1.2f, RibEvery = 24f, RibLong = 26f, RibBack = 6f, SetBack = 1.5f, Apart = 1.2f, HutShare = 0.3f;
    public const float GreenWide = 16f, GreenDeep = 12f, FenceLong = 4f, MiddenOff = 9f, RackOff = 7f, HutWide = 4f, HutDeep = 6f;
    public static readonly string[] LayoutNames = { "a spine with rib lanes both sides, the green at its middle", "rib lanes on one side, a row of houses on the other, the green at the spine's head", "the green by the road where it comes in, the spine and rib lanes beyond it", "rib lanes off alternate sides, the green between the first two" };
    static readonly string[] PlayThings = { "sand ring", "rib swing", "vertebra stepping stones" };

    public static int HousesOf(int seed) => FewestHouses + Mathf.FloorToInt(Seeded.Unit(seed, HousesFrom) * (MostHouses - FewestHouses + 0.999f));

    public static VillagePlan Plan(int layout, int seed, Vector2 downwind)
    {
        layout = ((layout % Layouts) + Layouts) % Layouts;
        var plan = new VillagePlan { layout = layout };
        int want = HousesOf(seed);
        float spine;
        var ribs = new List<(float z, float side)>();
        Vector2 gAt;
        switch (layout)
        {
            case BothSides:
                spine = 74f;
                ribs.AddRange(new[] { (24f, 1f), (24f, -1f), (50f, 1f), (50f, -1f) });
                gAt = new Vector2(SpineHalf + SetBack, 30f);
                break;
            case OneSide:
                spine = 86f;
                ribs.AddRange(new[] { (18f, 1f), (42f, 1f), (66f, 1f) });
                gAt = new Vector2(-SpineHalf - SetBack - GreenWide, spine - GreenDeep - 2f);
                break;
            case GreenAtTheFoot:
                spine = 70f;
                ribs.AddRange(new[] { (34f, 1f), (34f, -1f), (58f, 1f), (58f, -1f) });
                gAt = new Vector2(SpineHalf + SetBack, 4f);
                break;
            default:
                spine = 78f;
                ribs.AddRange(new[] { (20f, 1f), (44f, -1f), (66f, 1f) });
                gAt = new Vector2(-SpineHalf - SetBack - GreenWide, 18f);
                break;
        }
        plan.greenMin = gAt;
        plan.greenMax = gAt + new Vector2(GreenWide, GreenDeep);
        var main = new VillageStreet { spine = true };
        main.points.Add(new Vector2(0f, 0f));
        main.points.Add(new Vector2(0f, spine));
        plan.streets.Add(main);
        foreach (var (z, side) in ribs)
        {
            var lane = new VillageStreet();
            lane.points.Add(new Vector2(side * SpineHalf, z));
            lane.points.Add(new Vector2(side * (SpineHalf + RibLong * 0.55f), z - RibBack * 0.3f));
            lane.points.Add(new Vector2(side * (SpineHalf + RibLong), z - RibBack));
            plan.streets.Add(lane);
        }
        var taken = new List<(Vector2 at, Vector2 front, float w, float d)>();
        taken.Add((plan.GreenMiddle, Vector2.up, GreenWide, GreenDeep));
        var slots = new List<(Vector2 at, Vector2 front, VillageStreet on)>();
        foreach (var st in plan.streets)
            for (int k = 1; k < st.points.Count; k++)
            {
                var a = st.points[k - 1];
                var b = st.points[k];
                var dir = (b - a).normalized;
                var normal = new Vector2(dir.y, -dir.x);
                float len = (b - a).magnitude;
                for (float t = st.spine ? 4f : 3f; t < len; t += 1f)
                    foreach (float s in new[] { 1f, -1f })
                        slots.Add((a + dir * t + normal * (s * (st.Half + SetBack)), -normal * s, st));
            }
        var middle = plan.GreenMiddle;
        slots.Sort((x, y) => (x.at - middle).sqrMagnitude.CompareTo((y.at - middle).sqrMagnitude));
        int huts = Mathf.RoundToInt(want * HutShare), lastForm = -1;
        var homes = new List<VillageThing>();
        foreach (var slot in slots)
        {
            if (homes.Count >= want) break;
            int form = Pick(seed, homes.Count, lastForm);
            var size = FormSize(form);
            var at = slot.at + slot.front * -(size.y * 0.5f);
            if (!Free(plan, taken, at, slot.front, size.x, size.y)) continue;
            taken.Add((at, slot.front, size.x, size.y));
            homes.Add(new VillageThing { piece = VillagePiece.House, at = at, front = slot.front, frontage = size.x, depth = size.y, form = form });
            lastForm = form;
        }
        var byWind = new List<VillageThing>(homes);
        byWind.Sort((x, y) => Vector2.Dot(y.at, downwind).CompareTo(Vector2.Dot(x.at, downwind)));
        int made = 0;
        foreach (var h in byWind)
        {
            if (made >= huts) break;
            if (h.depth < HutDeep || h.frontage < HutWide) continue;
            made++;
            h.at += h.front * ((h.depth - HutDeep) * 0.5f);
            h.piece = VillagePiece.Hut;
            h.frontage = HutWide;
            h.depth = HutDeep;
            h.form = BoneCityHuts.SingleHut;
        }
        for (int k = 0; k < homes.Count; k++) taken[taken.Count - homes.Count + k] = (homes[k].at, homes[k].front, homes[k].frontage, homes[k].depth);
        plan.parts.AddRange(homes);
        Green(plan);
        Midden(plan, taken, downwind);
        return plan;
    }

    static int Pick(int seed, int k, int last)
    {
        int form = Mathf.FloorToInt(Seeded.Unit(seed, FormsFrom + k) * 4f) % 4;
        return form == last ? (form + 1) % 4 : form;
    }

    public static Vector2 FormSize(int form) => form >= 0 && form < HouseForms.Bone.Length ? new Vector2(HouseForms.Bone[form].width, HouseForms.Bone[form].depth) : new Vector2(5f, 9f);

    static void Green(VillagePlan plan)
    {
        var lo = plan.greenMin;
        var hi = plan.greenMax;
        bool left = plan.GreenMiddle.x < 0f;
        float x = lo.x + 2f;
        foreach (var name in PlayThings)
        {
            var t = BonePlay.Thing(name);
            if (t == null || x + t.frontage > hi.x - 1f) break;
            plan.parts.Add(new VillageThing { piece = VillagePiece.Play, thing = name, at = new Vector2(x + t.frontage * 0.5f, plan.GreenMiddle.y), front = new Vector2(0f, -1f), frontage = t.frontage, depth = t.depth });
            x += t.frontage + 1.2f;
        }
        float far = left ? lo.x : hi.x, near = left ? hi.x : lo.x;
        for (float z = lo.y + FenceLong * 0.5f; z <= hi.y - FenceLong * 0.5f + 0.01f; z += FenceLong)
            plan.parts.Add(new VillageThing { piece = VillagePiece.Fence, at = new Vector2(far, z), front = new Vector2(left ? -1f : 1f, 0f), frontage = FenceLong, depth = 0.4f });
        foreach (float zEdge in new[] { lo.y, hi.y })
            for (float xx = lo.x + FenceLong * 0.5f; xx <= hi.x - FenceLong * 0.5f + 0.01f; xx += FenceLong)
            {
                if (Mathf.Abs(xx - near) < FenceLong) continue;
                plan.parts.Add(new VillageThing { piece = VillagePiece.Fence, at = new Vector2(xx, zEdge), front = new Vector2(0f, zEdge < plan.GreenMiddle.y ? -1f : 1f), frontage = FenceLong, depth = 0.4f });
            }
    }

    static void Midden(VillagePlan plan, List<(Vector2 at, Vector2 front, float w, float d)> taken, Vector2 downwind)
    {
        Vector2 last = Vector2.zero;
        float most = float.MinValue;
        foreach (var p in plan.parts)
        {
            if (p.piece != VillagePiece.House && p.piece != VillagePiece.Hut) continue;
            float d = Vector2.Dot(p.at, downwind);
            if (d > most)
            {
                most = d;
                last = p.at;
            }
        }
        var side = new Vector2(downwind.y, -downwind.x);
        var midden = last + downwind * (MiddenOff + 4f);
        for (int k = 0; k < 6 && !Free(plan, taken, midden, -downwind, 2.6f, 1.8f); k++) midden += downwind * 3f;
        plan.parts.Add(new VillageThing { piece = VillagePiece.Midden, at = midden, front = -downwind, frontage = 2.6f, depth = 1.8f });
        taken.Add((midden, -downwind, 2.6f, 1.8f));
        foreach (float s in new[] { 1f, -1f })
        {
            var rack = midden - downwind * 2f + side * (s * RackOff);
            for (int k = 0; k < 6 && !Free(plan, taken, rack, side, 5.6f, 1.6f); k++) rack += side * (s * 3f);
            if (!Free(plan, taken, rack, side, 5.6f, 1.6f)) continue;
            plan.parts.Add(new VillageThing { piece = VillagePiece.Rack, at = rack, front = side, frontage = 5.6f, depth = 1.6f });
            taken.Add((rack, side, 5.6f, 1.6f));
        }
    }

    static bool Free(VillagePlan plan, List<(Vector2 at, Vector2 front, float w, float d)> taken, Vector2 at, Vector2 front, float w, float d)
    {
        foreach (var t in taken)
            if (Overlap(at, front, w + Apart, d + Apart, t.at, t.front, t.w, t.d)) return false;
        var side = new Vector2(front.y, -front.x);
        foreach (var st in plan.streets)
            for (int k = 1; k < st.points.Count; k++)
                foreach (var (u, v) in new[] { (0f, 0f), (-0.5f, -0.5f), (0.5f, -0.5f), (-0.5f, 0.5f), (0.5f, 0.5f), (0f, 0.5f), (0f, -0.5f) })
                {
                    var p = at + side * (u * w) + front * (v * d);
                    if (Segment(p, st.points[k - 1], st.points[k]) < st.Half + 0.5f) return false;
                }
        return true;
    }

    public static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return (a + ab * t - p).magnitude;
    }

    static bool Overlap(Vector2 a, Vector2 fa, float wa, float da, Vector2 b, Vector2 fb, float wb, float db)
    {
        var axes = new[] { fa, new Vector2(fa.y, -fa.x), fb, new Vector2(fb.y, -fb.x) };
        foreach (var ax in axes)
        {
            float ra = Reach(fa, wa, da, ax), rb = Reach(fb, wb, db, ax);
            if (Mathf.Abs(Vector2.Dot(b - a, ax)) >= ra + rb) return false;
        }
        return true;
    }

    static float Reach(Vector2 front, float w, float d, Vector2 axis) => Mathf.Abs(Vector2.Dot(new Vector2(front.y, -front.x), axis)) * w * 0.5f + Mathf.Abs(Vector2.Dot(front, axis)) * d * 0.5f;

    public static int BlueprintOf(KitRecipe r) => r.variant.tall * 2 + r.variant.extra;

    public static readonly Vector2 PictureWind = new Vector2(0.6f, 0.8f);

    public static void Make(KitRecipe r)
    {
        var plan = Plan(BlueprintOf(r), r.seed, PictureWind.normalized);
        var shift = new Vector2(Wide * 0.5f, 8f);
        r.Begin(KitPart.Footing, Sand);
        foreach (var st in plan.streets)
            for (int k = 1; k < st.points.Count; k++)
            {
                var a = st.points[k - 1] + shift;
                var b = st.points[k] + shift;
                var m = (a + b) * 0.5f;
                float turn = Mathf.Atan2(b.x - a.x, b.y - a.y) * Mathf.Rad2Deg;
                r.Add(SolidShape.Box, Sand, new Vector3(m.x, 0.02f, m.y), new Vector3(st.Half * 2f, 0.04f, (b - a).magnitude + st.Half), Quaternion.Euler(0f, turn, 0f));
            }
        foreach (var p in plan.parts)
        {
            var piece = Piece(r.city, p, r.seed);
            var at = p.at + shift;
            if (piece != null) r.Place(piece, at.x, at.y, p.Turn, 0f);
        }
        r.Shut("a village in the open: each of its houses and huts is entered on its own, its green and lanes walked");
    }

    public static KitRecipe Piece(string city, VillageThing p, int seed)
    {
        int s = seed * 31 + Mathf.RoundToInt(p.at.x * 7f) * 131 + Mathf.RoundToInt(p.at.y * 7f);
        switch (p.piece)
        {
            case VillagePiece.House: return Home(city, BuildingRole.House, p, s, p.form);
            case VillagePiece.Hut: return Home(city, BuildingRole.PoorHouse, p, s, BoneCityHuts.SingleHut);
            case VillagePiece.Play: return KitBuildings.Play(city, p.thing, p.frontage, p.depth);
            case VillagePiece.Fence: return KitBuildings.Settlement(city, SettlementRole.Fence, p.frontage, p.depth, s);
            case VillagePiece.Midden: return KitBuildings.Settlement(city, SettlementRole.Midden, p.frontage, p.depth, s);
            case VillagePiece.Rack: return KitBuildings.Settlement(city, SettlementRole.Rack, p.frontage, p.depth, s);
        }
        return null;
    }

    static KitRecipe Home(string city, BuildingRole role, VillageThing p, int seed, int blueprint)
    {
        var type = KitBuildings.HomeOf(city, role);
        return type != null ? KitBlueprints.Make(city, type, p.frontage, p.depth, seed, blueprint) : null;
    }

    public static readonly KitType Kind = new KitType(Name, BuildingRole.House, true, Wide, Deep, Make, "a village of the city's own pieces and plan on the hinterland: rib houses and kelp huts along a short spine with rib lanes off it, round a small play green, a bone midden downwind and kelp racks, its road from the city");
}
