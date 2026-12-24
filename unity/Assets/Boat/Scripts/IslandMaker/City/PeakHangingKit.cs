using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The hanging side's own kinds of building (docs/design/studies/city-from-ground/quarters/peak/kinds.md), each a building kit recipe made from the settlement plan's building and entered by a real door: the ledge house (dry stone on the rock, its back wall the cliff, slates held down with stones), the stilt house (boards on a frame over the drop, a window on the void, long struts back to the rock), the hung house (mat and cloth on bamboo, slung on ropes from two beams let into the rock above), the inn, and the lift house. What one lives in stands in Households. The rock is asked of PeakRock, so every strut ends in stone.
public static class PeakHangingKit
{
    public const string Id = "peak-hanging", LedgeHouse = "peak ledge house", StiltHouse = "peak stilt house", HungHouse = "peak hung house", Inn = "peak inn", LiftHouse = "lift keeper's house";
    public static readonly string[] Kinds = { LedgeHouse, StiltHouse, HungHouse, Inn, LiftHouse };
    public const float DoorWide = 1f, DoorHigh = 2.05f, Thick = 0.4f;

    static float U(int seed, int k, int salt) => PeakParts.U(seed, k, salt);

    public static bool Hangs(SettlementBuilding h) => h.kit == HungHouse;

    public static bool Stands(SettlementBuilding h) => h.kit == StiltHouse;

    public static readonly Dictionary<string, (string list, string hooks)> Households = new()
    {
        ["the lift keeper's house"] = ("coils bed hearth|chest stool", "coil lamp"), ["the inn"] = ("hearth casks table table|table seat|table barrel", "lamp coat"),
        ["the cloth seller"] = ("baskets chest baskets|table stool", "quilt quilt"), ["the rope maker"] = ("coils ropewalk coils|coils stool", "coil coil"), ["the root dyer"] = ("jars pots jars|pots barrel", "quilt coat"),
        ["the net mender's house"] = ("bed hearth|netloom spools", "nets nets"), ["the kite maker's house"] = ("quiltframe table|bed chest", "quilt coil"), ["the weather reader's house"] = ("seat hearth seat|chest bed", "lamp coat"),
        ["the grandmother's house"] = ("bed hearth cradle|seat chest", "coat lamp"), ["the water keeper's house"] = ("jars hearth jars|bed stool", "coat"), ["the goat woman's house"] = ("bed hearth|pots barrel", "coat lamp"),
        ["the carriers' house"] = ("cot hearth cot|cot baskets", "coat coat"), ["the weaver's house"] = ("netloom spools bed|hearth baskets", "quilt"), ["the twins' house"] = ("cot cot hearth|table stool", "coat lamp"),
        ["the bean grower's house"] = ("bed pots hearth|baskets baskets", "baskets"), ["the bone setter's house"] = ("bed table jars|hearth seat", "coat lamp"), ["the knot tier's house"] = ("coils bed hearth|chest", "coil coil"), ["the singer's house"] = ("bed hearth|seat rug", "quilt lamp"),
    };

    static readonly string[] Usual = { "bed hearth|table stool", "bed chest hearth|stool pots", "hearth bed|cradle chest", "bed pots|table seat", "cot bed hearth|baskets stool" }, Hooks = { "coat lamp", "quilt", "coil coat", "baskets", "nets lamp" };

