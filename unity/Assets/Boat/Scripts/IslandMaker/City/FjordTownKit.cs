using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The fjord town's own kinds of building (#1028; its design guide docs/design/studies/city-from-ground/towns/fjord/guide.md), each a building kit recipe made from the settlement plan's building (its plot's width and depth, its eaves and roof's rise, its boards' paint and roof, its use and seed) and the ground under it: the wharf store (its long side with the gallery on the passage, its gable with the loading doors and the hoist on the quay, at the plot's right end), the town house (long or gable to the street, one storey or two, the poor's low and turfed, the rich one's white with a gabled dormer), the church (nave, chancel and a west tower with its bells and a tall spire, the town's one vertical and a sailor's mark), the loft on posts (a log store under a jettied one) and the boathouse (dry-stone sides, its gable's double door to the water); the homes and working buildings of bare wood and stone are in FjordTownSteads. The front, z = 0, is the side the plan's door stands in the middle of; y = 0 is the plan's floor. Each kind has its own file: FjordHouseKit, FjordWharfKit, FjordChurchKit, FjordLoftKit, FjordBarnKit, FjordByreKit, FjordMillKit, FjordShedKit, FjordTownSteads.
public static class FjordTownKit
{
    public const string Id = "fjord-town", WharfStore = "wharf store", TownHouse = "town house", Church = "church", Loft = "loft on posts", Boathouse = "boathouse";
    public const string Cottage = "cottage", Barn = "barn", Byre = "byre", HearthHouse = "stone hearth house", Mill = "mill", Shed = "shed";
    public static readonly string[] Kinds = { WharfStore, TownHouse, Church, Loft, Boathouse, Cottage, Barn, Byre, HearthHouse, Mill, Shed };
    public const float FloorTop = 0.02f, DoorHigh = 2.05f, Storey = 2.6f, GalleryDeep = 1.05f, InFromWall = 0.05f;

    public static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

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
            case WharfStore: FjordWharfKit.Store(r, h, down, GroundOf(below)); break;
            case TownHouse: FjordHouseKit.House(r, h, down, GroundOf(below), below == null ? 0.2f : Mathf.Max(0.05f, 0.2f - below(new Vector2(h.wide * 0.5f, -1f)))); break;
            case Church: FjordChurchKit.ChurchOf(r, h, down, GroundOf(below)); break;
            case Loft: FjordLoftKit.LoftOf(r, h, down, GroundOf(below)); break;
            case Boathouse: FjordLoftKit.BoathouseOf(r, h, down); break;
            case Cottage: FjordTownSteads.CottageOf(r, h, down, GroundOf(below)); break;
            case Barn: FjordBarnKit.BarnOf(r, h, down, GroundOf(below)); break;
            case Byre: FjordByreKit.ByreOf(r, h, down); break;
            case HearthHouse: FjordTownSteads.HearthHouseOf(r, h, down); break;
            case Mill: FjordMillKit.MillOf(r, h, down, GroundOf(below)); break;
            case Shed: FjordShedKit.ShedOf(r, h, down, GroundOf(below)); break;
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
            With(h.eaves > (h.kit == Loft ? 5f : 4f), "tall"), With(h.eaves > 7f, "three floors"), With(h.deep > h.wide, "gable to the street"), h.wall, h.roof, With(FjordHouseKit.Ark(h), "ark"), With(FjordLoftKit.LogLoft(h), "logs above"), With(FjordLoftKit.Galleried(h), "gallery"), With(h.porch > 0f, "porch"), With(Mathf.Abs(h.doorOff) > 0.1f, "door aside"),
            With(h.kit == Boathouse && U(h.seed, 1, 3241) < 0.5f, "tarred"), With(h.household.standing == Standing.High, "rich"), With(h.household.standing == Standing.Low, "poor"),
            With(FjordTownSteads.Logged(h), "logs"), With(h.kit == Cottage, FjordTownSteads.FormOf(h).ToString()), With(FjordTownSteads.Ramped(h), "ramp to the loft"), With(h.kit == Shed, FjordShedKit.ShedOf(h).ToString()), With(FjordTownSteads.Smithy(h), "forge"),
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
        string more = h.kit == Loft ? FjordLoftKit.LogLoft(h) ? "logs above, " : FjordLoftKit.Galleried(h) ? "a gallery above, " : "boarded above, " : "";
        if (Kinds.Skip(5).Contains(h.kit))
        {
            string made = h.kit switch
            {
                Cottage => (FjordTownSteads.Logged(h) ? "logs" : Of(h.wall)) + FjordTownSteads.FormOf(h) switch { FjordTownSteads.CottageForm.Porch => ", a porch", FjordTownSteads.CottageForm.Outshot => ", a lean-to", _ => "" },
                Barn => Of(FjordTownSteads.BoardsOf(h)) + (FjordTownSteads.Ramped(h) ? " on a stone byre, a ramp to the loft" : ", a ramp to its doors"),
                Byre => FjordTownSteads.Logged(h) ? "logs" : "bare boards",
                HearthHouse => "stone, " + (FjordTownSteads.Smithy(h) ? "a forge" : "the row's hearth"),
                Mill => h.wide > 9f ? "bare boards, an open saw bay" : "logs on stone",
                _ => FjordShedKit.ShedOf(h) switch { FjordTownSteads.ShedForm.Slatted => "slats", FjordTownSteads.ShedForm.OpenBay => Of(FjordTownSteads.BoardsOf(h)) + ", an open wood bay", FjordTownSteads.ShedForm.Smoke => "logs, a smoke vent", _ => "tarred" },
            };
            return $"{h.household.name}: {made}, {Of(h.roof)}";
        }
        string plan = (h.porch > 0f ? "a porch, " : "") + (Mathf.Abs(h.doorOff) > 0.1f ? "the door aside, " : "");
        return $"{h.household.name}: {(more == "logs above, " ? "" : Of(h.wall) + ", ")}{more}{plan}{Of(h.roof)}";
    }

    internal static string TrimOf(string wall) => wall is CityLooks.WornPlank or CityLooks.Tarred ? CityLooks.OldPlank : CityLooks.WhiteBoard;

    internal static string FrameOf(string wall) => wall == CityLooks.WornPlank ? CityLooks.OldLimewash : CityLooks.WhiteBoard;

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

    internal static void Footing(KitRecipe r, TimberFace[] faces, float down, float top, float inset = 0.02f)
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

    public const float ChurchTowerWide = 4.7f, ChurchBelfryTop = 20.4f, ChurchSpire = 13.5f;
}
