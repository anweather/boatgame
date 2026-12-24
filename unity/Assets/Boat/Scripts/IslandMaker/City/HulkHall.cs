using System.Linq;
using UnityEngine;

// The flagship of the hulk landing from inside (docs/design/studies/city-from-ground/quarters/hulks/inside/): her great cabin behind the red door, where berths are given out; a broad stair down through its floor into the hall of the harbour court, the whole hold of a great ship open from her keel to the beams under the market, her ribs showing, the mainmast standing through it, a gallery along either side at the upper gunports, the figureheads of the ships that were lost standing under it and looking in, a lamp hung for each, the name of each on a board over her head, and at the mast's foot the court's round table under the great knot; and above, under the poop, the cabin of the one who keeps the court's book.
public static class HulkHall
{
    const string Plank = RigShapes.Plank, OldPlank = RigShapes.OldPlank, Fresh = RigShapes.Fresh, Tar = RigShapes.Tar, OldTar = RigShapes.OldTar, Brown = RigShapes.Brown, Iron = RigShapes.Iron, Red = RigShapes.Red, Bleached = RigShapes.Bleached, Gilt = RigShapes.Gilt;
    public const float Floor = -4.5f, Gallery = -2.28f, From = 11.6f, To = 41f, StairWide = 1.5f, StairHead = 40f, StairFoot = 34.2f, GalleryFrom = 14f, GalleryTo = 31f;
    const float GalleryWide = 1.35f, Low = 5.6f;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static float U(int k, int n, int salt) => RigShapes.U(k, n, salt);

    static float StairX(float xc) => xc + 2.9f;

    static float HoleFrom => StairHead + (StairFoot - StairHead) * (2.2f / -Floor);

    public static void Make(KitRecipe r, Grown g, HullForm h, SettlementBuilding b)
    {
        float xc = b.wide * 0.5f;
        var plumb = HulkInside.Plumb(b);
        Cabin(r, g, h, xc, plumb, b);
        Hold(r, g, h, xc, plumb, b);
    }