    static readonly Dictionary<string, string> Looks = new()
    {
        [RookeryParts.Black] = PeakParts.Stone, [RookeryParts.Deep] = PeakParts.Dark, [RookeryParts.White] = PeakParts.Cloth, [RookeryParts.Streak] = PeakParts.Bare, [RookeryParts.Scrub] = PeakParts.Timber, [RookeryParts.Straw] = PeakParts.Mat, [RookeryParts.Feather] = PeakParts.Cloth, [RookeryParts.Egg] = PeakParts.Bare,
        [RookeryParts.Yolk] = PeakParts.Blue, [CityLooks.Madder] = PeakParts.Grey, [CityLooks.Woad] = PeakParts.Blue, [CityLooks.Cob] = PeakParts.Bare, [CityLooks.Saffron] = PeakParts.Grey,
    };

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var r = new KitRecipe(Id, h.kit, h.kit == Inn ? BuildingRole.Shop : h.kit == LiftHouse ? BuildingRole.Works : BuildingRole.House, false, h.wide, h.deep, h.seed) { floor = 0.02f };
        var g = new Grown(r);
        var walling = h.kit switch { StiltHouse => PeakWalling.Boards, HungHouse => PeakWalling.Mat, _ => PeakWalling.Stone };
        Body(r, g, h, walling);
        if (Hangs(h) || Stands(h)) r.Box(PeakParts.Pale, new Vector3(DoorAt(h) - 0.75f, -0.07f, -0.62f), new Vector3(DoorAt(h) + 0.75f, 0.01f, 0.03f));
        if (Hangs(h)) Slung(r, g, h);
        else if (Stands(h)) Stilts(r, g, h);
        Within(r, h, walling);
        KitRoomed.Light(r, CityLooks.Linen);
        return r;
    }

    static Vector3 World(SettlementBuilding h, Vector3 p)
    {
        var (corner, turn) = MadePlace.Upright(h);
        return corner + turn * p;
    }

    static Vector3 Own(SettlementBuilding h, Vector3 p)
    {
        var (corner, turn) = MadePlace.Upright(h);
        return Quaternion.Inverse(turn) * (p - corner);
    }

    static float DoorAt(SettlementBuilding h) => h.wide * (h.wide < 4.6f ? 0.32f : 0.28f + 0.06f * U(h.seed, 1, 9801));

    static void Body(KitRecipe r, Grown g, SettlementBuilding h, PeakWalling of)
    {
        float w = h.wide, d = h.deep, e = h.eaves, door = DoorAt(h), rise = of == PeakWalling.Mat ? 0f : of == PeakWalling.Stone ? 0.9f : 1.25f;
        bool shed = of == PeakWalling.Stone;
        float Side(float s) => shed ? e + rise * Mathf.Clamp01(s / d) : e;
        var front = new List<PeakHole> { new(door - DoorWide * 0.5f, door + DoorWide * 0.5f, -0.2f, DoorHigh) };
        if (w > 4.2f) front.Add(new PeakHole(w * 0.62f, w * 0.62f + 0.8f, 1f, 1.8f));
        var back = shed ? new List<PeakHole>() : new List<PeakHole> { new(w * 0.24f, w * 0.76f, 0.72f, 1.9f) };
        var side = shed ? new List<PeakHole>() : new List<PeakHole> { new(d * 0.4f, d * 0.4f + 0.75f, 1.05f, 1.85f) };
        r.Begin(KitPart.Wall, PeakParts.Board);
        PeakParts.Wall(r, g, of, new Vector3(0f, 0f, 0f), new Vector3(w, 0f, 0f), Vector3.back, of == PeakWalling.Stone ? -0.25f : 0f, _ => e, front, h.seed);
        if (!shed) PeakParts.Wall(r, g, of, new Vector3(0f, 0f, d), new Vector3(w, 0f, d), Vector3.forward, 0f, _ => e, back, h.seed + 1);
        else PeakParts.Wall(r, g, of, new Vector3(0f, 0f, d), new Vector3(w, 0f, d), Vector3.forward, 0f, _ => e + rise, back, h.seed + 1);
        PeakParts.Wall(r, g, of, new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, d), Vector3.left, of == PeakWalling.Stone ? -0.25f : 0f, Side, side, h.seed + 2);
        PeakParts.Wall(r, g, of, new Vector3(w, 0f, 0f), new Vector3(w, 0f, d), Vector3.right, of == PeakWalling.Stone ? -0.25f : 0f, Side, new List<PeakHole>(), h.seed + 3);
        float inner = of == PeakWalling.Stone ? Thick : 0.05f;
        string helper = h.household.standing == Standing.High ? PeakParts.Blue : PeakParts.Board;
        foreach (float s in new[] { -1f, 1f }) r.Box(PeakParts.Timber, new Vector3(door + s * (DoorWide * 0.5f + 0.06f) - 0.06f, -0.02f, -0.08f), new Vector3(door + s * (DoorWide * 0.5f + 0.06f) + 0.06f, DoorHigh + 0.02f, inner + 0.03f));
        r.Box(PeakParts.Timber, new Vector3(door - DoorWide * 0.5f - 0.22f, DoorHigh, -0.1f), new Vector3(door + DoorWide * 0.5f + 0.22f, DoorHigh + 0.16f, inner + 0.03f));
        if (of == PeakWalling.Mat) PeakParts.Hanging(g, new Vector3(door - DoorWide * 0.5f, DoorHigh, -0.02f), new Vector3(door - DoorWide * 0.5f + 0.26f, DoorHigh, -0.1f), 1.85f, h.household.standing == Standing.High ? PeakParts.Blue : PeakParts.Grey, h.seed);
        else PeakParts.Shutter(r, new Vector3(door - DoorWide * 0.5f - 0.08f, 0.03f, -0.1f), new Vector3(-0.93f, 0f, -0.36f).normalized, 0.92f, 1.95f, helper, h.seed);
        var open = new List<(PeakHole x, Vector3 at, Vector3 way, Vector3 out_)>();
        foreach (var x in front.Skip(1)) open.Add((x, new Vector3(x.from, 0f, 0f), Vector3.right, Vector3.back));
        foreach (var x in back) open.Add((x, new Vector3(x.from, 0f, d), Vector3.right, Vector3.forward));
        foreach (var x in side) open.Add((x, new Vector3(0f, 0f, x.from), Vector3.forward, Vector3.left));
        foreach (var hole in open) Opened(r, h, hole);
        r.Begin(KitPart.ShingleRoof, PeakParts.Slate);
        if (of == PeakWalling.Mat) Rounded(r, g, h);
        else if (shed) Shed(r, g, h, rise);
        else Gabled(r, g, h, rise);
        if (h.chimney) Chimney(r, h, rise);
        PeakParts.Lamp(r, g, new Vector3(door + DoorWide * 0.5f + 0.42f, 2f, -0.28f));
        PeakParts.Beam(r, new Vector3(door + DoorWide * 0.5f + 0.42f, 2.42f, 0.05f), new Vector3(door + DoorWide * 0.5f + 0.42f, 2.42f, -0.4f), 0.06f, 0.06f);
    }

    static void Opened(KitRecipe r, SettlementBuilding h, (PeakHole x, Vector3 at, Vector3 way, Vector3 out_) hole)
    {
        float wide = hole.x.to - hole.x.from;
        Vector3 low = hole.at + Vector3.up * hole.x.low + hole.out_ * 0.06f, top = hole.at + Vector3.up * hole.x.high + hole.out_ * 0.06f;
        PeakParts.Beam(r, low - hole.way * 0.08f, low + hole.way * (wide + 0.08f), 0.14f, 0.07f);
        PeakParts.Beam(r, top - hole.way * 0.08f, top + hole.way * (wide + 0.08f), 0.12f, 0.08f);
        if (wide > 1.2f)
        {
            PeakParts.Shutter(r, low - hole.way * 0.05f, (-hole.way + hole.out_ * 0.35f).normalized, wide * 0.48f, hole.x.high - hole.x.low, PeakParts.Board, h.seed);
            PeakParts.Shutter(r, low + hole.way * (wide + 0.05f), (hole.way + hole.out_ * 0.5f).normalized, wide * 0.48f, hole.x.high - hole.x.low, PeakParts.Board, h.seed + 1);
            PeakParts.Beam(r, low + hole.way * wide * 0.5f, top + hole.way * wide * 0.5f, 0.06f, 0.06f);
        }
        else PeakParts.Shutter(r, low + hole.way * (wide + 0.04f), (hole.way + hole.out_ * 0.45f).normalized, wide, hole.x.high - hole.x.low, PeakParts.Pale, h.seed + 2);
        r.glows.Add(new KitSolid(SolidShape.Box, CityLooks.Linen, -1, hole.at + hole.way * wide * 0.5f + Vector3.up * (hole.x.low + hole.x.high) * 0.5f, hole.way == Vector3.right ? new Vector3(wide, hole.x.high - hole.x.low, 0.05f) : new Vector3(0.05f, hole.x.high - hole.x.low, wide), Quaternion.identity, 0));
    }

    static void Shed(KitRecipe r, Grown g, SettlementBuilding h, float rise)
    {
        float w = h.wide, d = h.deep, e = h.eaves;
        Vector3 a = new(-0.3f, e - 0.12f, -0.55f), b = new(w + 0.3f, e - 0.12f, -0.55f), c = new(-0.3f, e + rise + 0.06f, d + 0.15f), f = new(w + 0.3f, e + rise + 0.06f, d + 0.15f);
        PeakParts.Slates(r, a, b, c, f, h.seed);
        PeakParts.Weights(r, g, a, b, c, f, h.seed);
        for (int k = 0; k < 5; k++) PeakParts.Beam(r, Vector3.Lerp(a, b, (k + 0.5f) / 5f) - Vector3.up * 0.02f, Vector3.Lerp(c, f, (k + 0.5f) / 5f) - Vector3.up * 0.05f, 0.09f, 0.1f);
    }

    static void Gabled(KitRecipe r, Grown g, SettlementBuilding h, float rise)
    {
        float w = h.wide, d = h.deep, e = h.eaves;
        float mid = d * 0.5f;
        Vector3 a = new(-0.35f, e - 0.1f, -0.5f), b = new(w + 0.35f, e - 0.1f, -0.5f), c = new(-0.35f, e + rise, mid), f = new(w + 0.35f, e + rise, mid), a2 = new(-0.35f, e - 0.1f, d + 0.5f), b2 = new(w + 0.35f, e - 0.1f, d + 0.5f);
        PeakParts.Slates(r, a, b, c, f, h.seed, 0.55f);
        PeakParts.Slates(r, a2, b2, c, f, h.seed + 5, 0.55f);
        PeakParts.Weights(r, g, a, b, c, f, h.seed);
        PeakParts.Beam(r, c + new Vector3(-0.2f, 0.07f, 0f), f + new Vector3(0.2f, 0.07f, 0f), 0.2f, 0.12f);
        foreach (float x in new[] { 0f, w })
            for (int k = 0; k < 9; k++)
            {
                float z0 = d * k / 9f, z1 = d * (k + 1f) / 9f, high = rise * (1f - Mathf.Abs((z0 + z1) * 0.5f / mid - 1f));
                r.Box(k % 3 == 0 ? PeakParts.Pale : PeakParts.Board, new Vector3(x - 0.025f, e - 0.02f, z0 + 0.005f), new Vector3(x + 0.025f, e + high - 0.02f, z1 - 0.005f));
            }
    }

    static void Chimney(KitRecipe r, SettlementBuilding h, float rise)
    {
        float w = h.wide, d = h.deep, e = h.eaves;
        float x = w - 0.7f, z = d - 0.8f, top = e + rise + 0.9f;
        for (int k = 0; k < 6; k++) r.Box(k % 2 == 0 ? PeakParts.Stone : PeakParts.Rubble, new Vector3(x - 0.26f + 0.02f * (k % 2), Mathf.Lerp(e, top, k / 6f), z - 0.26f), new Vector3(x + 0.26f, Mathf.Lerp(e, top, (k + 1f) / 6f) - 0.01f, z + 0.26f - 0.02f * (k % 2)));
        r.glows.Add(new KitSolid(SolidShape.Dome, CityLooks.SmokeHole, -1, new Vector3(x, top + 0.1f, z), Vector3.one * 0.35f, Quaternion.identity, 0));
    }

    static void Rounded(KitRecipe r, Grown g, SettlementBuilding h)
    {
        float w = h.wide, d = h.deep, e = h.eaves, over = 0.45f;
        Vector3 At(int i, int j, float up)
        {
            float a = Mathf.PI * (0.1f + 0.8f * i / 8f), z = d * 0.5f - (d * 0.5f + over) * Mathf.Cos(a) / Mathf.Cos(Mathf.PI * 0.1f);
            return new Vector3(Mathf.Lerp(-0.35f, w + 0.35f, j / 6f), e - 0.42f + 1.2f * Mathf.Sin(a) + up, z);
        }
        g.Leaf(8, 6, (i, j) => At(i, j, 0.06f * PeakParts.U(h.seed, i + 9 * j, 9811)), PeakParts.OldMat, PeakParts.Mat);
        for (int j = 0; j <= 6; j += 2) g.Tube(Enumerable.Range(0, 9).Select(i => At(i, j, 0.09f)).ToArray(), _ => 0.04f, 5, (_, _) => PeakParts.Cane);
        foreach (int i in new[] { 1, 4, 7 }) PeakParts.Pole(g, At(i, 0, 0.13f), At(i, 6, 0.13f), 0.035f);
        foreach (float x in new[] { 0f, w })
            for (int k = 0; k < 6; k++)
            {
                float z0 = d * k / 6f, z1 = d * (k + 1f) / 6f, a = Mathf.Acos(Mathf.Clamp((d * 0.5f - (z0 + z1) * 0.5f) / (d * 0.5f + over) * Mathf.Cos(Mathf.PI * 0.1f), -1f, 1f));
                r.Box(k % 2 == 0 ? PeakParts.Cloth : PeakParts.Grey, new Vector3(x - 0.01f, e - 0.04f, z0), new Vector3(x + 0.01f, e - 0.4f + 1.2f * Mathf.Sin(a), z1));
            }
    }

    static void Frame(KitRecipe r, Grown g, SettlementBuilding h, float thick)
    {
        float w = h.wide, d = h.deep;
        r.Begin(KitPart.Beam, PeakParts.Timber);
        foreach (float z in new[] { 0.1f, d * 0.5f, d - 0.1f }) PeakParts.Beam(r, new Vector3(-0.35f, -0.16f, z), new Vector3(w + 0.35f, -0.16f, z), thick, thick);
        foreach (float x in new[] { 0.1f, w - 0.1f }) PeakParts.Beam(r, new Vector3(x, -0.16f - thick, -0.4f), new Vector3(x, -0.16f - thick, d + 0.35f), thick, thick);
    }

    static void Stilts(KitRecipe r, Grown g, SettlementBuilding h)
    {
        float w = h.wide, d = h.deep;
        Frame(r, g, h, 0.2f);
        var (_, turn) = MadePlace.Upright(h);
        var made = new KitRecipe(Id, "struts", BuildingRole.Street, true, 1f, 1f, h.seed);
        var skin = new Grown(made);
        foreach (float x in new[] { 0.15f, w - 0.15f })
            foreach (float z in new[] { 0.3f, d - 0.2f })
            {
                var top = World(h, new Vector3(x, -0.4f, z));
                float to = Mathf.Max(1.5f, PeakRock.FaceAt(top.x, top.y - 4f) - top.z);
                PeakParts.Strut(made, skin, top, new Vector3((U(h.seed, (int)(x * 7f + z * 3f), 9821) - 0.5f) * 0.12f, 0f, 1f), z > 1f ? 0.95f : 1.5f, z > 1f ? 0.27f : 0.2f);
            }
        Vector3 low0 = World(h, new Vector3(0.15f, -2.6f, d - 2.1f)), low1 = World(h, new Vector3(w - 0.15f, -2.6f, d - 2.1f));
        PeakParts.Beam(made, low0, low1, 0.14f, 0.14f);
        foreach (var s in made.near) r.near.Add(s.Moved(Quaternion.Inverse(turn), Own(h, Vector3.zero), -1));
        Joined(r, made, Quaternion.Inverse(turn), Own(h, Vector3.zero));
    }

    static void Joined(KitRecipe r, KitRecipe from, Quaternion by, Vector3 to)
    {
        foreach (var skin in from.grown)
        {
            var g = r.grown.Find(k => k.look == skin.look && k.shown == skin.shown && k.within == skin.within);
            if (g == null) r.grown.Add(g = new GrownSkin(skin.look, skin.shown, skin.within));
            int first = g.vertices.Count;
            foreach (var v in skin.vertices) g.vertices.Add(to + by * v);
            foreach (var n in skin.normals) g.normals.Add(by * n);
            foreach (int t in skin.triangles) g.triangles.Add(first + t);
        }
    }

    public const float BeamsUp = 2.7f;

    static void Slung(KitRecipe r, Grown g, SettlementBuilding h)
    {
        float w = h.wide, d = h.deep;
        Frame(r, g, h, 0.13f);
        var (_, turn) = MadePlace.Upright(h);
        var made = new KitRecipe(Id, "ropes", BuildingRole.Street, true, 1f, 1f, h.seed);
        var skin = new Grown(made);
        int k = 0;
        foreach (float x in new[] { 0.12f, w - 0.12f })
        {
            float up = h.eaves + BeamsUp + 0.35f * U(h.seed, k++, 9831);
            var tip = World(h, new Vector3(x, up, d + 0.55f));
            float face = PeakRock.FaceAt(tip.x, tip.y, tip.z);
            var root = new Vector3(tip.x, tip.y - 0.25f, face + 0.9f);
            PeakParts.Beam(made, root, tip, 0.3f, 0.32f);
            foreach (float t in new[] { 0.55f, 0.97f })
                if (PeakRock.Meets(Vector3.Lerp(root, tip, t) + Vector3.up * 0.5f, new Vector3(0f, 0.8f, 1f).normalized, 14f, out var over)) PeakParts.Line(skin, Vector3.Lerp(root, tip, t), over + Vector3.forward * 0.2f, 0f, 0.05f);
            foreach (float z in new[] { 0.05f, d + 0.25f })
            {
                var end = World(h, new Vector3(x + (x < 1f ? -0.36f : 0.36f), -0.2f, z));
                var on = z < 1f ? Vector3.Lerp(tip, root, (d - 0.3f) / Mathf.Max(d, Mathf.Abs(root.z - tip.z))) : tip;
                PeakParts.Line(skin, on + Vector3.up * 0.2f, end, 0f, 0.05f);
                PeakParts.Line(skin, end, end - Vector3.up * 0.55f, 0f, 0.035f);
                PeakParts.Lashed(skin, end + Vector3.up * 0.1f, 0.1f, 0.3f);
                made.near.Add(new KitSolid(SolidShape.Box, PeakParts.Rope, -1, on, new Vector3(0.38f, 0.4f, 0.2f), Quaternion.identity, 0));
            }
            var low = World(h, new Vector3(x, -0.35f, d - 0.2f));
            if (PeakRock.Meets(low, new Vector3(0f, -0.85f, 0.75f).normalized, 14f, out var stay)) PeakParts.Line(skin, low, stay, 0.05f, 0.03f);
        }
        foreach (var s in made.near) r.near.Add(s.Moved(Quaternion.Inverse(turn), Own(h, Vector3.zero), -1));
        Joined(r, made, Quaternion.Inverse(turn), Own(h, Vector3.zero));
    }

    static void Within(KitRecipe r, SettlementBuilding h, PeakWalling of)
    {
        float w = h.wide, d = h.deep, door = DoorAt(h), inner = of == PeakWalling.Stone ? Thick + 0.05f : 0.1f, plane = inner + 0.06f;
        var form = new RoomForm { x0 = inner, x1 = w - inner, z0 = plane, z1 = d - inner, y = 0f, high = h.eaves, stairLeft = true };
        r.Door(door, DoorWide, DoorHigh, -0.05f, 0.02f);
        r.Threshold(new Vector3(door - DoorWide * 0.5f + 0.06f, 0.02f, -0.05f), new Vector3(door + DoorWide * 0.5f - 0.06f, 2f, plane + 0.3f), -0.05f);
        r.Room(new Vector3(inner, 0.02f, plane + 0.3f), new Vector3(w - inner, 2f, d - inner));
        r.Within = true;
        r.Begin(KitPart.Floor, PeakParts.Board);
        if (of == PeakWalling.Stone)
            for (int k = 0; k * 0.62f < w - 0.1f; k++)
                for (int m = 0; m * 0.7f < d - 0.1f; m++) r.Box(U(h.seed, k * 13 + m, 9841) < 0.6f ? PeakParts.Stone : PeakParts.Bare, new Vector3(k * 0.62f + 0.01f, -0.22f, m * 0.7f + 0.01f), new Vector3(Mathf.Min(w, k * 0.62f + 0.61f), 0.02f, Mathf.Min(d, m * 0.7f + 0.69f)));
        else PeakParts.Floor(r, 0.03f, w - 0.03f, 0f, d - 0.03f, 0.02f, h.seed, true);
        r.Within = false;
        var made = new KitRecipe(Id, "within", BuildingRole.Furniture, false, w, d, h.seed) { floor = 0.02f };
        var g = new Grown(made);
        var own = Households.TryGetValue(h.household.name, out var said) ? said : (Usual[(int)(U(h.seed, 5, 9842) * 4.99f)], Hooks[(int)(U(h.seed, 6, 9842) * 4.99f)]);
        RookeryRooms.Furnish(made, g, form, own.Item1, own.Item2, h.seed);
        made = made.Restyled(l => Looks.TryGetValue(l, out var to) ? to : l);
        foreach (var s in made.within) r.within.Add(s.Moved(Quaternion.identity, Vector3.zero, -1));
        Joined(r, made, Quaternion.identity, Vector3.zero);
        r.glows.AddRange(made.glows);
        r.rests.AddRange(made.rests);
        r.glows.Add(new KitSolid(SolidShape.Dome, PeakParts.Flame, -1, new Vector3(w * 0.5f, 1.95f, d * 0.5f), Vector3.one * 0.32f, Quaternion.identity, 0));
        r.Within = true;
        for (int k = 0; k < 3; k++) PeakParts.Beam(r, new Vector3(0.05f, h.eaves - 0.08f, d * (k + 1f) / 4f), new Vector3(w - 0.05f, h.eaves - 0.08f, d * (k + 1f) / 4f), 0.12f, 0.14f);
        r.Within = false;
    }

    public static string Said(SettlementBuilding h) => h.household.name;

    public static string[] Features(SettlementBuilding h)
    {
        string With(bool has, string what) => (has ? "+" : "-") + what;
        return new[] { h.kit, h.household.use, With(h.chimney, "flue"), With(h.wide > 5.4f, "wide"), With(h.household.standing == Standing.High, "blue door") };
    }
}
