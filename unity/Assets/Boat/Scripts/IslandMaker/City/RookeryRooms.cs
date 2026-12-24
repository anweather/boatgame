using System;
using System.Collections.Generic;
using UnityEngine;

// The insides of the rookery landing's homes and shops: a vaulted room cut in the rock, its upper room reached by a stone stair along one wall, and what stands in them by who lives there (each household's own list, its pieces set along the back wall, the side walls and the hooks by one rule that keeps the middle and the doorway clear), all of the guide's own stuff: shelf beds under feather quilts, ledge seats, hearths behind a wind wall, slabs on a rock pillar, niches, and each trade's own things.
public sealed class RoomForm
{
    public float x0, x1, z0, z1, y, high;
    public bool stairLeft, stair, open;
    public FrontForm front;

    public float Front(float x, float up) => front == null ? z0 : Mathf.Max(z0, front.Z(x, y + up) + front.thick + 0.03f);

    public (float from, float to) Across(float z)
    {
        float from = x0, to = x1;
        while (from < Middle && Front(from, 0f) > z) from += 0.05f;
        while (to > Middle && Front(to, 0f) > z) to -= 0.05f;
        return (from, to);
    }

    public float Middle => (x0 + x1) * 0.5f;
}

public static class RookeryRooms
{
    const string Black = RookeryParts.Black, Deep = RookeryParts.Deep, Bare = RookeryParts.Bare, White = RookeryParts.White, Streak = RookeryParts.Streak, Scrub = RookeryParts.Scrub, Straw = RookeryParts.Straw, Feather = RookeryParts.Feather, Yolk = RookeryParts.Yolk;
    public const float StairWide = 0.82f, StairRun = 2.9f, HeadLanding = 1f, OverFoot = 0.5f, HeadPassage = 0.75f, Deepest = 0.95f, StairTread = StairRun / StairSteps;
    public const int StairSteps = 14;

    public static float StairFoot(RoomForm f) => StairHead(f) - StairRun;

    public static float StairHead(RoomForm f) => f.z1 - HeadLanding;

    static float U(int k, int n, int salt) => RookeryParts.U(k, n, salt);

    public static readonly Dictionary<string, (string down, string up, string hooks)> Households = new()
    {
        ["the old gutter's house"] = ("bed hearth fishtub|table barrel", "", "fish knives"),
        ["the salter's house"] = ("hearth table|saltbox barrel barrel", "bed niche|chest seat", "fish fish"),
        ["the bait girl's house"] = ("bed pots hearth|fishtub stool", "", "nets coil"),
        ["the net mender's house"] = ("hearth table seat|netloom spools", "bed cot|chest", "nets nets"),
        ["the digger's house"] = ("bed sacks|spades hearth", "", "coat"),
        ["the basket weaver's house"] = ("withies hearth table|withies stool baskets", "bed bed|baskets", "baskets"),
        ["the sweeper's house"] = ("bed hearth|brooms stool", "", "coat brooms"),
        ["the climber's house"] = ("coils hearth seat|coils chest", "bed niche|rug", "coil coil"),
        ["the rope walker's house"] = ("ropewalk hearth|bed coils", "", "coil coil"),
        ["the egg counter's house"] = ("eggs eggs tally|table stool eggs", "bed cot|chest niche", "baskets"),
        ["the oil woman's house"] = ("jars hearth jars|bed stool", "", "birds lamp"),
        ["the harbour watcher's house"] = ("bed hearth|seat horn", "", "coat lamp"),
        ["the pilot's house"] = ("chart table hearth|chest seat", "bed niche|seat chest", "coil lamp"),
        ["the grandmother's house"] = ("hearth seat seat|table cradle", "bed bed|cot cot", "quilt birds"),
        ["the young couple's house"] = ("bed cradle|hearth table", "", "quilt"),
        ["the seven sisters' house"] = ("bed bed|bed hearth", "bed bed|bed bed", "coat quilt"),
        ["the quilter's house"] = ("quiltframe hearth|bed feathers", "", "quilt quilt"),
        ["the first egg-taker's house"] = ("hearth eggs table|coils chest", "bed cot|cradle seat", "coil baskets"),
        ["the skua watcher's house"] = ("cot cot|hearth slings", "", "slings coat"),
        ["the guano master's house"] = ("chart table seat|scales chest seat", "bed rug niche|chest seat", "quilt lamp"),
        ["the elder's house"] = ("seat seat seat|hearth tally", "", "lamp quilt"),
        ["the widow's hut"] = ("bed hearth", "", "birds"),
        ["the inn"] = ("hearth table table seat|casks casks table|table seat", "bed bed bed|bed bed", "birds lamp"),
        ["egg seller"] = ("eggs eggs eggs|tally stool eggs|baskets", "", "baskets"),
        ["feather seller"] = ("feathers quiltframe|feathers feathers|stool", "", "quilt quilt"),
        ["guano trader"] = ("sacks sacks scales|sacks tally|sacks", "", "coat"),
        ["fishmonger"] = ("fishtub table fishtub|fishtub stool|barrel", "", "fish fish"),
        ["lift"] = ("drum drum|stool coils", "", "coil lamp"),
    };

