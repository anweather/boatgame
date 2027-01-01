// The home island for the ashore bench (#202): the grown home raised by the game's own raising steps with its village, as today or planted (-home-planted), its eyes named by the hill path's own places, the village's buildings as the kit makes them in one colour a look, the streams as flat water, and from far off its far shape in place of the near one.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class HomeScene
{
    public static GroundPalette Palette(IslandPlan plan) => IslandPlantsStep.Home(plan) ? GroundPalette.HomePlanted : GroundPalette.For(plan.kind);

    static void Began(int seed, bool plants, bool made, out IslandPlan plan)
    {
        HomePlanted.RoostsOf = Colony.RoostsOf;
        IslandWorld.Current.PlantHome(plants);
        HomeVillageLaid.Made = made;
        HomeVillageLaid.Fill();
        plan = IslandPlan.Home(seed);
    }

    public static IslandPlan PlanOf(int seed, bool plants)
    {
        Began(seed, plants, true, out var plan);
        return plan;
    }

    public static List<Stand> Raised(int seed, bool plants, out IslandPlan plan, out RaisedIsland island) => Raised(seed, plants, true, out plan, out island);

    public static List<Stand> Raised(int seed, bool plants, bool village, out IslandPlan plan, out RaisedIsland island)
    {
        Began(seed, plants, village, out plan);
        return Raised(plan, seed, plants, out island);
    }

    static List<Stand> Raised(IslandPlan plan, int seed, bool plants, out RaisedIsland island)
    {
        island = new RaisedIsland(plan, seed);
        List<ForestTrees.Tree> trees = null;
        foreach (var step in RaisingStep.ByMake)
        {
            if (step.MakeOrder >= 40 && trees == null && !plants)
            {
                trees = plan.Grown != null ? GrownForest.Place(plan, island.heights, island.n, island.step) : ForestTrees.Place(plan);
                foreach (var t in trees) if (!ForestTrees.Low(t.kind)) island.standing.Add(new Vector2(t.foot.x, t.foot.z));
            }
            step.Make(island);
        }
        MadeWhole.Fill(island);
        var stands = Stands.Today(island);
        wood = trees;
        Trees(stands, trees ?? new List<ForestTrees.Tree>());
        return stands;
    }

    static void Trees(List<Stand> stands, List<ForestTrees.Tree> trees)
    {
        foreach (var kind in trees.GroupBy(t => (t.kind, t.roofed)))
        {
            var (one, roofed) = kind.Key;
            bool low = ForestTrees.Low(one);
            ForestShapes.Shape Of(bool whole) => roofed ? ForestShapes.Roofed(one, whole) : ForestShapes.Of(one, whole);
            var leafed = !roofed && CutLeaves.On && Stands.Sheet == LeafSheet.Forest ? ForestLeafed.Of(one) : null;
            var stand = new Stand("Forest " + one + (roofed ? " closed" : ""), (leafed ?? Of(true), one == ForestTrees.Kind.Bush ? TreeLevels.ShrubWholeTo : low ? TreeLevels.LowGrowthTo : TreeLevels.ForestWholeTo), (Of(false), low ? TreeLevels.LowGrowthTo : 1e9f)) { shadow = !low, foot = 0.75f, by = StandBy.Forest, leafed = leafed != null };
            foreach (var t in kind) stand.places.Add(ForestShapes.Placed(t, Vector2.zero));
            stands.Add(stand);
        }
    }

    public static void Write(string folder, int seed, string place, string[] asked, View view, bool plants)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        IslandPlan plan = place == "forest" ? IslandPlan.Forest(seed) : null;
        var stands = place == "forest" ? Raised(plan, seed, false, out var island) : Raised(seed, plants, out plan, out island);
        double made = clock.Elapsed.TotalSeconds;
        if (place == "home")
        {
            Village(stands, plan);
            if (island.Of<WaterfallStep.Made>().home is { } fall)
            {
                FallWritten(folder, fall);
                FallGreen(stands, fall.green);
            }
            else OldFall(folder, island.Of<WaterfallStep.Made>().shape);
        }
        Scene.Written(folder, seed, new Scene.Subject { plan = plan, island = island, stands = stands, eyes = name => StoneEyes.Is(name) ? StoneEyes.Eye(name, island) : Eye(name, plan, island), kind = place, falls = place == "forest" ? island.Of<WaterfallStep.Made>().shape : null }, asked, view, clock, made);
    }

    static ForestShapes.Shape Plain(IEnumerable<(IList<Vector3> v, IList<Vector3> n, IList<int> t, Color c)> parts)
    {
        var s = new ForestShapes.Shape();
        foreach (var (v, n, t, colour) in parts)
        {
            int from = s.verts.Count;
            var c = colour.linear;
            c.a = 0f;
            s.verts.AddRange(v);
            s.normals.AddRange(n);
            for (int i = 0; i < v.Count; i++)
            {
                s.colors.Add(c);
                s.sway.Add(Vector4.zero);
            }
            foreach (int k in t) s.tris.Add(from + k);
        }
        return s;
    }

    static void FallGreen(List<Stand> stands, CutPieces green)
    {
        if (green.triangles.Count == 0) return;
        var cut = Plain(new[] { ((IList<Vector3>)green.at, (IList<Vector3>)green.normals, (IList<int>)green.triangles, Color.white) });
        cut.cut.AddRange(green.cut);
        cut.cutSheet = CutLeaves.SheetOf(LeafSpray.FernFronds);
        var ferns = new Stand("Fall ferns", (cut, 260f)) { shadow = true, foot = 1f };
        ferns.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        stands.Add(ferns);
    }

    static void FallWritten(string folder, HomeFallShape fall)
    {
        void Piece(string name, HomeFallShape.Piece p)
        {
            var v = new List<float>(p.at.Count * 16);
            for (int i = 0; i < p.at.Count; i++)
            {
                Vector3 a = p.at[i], n = p.normal[i];
                var c = p.tint[i];
                var m = p.more[i];
                v.AddRange(name == "mist" ? new[] { a.x, a.y, a.z } : new[] { a.x, a.y, a.z, n.x, n.y, n.z });
                v.AddRange(new[] { c.r, c.g, c.b, c.a, p.uv[i].x, p.uv[i].y, m.x, m.y, m.z, m.w });
            }
            Bytes.Write(System.IO.Path.Combine(folder, $"fall-{name}.bin"), v);
            Bytes.Write(System.IO.Path.Combine(folder, $"fall-{name}-tris.bin"), p.tris);
        }
        foreach (var (name, piece) in new[] { ("sheet", fall.sheet), ("stream", fall.stream), ("mist", fall.mist), ("wall", fall.wall), ("wallfar", fall.wallFar), ("steps", fall.steps), ("bed", fall.bed) }) Piece(name, piece);
        Scene.Fall = $"{{\"foot\":[{fall.foot.x:G9},{fall.foot.y:G9},{fall.foot.z:G9}],\"sheet\":{fall.sheet.tris.Count},\"stream\":{fall.stream.tris.Count},\"mist\":{fall.mist.tris.Count},\"wall\":{fall.wall.tris.Count},\"wallfar\":{fall.wallFar.tris.Count},\"steps\":{fall.steps.tris.Count},\"bed\":{fall.bed.tris.Count}}}";
    }

    static void OldFall(string folder, FallsShape fall)
    {
        if (fall == null || fall.sheet.tris.Count == 0) return;
        foreach (var (name, p) in new[] { ("sheet", fall.sheet), ("pool", fall.pool), ("stream", fall.stream), ("mist", fall.mist) })
        {
            var normals = new Vector3[p.at.Count];
            for (int k = 0; k < p.tris.Count; k += 3)
            {
                var n = Vector3.Cross(p.at[p.tris[k + 1]] - p.at[p.tris[k]], p.at[p.tris[k + 2]] - p.at[p.tris[k]]);
                for (int i = 0; i < 3; i++) normals[p.tris[k + i]] += n;
            }
            var v = new List<float>(p.at.Count * 16);
            for (int i = 0; i < p.at.Count; i++)
            {
                Vector3 a = p.at[i], n = normals[i].normalized;
                var c = p.tint[i];
                v.AddRange(name == "mist" ? new[] { a.x, a.y, a.z } : new[] { a.x, a.y, a.z, n.x, n.y, n.z });
                v.AddRange(new[] { c.r, c.g, c.b, c.a, p.uv[i].x, p.uv[i].y, p.more[i].x, p.more[i].y, p.more[i].z, p.more[i].w });
            }
            Bytes.Write(System.IO.Path.Combine(folder, $"fall-{name}.bin"), v);
            Bytes.Write(System.IO.Path.Combine(folder, $"fall-{name}-tris.bin"), p.tris);
        }
        Scene.Fall = $"{{\"old\":true,\"foot\":[{fall.strikes.x:G9},{fall.strikes.y:G9},{fall.strikes.z:G9}],\"sheet\":{fall.sheet.tris.Count},\"pool\":{fall.pool.tris.Count},\"stream\":{fall.stream.tris.Count},\"mist\":{fall.mist.tris.Count}}}";
    }

    static void Village(List<Stand> stands, IslandPlan plan)
    {
        var laid = HomeVillageLaid.PlanOf(plan);
        HomeVillageMade.Hand(() => laid, null);
        var made = HomeVillageMade.Settlement(laid);
        var mesh = KitMesh.Made();
        foreach (var b in made.buildings)
        {
            var at = CottageDress.Corner(b);
            mesh.Add(SettlementKinds.Make(b, CottageDress.Below(b, (x, z) => laid.Ground(new Vector2(x, z)))), new Vector3(at.x, b.floor, at.y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
        }
        foreach (var (recipe, corner, turn) in made.pieces) mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
        var c = new Vector3(plan.centre.x, 0f, plan.centre.y);
        var shape = Plain(mesh.skins.Where(k => k.triangles.Count > 0 && System.Array.IndexOf(CityLooks.CutSheets, k.look) < 0).Select(k => ((IList<Vector3>)k.vertices.Select(v => v - c).ToList(), (IList<Vector3>)k.normals, (IList<int>)k.triangles, KitMesh.ColourOf(KitMesh.Outdoors(k.look)))));
        var stand = new Stand("Village", (shape, 1e9f)) { shadow = true, foot = 1f, tint = new Vector4(0f, 0f, 1f, 1f) };
        stand.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        stands.Add(stand);
        for (int sheet = 0; sheet < CityLooks.CutSheets.Length; sheet++)
            if (mesh.skins.Find(k => k.look == CityLooks.CutSheets[sheet]) is { } sprays) Sprays(stands, sprays, sheet, c);
    }

    static void Sprays(List<Stand> stands, KitMesh.Skin sprays, int sheet, Vector3 c)
    {
        var cut = Plain(new[] { ((IList<Vector3>)sprays.vertices.Select(v => v - c).ToList(), (IList<Vector3>)sprays.normals, (IList<int>)sprays.triangles, Color.white) });
        cut.cut.AddRange(sprays.uvs);
        cut.cutSheet = sheet;
        var leaves = new Stand("Village sprays", (cut, 1e9f)) { shadow = true, foot = 1f };
        leaves.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        stands.Add(leaves);
    }

    static List<ForestTrees.Tree> wood;

    static float Room(ForestTrees.Tree t, bool same) => wood.Where(o => ForestTrees.Standing(o.kind) && (!same || o.kind == t.kind)).Select(o => (o.Local - t.Local).magnitude).OrderBy(d => d).ElementAt(same ? 6 : 1);

    static (Vector3, Vector3) InTheWood(string name, Func<Vector2, float, Vector3> on)
    {
        var w = name.Split(':');
        var kind = Enum.Parse<ForestTrees.Kind>(w[1]);
        float N(int i, float given) => w.Length > i ? float.Parse(w[i], CultureInfo.InvariantCulture) : given;
        var ranked = wood.Where(t => t.kind == kind).OrderBy(t => w[0] == "one" ? -Room(t, false) : Room(t, true)).ToList();
        var tree = ranked[(int)N(4, 0f)];
        float off = N(2, 10f), a = N(3, 0f) * Mathf.Deg2Rad;
        var stood = tree.Local + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * off;
        return (on(stood, N(6, Eyes.Up)), w[0] == "under" ? on(tree.Local, N(5, 2.5f)) : on(tree.Local, tree.height * N(5, 0.45f)));
    }

    static (Vector3, Vector3) Eye(string name, IslandPlan plan, RaisedIsland island)
    {
        float H(Vector2 p) => BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, p);
        Vector3 On(Vector2 p, float up = Eyes.Up) => new(p.x, Mathf.Max(H(p), 0f) + up, p.y);
        if (name.StartsWith("one:", StringComparison.Ordinal) || name.StartsWith("stand:", StringComparison.Ordinal) || name.StartsWith("under:", StringComparison.Ordinal)) return InTheWood(name, On);
        if (name == "forestfalls")
        {
            var fall = plan.tall;
            var way = (fall.streamMouth - fall.waterfallFoot).normalized;
            var side = new Vector2(way.y, -way.x);
            var foot = fall.waterfallFoot - plan.centre;
            return (On(foot + way * 34f + side * 12f), On(foot, 4f));
        }
        if (name.Contains('>'))
        {
            var v = name.Split('>').Select(s => s.Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray()).ToArray();
            return (On(new Vector2(v[0][0], v[0][1]), v[0][2]), On(new Vector2(v[1][0], v[1][1]), v[1][2]));
        }
        var village = plan.village - plan.centre;
        var out2 = plan.villageWay;
        var dock = plan.DockHead - plan.centre;
        var top = plan.path.Top - plan.centre;
        var points = plan.path.points.Select(p => new Vector2(p.x, p.z) - plan.centre).ToList();
        (Vector3, Vector3) Walked(float metres, float ahead = 9f)
        {
            Vector2 At(float d)
            {
                for (int i = 1; i < points.Count; i++)
                {
                    float l = (points[i] - points[i - 1]).magnitude;
                    if (d <= l) return Vector2.Lerp(points[i - 1], points[i], d / l);
                    d -= l;
                }
                return points[^1] + (points[^1] - points[^2]).normalized * d;
            }
            return (On(At(metres)), On(At(metres + ahead), 1.5f));
        }
        if (name.StartsWith("path", StringComparison.Ordinal)) return Walked(float.Parse(name.Substring(4), CultureInfo.InvariantCulture));
        if (name.StartsWith("sea", StringComparison.Ordinal))
        {
            float away = float.Parse(name.Substring(3), CultureInfo.InvariantCulture);
            var p = dock + out2 * away;
            return (new Vector3(p.x, 2.2f, p.y), new Vector3(village.x - (away > 300f ? 250f : 40f), away > 2000f ? 120f : away > 300f ? 60f : 11f, village.y));
        }
        if (name.StartsWith("village", StringComparison.Ordinal))
        {
            var n = name.Substring(7).Split('@').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            var from = village + out2 * n[0];
            if (n.Length == 1) return (On(from), On(points[points.Count / 5], 1.5f));
            float turn = n[1] * Mathf.Deg2Rad;
            var way = -out2 * Mathf.Cos(turn) + new Vector2(-out2.y, out2.x) * Mathf.Sin(turn);
            return (On(from), On(from + way * 12f, 1.5f));
        }
        var walk = new HomeWalk(plan, p => plan.Height(plan.centre + p));
        var home = plan.planted?.home;
        if (home == null)
        {
            home = IslandPlan.MakeHome(plan.seed, false, true).planted.home;
        }
        home.Ready();
        (Vector3, Vector3) Bend(int k, Vector2 to, float up)
        {
            var b = walk.bends[Mathf.Clamp(k, 0, walk.bends.Count - 1)];
            return (On(b.at), new Vector3(to.x, H(to) + up, to.y));
        }
        var onward = home.walk.onward;
        var oldTree = home.oldTree ?? top;
        Vector2 Out(Vector2 way)
        {
            float d = plan.half;
            while (d > 10f && H(way * d) < 0.8f) d -= 1f;
            return way * d;
        }
        var falls = plan.Grown.falls;
        int lipAt = Mathf.Clamp(plan.Grown.fallsLip, 0, falls.at.Count - 2);
        (Vector3, Vector3) FallEye(float along, float aside, float up, float share)
        {
            var from = falls.at[lipAt] - plan.centre;
            var down = (falls.at[lipAt + 1] - falls.at[lipAt]).normalized;
            float top = falls.bed[lipAt], low = falls.bed[lipAt + 1];
            var at = from + down * 6f;
            return (On(from + down * along + new Vector2(-down.y, down.x) * aside, up), new Vector3(at.x, Mathf.Lerp(low, top, share), at.y));
        }
        (Vector3, Vector3) PoolEye()
        {
            var from = falls.at[lipAt] - plan.centre;
            var down = (falls.at[lipAt + 1] - falls.at[lipAt]).normalized;
            float level = falls.bed[lipAt + 1] + FallsShape.GrownWater - HomeFallShape.PoolUnder;
            var at = from + down * 20.5f + new Vector2(-down.y, down.x) * 3f;
            var to = from + down * 6f;
            return (new Vector3(at.x, level + 2.4f, at.y), new Vector3(to.x, level + 4.5f, to.y));
        }
        (Vector3, Vector3) StepsEye()
        {
            var at = island.Of<WaterfallStep.Made>().home is { } made ? new Vector2(made.stepsAt.x, made.stepsAt.z) : falls.at[90] - plan.centre;
            var way = (home.walk.onward[^1] - at).normalized;
            return (On(at + way * 4.6f + new Vector2(-way.y, way.x) * 1.5f), On(at - way * 0.6f, 0.2f));
        }
        (Vector3, Vector3) SwimEye()
        {
            var from = falls.at[lipAt] - plan.centre;
            var down = (falls.at[lipAt + 1] - falls.at[lipAt]).normalized;
            float level = falls.bed[lipAt + 1] + FallsShape.GrownWater - HomeFallShape.PoolUnder;
            var at = from + down * 21f + new Vector2(-down.y, down.x) * 5f;
            var to = from + down * 12.5f - new Vector2(-down.y, down.x) * 1.5f;
            return (new Vector3(at.x, level + 5.5f, at.y), new Vector3(to.x, level + 0.4f, to.y));
        }
        (Vector3, Vector3) StreamEye(float metres, float aside)
        {
            int k = lipAt + 1;
            for (float d = 0f; d < metres && k < falls.at.Count - 6; k++) d += (falls.at[k + 1] - falls.at[k]).magnitude;
            var way = (falls.at[k - 3] - falls.at[k]).normalized;
            return (On(falls.at[k] - plan.centre + new Vector2(-way.y, way.x) * aside), On(falls.at[k - 3] - plan.centre, 0.4f));
        }
        (Vector3, Vector3) MouthEye()
        {
            var way = falls.outward;
            var mouth = falls.mouth - plan.centre;
            return (On(mouth + way * 16f + new Vector2(-way.y, way.x) * 14f, 1.65f), On(mouth - way * 22f, 1.2f));
        }
        (Vector3, Vector3) Palms(float away, float up)
        {
            var feet = island.Of<PalmsStep.Made>().palms.Select(p => new Vector2(p.at.x, p.at.z)).ToList();
            var thick = feet.OrderByDescending(f => feet.Count(g => (g - f).magnitude < 24f) - 0.05f * (f - village).magnitude).First();
            var way = Enumerable.Range(0, 72).Select(k => new Vector2(Mathf.Sin(k * 0.08727f), Mathf.Cos(k * 0.08727f))).OrderBy(w => { float d = 0f; while (d < 400f && H(thick + w * d) > 0.2f) d += 2f; return d; }).First();
            return (On(thick + way * away, up), On(thick, away > 100f ? 14f : 6f));
        }
        (Vector3, Vector3) Before(List<Vector2> all, float off)
        {
            var thick = all.OrderByDescending(f => all.Count(g => (g - f).magnitude < 4f)).First();
            var way = (thick - top).normalized;
            return (On(thick + way * off, 1.5f), On(thick - way * 0.2f, 0.3f));
        }
        (Vector3, Vector3) By(string kind, float off) => Before(Stands.Placed(island, kind).Select(m => new Vector2(m.m03, m.m23)).ToList(), off);
        List<Vector2> Where(string kind) => Stands.Placed(island, kind).Select(m => new Vector2(m.m03, m.m23)).ToList();
        (Vector3, Vector3) Clear(string kind, float off)
        {
            var ferns = Where("WoodFern").Concat(Where("Taro")).Concat(Where("Ginger")).ToList();
            return Before(Where(kind).OrderByDescending(f => Mathf.Min(3f, ferns.Min(g => (g - f).magnitude))).Take(1).ToList(), off);
        }
        (Vector3, Vector3) ByBeach(BeachPlants.Kind kind, float off) => Before(island.Of<PlantsStep.Made>().beach.Where(p => p.kind == kind).Select(p => new Vector2(p.at.x, p.at.z)).ToList(), off);
        (Vector3, Vector3) UnderAPalm()
        {
            var foot = island.Of<PalmsStep.Made>().palms.OrderBy(p => (new Vector2(p.at.x, p.at.z) - village - new Vector2(-20f, -110f)).sqrMagnitude).First(p => p.shape == 4 || p.shape == 3);
            var p2 = new Vector2(foot.at.x, foot.at.z);
            return (On(p2 + out2 * 5.5f), On(p2, 7.5f));
        }
        return name switch
        {
            "dock" => (On(dock - out2 * 2f, 2.9f), On(top, 1f)),
            "behind" => (On(village - out2 * 42f), On(top, 2f)),
            "bend1" => Bend(0, home.gardens.tree.Value, 7f),
            "bend2" => Bend(1, village, 5f),
            "bend3" => Bend(2, plan.Grown.gap - plan.centre, 2f),
            "bend4" => Walked(walk.bends[Mathf.Min(3, walk.bends.Count - 1)].along - 3f, 14f),
            "bend5" => Bend(walk.bends.Count - 1, plan.Grown.FallsAt - plan.centre, -10f),
            "last" => Walked(walk.length - 13f, 11f),
            "top" => (On(top - walk.toVillage * 1.2f), On(village, 5f)),
            "topgap" => (On(top - walk.toVillage * 1.2f), On(Vector2.Lerp(plan.Grown.gap, plan.Grown.wreckCentre, 0.25f) - plan.centre, 1f)),
            "rest" => (On(home.walk.seat - walk.toVillage * 3.4f + new Vector2(walk.toVillage.y, -walk.toVillage.x) * 1.2f), On(home.walk.seat + walk.toVillage * 2f, 0.9f)),
            "gardens" => (On(home.gardens.beds[0].middle - home.gardens.beds[0].along * (home.gardens.beds[0].length * 0.5f + 2.5f), 1.65f), On(home.gardens.beds[0].middle, 0.4f)),
            "gardens2" => (On(home.gardens.beds[^1].middle - home.gardens.beds[^1].Across * (home.gardens.beds[^1].Deep * 0.5f + 3f), 1.65f), On(home.gardens.beds[^1].middle + home.gardens.beds[^1].Across * 6f, 1f)),
            "grove" => (On(home.groveAt + new Vector2(-9f, 6f)), On(home.groveAt + new Vector2(8f, -4f), 2.2f)),
            "wood" => (On(onward[^3]), On(oldTree, 3.4f)),
            "woodway" => (On(onward[onward.Count * 3 / 4]), On(onward[onward.Count * 3 / 4 + 3], 1.6f)),
            "onward" => (On(onward[2]), On(onward[5], 1.4f)),
            "stream" => (On(onward[^1]), On(onward[^1] + (oldTree - onward[^1]).normalized * -14f, 0.8f)),
            "lee" => Walked(walk.length * 0.82f, 9f),
            "weather" => (On(village + new Vector2(-95f, -58f)), On(village + new Vector2(-120f, -20f), 1.5f)),
            "shore" => (On(Out((village + new Vector2(-40f, -120f)).normalized) * 0.985f), On(Out((village + new Vector2(-110f, -190f)).normalized) * 0.985f, 1.5f)),
            "farside" => (On(Out(new Vector2(-0.94f, 0.34f)) * 0.98f), On(new Vector2(-300f, 0f), 6f)),
            "fall" => FallEye(68f, -9f, 2.4f, 0.5f),
            "fallnear" => FallEye(30f, 7f, 1.65f, 0.42f),
            "fallpool" => PoolEye(),
            "fallside" => FallEye(20f, 17f, 1.8f, 0.55f),
            "fallmid" => FallEye(230f, -26f, 12f, 0.5f),
            "streamwood" => StreamEye(330f, 2.6f),
            "streamshore" => StreamEye(500f, -4.5f),
            "mouth" => MouthEye(),
            "steps" => StepsEye(),
            "swim" => SwimEye(),
            "rainbow" => FallEye(26f, -14f, 9f, 0.1f),
            "streammouth" => StreamEye(790f, 3.4f),
            "palms" => Palms(34f, 1.65f),
            "palms300" => Palms(300f, 2.2f),
            "palms1000" => Palms(1000f, 2.2f),
            "palmunder" => UnderAPalm(),
            "lilies" => By("SpiderLily", 1.6f),
            "orchids" => Clear("Orchid", 1.3f),
            "glory" => ByBeach(BeachPlants.Kind.Vine, 2.6f),
            "tuft" => ByBeach(BeachPlants.Kind.SeaGrass, 1.8f),
            "weed" => ByBeach(BeachPlants.Kind.Weed, 1.6f),
            "farsea" => (new Vector3(-1150f, 2.2f, 380f), new Vector3(-200f, 90f, 20f)),
            _ => throw new ArgumentException("no eye named " + name),
        };
    }
}
