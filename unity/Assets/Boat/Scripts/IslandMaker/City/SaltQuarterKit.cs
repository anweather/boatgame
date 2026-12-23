using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Hole = SaltParts.Hole;
using HoleKind = SaltParts.HoleKind;

// The kinds of building of the white salt city's landing quarter (docs/design/studies/city-from-ground/quarters/salt/kinds.md), each a building kit recipe made from the settlement plan's building, beside the old SaltKit and using none of it: the court house (blank to the street, a passage that shows a tree and a blue pool, rooms round the court, a stair to the roof, a wind tower breathing into the room behind the great arch), the market shop and the inn (the same house turned out to the square through arches), the raker's vault, the salt works (salting house, boiling house, glass house, barn), the gate between two wind towers, the sweet cistern under its blue dome and the great salt store (SaltStore).
public static class SaltQuarterKit
{
    public const string Id = SaltParts.Id, House = "court house", Vault = "raker's vault", Shop = "market arcade", Works = "salt works", Gate = "wind gate", Cistern = "sweet cistern", Store = "great salt store";
    public static readonly string[] Kinds = { House, Vault, Shop, Works, Gate, Cistern, Store };
    public const string Inn = "inn", Salter = "salter", Dyer = "dyer", DateSeller = "date seller", Salting = "salting house", Boiling = "boiling house", GlassHouse = "glass house", Barn = "salt barn", SeaGate = "sea gate", LandGate = "land gate";
    public const float Under = 0.18f, Ceiling = 3f, Roof = 3.3f, GateRoom = 7.2f;

    const string Block = SaltParts.Block, Pillar = SaltParts.Pillar, Sand = SaltParts.Sand, Palm = SaltParts.Palm, Grey = SaltParts.GreyPalm, Old = SaltParts.Old, Rose = SaltParts.Rose, Pink = SaltParts.Pink, Deep = SaltParts.Deep, Blue = SaltParts.Blue, Bush = SaltParts.Bush, Frond = SaltParts.Frond, Glass = SaltParts.Glass;

    static float U(int seed, int k, int salt) => SaltParts.U(seed, k, salt);

    public static bool Has(string kit) => Array.IndexOf(Kinds, kit) >= 0;

