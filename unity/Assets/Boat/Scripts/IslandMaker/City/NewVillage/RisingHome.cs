using System;
using System.Collections.Generic;
using UnityEngine;

// A home of the new village at any moment of its raising (#1631, D8), from the home village's own parts (HomeVillageKit), so that what stands half built is what will stand whole: pegs and a cord where it is to be and its stones or its stilts; its posts dug in one by one, the newest with a stay to it; the ring laid on them; a pole under the ridge and the rafters leant on it a pair at a time; the thatch from the ridge down; the mats wall by wall; the door hung last. The sticks it is made of lie beside it and the heap goes down as they go up (Left). In the recipe's own frame the home's middle is the zero, x across its front and z out of its door, y up from its floor. Made in Steps, so it changes a stick at a time and is the same on every machine. Better says how well it is made: the first is small and plain, the last better than what was lost.
public static class RisingHome
{
    public const int Steps = 72;
    public const float Whole = 1f, Dug = 0.35f, StiltsBy = 0.5f, FrameRing = 0.3f, ThatchTo = 0.9f, MatsTo = 0.985f, SeatUp = 0.62f, SticksOut = 1.7f;
    public const int SticksATimber = 9, Stays = 3, Pegs = 12;

    public static readonly Color Trodden = KitMesh.ColourOf(CityLooks.EarthFloor);

    static readonly RisingSettings Told = RisingSettings.Default;

    public static readonly HomeStyle Style = Aged(0f);

    public static HomeStyle Aged(float days) => new()
    {
        band = t => t is HomeTrade.Elders or HomeTrade.Grower ? null : HomeVillageKit.BandOf(t),
        curtain = t => t is HomeTrade.Weaver or HomeTrade.Grower ? CityLooks.Saffron : CityLooks.Indigo,
        age = h => NewHomeLife.RoofAge(days, h.index),
        soot = h => h.HasHearth ? NewHomeLife.Soot(days) : 0.4f * NewHomeLife.Soot(days),
        inside = HomeInsides.Lay,
    };

    public static int StepOf(RisingThing t) => t == null || !t.Begun ? -1 : t.Whole ? Steps : t.stage == RisingStage.Timber ? 0 : 1 + Mathf.Min(Steps - 2, Mathf.FloorToInt(t.share * (Steps - 1)));

    public static float ShareOf(int step) => step >= Steps ? Whole : Mathf.Max(0f, (step - 1f) / (Steps - 1f));

    static float Part(float share, float from, float to) => Mathf.Clamp01((share - from) / (to - from));

    static float U(int seed, int k, int salt) => HomeParts.U(seed, k, salt);

    public static KitRecipe Make(HomeVillagePlan plan, HomeHut h, int step, float days = 0f)
    {
        Func<Vector2, float> under = p => plan.Ground(h.World(p)) - h.floor;
        var r = new KitRecipe("plain", "a home rising", BuildingRole.House, step < Steps, 0f, 0f, h.index) { floor = 0f };
        if (h.form == HomeForm.Shed) Shed(r, plan, h, step, under);
        else if (step >= Steps)
        {
            HomeVillageKit.HouseOf(r, plan, h, under, days > 0f ? Aged(days) : Style);
            Mossed(r, h, NewHomeLife.Moss(days), under);
            Kept(r, h);
        }
        else House(r, plan, h, ShareOf(step), step, under);
        return r;
    }

    static KitRecipe Piece(Action<KitRecipe> lay)
    {
        var c = new KitRecipe("plain", "a part", BuildingRole.House, true, 0f, 0f, 1) { floor = 0f };
        lay(c);
        return c;
    }