    public static void Cut(KitRecipe r, Grown g, RoomForm f, int seed)
    {
        g.within = true;
        const int around = 15;
        int along = Mathf.Max(4, Mathf.RoundToInt((f.z1 - f.z0) / 0.55f));
        float wide = f.x1 - f.x0, spring = f.high * 0.62f;
        Vector3 P(int i, int j)
        {
            float t = i / (float)around, rough = 0.13f * U(seed + i * 3, j, 9401);
            Vector2 q, out_;
            if (t < 0.25f) (q, out_) = (new Vector2(f.x0, spring * t / 0.25f), new Vector2(-1f, 0f));
            else if (t > 0.75f) (q, out_) = (new Vector2(f.x1, spring * (1f - t) / 0.25f), new Vector2(1f, 0f));
            else
            {
                float a = Mathf.PI * (1f - (t - 0.25f) / 0.5f);
                out_ = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                q = new Vector2(f.Middle + wide * 0.5f * Mathf.Sign(out_.x) * Mathf.Pow(Mathf.Abs(out_.x), 0.55f), spring + (f.high - spring) * Mathf.Pow(Mathf.Max(0f, out_.y), 0.7f));
            }
            q += out_ * rough;
            return new Vector3(q.x, f.y + q.y, Mathf.Lerp(f.Front(q.x, q.y), f.z1, j / (float)along));
        }
        string Of(int i, int j) => U(seed + i, j / 2, 9402) < 0.55f ? Bare : U(seed + i, j / 2, 9402) < 0.86f ? Streak : White;
        for (int i = 0; i < around; i++)
            for (int j = 0; j < along; j++)
            {
                if (f.open && (i + 0.5f) / around > 0.25f && (i + 0.5f) / around < 0.75f) continue;
                g.Facet(P(i, j), P(i + 1, j), P(i + 1, j + 1), Of(i, j));
                g.Facet(P(i, j), P(i + 1, j + 1), P(i, j + 1), Of(i, j));
            }
        const int across = 6;
        Vector3 B(int i, int k) => k == 0 ? P(i, along) : k == across ? P(around - i, along) : Vector3.Lerp(P(i, along), P(around - i, along), k / (float)across) + Vector3.forward * (0.16f * U(seed + i, k, 9403));
        for (int i = 0; i < around / 2; i++)
            for (int k = 0; k < across; k++)
            {
                string look = U(seed + i / 2, k + 50, 9404) < 0.6f ? Bare : U(seed + i / 2, k + 50, 9404) < 0.85f ? Streak : White;
                g.Facet(B(i, k), B(i + 1, k), B(i + 1, k + 1), look);
                g.Facet(B(i, k), B(i + 1, k + 1), B(i, k + 1), look);
            }
        g.within = false;
    }

    public static void Floored(KitRecipe r, RoomForm f, string look, float thick, float holeX0 = 0f, float holeX1 = 0f, float holeZ0 = 0f, float holeZ1 = 0f)
    {
        r.Within = true;
        r.Begin(KitPart.Floor, look);
        void Slab(float a, float b, float c, float d)
        {
            if (b - a < 0.02f || d - c < 0.02f) return;
            int parts = c > f.z0 + 0.01f || f.front == null ? 1 : Mathf.Max(1, Mathf.CeilToInt((b - a) / 0.45f));
            for (int k = 0; k < parts; k++)
            {
                float from = Mathf.Lerp(a, b, k / (float)parts), to = Mathf.Lerp(a, b, (k + 1f) / parts), near = Mathf.Max(c, Mathf.Max(f.Front(from, 0f), f.Front(to, 0f)));
                if (c > f.z0 + 0.01f) near = c;
                if (d - near > 0.02f) r.Box(look, new Vector3(from, f.y - (f.y < 1f ? 0.2f : thick), near), new Vector3(to, f.y + (f.y < 1f ? RookeryParts.FloorTop : 0f), d));
            }
        }
        if (holeX1 <= holeX0) Slab(f.x0 - 0.2f, f.x1 + 0.2f, f.z0, f.z1 + 0.15f);
        else
        {
            Slab(f.x0 - 0.2f, holeX0, f.z0, f.z1 + 0.15f);
            Slab(holeX1, f.x1 + 0.2f, f.z0, f.z1 + 0.15f);
            Slab(holeX0, holeX1, f.z0, holeZ0);
            Slab(holeX0, holeX1, holeZ1, f.z1 + 0.15f);
        }
        r.Within = false;
    }

    public static void Stair(KitRecipe r, Grown g, RoomForm f, float rise, int seed)
    {
        r.Within = true;
        g.within = true;
        r.Begin(KitPart.Stair, Black);
        int steps = Mathf.RoundToInt(rise / 0.2f);
        float x0 = f.stairLeft ? f.x0 - 0.15f : f.x1 - StairWide, x1 = f.stairLeft ? f.x0 + StairWide : f.x1 + 0.15f, foot = StairFoot(f), head = StairHead(f), run = StairRun / steps, inner = f.stairLeft ? x1 : x0, wall = f.stairLeft ? f.x0 : f.x1;
        for (int k = 0; k < steps; k++) r.Box(k % 2 == 0 ? Black : Deep, new Vector3(x0, Mathf.Max(0f, f.y + rise * (k + 1) / steps - 0.42f), foot + run * k), new Vector3(x1, f.y + rise * (k + 1) / steps, foot + run * (k + 1)));
        const float hand = 0.95f;
        float held = foot + run * 1.5f, open = foot + OverFoot, top = f.y + rise;
        RookeryParts.Pole(g, new Vector3(inner, f.y + rise * 2f / steps + hand, held), new Vector3(inner, top + hand, head), 0.035f, seed);
        RookeryParts.Pole(g, new Vector3(inner, f.y, held), new Vector3(inner, f.y + rise * 2f / steps + hand + 0.08f, held), 0.05f, seed + 1);
        foreach (float z in new[] { open, Mathf.Lerp(open, head, 0.5f), head }) RookeryParts.Pole(g, new Vector3(inner, top, z), new Vector3(inner, top + hand + 0.05f, z), 0.04f, seed + (int)(z * 5f));
        RookeryParts.Pole(g, new Vector3(inner, top + hand, open), new Vector3(inner, top + hand, head), 0.035f, seed + 3);
        RookeryParts.Pole(g, new Vector3(inner, top + hand, open), new Vector3(wall, top + hand, open), 0.035f, seed + 4);
        r.Begin(KitPart.Beam, Scrub);
        r.Within = false;
        g.within = false;
    }

