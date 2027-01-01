using System;
using System.Collections.Generic;
using UnityEngine;

// A made island's ground with the farmstead, the hamlet or the small village its plan names laid on it and worked into it (IslandHomes, behind -island-homes, off): each laid by its rules (HomesMaker) on the very ground the game draws, the island's grid, so what stands there stands on what is walked. It is the island's own ground (IMadeGround) but for the pads and beds, cut and filled as the settlement's earthwork says and drawn in the fine skin (IWorkedLand), and its laid land (ILaidLand): the trodden yards, the worn ways, and where nothing wild grows; its wild palms are left as they grow. Made whole on the island maker's low worker, the same for every player by the world's seed. A place that finds no room, or whose doors cannot all be walked to, is left out and said (leftOut).
public sealed partial class HomesLand : IMadeGround, IStoneWears, ILaidLand, IWorkedLand, IStreamsSeen
{
    public StreamsFromAfar Streams => ground.Streams;

    public static bool On = CommandLine.Has(IslandHomes.Asked);

    public const float BareCell = 0.5f, Around = 1.1f, WayOff = 0.45f, WorkedPast = 14f, TexelLeast = 0.25f, MapPast = 4f, WayWorn = 0.8f, WellWide = 1.1f;
    public const int MapMost = 1000;

    public readonly MadeGround ground;
    public readonly List<HomesLaid> places = new();
    public readonly List<string> leftOut = new();
    public readonly Vector2 corner;
    readonly float half, step;
    readonly int n;
    readonly float[] grid;
    readonly List<Worked> worked = new();
    readonly List<WornPath> ways = new();

    sealed class Worked
    {
        public GroundWorks works;
        public Vector2 lo, hi;
        public KeptGround bare;
        public Vector2[] road;

        public bool Holds(Vector2 p) => p.x >= lo.x && p.y >= lo.y && p.x <= hi.x && p.y <= hi.y;
    }

