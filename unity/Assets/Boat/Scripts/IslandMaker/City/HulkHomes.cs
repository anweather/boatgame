using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Who lives in each of the hulk landing's ships and how (docs/design/studies/city-from-ground/quarters/hulks/insides.md): for every hull by her name, how her room is painted, her hearth, her table, her people's trade and its things, their bed, where each stands, and what is up the companion stair; and the laying of it: against the far side, at the ends and along the walls, clear of the way in from the door and the stair's foot. No two are alike, and nothing is drawn by chance: a hull with no line here is a fault, said by her name.
public sealed class HulkHome
{
    public readonly string paint, hearth, table, trade, bed, order, upper;

    public HulkHome(string paint, string hearth, string table, string trade, string bed, string order, string upper)
    {
        this.paint = paint;
        this.hearth = hearth;
        this.table = table;
        this.trade = trade;
        this.bed = bed;
        this.order = order;
        this.upper = upper;
    }
}

public static class HulkHomes
{
    const string OldPlank = HulkShapes.OldPlank, Plank = HulkShapes.Plank;
    public const float StairWide = 0.8f;

    static readonly Dictionary<string, HulkHome> homes = new()
    {
        ["the inn"] = new("ochre", "brick", "mess", "inn", "", "TIH", "bunks and hammocks"),
        ["the berth reeve's stern"] = new("lime", "iron", "flap", "reeve", "", "HTI", "grand bed"),
        ["the lamp trimmer's hull"] = new("lime", "brick", "hung", "lamps", "box", "HTIB", "cot and jars"),
        ["the oar maker's hull"] = new("bare", "sand", "hatch", "oars", "two", "BHTI", "hammocks"),
        ["the sail patcher's hull"] = new("bleached", "iron", "capstan", "sails", "box", "THIB", "cot and jars"),
        ["the wreck finder's stern"] = new("cob", "brick", "capstan", "finds", "", "IHT", "grand bed"),
        ["the chandler's hull"] = new("ochre", "iron", "flap", "chandler", "", "IHTB", "bed over the shop"),
        ["the ferrywoman's stern"] = new("lime", "sand", "hung", "ferry", "", "HTI", "cot and chair"),
        ["the figure carver's stern"] = new("bare", "iron", "hatch", "carver", "", "ITH", "box bed"),
        ["the pump mender's hull"] = new("brown", "brick", "hatch", "pumps", "two", "TBHI", "hammocks"),
        ["the lasher's hull"] = new("cob", "iron", "hung", "lashings", "cot", "ITHB", "children"),
        ["the net mother's stern"] = new("ochre", "brick", "mess", "nets", "", "HTI", "children"),
        ["the cooper's hull"] = new("bare", "brick", "hatch", "cooper", "box", "IBHT", "bunks"),
        ["the bell ringer's hull"] = new("lime", "sand", "capstan", "bells", "cot", "HITB", "cot and chair"),
        ["the pilot's stern"] = new("blue", "iron", "hung", "pilot", "", "THI", "box bed"),
        ["the salvage seller's hull"] = new("brown", "brick", "flap", "salvage", "", "THIB", "bed over the shop"),
        ["the block maker's stern"] = new("bleached", "brick", "flap", "blocks", "", "TIH", "bunks"),
        ["the head pumper's hull"] = new("bare", "iron", "mess", "crew", "two", "HTBI", "bunks and hammocks"),
        ["the rope seller's hull"] = new("cob", "sand", "flap", "ropes", "", "HITB", "bed over the shop"),
        ["the knot judge's stern"] = new("ochre", "brick", "capstan", "knots", "", "THI", "grand bed"),
        ["the wreck broker's stern"] = new("blue", "brick", "flap", "broker", "", "ITH", "grand bed"),
        ["the old captain's stern"] = new("brown", "iron", "hung", "captain", "", "HIT", "cot and chair"),
        ["the fish hull"] = new("lime", "brick", "flap", "fish", "", "IBTH", "hammocks"),
        ["the lantern maker's hull"] = new("ochre", "sand", "hung", "lanterns", "cot", "BTIH", "bunks"),
        ["the hatch keeper's hull"] = new("cob", "brick", "capstan", "hatches", "two", "TIBH", "children"),
        ["the ferry boys' half hull"] = new("", "", "cask", "boys", "3", "BT", ""),
        ["the widow's half hull"] = new("", "sand", "", "widow", "cot", "TBH", ""),
        ["the eel woman's half hull"] = new("", "iron", "", "eels", "floor", "BTH", ""),
        ["the twins' half hull"] = new("", "", "cask", "twins", "two", "BT", ""),
        ["the rag sorter's half hull"] = new("", "iron", "", "rags", "floor", "TBH", ""),
        ["the old pumper's half hull"] = new("", "sand", "", "oldpump", "cot", "BTH", ""),
        ["the oakum pickers' half hull"] = new("", "", "cask", "oakum", "2", "TB", ""),
        ["the crab man's half hull"] = new("", "sand", "", "crabs", "1", "BTH", ""),
    };

    public static IEnumerable<string> Named => homes.Keys;

    public static HulkHome Of(string name) => homes.TryGetValue(name, out var home) ? home : throw new ArgumentException($"no one has said how {name} is lived in");