    public static void Furnish(KitRecipe r, Grown g, RoomForm f, string list, string hooks, int seed)
    {
        r.Within = true;
        int n = 0;
        var walls = list.Split('|');
        float landing = f.stair && f.y > 0f ? StairWide + HeadPassage : 0f, backFrom = f.x0 + 0.05f + (f.stairLeft ? landing : 0f), backTo = f.x1 - 0.05f - (f.stairLeft ? 0f : landing);
        float gap = Pack(walls[0], backTo - backFrom);
        float x = backFrom;
        foreach (var what in walls[0].Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var piece = Piece(what, seed + n++);
            if (x + piece.frontage > backTo + 0.05f) continue;
            r.Place(piece, x + piece.frontage * 0.5f, f.z1 - 0.02f - piece.depth * 0.5f, 0f, f.y + RookeryParts.FloorTop);
            x += piece.frontage + gap;
        }
        for (int w = 1; w < walls.Length; w++)
        {
            bool left = w == 1 ? !f.stairLeft : f.stairLeft;
            if (f.stair && left == f.stairLeft) continue;
            float z = f.z1 - 1.08f;
            foreach (var what in walls[w].Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var piece = Piece(what, seed + n++);
                if (z - piece.frontage < f.z0 + 1.2f) continue;
                r.Place(piece, left ? f.x0 + piece.depth * 0.5f : f.x1 - piece.depth * 0.5f, z - piece.frontage * 0.5f, left ? -90f : 90f, f.y + RookeryParts.FloorTop);
                z -= piece.frontage + 0.12f;
            }
            for (int m = 0; z - 0.9f > f.z0 + 1.2f && m < 3; m++)
            {
                var more = Piece(Fill[(int)(Fill.Length * U(seed, m + 10 * w, 9441))], seed + 60 + m);
                if (z - more.frontage < f.z0 + 1.1f) continue;
                r.Place(more, left ? f.x0 + more.depth * 0.5f : f.x1 - more.depth * 0.5f, z - more.frontage * 0.5f, left ? -90f : 90f, f.y + RookeryParts.FloorTop);
                z -= more.frontage + 0.15f;
            }
        }
        int k = 0;
        foreach (var what in hooks.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var piece = Hook(what, seed + n++);
            float at = Mathf.Lerp(backFrom + 0.6f, backTo - 0.6f, hooks.Contains(' ') ? k : 0.5f);
            r.Place(piece, at, f.z1 - 0.12f, 0f, f.y);
            k++;
        }
        r.Within = false;
    }

    static readonly string[] Fill = { "stool", "pots", "chest", "barrel", "niche", "baskets", "seat", "withies" };

    public static void Mat(KitRecipe r, RoomForm f, Standing standing, int seed)
    {
        r.Within = true;
        r.Begin(KitPart.Floor, Straw);
        float x = f.Middle, z = Mathf.Lerp(f.z0, f.z1, 0.52f), wide = 0.8f + 0.25f * U(seed, 1, 9442), deep = 0.6f + 0.2f * U(seed, 2, 9442);
        if (standing == Standing.High) Quilted(r, x - wide, x + wide, z - deep, z + deep, f.y + RookeryParts.FloorTop + 0.022f, seed);
        else
            for (int k = 0; k < 7; k++) r.Box(k % 2 == 0 ? CityLooks.OldPlait : seed % 2 == 0 ? Straw : CityLooks.Plait, new Vector3(Mathf.Lerp(x - wide, x + wide, k / 7f), 0f, z - deep - 0.05f * U(seed, k, 9443)), new Vector3(Mathf.Lerp(x - wide, x + wide, (k + 1f) / 7f) - 0.01f, f.y + RookeryParts.FloorTop + 0.02f, z + deep + 0.05f * U(seed, k, 9444)));
        r.Within = false;
    }

    public static void InnTables(KitRecipe r, RoomForm f, int seed)
    {
        r.Within = true;
        foreach (float s in new[] { -1f, 1f })
        {
            float x = f.Middle + s * 2.35f, z = Mathf.Lerp(f.z0, f.z1, 0.45f);
            r.Place(Piece("table", seed + (int)s), x, z, 90f, RookeryParts.FloorTop);
            foreach (var (a, b) in new[] { (0.75f, 0.35f), (-0.75f, -0.3f), (0.72f, -0.45f), (-0.7f, 0.5f) }) r.Place(Piece("stool", seed + 3), x + a, z + b, 30f, RookeryParts.FloorTop);
        }
        r.Within = false;
    }

    public static void Nave(KitRecipe r, Grown g, RoomForm f, int seed)
    {
        r.Within = true;
        g.within = true;
        foreach (float s in new[] { -1f, 1f })
            for (int k = 0; k < 3; k++)
            {
                float x = f.Middle + s * 4.6f, z = Mathf.Lerp(f.z0 + 2.2f, f.z1 - 2.6f, k / 2f);
                r.Begin(KitPart.Post, Black);
                for (int m = 0; m < 7; m++)
                {
                    float a = Mathf.PI / 3f * m, out_ = m == 6 ? 0f : 0.42f, high = m == 6 ? f.high : f.high * (0.72f + 0.22f * U(seed + k, m, 9451));
                    r.Add(SolidShape.Round, m % 2 == 0 ? Black : Deep, new Vector3(x + out_ * Mathf.Cos(a), high * 0.5f - 0.1f, z + out_ * Mathf.Sin(a)), new Vector3(0.5f, high + 0.2f, 0.5f), Quaternion.identity);
                }
                RookeryParts.OilBowl(r, g, new Vector3(x - s * 0.75f, 0f, z), 2.1f, 1.3f);
                if (k == 2) continue;
                float ahead = Mathf.Lerp(f.z0 + 2.2f, f.z1 - 2.6f, (k + 0.5f) / 2f);
                RookeryParts.Line(g, new Vector3(x, 4.9f, z), new Vector3(x, 4.9f, ahead * 2f - z), 0.12f, 0.03f);
                RookeryParts.Quilt(g, new Vector3(x, 4.75f, ahead - 0.75f), new Vector3(x, 4.75f, ahead + 0.75f), 1.9f, k == 0 ? 3 : 4);
            }
        for (int k = 0; k < 9; k++) RookeryBirds.Flying(g, new Vector3(f.Middle - 1.8f + 0.45f * k, 5.4f + 0.35f * Mathf.Sin(1.3f * k), Mathf.Lerp(f.z0 + 1.5f, f.z1 - 2f, k / 8f)), 180f, 0.75f, k);
        for (float z = f.z0 + 1f; z < f.z1 - 2.8f; z += 0.95f)
            for (int k = 0; k < 3; k++) r.Box((k + (int)(z * 1.05f)) % 2 == 0 ? Bare : Black, new Vector3(f.Middle - 1.5f + k, 0f, z), new Vector3(f.Middle - 0.53f + k, RookeryParts.FloorTop + 0.015f, z + 0.92f));
        r.Within = false;
        g.within = false;
    }

