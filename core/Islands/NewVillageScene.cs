// The new village on its new home at a moment, as the kit bench can picture it (S09; tools/kit-bench/README.md, scene): key new-village:<seed>:<days since the landing>[:<crew>], a crew of NewVillageTool.Crew's. The ground is the island's own with the pads of the homes begun, its trodden places and its palms (none on what is laid, and fewer about the homes and the way as they rise: felled for these pictures only); the camp, the timber and each home as far as it is raised are the game's own (NewHomeStands). The key new-village:door:<day>@<hour> (they landed at three in the afternoon of day 0; or 3.4@11, as much raised as at that moment of day 3 with its people as at eleven, for a film; or :<days> alone, with nobody there) is the Evening Door with its rock, as the game holds it (NewHomeLaid). The key new-village:landing:<seconds>@<hour> is so many seconds after (or, less than nought, before) the crossing's people are handed to the new home at that hour, with the ship, the rope and everybody as they come ashore (WholeWay). The ground's own frame is the island's, moved so that none of it is below nought (Shift).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class NewVillageScene : ITestGround
{
    public const string Prefix = "new-village:";
    public const string Door = "door", Landing = "landing";
    const float PalmsWithin = 330f, FringeWide = 0.6f;

    public readonly NewHome home;
    public readonly NewVillagePlan plan;
    public readonly VillageRising rising;
    public readonly Vector2 shift;
    readonly ISettlementGround ground;
    readonly TestPalette palette;
    HomeVillagePlan V => plan.village;

    public static NewVillageScene Of(string key)
    {
        var parts = key.Substring(Prefix.Length).Split(':');
        if (parts[0] == Landing) return TheyLand(parts[1]);
        if (parts[0] == Door) return OnTheDoor(parts[1], parts.Length > 2 ? parts[2].Replace('_', ' ') : "brings timber");
        return new NewVillageScene(int.Parse(parts[0], CultureInfo.InvariantCulture), double.Parse(parts[1], CultureInfo.InvariantCulture), parts.Length > 2 ? parts[2].Replace('_', ' ') : "brings timber");
    }

    static readonly Lazy<(DoorRock rock, EveningDoorIsle isle, NewHomeLaid laid)> door = new(() =>
    {
        string folder = Files(EveningDoorHanded.FolderName);
        var rock = DoorRock.Read(folder);
        var isle = EveningDoorHanded.Read(folder, rock);
        return (rock, isle, NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle)));
    });

    static string Files(string name)
    {
        foreach (var from in new[] { AppContext.BaseDirectory, System.IO.Directory.GetCurrentDirectory() })
            for (var d = new System.IO.DirectoryInfo(from); d != null; d = d.Parent)
            {
                var at = System.IO.Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", name);
                if (System.IO.Directory.Exists(at)) return at;
            }
        throw new System.IO.DirectoryNotFoundException(name);
    }

    public static NewHomeLaid LaidOnTheDoor => door.Value.laid;

    public DoorRock Rock => laid == null ? null : door.Value.rock;

    public readonly NewHomeLaid laid;

    public const float LandedAt = 15f;
    public readonly float hour = float.NaN;
    public readonly int day;

    static NewVillageScene OnTheDoor(string when, string crew)
    {
        int at = when.IndexOf('@');
        if (at < 0) return new NewVillageScene(door.Value.laid, double.Parse(when, CultureInfo.InvariantCulture), crew, 0, float.NaN);
        double days = double.Parse(when.Substring(0, at), CultureInfo.InvariantCulture);
        int day = (int)days;
        float hour = float.Parse(when.Substring(at + 1), CultureInfo.InvariantCulture);
        return new NewVillageScene(door.Value.laid, days == day ? day + (hour - LandedAt) / 24.0 : days - LandedAt / 24.0, crew, day, hour);
    }

    public readonly WholeWay way;

    static NewVillageScene TheyLand(string when)
    {
        int at = when.IndexOf('@');
        float after = float.Parse(when.Substring(0, at), CultureInfo.InvariantCulture), hour = float.Parse(when.Substring(at + 1), CultureInfo.InvariantCulture);
        string people = PeopleFolder();
        string Read(string name) => System.IO.File.ReadAllText(System.IO.Path.Combine(people, name));
        var rows = new PeopleRows(Read("people.txt"), Read("parts.txt"));
        var frames = PersonFrame.Read(Read("bodies.txt"));
        WholeWay Told(double begins, double until, bool keeps)
        {
            var w = new WholeWay(5, door.Value.laid, rows, frames, begins, Vector2.one * EveningDoorPlace.Half) { keeps = keeps };
            if (Environment.GetEnvironmentVariable("BENCH_POT") == "1") w.told.pot = new PotAboard();
            w.AboardAlready(WholeWay.AtSea + WholeWay.ThroughTheArch - 1.0);
            while (keeps ? w.world < until : double.IsInfinity(w.HandedAt)) w.Step(0.1);
            return w;
        }
        double handed = 20 * WholeWay.Day + hour * WholeWay.Hour, begins = handed;
        for (int k = 0; k < 2; k++) begins += handed - Told(begins, 0.0, false).HandedAt;
        var way = Told(begins, handed + Math.Max(after, 0f) + 40.0, true);
        double shown = handed + after;
        way.Show(shown);
        return new NewVillageScene(door.Value.laid, way, shown);
    }

    static string PeopleFolder()
    {
        string streaming = Files(EveningDoorHanded.FolderName);
        return System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(streaming)), "Boat", "People");
    }

    NewVillageScene(NewHomeLaid laid, WholeWay way, double shown) : this(laid, (shown - way.HandedAt) / 1200.0, null, (int)(shown / WholeWay.Day), (float)(shown % WholeWay.Day) / WholeWay.Hour, way.deeds)
    {
        this.way = way;
    }

    public double Dawn => (day - LandedAt / 24.0) * 1200.0;

    NewVillageScene(NewHomeLaid laid, double days, string crew, int day, float hour, RisingDeeds told = null) : this(laid.isle.Home(NewHomeLaid.Seed), laid.isle.VillageGround(NewHomeLaid.Seed), days, crew, laid.Plan, told)
    {
        this.laid = laid;
        this.day = day;
        this.hour = hour;
        shift = Vector2.one * EveningDoorPlace.Half;
        heights = doorHeights.Value;
        trod = new float[TrodSide * TrodSide];
        System.Threading.Tasks.Parallel.For(0, TrodSide, j =>
        {
            for (int i = 0; i < TrodSide; i++) trod[j * TrodSide + i] = laid.Worn(trodFrom + new Vector2(i, j) * TrodStep, rising);
        });
    }

    const int Points = 1281, TrodSide = 1000;
    const float TrodStep = 0.25f;
    static readonly Vector2 trodFrom = new(190f, -125f);
    readonly float[] heights, trod;

    static readonly Lazy<float[]> doorHeights = new(() =>
    {
        var h = new float[Points * Points];
        var file = new System.IO.FileInfo(System.IO.Path.Combine(Files(EveningDoorHanded.FolderName), "island.bin"));
        string kept = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"evening-door-heights-{file.Length}-{file.LastWriteTimeUtc.Ticks}.bin");
        if (System.IO.File.Exists(kept))
        {
            Buffer.BlockCopy(System.IO.File.ReadAllBytes(kept), 0, h, 0, h.Length * 4);
            return h;
        }
        _ = door.Value.laid.Ground(Vector2.zero);
        System.Threading.Tasks.Parallel.For(0, Points, j =>
        {
            for (int i = 0; i < Points; i++) h[j * Points + i] = door.Value.laid.Ground(new Vector2(i, j) - Vector2.one * EveningDoorPlace.Half);
        });
        var bytes = new byte[h.Length * 4];
        Buffer.BlockCopy(h, 0, bytes, 0, bytes.Length);
        string half = kept + "." + Environment.ProcessId;
        System.IO.File.WriteAllBytes(half, bytes);
        System.IO.File.Move(half, kept, true);
        return h;
    });

    static float Between(float[] of, int side, float u, float v)
    {
        u = Mathf.Clamp(u, 0f, side - 1.001f);
        v = Mathf.Clamp(v, 0f, side - 1.001f);
        int i = (int)u, j = (int)v, k = j * side + i;
        return Mathf.Lerp(Mathf.Lerp(of[k], of[k + 1], u - i), Mathf.Lerp(of[k + side], of[k + side + 1], u - i), v - j);
    }

    static NewHome Found(int seed)
    {
        return NewVillageTool.HomeOf(seed);
    }

    public NewVillageScene(int seed, double days, string crew) : this(Found(seed), null, days, crew)
    {
    }

    public NewVillageScene(NewHome home, ISettlementGround on, double days, string crew, NewVillagePlan stands = null, RisingDeeds told = null)
    {
        this.home = home;
        var deeds = told ?? NewVillageTool.Crew(crew);
        ground = on ?? NewVillage.Ground(home);
        plan = stands ?? NewVillage.Lay(ground, deeds.works);
        rising = VillageRising.At(told == null ? days * 1200.0 : told.FirstLanding + days * 1200.0, deeds, null, plan.places);
        shift = Vector2.one * (Size * 0.5f) - (V.site.middle + home.landing.shore) * 0.5f;
        var b = home.shape.recipe.biome;
        Color c(IslandGround g) => b.Look(g).colour;
        var low = c(IslandGround.Low);
        palette = new TestPalette(low * 0.85f, Color.Lerp(low, c(IslandGround.Mid), 0.5f), low, new Color(0.47f, 0.37f, 0.25f), new Color(0.6f, 0.52f, 0.38f), c(IslandGround.Beach) * 0.8f, new Color(0.5f, 0.55f, 0.45f), c(IslandGround.High), Color.white, c(IslandGround.Beach));
    }

    public PlaceGlow[] Glows => HomeVillageMade.Places[0].glows;

    public string Key => "new-village";
    public float Size => laid == null ? 1600f : 2f * EveningDoorPlace.Half;
    public float Water => 0f;
    public TestPalette Palette => palette;
    public float WaterAt(float x, float z) => Height(x, z) < 0f ? 0f : float.NegativeInfinity;
    public float Folded(float v) => v;
    public TestGroundScatter Scatter() => new();

    bool Raising(int hut) => rising.Home(hut) >= RisingStage.Ground;

    public float Height(float x, float z)
    {
        if (laid != null) return Between(heights, Points, x, z);
        var p = new Vector2(x, z) - shift;
        foreach (var pad in V.pads)
            if (pad.pad.Outside(p) < 5f) return Raising(pad.hut) ? V.Ground(p) : ground.Height(p.x, p.y);
        return ground.Height(p.x, p.y);
    }

    public float Trodden(Vector2 p)
    {
        if (laid != null) return p.x < trodFrom.x || p.y < trodFrom.y || p.x > trodFrom.x + TrodSide * TrodStep || p.y > trodFrom.y + TrodSide * TrodStep ? 0f : Between(trod, TrodSide, (p.x - trodFrom.x) / TrodStep, (p.y - trodFrom.y) / TrodStep);
        float most = 0f;
        void At(float outside, float share) => most = Mathf.Max(most, Mathf.Clamp01(1f - outside / FringeWide) * share);
        At((p - plan.camp.fire).magnitude - 3.2f, 0.9f);
        foreach (var h in V.huts)
            if (Raising(h.index)) At(h.Outside(p) - 0.7f, 1f);
        bool begun = rising.things[0].Begun;
        foreach (var w in V.ways)
        {
            bool worn = w.hut >= 0 ? Raising(w.hut) : w.kind is HomeWayKind.Landing ? begun : w.kind is HomeWayKind.Work or HomeWayKind.Shed && rising.PeopleHoused > 12;
            if (worn) At(w.Distance(p) - w.wide * 0.5f, 0.6f + 0.4f * w.worn);
        }
        if (begun) At((p - V.site.middle).magnitude - 5.5f, 0.95f);
        return most;
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        var p = new Vector2(x, z) - shift;
        float bare = Trodden(p);
        var g = home.shape.GroundAt(p);
        float sand = g == IslandGround.Beach || height < 2f ? 1f : 0f;
        if (height < 0.12f) return new TestLook(0f, height > -0.4f ? 1f : 0f, 0f, 0f, 0f, sand: height > -0.4f ? 0f : 1f);
        var look = g is IslandGround.High or IslandGround.Cliff ? SettlementLooks.Of(g) : default;
        if (g == IslandGround.Road) bare = Mathf.Max(bare, 0.85f);
        float keep = 1f - bare;
        return new TestLook(0f, 0f, 0f, bare * (1f - sand * 0.7f), look.lush + 0.5f + 0.5f * TestGround.Noise(x / 9f, z / 9f, 9601), 0f, look.rock * keep, 0f, sand * (1f - bare * 0.3f));
    }

    static Vector3 Flat(Vector2 p, float y) => new(p.x, y, p.y);

    List<(KitRecipe recipe, Vector3 corner, float turn)> pieces;

    public List<(KitRecipe recipe, Vector3 corner, float turn)> Pieces => pieces ??= NewHomeStands.At(plan, rising).ConvertAll(s =>
    {
        var r = s.make();
        if (!float.IsNaN(hour) && !NewHomeEvening.Lit(s, hour)) r.glows.RemoveAll(g => g.look == CityLooks.Glow);
        return (r, s.corner + Flat(shift, 0f), s.turn);
    });

    public KitMesh Near()
    {
        var mesh = KitMesh.Made();
        foreach (var (recipe, corner, turn) in Pieces) mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
        return mesh;
    }

    public IEnumerable<GrownPalm> Palms()
    {
        var middle = (V.site.middle + home.landing.shore) * 0.5f;
        var growth = laid == null ? IslandGrowth.For(home.shape, home.sites, home.worldSeed, WorldSites.WeatherFrom(home.worldSeed)) : EveningDoorHanded.Growth(laid.isle, home.worldSeed);
        foreach (var tile in growth.Near(middle, PalmsWithin))
            foreach (var palm in tile.palms)
                if ((palm.Foot - middle).magnitude < PalmsWithin && Clear(palm.Foot) && !Felled(palm.Foot))
                    if (laid == null || !(Rock.Ground(palm.Foot, out _, out bool rocky) && rocky)) yield return new GrownPalm { foot = palm.foot + Flat(shift, 0f), height = palm.height, lean = palm.lean, leanTurn = palm.leanTurn, coastal = palm.coastal };
    }

    public IEnumerable<(Vector3 foot, float high, bool sitting, float turn, int seed)> People()
    {
        var on = rising.things.Find(t => t.kind == RisingKind.Home && t.Begun && !t.Whole);
        int n = 0;
        foreach (var s in plan.camp.Sleepers())
        {
            if (!rising.Landed(s.hut)) continue;
            int k = n++;
            float U(int salt) => 0.5f + 0.5f * TestGround.Hash(k, salt, 9641);
            Vector2 at, look;
            bool sits = false;
            if (rising.Housed(s.hut))
            {
                var h = V.huts[s.hut];
                bool out_ = k % 3 != 0;
                at = out_ ? h.DoorOut + h.Front * (0.8f + 2f * U(1)) + h.Across * (3f * U(2) - 1.5f) : V.site.middle + HomeVillageSite.Compass(k * 47f) * 3.4f;
                look = out_ ? h.at : V.site.middle;
                sits = !out_;
            }
            else if (on != null && s.age == HomeAge.Grown)
            {
                var h = V.huts[on.which];
                at = h.at + HomeVillageSite.Compass(h.doorTo + k * 53f) * (Mathf.Max(h.wide, h.deep) * 0.5f + 0.7f + U(1));
                look = h.at;
            }
            else if (k % 4 == 3)
            {
                var stack = plan.camp.stacks[k / 4 % plan.camp.stacks.Count];
                at = stack.at + (stack.at - plan.camp.fire).normalized * 1.1f;
                look = stack.at;
            }
            else
            {
                at = plan.camp.fire + HomeVillageSite.Compass(k * 360f / 14f + 12f * U(1)) * (2.7f + 0.9f * U(2));
                look = plan.camp.fire;
                sits = k % 5 != 1;
            }
            var d = look - at;
            yield return (Flat(at + shift, V.Ground(at)), s.age == HomeAge.Child ? 1.15f : s.age == HomeAge.Old ? 1.58f : 1.72f, sits, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, k);
        }
    }

    public bool Stands(Vector2 p) => Clear(p) && !Felled(p);

    bool Felled(Vector2 p)
    {
        if (!rising.things[0].Begun) return false;
        float home = Mathf.Clamp01(1.6f - (p - V.site.middle).magnitude / 60f), way = Mathf.Clamp01(1.5f - HomeWay.Segment(p, V.site.middle, this.home.landing.shore) / 12f);
        float share = Mathf.Max(home, way) * (0.62f + 0.3f * rising.PeopleHoused / 24f);
        return 0.5f + 0.5f * TestGround.Hash(Mathf.RoundToInt(p.x * 7f), Mathf.RoundToInt(p.y * 7f), 9631) < share;
    }

    bool Clear(Vector2 p)
    {
        foreach (var h in V.huts)
            if (h.Outside(p) < 3f) return false;
        foreach (var w in V.ways)
            if (w.Distance(p) < 1.6f) return false;
        foreach (var piece in V.pieces)
            if (piece.keep > 0f && piece.Outside(p) < 1.5f) return false;
        foreach (var s in V.shore)
            if (s.Outside(p) < 1f) return false;
        return (p - plan.camp.fire).magnitude > NewCamp.Round && (p - V.site.middle).magnitude > 8f;
    }
}