    static HullHatch HatchOf(HullForm h, bool alongAcross, float mid, float foot, float head) =>
        alongAcross ? new HullHatch(mid - StairWide * 0.5f - 0.05f, mid + StairWide * 0.5f + 0.05f, foot, head) : new HullHatch(foot, head, mid - StairWide * 0.5f - 0.05f, mid + StairWide * 0.5f + 0.05f);

    static void Piece(HulkFurniture f, HulkHome home, char what, int seed, float ceiling)
    {
        switch (what)
        {
            case 'H': if (home.hearth != "") f.Hearth(home.hearth, seed, ceiling); break;
            case 'I': f.Table(home.table, seed, ceiling); break;
            case 'T': f.Trade(home.trade, seed); break;
            case 'B':
                if (home.bed != "") f.Bed(home.bed, seed, ceiling);
                else
                {
                    f.Chest(-0.6f, 0.36f, seed);
                    f.Pegs(0.2f, 1.7f, 1.8f, 5, seed);
                    f.Chest(0.65f, 0.36f, seed + 1);
                }
                break;
        }
    }

    public static float StairAt(SettlementBuilding b) => HulkLandingKit.DoorAt(b).x - 3.72f;

    public static (Vector3 foot, Vector3 head) StairOf(SettlementBuilding b, HullForm h)
    {
        float low = -h.stem.y;
        if (b.kit == HulkLandingKit.Broadside)
        {
            float x = StairAt(b), up = h.Rail(b.wide - x) - HulkShapes.Bulwark - low, foot = b.deep * 0.5f - 1.95f;
            return (new Vector3(x, 0f, foot), new Vector3(x, up, foot + 0.72f * up));
        }
        if (b.kit == HulkLandingKit.HighStern)
        {
            float side = U(b.seed, 1) < 0.5f ? -1f : 1f, up = HulkLandingKit.DeckOf(b), s0 = h.length - 1.5f;
            float across = side * (Mathf.Min(h.Wide(s0, low + 0.2f), h.Wide(s0 - 2f, low + 0.2f)) - 0.72f);
            return (h.On(s0, low, across), h.On(s0 - 0.75f * up, low + up, across));
        }
        return default;
    }

    static float U(int n, int k) => HulkShapes.U(n, k, 9921);

    public static HullHatch? HatchOf(SettlementBuilding b, HullForm h)
    {
        if (b.kit is not (HulkLandingKit.Broadside or HulkLandingKit.HighStern)) return null;
        var (foot, head) = StairOf(b, h);
        if (b.kit == HulkLandingKit.Broadside) return HatchOf(h, true, b.wide - foot.x, Mathf.Lerp(foot.z, head.z, 0.17f) - b.deep * 0.5f, head.z + 0.06f - b.deep * 0.5f);
        float mid = foot.x - h.stem.x;
        return HatchOf(h, false, mid, b.deep - Mathf.Lerp(foot.z, head.z, 0.17f), b.deep - head.z - 0.06f);
    }

    public static void Broadside(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, float xd, IReadOnlyList<HullHole> holes)
    {
        var home = Of(b.household.name);
        float low = -h.stem.y, sd = b.wide - xd, high = HulkLandingKit.Ceiling, mid = b.deep * 0.5f;
        var hatch = HatchOf(b, h);
        var paint = HulkCabins.Paint(home.paint, 6, b.seed);
        g.within = true;
        HulkCabins.Room(g, new HullRoom { h = h, from = sd - 4.2f, to = sd + 4.2f, low = low, high = low + high, side = paint, holes = holes, up = hatch });
        foreach (float d in new[] { -2.1f, 2f }) HulkCabins.SidePane(r, g, h, sd + d, low + 1.32f, -1f, 0.56f, 0.52f, OldPlank, d < 0f ? 0.6f : 0f);
        foreach (float d in new[] { -2.9f, 0f, 2.9f }) HulkCabins.SidePane(r, g, h, sd + d, low + 1.62f, 1f, 0.5f, 0.42f, OldPlank);
        var (foot, head) = StairOf(b, h);
        HulkCabins.Companion(g, foot, head, StairWide);
        HulkCabins.Shaft(g, h, hatch.Value, low + high, s => h.Rail(s) - HulkShapes.Bulwark, true, 3f);
        g.shown = GrownShown.Whole;
        var f = new HulkFurniture(r, g);
        float Far(float x) => mid + Mathf.Min(h.Wide(b.wide - x + 0.9f, low + 0.15f), h.Wide(b.wide - x - 0.9f, low + 0.15f)) - 0.27f;
        var places = new (float x, float z, float yaw)[] { (xd - 2.75f, Far(xd - 2.75f), 180f), (xd - 0.1f, Far(xd - 0.1f), 180f), (xd + 2.6f, Far(xd + 2.6f), 180f), (xd + 4.1f, mid - 0.7f, 270f) };
        int at = 0;
        foreach (var (x, z, yaw) in places)
        {
            char what = home.order[at];
            float ceiling = high - 0.02f;
            f.Set(new Vector3(x, 0.02f, z), yaw);
            Piece(f, home, what, b.seed + at++, ceiling);
        }
        f.Set(new Vector3(xd + 1.9f, 0f, 0.42f), 0f);
        f.Pegs(0.5f, 1.72f, 1.3f, 4, b.seed);
        f.Set(new Vector3(xd, 0.01f, 0f), 0f);
        f.Rug(-0.1f, Mathf.Min(mid, b.deep - 2.9f) - 0.2f, 2.3f, 1.2f, b.seed);
        f.Set(new Vector3(xd + 1.3f, high - 0.16f, mid + 1.15f), 0f);
        f.Hang(0.05f, 0.14f, 1.25f);
        f.Set(new Vector3(xd - 1.8f, high - 0.16f, mid + 1f), 0f);
        f.Hang(0.02f, 0.11f, 0.9f);
        f.Off();
        g.within = false;
        g.shown = GrownShown.Always;
    }