    static void Taken(KitRecipe into, KitRecipe from, Func<int, KitSolid, bool> solid, Func<Vector3, bool> skin, Func<KitSolid, bool> within = null)
    {
        int first = into.parts.Count;
        into.parts.AddRange(from.parts);
        into.partLooks.AddRange(from.partLooks);
        for (int k = 0; k < from.near.Count; k++)
            if (solid(k, from.near[k])) into.near.Add(from.near[k].Moved(Quaternion.identity, Vector3.zero, from.near[k].part + first));
        if (within != null)
            foreach (var s in from.within)
                if (within(s)) into.within.Add(s.Moved(Quaternion.identity, Vector3.zero, s.part + first));
        if (skin == null) return;
        foreach (var g in from.grown)
        {
            var kept = into.grown.Find(o => o.look == g.look && o.shown == g.shown && o.within == g.within);
            if (kept == null) into.grown.Add(kept = new GrownSkin(g.look, g.shown, g.within));
            var at = new Dictionary<int, int>();
            int Of(int v)
            {
                if (at.TryGetValue(v, out int known)) return known;
                int n = kept.vertices.Count;
                kept.vertices.Add(g.vertices[v]);
                kept.normals.Add(g.normals[v]);
                if (g.uvs.Count > 0) GrownSkin.Lay(kept.uvs, n, g.UvOf(v));
                return at[v] = n;
            }
            for (int t = 0; t < g.triangles.Count; t += 3)
            {
                int a = g.triangles[t], b = g.triangles[t + 1], c = g.triangles[t + 2];
                if (!skin((g.vertices[a] + g.vertices[b] + g.vertices[c]) / 3f)) continue;
                kept.triangles.Add(Of(a));
                kept.triangles.Add(Of(b));
                kept.triangles.Add(Of(c));
            }
            if (kept.triangles.Count == 0) into.grown.Remove(kept);
        }
    }

    static float Round(Vector3 p) => Mathf.Repeat(Mathf.Atan2(p.x, p.z) / (2f * Mathf.PI), 1f);

    static bool Beam(KitRecipe c, KitSolid s) => s.part >= 0 && s.part < c.parts.Count && c.parts[s.part] == KitPart.Beam;

    static bool Upright(KitSolid s) => s.size.y > 1.2f && Mathf.Abs((s.turn * Vector3.up).y) > 0.97f;

