using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The fjord town's own kinds of building (#1028; its design guide docs/design/studies/city-from-ground/towns/fjord/guide.md), each a building kit recipe made from the settlement plan's building (its plot's width and depth, its eaves and roof's rise, its boards' paint and roof, its use and seed) and the ground under it: the wharf store (its long side with the gallery on the passage, its gable with the loading doors and the hoist on the quay, at the plot's right end), the town house (long or gable to the street, one storey or two, the poor's low and turfed, the rich one's white with a gabled dormer), the church (nave, chancel and a west tower with its bells and a tall spire, the town's one vertical and a sailor's mark), the loft on posts (a log store under a jettied one) and the boathouse (dry-stone sides, its gable's double door to the water); the homes and working buildings of bare wood and stone are in FjordTownSteads. The front, z = 0, is the side the plan's door stands in the middle of; y = 0 is the plan's floor.
public static class FjordTownKit
{
    public const string Id = "fjord-town", WharfStore = "wharf store", TownHouse = "town house", Church = "church", Loft = "loft on posts", Boathouse = "boathouse";
    public const string Cottage = "cottage", Barn = "barn", Byre = "byre", HearthHouse = "stone hearth house", Mill = "mill", Shed = "shed";
    public static readonly string[] Kinds = { WharfStore, TownHouse, Church, Loft, Boathouse, Cottage, Barn, Byre, HearthHouse, Mill, Shed };
    public const float FloorTop = 0.02f, DoorHigh = 2.05f, Storey = 2.6f, GalleryDeep = 1.05f, InFromWall = 0.05f;

    static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { Church => BuildingRole.Great, TownHouse or Cottage => BuildingRole.House, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, false, h.wide, h.deep, h.seed) { floor = FloorTop };
        float down = 0f;
        if (below != null)
            for (int i = 0; i <= 4; i++)
                for (int j = 0; j <= 4; j++) down = Mathf.Max(down, -below(new Vector2(h.wide * i / 4f, h.deep * j / 4f)));
        down = down + 0.2f;
        switch (h.kit)
        {
            case WharfStore: Store(r, h, down, GroundOf(below)); break;
            case TownHouse: House(r, h, down, GroundOf(below), below == null ? 0.2f : Mathf.Max(0.05f, 0.2f - below(new Vector2(h.wide * 0.5f, -1f)))); break;
            case Church: ChurchOf(r, h, down, GroundOf(below)); break;
            case Loft: LoftOf(r, h, down, GroundOf(below)); break;
            case Boathouse: BoathouseOf(r, h, down); break;
            case Cottage: FjordTownSteads.CottageOf(r, h, down, GroundOf(below)); break;
            case Barn: FjordTownSteads.BarnOf(r, h, down, GroundOf(below)); break;
            case Byre: FjordTownSteads.ByreOf(r, h, down); break;
            case HearthHouse: FjordTownSteads.HearthHouseOf(r, h, down); break;
            case Mill: FjordTownSteads.MillOf(r, h, down, GroundOf(below)); break;
            case Shed: FjordTownSteads.ShedOf(r, h, down, GroundOf(below)); break;
            default: throw new ArgumentException($"the fjord town has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        return r;
    }

    public static void FarRoof(KitRecipe r, string roof, Vector3 lo, Vector3 hi, float turnY = 0f)
    {
        const float over = 0.3f, thick = 0.16f;
        string wall = r.block[r.block.Count - 1].look;
        r.Block(SolidShape.Prism, wall, lo + new Vector3(over, 0f, over), hi - new Vector3(over, over * 0.5f, over), turnY);
        bool alongX = Mathf.Abs(turnY) > 45f;
        float half = (alongX ? hi.z - lo.z : hi.x - lo.x) * 0.5f, run = alongX ? hi.x - lo.x : hi.z - lo.z, rise = hi.y - lo.y, a = Mathf.Atan2(rise, half), slope = Mathf.Sqrt(half * half + rise * rise);
        for (int s = -1; s <= 1; s += 2)
        {
            var outward = alongX ? new Vector3(0f, 0f, s) : new Vector3(s, 0f, 0f);
            var down = outward * Mathf.Cos(a) - Vector3.up * Mathf.Sin(a);
            var up = outward * Mathf.Sin(a) + Vector3.up * Mathf.Cos(a);
            r.block.Add(new KitSolid(SolidShape.Box, TimberParts.FarLook(roof), -1, new Vector3((lo.x + hi.x) * 0.5f, hi.y, (lo.z + hi.z) * 0.5f) + down * (slope * 0.5f), new Vector3(run, thick, slope + 0.05f), Quaternion.LookRotation(down, up), KitCost.Of(SolidShape.Box)));
        }
    }

    public static List<int> Shown(SettlementPlan plan, string kind, int count)
    {
        var all = Enumerable.Range(0, plan.buildings.Count).Where(i => plan.buildings[i].kit == kind).ToList();
        var said = all.ToDictionary(i => i, i => Features(plan.buildings[i]));
        var shown = new List<int>();
        int Apart(int i, int o) => said[i].Where((f, k) => f != said[o][k]).Count();
        while (shown.Count < count && shown.Count < all.Count)
            shown.Add(all.Where(i => !shown.Contains(i)).OrderByDescending(i => shown.Count == 0 ? said[i].Count(f => f.StartsWith("+")) + (plan.buildings[i].mirrored ? 9 : 0) : shown.Min(o => Apart(i, o)) * 10 + shown.Sum(o => Apart(i, o))).First());
        return shown;
    }

    public static string[] Features(SettlementBuilding h)
    {
        string With(bool has, string what) => (has ? "+" : "-") + what;
        return new[]
        {
            With(h.eaves > (h.kit == Loft ? 5f : 4f), "tall"), With(h.eaves > 7f, "three floors"), With(h.deep > h.wide, "gable to the street"), h.wall, h.roof, With(Ark(h), "ark"), With(LogLoft(h), "logs above"), With(Galleried(h), "gallery"), With(h.porch > 0f, "porch"), With(Mathf.Abs(h.doorOff) > 0.1f, "door aside"),
            With(h.kit == Boathouse && U(h.seed, 1, 3241) < 0.5f, "tarred"), With(h.household.standing == Standing.High, "rich"), With(h.household.standing == Standing.Low, "poor"),
            With(FjordTownSteads.Logged(h), "logs"), With(h.kit == Cottage, FjordTownSteads.FormOf(h).ToString()), With(FjordTownSteads.Ramped(h), "ramp to the loft"), With(h.kit == Shed, FjordTownSteads.ShedOf(h).ToString()), With(FjordTownSteads.Smithy(h), "forge"),
            With(h.kit is Barn or Byre or HearthHouse or Shed or Cottage && FjordTownSteads.AtTheLeft(h), "left-handed"), h.kit is Barn or Shed or HearthHouse ? FjordTownSteads.BoardsOf(h) : "",
        };
    }

    public static string Said(SettlementBuilding h)
    {
        string Of(string look) => look switch
        {
            CityLooks.WhiteBoard => "white",
            CityLooks.RedBoard => "red",
            CityLooks.OchreBoard => "ochre",
            CityLooks.Tarred => "tarred",
            CityLooks.WornPlank => "bare boards",
            CityLooks.Rubble => "dry stone",
            CityLooks.Turf => "turf roof",
            CityLooks.Slate => "slate roof",
            _ => "board roof",
        };
        string more = h.kit == Loft ? LogLoft(h) ? "logs above, " : Galleried(h) ? "a gallery above, " : "boarded above, " : "";
        if (Kinds.Skip(5).Contains(h.kit))
        {
            string made = h.kit switch
            {
                Cottage => (FjordTownSteads.Logged(h) ? "logs" : Of(h.wall)) + FjordTownSteads.FormOf(h) switch { FjordTownSteads.CottageForm.Porch => ", a porch", FjordTownSteads.CottageForm.Outshot => ", a lean-to", _ => "" },
                Barn => Of(FjordTownSteads.BoardsOf(h)) + (FjordTownSteads.Ramped(h) ? " on a stone byre, a ramp to the loft" : ", a ramp to its doors"),
                Byre => FjordTownSteads.Logged(h) ? "logs" : "bare boards",
                HearthHouse => "stone, " + (FjordTownSteads.Smithy(h) ? "a forge" : "the row's hearth"),
                Mill => h.wide > 9f ? "bare boards, an open saw bay" : "logs on stone",
                _ => FjordTownSteads.ShedOf(h) switch { FjordTownSteads.ShedForm.Slatted => "slats", FjordTownSteads.ShedForm.OpenBay => Of(FjordTownSteads.BoardsOf(h)) + ", an open wood bay", FjordTownSteads.ShedForm.Smoke => "logs, a smoke vent", _ => "tarred" },
            };
            return $"{h.household.name}: {made}, {Of(h.roof)}";
        }
        string plan = (h.porch > 0f ? "a porch, " : "") + (Mathf.Abs(h.doorOff) > 0.1f ? "the door aside, " : "");
        return $"{h.household.name}: {(more == "logs above, " ? "" : Of(h.wall) + ", ")}{more}{plan}{Of(h.roof)}";
    }

    static string TrimOf(string wall) => wall is CityLooks.WornPlank or CityLooks.Tarred ? CityLooks.OldPlank : CityLooks.WhiteBoard;

    static string FrameOf(string wall) => wall == CityLooks.WornPlank ? CityLooks.OldLimewash : CityLooks.WhiteBoard;

    public static void Floored(KitRecipe r, float x0, float z0, float x1, float z1, float top, string look = CityLooks.OldPlank)
    {
        r.Within = true;
        r.Begin(KitPart.Floor, look);
        r.Box(look, new Vector3(x0, top - 0.02f, z0), new Vector3(x1, top, z1));
        r.Within = false;
    }

    public static void Ceiled(KitRecipe r, float x0, float z0, float x1, float z1, float y, bool beams = true)
    {
        r.Within = true;
        r.Begin(KitPart.Decking, CityLooks.OldPlank);
        r.Box(CityLooks.OldPlank, new Vector3(x0, y, z0), new Vector3(x1, y + 0.05f, z1));
        for (float x = x0 + 0.8f; beams && x < x1 - 0.3f; x += 1.5f) r.Box(CityLooks.OldPlank, new Vector3(x - 0.08f, y - 0.18f, z0), new Vector3(x + 0.08f, y, z1));
        r.Within = false;
    }

    public static void Entered(KitRecipe r, float x0, float z0, float x1, float z1, float door, float wide, float high, float face, float top, float into = 0f, bool room = true)
    {
        float t = TimberParts.Thick + into, b = KitRecipe.Body + InFromWall, leaf = TimberParts.LeafThick + 0.05f;
        r.Door(door, wide, high, face, top);
        float jamb = room ? 0.06f : 0.1f;
        r.Threshold(new Vector3(door - wide * 0.5f + jamb, top, face), new Vector3(door + wide * 0.5f - jamb, top + high - 0.08f, room ? z0 + t + leaf + b : z0 + TimberParts.Thick + 0.1f + FjordHomes.EntryIn), face);
        if (room) r.Room(new Vector3(x0 + t + b, top, z0 + t + leaf + b), new Vector3(x1 - t - b, top + high, z1 - t - b));
    }

    static void Footing(KitRecipe r, TimberFace[] faces, float down, float top, float inset = 0.02f)
    {
        for (int i = 0; i < 4; i++) TimberParts.Stone(r, faces[i], inset, faces[i].length - inset, -down, top, TimberParts.Thick, r.seed * 5 + i, 0.2f, 0.05f);
    }

    public static Func<Vector2, float> GroundOf(Func<Vector2, float> below) => below ?? (_ => 0f);

    public static void Steps(KitRecipe r, float door, float wide, float face, float top, float down, Func<Vector2, float> ground = null)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt((top + down - 0.2f) / 0.19f));
        ground ??= _ => 0f;
        float Foot(int steps) => ground(new Vector2(door, face - 0.35f - steps * 0.31f));
        while (n < 16 && top - 0.04f - (n - 1) * 0.18f - Foot(n) > 0.22f) n++;
        down = Mathf.Max(down, 0.3f - Foot(n));
        r.Begin(KitPart.Stair, CityLooks.Dulled);
        for (int k = 0; k < n; k++)
        {
            float y = top - 0.04f - k * 0.18f, past = wide * 0.5f + 0.22f + 0.04f * U(r.seed, k, 3201);
            if (y < 0.02f && y > -0.15f) y = 0.02f;
            r.Box(k % 2 == 0 ? CityLooks.Dulled : CityLooks.Rubble, new Vector3(door - past, -down, face - 0.1f - (k + 1) * 0.31f), new Vector3(door + past, y, face + 0.02f - k * 0.31f));
        }
    }

    const float StairFoot = 0.85f, StairRun = 2.5f, StairBack = 0.94f, HeadOver = 2f;

    static void Store(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> below)
    {
        float wide = h.wide, deep = h.deep, eaves = h.eaves, g = GalleryDeep, t = TimberParts.Thick, door = wide * 0.5f, over = 1.5f;
        string wall = h.wall, trim = TrimOf(wall), frame = FrameOf(wall), post = CityLooks.OldLog;
        int floors = Mathf.Max(2, Mathf.RoundToInt((eaves - 0.4f) / Storey)), seed = h.seed;
        float Level(int k) => k * Storey + 0.1f;
        var body = TimberFace.Round(0f, g, wide, deep);
        var whole = TimberFace.Round(0f, 0f, wide, deep);
        Footing(r, body, down, 0f);

        float mid = deep * 0.5f - g;
        var quay = new List<TimberHole> { new(mid + 0.1f, 0.1f, 1.9f, 2.15f) };
        for (int k = 1; k < floors; k++) quay.Add(new TimberHole(deep * 0.5f, Level(k) + 0.12f, 1.5f, 1.95f));
        quay.Add(new TimberHole(deep * 0.5f, eaves + 0.55f, 1.05f, 1.35f));
        var panes = new List<TimberHole>();
        for (int k = 1; k < floors; k++)
            foreach (float x in new[] { 0.58f, deep - 0.58f }) panes.Add(new TimberHole(x, Level(k) + 0.95f, 0.5f, 0.9f));
        var ground = body[1];
        TimberParts.Clad(r, ground, wall, TimberCladding.Standing, 0f, Storey, 0f, new[] { quay[0] }, seed + 1);
        TimberParts.Hatch(r, ground, quay[0], CityLooks.WornPlank, trim);
        var upper = whole[1];
        var cut = quay.Skip(1).Concat(panes).ToList();
        TimberParts.Clad(r, upper, wall, TimberCladding.Standing, Storey, eaves, h.rise, cut, seed + 2);
        foreach (var q in quay.Skip(1)) TimberParts.Hatch(r, upper, q, q.y > eaves ? CityLooks.OldPlank : CityLooks.WornPlank, trim);
        foreach (var p in panes) TimberParts.Window(r, upper, p, frame, 2, 2);
        for (int k = 1; k < floors; k++) TimberParts.Band(r, upper, trim, k * Storey - 0.08f, 0.17f);
        TimberParts.Band(r, upper, trim, eaves - 0.06f, 0.17f);

        var inland = whole[3];
        var rear = new List<TimberHole>();
        for (int k = 1; k < floors; k++) rear.Add(new TimberHole(deep * 0.42f, Level(k) + 0.85f, 0.7f, 0.95f));
        TimberParts.Clad(r, body[3], wall, TimberCladding.Standing, 0f, Storey, 0f, Array.Empty<TimberHole>(), seed + 3);
        TimberParts.Clad(r, inland, wall, TimberCladding.Standing, Storey, eaves, h.rise, rear, seed + 4);
        foreach (var p in rear) TimberParts.Window(r, inland, p, frame, 2, 2);
        TimberParts.Band(r, inland, trim, eaves - 0.06f, 0.17f);

        var back = body[2];
        var side = new List<TimberHole>();
        for (int k = 1; k < floors; k++)
            for (int i = 0; i < 3; i++) side.Add(new TimberHole(wide * (i + 0.5f) / 3f, Level(k) + 0.95f, 0.55f, 0.7f));
        TimberParts.Clad(r, back, wall, TimberCladding.Standing, 0f, eaves, 0f, side, seed + 5);
        foreach (var p in side) TimberParts.Window(r, back, p, frame, 2, 1);

        var front = body[0];
        var entry = new TimberHole(door, FloorTop, 1.15f, DoorHigh);
        var low = new List<TimberHole> { entry, new(wide * 0.8f, 1f, 0.8f, 0.7f) };
        for (int k = 1; k < floors; k++)
            for (int i = 0; i < 3; i++) low.Add(new TimberHole(wide * (i + 0.6f) / 3.2f + 0.4f, Level(k) + 0.02f, 0.9f, 1.9f));
        TimberParts.Clad(r, front, wall, TimberCladding.Standing, 0f, eaves, 0f, low, seed + 6);
        r.Begin(KitPart.Panel, CityLooks.OldPlank);
        TimberParts.Cased(r, front, entry, trim, false);
        TimberParts.Window(r, front, low[1], frame, 2, 1);
        foreach (var d in low.Skip(2)) TimberParts.Hatch(r, front, d, CityLooks.WornPlank, trim, 1);

        int bays = Mathf.Max(3, Mathf.RoundToInt(wide / 2.6f));
        for (int i = 0; i <= bays; i++)
        {
            float x = Mathf.Clamp(wide * i / bays, 0.1f, wide - 0.1f);
            if (Mathf.Abs(x - door) < 0.75f) continue;
            TimberParts.Stone(r, new TimberFace(new Vector3(x - 0.2f, 0f, 0.0f), 0f, 0.4f), 0f, 0.4f, -down, 0.1f, 0.36f, seed + 40 + i, 0.3f, 0.02f);
            r.Begin(KitPart.Post, post);
            r.Box(post, new Vector3(x - 0.09f, 0.1f, 0.06f), new Vector3(x + 0.09f, eaves - 0.12f, 0.24f));
            for (int k = 1; k <= floors; k++)
                foreach (float s in new[] { -1f, 1f })
                {
                    float y = k == floors ? eaves - 0.12f : k * Storey - 0.08f, at = x + s * 0.3f;
                    if (at < 0.05f || at > wide - 0.05f) continue;
                    r.Add(SolidShape.Box, post, new Vector3(at, y - 0.3f, 0.15f), new Vector3(0.1f, 0.78f, 0.09f), Quaternion.Euler(0f, 0f, -s * 45f));
                }
        }
        r.Begin(KitPart.Beam, post);
        r.Box(post, new Vector3(0f, eaves - 0.14f, 0.05f), new Vector3(wide, eaves + 0.06f, 0.25f));
        for (int k = 1; k < floors; k++)
        {
            float y = k * Storey;
            r.Begin(KitPart.Beam, post);
            r.Box(post, new Vector3(0f, y - 0.1f, 0.05f), new Vector3(wide, y + 0.08f, 0.25f));
            if (k > 1) KitParts.Decking(r, CityLooks.WornPlank, new Vector3(t, y + 0.04f, 0.1f), wide - 2f * t, g - 0.08f, 0.05f, 0.24f, false);
            else
            {
                float from = StairFoot + StairRun * (1f - HeadOver / Storey), to = StairFoot + StairRun + 0.02f, behind = StairBack + 0.06f;
                KitParts.Decking(r, CityLooks.WornPlank, new Vector3(t, y + 0.04f, 0.1f), from - t, g - 0.08f, 0.05f, 0.24f, false);
                KitParts.Decking(r, CityLooks.WornPlank, new Vector3(to, y + 0.04f, 0.1f), wide - t - to, g - 0.08f, 0.05f, 0.24f, false);
                if (g + 0.02f - behind > 0.1f) KitParts.Decking(r, CityLooks.WornPlank, new Vector3(from, y + 0.04f, behind), to - from, g + 0.02f - behind, 0.05f, 0.24f, false);
            }
            r.Begin(KitPart.Plank, wall);
            for (int j = 0; j < 5; j++) whole[0].Box(r, wall, t, wide - t, y + 0.1f + j * 0.19f, y + 0.1f + (j + 1) * 0.19f + 0.02f, 0.02f, 0.07f, TimberParts.Lean);
            whole[0].Box(r, trim, 0.02f, wide - 0.02f, y + 1.07f, y + 1.15f, -0.02f, 0.13f);
        }
        float climb = StairRun, foot = StairFoot;
        if (below(new Vector2(foot * 0.6f, -0.6f)) < -0.2f) Steps(r, foot * 0.6f, 0.5f, 0.1f, 0.05f, 0.1f, below);
        r.Begin(KitPart.Stair, CityLooks.WornPlank);
        int steps = 12;
        for (int k = 0; k < steps; k++)
        {
            float y = (k + 1) * Storey / (steps + 1), x = foot + climb * k / steps;
            r.Box(CityLooks.WornPlank, new Vector3(x, y - 0.045f, 0.34f), new Vector3(x + 0.24f, y, 0.94f));
        }
        foreach (float z in new[] { 0.31f, 0.94f })
            r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(foot + climb * 0.5f, Storey * 0.5f, z), new Vector3(Mathf.Sqrt(climb * climb + Storey * Storey) - 0.15f, 0.2f, 0.05f), Quaternion.Euler(0f, 0f, Mathf.Atan2(Storey, climb) * Mathf.Rad2Deg));

        TimberParts.Corners(r, new[] { upper, inland }, trim, Storey, eaves);
        TimberParts.Corners(r, new[] { ground, back, body[3] }, trim, 0f, Storey);
        TimberParts.Corners(r, new[] { back }, trim, Storey, eaves);
        TimberParts.Roof(r, h.roof, trim, 0f, 0f, wide, deep, eaves, h.rise, false, seed);

        float ridge = eaves + h.rise, hz = deep * 0.5f, hang = wide + over * 0.8f, beam = eaves + 2.35f;
        r.Begin(KitPart.Beam, post);
        r.Box(post, new Vector3(wide - 1f, beam - 0.12f, hz - 0.11f), new Vector3(wide + over, beam + 0.12f, hz + 0.11f));
        r.Begin(KitPart.ShingleRoof, h.roof);
        float hood = Mathf.Min(1.05f, ridge - beam - 0.3f), fall = hood * 0.95f;
        for (int s = -1; s <= 1; s += 2)
        {
            float a = Mathf.Atan2(fall, hood) * Mathf.Rad2Deg, len = Mathf.Sqrt(hood * hood + fall * fall) + 0.15f;
            for (int k = 0; k < 7; k++)
                r.Add(SolidShape.Box, h.roof, new Vector3(wide + (over + 0.25f) * (k + 0.5f) / 7f, beam + 0.2f + fall * 0.5f, hz + s * hood * 0.5f), new Vector3((over + 0.25f) / 7f - 0.01f, 0.05f + (k % 2) * 0.03f, len), Quaternion.Euler(s * a, 0f, 0f));
            r.Add(SolidShape.Box, trim, new Vector3(wide + over + 0.27f, beam + 0.2f + fall * 0.5f, hz + s * hood * 0.5f), new Vector3(0.04f, 0.2f, len), Quaternion.Euler(s * a, 0f, 0f));
            r.Add(SolidShape.Box, post, new Vector3(wide + 0.6f, beam - 0.42f, hz + s * 0.62f), new Vector3(0.11f, 1.55f, 0.11f), Quaternion.Euler(0f, 0f, -52f));
            r.Box(post, new Vector3(wide, beam + 0.08f, hz + s * 0.62f - 0.06f), new Vector3(wide + over + 0.1f, beam + 0.2f, hz + s * 0.62f + 0.06f));
        }
        KitParts.Beam(r, CityLooks.Tarred, new Vector3(hang, beam - 0.3f, hz - 0.07f), new Vector3(hang, beam - 0.3f, hz + 0.07f), 0.3f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(hang, beam - 0.1f, hz), new Vector3(hang, 2.4f, hz), 0.05f);
        KitParts.Beam(r, CityLooks.Tarred, new Vector3(hang, 2.42f, hz), new Vector3(hang, 2.16f, hz), 0.09f);

        Floored(r, t, g + t, wide - t, deep - t, FloorTop);
        Ceiled(r, t, g + t, wide - t, deep - t, Storey);
        Entered(r, 0f, g, wide, deep, door, entry.wide, DoorHigh, g, FloorTop);
        TimberParts.Hang(r, CityLooks.WornPlank, door, g + t + 0.01f + TimberParts.LeafThick, entry.wide, DoorHigh, FloorTop, g, 1, false);
        r.Block(SolidShape.Box, wall, Vector3.zero, new Vector3(wide, eaves, deep));
        FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), 90f);
    }

    static void House(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground, float ahead)
    {
        bool gable = h.deep > h.wide, two = h.eaves > 4f, rich = h.household.standing == Standing.High, poor = h.household.standing == Standing.Low, passage = h.household.use == "WharfHouse";
        int slots = Slots(h.wide, poor);
        int seed = h.seed;
        float wide = h.wide, deep = h.deep, t = TimberParts.Thick, door = wide * 0.5f + h.doorOff, lift = passage ? 0.12f : poor ? 0.16f : rich ? 0.52f : 0.36f, top = lift + FloorTop, eaves = h.eaves + lift - (poor && !two ? 0f : 0.1f);
        string wall = h.wall, trim = TrimOf(wall), frame = FrameOf(wall);
        string leaf = wall switch { CityLooks.WhiteBoard => CityLooks.Tarred, CityLooks.RedBoard => U(seed, 1, 3211) < 0.5f ? CityLooks.WhiteBoard : CityLooks.Tarred, CityLooks.OchreBoard => CityLooks.RedBoard, _ => CityLooks.WornPlank };
        r.floor = top;
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        Footing(r, faces, down, lift);
        float high = FjordHomes.DoorHigh(h, Mathf.Min(DoorHigh, eaves - top - 0.14f), h.rise), glassWide = rich ? 0.95f : poor ? 0.72f : 0.86f, glassHigh = rich ? 1.35f : poor ? 0.82f : 1.18f, sill = lift + (poor ? 0.95f : 0.8f);
        var cladding = poor && !two && wall != CityLooks.RedBoard ? TimberCladding.Standing : TimberCladding.Lapped;
        var entry = new TimberHole(door, top, rich ? 1.15f : 1.0f, high);
        bool home = FjordHomes.Furnishes(h);
        var holes = new List<TimberHole>[5];
        holes[4] = new List<TimberHole> { entry };
        float up = lift + Storey + 0.25f;
        for (int k = 0; k < 4; k++)
        {
            var f = faces[k];
            bool gabled = gable == (k % 2 == 0), dormer = k == 0 && Ark(h);
            var panes = new List<TimberHole>();
            int across = k == 0 ? slots : Mathf.Max(1, Mathf.FloorToInt((f.length - 0.9f) / (poor ? 2.5f : 1.95f)));
            if (k != 0 && passage) across = Mathf.Max(1, across - 1);
            for (int i = 0; i < across; i++)
            {
                float x = f.length * (i + 0.5f) / across;
                if (k == 0 && i == Mathf.Clamp(Mathf.FloorToInt(door / wide * across), 0, across - 1))
                {
                    if (two && !dormer) panes.Add(new TimberHole(slots > 3 ? x : door, up + 0.55f, glassWide, glassHigh));
                    continue;
                }
                if (k == 0 && Mathf.Abs(x - door) < 1.25f) x = door + Mathf.Sign(x - door) * 1.3f;
                if (x < 0.62f || x > f.length - 0.62f) continue;
                if (k != 2 || U(seed, i, 3213) < 0.75f) panes.Add(new TimberHole(x, sill, glassWide, Mathf.Min(glassHigh, eaves - sill - 0.25f)));
                if (two) panes.Add(new TimberHole(x, up + 0.55f, glassWide, glassHigh));
            }
            if (dormer && Mathf.Abs(h.doorOff) < 0.05f) panes.Add(new TimberHole(door, up + 0.55f, glassWide, glassHigh));
            if (gabled && h.rise > 2.3f) panes.Add(new TimberHole(f.length * 0.5f, eaves + 0.5f, poor ? 0.5f : 0.7f, poor ? 0.6f : 0.95f));
            TimberParts.Clad(r, f, wall, cladding, lift, eaves, gabled ? h.rise : 0f, k == 0 ? panes.Append(entry).ToList() : panes, seed + 11 + k);
            holes[k] = panes;
            foreach (var p in panes) TimberParts.Window(r, f, p, frame, 2, poor ? 2 : 3, home);
            TimberParts.Band(r, f, trim, lift - 0.04f, 0.18f, 0.085f, 0.06f, k == 0 ? entry : null);
            if (two) TimberParts.Band(r, f, trim, lift + Storey + 0.18f, 0.16f);
            if (gabled && !poor) TimberParts.Band(r, f, trim, eaves - 0.03f, 0.16f);
        }
        TimberParts.Corners(r, faces, trim, lift, eaves);
        TimberParts.Cased(r, faces[0], entry, frame, false);
        if (Ark(h)) ArkOf(r, h, eaves, trim, frame, wall);
        TimberParts.Roof(r, h.roof, trim, 0f, 0f, wide, deep, eaves, h.rise, gable, seed);
        if (h.porch > 0f) Porch(r, door, h.porch, top, ahead + 0.1f, trim, wall, seed);
        else if (rich && !passage) Hood(r, door, entry, trim, h.roof);
        else if (!poor && !passage && U(seed, 5, 3215) < 0.6f)
        {
            r.Begin(KitPart.Plank, trim);
            faces[0].Box(r, trim, entry.x - 0.35f, entry.Right + 0.35f, entry.Top + 0.3f, entry.Top + 0.35f, -0.62f, 0f, -16f);
            foreach (float x in new[] { entry.x - 0.22f, entry.Right + 0.22f }) r.Add(SolidShape.Box, trim, new Vector3(x, entry.Top + 0.02f, -0.24f), new Vector3(0.07f, 0.62f, 0.07f), Quaternion.Euler(-42f, 0f, 0f));
        }
        if (h.chimney)
        {
            float cap = eaves + h.rise + 0.75f, along = gable ? deep : wide;
            int stacks = along > 10f && two ? 2 : 1;
            for (int i = 0; i < stacks; i++)
            {
                float at = stacks == 2 ? along * (i == 0 ? 0.27f : 0.73f) : along * (U(seed, 3, 3217) < 0.5f ? 0.38f : 0.62f);
                TimberParts.Chimney(r, gable ? wide * 0.5f : at, gable ? at : deep * 0.5f, home ? eaves + h.rise - 0.36f : eaves + h.rise * 0.6f, cap, seed + i);
            }
        }
        if (!passage || ahead > 0.12f) Steps(r, door, h.porch > 0f ? 1.25f : entry.wide, -0.05f - h.porch, top, ahead, ground);
        if (!home)
        {
            Floored(r, t, t, wide - t, deep - t, top);
            Ceiled(r, t, t, wide - t, deep - t, two ? lift + Storey : eaves - 0.06f, two || !poor);
        }
        Entered(r, 0f, 0f, wide, deep, door, entry.wide, high, 0f, top, 0f, !home);
        if (home) FjordHomes.Lay(r, h, 0f, 0f, wide, deep, top, eaves, h.rise, gable, door, entry.wide, two, holes);
        TimberParts.Hang(r, leaf, door, t + 0.01f + TimberParts.LeafThick, entry.wide, high, top, 0f, 1, false);
        r.Block(SolidShape.Box, wall, Vector3.zero, new Vector3(wide, eaves, deep));
        FarRoof(r, h.roof, new Vector3(-0.3f, eaves, -0.3f), new Vector3(wide + 0.3f, eaves + h.rise, deep + 0.3f), gable ? 0f : 90f);
    }

    public static bool Ark(SettlementBuilding h) => h.kit == TownHouse && h.wide > h.deep && h.eaves > 4f && h.wide > 9.5f && h.household.standing != Standing.Low && (h.household.standing == Standing.High || U(h.seed, 7, 3219) < 0.4f);

    static void ArkOf(KitRecipe r, SettlementBuilding h, float eaves, string trim, string frame, string wall)
    {
        float half = 1.45f, door = h.wide * 0.5f, over = 1.05f, rise = 1.15f, slope = h.rise / (h.deep * 0.5f);
        var f = new TimberFace(new Vector3(door - half, 0f, -0.02f), 0f, half * 2f);
        var pane = new TimberHole(half, eaves + 0.22f, 0.85f, 1.0f);
        TimberParts.Clad(r, f, wall, TimberCladding.Lapped, eaves - 0.05f, eaves + over, rise, new[] { pane }, h.seed + 31);
        TimberParts.Window(r, f, pane, frame, 2, 3);
        float back = (over + rise) / slope + 0.1f;
        r.Begin(KitPart.Wall, wall);
        foreach (float x in new[] { door - half, door + half - 0.12f }) r.Box(wall, new Vector3(x, eaves - 0.05f, 0f), new Vector3(x + 0.12f, eaves + over, over / slope + 0.3f));
        TimberParts.Corners(r, new[] { f }, trim, eaves - 0.05f, eaves + over);
        TimberParts.Roof(r, h.roof == CityLooks.Turf ? CityLooks.OldPlank : h.roof, trim, door - half, 0f, door + half, back, eaves + over, rise, true, h.seed + 33, 0.3f, 0f, 0.28f);
    }

    public static int Slots(float wide, bool poor)
    {
        int across = Mathf.Max(2, Mathf.FloorToInt((wide - 0.9f) / (poor ? 2.5f : 1.95f)));
        return across % 2 == 0 ? across + 1 : across;
    }

    public static float DoorOff(float wide, float deep, FjordTownUse use, FjordTownPaint paint, int floors, int seed)
    {
        bool cottage = use == FjordTownUse.Cottage, bare = paint is FjordTownPaint.Tar or FjordTownPaint.Bare;
        if (!cottage && (use is not (FjordTownUse.TownHouse or FjordTownUse.Bakery or FjordTownUse.FarmHouse) || paint == FjordTownPaint.White && floors > 1) || wide < 5.4f || U(seed, 1, 3251) > 0.62f) return 0f;
        float hand = U(seed, 2, 3251) < 0.5f ? -1f : 1f;
        if (cottage && bare) return deep > 5.3f ? hand * wide * 0.13f : 0f;
        int slots = Slots(wide, cottage || bare);
        float each = wide / slots, off = hand * each * (slots > 4 ? (U(seed, 3, 3251) < 0.5f ? 2f : 1f) : 0.5f + 0.5f * U(seed, 4, 3251));
        return wide * 0.5f - Mathf.Abs(off) < 1.05f ? 0f : off;
    }

    static void Porch(KitRecipe r, float door, float deep, float top, float down, string trim, string wall, int seed)
    {
        float half = 0.98f, head = top + 2.08f, rise = 0.72f;
        bool boarded = U(seed, 8, 3253) < 0.5f;
        foreach (float s in new[] { -1f, 1f })
        {
            float x = door + s * (half - 0.07f);
            r.Begin(KitPart.Post, trim);
            r.Box(CityLooks.Dulled, new Vector3(x - 0.16f, -down, -deep - 0.02f), new Vector3(x + 0.16f, top - 0.1f, -deep + 0.3f));
            r.Box(trim, new Vector3(x - 0.065f, top - 0.1f, -deep), new Vector3(x + 0.065f, head, -deep + 0.13f));
            r.Box(trim, new Vector3(x - 0.08f, head, -deep - 0.08f), new Vector3(x + 0.08f, head + 0.13f, 0.02f));
            r.Add(SolidShape.Box, trim, new Vector3(x - s * 0.2f, head - 0.17f, -deep + 0.065f), new Vector3(0.07f, 0.5f, 0.07f), Quaternion.Euler(0f, 0f, -s * 45f));
            r.Box(trim, new Vector3(x - 0.05f, top + 0.84f, -deep + 0.1f), new Vector3(x + 0.05f, top + 0.92f, 0f));
            r.Begin(KitPart.Plank, boarded ? wall : trim);
            int n = Mathf.RoundToInt((deep - 0.13f) / (boarded ? 0.16f : 0.15f));
            for (int k = 0; k < n; k++)
            {
                float z = -deep + 0.13f + (deep - 0.13f) * (k + 0.5f) / n, w = boarded ? 0.075f : 0.025f;
                r.Box(boarded ? wall : trim, new Vector3(x - 0.02f, top, z - w), new Vector3(x + 0.02f, top + 0.85f, z + w));
            }
            r.Box(CityLooks.WornPlank, new Vector3(Mathf.Min(x - s * 0.04f, x - s * 0.3f), top + 0.4f, -deep + 0.16f), new Vector3(Mathf.Max(x - s * 0.04f, x - s * 0.3f), top + 0.45f, -0.12f));
        }
        r.Begin(KitPart.Decking, CityLooks.WornPlank);
        for (int k = 0; k < 6; k++) r.Box(CityLooks.WornPlank, new Vector3(door - half, top - 0.07f, -deep + deep * k / 6f), new Vector3(door + half, top - 0.015f, -deep + deep * (k + 1) / 6f - 0.01f));
        r.Box(CityLooks.Dulled, new Vector3(door - half + 0.05f, -down, -deep + 0.06f), new Vector3(door + half - 0.05f, top - 0.09f, -0.02f));
        r.Box(trim, new Vector3(door - half, head, -deep), new Vector3(door + half, head + 0.13f, -deep + 0.13f));
        TimberParts.Clad(r, new TimberFace(new Vector3(door - half, 0f, -deep + 0.01f), 0f, half * 2f), wall, TimberCladding.Standing, head + 0.1f, head + 0.12f, rise, Array.Empty<TimberHole>(), seed + 41);
        TimberParts.Roof(r, CityLooks.OldPlank, trim, door - half, -deep, door + half, 0f, head + 0.12f, rise, true, seed + 42, 0.2f, 0f, 0.2f);
    }

    static void Hood(KitRecipe r, float door, TimberHole entry, string trim, string roof)
    {
        float half = entry.wide * 0.5f + 0.42f, y = entry.Top + 0.32f, outBy = 0.95f, rise = 0.55f;
        r.Begin(KitPart.Beam, trim);
        foreach (float s in new[] { -1f, 1f })
        {
            r.Box(trim, new Vector3(door + s * (half - 0.08f) - 0.07f, y - 0.14f, -outBy), new Vector3(door + s * (half - 0.08f) + 0.07f, y, 0.02f));
            r.Add(SolidShape.Box, trim, new Vector3(door + s * (half - 0.08f), y - 0.42f, -0.36f), new Vector3(0.09f, 0.95f, 0.09f), Quaternion.Euler(-45f, 0f, 0f));
            float a = Mathf.Atan2(rise, half) * Mathf.Rad2Deg, len = Mathf.Sqrt(half * half + rise * rise) + 0.16f;
            r.Add(SolidShape.Box, roof == CityLooks.Turf ? CityLooks.OldPlank : roof, new Vector3(door + s * half * 0.5f, y + rise * 0.5f + 0.05f, -outBy * 0.5f - 0.03f), new Vector3(len, 0.07f, outBy + 0.12f), Quaternion.Euler(0f, 0f, -s * a));
            r.Add(SolidShape.Box, trim, new Vector3(door + s * half * 0.5f, y + rise * 0.5f + 0.03f, -outBy - 0.1f), new Vector3(len, 0.15f, 0.04f), Quaternion.Euler(0f, 0f, -s * a));
        }
        r.Add(SolidShape.Prism, trim, new Vector3(door, y + rise * 0.5f - 0.03f, -outBy + 0.03f), new Vector3(half * 2f - 0.1f, rise, 0.05f), Quaternion.identity);
    }

    public const float ChurchTowerWide = 4.7f, ChurchBelfryTop = 20.4f, ChurchSpire = 13.5f;

    static void ChurchOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        float wide = h.wide, deep = h.deep, t = TimberParts.Thick, door = wide * 0.5f, lift = 0.4f, top = lift + FloorTop, eaves = h.eaves, side = ChurchTowerWide, chancelDeep = deep * 0.23f, inset = 1.45f;
        string wall = h.wall, trim = CityLooks.WhiteBoard;
        int seed = h.seed;
        r.floor = top;
        float z0 = side - 0.1f, z1 = deep - chancelDeep;
        var nave = TimberFace.Round(0f, z0, wide, z1);
        var chancel = TimberFace.Round(inset, z1 - 0.1f, wide - inset, deep);
        Footing(r, nave, down, lift);
        Footing(r, chancel, down, lift);

        var way = new TimberHole(door, top, 1.5f, 2.35f);
        void Tall(TimberFace f, TimberHole p)
        {
            TimberParts.Window(r, f, p, trim, 2, 5);
            r.Add(SolidShape.Prism, trim, f.At(p.Middle, p.Top + 0.38f, -0.04f), new Vector3(p.wide + 0.46f, 0.5f, 0.09f), f.turn);
        }
        for (int k = 0; k < 4; k++)
        {
            var f = nave[k];
            var panes = new List<TimberHole>();
            if (k % 2 == 1) for (int i = 0; i < 3; i++) panes.Add(new TimberHole(f.length * (i + 0.5f) / 3f, lift + 1.35f, 1.15f, 2.75f));
            if (k == 0) foreach (float x in new[] { 1.7f, wide - 1.7f }) panes.Add(new TimberHole(x, lift + 1.6f, 0.85f, 1.9f));
            TimberParts.Clad(r, f, wall, TimberCladding.Lapped, lift, eaves, k % 2 == 0 ? h.rise : 0f, k == 0 ? panes.Append(way).ToList() : k == 2 ? new List<TimberHole> { new(door, top, 3.2f, 3.6f) } : panes, seed + 3 + k);
            foreach (var p in panes) Tall(f, p);
            if (k != 2) TimberParts.Band(r, f, trim, lift - 0.04f, 0.2f, 0.09f, 0.06f, k == 0 ? way : null);
            TimberParts.Band(r, f, trim, eaves - 0.12f, 0.2f);
        }
        TimberParts.Corners(r, nave, trim, lift, eaves);
        float low = eaves * 0.78f, lowRise = (wide - 2f * inset) * 0.5f * h.rise / (wide * 0.5f);
        for (int k = 1; k < 4; k++)
        {
            var f = chancel[k];
            var panes = new List<TimberHole> { new(f.length * 0.5f, lift + 1.35f, 1.05f, 2.2f) };
            TimberParts.Clad(r, f, wall, TimberCladding.Lapped, lift, low, k == 2 ? lowRise : 0f, panes, seed + 9 + k);
            foreach (var p in panes) Tall(f, p);
            TimberParts.Band(r, f, trim, lift - 0.04f, 0.2f, 0.09f);
            TimberParts.Band(r, f, trim, low - 0.12f, 0.2f);
        }
        TimberParts.Corners(r, new[] { chancel[1], chancel[2], chancel[3] }, trim, lift, low);
        TimberParts.Roof(r, h.roof, trim, 0f, z0, wide, z1, eaves, h.rise, true, seed);
        TimberParts.Roof(r, h.roof, trim, inset, z1, wide - inset, deep, low, lowRise, true, seed + 1, 0f);

        float s = side * 0.5f, ridge = eaves + h.rise, to = ChurchBelfryTop, bells = to - 4.6f;
        var arch = new TimberHole(s, top, 1.6f, 2.35f);
        var tower = TimberFace.Round(door - s, 0f, door + s, side);
        Footing(r, tower, down, lift);
        for (int k = 0; k < 4; k++)
        {
            var f = tower[k];
            var louvre = new TimberHole(s, bells + 0.95f, 1.7f, 2.35f);
            var panes = new List<TimberHole>();
            if (k == 0) panes.Add(new TimberHole(s, lift + 4f, 0.95f, 1.8f));
            if (k % 2 == 1) panes.Add(new TimberHole(s, lift + 1.35f, 0.85f, 1.9f));
            if (k != 2) panes.Add(new TimberHole(s, lift + 9.6f, 0.8f, 1.5f));
            float foot = k == 2 ? eaves - 0.2f : lift;
            var cut = panes.Append(louvre);
            TimberParts.Clad(r, f, wall, TimberCladding.Lapped, foot, to, 0f, (k == 0 ? cut.Append(arch) : cut).ToList(), seed + 30 + k);
            foreach (var p in panes) Tall(f, p);
            r.Begin(KitPart.Tower, trim);
            f.Box(r, CityLooks.Opening, louvre.x, louvre.Right, louvre.y, louvre.Top, 0.09f, 0.11f);
            for (int j = 0; j < 11; j++) f.Box(r, CityLooks.OldLimewash, louvre.x, louvre.Right, louvre.y + j * 0.213f, louvre.y + j * 0.213f + 0.17f, 0f, 0.03f, 35f);
            TimberParts.Cased(r, f, louvre, trim, true);
            if (k != 2) TimberParts.Band(r, f, trim, lift - 0.04f, 0.2f, 0.09f, 0.06f, k == 0 ? arch : null);
            if (k != 2) TimberParts.Band(r, f, trim, eaves - 0.12f, 0.22f, 0.1f, 0.09f);
            TimberParts.Band(r, f, trim, bells, 0.24f, 0.13f, 0.11f);
            TimberParts.Band(r, f, trim, to - 0.24f, 0.32f, 0.2f, 0.18f);
        }
        TimberParts.Corners(r, tower, trim, lift, to);
        TimberParts.Cased(r, tower[0], arch, trim, false);
        r.Begin(KitPart.Tower, h.roof);
        r.Add(SolidShape.Pyramid, h.roof, new Vector3(door, to + 1.05f, s), new Vector3(side + 1.1f, 2.2f, side + 1.1f), Quaternion.identity);
        r.Add(SolidShape.Pyramid, h.roof, new Vector3(door, to + ChurchSpire * 0.5f, s), new Vector3(side * 0.74f, ChurchSpire, side * 0.74f), Quaternion.identity);
        r.Add(SolidShape.Pyramid, h.roof, new Vector3(door, to + ChurchSpire * 0.5f, s), new Vector3(side * 0.74f, ChurchSpire, side * 0.74f), Quaternion.Euler(0f, 45f, 0f));
        float tip = to + ChurchSpire;
        KitParts.Beam(r, CityLooks.Tarred, new Vector3(door, tip - 0.4f, s), new Vector3(door, tip + 1.7f, s), 0.1f);
        r.Begin(KitPart.Beam, CityLooks.OchreBoard);
        r.Add(SolidShape.Dome, CityLooks.OchreBoard, new Vector3(door, tip + 0.15f, s), new Vector3(0.5f, 0.44f, 0.5f), Quaternion.identity);
        r.Box(CityLooks.Tarred, new Vector3(door - 0.5f, tip + 1.05f, s - 0.05f), new Vector3(door + 0.5f, tip + 1.15f, s + 0.05f));

        Steps(r, door, arch.wide, -0.05f, top, down, ground);
        Floored(r, t, z0 + t, wide - t, z1 - t, top);
        Floored(r, door - s + t, t, door + s - t, z0 + t, top);
        Ceiled(r, door - s + t, t, door + s - t, z0 + t, lift + 3.4f);
        Floored(r, inset + t, z1 - t, wide - inset - t, deep - t, top);
        Entered(r, 0f, z0, wide, z1, door, arch.wide - 0.2f, way.high, z0, top);
        r.thresholds.Clear();
        r.Threshold(new Vector3(door - 0.65f, top, 0f), new Vector3(door + 0.65f, top + way.high - 0.08f, r.rooms[0].lo.z), 0f);
        TimberParts.Hang(r, CityLooks.OchreBoard, door, z0 + t + 0.01f + TimberParts.LeafThick, way.wide, way.high, top, z0, 1, true);
        TimberParts.Cased(r, nave[0], way, trim, false);
        r.Block(SolidShape.Box, wall, new Vector3(0f, 0f, z0), new Vector3(wide, eaves, z1));
        FarRoof(r, h.roof, new Vector3(-0.3f, eaves, z0 - 0.3f), new Vector3(wide + 0.3f, ridge, z1 + 0.3f));
        r.Block(SolidShape.Box, wall, new Vector3(inset, 0f, z1), new Vector3(wide - inset, low, deep));
        FarRoof(r, h.roof, new Vector3(inset, low, z1), new Vector3(wide - inset, low + lowRise, deep + 0.3f));
        r.Block(SolidShape.Box, wall, new Vector3(door - s, 0f, 0f), new Vector3(door + s, to, side));
        r.Block(SolidShape.Pyramid, h.roof, new Vector3(door - s, to, 0f), new Vector3(door + s, tip, side));
    }

    public static bool LogLoft(SettlementBuilding h) => h.kit == Loft && h.wall == CityLooks.WornPlank && U(h.seed, 4, 3237) < 0.34f;

    public static bool Galleried(SettlementBuilding h) => h.kit == Loft && !LogLoft(h) && (h.wide > 6f || U(h.seed, 5, 3237) < 0.6f);

    static void LoftOf(KitRecipe r, SettlementBuilding h, float down, Func<Vector2, float> ground)
    {
        float wide = h.wide, deep = h.deep, door = wide * 0.5f, lift = 0.85f, jetty = 0.62f, t = TimberParts.Thick;
        bool gable = deep >= wide - 0.01f;
        int seed = h.seed;
        string logs = CityLooks.GreyLog, boards = h.wall == CityLooks.WornPlank ? (U(seed, 2, 3231) < 0.5f ? CityLooks.WornPlank : CityLooks.Tarred) : h.wall, frame = logs;
        float eaves = h.eaves + lift * 0.55f, first = lift + 2.3f, top = lift + FloorTop + 0.1f;
        r.floor = top;
        float x0 = jetty, z0 = jetty, x1 = wide - jetty, z1 = deep - jetty;
        int nx = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / 2.6f)), nz = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 2.6f));
        for (int i = 0; i <= nx; i++)
            for (int j = 0; j <= nz; j++)
            {
                var at = new Vector3(Mathf.Lerp(x0 + 0.18f, x1 - 0.18f, i / (float)nx), 0f, Mathf.Lerp(z0 + 0.18f, z1 - 0.18f, j / (float)nz));
                r.Begin(KitPart.Footing, CityLooks.Dulled);
                r.Add(SolidShape.Box, CityLooks.Dulled, at + Vector3.up * (0.06f - (down + 0.06f) * 0.5f), new Vector3(0.62f, down + 0.06f, 0.6f), Quaternion.Euler(0f, 24f * (U(seed, i * 7 + j, 3233) - 0.5f), 0f));
                r.Begin(KitPart.Post, frame);
                r.Add(SolidShape.Smooth, frame, at + Vector3.up * 0.3f, new Vector3(0.34f, 0.56f, 0.34f), Quaternion.identity);
                r.Add(SolidShape.Smooth, frame, at + Vector3.up * 0.52f, new Vector3(0.24f, 0.2f, 0.24f), Quaternion.identity);
                r.Begin(KitPart.Footing, CityLooks.Slate);
                r.Add(SolidShape.Smooth, CityLooks.Slate, at + Vector3.up * 0.61f, new Vector3(0.78f, 0.09f, 0.74f), Quaternion.Euler(0f, 40f * U(seed, i * 7 + j, 3235), 0f));
            }
        r.Begin(KitPart.Beam, frame);
        foreach (float z in new[] { z0 + 0.12f, z1 - 0.12f }) r.Add(SolidShape.Smooth, frame, new Vector3(door, lift - 0.06f, z), new Vector3(0.3f, wide - 0.5f, 0.3f), Quaternion.Euler(0f, 0f, 90f));
        foreach (float x in new[] { x0 + 0.12f, x1 - 0.12f }) r.Add(SolidShape.Smooth, frame, new Vector3(x, lift + 0.04f, deep * 0.5f), new Vector3(0.28f, deep - 0.5f, 0.28f), Quaternion.Euler(90f, 0f, 0f));

        float high = Mathf.Min(1.98f, first - top - 0.06f);
        var entry = new TimberHole(door - x0, top, 0.95f, high);
        TimberParts.Logs(r, x0, z0, x1, z1, lift + 0.08f, first, logs, new[] { entry }, seed);
        var under = TimberFace.Round(x0, z0, x1, z1);
        r.Begin(KitPart.Post, CityLooks.WornPlank);
        under[0].Box(r, CityLooks.WornPlank, entry.x - 0.2f, entry.x, top - 0.02f, entry.Top + 0.02f, -0.17f, 0.12f);
        under[0].Box(r, CityLooks.WornPlank, entry.Right, entry.Right + 0.2f, top - 0.02f, entry.Top + 0.02f, -0.17f, 0.12f);

        r.Begin(KitPart.Beam, frame);
        foreach (float z in new[] { 0.12f, deep - 0.12f }) r.Box(frame, new Vector3(0f, first, z - 0.13f), new Vector3(wide, first + 0.24f, z + 0.13f));
        foreach (float x in new[] { 0.12f, wide - 0.12f }) r.Box(frame, new Vector3(x - 0.12f, first + 0.02f, 0f), new Vector3(x + 0.12f, first + 0.22f, deep));
        int joists = Mathf.Max(2, Mathf.RoundToInt(wide / 1.2f));
        for (int i = 0; i <= joists; i++)
        {
            float x = Mathf.Lerp(0.3f, wide - 0.3f, i / (float)joists);
            foreach (float z in new[] { 0f, deep - jetty }) r.Add(SolidShape.Smooth, frame, new Vector3(x, first - 0.08f, z + jetty * 0.5f), new Vector3(0.2f, jetty + 0.16f, 0.2f), Quaternion.Euler(90f, 0f, 0f));
        }
        KitParts.Decking(r, CityLooks.WornPlank, new Vector3(0.05f, first + 0.2f, 0.05f), wide - 0.1f, deep - 0.1f, 0.05f, 0.26f, true);

        var over = TimberFace.Round(0f, 0f, wide, deep);
        float foot = first + 0.24f, rail = foot + 0.78f, head = eaves - 0.16f;
        for (int k = 0; k < 4; k++)
        {
            var f = over[k];
            bool gabled = gable == (k % 2 == 0);
            if (LogLoft(h))
            {
                if (k == 0) TimberParts.Logs(r, 0.1f, 0.1f, wide - 0.1f, deep - 0.1f, foot, eaves, logs, new[] { new TimberHole(wide * 0.5f - 0.1f, foot + 0.3f, 0.6f, 0.8f) }, seed + 9);
                if (k == 0) TimberParts.Hatch(r, new TimberFace(new Vector3(0f, 0f, 0.02f), 0f, wide), new TimberHole(wide * 0.5f, foot + 0.3f, 0.6f, 0.8f), CityLooks.WornPlank, CityLooks.WornPlank, 1);
                if (gabled) TimberParts.Clad(r, f, boards, TimberCladding.Standing, eaves - 0.02f, eaves, h.rise, new[] { new TimberHole(f.length * 0.5f, eaves + h.rise * 0.3f, 0.3f, 0.34f) }, seed + 8 + k);
                continue;
            }
            if (k == 0 && Galleried(h) && head - rail > 0.35f)
            {
                TimberParts.Clad(r, f, boards, TimberCladding.Standing, foot, rail, 0f, Array.Empty<TimberHole>(), seed + 5);
                int n = Mathf.Max(3, Mathf.RoundToInt(f.length / 1.15f));
                r.Begin(KitPart.Post, frame);
                f.Box(r, frame, 0f, f.length, rail - 0.03f, rail + 0.09f, -0.06f, 0.16f);
                f.Box(r, frame, 0f, f.length, head - 0.04f, eaves + 0.02f, -0.03f, 0.17f);
                for (int i = 0; i <= n; i++)
                {
                    float x = Mathf.Lerp(0.12f, f.length - 0.12f, i / (float)n);
                    f.Box(r, frame, x - 0.09f, x + 0.09f, rail, head, -0.03f, 0.14f);
                    foreach (float s in new[] { -1f, 1f })
                        if (x + s * 0.2f > 0.1f && x + s * 0.2f < f.length - 0.1f) f.Box(r, frame, x + s * 0.2f - 0.05f, x + s * 0.2f + 0.05f, head - 0.33f, head + 0.02f, 0f, 0.1f, 0f, -s * 45f);
                }
                var behind = new TimberFace(new Vector3(0f, 0f, jetty + 0.3f), 0f, wide);
                TimberParts.Clad(r, behind, CityLooks.OldPlank, TimberCladding.Standing, foot, eaves + 0.1f, 0f, Array.Empty<TimberHole>(), seed + 6);
                if (gabled) TimberParts.Clad(r, f, boards, TimberCladding.Standing, eaves - 0.02f, eaves, h.rise, new[] { new TimberHole(f.length * 0.5f, eaves + h.rise * 0.36f, 0.32f, 0.36f) }, seed + 7);
                continue;
            }
            var slit = new List<TimberHole> { new(f.length * 0.5f, foot + 0.75f, 0.34f, 0.42f) };
            TimberParts.Clad(r, f, boards, TimberCladding.Standing, foot, eaves, gabled ? h.rise : 0f, slit, seed + 8 + k);
            TimberParts.Window(r, f, slit[0], frame, 1, 1);
        }
        if (!LogLoft(h)) r.Begin(KitPart.Post, frame);
        if (!LogLoft(h)) foreach (float x in new[] { 0f, wide }) foreach (float z in new[] { 0f, deep }) r.Add(SolidShape.Smooth, frame, new Vector3(Mathf.Clamp(x, 0.08f, wide - 0.08f), (foot + eaves) * 0.5f, Mathf.Clamp(z, 0.08f, deep - 0.08f)), new Vector3(0.3f, eaves - foot, 0.3f), Quaternion.identity);
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, gable, seed, 0.5f, 0.5f);

        r.Begin(KitPart.Stair, CityLooks.Dulled);
        float gap = 0.14f, face = z0 - 0.17f - gap;
        int flight = 4;
        while (flight < 12 && top - 0.16f - (flight - 1) * 0.2f - ground(new Vector2(door, face - 0.2f - flight * 0.29f)) > 0.22f) flight++;
        for (int k = 0; k < flight; k++) r.Box(k % 2 == 0 ? CityLooks.Dulled : CityLooks.Rubble, new Vector3(door - 0.62f, Mathf.Min(-down, top - 0.6f - k * 0.2f), face - (k + 1) * 0.29f), new Vector3(door + 0.62f, top - 0.16f - k * 0.2f, face - k * 0.29f));

        r.Begin(KitPart.Plank, CityLooks.WornPlank);
        r.Box(CityLooks.WornPlank, new Vector3(door - 0.5f, top - 0.05f, face - 0.06f), new Vector3(door + 0.5f, top, z0 + 0.02f));
        Floored(r, x0 + t, z0 - 0.02f, x1 - t, z1 - t, top);
        Entered(r, x0, z0, x1, z1, door, entry.wide, high, z0 - 0.17f, top, 0.1f);
        TimberParts.Hang(r, CityLooks.WornPlank, door, z0 + 0.24f + 0.01f + TimberParts.LeafThick, entry.wide, high, top, z0 - 0.17f, 1, false);
        r.Block(SolidShape.Box, logs, new Vector3(x0, 0f, z0), new Vector3(x1, first, z1));
        r.Block(SolidShape.Box, boards, new Vector3(0f, first, 0f), new Vector3(wide, eaves, deep));
        FarRoof(r, h.roof, new Vector3(-0.4f, eaves, -0.4f), new Vector3(wide + 0.4f, eaves + h.rise, deep + 0.4f), gable ? 0f : 90f);
    }

    public static bool BoatIn(SettlementBuilding h) => h.kit == Boathouse && U(h.seed, 6, 3241) < 0.7f;

    static void BoathouseOf(KitRecipe r, SettlementBuilding h, float down)
    {
        float wide = h.wide, deep = h.deep, door = wide * 0.5f, stone = 0.55f, t = TimberParts.Thick, eaves = h.eaves, setBack = 0.35f;
        int seed = h.seed;
        string boards = h.wall == CityLooks.Rubble ? (U(seed, 1, 3241) < 0.5f ? CityLooks.Tarred : U(seed, 2, 3241) < 0.35f ? CityLooks.RedBoard : CityLooks.WornPlank) : h.wall, frame = CityLooks.OldLog;
        var faces = TimberFace.Round(0f, 0f, wide, deep);
        TimberParts.Stone(r, faces[1], 0f, deep, -down, eaves - 0.1f, stone, seed + 1, 0.24f, 0.1f);
        TimberParts.Stone(r, faces[3], 0f, deep, -down, eaves - 0.1f, stone, seed + 2, 0.24f, 0.1f);
        foreach (float x in new[] { 0f, wide - stone }) TimberParts.Stone(r, faces[0], x, x + stone, -down, eaves - 0.1f, setBack, seed + 8 + (int)x, 0.24f, 0.06f);
        TimberParts.Stone(r, faces[2], stone * 0.8f, wide - stone * 0.8f, -down, eaves * 0.6f, stone, seed + 3, 0.24f, 0.1f);
        r.Begin(KitPart.Beam, frame);
        foreach (float x in new[] { stone * 0.5f, wide - stone * 0.5f }) r.Box(frame, new Vector3(x - 0.13f, eaves - 0.12f, 0.02f), new Vector3(x + 0.13f, eaves + 0.06f, deep - 0.02f));
        float gate = Mathf.Min(2.3f, wide - 2f * stone - 0.5f), high = Mathf.Min(DoorHigh, eaves - 0.1f);
        var entry = new TimberHole(door, FloorTop, gate, high);
        var shore = new TimberFace(new Vector3(0f, 0f, setBack), 0f, wide);
        var hatch = new TimberHole(door, eaves + h.rise * 0.28f, 0.6f, 0.55f);
        TimberParts.Clad(r, shore, boards, TimberCladding.Standing, 0f, eaves, h.rise, new[] { entry, hatch }, seed + 4);
        TimberParts.Cased(r, shore, entry, CityLooks.WornPlank, false);
        TimberParts.Hatch(r, shore, hatch, CityLooks.OldPlank, CityLooks.WornPlank, 1);
        var land = faces[2];
        TimberParts.Clad(r, land, boards, TimberCladding.Standing, eaves * 0.6f, eaves, h.rise, new[] { new TimberHole(door, eaves + 0.15f, 0.5f, 0.45f) }, seed + 5);
        TimberParts.Window(r, land, new TimberHole(door, eaves + 0.15f, 0.5f, 0.45f), CityLooks.WornPlank, 2, 1);
        TimberParts.Roof(r, h.roof, CityLooks.OldPlank, 0f, 0f, wide, deep, eaves, h.rise, true, seed, 0.25f, 0.25f, 0.3f);

        r.Within = true;
        r.Begin(KitPart.Beam, frame);
        for (float z = 1.4f; z < deep - 0.8f; z += 1.9f) r.Box(frame, new Vector3(stone * 0.5f, eaves + 0.02f, z - 0.08f), new Vector3(wide - stone * 0.5f, eaves + 0.2f, z + 0.08f));
        r.Within = false;
        r.Begin(KitPart.Beam, frame);
        for (int k = 0; k < 3; k++)
            r.Add(SolidShape.Smooth, frame, new Vector3(door, 0.06f, -0.5f - k * 0.75f), new Vector3(0.15f, 1.7f, 0.15f), Quaternion.Euler(0f, 0f, 90f) * Quaternion.Euler(0f, 0f, 0f));
        Floored(r, stone, setBack, wide - stone, deep - stone, FloorTop, CityLooks.EarthFloor);
        float b = KitRecipe.Body + 0.09f;
        r.Door(door, gate, high, setBack, FloorTop);
        r.Threshold(new Vector3(door - gate * 0.5f + 0.06f, FloorTop, setBack), new Vector3(door + gate * 0.5f - 0.06f, FloorTop + high - 0.12f, setBack + t + 0.15f), setBack);
        float swung = setBack + t + gate * 0.5f + 0.15f, clear = gate * 0.5f - KitRecipe.Body - 0.12f;
        r.Room(new Vector3(door - clear, FloorTop, setBack + t + 0.1f), new Vector3(door + clear, FloorTop + high, swung + b + 0.02f));
        float roomFrom = stone, roomTo = wide - stone;
        if (BoatIn(h))
        {
            bool left = FjordTownSteads.AtTheLeft(h);
            float beam = FjordTownThings.RowboatWide, x = left ? stone + 0.1f + beam * 0.5f : wide - stone - 0.1f - beam * 0.5f, long1 = FjordTownThings.RowboatLong;
            foreach (var s in FjordTownThings.Rowboat(seed, false).near) r.within.Add(s.Moved(Quaternion.Euler(0f, 90f, 0f), new Vector3(x, FloorTop, Mathf.Min(deep - stone - 0.2f - long1 * 0.5f, swung + 0.85f + long1 * 0.5f)), -1));
            if (left) roomFrom = x + beam * 0.5f;
            else roomTo = x - beam * 0.5f;
        }
        r.Room(new Vector3(roomFrom + b, FloorTop, swung + b), new Vector3(roomTo - b, FloorTop + high, deep - stone - b));
        TimberParts.Hang(r, boards == CityLooks.Tarred ? CityLooks.WornPlank : boards, door, setBack + t + 0.01f + TimberParts.LeafThick, gate, high, FloorTop, setBack, 1, true);
        r.Block(SolidShape.Box, CityLooks.Dulled, Vector3.zero, new Vector3(wide, eaves, deep));
        FarRoof(r, h.roof, new Vector3(-0.2f, eaves, -0.2f), new Vector3(wide + 0.2f, eaves + h.rise, deep + 0.2f));
    }
}