    public static void Deckhouse(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, Vector3 lo, Vector3 hi)
    {
        var home = Of(b.household.name);
        var paint = HulkCabins.Paint(home.paint == "bare" ? "bleached" : home.paint, 6, b.seed + 3);
        HulkCabins.Box(g, lo, hi, paint);
        g.shown = GrownShown.Whole;
        HulkShapes.Deck(g, h, b.wide - hi.x, b.wide - lo.x, s => h.Rail(s) - HulkShapes.Bulwark - 0.03f, 0.5f, (_, _) => HulkCabins.Shell, 0.3f, 1.6f, true, HatchOf(b, h), 0f);
        g.shown = GrownShown.Always;
        float Deck(float x) => h.Rail(b.wide - x) - HulkShapes.Bulwark + h.stem.y;
        var faces = TimberFace.Round(lo.x, lo.z, hi.x, hi.z);
        for (int f = 0; f < 4; f++)
            foreach (float t in faces[f].length > 4f ? new[] { 0.28f, 0.74f } : new[] { 0.5f })
            {
                if (faces[f].length < 4f && f == 1) continue;
                var into = faces[f].At(0f, 0f, 1f) - faces[f].At(0f, 0f, 0f);
                HulkCabins.Pane(r, g, faces[f].At(faces[f].length * t, lo.y + 0.62f * (hi.y - lo.y) + 0.06f, 0.13f), into, 0.54f, 0.46f, OldPlank);
            }
        g.shown = GrownShown.Whole;
        var made = new HulkFurniture(r, g);
        var hatch = HatchOf(b, h).Value;
        float stair = b.wide - (hatch.s0 + hatch.s1) * 0.5f, room = stair - 0.6f - lo.x, other = hi.x - stair - 0.6f;
        bool bow = other > room;
        float x0 = bow ? stair + 0.6f : lo.x + 0.15f, x1 = bow ? hi.x - 0.15f : stair - 0.6f, xm = (x0 + x1) * 0.5f, high = hi.y - Deck(xm) - 0.12f;
        Upstairs(made, home, xm, x1 - x0, lo.z + 0.15f, hi.z - 0.15f, Deck, hi.y - 0.14f, b.seed);
        made.Off();
        g.shown = GrownShown.Always;
    }

    static void Upstairs(HulkFurniture f, HulkHome home, float x, float long_, float z0, float z1, Func<float, float> floor, float top, int seed)
    {
        float high = top - floor(x) - 0.02f, wide = Mathf.Min(long_, 4f);
        void At(float dx, bool far, float yawAdd = 0f) => f.Set(new Vector3(x + dx, floor(x + dx) + 0.03f, far ? z1 : z0), (far ? 180f : 0f) + yawAdd);
        switch (home.upper)
        {
            case "bunks and hammocks":
                At(-wide * 0.2f, true);
                f.Bed("two", seed, high);
                At(wide * 0.2f, false);
                f.Hammocks(1, seed, high);
                break;
            case "bunks":
                At(0f, true);
                f.Bed("two", seed + 1, high);
                At(0f, false);
                f.Chest(-0.5f, 0.32f, seed);
                f.Shelf(0.6f, 1.3f, 0.9f, 1, seed);
                break;
            case "hammocks":
                At(0f, true);
                f.Hammocks(2, seed, high);
                At(0f, false);
                f.Pegs(0f, 1.45f, 1.4f, 5, seed);
                f.Chest(0.7f, 0.32f, seed + 2);
                break;
            case "children":
                At(-wide * 0.12f, true);
                f.Hammocks(1, seed + 2, high);
                At(wide * 0.1f, false);
                f.Cradle(-0.55f, 0.5f);
                f.Chest(0.75f, 0.32f, seed);
                f.Rug(0.1f, 1.2f, 1.4f, 0.8f, seed);
                break;
            case "cot and jars":
                At(0f, true);
                f.Bed("cot", seed + 1, high);
                At(0f, false);
                f.Shelf(0f, 0.75f, 1.8f, 2, seed + 5);
                f.Stool(0.6f, 0.7f, seed);
                break;
            case "cot and chair":
                At(0f, true);
                f.Bed("cot", seed + 3, high);
                At(0.2f, false);
                f.Table("flap", seed + 1, high);
                break;
            case "bed over the shop":
                At(0f, true);
                f.Bed("box", seed + 1, high);
                At(0f, false);
                f.Table("flap", seed, high);
                f.Chest(-1.1f, 0.32f, seed);
                break;
            case "box bed":
                At(0f, true);
                f.Bed("box", seed + 2, high);
                At(0f, false);
                f.Chest(0.2f, 0.32f, seed);
                f.Pegs(0f, 1.5f, 1.5f, 5, seed + 1);
                break;
            case "grand bed":
                At(0f, true);
                f.Bed("grand", seed, high);
                At(0f, false);
                f.Shelf(0f, 1.05f, 1.5f, 2, seed + 4);
                f.Chest(0f, 0.35f, seed);
                break;
            default: throw new ArgumentException($"no upper room {home.upper} in the hulk landing");
        }
        f.Set(new Vector3(x + 0.3f, top - 0.08f, (z0 + z1) * 0.5f), 0f);
        f.Hang(0.02f, 0.11f, 0.6f);
    }