    HomesLand(MadeGround ground, float half, float step, int n, Vector2 corner)
    {
        this.ground = ground;
        this.half = half;
        this.step = step;
        this.n = n;
        this.corner = corner;
        grid = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) grid[j * n + i] = ground.Shape(new Vector2(i * step - half, j * step - half), out _, out _, out _);
    }

    public static MadeGround Under(IMadeGround made) => made is BrookGround brook ? Under(brook.before) : made is RiverGround river ? Under(river.before) : made is LedgesGround ledges ? Under(ledges.before) : made is HomesLand homes ? homes.ground : made as MadeGround;

    public static HomesLand Of(int worldSeed, PlacedIsland p, WorldSites w, IslandShape shape, IslandSites sites, MadeGround ground, IslandPlan plan)
    {
        if (sites.city != null) return null;
        HomesLand land = null;
        foreach (var home in IslandHomes.On(worldSeed, p, w, shape, sites))
        {
            if (HomesHands.Of(home.people) is not { InPlay: true }) continue;
            if (land == null)
            {
                int n = plan.GridPoints(out float step);
                land = new HomesLand(ground, plan.half, step, n, IslandHomeGround.CornerOf(shape));
            }
            var laid = HomesMaker.Lay(home, null, null, land.Drawn);
            if (laid.faults.Count > 0) land.leftOut.Add($"{home.Said}: {string.Join("; ", laid.faults)}");
            else land.Take(laid);
        }
        if (land == null || land.places.Count == 0) return null;
        land.trodden = land.Trod();
        return land;
    }

    public void GiveTo(IslandPlan plan)
    {
        plan.made = this;
        plan.laid = this;
        plan.bare = Bare;
        if (plan.planted != null) KeepClear(plan.planted);
    }

    void KeepClear(PlantedIsland planted)
    {
        void Round(Vector2 at, float reach) => planted.rounds.Add(new PlantedIsland.Round { at = at + corner, reach = reach });
        void Line(Vector2[] line, float wide)
        {
            for (int i = 1; line != null && i < line.Length; i++) planted.Add(line[i - 1] + corner, line[i] + corner, wide);
        }
        foreach (var laid in places)
        {
            foreach (var h in laid.houses)
                for (float k = -0.5f; k <= 0.51f; k += 0.25f) planted.built.Add(new PlantedIsland.Round { at = h.at + h.Across * (k * h.lot.wide) + corner, reach = h.lot.deep * 0.5f });
            planted.built.Add(new PlantedIsland.Round { at = laid.well + corner, reach = WellWide });
            foreach (var h in laid.houses) Round(h.at, new Vector2(h.lot.wide, h.lot.deep).magnitude * 0.5f + Around);
            foreach (var s in laid.spots) Round(s.at, s.reach + 0.5f);
            Round(laid.well, 2.4f);
            Round(laid.landing, 5f);
            foreach (var (line, wide) in laid.ways) Line(line, wide + WayOff);
            foreach (var (line, wide) in laid.yards) Line(line, wide);
            Line(laid.road, WayWorn + WayOff);
        }
        if (planted.trodden.Count > 0) planted.landing ??= planted.trodden[0][0];
        var runs = new List<List<Vector2>>();
        foreach (var run in planted.trodden)
        {
            var kept = new List<Vector2>();
            foreach (var p in run)
            {
                if (!Bare(p))
                {
                    kept.Add(p);
                    continue;
                }
                if (kept.Count > 1) runs.Add(kept);
                kept = new List<Vector2>();
            }
            if (kept.Count > 1) runs.Add(kept);
        }
        planted.trodden.Clear();
        planted.trodden.AddRange(runs);
    }

    public float Drawn(Vector2 local)
    {
        float fx = (local.x + half) / step, fy = (local.y + half) / step;
        int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fy);
        if (i < 0 || j < 0 || i >= n - 1 || j >= n - 1) return ground.Shape(local, out _, out _, out _);
        int k = j * n + i;
        return IslandPlan.Between(grid[k], grid[k + 1], grid[k + n], grid[k + n + 1], fx - i, fy - j);
    }

    void Take(HomesLaid laid)
    {
        var plan = laid.Plan();
        places.Add(laid);
        var w = new Worked { works = new GroundWorks((x, z) => laid.ground.Height(x, z), (x, z) => GroundWorks.EarthStands, plan.Worked()), road = laid.road };
        Vector2 lo = laid.middle, hi = laid.middle;
        void Reach(Vector2 p, float r)
        {
            lo = Vector2.Min(lo, p - Vector2.one * r);
            hi = Vector2.Max(hi, p + Vector2.one * r);
        }
        foreach (var p in plan.pads) Reach(p.centre, (p.wide + p.deep) * 0.5f);
        foreach (var p in laid.Stands()) Reach(p, 2f);
        Reach(laid.landing, 4f);
        w.lo = lo + corner - Vector2.one * WorkedPast;
        w.hi = hi + corner + Vector2.one * WorkedPast;
        w.bare = Bared(laid, plan, lo + corner, hi + corner);
        worked.Add(w);
        foreach (var (line, wide) in laid.ways)
        {
            if (line.Length < 2) continue;
            var on = new List<Vector2>();
            foreach (var p in line) on.Add(p + corner);
            var under = ground.UnderAt(on[on.Count / 2], out float sand);
            ways.Add(WornPath.Along(on, Mathf.Min(wide, PathNear.MostHalfWide), WayWorn, sand > 0.5f ? PathGround.Sand : under is MadeLook.High or MadeLook.Cliff ? PathGround.Rock : PathGround.Lawn, laid.home.Seed * 131 + ways.Count));
        }
    }

    KeptGround Bared(HomesLaid laid, SettlementPlan plan, Vector2 lo, Vector2 hi)
    {
        var kept = new KeptGround(lo, hi, BareCell);
        void Round(Vector2 at, float r)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt((at.x - r - kept.from.x) / BareCell)), x1 = Mathf.Min(kept.wide - 1, Mathf.CeilToInt((at.x + r - kept.from.x) / BareCell));
            int z0 = Mathf.Max(0, Mathf.FloorToInt((at.y - r - kept.from.y) / BareCell)), z1 = Mathf.Min(kept.deep - 1, Mathf.CeilToInt((at.y + r - kept.from.y) / BareCell));
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                    if ((kept.from + new Vector2(x, z) * BareCell - at).sqrMagnitude <= r * r) kept.cells[z * kept.wide + x] = 255;
        }
        void Line(Vector2[] line, float r)
        {
            for (int i = 1; i < line.Length; i++)
            {
                int steps = Mathf.Max(1, Mathf.CeilToInt((line[i] - line[i - 1]).magnitude / BareCell));
                for (int k = 0; k <= steps; k++) Round(Vector2.Lerp(line[i - 1], line[i], (float)k / steps) + corner, r);
            }
        }
        foreach (var pad in plan.pads) kept.Mark(pad.centre + corner, pad.Along, pad.wide + 2f * Around, pad.deep + 2f * Around);
        foreach (var h in laid.houses) kept.Mark(h.at + corner, h.front, h.lot.wide + 2f * Around, h.lot.deep + 2f * Around);
        foreach (var (line, wide) in laid.ways)
            if (line != laid.road) Line(line, wide + WayOff);
        foreach (var (line, wide) in laid.yards) Line(line, wide * 0.8f);
        foreach (var s in laid.spots) Round(s.at + corner, s.reach + 0.5f);
        Round(laid.well + corner, 2.4f);
        Round(laid.landing + corner, 5f);
        return kept;
    }

    VillageGroundMap trodden;

    VillageGroundMap Trod()
    {
        Vector2 lo = Vector2.one * float.MaxValue, hi = -lo;
        foreach (var w in worked)
        {
            lo = Vector2.Min(lo, w.bare.from);
            hi = Vector2.Max(hi, w.bare.from + new Vector2(w.bare.wide, w.bare.deep) * BareCell);
        }
        lo -= Vector2.one * MapPast;
        hi += Vector2.one * MapPast;
        float texel = Mathf.Max(TexelLeast, Mathf.Max(hi.x - lo.x, hi.y - lo.y) / MapMost);
        int wide = Mathf.CeilToInt((hi.x - lo.x) / texel), high = Mathf.CeilToInt((hi.y - lo.y) / texel);
        var rgba = new byte[wide * high * 4];
        void Tread(Vector2 a, Vector2 b, float r, float how)
        {
            const float soft = 0.9f;
            float past = r + soft;
            int x0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, b.x) - past - lo.x) / texel)), x1 = Mathf.Min(wide - 1, Mathf.CeilToInt((Mathf.Max(a.x, b.x) + past - lo.x) / texel));
            int z0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.y, b.y) - past - lo.y) / texel)), z1 = Mathf.Min(high - 1, Mathf.CeilToInt((Mathf.Max(a.y, b.y) + past - lo.y) / texel));
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                {
                    var p = lo + new Vector2(x + 0.5f, z + 0.5f) * texel;
                    float ragged = 0.55f * TestGround.Noise(p.x / 1.7f, p.y / 1.7f, 9801), on = Mathf.Clamp01((past - WornNet.Segment(p, a, b) + ragged) / (2f * soft));
                    int k = (z * wide + x) * 4;
                    rgba[k] = Math.Max(rgba[k], (byte)Mathf.RoundToInt(255f * how * on * on * (3f - 2f * on)));
                }
        }
        foreach (var laid in places)
        {
            foreach (var (line, r) in laid.yards)
                for (int i = 1; i < line.Length; i++) Tread(line[i - 1] + corner, line[i] + corner, r, 0.9f);
            foreach (var h in laid.houses)
            {
                var along = h.Across * (h.lot.wide * 0.5f);
                Tread(h.at - along + corner, h.at + along + corner, h.lot.deep * 0.5f + 0.2f, 0.75f);
            }
            foreach (var s in laid.spots) Tread(s.at + corner, s.at + corner, s.reach + 0.2f, 0.6f);
        }
        return TroddenGiven.To(new VillageGroundMap { corner = lo, texel = texel, width = wide, height = high, rgba = rgba, bare = VillageGroundMap.Trodden(lo, texel, wide, high, rgba) }, places, corner, ground);
    }

    public VillageGroundMap Trodden => trodden;

    public IReadOnlyList<PalmGroves.Palm> Palms(int worldSeed) => null;

    public bool Reefed => false;

    public bool Bare(Vector2 local)
    {
        foreach (var w in worked)
        {
            if (w.Holds(local) && w.bare.Kept(local)) return true;
            if (w.road == null) continue;
            var here = local - corner;
            for (int k = 1; k < w.road.Length; k++)
                if (WornNet.Segment(here, w.road[k - 1], w.road[k]) < WayWorn + WayOff) return true;
        }
        return false;
    }

    public bool StreetWithin(Vector2 local, float away) => ground.StreetWithin(local, away) || Floors.Exists(f => f.Outside(local) < away);

    List<FineArea> floors;
    List<FineArea> Floors => floors ??= Fine(Vector2.zero);

    public List<FineArea> Fine(Vector2 centre)
    {
        var areas = new List<FineArea>();
        foreach (var laid in places)
            foreach (var p in laid.Plan().pads) areas.Add(new FineArea(p.centre + corner + centre, p.wide, p.deep, p.turn));
        return areas;
    }

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        float h = ground.Shape(local, out coral, out rock, out ashore);
        foreach (var w in worked)
            if (w.Holds(local)) h = w.works.Height(local.x - corner.x, local.y - corner.y, h);
        return h;
    }

    public float HeightHere(float x, float z) => Shape(new Vector2(x, z) + corner, out _, out _, out _);

    public IReadOnlyList<WornPath> WornPaths(int seed)
    {
        var all = new List<WornPath>(ground.WornPaths(seed));
        all.AddRange(ways);
        return all;
    }

    public MadeLook UnderAt(Vector2 local, out float sand) => ground.UnderAt(local, out sand);

    public Vector3 WayAt(Vector2 local) => ground.WayAt(local);

    public Color Look(MadeLook look) => ground.Look(look);

    public Color Look(MadeLook look, Vector2 local) => ground.Look(look, local);

    public Color LookAt(Vector2 local) => ground.LookAt(local);

    public MadeLook GroundAt(Vector2 local) => ground.GroundAt(local);

    public Color Stone(IslandRocks.Kind kind) => ground.Stone(kind);

    public StoneWear Wears(IslandRocks.Kind kind) => RockForm.WearOf(ground, kind);

    public float Peak => ground.Peak;
}