    static void House(KitRecipe r, HomeVillagePlan plan, HomeHut h, float share, int step, Func<Vector2, float> under)
    {
        int seed = HomeVillageKit.SeedOf(h);
        float top = HomeVillageKit.WallTop(h), ground = Part(share, 0f, Told.groundTo), posts = Part(share, Told.groundTo, Told.postsTo), frame = Part(share, Told.postsTo, Told.frameTo), roofed = Part(share, Told.frameTo, ThatchTo), mats = Part(share, ThatchTo, MatsTo);
        var rim = HomeVillageKit.RimOf(h);
        var roof = HomeVillageKit.RoofOf(h, Style);
        bool stilts = h.raise == HomeRaise.Stilts;
        if (step > 0) Marked(r, rim, under, posts);
        if (step > 0 && !stilts) Taken(r, Piece(c => HomeVillageKit.Stones(c, h, rim, under, seed)), (_, s) => Round(s.at) <= ground, p => Round(p) <= ground);
        float up = posts;
        if (stilts)
        {
            float raised = Part(posts, 0f, StiltsBy);
            up = Part(posts, StiltsBy, 1f);
            var c = Piece(k => HomeVillageKit.Stilts(k, plan, h, rim, under, seed));
            Taken(r, c, (k, _) => k < Mathf.CeilToInt(raised * c.near.Count), p => raised >= 1f);
        }
        var wall = Piece(c => HomeWall.Lay(c, rim, 0f, top, HomeVillageKit.DoorWide, HomeVillageKit.DoorHigh, HomeVillageKit.BaysOf(h), Style.band(h.household.trade), seed));
        int ring = Mathf.Max(14, Mathf.RoundToInt(rim.length / 0.9f)), rung = wall.near.Count - ring;
        var standing = new List<KitSolid>();
        for (int k = 0; k < rung; k++)
            if (Upright(wall.near[k])) standing.Add(wall.near[k]);
        int dug = Mathf.CeilToInt(up * standing.Count - 1e-4f);
        for (int k = 0; k < dug; k++)
        {
            var s = standing[k];
            KitParts.Post(r, s.look, new Vector3(s.at.x, Mathf.Min(0f, stilts ? 0f : under(new Vector2(s.at.x, s.at.z)) - Dug), s.at.z), top + 0.05f - Mathf.Min(0f, stilts ? 0f : under(new Vector2(s.at.x, s.at.z)) - Dug), s.size.x);
            if (k < dug - Stays || frame > 0f) continue;
            var out_ = new Vector3(s.at.x, 0f, s.at.z).normalized;
            var foot = s.at + out_ * 1.25f;
            HomeParts.Bar(r, CityLooks.Drift, new Vector3(foot.x, stilts ? 0f : under(new Vector2(foot.x, foot.z)) - 0.1f, foot.z), new Vector3(s.at.x, 1.55f, s.at.z), 0.07f);
            r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(s.at.x, 1.55f, s.at.z), new Vector3(0.2f, 0.14f, 0.2f), Quaternion.identity);
        }
        if (frame > 0f)
        {
            float laid = Part(frame, 0f, FrameRing);
            Taken(r, wall, (k, s) => k >= rung ? k - rung < Mathf.CeilToInt(laid * ring) : !Upright(s) && s.look == CityLooks.Rope && s.size.y < 0.2f && s.at.y > top - 0.2f && Round(s.at) <= laid, null);
            Rafters(r, h, rim, roof, Part(frame, FrameRing, 1f), roofed > 0f);
        }
        if (roofed > 0f)
        {
            float peak = h.Round ? roof.At(0f, 1f).y : roof.eaves + roof.rise + roof.arch, cut = Mathf.Lerp(peak - 0.35f, roof.eaves - 0.8f, roofed);
            var c = Piece(k => roof.Lay(k));
            Taken(r, c, (k, s) => Beam(c, s) ? s.look != CityLooks.Drift && s.at.y > cut - 0.6f : s.at.y > cut, p => p.y > cut);
            if (roofed >= 1f) foreach (var k in c.canopies) r.canopies.Add(k);
            Bundles(r, h, under, 1f - roofed);
        }
        else if (frame > 0f) Bundles(r, h, under, frame);
        if (mats > 0f)
        {
            Taken(r, wall, (k, s) => k < rung && !Upright(s) && Round(s.at) <= mats, p => Round(p) <= mats);
            HomeVillageKit.Finial(r, roof, h.household.trade, seed);
        }
        if (frame > 0f && mats < 1f) Ladder(r, h, under);
        if (h.index == HomeVillageData.Boatwright && mats > 0f) Plank(r, h);
        Sticks(r, h, under, Left(h, step));
        r.Block(SolidShape.Box, CityLooks.Drift, new Vector3(-h.wide * 0.3f, 0f, -h.deep * 0.3f), new Vector3(h.wide * 0.3f, Mathf.Max(0.3f, top * Mathf.Max(posts, frame)), h.deep * 0.3f));
        if (roofed > 0.5f) r.Block(h.Round ? SolidShape.Cone : SolidShape.Prism, CityLooks.HomeStraw, new Vector3(-h.wide * 0.5f - 0.9f, roof.eaves, -h.deep * 0.5f - 0.9f), new Vector3(h.wide * 0.5f + 0.9f, roof.eaves + roof.rise, h.deep * 0.5f + 0.9f));
    }

    static void Marked(KitRecipe r, HomeRim rim, Func<Vector2, float> under, float posts)
    {
        if (posts >= 0.6f) return;
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        Vector3 At(int k)
        {
            var p = rim.At(rim.length * k / Pegs, 0f, 0.62f);
            return new Vector3(p.x, under(new Vector2(p.x, p.z)), p.z);
        }
        for (int k = 0; k < Pegs; k++)
        {
            Vector3 a = At(k), b = At((k + 1) % Pegs);
            HomeParts.Bar(r, CityLooks.Drift, a - Vector3.up * 0.2f, a + Vector3.up * 0.34f, 0.055f);
            HomeParts.Bar(r, CityLooks.Rope, a + Vector3.up * 0.26f, b + Vector3.up * 0.26f, 0.02f, SolidShape.Box);
        }
    }

    public static int RaftersOf(HomeRim rim) => Mathf.Max(10, Mathf.RoundToInt(rim.length / 0.95f));

    static void Rafters(KitRecipe r, HomeHut h, HomeRim rim, HomeRoof roof, float share, bool thatching)
    {
        int n = RaftersOf(rim), half = n / 2, up = thatching ? n : Mathf.CeilToInt(share * n - 1e-4f);
        if (!thatching)
        {
            float peak = roof.At(0f, 0.97f).y - 0.12f, reach = rim.lx * 0.62f;
            r.Begin(KitPart.Post, CityLooks.TreeBark);
            foreach (float s in rim.lx > 0.6f ? new[] { -1f, 1f } : new[] { 0f }) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(s * reach, h.raise == HomeRaise.Stilts ? 0f : -Dug, 0f), new Vector3(s * reach, peak, 0f), 0.15f);
            if (rim.lx > 0.6f) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(-rim.lx * 0.95f, peak, 0f), new Vector3(rim.lx * 0.95f, peak, 0f), 0.13f);
        }
        r.Begin(KitPart.Beam, CityLooks.Drift);
        for (int i = 0; i < up; i++)
        {
            int k = i / 2 + (i % 2 == 0 ? 0 : half);
            if (n % 2 == 1 && i == n - 1) k = n - 1;
            float run = rim.length * k / n;
            var was = roof.At(run, 0.05f, -0.16f);
            foreach (float v in new[] { 0.28f, 0.52f, 0.76f, 0.97f })
            {
                var next = roof.At(run, v, -0.16f);
                HomeParts.Bar(r, CityLooks.Drift, was, next, 0.075f);
                was = next;
            }
        }
        if (!thatching && share < 1f) return;
        for (int k = 0; k < n; k++) HomeParts.Bar(r, CityLooks.DarkWood, roof.At(rim.length * k / n, 0.42f, -0.22f), roof.At(rim.length * (k + 1) / n, 0.42f, -0.22f), 0.055f);
    }

    public static List<(Vector3 at, float facing)> OnTheRafters(HomeHut h)
    {
        var rim = HomeVillageKit.RimOf(h);
        var roof = HomeVillageKit.RoofOf(h, Style);
        var seats = new List<(Vector3, float)>();
        int n = RaftersOf(rim);
        foreach (float share in new[] { 0.13f, 0.4f, 0.71f })
        {
            float run = rim.length * Mathf.RoundToInt(share * n) / n;
            Vector3 at = roof.At(run, SeatUp, 0.02f), out_ = roof.At(run, 0.2f) - at;
            seats.Add((at, Mathf.Atan2(out_.x, out_.z) * Mathf.Rad2Deg));
        }
        return seats;
    }

    public static (Vector3 foot, Vector3 head) LadderOf(HomeHut h, Func<Vector2, float> under)
    {
        float side = h.wide * 0.5f, z = h.deep * 0.12f, eaves = HomeVillageKit.RoofOf(h, Style).eaves;
        return (new Vector3(side + 1.75f, under(new Vector2(side + 1.75f, z)) - 0.05f, z), new Vector3(side + 0.55f, eaves + 0.55f, z));
    }

    static void Ladder(KitRecipe r, HomeHut h, Func<Vector2, float> under)
    {
        var (foot, head) = LadderOf(h, under);
        r.Begin(KitPart.Stair, CityLooks.Drift);
        foreach (float s in new[] { -0.24f, 0.24f }) HomeParts.Bar(r, CityLooks.Drift, foot + Vector3.forward * s, head + Vector3.forward * s, 0.075f);
        int rungs = Mathf.Max(4, Mathf.RoundToInt((head - foot).magnitude / 0.34f));
        for (int k = 1; k < rungs; k++)
        {
            var at = Vector3.Lerp(foot, head, (float)k / rungs);
            HomeParts.Bar(r, CityLooks.TreeBark, at - Vector3.forward * 0.31f, at + Vector3.forward * 0.31f, 0.05f);
        }
    }

    static void Bundles(KitRecipe r, HomeHut h, Func<Vector2, float> under, float share)
    {
        int n = Mathf.CeilToInt(share * 11f);
        r.Begin(KitPart.Tub, CityLooks.HomeStraw);
        for (int k = 0; k < n; k++)
        {
            int row = k < 5 ? 0 : k < 9 ? 1 : 2, i = k - (row == 0 ? 0 : row == 1 ? 5 : 9);
            float x = -h.wide * 0.5f - SticksOut - 0.2f - (i + row * 0.5f) * 0.36f, z = 0.1f * U(h.index, k, 8501), y = under(new Vector2(x, z)) + 0.17f + 0.29f * row;
            HomeParts.Bar(r, k % 4 == 1 ? CityLooks.HomeThatch : CityLooks.HomeStraw, new Vector3(x, y, z - 0.75f), new Vector3(x + 0.05f, y, z + 0.75f), 0.35f);
            r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(x, y, z), new Vector3(0.38f, 0.06f, 0.38f), Quaternion.Euler(90f, 0f, 0f));
        }
    }

    public static int TimberOf(HomeHut h) => h.form switch { HomeForm.Round => Told.roundTimber, HomeForm.Long => Told.longTimber, _ => Told.shedTimber };

    public static int Left(HomeHut h, int step)
    {
        int all = TimberOf(h) * SticksATimber;
        return Mathf.RoundToInt(all * (1f - Part(ShareOf(step), Told.groundTo, Told.frameTo)));
    }

    static void Sticks(KitRecipe r, HomeHut h, Func<Vector2, float> under, int left)
    {
        if (left > 0) Heap(r, new Vector3(h.wide * 0.5f + SticksOut + 1.1f, 0f, -h.deep * 0.3f), left, under, h.index, 2.7f);
    }

    public static void Heap(KitRecipe r, Vector3 at, int sticks, Func<Vector2, float> under, int seed, float lng)
    {
        r.Begin(KitPart.Beam, CityLooks.TreeBark);
        int wide = 7, k = 0;
        for (int row = 0; k < sticks; row++)
            for (int i = 0; i < wide - row && k < sticks; i++, k++)
            {
                float x = at.x + (i + row * 0.5f - (wide - 1) * 0.5f) * 0.19f, off = 0.22f * (U(seed, k, 8503) - 0.5f), half = lng * (0.44f + 0.1f * U(seed, k, 8505));
                Vector3 a = new(x, 0f, at.z - half + off), b = new(x + 0.05f * (U(seed, k, 8507) - 0.5f), 0f, at.z + half + off);
                a.y = under(new Vector2(at.x, a.z)) + 0.1f + 0.165f * row;
                b.y = under(new Vector2(at.x, b.z)) + 0.1f + 0.165f * row;
                HomeParts.Bar(r, k % 5 == 2 ? CityLooks.Drift : CityLooks.TreeBark, a, b, 0.15f + 0.05f * U(seed, k, 8509));
                if (k % 3 == 0) r.Add(SolidShape.Round, CityLooks.HomeStraw, b, new Vector3(0.15f, 0.03f, 0.15f), Quaternion.Euler(90f, 0f, 0f));
            }
    }

    static void Kept(KitRecipe r, HomeHut h)
    {
        if (h.index == HomeVillageData.Boatwright) Plank(r, h);
        if (h.index != HomeVillageData.Elders) return;
        r.Add(SolidShape.Dome, CityLooks.Coral, new Vector3(0.82f, 0.02f, h.deep * 0.5f + 0.16f), new Vector3(0.13f, 0.08f, 0.17f), Quaternion.Euler(0f, 34f, 0f));
    }

    public const float ShadedFrom = 35f;

    static void Mossed(KitRecipe r, HomeHut h, float much, Func<Vector2, float> under)
    {
        if (much <= 0f || h.raise == HomeRaise.Stilts) return;
        int n = Mathf.RoundToInt(much * 26f);
        r.Begin(KitPart.Footing, CityLooks.LeafDeep);
        for (int k = 0; k < n; k++)
        {
            var way = HomeParts.Way(ShadedFrom - h.doorTo + 150f * (U(h.index, k, 8511) - 0.5f));
            float out_ = Mathf.Max(h.wide, h.deep) * 0.5f + 0.34f + 0.16f * U(h.index, k, 8513), wide = 0.12f + 0.16f * U(h.index, k, 8515);
            var p = way * out_;
            float low = under(new Vector2(p.x, p.z));
            r.Add(SolidShape.Dome, k % 4 == 0 ? CityLooks.Leaf : CityLooks.LeafDeep, new Vector3(p.x, Mathf.Lerp(low + 0.1f, 0f, U(h.index, k, 8517)), p.z), new Vector3(wide, 0.05f, wide), Quaternion.Euler(20f * way.z, 0f, -20f * way.x));
        }
    }

    static void Plank(KitRecipe r, HomeHut h)
    {
        float z = h.deep * 0.5f + 0.13f, y = HomeVillageKit.DoorHigh + 0.11f;
        r.Begin(KitPart.Plank, CityLooks.ShipOak);
        r.Add(SolidShape.Box, CityLooks.ShipOak, new Vector3(0.12f, y, z), new Vector3(2.7f, 0.27f, 0.07f), Quaternion.Euler(0f, 0f, 1.6f));
        r.Add(SolidShape.Box, CityLooks.ShipTar, new Vector3(0.12f, y - 0.09f, z + 0.005f), new Vector3(2.72f, 0.07f, 0.07f), Quaternion.Euler(0f, 0f, 1.6f));
        for (int k = 0; k < 4; k++) r.Add(SolidShape.Dome, CityLooks.DarkWood, new Vector3(-1.05f + 0.78f * k, y + 0.02f * k, z + 0.035f), new Vector3(0.05f, 0.03f, 0.05f), Quaternion.Euler(90f, 0f, 0f));
    }

    static void Shed(KitRecipe r, HomeVillagePlan plan, HomeHut h, int step, Func<Vector2, float> under)
    {
        var c = Piece(k => HomeVillageKit.ShedOf(k, plan, h, under));
        foreach (var b in c.block) if (step >= Steps) r.block.Add(b);
        if (step >= Steps)
        {
            Taken(r, c, (_, _) => true, _ => true, _ => true);
            r.canopies.AddRange(c.canopies);
            return;
        }
        float share = ShareOf(step), posts = Part(share, 0f, Told.postsTo), frame = Part(share, Told.postsTo, Told.frameTo), roofed = Part(share, Told.frameTo, 1f), peak = 0f;
        foreach (var g in c.grown) foreach (var v in g.vertices) peak = Mathf.Max(peak, v.y);
        float eaves = HomeVillage.ShedEaves(h) - h.floor, cut = Mathf.Lerp(peak, eaves - 0.6f, roofed);
        int all = c.near.FindAll(Upright).Count, n = 0, beams = c.near.FindAll(s => Beam(c, s) && !Upright(s)).Count, m = 0;
        Taken(r, c, (_, s) =>
        {
            if (Upright(s)) return n++ < Mathf.CeilToInt(posts * all);
            if (Beam(c, s)) return m++ < Mathf.CeilToInt(frame * beams);
            return roofed > 0f && s.at.y > cut;
        }, p => roofed > 0f && p.y > cut);
        Sticks(r, h, under, Left(h, step));
        if (frame > 0f) Bundles(r, h, under, roofed > 0f ? 1f - roofed : frame);
    }
}