    public static void Stern(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, IReadOnlyList<HullHole> door, float from, float top)
    {
        var home = Of(b.household.name);
        float low = -h.stem.y, high = HulkLandingKit.Ceiling, end = h.length - 0.75f, start = h.length - 6.9f, xc = h.stem.x;
        var hatch = HatchOf(b, h);
        var paint = HulkCabins.Paint(home.paint, 6, b.seed);
        g.within = true;
        HulkCabins.Room(g, new HullRoom { h = h, from = start, to = end, low = low, high = low + high, side = paint, holes = null, up = hatch, stern = false, beams = 1.05f });
        EndWall(g, h, end, low, low + high, 0f, 0.62f, HulkLandingKit.DoorHigh + 0.1f, paint, h.fore);
        foreach (float x in new[] { -2.1f, 2.1f }) if (Mathf.Abs(x) < h.Wide(end, low + 1.2f) - 0.5f) HulkCabins.Pane(r, g, h.On(end, low + 1.28f, x) + h.fore * 0.05f, h.fore, 0.52f, 0.5f, OldPlank);
        foreach (float hand in new[] { -1f, 1f }) foreach (float d in new[] { 2.5f, 5f }) HulkCabins.SidePane(r, g, h, h.length - d, low + 1.5f, hand, 0.5f, 0.42f, OldPlank);
        var (foot, head) = StairOf(b, h);
        HulkCabins.Companion(g, foot, head, StairWide);
        float deck = HulkLandingKit.DeckOf(b);
        HulkCabins.Shaft(g, h, hatch.Value, low + high, _ => low + deck, true, 0f);
        g.shown = GrownShown.Whole;
        var f = new HulkFurniture(r, g);
        float zf = b.deep - start - 0.05f, side = foot.x < xc ? 1f : -1f, wall = h.Wide(h.length - 3.6f, low + 0.15f) - 0.27f, w = h.Wide(start + 1f, low + 0.15f) - 0.3f;
        float each = Mathf.Min(1.55f, w - 1.05f);
        var places = new (float x, float z, float yaw)[] { (xc - side * each, zf, 180f), (xc + side * each, zf, 180f), (xc + side * wall, b.deep - h.length + 3.55f, side > 0f ? 270f : 90f) };
        for (int k = 0; k < 3; k++)
        {
            f.Set(new Vector3(places[k].x, 0.02f, places[k].z), places[k].yaw);
            Piece(f, home, home.order[k], b.seed + k, high - 0.02f);
        }
        f.Set(new Vector3(xc, 0.01f, 0f), 0f);
        f.Rug(0f, b.deep - h.length + 3.1f, 1.5f, 1.7f, b.seed);
        f.Set(new Vector3(xc, high - 0.16f, b.deep - h.length + 3.9f), 0f);
        f.Hang(0.04f, 0.14f, 1.25f);
        f.Off();
        g.within = false;
        Upper(r, g, h, b, home, from, top, low + deck, hatch.Value);
        g.shown = GrownShown.Always;
    }

    public static void EndWall(Grown g, HullForm h, float s, float low, float high, float door, float half, float doorHigh, Func<int, int, string> look, Vector3 into)
    {
        g.shown = GrownShown.Whole;
        float w = h.Wide(s, low + 1.6f) - 0.04f;
        var turn = Quaternion.LookRotation(into, Vector3.up);
        foreach (var (a, c) in new[] { (-w, door - half), (door + half, w) })
        {
            HulkShapes.Slab(g, HulkCabins.Shell, h.On(s, (low + high) * 0.5f, (a + c) * 0.5f) - into * 0.02f, new Vector3(c - a, high - low + 0.25f, 0.03f), turn);
            int n = Mathf.Max(3, Mathf.RoundToInt((c - a) / 0.3f));
            for (int k = 0; k < n; k++) HulkShapes.Slab(g, look(5, k + (a > 0f ? 20 : 0)), h.On(s, (low + high) * 0.5f, Mathf.Lerp(a, c, (k + 0.5f) / n)) + into * 0.02f, new Vector3((c - a) / n - 0.008f, high - low + 0.06f, 0.04f), turn);
        }
        HulkShapes.Slab(g, OldPlank, h.On(s, (low + doorHigh + high + 0.1f) * 0.5f, door), new Vector3(2f * half + 0.06f, high + 0.1f - low - doorHigh, 0.08f), turn);
        g.shown = GrownShown.Always;
    }

