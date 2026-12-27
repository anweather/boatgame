using System.Collections.Generic;
using UnityEngine;

// Where the island flora's lowland, stream-bank and hilltop kinds grow (F60, docs/design/studies/island-flora/ sections 4, 5 and 8), as numbers from the island's plan and seed: bird's-nest ferns in the lowland's moist ground, ginger and heliconia on the stream banks (beside a tall island's stream, or in a lush hollow), hau sprawling over the lowest of them, and above the hilltop line wind-shorn dwarf ohia and amau ferns, with lichen on the bare, dry or steep ground there; by height as a share of the peak, lushness, dryness and slope, clear of the path, the village, the dock's way, the cleared and kept ground, the palms' stems and each other.
public static class ZoneFlora
{
    public const float Cell = 3f, AboveWater = 2f, UprightFrom = 0.72f, LichenUprightFrom = 0.45f, StemClear = 0.6f, TreeStemClear = 1.5f;
    public const float LowlandBelow = 0.6f, HauBelow = 0.3f, NestLush = 0.3f, BankLush = 0.5f, BankDryAtMost = 0.35f, HilltopHigh = 1.5f;
    public const float BankFrom = 1.5f, BankTo = 9f, StreamClear = 0.6f, LedgeClear = 4f, BareDry = 0.5f, BareWorn = 0.25f, BareSlope = 0.62f;

    static readonly (FloraKind kind, int most)[] Caps =
    {
        (FloraKind.BirdsNestFern, 60), (FloraKind.Ginger, 30), (FloraKind.Heliconia, 30), (FloraKind.BeachHibiscus, 6), (FloraKind.DwarfOhia, 24), (FloraKind.Amau, 16), (FloraKind.Lichen, 60),
    };

    public static int MostOf(FloraKind k, IslandPlan plan)
    {
        foreach (var (kind, most) in Caps)
            if (kind == k) return Mathf.RoundToInt(most * Scale(plan));
        return 0;
    }

    static float Scale(IslandPlan plan) => plan.tall != null ? 3f : 1f;

    public const float ClearOfOthers = 0.5f;

    public static List<FloraPiece> ClearOf(List<FloraPiece> zone, List<FloraPiece> others)
    {
        var kept = new List<FloraPiece>();
        foreach (var z in zone)
        {
            bool clear = true;
            foreach (var o in others)
                if ((o.Local - z.Local).magnitude < ClearOfOthers * (o.Reach + z.Reach))
                {
                    clear = false;
                    break;
                }
            if (clear) kept.Add(z);
        }
        return kept;
    }

    public static float HilltopLine(float peak) => InlandPlants.TopOpen * peak;

    public static bool Hilltop(FloraKind k) => k == FloraKind.DwarfOhia || k == FloraKind.Amau || k == FloraKind.Lichen;

    public static bool ByTheStream(FloraKind k) => k == FloraKind.Ginger || k == FloraKind.Heliconia || k == FloraKind.BeachHibiscus;

    public static int Count(List<FloraPiece> pieces, FloraKind k)
    {
        int c = 0;
        foreach (var p in pieces)
            if (p.kind == k) c++;
        return c;
    }

    static float U(IslandPlan plan, int salt, int i) => Seeded.Unit(plan.seed * 61 + salt * 2141, 2700000 + i);

    sealed class Ground
    {
        public IslandPlan plan;
        public float[] heights;
        public int n;
        public float step, peak;
        public GroundLayers.Map layers;
        public List<PalmPlan.Standing> palms;
        public List<Vector2> stems;

        public float At(Vector2 local) => BeachPlants.GroundAt(heights, n, step, plan.half, local);
        public float Upright(Vector2 local) => BeachPlants.NormalAt(heights, n, step, plan.half, local).y;
        public GroundLayers.Layers Layers(Vector2 local) => layers != null ? layers.At(local) : new GroundLayers.Layers();
    }

