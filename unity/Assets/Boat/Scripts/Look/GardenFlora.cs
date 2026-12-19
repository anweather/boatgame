using System.Collections.Generic;
using UnityEngine;

// Where the village's gardens grow (F60, docs/design/studies/island-flora/ B9 to B12), as numbers from the island's plan and seed: a ring round the village outside its own round (the village is rebuilt apart, so nothing stands in it), with ti in rows lining the hill path where it crosses the ring, breadfruit round the ring's landward side, frangipani on the side toward the hill, bananas in the ring's lushest ground, short croton hedges along the ring and lone hibiscus; clear of the path, the dock's approach, the palms, the cleared and kept ground and each other.
public static class GardenFlora
{
    public const float InnerGap = 1f, OuterShare = 1.7f, TreeOuterShare = 2.6f, GrassFrom = 0.6f, AboveWater = 2f, UprightFrom = 0.7f, PathClear = 0.8f, TiOff = 2.1f, TiApart = 1f, RowGap = 2.5f;
    public const float DockClear = 10f, DockPast = 12f, StemClear = 0.6f, TreeStemClear = 1.5f;
    public const int Most = 120, Tries = 90;

    public static float Inner(IslandPlan plan) => plan.VillageReach + InnerGap;

    public static float Outer(IslandPlan plan) => plan.VillageReach + plan.villageRound * (OuterShare - 1f);

    public static float Outer(IslandPlan plan, FloraKind k) => GardenShapes.IsTree(k) ? plan.VillageReach + plan.villageRound * (TreeOuterShare - 1f) : Outer(plan);

    public static bool OnTheDocksWay(IslandPlan plan, Vector2 world, float reach)
    {
        var v = world - plan.village;
        float along = Vector2.Dot(v, plan.villageWay);
        float toDock = Vector2.Dot(plan.dockFrom - plan.village, plan.villageWay) + DockPast;
        return along > 0f && along < toDock && (v - plan.villageWay * along).magnitude < DockClear + reach;
    }

    static float U(IslandPlan plan, int salt, int i) => Seeded.Unit(plan.seed * 53 + salt * 2087, 2300000 + i);

    sealed class Ground
    {
        public IslandPlan plan;
        public Laying laid;
        public float[] heights;
        public int n;
        public float step;
        public GroundLayers.Map layers;
        public List<PalmPlan.Standing> palms;
        public List<Vector2> stems;
        public Vector2 village;

        public float At(Vector2 local) => laid.Ground(local);
        public float Upright(Vector2 local) => laid.Normal(local).y;
        public float Lush(Vector2 local) => layers != null ? laid.Layers(layers, local).lush : 0f;
    }

    public static List<FloraPiece> Build(IslandPlan plan, float[] heights, int n, float step, GroundLayers.Map layers, List<PalmPlan.Standing> palms, List<Vector2> stems)
    {
        var pieces = new List<FloraPiece>();
        if (plan == null || plan.villageRound <= 0f || heights == null) return pieces;
        var laid = new Laying(plan, heights, n, step);
        var g = new Ground { plan = plan, laid = laid, heights = heights, n = n, step = step, layers = layers, palms = laid.FromPlan(palms), stems = laid.FromPlan(stems), village = plan.village - laid.anchor };
        Ti(g, pieces);
        Ring(g, pieces, FloraKind.Breadfruit, 7, 10, Landward(plan), 150f, 11);
        Ring(g, pieces, FloraKind.Frangipani, 3, 5, Hillward(plan), 90f, 12);
        Bananas(g, pieces);
        Hedges(g, pieces);
        Ring(g, pieces, FloraKind.RedHibiscus, 6, 12, 0f, 180f, 13);
        if (laid.moved)
            for (int k = 0; k < pieces.Count; k++)
            {
                var p = pieces[k];
                p.at = laid.ToPlan(p.at);
                pieces[k] = p;
            }
        return pieces;
    }

    static float Landward(IslandPlan plan) => Mathf.Atan2(-plan.villageWay.y, -plan.villageWay.x) * Mathf.Rad2Deg;

    static float Hillward(IslandPlan plan)
    {
        var to = plan.path != null ? plan.path.Top - plan.village : -plan.villageWay;
        return Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg;
    }

    static Vector2 Spot(Ground g, float bearing, float r) => g.village + new Vector2(Mathf.Cos(bearing * Mathf.Deg2Rad), Mathf.Sin(bearing * Mathf.Deg2Rad)) * r;

    static Vector3 Size(FloraKind kind, float high) => new Vector3(high * GardenShapes.Wide(kind), high, high * GardenShapes.Wide(kind));