    static void Upper(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, HulkHome home, float from, float top, float floor, HullHatch hatch)
    {
        float start = from + 0.16f, end = h.length - 0.22f, ceiling = top - 0.14f, xc = h.stem.x;
        var paint = HulkCabins.Paint(home.paint == "bare" ? "lime" : home.paint, 6, b.seed + 5);
        HulkCabins.Room(g, new HullRoom { h = h, from = start, to = end, low = floor, high = ceiling, side = paint, down = hatch, beams = 1.2f });
        float w = h.Wide(end, floor + 0.7f) - 0.4f;
        int across = b.household.standing == Standing.High ? 5 : 4;
        for (int k = 0; k < across; k++) HulkCabins.Pane(r, g, h.On(end, floor + 1.14f, -w + 2f * w * (k + 0.5f) / across) + h.fore * 0.04f, h.fore, 2f * w / across - 0.24f, 0.98f, OldPlank);
        foreach (float hand in new[] { -1f, 1f }) HulkCabins.SidePane(r, g, h, from + 2.8f, floor + 1.25f, hand, 0.48f, 0.48f, OldPlank);
        g.shown = GrownShown.Whole;
        var f = new HulkFurniture(r, g);
        float side = (hatch.a0 + hatch.a1) * 0.5f < 0f ? 1f : -1f, wall = h.Wide(h.length - 2.6f, floor + 0.2f) - 0.27f, y = floor + h.stem.y + 0.02f;
        float Z(float s) => b.deep - s;
        f.Set(new Vector3(xc + side * wall, y, Z(h.length - 2.5f)), side > 0f ? 270f : 90f);
        string first = home.upper switch { "grand bed" => "grand", "box bed" => "box", "cot and chair" => "cot", "bunks" => "two", "children" => "box", _ => "two" };
        f.Bed(first, b.seed + 1, ceiling - floor - 0.02f);
        float bow = Z(start) - 0.06f;
        f.Set(new Vector3(xc + side * 1.1f, y, bow), 180f);
        switch (home.upper)
        {
            case "children":
                f.Hammocks(2, b.seed, ceiling - floor - 0.02f);
                f.Set(new Vector3(xc - side * 0.2f, y, Z(end) + 1.1f), 0f);
                f.Cradle(0f, 0f);
                break;
            case "bunks and hammocks":
                f.Hammocks(2, b.seed, ceiling - floor - 0.02f);
                break;
            case "cot and chair":
                f.Trade("captain", b.seed + 2);
                break;
            case "grand bed":
                f.Table("flap", b.seed + 4, ceiling - floor);
                f.Shelf(0f, 1.35f, 1.4f, 1, b.seed + 2);
                break;
            default:
                f.Chest(-0.5f, 0.36f, b.seed);
                f.Pegs(0f, 1.6f, 1.6f, 5, b.seed + 4);
                f.Chest(0.6f, 0.36f, b.seed + 1);
                break;
        }
        f.Set(new Vector3(xc, y, Z(end) + 0.1f), 0f);
        f.Bench(0f, 0.25f, 2f * w - 0.7f);
        f.Set(new Vector3(xc + side * 0.4f, ceiling + h.stem.y - 0.16f, Z(h.length - 3.4f)), 0f);
        f.Hang(0.02f, 0.13f, 0.7f);
        f.Off();
    }

    public static void HalfHull(KitRecipe r, Grown g, SettlementBuilding b, float at, float end)
    {
        var home = Of(b.household.name);
        float xc = b.wide * 0.5f;
        g.shown = GrownShown.Whole;
        var f = new HulkFurniture(r, g);
        float side = U(b.seed, 5) < 0.5f ? 1f : -1f;
        bool slung = int.TryParse(home.bed, out int hammocks);
        for (int k = 0; k < home.order.Length; k++)
        {
            char what = home.order[k];
            if (k == 2) f.Set(new Vector3(xc, 0.02f, end - 0.35f), 180f);
            else f.Set(new Vector3(xc + (k == 0 ? side : -side) * 1.74f, 0.02f, at + (k == 0 ? 3.1f : 2.2f)), (k == 0 ? side : -side) > 0f ? 270f : 90f);
            if (what == 'B' && slung)
            {
                f.Set(new Vector3(xc, 0.02f, end - 0.3f), 180f);
                f.Hammocks(hammocks, b.seed, 1.95f);
                f.Set(new Vector3(xc + side * 1.7f, 0.02f, at + 2f), side > 0f ? 270f : 90f);
                f.Chest(0f, 0.32f, b.seed);
            }
            else if (what == 'B' && home.bed == "two") f.Bed("floor", b.seed, 1.6f);
            else Piece(f, home, what, b.seed + k, 1.7f);
        }
        if (home.bed == "two")
        {
            f.Set(new Vector3(xc, 0.02f, end - 0.4f), 180f);
            f.Bed("floor", b.seed + 3, 1.6f);
        }
        if (home.table != "")
        {
            f.Set(new Vector3(xc - side * 1.7f, 0.02f, at + 4.1f), side > 0f ? 90f : 270f);
            f.Table(home.table, b.seed, 1.7f);
        }
        f.Set(new Vector3(xc, 2.55f, at + 2.4f), 0f);
        f.Hang(0.1f, 0.13f, 0.45f);
        f.Off();
        g.shown = GrownShown.Always;
    }