    static void Cabin(KitRecipe r, Grown g, HullForm h, float xc, Vector3 plumb, SettlementBuilding b)
    {
        const float from = HulkLandingKit.CabinAt + 0.08f, to = 49.5f, high = HulkLandingKit.Quarter - 0.24f;
        var gap = new HulkGap(HoleFrom, StairHead, StairX(xc) - xc - StairWide * 0.5f - 0.04f, StairX(xc) - xc + StairWide * 0.5f + 0.04f);
        HulkInside.Hold(g, h, from, to, Low, high, HulkLandingKit.CabinPorts(h, Low), HulkInside.Side.Washed, null, false, true, false, gap);
        HulkLandingKit.SternWallOf(g, h, Low);
        var room = new HulkRoom("in the great cabin", HulkInside.Edge(h, from + 0.06f, to, Low + 0.1f, 0.3f), 0.02f, high, new Vector2(xc, 34.2f));
        room.Doorway(xc, HulkLandingKit.CabinAt + 0.14f, 0.76f);
        room.Leave(new Vector2(xc, 34f), Vector2.right, 0.95f, 0.95f);
        float mid = (HoleFrom + StairHead) * 0.5f;
        room.Keep(new Vector2(StairX(xc), mid), Vector2.up, (StairHead - HoleFrom) * 0.5f + 0.06f, StairWide * 0.5f + 0.1f);
        room.Leave(new Vector2(StairX(xc), StairHead + 0.55f), Vector2.right, 0.75f, 0.5f);
        room.Use("the head of the stair", new Vector2(StairX(xc), StairHead + 0.55f));
        room.Put(HulkThings.WindowSeat(CityLooks.Madder), new Vector2(xc - 1.6f, 50f));
        room.Put(HulkThings.WindowSeat(CityLooks.Madder), new Vector2(xc + 1.6f, 50f));
        room.Stand(HulkThings.HungTable(6, 2.3f), new Vector2(xc - 0.4f, 44.4f), 90f);
        room.Put(HulkWorkThings.Work(HulkTrade.Berths), new Vector2(xc - 5f, 37f));
        room.Put(HulkWorkThings.Work(HulkTrade.Ledger), new Vector2(xc - 5f, 40f));
        room.Put(HulkThings.Stove(), new Vector2(xc + 5f, 43.6f));
        room.Put(HulkWorkThings.Work(HulkTrade.Captain), new Vector2(xc - 4.6f, 45f));
        room.Put(HulkThings.Pegs(CityLooks.Woad, 4), new Vector2(xc - 3f, 33f));
        room.Put(HulkThings.Chest(Red, 2), new Vector2(xc - 5f, 42.4f), true, false);
        room.Put(HulkThings.Chest(Brown, 1), new Vector2(xc + 5f, 46.6f), true, false);
        var lit = HulkInside.Storey(r, room);
        lit.doors.Add(V(xc, 1.2f, HulkLandingKit.CabinAt));
        HulkInside.Daylight(lit, h, HulkLandingKit.CabinPorts(h, Low), from, to);
        for (int k = -1; k <= 1; k++) lit.windows.Add((h.On(h.length, Low + 1.3f, 2.6f * k) + h.fore * 0.5f, 1.5f, RigShapes.Sail));
        HulkInside.Fill(r, g, room, lit, plumb, 7, true);
        HulkRoomWalls.Walls(r, g, room, lit, plumb, new[] { new Vector2(xc, 33.2f), new Vector2(xc, 49.6f), new Vector2(xc - 2.5f, 49.6f), new Vector2(xc + 2.5f, 49.6f) }, 5, 5);
        HulkInside.Lamps(r, g, room, lit, plumb, new Vector2(xc - 0.4f, 44.4f), new Vector2(xc - 1.4f, 36f), new Vector2(xc - 1f, 40f), new Vector2(xc + 3.6f, 46.6f));
        g.within = true;
        g.shown = GrownShown.Whole;
        float x0 = StairX(xc) - StairWide * 0.5f - 0.05f, x1 = StairX(xc) + StairWide * 0.5f + 0.05f;
        var posts = new[] { V(x0, 0f, StairHead), V(x0, 0f, mid), V(x0, 0f, HoleFrom - 0.05f), V(x1, 0f, HoleFrom - 0.05f), V(x1, 0f, mid), V(x1, 0f, StairHead) };
        foreach (var p in posts)
        {
            RigShapes.Spar(g, p, p + Vector3.up * 0.95f, 0.1f, 0.08f, Red, 7);
            RigShapes.Fender(g, p + Vector3.up * 0.97f, Vector3.up, 0.03f, 0.05f, 1);
        }
        for (int k = 1; k < posts.Length; k++)
        {
            RigShapes.Beam(g, Gilt, posts[k - 1] + Vector3.up * 0.9f, posts[k] + Vector3.up * 0.9f, 0.06f, 0.05f);
            RigShapes.Line(g, posts[k - 1] + Vector3.up * 0.48f, posts[k] + Vector3.up * 0.48f, 0.05f, 0.045f, 5);
        }
        foreach (float x in new[] { x0, x1 }) RigShapes.Beam(g, OldTar, V(x, -0.11f, HoleFrom - 0.04f), V(x, -0.11f, StairHead + 0.02f), 0.06f, 0.24f);
        foreach (float z in new[] { HoleFrom - 0.04f, StairHead + 0.03f }) RigShapes.Beam(g, OldTar, V(x0, -0.11f, z), V(x1, -0.11f, z), 0.06f, 0.24f);
        g.within = false;
        g.shown = GrownShown.Always;
    }