    public static void Joists(Grown g, RoomForm f, float y, int seed)
    {
        g.within = true;
        float open = StairFoot(f) + OverFoot, head = StairHead(f);
        for (float z = f.z0 + 0.5f; z < f.z1; z += 0.62f)
        {
            bool beside = z > open - 0.1f && z < head + 0.1f;
            var (west, east) = f.Across(z - 0.1f);
            float from = beside && f.stairLeft ? f.x0 + StairWide + 0.05f : west - 0.1f, to = beside && !f.stairLeft ? f.x1 - StairWide - 0.05f : east + 0.1f;
            RookeryParts.Pole(g, new Vector3(from, y - 0.07f, z), new Vector3(to, y - 0.06f, z), 0.075f, seed + (int)(z * 9f));
        }
        for (int k = 0; k < 4; k++)
        {
            var at = new Vector3(Mathf.Lerp(f.Middle - 1.1f, f.Middle + 1.1f, U(seed, k, 9445)), y - 0.13f, f.z0 + 0.5f + 0.62f * (k % 3));
            if (seed % 3 == 0) RookeryBirds.Hung(g, at, 60f * k, 0.6f);
            else if (seed % 3 == 1) RookeryParts.Basket(g, at - Vector3.up * 0.42f, 0.28f, k, null);
            else RookeryLandingKit.Fish(g, at - Vector3.up * 0.2f, 0.36f, 0f, k, true);
        }
        g.within = false;
    }

    static float Pack(string list, float room)
    {
        float sum = 0f;
        int n = 0;
        foreach (var what in list.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            float wide = Piece(what, 1).frontage;
            if (sum + wide > room) continue;
            sum += wide;
            n++;
        }
        return n < 2 ? 0.1f : Mathf.Clamp((room - sum) / (n - 1), 0.02f, 0.7f);
    }

    static KitRecipe New(string what, float wide, float deep, int seed)
    {
        var r = new KitRecipe(RookeryLandingKit.Id, what, BuildingRole.Furniture, true, wide, deep, seed);
        r.Begin(KitPart.Plank, Scrub);
        return r;
    }

    static KitRecipe Hook(string what, int seed)
    {
        var r = New("on a hook", 0.6f, 0.1f, seed);
        var g = new Grown(r);
        const float x = 0.3f, z = -0.1f, y = 1.9f;
        RookeryParts.Pole(g, new Vector3(-0.15f, y, z), new Vector3(0.75f, y + 0.02f, z), 0.028f, seed);
        switch (what)
        {
            case "fish": for (int k = 0; k < 3; k++) RookeryLandingKit.Fish(g, new Vector3(0.05f + 0.25f * k, y - 0.28f, z - 0.05f), 0.5f, 0f, k, true); break;
            case "birds": for (int k = 0; k < 3; k++) RookeryBirds.Hung(g, new Vector3(0.05f + 0.25f * k, y, z - 0.08f), 30f * k, 0.72f); break;
            case "quilt": RookeryParts.Quilt(g, new Vector3(-0.1f, y, z - 0.03f), new Vector3(0.7f, y, z - 0.03f), 0.9f, seed); break;
            case "coat": RookeryParts.Hung(g, new Vector3(0.05f, y, z - 0.05f), new Vector3(0.55f, y, z - 0.05f), 0.95f, seed % 2 == 0 ? CityLooks.Woad : CityLooks.Madder, seed); break;
            case "nets": RookeryParts.Hung(g, new Vector3(-0.1f, y, z - 0.05f), new Vector3(0.7f, y, z - 0.05f), 0.9f, CityLooks.Net, seed); break;
            case "baskets": RookeryParts.Basket(g, new Vector3(x, y - 0.62f, z - 0.2f), 0.42f, seed); break;
            case "lamp": RookeryParts.OilBowl(r, g, new Vector3(x, y - 0.35f, z - 0.15f), 0.1f, 0.9f); break;
            case "knives": for (int k = 0; k < 4; k++) r.Box(CityLooks.Slate, new Vector3(0.05f + 0.15f * k, y - 0.35f, z - 0.03f), new Vector3(0.09f + 0.15f * k, y - 0.04f, z)); break;
            case "slings": for (int k = 0; k < 3; k++) RookeryParts.Line(g, new Vector3(0.05f + 0.22f * k, y, z), new Vector3(0.19f + 0.22f * k, y, z), 0.6f, 0.014f, 7); break;
            case "brooms": for (int k = 0; k < 2; k++) RookeryParts.Pole(g, new Vector3(0.15f + 0.3f * k, y, z - 0.03f), new Vector3(0.15f + 0.3f * k, y - 0.9f, z - 0.05f), 0.02f, k); break;
            default:
                for (int k = 0; k < 3; k++) g.Tube(Loop(new Vector3(x, y - 0.32f - 0.02f * k, z - 0.05f - 0.03f * k), 0.27f + 0.02f * k), _ => 0.022f, 5, (_, _) => CityLooks.Rope, null, false);
                break;
        }
        return r;
    }

    static Vector3[] Loop(Vector3 at, float round)
    {
        var path = new Vector3[15];
        for (int k = 0; k < path.Length; k++) path[k] = at + new Vector3(0.7f * round * Mathf.Sin(2f * Mathf.PI * k / 14f), round * Mathf.Cos(2f * Mathf.PI * k / 14f), 0f);
        return path;
    }