    public static void Works(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, float from, float to, float door)
    {
        float low = -h.stem.y, high = HulkLandingKit.Ceiling, xc = b.wide * 0.5f;
        var paint = HulkCabins.Paint("bare", 6, b.seed);
        g.within = true;
        HulkCabins.Room(g, new HullRoom { h = h, from = from, to = to, low = low, high = low + high, side = paint, stern = false });
        EndWall(g, h, to + 0.02f, low, low + high, door, 0.6f, HulkLandingKit.DoorHigh + 0.06f, paint, h.fore);
        foreach (float hand in new[] { -1f, 1f }) HulkCabins.SidePane(r, g, h, (from + to) * 0.5f, low + 1.5f, hand, 0.5f, 0.42f, OldPlank);
        g.shown = GrownShown.Whole;
        var f = new HulkFurniture(r, g);
        float far = b.deep - from - 0.08f, wall = h.Wide(to - 2.2f, low + 0.15f) - 0.28f;
        bool smoke = b.household.name == "the smokehouse";
        f.Set(new Vector3(xc - 0.3f, 0.02f, far), 180f);
        if (smoke) f.Trade("fish", b.seed);
        else f.Tar();
        f.Set(new Vector3(xc + wall, 0.02f, b.deep - to + 2.4f), 270f);
        f.Bed(smoke ? "cot" : "two", b.seed, high);
        f.Set(new Vector3(xc + 0.2f, high - 0.16f, b.deep - to + 3.6f), 0f);
        f.Hang(0.02f, 0.13f, 1f);
        f.Off();
        g.within = false;
        g.shown = GrownShown.Always;
    }

    public static readonly (float x, float foot, float up) LoftStair = (1.42f, 1.55f, 2.79f);

    public static void Loft(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, float x1, float face, float door)
    {
        const float x0 = 0.7f, top = 2.72f;
        float far = b.deep - face, head = LoftStair.foot + 0.72f * LoftStair.up, half = StairWide * 0.5f + 0.05f;
        string name = b.household.name;
        g.within = true;
        g.shown = GrownShown.Whole;
        void Inner(Vector3 a, Vector3 c, Vector3 into, float foot, int n)
        {
            var turn = Quaternion.LookRotation(into, Vector3.up);
            float wide = Vector3.Distance(a, c), high = top - foot;
            HulkShapes.Slab(g, HulkCabins.Shell, (a + c) * 0.5f + into * 0.045f + Vector3.up * (foot + high * 0.5f), new Vector3(wide + 0.02f, high, 0.02f), turn);
            int count = Mathf.Max(2, Mathf.RoundToInt(wide / 0.32f));
            for (int k = 0; k < count; k++) HulkShapes.Slab(g, U(b.seed + n, k) < 0.3f ? OldPlank : U(b.seed + n, k) < 0.4f ? HulkShapes.Fresh : Plank, Vector3.Lerp(a, c, (k + 0.5f) / count) + into * 0.07f + Vector3.up * (foot + high * 0.5f), new Vector3(wide / count - 0.01f, high, 0.03f), turn);
        }
        Vector3 P(float x, float z) => new(x, 0f, z);
        Inner(P(x0, face), P(door - 0.6f, face), Vector3.forward, 0f, 1);
        Inner(P(door - 0.6f, face), P(door + 0.6f, face), Vector3.forward, HulkLandingKit.DoorHigh + 0.1f, 2);
        Inner(P(door + 0.6f, face), P(x1, face), Vector3.forward, 0f, 3);
        Inner(P(x0, far), P(x1, far), Vector3.back, 0f, 4);
        Inner(P(x0, face), P(x0, far), Vector3.right, 0f, 5);
        Inner(P(x1, face), P(x1, far), Vector3.left, 0f, 6);
        HulkShapes.Slab(g, HulkCabins.Shell, new Vector3((x0 + x1) * 0.5f, -0.045f, b.deep * 0.5f), new Vector3(x1 - x0, 0.02f, far - face), Quaternion.identity);
        for (int k = 0; k < 9; k++) HulkShapes.Slab(g, k % 4 == 1 ? OldPlank : Plank, new Vector3((x0 + x1) * 0.5f, 0.005f, Mathf.Lerp(face, far, (k + 0.5f) / 9f)), new Vector3(x1 - x0 - 0.1f, 0.016f, (far - face) / 9f - 0.008f), Quaternion.identity);
        float h0 = Mathf.Lerp(LoftStair.foot, head, 0.17f), h1 = head + 0.06f, sx0 = LoftStair.x - half, sx1 = LoftStair.x + half;
        foreach (var (a, c, z0, z1) in new[] { (x0 - 0.1f, sx0, face - 0.1f, far + 0.1f), (sx1, x1 + 0.1f, face - 0.1f, far + 0.1f), (sx0, sx1, face - 0.1f, h0), (sx0, sx1, h1, far + 0.1f) })
            HulkShapes.Slab(g, OldPlank, new Vector3((a + c) * 0.5f, top + 0.02f, (z0 + z1) * 0.5f), new Vector3(c - a + 0.01f, 0.06f, z1 - z0 + 0.01f), Quaternion.identity);
        for (float x = sx1 + 0.4f; x < x1; x += 1.25f) HulkShapes.Slab(g, OldPlank, new Vector3(x, top - 0.09f, b.deep * 0.5f), new Vector3(0.14f, 0.16f, far - face - 0.1f), Quaternion.identity);
        HulkCabins.Companion(g, new Vector3(LoftStair.x, 0f, LoftStair.foot), new Vector3(LoftStair.x, LoftStair.up, head), StairWide);
        foreach (float z in new[] { b.deep * 0.5f - 1.2f, b.deep * 0.5f + 1.2f }) HulkCabins.Pane(r, g, new Vector3(x1 - 0.09f, 1.5f, z), Vector3.left, 0.6f, 0.5f, OldPlank);
        HulkCabins.Pane(r, g, new Vector3(2.55f, 1.5f, face + 0.09f), Vector3.forward, 0.6f, 0.5f, OldPlank);
        g.shown = GrownShown.Whole;
        var f = new HulkFurniture(r, g);
        string trade = name.Contains("sail") ? "sails" : name.Contains("net") ? "nets" : "lashings";
        f.Set(new Vector3(3.3f, 0.02f, far - 0.1f), 180f);
        f.Trade(trade, b.seed);
        f.Set(new Vector3(6.1f, 0.02f, far - 0.1f), 180f);
        f.Hearth(trade == "nets" ? "sand" : trade == "sails" ? "iron" : "brick", b.seed, top);
        f.Set(new Vector3(x1 - 0.12f, 0.02f, 2.6f), 270f);
        if (trade == "sails") f.Table("flap", b.seed, top);
        else if (trade == "nets") f.Trade("ferry", b.seed);
        else f.Shelf(0f, 0.7f, 2f, 3, b.seed);
        f.Set(new Vector3(4.4f, 0.01f, 0f), 0f);
        f.Rug(0f, 3.2f, 2f, 1.2f, b.seed);
        f.Set(new Vector3(4.6f, top - 0.1f, 3.4f), 0f);
        f.Hang(0.12f, 0.15f, 1.25f);
        f.Off();
        g.within = false;
        Under(r, g, h, b, trade, new HullHatch(h.stem.x - sx0, h.stem.x - sx1, h0 - b.deep * 0.5f, h1 - b.deep * 0.5f));
        g.shown = GrownShown.Always;
    }