    public static Vector2? Upper(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, float from)
    {
        float xc = b.wide * 0.5f, floor = Low + HulkLandingKit.Quarter, high = HulkLandingKit.Poop - HulkLandingKit.Quarter - 0.16f;
        var plumb = HulkInside.Plumb(b);
        HulkInside.Hold(g, h, from + 0.05f, 49.8f, floor + 0.02f, high, HulkLandingKit.UpperPorts(h, from, floor), HulkInside.Side.Lined, null, false, true, false);
        var door = new Vector2(xc + 0.9f, from + 0.55f);
        var room = new HulkRoom("in the book keeper's cabin", HulkInside.Edge(h, from + 0.08f, 49.6f, floor + 0.1f, 0.3f), HulkLandingKit.Quarter + 0.02f, high, door);
        room.Leave(door, Vector2.right, 0.5f, 0.52f);
        room.Put(HulkThings.WindowSeat(CityLooks.Woad), new Vector2(xc, 50f));
        room.Put(HulkWorkThings.Work(HulkTrade.Log), new Vector2(xc - 5f, 45f));
        room.Put(HulkThings.Bunk(CityLooks.Madder, CityLooks.Linen, false), new Vector2(xc + 5f, 46f));
        bool lit0 = room.Put(HulkThings.Stove(), new Vector2(xc - 5f, 42f));
        var stove = room.placed[^1];
        room.Stand(HulkThings.HungTable(2, 1.2f), new Vector2(xc, 45.6f), 0f);
        room.Put(HulkThings.Pegs(CityLooks.Madder, 1), new Vector2(xc + 3f, 41f), true, false);
        room.Put(HulkThings.Wash(), new Vector2(xc + 5f, 43f), true, false);
        room.Put(HulkThings.Chest(Red, 4), new Vector2(xc + 4f, 49f), true, false);
        var lit = HulkInside.Storey(r, room);
        lit.doors.Add(V(door.x, HulkLandingKit.Quarter + 1.1f, from));
        for (int k = -1; k <= 1; k++) lit.windows.Add((h.On(h.length, floor + 1.3f, 2.2f * k) + h.fore * 0.45f, 1.3f, RigShapes.Sail));
        HulkInside.Fill(r, g, room, lit, plumb, 11, false);
        HulkRoomWalls.Walls(r, g, room, lit, plumb, new[] { new Vector2(xc, 49.6f), new Vector2(xc - 2f, 49.6f), new Vector2(xc + 2f, 49.6f), door }, 9, 3);
        HulkInside.Lamps(r, g, room, lit, plumb, new Vector2(xc, 45.4f), new Vector2(xc - 1.6f, 43f));
        return lit0 ? stove.On(0.1f, 0.16f) : null;
    }

    static readonly string[] robes = { CityLooks.Woad, RigShapes.Bleached, CityLooks.Madder, CityLooks.Mossed, RigShapes.Brown, CityLooks.TanSail, CityLooks.Slate, RigShapes.Fresh };

    static float Wall(HullForm h, float z, float y) => h.Wide(z, Low + y) - 0.24f;

    static void Hold(KitRecipe r, Grown g, HullForm h, float xc, Vector3 plumb, SettlementBuilding b)
    {
        float floor = Low + Floor, high = -Floor - 0.2f;
        var ports = HulkLandingKit.FlagPorts(h, b);
        HoldPlanked(g, h, xc, floor, ports);
        r.ladders.Add((V(StairX(xc), Floor, StairFoot), V(StairX(xc), 0f, StairHead), StairWide));
        Galleries(g, h, xc);
        var mast = V(xc, Floor, HulkLandingKit.MainAt);
        g.Tube(new[] { mast, mast + Vector3.up * 2f, V(xc, 0f, mast.z) }, _ => 0.6f, 14, (_, j) => j % 2 == 0 ? OldTar : OldPlank);
        for (int k = 0; k < 9; k++) RigShapes.Fender(g, mast + Vector3.up * (2.5f + 0.11f * k), Vector3.up, 0.6f, 0.055f, k);
        for (int k = 0; k < 4; k++) RigShapes.Slab(g, OldTar, mast + Quaternion.Euler(0f, 90f * k, 0f) * V(0f, 0.18f, 0.72f), V(1.6f, 0.36f, 0.24f), Quaternion.Euler(0f, 90f * k, 0f));
        g.within = false;
        var room = new HulkRoom("in the court's hall", HulkInside.Edge(h, From + 0.2f, To - 0.15f, floor + 0.15f, 0.36f), Floor + 0.02f, high, new Vector2(StairX(xc), StairFoot - 0.5f));
        room.Keep(new Vector2(StairX(xc), (StairFoot + StairHead) * 0.5f), Vector2.up, (StairHead - StairFoot) * 0.5f, StairWide * 0.5f + 0.06f);
        room.Keep(new Vector2(xc, mast.z), Vector2.right, 0.92f, 0.92f);
        HoldFurnished(r, g, h, xc, plumb, ports, room);
    }

