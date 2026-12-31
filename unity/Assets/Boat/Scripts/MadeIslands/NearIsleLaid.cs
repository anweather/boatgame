using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The near isle as a game world holds it (#1571, D61): its ground on the plan's own grid (NearIsleHanded.Ground) with the near village as it is made laid on that very ground (NearVillageMade.Lay on the grid's heights, so a thing stands on what is drawn and walked), in the isle's own frame, metres round its middle, x east and z north. It hands the islands' plan its trodden ground, worn ways, palms and bare places (ILaidLand). Nothing is worked out before somebody asks: handing it in makes the isle's shape and no more.
public sealed class NearIsleLaid : IMadeGround, IStoneWears, ILaidLand
{
    public const string Flag = "-near-isle";
    public const float Around = 0.7f, WayOff = 0.35f, BareCell = 0.5f;

    public static readonly (float u0, float v0, float u1, float v1)[] Works = { (-46.5f, -20f, -26f, 30f), (26f, -23f, 58f, 4f), (-43f, -32f, 25f, -26.6f) };

    public static bool On => CommandLine.Has(Flag);

    public readonly MadeGround ground = NearIsleHanded.Ground();
    readonly Lazy<HomeVillagePlan> plan;
    readonly Lazy<VillageGroundMap> trodden;
    readonly Lazy<(KeptGround all, KeptGround built)> bare;
    readonly object gate = new();
    List<PalmGroves.Palm> palms;
    int palmsOf = int.MinValue;

    public NearIsleLaid()
    {
        plan = new Lazy<HomeVillagePlan>(() => NearVillageMade.Lay(new OnTheGrid(ground)));
        trodden = new Lazy<VillageGroundMap>(MakeTrodden);
        bare = new Lazy<(KeptGround, KeptGround)>(() => (MakeBare(true), MakeBare(false)));
    }

    public HomeVillagePlan Plan => plan.Value;

    public bool Asked => plan.IsValueCreated;

    public static Vector2 ToIsle(Vector2 village) => NearIsle.Isle.site.ToIsland(village);

    sealed class OnTheGrid : ISettlementGround
    {
        readonly MadeGround ground;
        readonly ISettlementGround of = NearIsle.Isle.VillageGround(NearIsle.RecipeSeed);

        public OnTheGrid(MadeGround ground) => this.ground = ground;

        public int Seed => of.Seed;
        public SettlementBounds Bounds => of.Bounds;
        public float Water => of.Water;
        public Vector2 Weather => of.Weather;
        public SiteMarks Marks { get; } = new SiteMarks().Point(NearVillage.Fire, ToIsle(Vector2.zero)).Point(NearVillage.SeaWay, NearIsle.Isle.site.IslandWay(Vector2.up)).Number(NearVillage.Level, NearVillageGround.Level).Number(NearVillage.Round, NearVillageGround.Round)
            .Point(NearVillage.Landing, ToIsle(new Vector2(0f, NearVillageGround.Shore - 4f))).Point(NearVillage.Pans, ToIsle(NearVillageGround.Pans));

        public float Height(float x, float z) => ground.Shape(new Vector2(x, z), out _, out _, out _);

        Vector2 Site(float x, float z) => NearIsle.Isle.site.ToSite(new Vector2(x, z));

        public float WaterAt(float x, float z) => of.WaterAt(Site(x, z).x, Site(x, z).y);
        public bool Wet(float x, float z) => of.Wet(Site(x, z).x, Site(x, z).y);
        public TestLook Look(float x, float z) => of.Look(Site(x, z).x, Site(x, z).y);
    }

    VillageGroundMap MakeTrodden()
    {
        var map = HomeVillageGround.Of(Plan, WorksReach());
        for (int j = 0; j < map.height; j++)
            for (int i = 0; i < map.width; i++)
            {
                var at = Plan.site.Local(map.Centre(i, j));
                int k = (j * map.width + i) * 4;
                map.rgba[k] = Math.Max(map.rgba[k], (byte)Mathf.RoundToInt(WorksTrod * 255f * InWorks(at)));
            }
        return TroddenGiven.To(new VillageGroundMap { corner = map.corner, texel = map.texel, width = map.width, height = map.height, rgba = map.rgba, bare = VillageGroundMap.Trodden(map.corner, map.texel, map.width, map.height, map.rgba) }, Plan, Vector2.zero, ground);
    }

    public const float WorksTrod = 200f / 255f, WorksFade = 2.2f, WorksRagged = 1.6f;

    static IEnumerable<(Vector2 at, float reach)> WorksReach()
    {
        foreach (var (u0, v0, u1, v1) in Works)
            foreach (var corner in new[] { new Vector2(u0, v0), new Vector2(u1, v0), new Vector2(u0, v1), new Vector2(u1, v1) }) yield return (ToIsle(corner), WorksFade + WorksRagged);
    }

    public static float InWorks(Vector2 at)
    {
        float most = 0f;
        foreach (var (u0, v0, u1, v1) in Works)
        {
            float past = Mathf.Max(Mathf.Max(u0 - at.x, at.x - u1), Mathf.Max(v0 - at.y, at.y - v1));
            if (past >= WorksFade + WorksRagged) continue;
            float ragged = WorksRagged * (0.7f * SettlementSums.Noise(at.x / 5.3f, at.y / 5.3f, 6371) + 0.3f * SettlementSums.Noise(at.x / 1.7f, at.y / 1.7f, 6372));
            most = Mathf.Max(most, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((WorksFade - past - ragged) / (2f * WorksFade))));
        }
        return most;
    }

    KeptGround MakeBare(bool ways)
    {
        float reach = NearIsle.Radius * NearIsle.Stretch * 1.5f;
        var kept = new KeptGround(Vector2.one * -reach, Vector2.one * reach, BareCell);
        void Round(Vector2 at, float r)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt((at.x - r - kept.from.x) / BareCell)), x1 = Mathf.Min(kept.wide - 1, Mathf.CeilToInt((at.x + r - kept.from.x) / BareCell));
            int z0 = Mathf.Max(0, Mathf.FloorToInt((at.y - r - kept.from.y) / BareCell)), z1 = Mathf.Min(kept.deep - 1, Mathf.CeilToInt((at.y + r - kept.from.y) / BareCell));
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                    if ((kept.from + new Vector2(x, z) * BareCell - at).sqrMagnitude <= r * r) kept.cells[z * kept.wide + x] = 255;
        }
        var site = Plan.site;
        foreach (var w in Plan.ways.Where(_ => ways))
            for (int i = 1; i < w.line.Length; i++)
            {
                int n = Mathf.Max(1, Mathf.CeilToInt((w.line[i] - w.line[i - 1]).magnitude / BareCell));
                for (int k = 0; k <= n; k++) Round(Vector2.Lerp(w.line[i - 1], w.line[i], (float)k / n), w.wide * 0.5f + WayOff);
            }
        void Box(Vector2 at, Vector2 front, float across, float along) => kept.Mark(at, front, across + 2f * Around, along + 2f * Around);
        foreach (var h in Plan.huts) Box(h.at, h.Front, h.wide + 1f, h.deep + 1f);
        foreach (var p in Plan.pieces) Box(p.at, p.Along, p.half.x * 2f, p.half.y * 2f);
        foreach (var s in Plan.shore) Box(s.at, s.Along, s.wide, s.lng);
        foreach (var (u0, v0, u1, v1) in Works) Box(site.At((u0 + u1) * 0.5f, (v0 + v1) * 0.5f), site.toSea, u1 - u0, v1 - v0);
        Box(site.At(NearVillageMade.HammocksU, NearVillageMade.HammocksV), site.toSea, NearVillageMade.HammocksWide + 1f, NearVillageMade.HammocksDeep + 1f);
        Round(site.middle, HomeVillage.FireClear + 2f);
        Round(site.At(NearVillageMade.Green.x, NearVillageMade.Green.y), 4f);
        Round(site.At(NearVillageMade.Well.x, NearVillageMade.Well.y), 2.6f);
        Round(site.At(NearVillageMade.Summit.x, NearVillageMade.Summit.y), 9f);
        if (TrailsToViews.On) foreach (var (at, wide) in NearIsleTrail.Rounds()) Round(site.At(at.x, at.y), wide);
        foreach (float bearing in NearIsleFinds.Bearings)
        {
            var at = NearIsleFinds.Ashore(Plan, bearing, 1.2f);
            Round(site.At(at.x, at.y), 5f);
        }
        return kept;
    }

    public bool Reefed => true;

    public VillageGroundMap Trodden => trodden.Value;

    public bool Bare(Vector2 local) => bare.Value.all.Kept(local);

    public bool Grassless(Vector2 local) => bare.Value.built.Kept(local);

    public IReadOnlyList<PalmGroves.Palm> Palms(int worldSeed)
    {
        lock (gate)
        {
            if (palms != null && palmsOf == worldSeed) return palms;
            palms = NearIslePalms.Of(Plan, ground, worldSeed);
            palmsOf = worldSeed;
            return palms;
        }
    }

    public IReadOnlyList<WornPath> WornPaths(int seed) => HomeVillageGround.Paths(Plan);

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore) => ground.Shape(local, out coral, out rock, out ashore);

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