    public static List<FloraPiece> Build(IslandPlan plan, float[] heights, int n, float step, GroundLayers.Map layers, List<PalmPlan.Standing> palms, List<Vector2> stems)
    {
        var pieces = new List<FloraPiece>();
        if (plan == null || heights == null || plan.kind != IslandKind.High && plan.kind != IslandKind.Tall) return pieces;
        var g = new Ground { plan = plan, heights = heights, n = n, step = step, peak = InlandPlants.Peak(heights), layers = layers, palms = palms, stems = stems };
        if (g.peak <= 0f) return pieces;
        var counts = new Dictionary<FloraKind, int>();
        int cells = Mathf.FloorToInt(plan.half * 2f / Cell), total = cells * cells;
        int stride = Stride(total);
        int offset = (int)(U(plan, 1, 0) * total);
        var blocks = new HeightBlocks(heights, n);
        var cellOnTheGrid = Vector2.one * (Cell / step);
        for (int k = 0; k < total; k++)
        {
            int index = (int)((offset + (long)k * stride) % total);
            int cx = index % cells, cz = index / cells;
            var corner = new Vector2(cx * Cell / step, cz * Cell / step);
            if (!blocks.May(corner, corner + cellOnTheGrid, LandLook.HighWaterLowest + AboveWater, float.MaxValue)) continue;
            var local = new Vector2(-plan.half + (cx + 0.5f + (U(plan, 2, index) - 0.5f) * 0.9f) * Cell, -plan.half + (cz + 0.5f + (U(plan, 3, index) - 0.5f) * 0.9f) * Cell);
            if (!Choose(g, local, U(plan, 4, index), out var kind)) continue;
            counts.TryGetValue(kind, out int had);
            if (had >= MostOf(kind, plan)) continue;
            var piece = Make(g, kind, local, index);
            if (!Fits(g, piece) || !Apart(pieces, piece)) continue;
            pieces.Add(piece);
            counts[kind] = had + 1;
        }
        return pieces;
    }

    static int Stride(int total)
    {
        int s = Mathf.Max(1, (int)(total * 0.6180339f));
        while (Gcd(s, total) != 1) s++;
        return s;
    }

    static int Gcd(int a, int b)
    {
        while (b != 0) (a, b) = (b, a % b);
        return a;
    }

    public static float FromTheStream(IslandPlan plan, Vector2 world)
    {
        if (plan.tall == null || plan.tall.stream.Count < 2) return float.MaxValue;
        float best = float.MaxValue;
        var s = plan.tall.stream;
        for (int i = 1; i < s.Count; i++)
        {
            var a = s[i - 1];
            var ab = s[i] - a;
            float t = Mathf.Clamp01(Vector2.Dot(world - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude));
            best = Mathf.Min(best, (world - (a + ab * t)).magnitude);
        }
        return best - TallLand.StreamHalf;
    }

    public static bool OnABank(IslandPlan plan, Vector2 local, GroundLayers.Layers l)
    {
        if (l.dry > BankDryAtMost) return false;
        if (plan.tall != null)
        {
            float off = FromTheStream(plan, plan.centre + local);
            if (off >= BankFrom && off <= BankTo) return true;
        }
        return l.lush >= BankLush;
    }

    static bool Choose(Ground g, Vector2 local, float roll, out FloraKind kind)
    {
        kind = FloraKind.BirdsNestFern;
        float h = g.At(local);
        if (h < LandLook.HighWaterLowest + AboveWater || h < LandLook.HighWaterAt(local) + AboveWater) return false;
        float up = g.Upright(local), share = h / g.peak;
        var l = g.Layers(local);
        var world = g.plan.centre + local;
        float clump = Mathf.Clamp01(IslandPlan.Noise(world * 0.05f + new Vector2(311f, 877f)) * 1.8f + 0.5f);
        if (h > HilltopLine(g.peak))
        {
            if (up < LichenUprightFrom) return false;
            if (l.dry > BareDry || l.worn > BareWorn || up < BareSlope) return false;
            kind = IslandPlan.Noise(world * 0.11f + new Vector2(57f, 409f)) + 0.5f > 0.55f ? FloraKind.Amau : FloraKind.DwarfOhia;
            return roll < 0.8f * (0.5f + 0.5f * clump);
        }
        if (up < UprightFrom || l.worn > InlandPlants.OpenWorn) return false;
        if (OnABank(g.plan, local, l))
        {
            if (share < HauBelow && roll < 0.07f)
            {
                kind = FloraKind.BeachHibiscus;
                return true;
            }
            kind = IslandPlan.Noise(world * 0.08f + new Vector2(733f, 19f)) + 0.5f > 0.5f ? FloraKind.Heliconia : FloraKind.Ginger;
            return roll < 0.45f * clump;
        }
        if (share < LowlandBelow && l.lush >= NestLush && l.dry <= InlandPlants.OpenDry)
        {
            kind = FloraKind.BirdsNestFern;
            return roll < 0.3f * (0.3f + 0.7f * clump);
        }
        return false;
    }