    static void HoldPlanked(Grown g, HullForm h, float xc, float floor, System.Collections.Generic.List<HullHole> ports)
    {
        g.within = true;
        g.shown = GrownShown.Whole;
        HulkShapes.Strakes(g, h, From, To, _ => floor - 0.05f, _ => Low + 0.03f, 13, (j, k) => j is > 0 and < 5 ? U(j, k, 9402) < 0.15f ? Plank : CityLooks.OldLimewash : U(j + 40, k, 9402) is var u && u < 0.14f ? OldTar : u < 0.5f ? Brown : OldPlank, ports, 1.5f, false, 0.12f);
        HulkShapes.Deck(g, h, From, To, _ => floor + 0.004f, 0.36f, (k, i) => U(k, i, 9403) is var u && u < 0.3f ? OldPlank : u < 0.34f ? Fresh : Plank, 0.12f, 1.5f, true, null, 0f);
        HulkShapes.Deck(g, h, From, To, _ => Low - 0.05f, 0.4f, (k, i) => U(k, i, 9404) < 0.35f ? Brown : OldPlank, 0.12f, 2f, false, new HulkGap(HoleFrom, StairHead, StairX(xc) - xc - StairWide * 0.5f - 0.04f, StairX(xc) - xc + StairWide * 0.5f + 0.04f), 0f);
        HulkShapes.Deck(g, h, From, To, _ => Low - 0.035f, 1f, (_, _) => OldTar, 0.04f, 2f, true, new HulkGap(HoleFrom, StairHead, StairX(xc) - xc - StairWide * 0.5f - 0.04f, StairX(xc) - xc + StairWide * 0.5f + 0.04f), 0f);
        for (float z = From + 0.7f; z < To; z += 1.45f)
            foreach (float s in new[] { -1f, 1f })
            {
                if (ports.Any(o => o.hand == s && Mathf.Abs(o.at - z) < o.half + 0.2f)) continue;
                g.Tube(Enumerable.Range(0, 9).Select(i => h.Skin(z, Mathf.Lerp(floor - 0.05f, Low - 0.1f, i / 8f), s, -0.2f)).ToArray(), t => 0.17f - 0.04f * t, 6, (_, _) => OldPlank, null, false);
                Vector3 knee = h.Skin(z, Low - 1.1f, s, -0.3f), up = h.On(z, Low - 0.2f, s * (h.Wide(z, Low) - 1.5f));
                g.Tube(new[] { knee, Vector3.Lerp(knee, up, 0.45f) - V(s * -0.16f, 0.12f, 0f), up }, _ => 0.13f, 6, (_, _) => Brown);
            }
        for (float z = From + 0.7f; z < To; z += 1.45f)
        {
            float w = h.Wide(z, Low) - 0.14f, right = z > HoleFrom - 0.2f && z < StairHead + 0.2f ? StairX(xc) - xc - StairWide * 0.5f - 0.06f : w;
            RigShapes.Beam(g, Brown, V(xc - w, -0.2f, z), V(xc + right, -0.2f, z), 0.26f, 0.28f);
        }
        foreach (float x in new[] { -2.4f, 2.4f }) RigShapes.Beam(g, OldTar, V(xc + x, -0.4f, From), V(xc + x, -0.4f, StairFoot - 0.6f), 0.22f, 0.16f);
        foreach (float z in new[] { From, To })
        {
            float w = h.Wide(z, Low - 1f);
            for (int k = 0; k < 34; k++) RigShapes.Slab(g, U(k, (int)z, 9405) < 0.4f ? OldPlank : Brown, V(xc - w + 2f * w * (k + 0.5f) / 34f, Floor * 0.5f, z), V(2f * w / 34f + 0.002f, -Floor, 0.06f + 0.02f * (k % 2)), Quaternion.identity);
            foreach (float y in new[] { -3.2f, -1.2f }) RigShapes.Beam(g, OldTar, V(xc - w, y, z + (z == From ? 0.08f : -0.08f)), V(xc + w, y, z + (z == From ? 0.08f : -0.08f)), 0.08f, 0.2f);
        }
        Stair(g, xc);
    }