    static KitRecipe Piece(string what, int seed)
    {
        KitRecipe r;
        Grown g;
        void Start(float wide, float deep) => g = new Grown(r = New(what, wide, deep, seed));
        void Box(string look, float x0, float x1, float y0, float y1, float z0, float z1) => r.Box(look, new Vector3(x0, y0, z0), new Vector3(x1, y1, z1));
        switch (what)
        {
            case "bed":
                Start(1.85f, 0.95f);
                Box(Black, 0f, 1.85f, 0.3f, 0.42f, 0f, 0.95f);
                foreach (float x in new[] { 0.08f, 1.52f }) Box(Deep, x, x + 0.25f, 0f, 0.3f, 0.12f, 0.9f);
                Box(Straw, 0.05f, 1.8f, 0.42f, 0.52f, 0.05f, 0.9f);
                Quilted(r, 0.42f, 1.82f, 0.02f, 0.92f, 0.62f, seed);
                Box(Feather, 0.08f, 0.38f, 0.52f, 0.66f, 0.15f, 0.8f);
                r.Rest(new Vector3(0.9f, 0.66f, 0.45f), 90f, RestPose.Lying);
                return r;
            case "cot":
                Start(1.25f, 0.7f);
                Box(Deep, 0f, 1.25f, 0.2f, 0.3f, 0f, 0.7f);
                foreach (float x in new[] { 0.05f, 1f }) Box(Black, x, x + 0.2f, 0f, 0.2f, 0.1f, 0.6f);
                Quilted(r, 0.3f, 1.2f, 0.03f, 0.66f, 0.42f, seed + 1);
                Box(Feather, 0.05f, 0.27f, 0.3f, 0.42f, 0.1f, 0.58f);
                return r;
            case "cradle":
                Start(0.95f, 0.6f);
                for (int k = 0; k < 2; k++) g.Tube(new[] { new Vector3(0.15f + 0.65f * k, 0.12f, 0f), new Vector3(0.15f + 0.65f * k, 0.03f, 0.3f), new Vector3(0.15f + 0.65f * k, 0.12f, 0.6f) }, _ => 0.03f, 5, (_, _) => Scrub);
                foreach (float z in new[] { 0.06f, 0.5f }) Box(CityLooks.OldPlait, 0.05f, 0.9f, 0.1f, 0.48f, z, z + 0.05f);
                foreach (float x in new[] { 0.03f, 0.88f }) Box(CityLooks.OldPlait, x, x + 0.05f, 0.1f, x < 0.5f ? 0.72f : 0.5f, 0.06f, 0.55f);
                Box(Feather, 0.1f, 0.86f, 0.14f, 0.36f, 0.1f, 0.5f);
                Box(Yolk, 0.4f, 0.86f, 0.36f, 0.4f, 0.1f, 0.5f);
                return r;
            case "hearth":
                Start(1.25f, 0.9f);
                Box(Black, 0.05f, 1.2f, 0f, 0.14f, 0.05f, 0.9f);
                for (int k = 0; k < 6; k++)
                {
                    float a = Mathf.PI * (0.06f + 0.88f * k / 5f);
                    for (int row = 0; row < 3; row++) r.Add(SolidShape.Box, (k + row) % 2 == 0 ? Black : Deep, new Vector3(0.62f + 0.5f * Mathf.Cos(a), 0.26f + 0.24f * row, 0.42f + 0.4f * Mathf.Sin(a)), new Vector3(0.32f, 0.23f, 0.16f), Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 0f));
                }
                for (int k = 0; k < 4; k++) g.Tube(new[] { new Vector3(0.5f + 0.08f * k, 0.15f, 0.4f), new Vector3(0.48f + 0.09f * k, 0.32f, 0.42f), new Vector3(0.52f + 0.06f * k, 0.42f + 0.08f * (k % 2), 0.4f) }, t => 0.075f * (1f - 0.9f * t), 5, (_, _) => k % 2 == 0 ? CityLooks.Ember : RookeryParts.Flame);
                g.Tube(new[] { new Vector3(0.62f, 0.62f, 0.38f), new Vector3(0.62f, 0.75f, 0.38f), new Vector3(0.62f, 0.88f, 0.38f) }, t => 0.2f - 0.05f * Mathf.Abs(2f * t - 1f), 9, (_, _) => CityLooks.Soot);
                RookeryParts.Line(g, new Vector3(0.62f, 0.85f, 0.38f), new Vector3(0.62f, 1.7f, 0.5f), 0f, 0.012f, 1);
                Box(CityLooks.Soot, 0.3f, 0.95f, 0.9f, 1.8f, 0.86f, 0.89f);
                r.Glow(SolidShape.Dome, RookeryParts.Flame, new Vector3(0.62f, 0.55f, 0.1f), Vector3.one * 0.7f, Quaternion.identity);
                return r;
            case "table":
                Start(1.3f, 0.85f);
                r.Add(SolidShape.Box, Black, new Vector3(0.65f, 0.7f, 0.42f), new Vector3(1.3f, 0.1f, 0.8f), Quaternion.Euler(0f, 1.5f, 0.8f));
                Box(Deep, 0.42f, 0.88f, 0f, 0.65f, 0.3f, 0.72f);
                g.Tube(new[] { new Vector3(0.35f, 0.75f, 0.35f), new Vector3(0.35f, 0.83f, 0.35f) }, t => 0.11f + 0.05f * t, 9, (_, _) => Scrub);
                for (int k = 0; k < 3; k++) g.Handled(HandWords.Egg, () => RookeryParts.EggAt(g, new Vector3(0.3f + 0.07f * k, 0.85f, 0.33f + 0.05f * (k % 2)), 0.05f));
                g.Handled(HandWords.Cup, () =>
                {
                    g.Tube(new[] { new Vector3(0.95f, 0.75f, 0.45f), new Vector3(0.95f, 0.86f, 0.45f), new Vector3(0.95f, 0.98f, 0.45f) }, t => 0.08f - 0.04f * t, 8, (_, _) => seed % 2 == 0 ? Black : Yolk);
                });
                RookeryLandingKit.Fish(g, new Vector3(0.65f, 0.78f, 0.22f), 0.34f, 80f, seed);
                return r;
            case "seat":
                Start(0.95f, 0.7f);
                Box(Black, 0.02f, 0.93f, 0.36f, 0.47f, 0.08f, 0.7f);
                Box(Deep, 0.3f, 0.66f, 0f, 0.36f, 0.4f, 0.7f);
                Box(seed % 3 == 0 ? Yolk : Straw, 0.12f, 0.84f, 0.47f, 0.56f, 0.12f, 0.6f);
                Box(Black, 0.05f, 0.9f, 0.6f, 1.05f, 0.64f, 0.7f);
                r.Rest(new Vector3(0.47f, 0.5f, 0.25f), 180f, RestPose.Edge);
                return r;
            case "stool":
                Start(0.5f, 0.5f);
                g.Tube(new[] { new Vector3(0.25f, 0f, 0.25f), new Vector3(0.25f, 0.2f, 0.25f), new Vector3(0.25f, 0.4f, 0.25f) }, t => 0.2f - 0.04f * Mathf.Sin(Mathf.PI * t), 9, (_, j) => j == 1 ? CityLooks.OldPlait : Scrub);
                g.Tube(new[] { new Vector3(0.25f, 0.4f, 0.25f), new Vector3(0.25f, 0.46f, 0.25f) }, _ => 0.21f, 9, (_, _) => Straw);
                return r;
            case "chest":
                Start(1f, 0.6f);
                for (int k = 0; k < 4; k++) Box(k % 2 == 0 ? CityLooks.OldPlank : CityLooks.WornPlank, 0f, 1f, 0.02f + 0.11f * k, 0.12f + 0.11f * k, 0.05f, 0.58f);
                r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(0.5f, 0.5f, 0.31f), new Vector3(1.05f, 0.07f, 0.6f), Quaternion.identity);
                foreach (float x in new[] { 0.16f, 0.78f }) Box(CityLooks.Soot, x, x + 0.06f, 0f, 0.54f, 0.03f, 0.05f);
                RookeryParts.Basket(g, new Vector3(0.5f, 0.54f, 0.32f), 0.26f, seed, Feather);
                return r;
            case "niche":
            case "eggs":
            case "jars":
            case "tally":
                Start(1.15f, 0.42f);
                foreach (float y in new[] { 0.35f, 0.85f, 1.35f }) Box(y < 0.5f ? Deep : Black, 0f, 1.15f, y - 0.07f, y, 0.02f, 0.42f);
                foreach (float x in new[] { 0f, 1.03f }) Box(Deep, x, x + 0.12f, 0f, 1.62f, 0.05f, 0.42f);
                Box(Black, -0.03f, 1.18f, 1.62f, 1.72f, 0f, 0.42f);
                foreach (float y in new[] { 0.35f, 0.85f, 1.35f })
                    for (int k = 0; k < (what == "eggs" ? 7 : 4); k++)
                    {
                        float x = Mathf.Lerp(0.2f, 0.95f, (k + 0.5f) / (what == "eggs" ? 7f : 4f));
                        if (what == "eggs")
                        {
                            g.Handled(HandWords.Egg, () => RookeryParts.EggAt(g, new Vector3(x, y + 0.05f, 0.14f), 0.065f, U(seed, k + (int)(y * 20f), 9411) < 0.2f ? Streak : RookeryParts.Egg));
                            RookeryParts.EggAt(g, new Vector3(x + 0.04f, y + 0.05f, 0.27f), 0.065f);
                        }
                        else if (what == "jars") g.Tube(new[] { new Vector3(x, y, 0.2f), new Vector3(x, y + 0.12f, 0.2f), new Vector3(x, y + 0.22f, 0.2f), new Vector3(x, y + 0.29f, 0.2f) }, t => t < 0.6f ? 0.08f : 0.045f, 8, (_, j) => j > 2 ? Yolk : (k + seed) % 2 == 0 ? Black : CityLooks.Cob);
                        else if (what == "tally") for (int m = 0; m < 1 + (k + seed) % 4; m++) Box(m % 2 == 0 ? White : Black, x - 0.05f, x + 0.05f, y + 0.055f * m, y + 0.05f + 0.055f * m, 0.12f, 0.26f);
                        else if (k % 2 == 0) RookeryParts.Basket(g, new Vector3(x, y, 0.2f), 0.22f, k + seed, null);
                        else g.Tube(new[] { new Vector3(x, y, 0.2f), new Vector3(x, y + 0.14f, 0.2f) }, t => 0.07f + 0.03f * t, 8, (_, _) => k % 3 == 0 ? Yolk : Scrub);
                    }
                return r;
            case "baskets":
            case "feathers":
                Start(1.1f, 0.75f);
                for (int k = 0; k < 4; k++) RookeryParts.Basket(g, new Vector3(0.28f + 0.52f * (k % 2), k > 1 ? 0.42f : 0f, 0.4f + 0.06f * k), 0.48f, seed + k, what == "feathers" ? Feather : k > 1 ? null : RookeryParts.Egg);
                return r;
            case "pots":
                Start(0.9f, 0.55f);
                for (int k = 0; k < 3; k++) g.Tube(new[] { new Vector3(0.18f + 0.27f * k, 0f, 0.3f), new Vector3(0.18f + 0.27f * k, 0.2f, 0.3f), new Vector3(0.18f + 0.27f * k, 0.36f + 0.05f * k, 0.3f) }, t => 0.12f + 0.02f * Mathf.Sin(3f * t), 8, (_, j) => j > 1 ? CityLooks.Soot : CityLooks.Cob);
                return r;
            case "barrel":
            case "casks":
                Start(what == "casks" ? 1.3f : 0.66f, 0.66f);
                for (int k = 0; k < (what == "casks" ? 2 : 1); k++) g.Tube(new[] { new Vector3(0.33f + 0.64f * k, 0f, 0.33f), new Vector3(0.33f + 0.64f * k, 0.12f, 0.33f), new Vector3(0.33f + 0.64f * k, 0.4f, 0.33f), new Vector3(0.33f + 0.64f * k, 0.72f, 0.33f), new Vector3(0.33f + 0.64f * k, 0.82f, 0.33f) }, t => 0.24f + 0.07f * Mathf.Sin(Mathf.PI * t), 11, (_, j) => j is 1 or 4 ? CityLooks.Soot : CityLooks.OldPlank);
                return r;
            case "saltbox":
                Start(1.2f, 0.7f);
                foreach (float z in new[] { 0f, 0.62f }) Box(CityLooks.OldPlank, 0f, 1.2f, 0f, 0.55f, z, z + 0.07f);
                foreach (float x in new[] { 0f, 1.13f }) Box(CityLooks.OldPlank, x, x + 0.07f, 0f, 0.55f, 0.07f, 0.62f);
                Box(White, 0.07f, 1.13f, 0.05f, 0.4f, 0.07f, 0.62f);
                for (int k = 0; k < 4; k++) RookeryLandingKit.Fish(g, new Vector3(0.25f + 0.24f * k, 0.46f, 0.34f), 0.44f, 8f * k, k);
                return r;
            case "fishtub":
                Start(1.1f, 0.7f);
                Box(Black, 0f, 1.1f, 0.62f, 0.74f, 0.05f, 0.7f);
                foreach (float x in new[] { 0.08f, 0.8f }) Box(Deep, x, x + 0.24f, 0f, 0.62f, 0.15f, 0.65f);
                for (int k = 0; k < 4; k++) RookeryLandingKit.Fish(g, new Vector3(0.2f + 0.23f * k, 0.8f, 0.36f), 0.5f, 170f + 12f * k, seed + k);
                return r;
            case "netloom":
                Start(1.7f, 0.6f);
                foreach (float x in new[] { 0.06f, 1.64f }) RookeryParts.Pole(g, new Vector3(x, 0f, 0.35f), new Vector3(x, 1.75f, 0.45f), 0.045f, seed);
                RookeryParts.Pole(g, new Vector3(0f, 1.7f, 0.45f), new Vector3(1.7f, 1.7f, 0.45f), 0.04f, seed + 1);
                for (int k = 0; k <= 12; k++) g.Tube(new[] { new Vector3(0.12f + 0.12f * k, 1.7f, 0.43f), new Vector3(0.18f + 0.12f * k, 1f, 0.36f), new Vector3(0.12f + 0.12f * k, 0.25f, 0.2f) }, _ => 0.009f, 3, (_, _) => CityLooks.Net, null, false);
                for (int k = 0; k < 8; k++) RookeryParts.Line(g, new Vector3(0.12f, 1.6f - 0.18f * k, 0.42f - 0.025f * k), new Vector3(1.56f, 1.6f - 0.18f * k, 0.42f - 0.025f * k), 0.03f, 0.009f, 5, CityLooks.Net);
                return r;
            case "spools":
                Start(0.8f, 0.4f);
                for (int k = 0; k < 4; k++) g.Tube(new[] { new Vector3(0.12f + 0.19f * k, 0f, 0.2f), new Vector3(0.12f + 0.19f * k, 0.3f, 0.2f) }, _ => 0.075f, 8, (_, _) => k % 2 == 0 ? CityLooks.Rope : CityLooks.Net);
                return r;
            case "sacks":
                Start(1.2f, 0.75f);
                for (int k = 0; k < 5; k++) RookeryParts.Sack(g, new Vector3(0.25f + 0.36f * (k % 3), k > 2 ? 0.5f : 0f, 0.42f), 0.54f, seed + k, k % 2 == 0 ? CityLooks.Cloth : CityLooks.Cob);
                return r;
            case "spades":
            case "brooms":
                Start(0.8f, 0.35f);
                for (int k = 0; k < 3; k++)
                {
                    RookeryParts.Pole(g, new Vector3(0.12f + 0.25f * k, 0.3f, 0.08f), new Vector3(0.16f + 0.25f * k, 1.55f, 0.3f), 0.022f, k);
                    if (what == "spades") Box(CityLooks.Slate, 0.02f + 0.25f * k, 0.22f + 0.25f * k, 0f, 0.32f, 0.05f, 0.08f);
                    else for (int m = 0; m < 6; m++) RookeryParts.Tuft(g, new Vector3(0.05f + 0.25f * k + 0.03f * m, 0.36f, 0.08f), new Vector3(0.02f * (m - 2.5f), -0.35f, 0f), 0.03f, Straw);
                }
                return r;
            case "withies":
                Start(1.1f, 0.6f);
                for (int k = 0; k < 16; k++) RookeryParts.Pole(g, new Vector3(0.1f + 0.055f * k, 0f, 0.15f + 0.02f * (k % 5)), new Vector3(0.05f + 0.065f * k, 1.25f + 0.35f * U(seed, k, 9421), 0.45f), 0.014f, k, k % 4 == 0 ? Straw : Scrub);
                RookeryParts.Basket(g, new Vector3(0.55f, 0f, 0.12f), 0.44f, seed, null);
                return r;
            case "coils":
                Start(0.95f, 0.7f);
                for (int k = 0; k < 3; k++) g.Tube(Coiled(new Vector3(0.33f + 0.3f * (k % 2), 0.05f + (k == 2 ? 0.26f : 0f), 0.35f), 0.27f), _ => 0.032f, 5, (_, _) => k == 1 ? Straw : CityLooks.Rope);
                return r;
            case "ropewalk":
                Start(2.1f, 0.6f);
                foreach (float x in new[] { 0.1f, 2f }) RookeryParts.Pole(g, new Vector3(x, 0f, 0.35f), new Vector3(x, 1.2f, 0.35f), 0.06f, seed);
                for (int k = 0; k < 4; k++) RookeryParts.Line(g, new Vector3(0.1f, 1.1f - 0.16f * k, 0.33f), new Vector3(2f, 1.1f - 0.16f * k, 0.33f), 0.05f, 0.02f, 6, k % 2 == 0 ? CityLooks.Rope : Straw);
                g.Tube(new[] { new Vector3(2f, 0.85f, 0.2f), new Vector3(2f, 0.85f, 0.5f) }, _ => 0.2f, 10, (_, _) => CityLooks.OldPlank);
                return r;
            case "horn":
                Start(0.9f, 0.5f);
                Box(Black, 0.1f, 0.8f, 0f, 0.6f, 0.1f, 0.5f);
                g.Handled(HandWords.Horn, () =>
                {
                    g.Tube(new[] { new Vector3(0.15f, 0.7f, 0.3f), new Vector3(0.45f, 0.68f, 0.3f), new Vector3(0.75f, 0.8f, 0.3f), new Vector3(0.85f, 0.95f, 0.3f) }, t => 0.025f + 0.09f * t * t, 9, (_, j) => j > 2 ? Yolk : White);
                });
                return r;
            case "chart":
                Start(1.5f, 0.8f);
                r.Add(SolidShape.Box, Black, new Vector3(0.75f, 0.78f, 0.42f), new Vector3(1.5f, 0.08f, 0.8f), Quaternion.Euler(-9f, 0f, 0f));
                Box(Deep, 0.2f, 0.5f, 0f, 0.72f, 0.3f, 0.7f);
                Box(Deep, 1f, 1.3f, 0f, 0.72f, 0.3f, 0.7f);
                r.Add(SolidShape.Box, CityLooks.Linen, new Vector3(0.72f, 0.83f, 0.4f), new Vector3(1.05f, 0.012f, 0.58f), Quaternion.Euler(-9f, 3f, 0f));
                for (int k = 0; k < 5; k++) r.Add(SolidShape.Box, k == 2 ? Yolk : CityLooks.Slate, new Vector3(0.4f + 0.16f * k, 0.842f + 0.012f * (k % 3 - 1), 0.35f + 0.07f * (k % 3)), new Vector3(0.1f, 0.008f, 0.06f), Quaternion.Euler(-9f, 40f * k, 0f));
                return r;
            case "scales":
                Start(1f, 0.6f);
                Box(Black, 0.1f, 0.9f, 0f, 0.7f, 0.12f, 0.6f);
                RookeryParts.Pole(g, new Vector3(0.5f, 0.7f, 0.35f), new Vector3(0.5f, 1.35f, 0.35f), 0.03f, seed);
                RookeryParts.Pole(g, new Vector3(0.15f, 1.36f, 0.35f), new Vector3(0.85f, 1.28f, 0.35f), 0.022f, seed + 1);
                foreach (float x in new[] { 0.17f, 0.83f })
                {
                    RookeryParts.Line(g, new Vector3(x, 1.32f, 0.35f), new Vector3(x, 0.95f, 0.35f), 0f, 0.008f, 1);
                    g.Tube(new[] { new Vector3(x, 0.9f, 0.35f), new Vector3(x, 0.96f, 0.35f) }, t => 0.08f + 0.06f * t, 9, (_, _) => Yolk);
                }
                return r;
            case "quiltframe":
                Start(1.9f, 0.85f);
                foreach (float x in new[] { 0.06f, 1.84f }) RookeryParts.Pole(g, new Vector3(x, 0f, 0.15f), new Vector3(x, 1.35f, 0.7f), 0.045f, seed);
                Quilted(r, 0.1f, 1.8f, 0.08f, 0.78f, 0.74f, 3);
                return r;
            case "slings":
                Start(0.8f, 0.5f);
                Box(Deep, 0f, 0.8f, 0f, 0.42f, 0.1f, 0.5f);
                for (int k = 0; k < 6; k++) RookeryParts.Boulder(g, new Vector3(0.12f + 0.11f * k, 0.48f, 0.3f + 0.05f * (k % 2)), Vector3.one * 0.12f, k, k % 2 == 0 ? Black : Streak);
                return r;
            case "rug":
                Start(1.2f, 0.9f);
                Quilted(r, 0f, 1.2f, 0f, 0.9f, 0.03f, 6);
                return r;
            case "drum":
                Start(1.25f, 0.85f);
                foreach (float x in new[] { 0.02f, 1.02f }) Box(Black, x, x + 0.2f, 0f, 0.85f, 0.2f, 0.7f);
                g.Tube(new[] { new Vector3(0.1f, 0.88f, 0.45f), new Vector3(0.4f, 0.88f, 0.45f), new Vector3(0.8f, 0.88f, 0.45f), new Vector3(1.15f, 0.88f, 0.45f) }, _ => 0.2f, 10, (_, j) => j == 2 ? CityLooks.Rope : Scrub);
                for (int k = 0; k < 4; k++) RookeryParts.Pole(g, new Vector3(1.2f, 0.88f, 0.45f), new Vector3(1.2f, 0.88f + 0.42f * Mathf.Cos(1.57f * k + 0.4f), 0.45f + 0.42f * Mathf.Sin(1.57f * k + 0.4f)), 0.025f, k);
                return r;
            default: throw new ArgumentException($"the rookery's rooms have no {what}");
        }
    }

    static Vector3[] Coiled(Vector3 at, float round)
    {
        var path = new Vector3[40];
        for (int k = 0; k < path.Length; k++) path[k] = at + new Vector3(round * Mathf.Cos(0.6f * k), 0.0065f * k, round * Mathf.Sin(0.6f * k));
        return path;
    }

    static void Quilted(KitRecipe r, float x0, float x1, float z0, float z1, float y, int seed)
    {
        int n = Mathf.RoundToInt((x1 - x0) / 0.23f), m = Mathf.Max(2, Mathf.RoundToInt((z1 - z0) / 0.23f));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
            {
                string look = (seed % 5) switch
                {
                    0 => (i + j) % 2 == 0 ? Yolk : Feather, 1 => (i + j) % 3 == 0 ? CityLooks.Madder : Feather, 2 => j % 2 == 0 ? CityLooks.Linen : Feather, 3 => i % 3 == 0 ? Yolk : (i + j) % 2 == 0 ? Feather : CityLooks.Linen, _ => (i * j) % 3 == 0 ? CityLooks.Woad : Feather,
                };
                float a = Mathf.Lerp(x0, x1, i / (float)n), b = Mathf.Lerp(x0, x1, (i + 1f) / n), c = Mathf.Lerp(z0, z1, j / (float)m), d = Mathf.Lerp(z0, z1, (j + 1f) / m);
                r.Box(look, new Vector3(a + 0.0015f, y - 0.1f, c + 0.0015f), new Vector3(b - 0.0015f, y + 0.007f * U(seed + i, j, 9431), d - 0.0015f));
            }
    }
}