    static float Height(FloraKind kind, float u) => kind switch
    {
        FloraKind.Breadfruit => Mathf.Lerp(12f, 16f, u),
        FloraKind.Ti => Mathf.Lerp(2f, 3.5f, u),
        FloraKind.Croton => Mathf.Lerp(1f, 2f, u),
        FloraKind.RedHibiscus => Mathf.Lerp(2f, 4f, u),
        FloraKind.Frangipani => Mathf.Lerp(4f, 7f, u),
        _ => Mathf.Lerp(3f, 5f, u),
    };

    static float Trunk(FloraKind kind, float high) => kind switch
    {
        FloraKind.Breadfruit => 0.3f * high / 14f,
        FloraKind.Frangipani => 0.17f * high / 5.5f,
        _ => 0f,
    };

    static FloraPiece Make(Ground g, FloraKind kind, Vector2 local, int salt, int i)
    {
        float high = Height(kind, U(g.plan, salt * 10 + 1, i));
        int shapes = GardenShapes.ShapesOf(kind);
        return new FloraPiece
        {
            kind = kind,
            at = new Vector3(local.x, g.At(local), local.y),
            size = Size(kind, high),
            turn = Mathf.Repeat(U(g.plan, salt * 10 + 2, i) * 360f, 360f),
            trunk = Trunk(kind, high),
            shape = Mathf.Min((int)(U(g.plan, salt * 10 + 3, i) * shapes), shapes - 1),
        };
    }

    static float Hold(FloraPiece p) => GardenShapes.IsTree(p.kind) ? p.trunk + 0.3f : p.Reach * 0.5f;

    static bool Fits(Ground g, FloraPiece p, bool besideThePath = false)
    {
        var plan = g.plan;
        var local = p.Local;
        var world = g.laid.World(local);
        float hold = Hold(p);
        float fromVillage = (local - g.village).magnitude;
        if (fromVillage - hold < Inner(plan) || fromVillage > Outer(plan, p.kind)) return false;
        float h = p.at.y;
        if (h < LandLook.HighWaterAt(local) + AboveWater) return false;
        if (g.Upright(local) < UprightFrom) return false;
        if (LandLook.GreenAt(local, h, g.Upright(local)) < GrassFrom) return false;
        if (plan.bare != null && plan.bare(local)) return false;
        if (plan.built != null && plan.built.Kept(local)) return false;
        if (OnTheDocksWay(plan, world, hold)) return false;
        if (plan.path != null)
        {
            float off = plan.path.From(world);
            if (off < HillPath.Worn + PathClear + (besideThePath ? 0f : hold)) return false;
            if ((world - plan.path.Top).magnitude < HillPath.Pad * 1.6f) return false;
        }
        float stemClear = (GardenShapes.IsTree(p.kind) ? TreeStemClear : StemClear) + hold;
        if (g.stems != null)
            foreach (var s in g.stems)
                if ((s - local).magnitude < stemClear) return false;
        if (g.palms != null)
            foreach (var s in g.palms)
                if ((s.foot - local).magnitude < stemClear + s.footReach) return false;
        return true;
    }

    static bool Apart(List<FloraPiece> pieces, FloraPiece p)
    {
        foreach (var o in pieces)
        {
            float d = (o.Local - p.Local).magnitude;
            bool ot = GardenShapes.IsTree(o.kind), pt = GardenShapes.IsTree(p.kind);
            float need;
            if (ot && pt) need = (o.Reach + p.Reach) * 0.7f;
            else if (ot) need = o.trunk + 0.4f + p.Reach * 0.6f;
            else if (pt) need = p.trunk + 0.4f + o.Reach * 0.6f;
            else if (o.kind == FloraKind.Ti && p.kind == FloraKind.Ti) need = TiApart * 0.9f;
            else if (o.kind == p.kind && p.kind == FloraKind.Croton) need = (o.Reach + p.Reach) * 0.75f;
            else need = (o.Reach + p.Reach) * 0.85f;
            if (d < need) return false;
        }
        return true;
    }

    static bool Keep(Ground g, List<FloraPiece> pieces, FloraPiece p, bool besideThePath = false)
    {
        if (pieces.Count >= Most || !Fits(g, p, besideThePath) || !Apart(pieces, p)) return false;
        pieces.Add(p);
        return true;
    }