    static void HoldFurnished(KitRecipe r, Grown g, HullForm h, float xc, Vector3 plumb, System.Collections.Generic.List<HullHole> ports, HulkRoom room)
    {
        room.Leave(new Vector2(xc, 28.6f), Vector2.up, 4.4f, 1f);
        var lit = HulkInside.Storey(r, room, 0.5f);
        lit.lo.y = Floor - 0.1f;
        lit.hi.y = -0.02f;
        foreach (float s in new[] { -1f, 1f })
        {
            var l = Climb(h, xc, s);
            room.Keep(l.On(l.Long * 0.5f), l.Way, l.Long * 0.5f, HulkLadder.Wide * 0.5f + 0.02f);
            room.Leave(l.On(-0.42f), l.Way, 0.36f, 0.36f);
            room.Use("the foot of the gallery's ladder", l.On(-0.42f));
            HulkInside.Ladder(r, g, l, 0.12f, false);
        }
        g.within = true;
        g.shown = GrownShown.Whole;
        Court(r, g, h, xc, lit, room, plumb);
        Lost(r, g, h, xc, lit, room, plumb);
        g.within = true;
        g.shown = GrownShown.Whole;
        foreach (var o in ports.Where(o => o.at > From && o.at < To)) if ((int)(o.at * 5f) % 3 == 0) lit.windows.Add((h.Skin(o.at, (o.lo + o.hi) * 0.5f, o.hand, -0.45f), 2.2f, RigShapes.Sail));
        lit.windows.Add((V(StairX(xc), -0.5f, HoleFrom + 0.4f), 0.6f, RigShapes.Sail));
        lit.doors.Add(V(StairX(xc), -1.2f, StairFoot + 1.6f));
        g.within = false;
        g.shown = GrownShown.Always;
        HulkInside.Fill(r, g, room, lit, plumb, 3, false);
    }

    static HulkLadder Climb(HullForm h, float xc, float s) => new(V(xc + s * (Wall(h, 30.2f, Gallery) - GalleryWide - 2.02f), Floor + 0.02f, 30.2f), new Vector2(s, 0f), Gallery - Floor - 0.02f);

    static void Stair(Grown g, float xc)
    {
        int n = Mathf.RoundToInt(-Floor / 0.185f);
        float x = StairX(xc);
        Vector3 At(float t, float side) => V(x + side, Mathf.Lerp(Floor, 0f, t), Mathf.Lerp(StairFoot, StairHead, t));
        for (int k = 1; k < n; k++) RigShapes.Slab(g, k % 4 == 1 ? OldPlank : Plank, At(k / (float)n, 0f) - Vector3.up * 0.03f, V(StairWide - 0.08f, 0.06f, (StairHead - StairFoot) / n + 0.06f), Quaternion.identity);
        foreach (float s in new[] { -0.5f, 0.5f })
        {
            RigShapes.Beam(g, OldTar, At(0f, s * StairWide), At(1f, s * StairWide) - Vector3.up * 0.05f, 0.08f, 0.32f);
            for (int k = 0; k < 4; k++) RigShapes.Spar(g, At(0.03f + 0.19f * k, s * (StairWide + 0.1f)), At(0.03f + 0.19f * k, s * (StairWide + 0.1f)) + Vector3.up * 0.95f, 0.09f, 0.07f, k == 0 ? Red : OldPlank, 7);
            RigShapes.Line(g, At(0.03f, s * (StairWide + 0.1f)) + Vector3.up * 0.95f, At(0.6f, s * (StairWide + 0.1f)) + Vector3.up * 0.95f, 0.08f, 0.055f, 6);
        }
    }