    static void Under(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, string trade, HullHatch hatch)
    {
        float up = LoftStair.up, y = h.stem.y - up, end = h.length - 0.25f;
        g.shown = GrownShown.Whole;
        HulkShapes.Deck(g, h, 0.7f, end + 0.1f, _ => y, 0.3f, (k, _) => k % 4 == 1 ? OldPlank : Plank, 0.05f, 2f, false, hatch, 0.003f);
        HulkShapes.Deck(g, h, 0.7f, end + 0.1f, _ => y + 0.05f, 0.3f, (k, _) => k % 3 == 1 ? OldPlank : Plank, 0.05f, 2f, true, hatch, 0f);
        HulkShapes.Deck(g, h, 0.5f, end + 0.2f, _ => -h.draw + 0.2f, 0.34f, (k, _) => k % 2 == 0 ? OldPlank : HulkShapes.OldTar, 0f, 1.2f, true, null, 0f);
        var wall = g.Of(Plank);
        for (int j = 0; j < 8; j++)
        {
            float y0 = Mathf.Lerp(y + 0.1f, -h.draw + 0.02f, j / 8f), y1 = Mathf.Lerp(y + 0.1f, -h.draw + 0.02f, (j + 1f) / 8f), w0 = h.Wide(end, y0), w1 = h.Wide(end, y1);
            HulkShapes.Flat(j % 3 == 1 ? g.Of(OldPlank) : wall, h.On(end, y0, -w0), h.On(end, y0, w0), h.On(end, y1, w1), h.On(end, y1, -w1), h.fore);
        }
        HulkCabins.Pane(r, g, h.On(end, y - 1.35f, 0f) + h.fore * 0.05f, h.fore, 0.9f, 0.7f, OldPlank);
        for (int k = 0; k < 4; k++)
        {
            var (s, a) = (k % 2 == 0 ? hatch.s0 : hatch.s1, k / 2 == 0 ? hatch.a0 : hatch.a1);
            HulkShapes.Spar(g, h.On(s, y, a), h.On(s, y - 0.85f, a), 0.06f, 0.05f, OldPlank, 5);
        }
        foreach (float s in new[] { hatch.s0, hatch.s1 }) HulkShapes.Beam(g, Plank, h.On(s, y - 0.82f, hatch.a0), h.On(s, y - 0.82f, hatch.a1), 0.05f, 0.06f);
        var f = new HulkFurniture(r, g);
        float mid = b.deep * 0.5f, x = h.stem.x;
        g.shown = GrownShown.Whole;
        if (trade == "sails")
        {
            HulkShapes.Spread(g, 12, 6, (i, j) => new Vector3(Mathf.Lerp(3.4f, 11.6f, i / 12f), up + 0.05f + 0.05f * Mathf.Abs(Mathf.Sin(1.7f * i + 1.1f * j)), mid + (j / 3f - 1f) * Mathf.Lerp(1.5f, 1.1f, i / 12f)), (i, j) => (i / 3 + j / 2) % 4 == 1 ? HulkShapes.TanSail : (i / 3 + j / 2) % 4 == 3 ? HulkShapes.OldSail : HulkShapes.Sail, Vector3.up);
            f.Set(new Vector3(5.2f, up + 0.02f, mid + 2.35f), 180f);
            f.Stool(0f, 0f, 1);
            for (int k = 0; k < 4; k++) HulkShapes.Cask(g, new Vector3(0.6f - 0.5f * k, 0f, 0.45f), 0.9f, 0.13f, true, 90f, k % 2 == 0 ? HulkShapes.Sail : HulkShapes.TanSail);
        }
        else if (trade == "nets")
        {
            for (int k = 0; k < 3; k++) HulkShapes.Net(g, new Vector3(4f + 2.6f * k, up + 2f, mid - 1f), new Vector3(4f + 2.6f * k, up + 2f, mid + 1f), new Vector3(4.6f + 2.6f * k, up + 0.4f, mid + 1.5f), new Vector3(4.6f + 2.6f * k, up + 0.4f, mid - 1.5f), 0.15f, 0.2f);
            HulkShapes.NetHeap(g, new Vector3(3.2f, up, mid + 1.2f), 0.9f, 0.7f, 0.5f, b.seed, CityLooks.Net);
        }
        else
        {
            for (int k = 0; k < 4; k++) HulkShapes.Coil(g, new Vector3(3.6f + 1.9f * k, up + 0.02f, mid + (k % 2 == 0 ? -1.1f : 1.1f)), 0.6f, 6 + k, 0.09f);
            for (int k = 0; k < 6; k++) HulkShapes.Line(g, new Vector3(3f, up + 1.3f, mid - 0.4f + 0.16f * k), new Vector3(13.4f, up + 1.2f, mid - 0.1f + 0.05f * k), 0.2f, 0.035f, 5);
        }
        f.Off();
        f.Set(new Vector3(6.4f, h.stem.y + h.draw - 0.2f, mid), 0f);
        f.Hang(0.25f, 0.15f, 0.5f);
        f.Off();
    }