    static void Ti(Ground g, List<FloraPiece> pieces)
    {
        var plan = g.plan;
        if (plan.path == null || plan.path.points.Count < 2) return;
        var along = new List<(Vector2 at, Vector2 way)>();
        for (int i = 0; i + 1 < plan.path.points.Count; i++)
        {
            var a = new Vector2(plan.path.points[i].x, plan.path.points[i].z) - g.laid.anchor;
            var b = new Vector2(plan.path.points[i + 1].x, plan.path.points[i + 1].z) - g.laid.anchor;
            float length = (b - a).magnitude;
            if (length < 1e-3f) continue;
            for (float t = 0f; t < length; t += TiApart)
            {
                var at = Vector2.Lerp(a, b, t / length);
                float r = (at - g.village).magnitude;
                if (r < Inner(plan) || r > Outer(plan)) continue;
                along.Add((at, (b - a) / length));
            }
        }
        int index = 0, row = 0, rows = 0;
        for (int k = 0; k < along.Count;)
        {
            int stems = 3 + Mathf.Min(3, (int)(U(plan, 21, row) * 4f));
            for (int side = -1; side <= 1; side += 2)
            {
                var line = new List<FloraPiece>();
                for (int s = 0; s < stems && k + s < along.Count; s++)
                {
                    var (at, way) = along[k + s];
                    var spot = at + new Vector2(way.y, -way.x) * (TiOff * side);
                    var p = Make(g, FloraKind.Ti, spot, 2, index++);
                    if (!Fits(g, p, true) || !Apart(pieces, p) || !Apart(line, p))
                    {
                        if (line.Count >= 3) break;
                        line.Clear();
                        continue;
                    }
                    line.Add(p);
                }
                if (line.Count < 3) continue;
                foreach (var p in line)
                    if (pieces.Count < Most) pieces.Add(p);
                rows++;
            }
            k += stems + Mathf.CeilToInt(RowGap / TiApart);
            row++;
        }
        for (int c = 0; c < Tries && Count(pieces, FloraKind.Ti) < rows * 3 + 6; c++)
        {
            float bearing = U(plan, 22, c) * 360f, r = Mathf.Lerp(Inner(plan) + 1f, Outer(plan) - 0.5f, U(plan, 23, c));
            var centre = Spot(g, bearing, r);
            for (int s = 0; s < 3; s++)
            {
                float a = s * 2.0944f + U(plan, 24, c) * 6.283f;
                Keep(g, pieces, Make(g, FloraKind.Ti, centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 0.6f, 2, index++));
            }
            if (Count(pieces, FloraKind.Ti) >= rows * 3 + 6) break;
        }
    }

    public static int Count(List<FloraPiece> pieces, FloraKind kind)
    {
        int c = 0;
        foreach (var p in pieces)
            if (p.kind == kind) c++;
        return c;
    }

    static void Ring(Ground g, List<FloraPiece> pieces, FloraKind kind, int least, int most, float bearing, float spread, int salt)
    {
        var plan = g.plan;
        int want = least + Mathf.Min(most - least, (int)(U(plan, salt, 9999) * (most - least + 1)));
        int kept = 0;
        for (int i = 0; i < Tries * 2 && kept < want; i++)
        {
            float b = bearing + (U(plan, salt * 10 + 4, i) * 2f - 1f) * spread;
            float r = Mathf.Lerp(Inner(plan), Outer(plan, kind), U(plan, salt * 10 + 5, i));
            var spot = Spot(g, b, r);
            if (Keep(g, pieces, Make(g, kind, spot, salt, i))) kept++;
        }
    }

    static void Bananas(Ground g, List<FloraPiece> pieces)
    {
        var plan = g.plan;
        var spots = new List<(float lush, Vector2 at, int i)>();
        for (int i = 0; i < Tries; i++)
        {
            float b = U(plan, 31, i) * 360f, r = Mathf.Lerp(Inner(plan), Outer(plan), U(plan, 32, i));
            var at = Spot(g, b, r);
            spots.Add((g.Lush(at) + 0.05f * U(plan, 33, i), at, i));
        }
        spots.Sort((a, b) => b.lush.CompareTo(a.lush));
        int want = 3 + Mathf.Min(3, (int)(U(plan, 34, 0) * 4f)), kept = 0;
        foreach (var s in spots)
        {
            if (kept >= want) break;
            if (Keep(g, pieces, Make(g, FloraKind.Banana, s.at, 3, s.i))) kept++;
        }
    }

    static void Hedges(Ground g, List<FloraPiece> pieces)
    {
        var plan = g.plan;
        int want = 2 + (int)(U(plan, 41, 0) * 2f), made = 0, index = 0;
        for (int h = 0; h < Tries && made < want; h++)
        {
            float bearing = U(plan, 42, h) * 360f, r = Mathf.Lerp(Inner(plan) + 1.5f, Outer(plan) - 1f, U(plan, 43, h));
            int bushes = 3 + Mathf.Min(3, (int)(U(plan, 44, h) * 4f));
            var first = Make(g, FloraKind.Croton, Spot(g, bearing, r), 4, index);
            float stepDeg = first.Reach * 1.5f / r * Mathf.Rad2Deg;
            var hedge = new List<FloraPiece>();
            for (int b = 0; b < bushes; b++)
            {
                var p = Make(g, FloraKind.Croton, Spot(g, bearing + stepDeg * b, r), 4, index++);
                if (!Fits(g, p) || !Apart(pieces, p) || !Apart(hedge, p)) break;
                hedge.Add(p);
            }
            if (hedge.Count < 3) continue;
            foreach (var p in hedge)
                if (pieces.Count < Most) pieces.Add(p);
            made++;
        }
    }
}