    static void Galleries(Grown g, HullForm h, float xc)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            const int parts = 14;
            for (int k = 0; k < parts; k++)
            {
                float z0 = Mathf.Lerp(GalleryFrom, GalleryTo, k / (float)parts), z1 = Mathf.Lerp(GalleryFrom, GalleryTo, (k + 1f) / parts), zm = (z0 + z1) * 0.5f, w = Wall(h, zm, Gallery);
                for (int j = 0; j < 5; j++)
                {
                    float x = w + 0.1f - (GalleryWide + 0.1f) * (j + 0.5f) / 5f;
                    RigShapes.Slab(g, U(k + 20 * j, s > 0f ? 1 : 2, 9406) < 0.4f ? OldPlank : Plank, V(xc + s * x, Gallery - 0.03f, zm), V((GalleryWide + 0.1f) / 5f - 0.012f, 0.06f, z1 - z0 - 0.008f), Quaternion.Euler(0f, s * Mathf.Atan2(Wall(h, z1, Gallery) - Wall(h, z0, Gallery), z1 - z0) * Mathf.Rad2Deg, 0f));
                }
                if (k % 2 == 0) RigShapes.Beam(g, Brown, V(xc + s * (w + 0.05f), Gallery - 0.14f, zm), V(xc + s * (w - GalleryWide), Gallery - 0.14f, zm), 0.16f, 0.16f);
                float in0 = Wall(h, z0, Gallery) - GalleryWide + 0.05f, in1 = Wall(h, z1, Gallery) - GalleryWide + 0.05f;
                RigShapes.Beam(g, OldTar, V(xc + s * in0, Gallery - 0.08f, z0), V(xc + s * in1, Gallery - 0.08f, z1), 0.08f, 0.18f);
                if (z1 > 29.4f) continue;
                RigShapes.Beam(g, Brown, V(xc + s * in0, Gallery + 0.92f, z0), V(xc + s * in1, Gallery + 0.92f, z1), 0.09f, 0.07f);
                for (int j = 0; j < 4; j++)
                {
                    float t = (j + 0.5f) / 4f, x = Mathf.Lerp(in0, in1, t), z = Mathf.Lerp(z0, z1, t);
                    g.Tube(new[] { V(xc + s * x, Gallery, z), V(xc + s * x, Gallery + 0.3f, z), V(xc + s * x, Gallery + 0.88f, z) }, u => 0.03f + 0.022f * Mathf.Sin(Mathf.PI * u), 6, (_, _) => j == 0 ? Red : OldPlank, null, false);
                }
                if (k % 3 == 0) g.Tube(new[] { V(xc + s * in0, Floor, z0), V(xc + s * in0, Gallery, z0), V(xc + s * in0, -0.3f, z0) }, _ => 0.1f, 8, (_, _) => OldTar);
            }
            for (int k = 0; k < 5; k++)
            {
                float z = 15.6f + 2.9f * k, w = Wall(h, z, Gallery) - 0.3f;
                RigShapes.Cask(g, V(xc + s * w, Gallery, z), 0.42f, 0.18f, false, 0f, k % 2 == 0 ? Brown : OldPlank);
                RigShapes.Coil(g, V(xc + s * (w + 0.02f), Gallery, z + 0.8f), 0.2f, 4, 0.05f);
            }
        }
    }

    static void Court(KitRecipe r, Grown g, HullForm h, float xc, KitStorey lit, HulkRoom room, Vector3 plumb)
    {
        var at = V(xc, Floor, 17.4f);
        g.Tube(new[] { at + Vector3.up * 0.7f, at + Vector3.up * 0.78f, at + Vector3.up * 0.79f }, t => t < 0.9f ? 1.5f : 1.46f, 24, (i, j) => j > 0 ? i % 4 == 0 ? OldPlank : Plank : OldTar);
        g.Tube(Enumerable.Range(0, 25).Select(i => at + V(1.5f * Mathf.Cos(RigShapes.Round * i / 24f), 0.76f, 1.5f * Mathf.Sin(RigShapes.Round * i / 24f))).ToArray(), _ => 0.045f, 6, (_, j) => j % 6 == 0 ? Gilt : Brown, null, false);
        g.Tube(new[] { at, at + Vector3.up * 0.2f, at + Vector3.up * 0.55f, at + Vector3.up * 0.7f }, t => 0.5f - 0.24f * Mathf.Sin(Mathf.PI * t), 12, (_, _) => OldTar);
        RigShapes.Slab(g, CityLooks.Linen, at + V(0.1f, 0.81f, 0.2f), V(0.9f, 0.015f, 0.6f), Quaternion.Euler(0f, 14f, 0f));
        RigShapes.Slab(g, Brown, at + V(-0.7f, 0.85f, -0.3f), V(0.5f, 0.1f, 0.36f), Quaternion.Euler(0f, -30f, 0f));
        g.Tube(new[] { at + V(0.8f, 0.8f, -0.5f), at + V(0.8f, 0.84f, -0.5f), at + V(0.8f, 1f, -0.5f), at + V(0.8f, 1.05f, -0.5f) }, t => 0.14f - 0.09f * t, 10, (_, _) => Gilt);
        room.Keep(new Vector2(xc, at.z), Vector2.right, 1.4f, 1.4f);
        for (int k = 0; k < 9; k++)
        {
            float a = RigShapes.Round * (k + 0.5f) / 9f;
            if (k == 6) continue;
            var out_ = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var turn = Quaternion.LookRotation(out_, Vector3.up);
            var seat = at + out_ * 2.05f;
            RigShapes.Slab(g, k % 2 == 0 ? Plank : OldPlank, seat + Vector3.up * 0.44f, V(0.62f, 0.07f, 0.46f), turn);
            foreach (float x in new[] { -0.24f, 0.24f }) RigShapes.Slab(g, OldTar, seat + turn * V(x, 0.21f, 0f), V(0.07f, 0.42f, 0.4f), turn);
            RigShapes.Slab(g, k % 2 == 0 ? CityLooks.Madder : CityLooks.Woad, seat + Vector3.up * 0.49f, V(0.52f, 0.04f, 0.38f), turn);
            var world = turn * Vector3.back;
            r.Rest(seat + Vector3.up * 0.48f, Mathf.Atan2(world.x, world.z) * Mathf.Rad2Deg, false);
            room.Keep(new Vector2(seat.x, seat.z), new Vector2(out_.x, out_.z), 0.24f, 0.32f);
        }
        room.Use("the court's table", new Vector2(xc, at.z - 2.4f + 4.9f));
        var chair = V(xc, Floor, 12.9f);
        RigShapes.Slab(g, OldTar, chair + V(0f, 0.15f, 0f), V(3.4f, 0.3f, 1.5f), Quaternion.identity);
        RigShapes.Slab(g, Red, chair + V(0f, 0.62f, -0.1f), V(1.1f, 0.62f, 0.7f), Quaternion.identity);
        HulkLandingTown.HelmWheel(g, chair + V(0f, 1.95f, -0.52f), Vector3.back, 0.95f);
        foreach (float x in new[] { -0.6f, 0.6f }) RigShapes.Spar(g, chair + V(x, 0.3f, -0.4f), chair + V(x, 2.1f, -0.5f), 0.14f, 0.11f, Brown, 8);
        room.Keep(new Vector2(xc, chair.z), Vector2.right, 1.7f, 0.76f);
        r.Rest(chair + V(0f, 0.94f, 0.1f), 0f, false);
        foreach (float s in new[] { -1f, 1f })
        {
            var stand = chair + V(1.35f * s, 0.3f, 0.2f);
            RigShapes.Spar(g, stand, stand + Vector3.up * 1.5f, 0.09f, 0.07f, Gilt, 7);
            RigShapes.Lantern(r, g, stand + Vector3.up * 2.1f, 0.02f, 0.24f, Gilt);
            r.glows.RemoveAt(r.glows.Count - 1);
            lit.small.Add((stand + Vector3.up * 1.9f, 1.6f, RigShapes.Lamp));
        }
        Vector3 K(float t) => at + V(1.35f * Mathf.Sin(t), 3.35f + 0.34f * Mathf.Sin(2f * t), 0.3f * Mathf.Cos(3f * t));
        g.Tube(Enumerable.Range(0, 65).Select(i => K(RigShapes.Round * i / 64f)).ToArray(), _ => 0.15f, 8, (i, j) => (i + j) % 4 == 0 ? CityLooks.OldRope : CityLooks.Rope, null, false);
        foreach (float x in new[] { -1.3f, 1.3f }) RigShapes.Line(g, at + V(x, 3.4f, 0f), V(xc + x * 0.8f, -0.3f, at.z), 0f, 0.07f, 1);
        lit.lamp = at + V(0f, 2.55f, 0f);
        for (int k = 0; k < 4; k++)
        {
            float a = RigShapes.Round * (k + 0.5f) / 4f;
            Hung(r, g, lit, V(xc + 1.2f * Mathf.Cos(a), -0.4f, at.z + 1.2f * Mathf.Sin(a)), plumb, 1.75f, 0.17f, 5f);
        }
    }

    static void Hung(KitRecipe r, Grown g, KitStorey lit, Vector3 hook, Vector3 plumb, float drop, float size, float shine)
    {
        var at = hook + plumb * drop;
        RigShapes.Line(g, hook, at + Vector3.up * size * 1.6f, 0f, 0.025f, 1);
        RigShapes.Lantern(r, g, at + Vector3.up * size, 0f, size);
        r.glows.RemoveAt(r.glows.Count - 1);
        lit.small.Add((at, shine, RigShapes.Lamp));
    }

    static void Lost(KitRecipe r, Grown g, HullForm h, float xc, KitStorey lit, HulkRoom room, Vector3 plumb)
    {
        int n = 0;
        foreach (float s in new[] { -1f, 1f })
            for (int k = 0; k < 6; k++, n++)
            {
                float z = 14.9f + 2.65f * k, x = Wall(h, z, Floor + 0.3f) - 0.62f;
                var foot = V(xc + s * x, Floor, z);
                var into = V(-s, 0f, 0f);
                RigShapes.Slab(g, OldTar, foot + Vector3.up * 0.24f, V(0.8f, 0.48f, 0.7f), Quaternion.identity);
                RigShapes.Slab(g, Brown, foot + Vector3.up * 0.5f, V(0.9f, 0.05f, 0.8f), Quaternion.identity);
                g.shown = GrownShown.Whole;
                HulkLandingKit.Figurehead(g, foot + Vector3.up * 1.42f - into * 0.22f, into, 0.74f, 3 + n * 5, robes[n % robes.Length], n % 3 == 1 ? Bleached : Fresh);
                float w = Wall(h, z, Gallery - 0.4f);
                RigShapes.Slab(g, Bleached, V(xc + s * (Wall(h, z, Gallery) - GalleryWide - 0.02f), Gallery + 0.34f, z), V(0.05f, 0.26f, 1.5f), Quaternion.identity);
                for (int j = 0; j < 8; j++) if (U(n, j, 9408) > 0.1f) RigShapes.Slab(g, OldTar, V(xc + s * (Wall(h, z, Gallery) - GalleryWide - 0.05f), Gallery + 0.34f, z - 0.55f + 0.16f * j), V(0.015f, 0.15f, U(n, j, 9409) < 0.5f ? 0.03f : 0.09f), Quaternion.identity);
                room.Keep(new Vector2(foot.x, foot.z), Vector2.right, 0.45f, 0.4f);
                Hung(r, g, lit, V(xc + s * (x - 0.95f), Gallery - 0.2f, z), plumb, 0.12f + 0.1f * (n % 3), 0.13f, 4f);
            }
        for (int k = 0; k < 3; k++) Hung(r, g, lit, V(xc + (k % 2 == 0 ? 0.9f : -1.1f), -0.4f, 25f + 3f * k), plumb, 1f + 0.35f * k, 0.2f, 8f);
        for (int k = 0; k < 2; k++)
        {
            float x = xc + (k == 0 ? -1.9f : 1.9f);
            foreach (float z in new[] { 24.6f, 26.4f })
            {
                RigShapes.Beam(g, Plank, V(x, Floor + 0.44f, z - 0.7f), V(x, Floor + 0.44f, z + 0.7f), 0.36f, 0.07f);
                foreach (float d in new[] { -0.5f, 0.5f }) RigShapes.Slab(g, OldTar, V(x, Floor + 0.21f, z + d), V(0.3f, 0.42f, 0.08f), Quaternion.identity);
                room.Keep(new Vector2(x, z), Vector2.up, 0.7f, 0.2f);
                r.Rest(V(x, Floor + 0.48f, z), k == 0 ? 90f : 270f, false);
            }
        }
    }
}