    static float Height(FloraKind kind, float u) => kind switch
    {
        FloraKind.BirdsNestFern => Mathf.Lerp(0.6f, 1.2f, u),
        FloraKind.Ginger => Mathf.Lerp(1.5f, 2.4f, u),
        FloraKind.Heliconia => Mathf.Lerp(1.6f, 3f, u),
        FloraKind.BeachHibiscus => Mathf.Lerp(5f, 8f, u),
        FloraKind.DwarfOhia => Mathf.Lerp(0.6f, 1.4f, u),
        FloraKind.Amau => Mathf.Lerp(0.5f, 1.2f, u),
        _ => Mathf.Lerp(0.02f, 0.05f, u),
    };

    static float Wide(FloraKind kind, float high, float u) => kind switch
    {
        FloraKind.BirdsNestFern => high * Mathf.Lerp(1.4f, 1.9f, u),
        FloraKind.Ginger => high * Mathf.Lerp(0.6f, 0.9f, u),
        FloraKind.Heliconia => high * Mathf.Lerp(0.7f, 1f, u),
        FloraKind.BeachHibiscus => high * Mathf.Lerp(1.6f, 2.1f, u),
        FloraKind.DwarfOhia => high * Mathf.Lerp(0.8f, 1.2f, u),
        FloraKind.Amau => high * Mathf.Lerp(1.3f, 1.7f, u),
        _ => Mathf.Lerp(0.5f, 1.4f, u),
    };

    static FloraPiece Make(Ground g, FloraKind kind, Vector2 local, int i)
    {
        float high = Height(kind, U(g.plan, 5, i)), wide = Wide(kind, high, U(g.plan, 6, i));
        int shapes = ZoneShapes.ShapesOf(kind);
        return new FloraPiece
        {
            kind = kind,
            at = new Vector3(local.x, g.At(local), local.y),
            size = new Vector3(wide, high, wide * Mathf.Lerp(0.85f, 1.15f, U(g.plan, 7, i))),
            turn = kind == FloraKind.DwarfOhia ? Leeward(g.plan) : Mathf.Repeat(U(g.plan, 8, i) * 360f, 360f),
            trunk = kind == FloraKind.BeachHibiscus ? 0.22f * high / 6f : 0f,
            shape = Mathf.Min((int)(U(g.plan, 9, i) * shapes), shapes - 1),
        };
    }

    public static float Leeward(IslandPlan plan)
    {
        var from = WindPruned.On && plan.wind.sqrMagnitude > 1e-6f ? plan.wind : GroundLayers.WeatherFrom(plan.seed);
        var lee = from.sqrMagnitude > 1e-6f ? -from.normalized : Vector2.up;
        return Mathf.Repeat(Mathf.Atan2(lee.x, lee.y) * Mathf.Rad2Deg, 360f);
    }

    static float Hold(FloraPiece p) => ZoneShapes.IsTree(p.kind) ? p.trunk + 0.3f : p.Reach * 0.5f;

    static bool Fits(Ground g, FloraPiece p)
    {
        var plan = g.plan;
        var probe = new InlandPlants.Piece { at = p.at, size = new Vector3(Hold(p) * 2f, p.size.y, Hold(p) * 2f), turn = p.turn };
        if (!InlandPlants.Clear(plan, probe)) return false;
        if (plan.villageRound > 0f && GardenFlora.OnTheDocksWay(plan, plan.centre + p.Local, Hold(p))) return false;
        if (plan.tall != null)
        {
            var world = plan.centre + p.Local;
            if (FromTheStream(plan, world) < StreamClear + Hold(p)) return false;
            if ((world - plan.tall.shrineLedge).magnitude < TallLand.LedgeEased + LedgeClear) return false;
            if ((world - plan.tall.waterfallFoot).magnitude < TallLand.PoolBack + TallLand.PoolRound + Hold(p)) return false;
            if ((world - plan.tall.landing).magnitude < TallLand.CoveRound * 0.25f) return false;
        }
        if (g.stems != null)
            foreach (var s in g.stems)
                if ((s - p.Local).magnitude < Hold(p) + (ZoneShapes.IsTree(p.kind) ? TreeStemClear : StemClear)) return false;
        if (g.palms != null)
            foreach (var palm in g.palms)
                if ((palm.foot - p.Local).magnitude < Hold(p) + (ZoneShapes.IsTree(p.kind) ? TreeStemClear : StemClear)) return false;
        return true;
    }

    static bool Apart(List<FloraPiece> pieces, FloraPiece p)
    {
        foreach (var q in pieces)
        {
            float need = ZoneShapes.IsTree(p.kind) || ZoneShapes.IsTree(q.kind) ? Mathf.Max(p.Reach, q.Reach) : 0.7f * (p.Reach + q.Reach);
            if ((q.Local - p.Local).sqrMagnitude < need * need) return false;
        }
        return true;
    }
}