    public static bool Tall(SettlementBuilding h) => h.eaves > 4f;

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { Store => BuildingRole.Great, House => BuildingRole.House, Vault => BuildingRole.PoorHouse, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, h.kit != House && h.kit != Vault, h.wide, h.deep, h.seed) { floor = 0f };
        switch (h.kit)
        {
            case House or Shop: CourtHouse(r, h); break;
            case Vault: RakersVault(r, h); break;
            case Works when h.household.use == Salting: SaltingHouse(r, h); break;
            case Works when h.household.use == Boiling: BoilingHouse(r, h); break;
            case Works when h.household.use == GlassHouse: GlassWorks(r, h); break;
            case Works: BarnOf(r, h); break;
            case Gate when h.household.use == SeaGate: SeaGateOf(r, h); break;
            case Gate: LandGateOf(r, h); break;
            case Cistern: CisternOf(r, h); break;
            case Store: SaltStore.Make(r, h); break;
            default: throw new ArgumentException($"the salt quarter has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        SaltLight.Of(r, h);
        return r;
    }

    public static string[] Features(SettlementBuilding h)
    {
        string With(bool has, string what) => (has ? "+" : "-") + what;
        return new[] { h.household.use, With(Tall(h), "tall"), With(h.wide > 11.4f, "wide"), With(h.mirrored, "mirrored"), h.household.standing.ToString() };
    }

    public static string Said(SettlementBuilding h) => h.kit is House or Shop ? $"{h.household.name}: {(Tall(h) ? "an upper floor over the back" : "a sleeping roof")}, {h.wide:0.0} by {h.deep:0.0} m" : h.household.name;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static SaltWalling Form(int seed, float thick, string inside = Block) => new() { seed = seed, thick = thick, inside = inside };

    public static void Leaf(KitRecipe r, float mid, float wide, float high, float wall, bool pair = false) => TimberParts.Hang(r, U(r.seed, 9, 8201) < 0.5f ? Grey : CityLooks.WornPlank, mid, wall + 0.01f + TimberParts.LeafThick, wide, high, 0f, 0f, 1, pair);

    static Action<KitRecipe> NicheGoods(int seed) => k =>
    {
        switch (seed % 4)
        {
            case 0: SaltParts.Jar(k, V(-0.1f, 0f, 0.1f), 0.24f, 0.42f, Rose, 9, Deep); SaltParts.Jar(k, V(0.13f, 0f, 0.09f), 0.17f, 0.26f, Pillar, 9); break;
            case 1: SaltParts.Lantern(k, V(0f, 0.17f, 0.11f), 0.26f, false); break;
            case 2:
                for (int i = 0; i < 3; i++) k.Add(SolidShape.Smooth, i == 1 ? Pink : Glass, V(-0.15f + 0.15f * i, 0.13f + 0.04f * i, 0.1f), V(0.1f, 0.26f + 0.08f * i, 0.1f), Quaternion.identity);
                break;
            default: SaltParts.Cone(k, V(0f, 0f, 0.11f), 0.2f, 0.4f); k.Add(SolidShape.Dome, Deep, V(0.16f, 0.05f, 0.08f), V(0.12f, 0.1f, 0.12f), Quaternion.identity); break;
        }
    };

    public static void Slab(KitRecipe r, float x0, float z0, float x1, float z1, float y0, float y1, string look, params (float x0, float z0, float x1, float z1)[] gaps)
    {
        r.Begin(KitPart.FlatRoof, look);
        var xs = new SortedSet<float> { x0, x1 };
        var zs = new SortedSet<float> { z0, z1 };
        foreach (var g in gaps)
        {
            xs.Add(g.x0);
            xs.Add(g.x1);
            zs.Add(g.z0);
            zs.Add(g.z1);
        }
        var xa = xs.ToArray();
        var za = zs.ToArray();
        for (int i = 1; i < xa.Length; i++)
            for (int j = 1; j < za.Length; j++)
            {
                float mx = (xa[i] + xa[i - 1]) * 0.5f, mz = (za[j] + za[j - 1]) * 0.5f;
                if (gaps.Any(g => mx > g.x0 && mx < g.x1 && mz > g.z0 && mz < g.z1)) continue;
                r.Box(look, V(xa[i - 1], y0, za[j - 1]), V(xa[i], y1, za[j]));
            }
    }

    public static void Joists(KitRecipe r, float x0, float x1, float z0, float z1, float y, bool acrossX, int seed)
    {
        r.Within = true;
        r.Begin(KitPart.Beam, Palm);
        float run = acrossX ? z1 - z0 : x1 - x0;
        int n = Mathf.Max(2, Mathf.RoundToInt(run / 0.62f));
        for (int k = 0; k < n; k++)
        {
            float at = (acrossX ? z0 : x0) + run * (k + 0.5f) / n, thick = 0.13f + 0.04f * U(seed, k, 8203);
            SaltParts.Bar(r, k % 4 == 1 ? Grey : Palm, acrossX ? V(x0 - 0.05f, y - thick * 0.5f, at) : V(at, y - thick * 0.5f, z0 - 0.05f), acrossX ? V(x1 + 0.05f, y - thick * 0.5f, at) : V(at, y - thick * 0.5f, z1 + 0.05f), thick);
        }
        r.Box(Frond, V(x0, y - 0.012f, z0), V(x1, y, z1));
        r.Within = false;
    }

    public static void Paved(KitRecipe r, float x0, float z0, float x1, float z1, float y, int seed, string a, string b, float tile = 0.62f)
    {
        var s = new SaltParts.Shape(r, GrownShown.Whole);
        int nx = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / tile)), nz = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / tile));
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < nz; j++)
            {
                float xa = Mathf.Lerp(x0, x1, (float)i / nx) + 0.014f, xb = Mathf.Lerp(x0, x1, (i + 1f) / nx) - 0.014f, za = Mathf.Lerp(z0, z1, (float)j / nz) + 0.014f, zb = Mathf.Lerp(z0, z1, (j + 1f) / nz) - 0.014f, up = y + 0.012f + 0.006f * U(seed, i * 41 + j, 8205);
                s.Face(U(seed, i * 41 + j, 8207) < 0.24f ? b : a, Vector3.up, V(xa, up, za), V(xb, up, za), V(xb, up, zb), V(xa, up, zb));
            }
    }

    public readonly struct CourtPlan
    {
        public readonly float t, ti, w, d, front, back, court0, court1, passage, stairX, stairFrom, split, kitchen;
        public readonly bool tall, shop, inn;

        public CourtPlan(SettlementBuilding h)
        {
            shop = h.kit == Shop;
            inn = h.household.use == Inn;
            tall = Tall(h);
            w = h.wide;
            d = h.deep;
            t = 0.44f;
            ti = 0.32f;
            front = t + (inn ? 4.1f : shop ? 3.5f : 2.9f);
            court0 = front + ti;
            back = d - t - (tall ? 3.8f : 3.4f);
            court1 = back;
            passage = shop ? 0f : 1.5f;
            stairX = w - t - 0.98f;
            stairFrom = back - 3.62f;
            split = Mathf.Clamp(t + (w - 2f * t) * 0.56f, t + 3.4f, w - t - 2.5f);
            float inside = w - 2f * t - passage;
            kitchen = !shop && inside > 6.4f ? w - t - 2.7f : 0f;
        }

        public Vector3 Pool => new(t + (stairX - t) * 0.54f, 0f, (court0 + court1) * 0.5f + 0.1f);

        public Vector3 Tree => new(t + 0.75f, 0f, court1 - 0.95f);
    }

    public static (Vector3 at, float high, float crown)? CourtTree(SettlementBuilding h)
    {
        if (h.kit is not (House or Shop)) return null;
        var c = new CourtPlan(h);
        if (c.court1 - c.court0 < 4.4f) return null;
        return (c.Tree, 3.6f + 1.8f * U(h.seed, 3, 8209), 2.5f + 0.7f * U(h.seed, 4, 8211));
    }

    static void CourtHouse(KitRecipe r, SettlementBuilding h)
    {
        var c = new CourtPlan(h);
        int seed = h.seed;
        float w = c.w, d = c.d, t = c.t, ti = c.ti, low = -Under, front = c.front, back = c.back, top = Roof + 0.82f, upper = Roof + 2.75f, door = t + 0.76f;
        bool rich = h.household.standing == Standing.High, brine = h.lean;
        string dado = (seed % 3) switch { 0 => Rose, 1 => Old, _ => Block };

        var face = Form(seed, t);
        face.stain = 0f;
        if (c.shop)
        {
            int arches = c.inn ? 3 : 2;
            float each = (w - 1.2f) / arches;
            for (int k = 0; k < arches; k++) face.With(new Hole(0.6f + each * (k + 0.5f), 0f, each - 0.75f, c.inn ? 2.85f : 2.75f, 1.35f));
        }
        else
        {
            face.With(new Hole(door, 0f, 1.04f, 2.5f, 1.98f));
            int panes = w > 11f ? 3 : 2;
            for (int k = 0; k < panes; k++) face.With(new Hole(Mathf.Lerp(t + 3f, w - 1.3f, panes == 1 ? 0.5f : (float)k / (panes - 1)), 1.95f + 0.25f * (k % 2), 0.42f, 0.78f, 0.45f, HoleKind.Pane));
        }
        SaltParts.Wall(r, V(0f, 0f, 0f), V(w, 0f, 0f), low, top, Vector3.back, face);
        for (int side = 0; side < 2; side++)
        {
            float x = side == 0 ? 0f : w;
            var o = side == 0 ? Vector3.left : Vector3.right;
            var wall = Form(seed + 11 + side, t);
            float rear = c.tall ? upper + 0.7f : top;
            if (c.tall)
            {
                SaltParts.Wall(r, V(x, 0f, 0f), V(x, 0f, back), low, top, o, wall);
                SaltParts.Wall(r, V(x, 0f, back), V(x, 0f, d), low, rear, o, Form(seed + 13 + side, t).With(new Hole((d - back) * 0.62f, Roof + 1.0f, 0.44f, 0.8f, 0.46f, HoleKind.Pane)));
            }
            else SaltParts.Wall(r, V(x, 0f, 0f), V(x, 0f, d), low, top, o, wall);
        }
        var rearWall = Form(seed + 17, t);
        if (brine) rearWall.stain = 1.1f;
        rearWall.With(new Hole(c.split + (w - c.split) * 0.45f, 1.35f, 0.62f, 1.0f, 0.55f, HoleKind.Pane), new Hole(t + (c.split - t) * 0.68f, 1.5f, 0.5f, 0.9f, 0.5f, HoleKind.Pane));
        float nook = t + (c.split - t) * 0.44f;
        rearWall.With(new Hole(nook, 1.15f, 0.62f, 0.95f, 0.5f, HoleKind.Niche), new Hole(c.split - 0.45f, 1.15f, 0.5f, 0.8f, 0.4f, HoleKind.Niche));
        if (c.tall) rearWall.With(new Hole(w * 0.52f, Roof + 0.95f, 0.95f, 1.35f, 0.7f, HoleKind.Pane), new Hole(w * 0.78f, Roof + 1.1f, 0.5f, 0.9f, 0.5f, HoleKind.Pane));
        SaltParts.Wall(r, V(0f, 0f, d), V(w, 0f, d), low, c.tall ? upper + 0.7f : top, Vector3.forward, rearWall);

        float work0 = t + (c.shop ? 0f : c.passage + 0.25f), work1 = c.kitchen > 0f ? c.kitchen - 0.13f : w - t;
        foreach (var (x, k) in new[] { (nook, 0), (c.split - 0.45f, 1) }) SaltThings.Put(r, "in a niche", x, 1.15f, d - t + 0.02f, 0f, NicheGoods(seed + k));
        var inner = Form(seed + 19, ti);
        inner.crust = 0f;
        inner.capped = false;
        var gate = new Hole(door, 0f, 1.16f, 2.45f, 1.5f);
        inner.With(gate);
        float workDoor = c.shop ? 0f : Mathf.Clamp((work0 + work1) * 0.5f, work0 + 0.7f, Mathf.Min(work1, c.stairX) - 0.65f);
        if (!c.shop) inner.With(new Hole(workDoor, 0f, 0.98f, 2.3f, 1.5f));
        else inner.With(new Hole((t + c.stairX) * 0.62f, 1.05f, 1.3f, 1.25f, 0.5f));
        float cookDoor = Mathf.Min(c.kitchen + 0.75f, c.stairX - 0.62f);
        if (c.kitchen > 0f) cookDoor = c.kitchen + 0.6f;
        if (c.kitchen > 0f) inner.With(new Hole(cookDoor, 0f, 0.94f, 2.3f, 1.5f));
        SaltParts.Wall(r, V(t - 0.01f, 0f, c.court0), V(w - t + 0.01f, 0f, c.court0), 0f, Ceiling, Vector3.forward, inner);
        var rim = new SaltWalling { seed = seed + 21, thick = 0.24f, crust = 0f };
        SaltParts.Wall(r, V(t - 0.01f, 0f, c.court0 + 0.06f), V(w - t + 0.01f, 0f, c.court0 + 0.06f), Ceiling, Roof + 0.42f, Vector3.forward, rim);
        void Across(float x, float z0, float z1, float high, params Hole[] holes)
        {
            var f = new SaltWalling { seed = seed + (int)(x * 10f), thick = 0.25f, crust = 0f, batter = 0f, capped = false, ends = false };
            SaltParts.Wall(r, V(x, 0f, z0), V(x, 0f, z1), 0f, high, Vector3.left, f.With(holes));
        }
        if (!c.shop) Across(t + c.passage, t - 0.01f, front + 0.01f, Ceiling);
        if (c.kitchen > 0f) Across(c.kitchen - 0.13f, t - 0.01f, front + 0.01f, Ceiling);
        Slab(r, t - 0.02f, t - 0.02f, w - t + 0.02f, c.court0, Ceiling, Roof, Sand);
        Joists(r, t, w - t, t, front, Ceiling, false, seed);

        float arch = Mathf.Min(c.split - t - 0.7f, 3.5f);
        var great = Form(seed + 23, ti);
        great.crust = 0f;
        great.capped = false;
        great.With(new Hole((t + c.split) * 0.5f, 0f, arch, 2.78f, 1.25f), new Hole((c.split + 0.25f + c.stairX) * 0.5f + 0.02f, 1.1f, 0.5f, 1.05f, 0.6f, HoleKind.Pane));
        SaltParts.Wall(r, V(t - 0.01f, 0f, back), V(w - t + 0.01f, 0f, back), 0f, Ceiling, Vector3.back, great);
        Across(c.split, back + ti - 0.01f, d - t + 0.01f, Ceiling, new Hole(0.72f, 0f, 0.92f, 2.2f, 1.45f));
        float towerWide = rich ? 2.35f : 2.05f, tx = t + towerWide * 0.5f - 0.1f, tz = d - t - towerWide * 0.5f + 0.1f, in_ = towerWide * 0.5f - 0.26f;
        var shaft = (tx - in_, tz - in_, tx + in_, tz + in_);
        Slab(r, t - 0.02f, back - 0.02f, w - t + 0.02f, d - t + 0.02f, Ceiling, Roof, Sand, shaft);
        Joists(r, t, w - t, back + ti, tz - in_ - 0.05f, Ceiling, false, seed + 3);
        float high = Mathf.Max(h.rise, c.tall ? upper + 3.6f : Roof + 4.6f);
        SaltParts.WindTower(r, tx, tz, towerWide, Roof, high, seed);
        if (c.inn) SaltParts.WindTower(r, w - tx, tz, towerWide, upper, high - 1.6f, seed + 1, false);

        SaltParts.Stairs(r, V(c.stairX + 0.49f, 0f, c.stairFrom), Vector3.forward, 0.98f, Roof, back - c.stairFrom);
        r.Begin(KitPart.Wall, Pillar);
        SaltParts.Slat(r, Pillar, V(c.stairX - 0.06f, 0.35f, c.stairFrom), V(c.stairX - 0.06f, Roof + 0.35f, back), 0.13f, 0.34f, Vector3.right);

        if (c.tall)
        {
            float set = back + 1.12f, roof = upper;
            var lip = new SaltWalling { seed = seed + 27, thick = 0.18f, crust = 0f, batter = 0f };
            SaltParts.Wall(r, V(t, 0f, back - 0.02f), V(c.stairX - 0.02f, 0f, back - 0.02f), Roof, Roof + 0.85f, Vector3.back, lip);
            var f = new SaltWalling { seed = seed + 29, thick = 0.28f, crust = 0f };
            f.With(new Hole(w * 0.62f - t, Roof, 0.98f, 2.25f, 1.5f), new Hole(w * 0.37f - t, Roof + 0.8f, 0.85f, 1.3f, 0.7f, HoleKind.Pane));
            SaltParts.Wall(r, V(t - 0.01f, 0f, set), V(w - t + 0.01f, 0f, set), Roof, roof + 0.5f, Vector3.back, f);
            Slab(r, t - 0.02f, set + 0.1f, w - t + 0.02f, d - t + 0.02f, roof - 0.26f, roof, Sand);
            Joists(r, t, w - t, set + 0.28f, d - t, roof - 0.26f, false, seed + 5);
            r.Room(V(t + 0.3f, Roof, set + 0.6f), V(w - t - 0.3f, Roof + 2f, d - t - 0.3f));
            r.Threshold(V(w * 0.62f - 0.3f, Roof, set - 0.4f), V(w * 0.62f + 0.3f, Roof + 2f, set + 0.65f), set);
        }
        else
        {
            var lip = new SaltWalling { seed = seed + 27, thick = 0.2f, crust = 0f, batter = 0f };
            SaltParts.Wall(r, V(t, 0f, back), V(c.stairX - 0.02f, 0f, back), Roof, Roof + 0.72f, Vector3.back, lip);
        }

        Slab(r, 0.05f, 0.05f, w - 0.05f, d - 0.05f, low, 0f, Sand);
        Paved(r, t, c.court0, w - t, c.court1, 0f, seed, Sand, Old);
        Paved(r, t, t * 0.2f, c.shop ? w - t : t + c.passage, front + ti, 0f, seed + 2, Old, Sand, 0.8f);
        Courtyard(r, h, c, seed);
        SaltRooms.Furnish(r, h, c, work0, work1, workDoor, cookDoor, dado);

        float wide = 1.04f;
        if (!c.shop)
        {
            r.Door(door, wide, 2.05f, 0f, 0f);
            r.Threshold(V(door - 0.36f, 0f, 0f), V(door + 0.36f, 2.2f, t + 1.42f), 0f);
            r.Begin(KitPart.Panel, dado);
            foreach (float x in new[] { t + 0.055f, t + c.passage - 0.055f })
            {
                r.Box(dado, V(x - 0.055f, 0f, t + 0.02f), V(x + 0.055f, 0.92f, front));
                r.Box(Deep, V(x - 0.065f, 0.92f, t + 0.02f), V(x + 0.065f, 0.98f, front));
            }
            Leaf(r, door, wide, 1.94f, t);
            SaltParts.BlueTile(r, V(door + 0.95f, 1.5f, -0.05f), Vector3.back, 0.3f);
            r.Room(V(t + 0.3f, 0f, t + 1.42f), V(t + c.passage - 0.3f, 2f, front - 0.1f));
            r.Begin(KitPart.Stair, Old);
            r.Box(Old, V(door - 0.75f, low - 0.1f, -0.42f), V(door + 0.75f, -0.02f, 0.02f));
        }
        else
        {
            float each = (w - 1.2f) / (c.inn ? 3 : 2);
            r.Door(0.6f + each * 0.5f, each - 0.75f, 2.4f, 0f, 0f);
            r.Threshold(V(0.6f + each * 0.5f - 0.5f, 0f, 0f), V(0.6f + each * 0.5f + 0.5f, 2.2f, t + 0.45f), 0f);
            r.Box(Old, V(0.3f, low - 0.1f, -0.5f), V(w - 0.3f, -0.03f, 0.02f));
            ShopFront(r, h, c, seed);
        }
        r.Room(V(t + 0.3f, 0f, c.court0 + 0.1f), V(c.stairX - 0.3f, 2f, c.court1 - 0.1f), false);
        r.Room(V(t + 0.3f, 0f, back + ti + 0.1f), V(c.split - 0.3f, 2f, d - t - 0.3f));
        r.Block(SolidShape.Box, Block, V(0f, 0f, 0f), V(w, Roof, front));
        r.Block(SolidShape.Box, Block, V(0f, 0f, back), V(w, c.tall ? upper : Roof, d));
        if (r.block.Count > 0) r.Block(SolidShape.Box, Block, V(tx - towerWide * 0.5f, Roof, tz - towerWide * 0.5f), V(tx + towerWide * 0.5f, high, tz + towerWide * 0.5f));
        if (U(seed, 6, 8213) < 0.6f || rich) SpoutsAndPoles(r, w, seed);
    }

    static void SpoutsAndPoles(KitRecipe r, float w, int seed)
    {
        r.Begin(KitPart.Beam, Grey);
        for (float x = 1.1f + U(seed, 1, 8215); x < w - 0.8f; x += 1.9f + 0.8f * U(seed, (int)(x * 3f), 8217)) SaltParts.Bar(r, Grey, V(x, Roof - 0.16f, 0.3f), V(x, Roof - 0.2f, -0.42f), 0.12f);
    }

    static void Courtyard(KitRecipe r, SettlementBuilding h, CourtPlan c, int seed)
    {
        var p = c.Pool;
        float a = 0.85f + 0.15f * U(seed, 7, 8219), b = 0.62f + 0.2f * U(seed, 8, 8221), kerb = 0.34f;
        r.Begin(KitPart.Tub, Blue);
        foreach (var (x0, z0, x1, z1) in new[] { (-a, -b, a, -b + 0.2f), (-a, b - 0.2f, a, b), (-a, -b + 0.2f, -a + 0.2f, b - 0.2f), (a - 0.2f, -b + 0.2f, a, b - 0.2f) })
        {
            r.Box(Pillar, p + V(x0, 0f, z0), p + V(x1, kerb - 0.04f, z1));
            r.Box(Blue, p + V(x0 - 0.015f, kerb - 0.13f, z0 - 0.015f), p + V(x1 + 0.015f, kerb, z1 + 0.015f));
        }
        var s = new SaltParts.Shape(r);
        s.Face(SaltParts.Sweet, Vector3.up, p + V(-a + 0.18f, kerb - 0.09f, -b + 0.18f), p + V(a - 0.18f, kerb - 0.09f, -b + 0.18f), p + V(a - 0.18f, kerb - 0.09f, b - 0.18f), p + V(-a + 0.18f, kerb - 0.09f, b - 0.18f));
        if (CourtTree(h) is { } tree)
        {
            r.Begin(KitPart.Tub, Old);
            foreach (var (x0, z0, x1, z1) in new[] { (-0.62f, -0.62f, 0.62f, -0.5f), (-0.62f, 0.5f, 0.62f, 0.62f), (-0.62f, -0.5f, -0.5f, 0.5f), (0.5f, -0.5f, 0.62f, 0.5f) }) r.Box(Old, tree.at + V(x0, 0f, z0), tree.at + V(x1, 0.24f, z1));
            r.Box(CityLooks.EarthFloor, tree.at + V(-0.5f, 0f, -0.5f), tree.at + V(0.5f, 0.17f, 0.5f));
        }
        if (h.household.use == Dyer)
        {
            r.Begin(KitPart.Tub, Old);
            for (int k = 0; k < 3; k++)
            {
                var at = V(c.t + 0.85f + 1.75f * k, 0f, c.court1 + 0.9f - 1.75f + 0.1f * k);
                if (k == 0) continue;
                r.Add(SolidShape.Smooth, Old, at + Vector3.up * 0.42f, V(1.3f, 0.84f, 1.3f), Quaternion.identity);
                r.Add(SolidShape.Smooth, k == 1 ? Deep : Pink, at + Vector3.up * 0.845f, V(1.12f, 0.02f, 1.12f), Quaternion.identity);
            }
            for (int k = 0; k < 4; k++) SaltParts.Washing(r, V(c.t, 5.2f + 0.2f * (k % 2), c.court0 + 0.6f + 1.1f * k), V(c.w - c.t, 5.4f, c.court0 + 0.5f + 1.1f * k), seed + k, Pink, Deep, Rose);
        }
        float jx = c.stairX - 0.42f, jz = c.stairFrom + 2.2f;
        for (int k = 0; k < 2 + seed % 2; k++) SaltParts.Jar(r, V(jx - 0.05f * k, 0f, jz + 0.62f * k), 0.5f - 0.08f * k, 0.72f - 0.14f * k, k == 1 ? Old : Rose, 10, k == 0 ? Blue : null);
        SaltParts.Lantern(r, V(c.t + 0.32f, 2.1f, c.court1 - 0.02f - 0.2f), 0.3f, true);
        if (U(seed, 9, 8223) < 0.62f)
        {
            float z0 = c.court0 + 0.05f, z1 = z0 + 1.5f;
            r.Begin(KitPart.Beam, Palm);
            foreach (float z in new[] { z0 + 0.1f, z1 }) SaltParts.Bar(r, Palm, V(c.t, 2.92f, z), V(c.w - c.t, 2.92f, z), 0.09f);
            SaltParts.Matting(r, V(c.t + 0.1f, 2.99f, z0), c.stairX - c.t - 0.4f, z1 - z0, true, seed);
        }
        else SaltParts.Washing(r, V(c.t, 3.95f, c.court0 + 0.9f), V(c.w - c.t, 4.05f, c.court0 + 1.2f), seed, Pink, CityLooks.Linen, Bush, Deep);
    }

    static void ShopFront(KitRecipe r, SettlementBuilding h, CourtPlan c, int seed)
    {
        float w = c.w, y = 2.95f, out_ = c.inn ? 3.1f : 2.5f;
        r.Begin(KitPart.Post, Palm);
        int posts = c.inn ? 4 : 3;
        for (int k = 0; k < posts; k++)
        {
            float x = Mathf.Lerp(0.25f, w - 0.25f, k / (posts - 1f));
            SaltParts.Bar(r, Palm, V(x, -Under - 0.1f, -out_), V(x, y - 0.35f, -out_), 0.11f);
        }
        SaltParts.Bar(r, Palm, V(0f, y - 0.36f, -out_), V(w, y - 0.36f, -out_), 0.09f);
        for (int k = 0; k < posts - 1; k++)
        {
            float a = Mathf.Lerp(0.2f, w - 0.2f, k / (posts - 1f)), b = Mathf.Lerp(0.2f, w - 0.2f, (k + 1f) / (posts - 1f));
            SaltParts.Awning(r, V(a, y + 0.15f, 0.02f), V(b, y + 0.15f, 0.02f), V(b, y - 0.36f, -out_), V(a, y - 0.36f, -out_), (k + seed) % 2 == 0 ? Pink : Deep, 0.28f, seed + k, (k + seed) % 3 == 0 ? CityLooks.Linen : null);
        }
        var hook = V(w * 0.5f, 2.55f, -0.12f);
        r.sign = h.household.use switch { Inn => "tankard", Salter => "barrel", Dyer => "cloth", DateSeller => "palm", _ => "glass" };
        r.Begin(KitPart.Panel, Grey);
        r.Box(CityLooks.WhiteBoard, hook + V(-0.6f, -0.22f, -0.05f), hook + V(0.6f, 0.2f, 0f));
        for (int k = 0; k < 5; k++) r.Box(Deep, hook + V(-0.46f + 0.2f * k, -0.1f, -0.065f), hook + V(-0.33f + 0.2f * k, 0.08f + 0.05f * (k % 2), -0.05f));
        SaltParts.Lantern(r, V(0.6f + (w - 1.2f) / (c.inn ? 3 : 2), 2.35f, -0.32f), 0.34f, true);
        SaltParts.Lantern(r, V(0.32f, 2.35f, -0.32f), 0.34f, true);
    }

    public static float VaultDoor(int seed, float wide) => wide * 0.5f + (U(seed, 2, 8233) < 0.5f ? -0.62f : 0.62f);

    static void RakersVault(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, porch = 1.45f, t = 0.34f, low = -Under, spring = 1.05f, crown = 4.55f + 0.35f * U(seed, 1, 8231), x0 = t + 0.02f, x1 = w - t - 0.02f, mid = w * 0.5f, z0 = porch, z1 = d;
        foreach (int side in new[] { 0, 1 })
        {
            var f = Form(seed + side, t);
            f.batter = 0f;
            f.capped = false;
            f.stain = 0.55f;
            f.crust = 0.3f;
            SaltParts.Wall(r, V(side == 0 ? 0.02f : w - 0.02f, 0f, z0), V(side == 0 ? 0.02f : w - 0.02f, 0f, z1), low, spring + 0.04f, side == 0 ? Vector3.left : Vector3.right, f);
        }
        SaltParts.Vault(r, x0, x1, z0 + 0.02f, z1 - 0.02f, spring, crown, t, Block, Block, seed);
        float door = VaultDoor(seed, w), other = 2f * mid - door;
        SaltParts.EndWall(r, x0 - 0.01f, x1 + 0.01f, z0 + 0.12f, 0.3f, spring, crown, true, Block, Block, low, new Hole(door, 0f, 0.96f, 2.2f, 1.75f), new Hole(other, 1.0f, 0.62f, 0.9f, 0.5f, HoleKind.Pane), new Hole(mid, 2.9f, 0.5f, 0.75f, 0.35f, HoleKind.Pane));
        SaltParts.EndWall(r, x0 - 0.01f, x1 + 0.01f, z1 - 0.42f, 0.3f, spring, crown, false, Rose, Block, low, new Hole(mid, 2.55f, 0.66f, 0.95f, 0.5f, HoleKind.Pane));
        Slab(r, 0.05f, 0f, w - 0.05f, d - 0.05f, low, 0f, Sand);
        r.Begin(KitPart.Stair, Old);
        r.Box(Old, V(0.1f, low - 0.1f, -0.35f), V(w - 0.1f, -0.03f, 0.02f));
        r.Begin(KitPart.Post, Grey);
        foreach (float x in new[] { 0.28f, w - 0.28f }) SaltParts.Bar(r, Grey, V(x, 0f, 0.16f), V(x, 2.32f, 0.16f), 0.1f);
        SaltParts.Bar(r, Grey, V(0f, 2.3f, 0.16f), V(w, 2.3f, 0.16f), 0.08f);
        SaltParts.Bar(r, Grey, V(0.1f, 2.62f, porch + 0.1f), V(w - 0.1f, 2.62f, porch + 0.1f), 0.08f);
        SaltParts.Matting(r, V(0.05f, 2.5f, 0f), w - 0.1f, porch, true, seed, U(seed, 3, 8235) < 0.5f ? Bush : Frond, 0.06f);
        float bx = other < mid ? 0.62f : w - 0.62f;
        r.Box(Old, V(bx - 0.5f, 0f, porch - 0.38f), V(bx + 0.5f, 0.42f, porch + 0.1f));
        r.Box(Pink, V(bx - 0.42f, 0.42f, porch - 0.34f), V(bx + 0.1f, 0.47f, porch));
        SaltParts.Jar(r, V(door < mid ? 0.42f : w - 0.42f, 0f, porch - 0.28f), 0.42f, 0.58f, Rose, 10, Blue, true);
        Leaf(r, door, 0.96f, 1.72f, z0 + 0.42f);
        r.Door(door, 0.96f, 1.95f, z0 + 0.12f, 0f);
        r.Threshold(V(door - 0.38f, 0f, z0 + 0.1f), V(door + 0.38f, 1.95f, z0 + 0.95f), z0 + 0.12f);
        SaltRooms.Raker(r, h, x0, x1, z0 + 0.42f, z1 - 0.42f, spring, crown, door);
        SaltParts.Lantern(r, V(door + (door < mid ? 0.72f : -0.72f), 1.95f, z0 - 0.12f), 0.28f, true);
        if (U(seed, 4, 8237) < 0.7f) SaltParts.Washing(r, V(0.2f, 2.1f, 0.3f), V(w - 0.2f, 2.1f, 0.24f), seed, CityLooks.Linen, Pink, Bush);
        r.Block(SolidShape.Box, Block, V(0f, 0f, z0), V(w, 2.6f, z1));
    }

    static void Heaped(KitRecipe r, float x, float z, int seed, string look = Pillar, float reach = 0.8f, float high = 0.75f) => SaltParts.Heap(r, V(x, 0f, z), reach, high, look, seed);

    static void Fish(KitRecipe r, Vector3 at, float size, Quaternion turn, string look)
    {
        r.Add(SolidShape.Dome, look, at, new Vector3(size * 0.3f, size, size * 0.1f), turn);
        r.Add(SolidShape.Prism, look, at + turn * V(0f, -size * 0.62f, 0f), new Vector3(size * 0.3f, size * 0.26f, size * 0.05f), turn);
    }

    static void SaltingHouse(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, t = 0.55f, spring = 2.5f, crown = 6.4f, x0 = t, x1 = w - t, low = -Under;
        int bays = Mathf.RoundToInt(d / 4.6f);
        foreach (int side in new[] { 0, 1 })
        {
            float x = side == 0 ? 0f : w;
            var o = side == 0 ? Vector3.left : Vector3.right;
            var f = Form(seed + side, t + 0.02f);
            f.stain = 0.9f;
            f.capped = false;
            for (int k = 0; k < bays; k++) f.With(new Hole(d * (k + 0.5f) / bays, side == 0 || k % 2 == 1 ? 0f : 1f, 2.3f, side == 0 || k % 2 == 1 ? 2.4f : 1.3f, 0.95f));
            SaltParts.Wall(r, V(x, 0f, 0f), V(x, 0f, d), low, spring + 0.05f, o, f);
            r.Begin(KitPart.Wall, Pillar);
            for (int k = 0; k <= bays; k++)
            {
                float z = Mathf.Clamp(d * k / bays, 0.4f, d - 0.4f);
                r.Add(SolidShape.Box, k % 3 == 1 ? Old : Block, V(x + o.x * 0.32f, 1.4f, z), new Vector3(0.75f, 3.1f, 0.8f), Quaternion.Euler(0f, 0f, o.x * 7f));
            }
        }
        SaltParts.Vault(r, x0, x1, 0.02f, d - 0.02f, spring, crown, t, Block, Block, seed);
        SaltParts.EndWall(r, x0 - 0.01f, x1 + 0.01f, 0.3f, 0.45f, spring, crown, true, Block, Block, low, new Hole(w * 0.5f, 0f, 3f, 3.6f, 1.7f), new Hole(w * 0.5f, 4.3f, 0.9f, 1.1f, 0.4f));
        SaltParts.EndWall(r, x0 - 0.01f, x1 + 0.01f, d - 0.75f, 0.45f, spring, crown, false, Block, Block, low, new Hole(w * 0.5f, 0f, 2.4f, 3.1f, 1.5f), new Hole(w * 0.5f, 4.1f, 1.1f, 1.3f, 0.5f));
        Slab(r, 0.05f, 0f, w - 0.05f, d, low, 0f, Sand);
        Paved(r, 0.6f, 0.4f, w - 0.6f, d - 0.4f, 0f, seed, Old, Rose, 1.1f);
        r.Within = true;
        for (int k = 0; k < bays; k++)
        {
            float z = d * (k + 0.5f) / bays, x = w * 0.36f;
            if (k == 0 || k == bays - 1) continue;
            r.Begin(KitPart.Plank, Palm);
            r.Box(Palm, V(x - 0.55f, 0.82f, z - 1.5f), V(x + 0.55f, 0.9f, z + 1.5f));
            foreach (float zz in new[] { z - 1.2f, z + 1.2f }) r.Box(Block, V(x - 0.4f, 0f, zz - 0.16f), V(x + 0.4f, 0.82f, zz + 0.16f));
            SaltParts.Heap(r, V(x - 0.18f, 0.9f, z + 0.9f), 0.42f, 0.3f, Pillar, seed + k, true, 9);
            for (int i = 0; i < 6; i++) Fish(r, V(x + 0.12f - 0.05f * (i % 2), 0.95f, z - 1.25f + 0.32f * i), 0.44f, Quaternion.Euler(90f, 70f + 14f * U(seed, i + k, 8241), 0f), i % 3 == 0 ? CityLooks.Stockfish : SaltParts.Gypsum);
            for (int i = 0; i < 5; i++) SaltParts.Barrel(r, V(w - t - 0.5f - 0.66f * (i % 2), i == 4 ? 0.82f : 0f, z - 0.7f + 0.68f * (i / 2) + (i == 4 ? -0.68f : 0f)), 0.6f, 0.8f, (i + k) % 3 == 0);
            r.Begin(KitPart.Beam, Grey);
            SaltParts.Bar(r, Grey, V(x0 + 0.3f, 3.05f, z), V(x1 - 0.3f, 3.05f, z), 0.13f);
            for (int i = 0; i < 15; i++)
            {
                float fx = x0 + 0.9f + i * (x1 - x0 - 1.8f) / 14f;
                if (Mathf.Abs(fx - w * 0.55f) < 0.6f) continue;
                Fish(r, V(fx, 2.5f, z), 0.72f, Quaternion.Euler(0f, 25f * U(seed, i, 8243), 0f), i % 2 == 0 ? CityLooks.Stockfish : Rose);
            }
        }
        r.Begin(KitPart.Plank, Palm);
        r.Box(Block, V(1f, 0f, 1.6f), V(2.9f, 0.86f, 2.3f));
        r.Box(Palm, V(0.9f, 0.86f, 1.5f), V(3f, 0.94f, 2.4f));
        r.Within = false;
        Heaped(r, w - 1.6f, 2.1f, seed + 4, Pillar, 0.95f, 0.9f);
        for (int k = 1; k < bays; k += 2) SaltParts.Lantern(r, V(w * 0.55f, 3.6f, d * k / bays), 0.42f, true);
        r.Door(w * 0.5f, 3f, 3f, 0.3f, 0f);
        r.Threshold(V(w * 0.5f - 0.6f, 0f, 0f), V(w * 0.5f + 0.6f, 2.2f, 1.2f), 0.3f);
        r.Room(V(w * 0.5f + 0.02f, 0f, 1.1f), V(w * 0.5f + 0.62f, 2f, d - 1.1f), false);
        r.Block(SolidShape.Box, Block, V(0f, 0f, 0f), V(w, 4.8f, d));
    }

    static void BoilingHouse(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, t = 0.5f, spring = 1.9f, crown = 5.2f, low = -Under;
        foreach (int side in new[] { 0, 1 })
        {
            var f = Form(seed + side, t);
            f.capped = false;
            f.stain = 0.8f;
            for (int k = 0; k < 3; k++) f.With(new Hole(d * (k + 0.5f) / 3f, k == 1 ? 0f : 0.8f, 1.9f, k == 1 ? 2f : 1.05f, 0.7f));
            SaltParts.Wall(r, V(side == 0 ? 0f : w, 0f, 0f), V(side == 0 ? 0f : w, 0f, d), low, spring + 0.05f, side == 0 ? Vector3.left : Vector3.right, f);
        }
        float gap0 = d * 0.36f, gap1 = d * 0.6f;
        SaltParts.Vault(r, t, w - t, 0.02f, gap0, spring, crown, t, Old, CityLooks.Smoked, seed);
        SaltParts.Vault(r, t, w - t, gap1, d - 0.02f, spring, crown, t, Old, CityLooks.Smoked, seed + 1);
        r.Begin(KitPart.Beam, Grey);
        for (int k = 0; k < 7; k++) SaltParts.Bar(r, Grey, V(Mathf.Lerp(t, w - t, k / 6f), SaltParts.VaultHigh(Mathf.Lerp(t, w - t, k / 6f), t, w - t, spring, crown) + 0.3f, gap0 - 0.2f), V(Mathf.Lerp(t, w - t, k / 6f), SaltParts.VaultHigh(Mathf.Lerp(t, w - t, k / 6f), t, w - t, spring, crown) + 0.3f, gap1 + 0.2f), 0.13f);
        SaltParts.EndWall(r, t - 0.01f, w - t + 0.01f, 0.2f, 0.4f, spring, crown, true, Block, CityLooks.Smoked, low, new Hole(w * 0.5f, 0f, 2.4f, 3f, 1.5f));
        SaltParts.EndWall(r, t - 0.01f, w - t + 0.01f, d - 0.6f, 0.4f, spring, crown, false, Block, CityLooks.Smoked, low, new Hole(w * 0.5f, 2.2f, 0.9f, 1.1f, 0.5f));
        Slab(r, 0.05f, 0f, w - 0.05f, d, low, 0f, Sand);
        float x0 = w * 0.5f - 1.75f, x1 = w * 0.5f + 1.75f, z0 = d * 0.5f - 1.6f, z1 = d * 0.5f + 1.7f;
        r.Begin(KitPart.Tub, Old);
        foreach (var (a, b, c, e) in new[] { (x0, z0, x0 + 0.4f, z1), (x1 - 0.4f, z0, x1, z1), (x0 + 0.4f, z1 - 0.4f, x1 - 0.4f, z1), (x0 + 1.5f, z0, x0 + 2f, z1 - 0.4f) }) r.Box(Old, V(a, 0f, b), V(c, 0.85f, e));
        r.Box(CityLooks.Tarred, V(x0 - 0.12f, 0.85f, z0 - 0.12f), V(x1 + 0.12f, 0.93f, z1 + 0.12f));
        foreach (var (a, b, c, e) in new[] { (x0 - 0.12f, z0 - 0.12f, x1 + 0.12f, z0 - 0.04f), (x0 - 0.12f, z1 + 0.04f, x1 + 0.12f, z1 + 0.12f), (x0 - 0.12f, z0, x0 - 0.04f, z1), (x1 + 0.04f, z0, x1 + 0.12f, z1) }) r.Box(CityLooks.Tarred, V(a, 0.93f, b), V(c, 1.12f, e));
        r.Box(SaltParts.Pans[1], V(x0, 0.93f, z0), V(x1, 1.03f, z1));
        SaltParts.Heap(r, V(x1 - 0.7f, 1f, z1 - 0.6f), 0.7f, 0.32f, Pillar, seed, true, 10);
        foreach (float x in new[] { x0 + 0.95f, x1 - 0.95f })
        {
            r.Add(SolidShape.Dome, CityLooks.Ember, V(x, 0.12f, z0 + 0.5f), new Vector3(0.9f, 0.26f, 1.2f), Quaternion.identity);
            for (int k = 0; k < 4; k++) SaltParts.Bar(r, k % 2 == 0 ? CityLooks.Tarred : Grey, V(x - 0.3f + 0.2f * k, 0.09f, z0 - 0.45f), V(x - 0.2f + 0.14f * k, 0.22f, z0 + 0.6f), 0.09f);
            r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, V(x, 0.42f, z0 + 0.05f), new Vector3(0.62f, 0.4f, 0.4f), Quaternion.identity);
        }
        for (int k = 0; k < 2; k++)
        {
            float x = k == 0 ? 0.95f : w - 0.95f, z = d - 1.9f;
            r.Begin(KitPart.Plank, Palm);
            for (int row = 0; row < 3; row++)
            {
                r.Box(Grey, V(x - 0.38f, 0.35f + 0.6f * row, z - 1f), V(x + 0.38f, 0.4f + 0.6f * row, z + 1f));
                for (int i = 0; i < 5; i++) SaltParts.Cone(r, V(x, 0.4f + 0.6f * row, z - 0.8f + 0.4f * i), 0.32f, 0.42f);
            }
            foreach (float zz in new[] { z - 0.98f, z + 0.98f }) SaltParts.Bar(r, Palm, V(x, 0f, zz), V(x, 1.75f, zz), 0.08f);
        }
        for (int k = 0; k < 3; k++) SaltParts.Basket(r, V(0.95f, 0f, 1.5f + 0.8f * k), 0.66f, 0.42f, k == 1 ? null : Pillar, seed + k);
        r.Begin(KitPart.Beam, Grey);
        for (int k = 0; k < 14; k++) SaltParts.Bar(r, k % 3 == 0 ? Palm : Grey, V(w - 1.25f + 0.2f * (k % 4), 0.1f + 0.19f * (k / 4), 1.1f), V(w - 1.25f + 0.2f * (k % 4), 0.1f + 0.19f * (k / 4), 3f), 0.18f);
        r.Door(w * 0.5f, 2.4f, 2.8f, 0.2f, 0f);
        r.Threshold(V(w * 0.5f - 0.6f, 0f, 0f), V(w * 0.5f + 0.6f, 2f, 1.1f), 0.2f);
        r.Room(V(w * 0.5f - 1f, 0f, 1f), V(w * 0.5f + 1f, 2f, z0 - 0.9f), false);
        r.Block(SolidShape.Box, Old, V(0f, 0f, 0f), V(w, 3.6f, d));
    }

    static void GlassWorks(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, reach = w * 0.5f - 0.1f;
        var c = V(w * 0.5f, 0f, h.deep * 0.5f);
        SaltParts.Drum(r, c, reach, -Under, 2.6f, 0.5f, Old, CityLooks.Smoked, 12, (0f, 2.2f, 2.5f, 1.3f, Under), (180f, 1.3f, 2.3f, 1.3f, Under), (90f, 1.3f, 1.2f, 0.6f, 1.1f), (270f, 1.3f, 1.2f, 0.6f, 1.1f));
        SaltParts.Domed(r, c + Vector3.up * 2.6f, reach, 4.2f, Block, CityLooks.Smoked, 24, 0.16f, 0.4f, (i, j) => (i * 5 + j * 3) % 11 == 0 ? Old : j > 6 ? CityLooks.Smoked : Block);
        r.Begin(KitPart.Tub, Old);
        r.Add(SolidShape.Smooth, Old, c + Vector3.up * -0.08f, new Vector3(w - 0.4f, 0.16f, w - 0.4f), Quaternion.identity);
        var f = c + V(0.9f, 0f, 0.9f);
        var g = new Grown(r);
        float[] y = { 0f, 0.5f, 1.15f, 1.6f, 2.3f, 6.9f }, o = { 1.2f, 1.25f, 1.1f, 0.62f, 0.42f, 0.34f };
        g.Sheet(16, 5, (i, j) => f + V(Mathf.Cos(0.3926991f * i) * o[j], y[j], Mathf.Sin(0.3926991f * i) * o[j]), (i, j) => j > 2 ? CityLooks.Smoked : (i + j) % 4 == 0 ? Rose : Old, true);
        foreach (float a in new[] { 205f, 250f })
        {
            var way = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            r.Add(SolidShape.Round, CityLooks.Ember, f + way * 1.12f + Vector3.up * 0.95f, new Vector3(0.44f, 0.32f, 0.44f), Quaternion.FromToRotation(Vector3.up, way));
            r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, f + way * 1.34f + Vector3.up * 0.95f, Vector3.one * 0.34f, Quaternion.identity);
        }
        SaltThings.Put(r, "glass on its shelf", c.x - reach + 1f, 0.95f, c.z + 1.2f, 90f + 25f, SaltThings.Shelf(seed, Glass, Pink, Glass, SaltParts.Gypsum));
        SaltThings.Put(r, "blower's bench", c.x - 1.3f, 0f, c.z - 1.5f, 200f, SaltThings.Bench(1.6f, Glass, seed));
        r.Begin(KitPart.Beam, CityLooks.Tarred);
        for (int k = 0; k < 5; k++) SaltParts.Bar(r, CityLooks.Tarred, c + V(2.1f + 0.13f * k, 0f, -2.0f + 0.25f * k), c + V(2.45f + 0.13f * k, 1.6f, -2.3f + 0.25f * k), 0.035f);
        r.Add(SolidShape.Dome, CityLooks.Ember, c + V(-0.7f, 1.12f, -1.05f), Vector3.one * 0.22f, Quaternion.identity);
        SaltParts.Bar(r, CityLooks.Tarred, c + V(-0.7f, 1.06f, -1.05f), c + V(-1.5f, 0.92f, -1.4f), 0.03f);
        SaltParts.Heap(r, c + V(-2f, 0f, 2.2f), 0.7f, 0.5f, Sand, seed, true, 10);
        SaltParts.Heap(r, c + V(-0.6f, 0f, 2.9f), 0.55f, 0.36f, CityLooks.Smoked, seed + 1, true, 10);
        r.Door(w * 0.5f, 2.2f, 2.3f, 0.1f, 0f);
        r.Threshold(V(w * 0.5f - 0.5f, 0f, 0f), V(w * 0.5f + 0.5f, 2f, 1.3f), 0.1f);
        r.Room(c + V(-0.6f, 0f, -3f), c + V(0.6f, 2f, -1.8f), false);
        r.Block(SolidShape.Dome, Old, c + V(-reach, 0f, -reach), c + V(reach, 6.4f, reach));
    }

    static void BarnOf(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, t = 0.6f, floor = 3.4f, top = 7.1f, low = -Under;
        for (int side = 0; side < 4; side++)
        {
            bool along = side < 2;
            var a = side switch { 0 => V(0f, 0f, 0f), 1 => V(0f, 0f, d), 2 => V(0f, 0f, 0f), _ => V(w, 0f, 0f) };
            var b = side switch { 0 => V(w, 0f, 0f), 1 => V(w, 0f, d), 2 => V(0f, 0f, d), _ => V(w, 0f, d) };
            var o = side switch { 0 => Vector3.back, 1 => Vector3.forward, 2 => Vector3.left, _ => Vector3.right };
            var f = Form(seed + side, t);
            f.batter = 0.05f;
            f.stain = 0.7f;
            if (side == 0) f.With(new Hole(w * 0.5f, 0f, 2.8f, 2.9f, 1.4f), new Hole(w * 0.5f, floor + 0.25f, 1.9f, 2.3f, 1.2f));
            else
                for (int k = 0; k < (along ? 2 : 4); k++) f.With(new Hole((along ? w : d) * (k + 0.5f) / (along ? 2f : 4f), floor + 1.3f, 0.6f, 1.1f, 0.6f, HoleKind.Pane));
            SaltParts.Wall(r, a, b, low, top, o, f);
            r.Begin(KitPart.Wall, Block);
            float length = along ? w : d;
            int ribs = along ? 3 : 5;
            for (int k = 0; k < ribs; k++)
            {
                float u = Mathf.Lerp(0.45f, length - 0.45f, k / (ribs - 1f));
                if (side == 0 && k == 1) continue;
                var p = a + (b - a).normalized * u;
                r.Add(SolidShape.Box, k % 2 == 0 ? Block : Old, p + o * 0.18f + Vector3.up * 2.5f, along ? new Vector3(0.8f, 5.4f, 0.8f) : new Vector3(0.8f, 5.4f, 0.8f), Quaternion.AngleAxis(5f, Vector3.Cross(Vector3.up, -o)));
            }
        }
        Slab(r, 0.1f, 0f, w - 0.1f, d - 0.1f, low, 0f, Sand);
        var gap = (w - t - 1.15f, d - t - 5.2f, w - t, d - t - 0.9f);
        Slab(r, t - 0.05f, t - 0.05f, w - t + 0.05f, d - t + 0.05f, floor - 0.18f, floor, CityLooks.OldPlank, gap);
        Slab(r, t - 0.05f, t - 0.05f, w - t + 0.05f, d - t + 0.05f, top - 0.95f, top - 0.6f, Sand);
        Joists(r, t, w - t, t, d - t, top - 0.95f, false, seed);
        r.Within = true;
        r.Begin(KitPart.Beam, Palm);
        for (int k = 0; k < 3; k++)
            for (int j = 0; j < 4; j++) SaltParts.Bar(r, Palm, V(w * (0.25f + 0.25f * k), 0f, d * (0.2f + 0.2f * j)), V(w * (0.25f + 0.25f * k), floor - 0.2f, d * (0.2f + 0.2f * j)), k == 1 ? 0.001f : 0.24f);
        for (int j = 0; j < 4; j++) SaltParts.Bar(r, Grey, V(t, floor - 0.3f, d * (0.2f + 0.2f * j)), V(j > 1 ? gap.Item1 - 0.05f : w - t, floor - 0.3f, d * (0.2f + 0.2f * j)), 0.22f);
        for (int k = 0; k < 16; k++)
        {
            float x = k < 10 ? t + 0.45f + 0.72f * (k % 2) : w - t - 1.75f, z = k < 10 ? 2.2f + 1.05f * (k / 2) : 1.8f + 0.8f * (k - 10);
            if (k < 10) SaltParts.Barrel(r, V(x, 0f, z), 0.66f, 0.9f, false);
            else if (z < d - t - 5.8f) r.Add(SolidShape.Smooth, CityLooks.OldPlait, V(x + 0.6f, 0.34f, z), new Vector3(0.62f, 0.68f, 0.62f), Quaternion.identity);
        }
        for (int k = 0; k < 6; k++) SaltParts.Heap(r, V(t + 1.1f + 1.6f * (k % 2), floor, 3.4f + 2.6f * (k / 2)), 0.85f, 0.75f, k % 2 == 0 ? Pillar : Block, seed + k, true, 10);
        r.Within = false;
        SaltParts.Stairs(r, V((gap.Item1 + gap.Item3) * 0.5f, 0f, gap.Item2 - 0.1f), Vector3.forward, 1.05f, floor, gap.Item4 - gap.Item2 + 0.1f, Block, false);
        r.Begin(KitPart.Beam, Grey);
        SaltParts.Bar(r, Grey, V(w * 0.5f, top - 0.5f, 0.9f), V(w * 0.5f, top - 0.3f, -1.5f), 0.22f);
        SaltParts.Bar(r, CityLooks.Rope, V(w * 0.5f, top - 0.4f, -1.35f), V(w * 0.5f, 1.55f, -1.35f), 0.04f);
        SaltParts.Basket(r, V(w * 0.5f, 0.95f, -1.35f), 0.8f, 0.6f, Pillar, seed);
        SaltParts.Lantern(r, V(w * 0.5f - 1.8f, 2.6f, -0.4f), 0.4f, true);
        r.Glow(SolidShape.Round, CityLooks.Glow, V(w * 0.5f, 2.5f, d * 0.45f), Vector3.one * 0.2f, Quaternion.identity);
        r.Door(w * 0.5f, 2.8f, 2.6f, 0f, 0f);
        r.Threshold(V(w * 0.5f - 0.6f, 0f, 0f), V(w * 0.5f + 0.6f, 2f, 1.2f), 0f);
        r.Room(V(w * 0.5f - 0.7f, 0f, 1.1f), V(w * 0.5f + 0.7f, 2f, d - 1.2f));
        r.Block(SolidShape.Box, Block, V(0f, 0f, 0f), V(w, top, d));
    }

    public static void Wound(KitRecipe r, float x0, float z0, float size, float wide, float y0, float y1, string look, bool core)
    {
        float run = size - 2f * wide, y = y0;
        int n = Mathf.RoundToInt(run / 0.27f), flight = 0;
        float tread = run / n;
        float each = (y1 - y0) / Mathf.Max(1, Mathf.CeilToInt((y1 - y0) / (0.195f * n)));
        r.Begin(KitPart.Stair, look);
        while (y < y1 - 0.02f)
        {
            float rise = Mathf.Min(each, y1 - y);
            int steps = Mathf.Max(1, Mathf.CeilToInt(rise / 0.2f - 0.01f));
            for (int k = 0; k < n; k++)
            {
                float top = y + rise * Mathf.Min(1f, (k + 1f) / steps), a = wide + tread * k, b = a + tread + 0.005f, low = Mathf.Max(y0, top - 0.32f);
                var (p, q) = (flight % 4) switch
                {
                    0 => (V(x0 + a, low, z0), V(x0 + b, top, z0 + wide)),
                    1 => (V(x0 + size - wide, low, z0 + a), V(x0 + size, top, z0 + b)),
                    2 => (V(x0 + size - b, low, z0 + size - wide), V(x0 + size - a, top, z0 + size)),
                    _ => (V(x0, low, z0 + size - b), V(x0 + wide, top, z0 + size - a)),
                };
                r.Box(k % 4 == 2 ? Old : look, p, q);
                if (core) continue;
                const float th = 0.09f;
                var (u, v) = (flight % 4) switch
                {
                    0 => (V(p.x, low, z0 + wide - th), V(q.x, top + 0.85f, z0 + wide)),
                    1 => (V(x0 + size - wide, low, p.z), V(x0 + size - wide + th, top + 0.85f, q.z)),
                    2 => (V(p.x, low, z0 + size - wide), V(q.x, top + 0.85f, z0 + size - wide + th)),
                    _ => (V(x0 + wide - th, low, p.z), V(x0 + wide, top + 0.85f, q.z)),
                };
                r.Box(Pillar, u, v);
            }
            y += rise;
            var corner = (flight % 4) switch { 0 => V(x0 + size - wide, 0f, z0), 1 => V(x0 + size - wide, 0f, z0 + size - wide), 2 => V(x0, 0f, z0 + size - wide), _ => V(x0, 0f, z0) };
            r.Box(Old, corner + Vector3.up * (y - 0.3f), corner + V(wide, y, wide));
            flight++;
        }
        if (core) r.Box(Block, V(x0 + wide, y0, z0 + wide), V(x0 + size - wide, y1 + 0.9f, z0 + size - wide));
    }

    static void SeaGateOf(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, tower = 5f, low = -Under, room = GateRoom, top = 10.6f, t = 0.55f, mid = w * 0.5f, half = mid - tower;
        foreach (int side in new[] { 0, 1 })
        {
            float x0 = side == 0 ? 0f : w - tower, x1 = x0 + tower, inward = side == 0 ? x1 : x0;
            bool stair = side == 1;
            var front = Form(seed + side, t).With(new Hole(tower * 0.5f, 3.2f, 0.5f, 1.4f, 0.8f, HoleKind.Pane), new Hole(tower * 0.5f, room + 1f, 0.6f, 1.5f, 0.9f));
            front.batter = 0.04f;
            SaltParts.Wall(r, V(x0, 0f, 0f), V(x1, 0f, 0f), low, top, Vector3.back, front);
            var back = Form(seed + 2 + side, t).With(new Hole(side == 0 ? tower * 0.5f : 1.1f, 0f, 1f, 2.3f, 1.5f), new Hole(tower * 0.5f, room + 1f, 0.6f, 1.5f, 0.9f));
            back.batter = 0.04f;
            SaltParts.Wall(r, V(x0, 0f, d), V(x1, 0f, d), low, top, Vector3.forward, back);
            var outer = Form(seed + 4 + side, t).With(new Hole(d * 0.5f, room + 1f, 0.6f, 1.5f, 0.9f));
            outer.batter = 0.04f;
            SaltParts.Wall(r, V(side == 0 ? x0 : x1, 0f, 0f), V(side == 0 ? x0 : x1, 0f, d), low, top, side == 0 ? Vector3.left : Vector3.right, outer);
            var inner = Form(seed + 6 + side, t).With(new Hole(d * 0.5f, room, 1f, 2.2f, 1.4f));
            inner.batter = 0f;
            SaltParts.Wall(r, V(inward, 0f, 0f), V(inward, 0f, d), low, top, side == 0 ? Vector3.right : Vector3.left, inner);
            SaltParts.WindTower(r, (x0 + x1) * 0.5f, d * 0.5f, tower - 1.1f, top - 0.35f, h.rise + (side == 0 ? 0f : -1.3f), seed + side, false);
            Slab(r, x0 + t - 0.02f, t - 0.02f, x1 - t + 0.02f, d - t + 0.02f, top - 0.6f, top - 0.3f, Sand);
            if (!stair)
            {
                Slab(r, x0 + t - 0.02f, t - 0.02f, x1 - t + 0.02f, d - t + 0.02f, room - 0.25f, room, Sand);
                Slab(r, x0 + t - 0.02f, t - 0.02f, x1 - t + 0.02f, d - t + 0.02f, 3f, 3.2f, Sand);
            }
            else
            {
                float size = tower - 2f * t, sx = x0 + t, sz = d * 0.5f - size * 0.5f;
                Wound(r, sx, sz, size, 1.05f, 0f, room, Block, false);
                Slab(r, sx - 0.02f, t - 0.02f, x1 - t + 0.02f, d - t + 0.02f, room - 0.25f, room, Sand, (sx, sz, sx + size, sz + size));
                r.Box(Sand, V(sx, room - 0.25f, sz + size - 1.05f), V(sx + size - 1.05f, room, sz + size));
                r.Box(Sand, V(sx, room - 0.25f, sz + 1.05f), V(sx + 1.05f, room, sz + size - 1.05f));
                r.Box(Pillar, V(sx + 1.05f, room - 0.25f, sz + size - 1.14f), V(sx + size - 1.05f, room + 0.9f, sz + size - 1.05f));
                r.Box(Pillar, V(sx + 0.96f, room - 0.25f, sz + 1.05f), V(sx + 1.05f, room + 0.9f, sz + size - 1.05f));
                r.Box(Pillar, V(sx, room - 0.25f, sz + 0.96f), V(sx + 1.05f, room + 0.9f, sz + 1.05f));
            }
        }
        var arch = Form(seed + 8, 1.3f).With(new Hole(half, low, 2f * half - 0.5f, 6.3f, 2.2f), new Hole(half - 1.2f, room + 0.8f, 0.7f, 1.5f, 0.9f), new Hole(half + 1.2f, room + 0.8f, 0.7f, 1.5f, 0.9f));
        arch.batter = 0f;
        arch.crust = 0f;
        SaltParts.Wall(r, V(tower, 0f, 0.35f), V(w - tower, 0f, 0.35f), low, top - 0.5f, Vector3.back, arch);
        var rear = Form(seed + 9, 1.3f).With(new Hole(half, low, 2f * half - 0.5f, 6.3f, 2.2f), new Hole(half - 1.2f, room + 0.8f, 0.7f, 1.5f, 0.9f), new Hole(half + 1.2f, room + 0.8f, 0.7f, 1.5f, 0.9f));
        rear.batter = 0f;
        rear.crust = 0f;
        SaltParts.Wall(r, V(tower, 0f, d - 0.35f), V(w - tower, 0f, d - 0.35f), low, top - 0.5f, Vector3.forward, rear);
        Slab(r, tower - t, 0.4f, w - tower + t, d - 0.4f, room - 0.35f, room, Sand);
        Slab(r, tower - 0.05f, 0.4f, w - tower + 0.05f, d - 0.4f, top - 1f, top - 0.7f, Sand);
        Slab(r, 0.1f, 0.1f, tower - 0.1f, d - 0.1f, low, 0f, Sand);
        Slab(r, w - tower + 0.1f, 0.1f, w - 0.1f, d - 0.1f, low, 0f, Sand);
        r.Begin(KitPart.Beam, Palm);
        SaltParts.Bar(r, Palm, V(mid - 1.4f, top - 1.35f, d * 0.5f), V(mid + 1.4f, top - 1.35f, d * 0.5f), 0.16f);
        r.Add(SolidShape.Smooth, CityLooks.OchreBoard, V(mid, top - 1.9f, d * 0.5f), new Vector3(0.7f, 0.7f, 0.7f), Quaternion.identity);
        r.Add(SolidShape.Cone, CityLooks.OchreBoard, V(mid, top - 1.45f, d * 0.5f), new Vector3(0.7f, 0.3f, 0.7f), Quaternion.identity);
        SaltThings.Put(r, "watcher's bench", mid - 1.6f, room, d - 1.7f, 180f, SaltThings.Cushions(Pink, Deep));
        SaltThings.Put(r, "water jar", mid + 1.8f, room, d - 1.66f, 180f, SaltThings.WaterJar(seed));
        SaltThings.Put(r, "gatekeeper's bed", 2.5f, 0f, t + 0.02f, 0f, SaltThings.StringBed(Pink));
        SaltThings.Put(r, "keys and ropes", 3.4f, 0f, d - t - 0.02f, 180f, SaltThings.Clothes(seed, Grey, Pink));
        foreach (float x in new[] { tower + 0.62f, w - tower - 0.62f }) SaltParts.Lantern(r, V(x, 3.3f, -0.12f), 0.5f, true);
        r.Glow(SolidShape.Round, CityLooks.Glow, V(mid, room + 2f, d * 0.5f), Vector3.one * 0.5f, Quaternion.identity);
        var s = new SaltParts.Shape(r);
        for (int k = -3; k <= 3; k++) s.Brick(Deep, V(mid + k * 0.46f, room - 0.14f, 0.3f), Vector3.right, Vector3.up, Vector3.back, k % 2 == 0 ? 0.3f : 0.12f, k % 2 == 0 ? 0.34f : 0.5f, 0.04f);
        r.Door(w - tower + 1.1f, 1f, 2.2f, d, 0f);
        r.Threshold(V(mid - 0.6f, 0f, 0f), V(mid + 0.6f, 2.2f, d), 0f);
        r.Room(V(mid - 0.6f, 0f, 0.3f), V(mid + 0.6f, 2f, d - 0.3f), false);
        r.Block(SolidShape.Box, Block, V(0f, 0f, 0f), V(tower, h.rise, d));
        r.Block(SolidShape.Box, Block, V(w - tower, 0f, 0f), V(w, h.rise - 1f, d));
        r.Block(SolidShape.Box, Block, V(tower, 6.5f, 0f), V(w - tower, top, d));
    }

    static void LandGateOf(KitRecipe r, SettlementBuilding h)
    {
        float w = h.wide, d = h.deep, low = -Under, mid = w * 0.5f;
        var front = Form(h.seed, 0.7f).With(new Hole(mid, low, 3.4f, 4.6f, 2f));
        front.batter = 0.05f;
        SaltParts.Wall(r, V(0f, 0f, 0f), V(w, 0f, 0f), low, 6.2f, Vector3.back, front);
        var back = Form(h.seed + 1, 0.7f).With(new Hole(mid, low, 3.4f, 4.6f, 2f));
        back.batter = 0.05f;
        SaltParts.Wall(r, V(0f, 0f, d), V(w, 0f, d), low, 6.2f, Vector3.forward, back);
        foreach (int side in new[] { 0, 1 })
        {
            var f = Form(h.seed + 2 + side, 0.7f);
            f.batter = 0.05f;
            SaltParts.Wall(r, V(side == 0 ? 0f : w, 0f, 0f), V(side == 0 ? 0f : w, 0f, d), low, 6.2f, side == 0 ? Vector3.left : Vector3.right, f);
            var g = new SaltWalling { seed = h.seed + 5, thick = 0.2f, batter = 0f, crust = 0f, capped = false };
            float x = mid + (side == 0 ? -1.7f : 1.7f);
            SaltParts.Wall(r, V(x, 0f, 0.7f), V(x, 0f, d - 0.7f), low, 5f, side == 0 ? Vector3.right : Vector3.left, g);
        }
        Slab(r, 0.3f, 0.3f, w - 0.3f, d - 0.3f, 5f, 5.4f, Sand);
        SaltParts.WindTower(r, 1.7f, d * 0.5f, 2.3f, 5.4f, h.rise, h.seed, false);
        foreach (float x in new[] { mid - 2.1f, mid + 2.1f }) SaltParts.Lantern(r, V(x, 2.9f, -0.3f), 0.4f, true);
        Slab(r, mid - 1.6f, 0f, mid + 1.6f, d, low, 0f, Sand);
        r.Door(mid, 3.4f, 4f, 0f, 0f);
        r.Threshold(V(mid - 0.6f, 0f, 0f), V(mid + 0.6f, 2.2f, d), 0f);
        r.Room(V(mid - 0.6f, 0f, 0.3f), V(mid + 0.6f, 2f, d - 0.3f), false);
        r.Block(SolidShape.Box, Block, V(0f, 0f, 0f), V(mid - 1.7f, 6.2f, d));
        r.Block(SolidShape.Box, Block, V(mid + 1.7f, 0f, 0f), V(w, 6.2f, d));
    }

    public const float CisternDeep = 0.8f, CisternPool = 2.5f;

    static void CisternOf(KitRecipe r, SettlementBuilding h)
    {
        float w = h.wide, reach = w * 0.5f, t = 0.6f;
        var c = V(reach, 0f, reach);
        SaltParts.Drum(r, c, reach, -Under, 3.1f, t, Block, Pillar, 16, (0f, 2f, 2.65f, 1.4f, Under), (90f, 2f, 2.65f, 1.4f, Under), (180f, 2f, 2.65f, 1.4f, Under), (270f, 2f, 2.65f, 1.4f, Under));
        r.Begin(KitPart.Wall, Pillar);
        for (int k = 0; k < 24; k++)
        {
            float a = k * 15f;
            r.Add(SolidShape.Box, k % 2 == 0 ? Pillar : Blue, c + Quaternion.Euler(0f, a, 0f) * V(0f, 3.12f, -reach + 0.06f), new Vector3(0.62f, 0.34f, 0.2f), Quaternion.Euler(0f, a, 0f));
        }
        SaltParts.Domed(r, c + Vector3.up * 3.2f, reach - 0.1f, 5.1f, Blue, Pillar, 32, 0.13f, 0.35f, (i, j) => j == 0 ? Pillar : i % 8 == 0 ? Pillar : (i + j) % 9 == 4 ? SaltParts.Gypsum : Blue);
        r.Begin(KitPart.Tower, Pillar);
        for (int k = 0; k < 8; k++) SaltParts.Bar(r, Pillar, c + Quaternion.Euler(0f, 45f * k, 0f) * V(0f, 7.55f, 1.35f), c + Quaternion.Euler(0f, 45f * k, 0f) * V(0f, 8.7f, 1.2f), 0.16f);
        for (int k = 0; k < 32; k++)
        {
            var o = Quaternion.Euler(0f, 11.25f * k, 0f) * V(0f, 0f, reach - t - 0.015f);
            r.Add(SolidShape.Box, k % 2 == 0 ? Blue : Pillar, c + o + Vector3.up * 2.88f, new Vector3(0.7f, 0.3f, 0.04f), Quaternion.Euler(0f, 11.25f * k, 0f));
        }
        r.Add(SolidShape.Cone, Pillar, c + Vector3.up * 9.1f, new Vector3(3.1f, 0.9f, 3.1f), Quaternion.identity);
        r.Add(SolidShape.Round, Blue, c + Vector3.up * 9.75f, new Vector3(0.24f, 0.5f, 0.24f), Quaternion.identity);
        var s = new SaltParts.Shape(r);
        const int n = 32;
        void Ring(float a, float b, float y, string look, float drop, string riser)
        {
            for (int i = 0; i < n; i++)
            {
                Vector3 W(float at) => V(Mathf.Sin(at), 0f, Mathf.Cos(at));
                Vector3 p = W(2f * Mathf.PI * i / n), q = W(2f * Mathf.PI * (i + 1f) / n);
                s.Quad((i % 4) == 0 && look == Pillar ? Old : look, c + p * a + Vector3.up * y, c + q * a + Vector3.up * y, c + q * b + Vector3.up * y, c + p * b + Vector3.up * y, Vector3.up);
                if (drop > 0f) s.Quad(riser, c + p * a + Vector3.up * y, c + q * a + Vector3.up * y, c + q * a + Vector3.up * (y - drop), c + p * a + Vector3.up * (y - drop), -(p + q));
            }
        }
        Ring(CisternPool + 1.2f, reach + 0.1f, 0f, Pillar, 0.2f, Blue);
        Ring(CisternPool + 0.8f, CisternPool + 1.2f, -0.2f, Pillar, 0.2f, Blue);
        Ring(CisternPool + 0.4f, CisternPool + 0.8f, -0.4f, Pillar, 0.2f, Blue);
        Ring(CisternPool, CisternPool + 0.4f, -0.6f, Blue, 0.3f, Blue);
        for (int i = 0; i < n; i++)
        {
            float a = 2f * Mathf.PI * i / n, b = 2f * Mathf.PI * (i + 1f) / n;
            s.Face(SaltParts.Sweet, Vector3.up, c + Vector3.up * -0.7f, c + V(Mathf.Sin(a) * CisternPool, -0.7f, Mathf.Cos(a) * CisternPool), c + V(Mathf.Sin(b) * CisternPool, -0.7f, Mathf.Cos(b) * CisternPool));
        }
        for (int k = 0; k < 4; k++)
        {
            float a = 45f + 90f * k;
            var at = c + Quaternion.Euler(0f, a, 0f) * V(0f, 0f, reach - t - 0.42f);
            SaltParts.Jar(r, at, 0.62f, 0.85f, k % 2 == 0 ? Rose : Old, 12, Blue);
            SaltParts.Jar(r, at + Quaternion.Euler(0f, a, 0f) * V(0.62f, 0f, 0.02f), 0.42f, 0.55f, Rose, 10, Blue);
            SaltParts.Lantern(r, c + Quaternion.Euler(0f, a, 0f) * V(0f, 2.45f, reach - t - 0.25f), 0.34f, true);
        }
        r.Door(reach, 2f, 2.4f, 0.05f, 0f);
        r.Threshold(V(reach - 0.5f, 0f, 0f), V(reach + 0.5f, 2.2f, 1.3f), 0.05f);
        r.Room(V(reach - 0.6f, 0f, 0.95f), V(reach + 0.6f, 2f, 1.4f), false);
        r.Block(SolidShape.Round, Block, V(0f, 0f, 0f), V(w, 3.2f, w));
        r.Block(SolidShape.Dome, Blue, V(0f, 3.2f, 0f), V(w, 8.2f, w));
    }
}