    public static void Hall(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, float at, float end)
    {
        float low = -h.stem.y, high = HulkLandingKit.Quarter - 0.13f, xc = b.wide * 0.5f;
        var paint = HulkCabins.Paint("ochre", 6, b.seed);
        g.within = true;
        HulkCabins.Room(g, new HullRoom { h = h, from = at + 0.12f, to = end, low = low, high = low + high, side = paint, bow = false, beams = 1.6f });
        EndWall(g, h, at + 0.1f, low, low + high, 0f, 0.86f, 2.3f, paint, -h.fore);
        float w = h.Wide(end, low + 1.2f) - 0.5f;
        for (int k = 0; k < 7; k++) HulkCabins.Pane(r, g, h.On(end, low + 1.42f, -w + 2f * w * (k + 0.5f) / 7f) + h.fore * 0.05f, h.fore, 2f * w / 7f - 0.24f, 1.25f, OldPlank);
        foreach (float hand in new[] { -1f, 1f }) foreach (float s in new[] { 35.6f, 38.6f, 41.6f, 44.4f }) HulkCabins.SidePane(r, g, h, s, low + 1.6f, hand, 0.7f, 0.6f, OldPlank);
        g.shown = GrownShown.Whole;
        var f = new HulkFurniture(r, g);
        float side = h.Wide(38f, low + 0.2f) - 0.28f;
        foreach (float s in new[] { -1f, 1f })
        {
            f.Set(new Vector3(xc + s * side, 0.02f, 37.2f), s > 0f ? 270f : 90f);
            f.Bench(0f, 0.24f, 5f);
            f.Bench(0f, 0.85f, 4.4f);
        }
        foreach (float x in new[] { -1.15f, 1.15f })
        {
            f.Set(new Vector3(xc + x, 0.02f, 41.4f), 0f);
            f.Table("mess", b.seed + (int)(x * 3f), high);
        }
        f.Set(new Vector3(xc, 0.02f, end - 0.1f), 180f);
        f.Bench(0f, 0.28f, 2f * w - 0.6f);
        f.Set(new Vector3(xc, 0.02f, end - 0.85f), 180f);
        f.HighSeat();
        float aft = h.Wide(44.6f, low + 0.2f) - 0.28f;
        f.Set(new Vector3(xc + aft, 0.02f, 43.6f), 270f);
        f.Hearth("brick", b.seed, high);
        f.Set(new Vector3(xc - aft, 0.02f, 43.4f), 90f);
        f.Trade("reeve", b.seed);
        f.Set(new Vector3(xc - 3f, 0.02f, at + 0.2f), 0f);
        f.Trade("bells", b.seed);
        f.Set(new Vector3(xc + 3f, 0.02f, at + 0.2f), 0f);
        f.Trade("knots", b.seed);
        f.Set(new Vector3(xc, 0.01f, 0f), 0f);
        f.Rug(0f, 36.4f, 1.8f, 3.4f, b.seed);
        f.Off();
        HulkShapes.Spar(g, new Vector3(xc, 0f, 39f), new Vector3(xc, high + 0.1f, 39f), 0.52f, 0.5f, HulkShapes.OldTar, 12);
        for (int k = 0; k < 5; k++) HulkShapes.Fender(g, new Vector3(xc, 1.1f + 0.08f * k, 39f), Vector3.up, 0.27f, 0.035f, k);
        for (int k = 0; k < 9; k++)
        {
            f.Off();
            string look = (k % 5) switch { 0 => HulkShapes.Red, 1 => CityLooks.Linen, 2 => CityLooks.Woad, 3 => HulkShapes.TanSail, _ => HulkShapes.OldSail };
            float x = xc + (k % 2 == 0 ? -3.4f : 3.4f), z = 34.8f + 0.95f * k;
            HulkShapes.Cloth(g, new Vector3(x - 0.32f, high - 0.14f, z), new Vector3(x + 0.32f, high - 0.14f, z), 0.42f, k, look);
        }
        foreach (var (x, z, size) in new[] { (-1.6f, 36f, 0.17f), (1.6f, 38.2f, 0.17f), (0f, 42.2f, 0.2f), (-2.6f, 45f, 0.15f), (2.4f, 45.6f, 0.15f) })
        {
            f.Set(new Vector3(xc + x, high - 0.18f, z), 0f);
            f.Hang(0.03f, size, 1.3f);
        }
        f.Off();
        g.within = false;
        g.shown = GrownShown.Always;
    }
}
