using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using UnityEngine;

// The sea bench's inputs from the game's own plain code: what Sea, SeaFoam, SmallWaves, CalmWater, Sky and AirShown hand the sea's shaders each frame, worked out for one eye, clock, hour and weather (SeaWaves, SeaMemory's pasts, SeaPublished, SeaTextures, SeaRings, SeaDrift, FarWaves, WindGusts, Swells, SwellBend, StormSwell, Breakers, WeatherHere, Air, WhirlpoolWaters), written beside the sky bench's inputs as raw floats and sea.json for tools/sea-bench/bench.mjs. Usage: seainputs <folder> name=value...: sky=<the sky bench's inputs folder> seed world hour x z eye yaw weather=<as the golden views' file> breeze=1 (the first trip's steady breeze) foam=<played|held> foam-seconds foam-step detail.
public static class SeaInputs
{
    const float SunIntensity = 1.25f, FineStep = 0.5f, FineHalf = 48f, Growth = 1.07f, ClearMurk = 1f, SnapSteps = 2f;
    const int FoamSide = 1024, SmallSide = 256;
    const float FoamTexel = 0.5f, FoamLife = 9f, FoamRate = 5f, FoamFresh = 1.2f, FoamSmall = 0.8f, StreaksFrom = 4f, StreaksFull = 6.5f, StreakLasts = 8f, OffStreakFades = 3f, FoamDrift = 0.03f;
    static readonly float[] SmallSizes = { 37f, 7.3f, 1.45f };
    const float SmallLongest = 3.5f;
    const double SmallLoop = 120.0;
    static readonly Color SunBase = new(1f, 0.95f, 0.86f);

    static string folder;
    static Vector3 sunWay;
    static readonly List<string> textures = new(), globals = new();
    static readonly Dictionary<string, string> given = new();

    static float Number(string name, float otherwise) => given.TryGetValue(name, out var v) ? float.Parse(v, CultureInfo.InvariantCulture) : otherwise;

    public static int Main(string[] args)
    {
        if (args.Length < 2 || args[0] != "many") return One(args);
        foreach (var line in File.ReadLines(args[1]))
        {
            if (line.Trim().Length == 0) continue;
            textures.Clear();
            globals.Clear();
            given.Clear();
            One(line.Split('\t'));
        }
        return 0;
    }

    static int One(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Error.WriteLine("usage: seainputs <folder> sky=<folder> [name=value ...]");
            return 2;
        }
        if (args[0] == "landing-sand") return LandingSandLaid.Write(args[1], args.Length > 2);
        if (args[0] == "sand") return SandLaid.Frames(args);
        if (args[0] == "beach") return BeachLand.Make(args[1], args[2], int.Parse(args[3], CultureInfo.InvariantCulture), args.Length > 4 ? args[4] : "woken", args.Length > 5 ? float.Parse(args[5], CultureInfo.InvariantCulture) : 0f, args.Length > 6 ? float.Parse(args[6], CultureInfo.InvariantCulture) : 0f);
        folder = args[0];
        for (int i = 1; i < args.Length; i++)
        {
            int at = args[i].IndexOf('=');
            given[args[i].Substring(0, at)] = args[i].Substring(at + 1);
        }
        Directory.CreateDirectory(folder);
        PlanFacesFilled.Fill();
        int seed = (int)Number("seed", 1f);
        IslandPlan.FocusSeed = seed;
        double world = double.Parse(given.GetValueOrDefault("world", "2400"), CultureInfo.InvariantCulture);
        float hour = Number("hour", 12f), yaw = Number("yaw", 0f) * Mathf.Deg2Rad;
        var eye = new Vector3(Number("x", 0f), Number("eye", 1.7f), Number("z", 0f));
        var held = HeldWeather.Read(given.GetValueOrDefault("weather", ""));
        var sky = JsonDocument.Parse(File.ReadAllText(Path.Combine(given["sky"], "inputs.json"))).RootElement.GetProperty("globals");

        var at2 = new Vector2(eye.x, eye.z);
        var pace = PaceSettings.Default;
        if (Environment.GetEnvironmentVariable("BENCH_AS_PLAYED") != "1") (pace[FairStart.Minutes], pace[Fog.FogDays]) = (0f, 1f);
        double weatherNow = pace.Weather(world);
        var steering = WeatherCells.Steering(seed) * 8f;
        var drifted = new Vector2((float)(steering.x * weatherNow), (float)(steering.y * weatherNow));
        var systems = new WeatherCells.Systems();
        held.Now(seed, weatherNow, pace, at2, systems);
        var here = held.Everywhere ?? WeatherCells.At(seed, at2, drifted, systems);
        if (Number("storm-sea", 0f) > 0f) StormsOnTheSea(systems, at2);
        var breezeOver = LandAndSeaBreeze.At(seed, at2, hour, pace, here.overcast);
        var ownWind = WeatherCells.Wind(seed, at2, systems, out float still, out float calm);
        var wind = LandAndSeaBreeze.Blow(ownWind, here.storm, breezeOver, still);
        var first = new WeatherHere.FirstBreeze { gustStrikes = double.NaN, until = double.NegativeInfinity };
        if (Number("breeze", 0f) > 0f) first = new WeatherHere.FirstBreeze { toward = given.ContainsKey("gust") ? IslandPlan.Wreck(seed).villageWay : IslandPlan.Home(seed).villageWay, strength = IslandPlan.BreezeStrength, until = double.PositiveInfinity, gustStrikes = given.ContainsKey("gust") ? world - Number("gust", 0f) : double.NaN, gustStrength = StartingWind.GustStrength, gustLeaves = StartingWind.GustLeaves };

        bool drivesSea = held.Wind == null;
        var weather = drivesSea ? WeatherHere.Breeze(WeatherHere.Felt(SeaWeather.Default, wind, here, still, seed, weatherNow, pace), world, first) : SeaWeather.OfWind(held.Wind.Value);
        if (given.TryGetValue("wind-to", out var to))
        {
            float r = float.Parse(to, CultureInfo.InvariantCulture) * Mathf.Deg2Rad;
            weather.windToward = new Vector2(Mathf.Sin(r), Mathf.Cos(r));
        }

        var ahead = given.ContainsKey("craft-half") ? Vector2.zero : new Vector2(Mathf.Sin(yaw), Mathf.Cos(yaw)) * Mathf.Min(FineHalf * 0.4f, 20f);
        float snap = FineStep * SnapSteps;
        double ox = Mathf.Round((eye.x + ahead.x) / snap) * snap, oz = Mathf.Round((eye.z + ahead.y) / snap) * snap;

        var waves = new SeaWaves();
        waves.Bank(seed);
        var bend = new SwellBend();
        bend.Find(seed, at2, weather.swellToward);
        waves.bend = weather.swellHeight > 0.01f ? bend : null;
        var storms = new StormSwell();
        if (drivesSea) storms.Find(seed, weatherNow, pace, at2);
        waves.storms = storms.count > 0 ? storms : null;
        Lee(waves, seed, world, weather, at2);
        var energy = new float[SeaWaves.BankSize];
        if (drivesSea)
        {
            var scratch = new float[SeaWaves.BankSize];
            var pastSystems = new WeatherCells.Systems();
            var over = held.StormOver(seed, at2);
            waves.Remembered(t => WeatherHere.Past(weather, t, seed, at2, 1f, held.Everywhere, over, pastSystems, pace, first, 0f), Math.Floor(world), energy, scratch);
        }
        else waves.WindSea(weather, energy);
        waves.Set(energy, weather);
        waves.Advance(world, ox, oz);

        Waves(waves, seed, weather, ox, oz);
        if (Number("surf", 0f) > 0f)
            foreach (var (name, v) in Surfs(waves)) Global(name, v);
        if (given.GetValueOrDefault("bed", "") == "home") Bed(seed, waves);
        var whales = given.ContainsKey("whale") ? new WhaleLaid(seed, at2, (name, otherwise) => given.GetValueOrDefault(name, otherwise)) : null;
        float Swell(Vector2 at) => waves.Sample(at - new Vector2((float)ox, (float)oz)).height;
        float SwellThen(Vector2 at, float later)
        {
            waves.Advance(world + later, ox, oz);
            float high = Swell(at);
            waves.Advance(world, ox, oz);
            return high;
        }
        if (whales != null)
        {
            var gusts = new WindGusts();
            gusts.Set(seed, world);
            whales.Lay(eye, weather.Wind * gusts.At(eye, weather.gusts), Number("whale-pixels", 540f), Number("fov", 60f), Swell);
            lifted = at => whales.water.HeightAt(at);
        }
        else lifted = null;
        eye.y += Boat(waves, at2, ox, oz, (int)Number("wake-steps", 480f));
        if (whales != null) Whales(whales);
        UnderWater.Laid under = null;
        if (given.ContainsKey("depth"))
        {
            under = UnderWater.At(waves, at2, ox, oz, Number("depth", 0f), Number("since-up", 99f), Number("clear", 0f), Number("teal", 0f), Bedded(), Surfs(waves));
            eye.y = under.eye;
        }
        if (given.ContainsKey("crossing") || given.ContainsKey("isles")) new CrossingLaid(seed, eye, weather.Wind, world, Number("hour", 12f), Number("crossing-pixels", 540f), Number("fov", 60f), Swell, (name, otherwise) => given.GetValueOrDefault(name, otherwise), folder, SwellThen, waves.SignificantHeight, new Vector2((float)ox, (float)oz)).Write(folder);
        Global("_SeaGlow", SeaGlow.Shown(Number("glow", 0f), Number("thick", 1f)));
        Global("_WakeStep3", Mathf.Exp(-WakeStep / 1.2f), SeaGlow.WakeLeft(WakeStep), 1f, 0f);
        Mesh(eye);
        var detailKept = Textures(seed);
        Global("_SeaDetailKept", detailKept);
        float stormHere = StormsMap(seed, at2, drifted, systems, held.Everywhere);
        var (glass, calmOn) = Calmed(seed, at2, world, weather, systems, here, breezeOver, drivesSea && held.Everywhere == null && !held.IsStorm, first, calm);
        Wind(seed, world, weather, stormHere);
        BreezeWater(at2, hour, ownWind, here.storm, pace, held.Everywhere != null);
        Whirls(seed, ox, oz, world);
        if (given.ContainsKey("gust")) Squall(world, first, at2);
        SmallWavesGlobals(seed, world, weather, ox, oz);
        string foam = Foam(waves, eye, world, weather, glass, ox, oz);
        string washed = Washed(waves, world, ox, oz);
        string spray = Sprayed(seed, waves, eye, yaw, world, weather, ox, oz);
        string puffs = Puffs(seed, eye, yaw, world, weather, drifted, systems);
        Material();
        LightAndAir(sky, held.Everywhere != null, here, hour, at2, seed, weatherNow, pace, held, first);
        if (under != null && given.TryGetValue("afloat", out var floats))
        {
            var raft = Array.ConvertAll(floats.Split(','), v => float.Parse(v, CultureInfo.InvariantCulture));
            Global("_BenchAfloatHigh", under.high(new Vector2(raft[0], raft[1])));
        }
        under?.Write(Global, sunWay, yaw, Number("pitch", 0f) * Mathf.Deg2Rad, Number("fov", 60f), Number("aspect", 16f / 9f));
        Global("_EffectTime", EffectClock.Wrapped(world));
        Global("_EffectLoop", (float)EffectClock.Loop);
        Global("_WorldSpaceCameraPos", eye.x, eye.y, eye.z);
        Global("unity_ObjectToWorld", 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, (float)ox, 0f, (float)oz, 1f);

        var sb = new StringBuilder("{\n");
        sb.Append($"  \"weather\": {{ \"wind\": {F(weather.windStrength)}, \"speed\": {F(weather.WindSpeed)}, \"toward\": {F(Mathf.Repeat(Mathf.Atan2(weather.windToward.x, weather.windToward.y) * Mathf.Rad2Deg, 360f))}, \"gusts\": {F(weather.gusts)}, \"swell\": {F(weather.swellHeight)}, \"swellLength\": {F(weather.swellLength)}, \"storm\": {F(here.storm)}, \"overcast\": {F(here.Seen.overcast)}, \"significant\": {F(waves.SignificantHeight)}, \"drawn\": {waves.drawn}, \"stormSwells\": {storms.count}, \"glass\": {F(glass)}, \"calm\": {(calmOn ? "true" : "false")} }},\n");
        sb.Append($"  \"foam\": {foam},\n");
        sb.Append($"  \"washed\": {washed},\n");
        sb.Append($"  \"spray\": [{spray}],\n");
        sb.Append($"  \"puffs\": [{puffs}],\n");
        sb.Append("  \"textures\": {\n").Append(string.Join(",\n", textures)).Append("\n  },\n");
        sb.Append("  \"globals\": {\n").Append(string.Join(",\n", globals)).Append("\n  }\n}\n");
        File.WriteAllText(Path.Combine(folder, "sea.json"), sb.ToString());
        return 0;
    }

    static void Waves(SeaWaves w, int seed, SeaWeather weather, double ox, double oz)
    {
        Vector4[] a = new Vector4[SeaWaves.MaxDrawn], b = new Vector4[SeaWaves.MaxDrawn], seam = new Vector4[SeaWaves.MaxDrawn];
        SeaPublished.Waves(w, a, b, seam);
        Global("_SeaWaveSetA", a);
        Global("_SeaWaveSetB", b);
        Global("_SeaWaveSeam", seam);
        Global("_SeaSeam", SeaPublished.Seam(w, ox));
        var packed = new float[SwellBend.MostIslands * SwellBend.NumbersPerIsland * 4];
        var shown = new Vector4[SwellBend.MostIslands * SwellBend.NumbersPerIsland];
        if (w.bend != null) w.bend.Pack(packed);
        SeaPublished.Spread(packed, shown);
        Global("_SeaBend", shown);
        packed = new float[StormSwell.MostSwells * StormSwell.NumbersPerSwell];
        shown = new Vector4[packed.Length / 4];
        if (w.storms != null) w.storms.Pack(packed);
        SeaPublished.Spread(packed, shown);
        Global("_SeaStormBend", shown);
        Global("_SeaWaveCount", (float)w.drawn);
        var picked = new int[FarWaves.PickMost];
        Vector4[] farA = new Vector4[FarWaves.PickMost], farB = new Vector4[FarWaves.PickMost];
        int count = FarWaves.Pick(a, b, w.drawn, (int)Number("detail", 1f), picked);
        FarWaves.Packed(a, b, picked, count, farA, farB);
        if (SeaFromHigh.Drawn(Number("blue", 0f), Number("eye", 1.7f)))
        {
            var crossing = new SeaFromHigh.Crossing();
            crossing.Follow(weather.windToward, w.SignificantHeight, 0f);
            count = crossing.Into(w.SignificantHeight, Number("world", 0f), ox, oz, farA, farB, count);
        }
        Global("_SeaFromHigh", SeaFromHigh.Packed(Number("blue", 0f), Number("eye", 1.7f)));
        Global("_SeaFarA", farA);
        Global("_SeaFarB", farB);
        Global("_SeaFarWaves", FarWaves.Packed(count, true));
        Global("_SeaFarCaps", FarWaves.Caps);
        Global("_SeaFarPixels", FarWaves.Pixels);
        Global("_SeaHs", w.SignificantHeight);
        Global("_SeaMurk", SeaDrift.Murk(ClearMurk, w.SignificantHeight));
        Global("_SeaLevel", 0f);
    }

    static void Lee(SeaWaves w, int seed, double world, SeaWeather weather, Vector2 at)
    {
        var shadow = new WindShadow();
        bool on = Number("lee", 0f) > 0f;
        if (on)
        {
            shadow.Gather(seed, at);
            shadow.Blow(weather.windToward, weather.windStrength, 1f, world);
        }
        w.windShadow = on && shadow.count > 0 ? shadow : null;
        var hills = new Vector4[WindShadow.MostShown * WindShadow.NumbersPerHill];
        shadow.Pack(hills);
        Global("_SeaWindLee", shadow.Shown(w.windShadow != null));
        Global("_SeaWindLeeWay", shadow.Way);
        Global("_SeaWindLeeHills", hills);
    }

    static void Mesh(Vector3 eye)
    {
        float height = SeaRings.HeightStep(eye.y), reach = SeaRings.ReachFor(WorldShapes.Now);
        var (positions, triangles, _) = SeaRings.Grid(SeaRings.Stops(FineStep, FineHalf, reach, Growth, height));
        var corners = new float[positions.Length * 8];
        for (int i = 0; i < positions.Length; i++)
        {
            corners[i * 8] = positions[i].x;
            corners[i * 8 + 1] = positions[i].y;
            corners[i * 8 + 2] = positions[i].z;
            corners[i * 8 + 4] = 1f;
        }
        Raw("sea-vertices.bin", corners);
        var bytes = new byte[triangles.Length * 4];
        Buffer.BlockCopy(triangles, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "sea-triangles.bin"), bytes);
        Global("_SeaFine", FineStep, FineHalf, Growth, height);
        Global("_SeaFar", Reach.SeaReach, SeaRings.FarGrowth - Growth, reach, 0f);
        Global("_BenchTriangles", (float)triangles.Length);
        Global("_WorldShape", WorldShapes.Now.ForShaders);
    }

    const float WakeSpan = 128f, WakeStep = 1f / 60f;
    const int WakeSide = 1024;

    static Func<Vector2, float> lifted;

    static void Whales(WhaleLaid laid)
    {
        var water = laid.water;
        Global("_SeaWhaleBones", water.bones);
        Global("_SeaWhaleRounds", water.rounds);
        Global("_SeaWhaleBows", water.bows);
        Global("_SeaWhalePrints", water.prints);
        Global("_SeaWhales", water.whales, water.printed, 0f, 0f);
        foreach (var (name, made) in new[] { ("whale", WhaleLaid.Body(true)), ("spout", WhaleLaid.Cards(WhaleDrops.Breath, 0.16f)), ("tail", WhaleLaid.Cards(WhaleDrops.Tail, 0.35f)) })
        {
            Raw($"{name}-vertices.bin", made.corners);
            var bytes = new byte[made.triangles.Length * 4];
            Buffer.BlockCopy(made.triangles, 0, bytes, 0, bytes.Length);
            File.WriteAllBytes(Path.Combine(folder, $"{name}-triangles.bin"), bytes);
            Global($"_Bench{name}", (float)made.triangles.Length);
        }
        File.WriteAllText(Path.Combine(folder, "whales.json"), $"[{laid.Said}]");
    }

    static float Boat(SeaWaves waves, Vector2 eye, double ox, double oz, int steps)
    {
        if (!given.TryGetValue("boat", out var text)) return 0f;
        var p = Array.ConvertAll(text.Split(','), v => float.Parse(v, CultureInfo.InvariantCulture));
        float heading = p[2] * Mathf.Deg2Rad, speed = p[3], texel = WakeSpan / WakeSide;
        var ahead = new Vector2(Mathf.Sin(heading), Mathf.Cos(heading));
        var beside = new Vector2(ahead.y, -ahead.x);
        bool aboard = given.GetValueOrDefault("aboard", "0") == "1";
        var at = aboard ? eye - beside * p[0] - ahead * p[1] : new Vector2(p[0], p[1]);
        float High(float across, float along) => waves.Sample(at + beside * across + ahead * along - new Vector2((float)ox, (float)oz)).height + (lifted?.Invoke(at + beside * across + ahead * along) ?? 0f);
        var half = Array.ConvertAll(given.GetValueOrDefault("craft-half", "1.2,2").Split(','), v => float.Parse(v, CultureInfo.InvariantCulture));
        float wide = half[0], far = half[1];
        float bow = High(0f, far), stern = High(0f, -far), port = High(-wide, 0f), starboard = High(wide, 0f), middle = (bow + stern + port + starboard) / 4f;
        var fore = new Vector3(ahead.x * 2f * far, bow - stern, ahead.y * 2f * far).normalized;
        var side = new Vector3(beside.x * 2f * wide, starboard - port, beside.y * 2f * wide).normalized;
        var up = Vector3.Cross(fore, side).normalized;
        var corners = new List<float>();
        var triangles = new List<int>();
        void Box(Vector3 c, Vector3 h)
        {
            Vector3[] axes = { side, up, fore };
            float[] sides = { h.x, h.y, h.z };
            var centre = new Vector3(at.x, middle, at.y) + side * c.x + up * c.y + fore * c.z;
            for (int a = 0; a < 3; a++)
                foreach (float way in new[] { -1f, 1f })
                {
                    Vector3 n = axes[a] * way, u = axes[(a + 1) % 3] * sides[(a + 1) % 3], v = axes[(a + 2) % 3] * sides[(a + 2) % 3];
                    int first = corners.Count / 8;
                    foreach (var (i, j) in new[] { (-1f, -1f), (1f, -1f), (1f, 1f), (-1f, 1f) })
                    {
                        var q = centre + n * sides[a] + u * i + v * j;
                        corners.AddRange(new[] { q.x, q.y, q.z, n.x, n.y, n.z, 0f, 0f });
                    }
                    triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
                }
        }
        for (int i = 0; i < 8; i++) Box(new Vector3(-1.05f + 0.3f * i, 0.02f, 0.06f * ((i * 5) % 3 - 1)), new Vector3(0.135f, 0.13f, 2f));
        foreach (float z in new[] { -1.5f, 0f, 1.4f }) Box(new Vector3(0f, 0.2f, z), new Vector3(1.2f, 0.06f, 0.07f));
        Box(new Vector3(0f, 1.7f, 1.4f), new Vector3(0.06f, 1.6f, 0.06f));
        if (!aboard)
        {
            Box(new Vector3(0f, 3f, 1.35f), new Vector3(1.4f, 0.05f, 0.05f));
            Box(new Vector3(0f, 2f, 1.38f), new Vector3(1.3f, 0.95f, 0.015f));
            Box(new Vector3(0.2f, 1f, -1.3f), new Vector3(0.2f, 0.75f, 0.13f));
            Box(new Vector3(0.2f, 1.88f, -1.3f), new Vector3(0.11f, 0.13f, 0.12f));
        }
        Raw("raft-vertices.bin", corners.ToArray());
        var bytes = new byte[triangles.Count * 4];
        Buffer.BlockCopy(triangles.ToArray(), 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "raft-triangles.bin"), bytes);
        Global("_BenchRaft", (float)triangles.Count);
        var middleAt = new Vector2(Mathf.Round(eye.x / texel) * texel, Mathf.Round(eye.y / texel) * texel);
        Global("_WakeRect", middleAt.x - WakeSpan * 0.5f, middleAt.y - WakeSpan * 0.5f, 1f / WakeSpan, 1f);
        Global("_WakeTexel", 1f / WakeSide, texel, 0f, 0f);
        float run = WakeStep / texel;
        Global("_WakeStep", 0f, 0f, run * run, 0.9f * WakeStep);
        Global("_WakeStep2", 1f / WakeSide, 0.035f, Mathf.Exp(-WakeStep / 7f), 0f);
        side = Vector3.Cross(up, fore);
        Global("_BenchCraftPose", side.x, side.y, side.z, up.x, up.y, up.z, fore.x, fore.y, fore.z, at.x, middle, at.y);
        Global("_BenchHull", wide, far, Number("craft-taper", 0f), 0f);
        Global("_BenchBoat", at.x, at.y, ahead.x, ahead.y);
        Global("_BenchBoatWay", speed * WakeStep, WakeChurn.Of(speed, waves.SignificantHeight), steps, Number("oar", 0f));
        return !aboard ? 0f : given.ContainsKey("craft-half") ? middle + side.y * p[0] + fore.y * p[1] + (up.y - 1f) * Number("eye", 0f) : middle;
    }

    static void Bed(int seed, SeaWaves waves)
    {
        var plan = IslandPlan.Home(seed);
        float step = plan.Grown != null ? 5f : 2f;
        int n = Mathf.CeilToInt(2f * plan.half / step);
        float side = n * step, x0 = plan.centre.x - side * 0.5f, z0 = plan.centre.y - side * 0.5f;
        var heights = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = plan.Height(new Vector2(x0 + (i + 0.5f) * step, z0 + (j + 0.5f) * step));
        });
        var (cells, ways) = ShoreField.Make(heights, n, step, plan.reefAt > 0f);
        float[] bed = new float[n * n * 4], shore = new float[n * n * 4], corners = new float[n * n * 8];
        for (int k = 0; k < n * n; k++)
        {
            (bed[k * 4], bed[k * 4 + 1], bed[k * 4 + 2], bed[k * 4 + 3]) = (cells[k].x, cells[k].y, cells[k].z, cells[k].w);
            (shore[k * 4], shore[k * 4 + 1], shore[k * 4 + 2]) = (ways[k].x, ways[k].y, ways[k].z);
            int i = k % n, j = k / n;
            float slopeX = (heights[j * n + Math.Min(i + 1, n - 1)] - heights[j * n + Math.Max(i - 1, 0)]) / (2f * step), slopeZ = (heights[Math.Min(j + 1, n - 1) * n + i] - heights[Math.Max(j - 1, 0) * n + i]) / (2f * step);
            var up = new Vector3(-slopeX, 1f, -slopeZ).normalized;
            new[] { x0 + (i + 0.5f) * step, heights[k], z0 + (j + 0.5f) * step, up.x, up.y, up.z, 0f, 0f }.CopyTo(corners, k * 8);
        }
        Texture("_SeaBed", n, n, 1, 4, "clamp", bed);
        Texture("_SeaShoreWay", n, n, 1, 4, "clamp", shore);
        Raw("land-vertices.bin", corners);
        var triangles = new List<int>();
        for (int j = 0; j + 1 < n; j++)
            for (int i = 0; i + 1 < n; i++)
            {
                int k = j * n + i;
                if (heights[k] < -0.15f && heights[k + 1] < -0.15f && heights[k + n] < -0.15f) continue;
                triangles.AddRange(new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 });
            }
        var bytes = new byte[triangles.Count * 4];
        Buffer.BlockCopy(triangles.ToArray(), 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "land-triangles.bin"), bytes);
        Global("_BenchLand", (float)triangles.Count);
        Global("_SeaBedRect", x0, z0, 1f / side, 1f);
        Global("_SeaBedShown", 1f);
        foreach (var (name, v) in Surfs(waves)) Global(name, v);
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "seainputs: home {0:0},{1:0}, its reef {2:0} m out, half {3:0} m", plan.centre.x, plan.centre.y, plan.reefAt, plan.half));
    }

    static (string name, float[] v)[] Surfs(SeaWaves waves)
    {
        float Of(string name) => (float)Convert.ToDouble(typeof(SeaWaves).GetField(name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(waves));
        var toward = (Vector2)typeof(SeaWaves).GetField("meanToward", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(waves);
        return new[]
        {
            ("_SeaSurf", new[] { Of("surfPeriodA"), Of("surfPeriodB"), Of("surfBlend"), 1f }),
            ("_SeaSurfPhase", new[] { Of("surfPhaseA"), Of("surfPhaseB"), toward.x, toward.y }),
            ("_SeaSurfWash", new[] { Of("surfWashA"), Of("surfWashB"), 0f, 0f }),
        };
    }

    static string Washed(SeaWaves waves, double world, double ox, double oz)
    {
        if (!given.ContainsKey("beach")) return "null";
        const float step = 0.25f;
        int steps = Mathf.RoundToInt(Number("wet-seconds", 90f) / step);
        Vector4[] a = new Vector4[SeaWaves.MaxDrawn], b = new Vector4[SeaWaves.MaxDrawn], seam = new Vector4[SeaWaves.MaxDrawn];
        foreach (var (name, v) in Surfs(waves)) Global(name, v);
        var moments = new List<string>();
        for (int n = 1; n <= steps; n++)
        {
            waves.Advance(world - (steps - n) * (double)step, ox, oz);
            SeaPublished.Waves(waves, a, b, seam);
            moments.Add($"    {{ \"_SeaWaveSetB\": {List(Flat(b))}, \"_SeaWaveSeam\": {List(Flat(seam))}, {string.Join(", ", Array.ConvertAll(Surfs(waves), s => $"\"{s.name}\": {List(s.v)}"))} }}");
        }
        var afloat = Array.ConvertAll(given["afloat"].Split(','), v => float.Parse(v, CultureInfo.InvariantCulture));
        Global("_BenchAfloatHigh", waves.Sample(new Vector2((float)(afloat[0] - ox), (float)(afloat[1] - oz))).height);
        return $"{{ \"step\": {F(step)}, \"moments\": [\n{string.Join(",\n", moments)}\n  ] }}";
    }

    static float[] Textures(int seed)
    {
        const int n = SeaTextures.Side;
        Mipped("_SeaLace", SeaTextures.LacePixels(seed), n);
        Mipped("_SeaDetail", SeaTextures.DetailPixels(seed, out var kept), n);
        Mipped("_SeaNoise", SeaTextures.NoisePixels(), n);
        return kept;
    }

    static void Mipped(string name, Color[] pixels, int n)
    {
        var level = new float[n * n * 4];
        for (int i = 0; i < pixels.Length; i++)
        {
            level[i * 4] = Half(pixels[i].r);
            level[i * 4 + 1] = Half(pixels[i].g);
            level[i * 4 + 2] = Half(pixels[i].b);
            level[i * 4 + 3] = Half(pixels[i].a);
        }
        var all = new List<float>(level);
        int mips = 1;
        for (int size = n; size > 1; size /= 2, mips++)
        {
            int m = size / 2;
            var next = new float[m * m * 4];
            for (int y = 0; y < m; y++)
                for (int x = 0; x < m; x++)
                    for (int c = 0; c < 4; c++)
                        next[(y * m + x) * 4 + c] = (level[(2 * y * size + 2 * x) * 4 + c] + level[(2 * y * size + 2 * x + 1) * 4 + c] + level[((2 * y + 1) * size + 2 * x) * 4 + c] + level[((2 * y + 1) * size + 2 * x + 1) * 4 + c]) / 4f;
            all.AddRange(next);
            level = next;
        }
        Texture(name, n, n, mips, 4, "repeat", all.ToArray());
    }

    static float Half(float v) => (float)(System.Half)v;

    static float StormsMap(int seed, Vector2 at, Vector2 drifted, WeatherCells.Systems systems, WeatherCells.Local? everywhere)
    {
        const int n = WeatherMapBake.Texels;
        float texel = WeatherCells.MapSize / n;
        float x0 = Mathf.Floor((at.x - WeatherCells.MapSize * 0.5f) / texel) * texel, z0 = Mathf.Floor((at.y - WeatherCells.MapSize * 0.5f) / texel) * texel;
        var bake = new WeatherMapBake();
        bake.Begin(seed, x0, z0, texel, drifted, systems, forced: everywhere, forcedAt: HeldWeather.InPatches);
        bake.Rows(0, n);
        bake.Gathered();
        var px = new float[n * n * 4];
        for (int i = 0; i < n * n; i++)
            for (int c = 0; c < 4; c++) px[i * 4 + c] = ((bake.weather[i] >> (8 * c)) & 255u) / 255f;
        Texture("_SeaStorms", n, n, 1, 4, "clamp", px);
        Global("_SeaStormsRect", x0, z0, 1f / WeatherCells.MapSize, 1f);
        float u = Mathf.Clamp((at.x - x0) / WeatherCells.MapSize * n - 0.5f, 0f, n - 1f), v = Mathf.Clamp((at.y - z0) / WeatherCells.MapSize * n - 0.5f, 0f, n - 1f);
        int i0 = Mathf.Clamp((int)u, 0, n - 2), j0 = Mathf.Clamp((int)v, 0, n - 2);
        float low = Mathf.Lerp(bake.storms[j0 * n + i0], bake.storms[j0 * n + i0 + 1], u - i0), high = Mathf.Lerp(bake.storms[(j0 + 1) * n + i0], bake.storms[(j0 + 1) * n + i0 + 1], u - i0);
        return Mathf.Lerp(low, high, v - j0) / 255f;
    }

    static (float glass, bool on) Calmed(int seed, Vector2 eye, double world, SeaWeather weather, WeatherCells.Systems s, WeatherCells.Local here, LandAndSeaBreeze.Here breeze, bool own, WeatherHere.FirstBreeze first, float calmHere)
    {
        const int samples = 64;
        const float step = 10f, earliest = -320f, frontSpeed = 5f;
        var by = new Vector4[samples];
        long slot = (long)Math.Floor(world / step);
        double from = slot * (double)step + earliest;
        float since = (float)(world - from);
        var way = weather.windToward.normalized;
        bool any = false;
        if (own && !double.IsNaN(s.weatherTime))
        {
            var pace = s.pace;
            var never = pace;
            never[Calm.CalmDays] = 0f;
            s.pace = never;
            var ownWind = WeatherCells.Wind(seed, eye, s);
            s.pace = pace;
            if (ownWind.sqrMagnitude > 0.01f) way = ownWind.normalized;
            float regional = 1f - Calm.Regional(seed, eye, pace.Weather(world), pace), keep = regional > 0.05f ? Mathf.Clamp01(calmHere / regional) : 1f;
            for (int k = 0; k < samples; k++)
            {
                double t = from + k * (double)step;
                float f = first.strength > 0f ? 1f : 1f - (1f - Calm.Regional(seed, eye, pace.Weather(t), pace)) * keep;
                float level = Mathf.Clamp01(1f - f);
                float speed = SeaWeather.Table(SeaWeather.Speeds, WeatherHere.FeltStrength(LandAndSeaBreeze.Blow(ownWind * f, here.storm, breeze, level), here, level));
                by[k] = new Vector4(speed, level, f, 0f);
                any |= f != 1f;
            }
        }
        float highUp = any ? CalmShown.FromHigh(Number("eye", 1.7f)) : 0f;
        var softened = new Vector4[samples];
        if (highUp > 0f) CalmShown.Soften(by, softened, highUp * CalmShown.SoftestSeconds / step);
        Global("_SeaCalmBy", highUp > 0f ? softened : by);
        Global("_SeaCalm", since, 1f / step, 1f / frontSpeed, any ? 1f : 0f);
        Global("_SeaCalmWay", way.x, way.y, by[Mathf.Clamp((int)(since / step), 0, samples - 1)].x, highUp);
        int at = Mathf.Clamp((int)(since / step), 0, samples - 2);
        return (any ? Mathf.Lerp(by[at].y, by[at + 1].y, since / step - at) : 0f, any);
    }

    static void Wind(int seed, double world, SeaWeather weather, float stormHere)
    {
        var gusts = new WindGusts();
        gusts.Set(seed, world);
        Global("_SeaGust", gusts.waves);
        Global("_SeaGusts", WindGusts.Capped(weather.gusts));
        var toward = SeaDrift.Toward(weather.windToward);
        Global("_SeaWind", toward.x, toward.y, weather.windStrength, weather.WindSpeed);
        var rough = new float[9];
        SeaPublished.RoughBy(weather.windStrength, rough);
        Global("_SeaRoughHere", stormHere, 0f, 0f, 0f);
        Global("_SeaRoughBy9", rough);
        Global("_SeaSpeedBy7", SeaWeather.Speeds);
        var folds = new float[7];
        for (int i = 0; i < 7; i++) folds[i] = Breakers.FoldAt(i);
        Global("_SeaFoldBy7", folds);
        var drift = new SeaDrift();
        float run = SeaDrift.Run(weather.WindSpeed), back = Number("drifted", 0f);
        drift.Drift(toward, run, world - back);
        for (double t = world - back; t < world; t += 0.25) drift.Drift(toward, run, t + 0.25);
        Global("_SeaDriftA", drift.A);
        Global("_SeaDriftB", drift.B);
        Global("_SeaDriftC", drift.C);
        drift.Streaks(toward, run, back, out var streakA, out var streakB);
        Global("_SeaStreakA", streakA);
        Global("_SeaStreakB", streakB);
    }

    static void BreezeWater(Vector2 at, float hour, Vector2 ownWind, float storm, PaceSettings pace, bool forced)
    {
        float sea = LandAndSeaBreeze.SeaShape(hour, pace) * (pace[LandAndSeaBreeze.SeaBreeze] > 0f ? 1f : 0f), land = LandAndSeaBreeze.LandShape(hour, pace) * (pace[LandAndSeaBreeze.LandBreeze] > 0f ? 1f : 0f);
        float front = pace[LandAndSeaBreeze.BreezeKm] * 1000f * (sea >= land
            ? LandAndSeaBreeze.Front(hour, pace[LandAndSeaBreeze.SeaBreezeFrom], pace[LandAndSeaBreeze.SeaBreezeMost], pace[LandAndSeaBreeze.SeaBreezeTo])
            : LandAndSeaBreeze.Front(hour, pace[LandAndSeaBreeze.LandBreezeFrom], pace[LandAndSeaBreeze.LandBreezeMost], pace[LandAndSeaBreeze.LandBreezeTo]));
        float k = LandAndSeaBreeze.Yields(WeatherCells.Strength(ownWind.magnitude)) * LandAndSeaBreeze.Stilled(storm) * Mathf.Max(sea, land);
        Vector4[] places = new Vector4[4], ways = new Vector4[4];
        var islands = new List<IslandSeen>();
        if (k > 0f && !forced) IslandsSeen.Near(IslandsSeen.FocusSeed, at, 9000f, islands);
        islands.Sort((a, b) => (a.centre - at).sqrMagnitude.CompareTo((b.centre - at).sqrMagnitude));
        int n = 0;
        foreach (var plan in islands)
        {
            float share = LandAndSeaBreeze.Share(plan.kind);
            if (share <= 0f || n >= 4) continue;
            var extent = plan.Extent;
            places[n] = new Vector4(extent.centre.x, extent.centre.y, extent.ShoreRadius, front);
            ways[n++] = new Vector4(Mathf.Cos(extent.turn), Mathf.Sin(extent.turn), extent.stretch, share * k);
        }
        Global("_SeaBreeze4", places);
        Global("_SeaBreezeWay4", ways);
    }

    static void Squall(double world, WeatherHere.FirstBreeze first, Vector2 at)
    {
        var squall = WeatherHereNow.SquallOf(world, first, at);
        Global("_SeaSquall", squall.at.x, squall.at.y, squall.at.z, squall.at.w);
        Global("_SeaSquallWay", squall.way.x, squall.way.y, squall.way.z, squall.way.w);
    }

    static void Whirls(int seed, double ox, double oz, double world)
    {
        const int most = 4;
        Vector4[] places = new Vector4[most], more = new Vector4[most];
        var pools = new WhirlpoolWaters();
        var eye = new Vector2((float)ox, (float)oz);
        pools.Around(seed, eye);
        int n = pools.Drawn(eye, world, places, more);
        Global("_SeaPools", places);
        Global("_SeaPoolsMore", more);
        Global("_SeaPoolCount", (float)n);
        Global("_SeaOrigin", (float)ox, (float)oz, 0f, 0f);
    }

    static double Mod(double a, double b) => a - Math.Floor(a / b) * b;

    static void SmallWavesGlobals(int seed, double world, SeaWeather weather, double ox, double oz)
    {
        float[] low = new float[4], high = new float[4];
        for (int i = 0; i < 3; i++)
        {
            high[i] = Mathf.PI * SmallSide / (2f * SmallSizes[i]);
            low[i] = i == 0 ? 2f * Mathf.PI / SmallLongest : Mathf.PI * SmallSide / (2f * SmallSizes[i - 1]);
        }
        var toward = SeaDrift.Toward(weather.windToward);
        Global("_Sizes", SmallSizes[0], SmallSizes[1], SmallSizes[2], 0f);
        Global("_KLow", low);
        Global("_KHigh", high);
        Global("_Wind", toward.x, toward.y, low[0], 1f / (2f * Mathf.PI * Mathf.Log(high[2] / low[0])));
        Global("_SmallTime", (float)(world % SmallLoop));
        Global("_Omega0", (float)(2.0 * Math.PI / SmallLoop));
        Global("_Seed", (float)seed);
        float Shift(double at, int i) => (float)(Mod(at, SmallSizes[i]) / SmallSizes[i]);
        Global("_SeaSmallShiftA", Shift(ox, 0), Shift(oz, 0), Shift(ox, 1), Shift(oz, 1));
        Global("_SeaSmallShiftB", Shift(ox, 2), Shift(oz, 2), 0f, 0f);
        Global("_SeaSmallSize", SmallSizes[0], SmallSizes[1], SmallSizes[2], 1f);
        Global("_SeaSmallOctaves", Mathf.Log(high[0] / low[0], 2f), Mathf.Log(high[1] / low[1], 2f), Mathf.Log(high[2] / low[2], 2f), Mathf.Log(high[2] / low[0], 2f));
    }

    static string Foam(SeaWaves waves, Vector3 eye, double world, SeaWeather weather, float glass, double ox, double oz)
    {
        bool played = given.GetValueOrDefault("foam", "played") == "played";
        float dt = Number("foam-step", played ? 0.1f : 3f / 90f), seconds = Number("foam-seconds", played ? 20f : 3f);
        int steps = Mathf.RoundToInt(seconds / dt);
        long x = (long)Math.Floor(eye.x / FoamTexel), z = (long)Math.Floor(eye.z / FoamTexel);
        float cornerX = (float)((x - FoamSide / 2) * (double)FoamTexel - ox), cornerZ = (float)((z - FoamSide / 2) * (double)FoamTexel - oz);
        float strength = weather.windStrength, streaking = Mathf.Clamp01((strength - StreaksFrom) / (StreaksFull - StreaksFrom)) * (1f - glass);
        Global("_Window", cornerX, cornerZ, FoamTexel, FoamSide);
        Global("_Moved", 0f, 0f, 0f, 0f);
        Global("_Foaming", Breakers.FoldAt(strength), Breakers.FoldWidth, FoamRate * dt, Mathf.Pow(1f / 3f, dt / FoamLife));
        if (Number("torn", 0f) <= 0f) Global("_Fresh", Mathf.Pow(1f / 3f, dt / FoamFresh), 0f, 0f, 0f);
        Global("_Streaking", streaking, 1f / StreakLasts, OffStreakFades, 0f);
        var down = weather.windToward.normalized * (FoamDrift * weather.WindSpeed * dt / FoamTexel);
        Global("_Drift", down.x, down.y, 0f, 0f);
        float side = SmallSizes[0], roughLeft = Mathf.Max((1f - glass) * (1f - glass), 0.01f);
        Global("_SmallAt", 1f / side, (float)(Mod(ox, side) / side), (float)(Mod(oz, side) / side), FoamSmall * Mathf.Sqrt(0.85f * (0.003f + 0.00512f * weather.WindSpeed) * roughLeft));
        Global("_SeaFoamFold", Breakers.FoldAt(strength), Breakers.FoldWidth, streaking, 0f);
        Global("_SeaFoamRect", cornerX, cornerZ, 1f / (FoamSide * FoamTexel), 1f);
        float torn = Number("torn", 0f);
        Global("_FoamTorn", FoamTorn.Shown(torn));
        Global("_TornLaid", FoamTorn.Laid(strength, dt));
        Global("_TornNear", FoamTorn.Near);
        Vector4[] a = new Vector4[SeaWaves.MaxDrawn], b = new Vector4[SeaWaves.MaxDrawn], seam = new Vector4[SeaWaves.MaxDrawn];
        Vector4[] longer = new Vector4[SeaWaves.MaxDrawn], shortWay = new Vector4[SeaWaves.MaxDrawn], shortFold = new Vector4[SeaWaves.MaxDrawn];
        int Shorter()
        {
            SeaPublished.Waves(waves, a, b, seam);
            return FoamTorn.Waves(a, b, waves.drawn, weather.windToward, longer, shortWay, shortFold);
        }
        Global("_TornShortCount", Shorter());
        Global("_TornWaves", longer);
        Global("_TornShortWay", shortWay);
        Global("_TornShortFold", shortFold);
        Global("_TornLongAt", FoamTexel * FoamTorn.LongCoarser, 0f, 0f, 0f);
        if (torn > 0f) Global("_Fresh", FoamTorn.Fresh(dt), 0f, 0f, 0f);
        Global("_TornSpread", FoamTorn.Spread(weather.windToward, dt));
        var moments = new List<string>();
        if (played)
        {
            for (int n = 1; n <= steps; n++)
            {
                double t = world - (steps - n) * (double)dt;
                waves.Advance(t, ox, oz);
                Shorter();
                moments.Add($"    {{ \"_TornShortWay\": {List(Flat(shortWay))}, \"_SeaWaveSetB\": {List(Flat(b))}, \"_SeaWaveSeam\": {List(Flat(seam))}, \"_SmallTime\": {F(t % SmallLoop)} }}");
            }
        }
        return $"{{ \"torn\": {(torn > 0f ? "true" : "false")}, \"steps\": {steps}, \"step\": {F(dt)}, \"side\": {FoamSide}, \"played\": {(played ? "true" : "false")}, \"moments\": [\n{string.Join(",\n", moments)}\n  ] }}";
    }

    static string Sprayed(int seed, SeaWaves waves, Vector3 eye, float yaw, double world, SeaWeather weather, double ox, double oz)
    {
        if (Number("spray", 0f) <= 0f) return "";
        var gusts = new WindGusts();
        gusts.Set(seed, world);
        bool torn = Number("torn", 0f) > 0f && Number("spray", 0f) < 2f;
        var laid = new SprayLaid(waves, ox, oz, at => gusts.At(at, weather.gusts), torn);
        laid.Run(new SprayFlecks { tornNear = torn }, eye, weather.Wind, weather.windStrength, world, SprayLaid.Longest);
        float pitch = Number("pitch", 0f) * Mathf.Deg2Rad;
        var ahead = new Vector3(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));
        var said = new List<string>();
        foreach (var (name, corners, triangles) in laid.Laid(eye, ahead))
        {
            Raw($"{name}-vertices.bin", corners);
            var bytes = new byte[triangles.Length * 4];
            Buffer.BlockCopy(triangles, 0, bytes, 0, bytes.Length);
            File.WriteAllBytes(Path.Combine(folder, $"{name}-triangles.bin"), bytes);
            said.Add($"{{ \"name\": \"{name}\", \"count\": {triangles.Length} }}");
        }
        return string.Join(", ", said);
    }

    static string Puffs(int seed, Vector3 eye, float yaw, double world, SeaWeather weather, Vector2 drifted, WeatherCells.Systems systems)
    {
        string asked = given.GetValueOrDefault("puffs", "");
        if (asked == "") return "";
        float pitch = Number("pitch", 0f) * Mathf.Deg2Rad;
        var ahead = new Vector3(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));
        var laid = new List<PuffsLaid.Mesh>();
        if (asked != "smoke") laid.AddRange(PuffsLaid.Cap(seed, eye, world, drifted, systems));
        if (asked != "cap") laid.Add(PuffsLaid.Smoke(seed, eye, ahead, weather.Wind));
        var said = new List<string>();
        foreach (var m in laid)
        {
            Raw($"{m.name}-vertices.bin", m.corners.ToArray());
            var bytes = new byte[m.triangles.Count * 4];
            Buffer.BlockCopy(m.triangles.ToArray(), 0, bytes, 0, bytes.Length);
            File.WriteAllBytes(Path.Combine(folder, $"{m.name}-triangles.bin"), bytes);
            said.Add($"{{ \"name\": \"{m.name}\", \"count\": {m.triangles.Count}, \"cap\": {List(new[] { m.cap.x, m.cap.y, m.cap.z, m.cap.w })} }}");
        }
        return string.Join(", ", said);
    }

    static void Material()
    {
        foreach (var line in File.ReadAllLines(given["material"]))
        {
            var t = line.Trim();
            if (!t.StartsWith("- _")) continue;
            int colon = t.IndexOf(':');
            string name = t.Substring(2, colon - 2), value = t.Substring(colon + 1).Trim();
            if (!value.StartsWith("{"))
            {
                Global(name, float.Parse(value, CultureInfo.InvariantCulture));
                continue;
            }
            var parts = value.Trim('{', '}').Split(',');
            float Part(int i) => float.Parse(parts[i].Substring(parts[i].IndexOf(':') + 1), CultureInfo.InvariantCulture);
            var c = new Color(Part(0), Part(1), Part(2), Part(3)).linear;
            Global(name, c.r, c.g, c.b, c.a);
        }
    }

    static SurfBed Bedded()
    {
        if (!given.TryGetValue("bedded", out var folderOfBeach)) return default;
        var beach = JsonDocument.Parse(File.ReadAllText(Path.Combine(folderOfBeach, "beach.json"))).RootElement;
        var rect = beach.GetProperty("globals").GetProperty("_SeaBedRect");
        int n = beach.GetProperty("textures").GetProperty("_SeaBed").GetProperty("width").GetInt32();
        float side = 1f / rect[2].GetSingle();
        Unity.Collections.NativeArray<Unity.Mathematics.float4> Read(string name)
        {
            var bytes = File.ReadAllBytes(Path.Combine(folderOfBeach, beach.GetProperty("textures").GetProperty(name).GetProperty("file").GetString()));
            var cells = new Unity.Mathematics.float4[n * n];
            for (int i = 0; i < n * n; i++) cells[i] = new Unity.Mathematics.float4(BitConverter.ToSingle(bytes, i * 16), BitConverter.ToSingle(bytes, i * 16 + 4), BitConverter.ToSingle(bytes, i * 16 + 8), BitConverter.ToSingle(bytes, i * 16 + 12));
            return new Unity.Collections.NativeArray<Unity.Mathematics.float4>(cells);
        }
        return new SurfBed { cells = Read("_SeaBed"), ways = Read("_SeaShoreWay"), n = n, corner = new Unity.Mathematics.float2(rect[0].GetSingle(), rect[1].GetSingle()), step = side / n, present = true };
    }

    static void StormsOnTheSea(WeatherCells.Systems systems, Vector2 eye)
    {
        Vector4[] at = new Vector4[StormOnTheSea.Most], way = new Vector4[StormOnTheSea.Most], force = new Vector4[StormOnTheSea.Most];
        int blows = StormOnTheSea.Blows(systems, eye, Vector2.zero, at, way, force);
        Global("_SeaBlow", at);
        Global("_SeaBlowWay", way);
        Global("_SeaBlowForce", force);
        Global("_SeaBlowNumbers", StormOnTheSea.Numbers);
        Global("_SeaStorm", 1f, blows, 0f, 0f);
    }

    static void LightAndAir(JsonElement sky, bool forced, WeatherCells.Local here, float hour, Vector2 at, int seed, double weatherNow, PaceSettings pace, HeldWeather held, WeatherHere.FirstBreeze first)
    {
        float adapt = sky.GetProperty("_Adapt")[0].GetSingle();
        var h = sky.GetProperty("_HorizonColor");
        var seen = here.Seen;
        var sun = Sky.SunDirection(hour, Warmth.Latitude(at.y));
        float veiled = Mathf.Lerp(1f, 0.85f, seen.high) * Mathf.Lerp(1f, 0.35f, seen.mid) * Mathf.Lerp(1f, 0.5f, seen.rainSheet);
        float gloom = Mathf.Max(Mathf.Max(seen.Dark, seen.overcast * 0.6f), Mathf.Max(seen.rainSheet * 0.8f, seen.stratus * 0.7f)), murk = Sky.Murk(here);
        var bank = forced || held.IsStorm || double.IsPositiveInfinity(first.until) ? default : Fog.At(seed, at, weatherNow, pace);
        float see = Fog.SeeFar(bank, pace), thick = Mathf.Clamp(pace[Fog.FogSee], 1f, Fog.Clear);
        float share = Mathf.Clamp01(Mathf.Log(Fog.Clear / Mathf.Clamp(see, thick, Fog.Clear)) / Mathf.Log(Fog.Clear / thick));
        float look = given.ContainsKey("fog") ? Number("fog", 0f) : Mathf.Pow(share, WeatherHereNow.FogShapeOfLook), fogSeen = Fog.DrawnSee(look, WeatherHereNow.FogTold / Air.Clear, thick);
        float density = look > 0f ? WeatherHereNow.FogTold / fogSeen : 0f, depth = WeatherHereNow.SkyDepthInFog * look * look * look;
        float throughFog = Mathf.Exp(-depth / Mathf.Max(sun.y, WeatherHereNow.SunLowest));
        var horizon = new Color(h[0].GetSingle(), h[1].GetSingle(), h[2].GetSingle()).gamma;
        var fogColour = Color.Lerp(new Color(Mathf.Clamp01(horizon.r), Mathf.Clamp01(horizon.g), Mathf.Clamp01(horizon.b)), new Color(0.45f, 0.48f, 0.52f) * horizon.maxColorComponent, gloom) * Sky.FogDimmed(gloom, murk);
        var grey = Color.Lerp(fogColour, Air.Grey(fogColour), look).linear;
        Global("_HazeGrey", grey.r, grey.g, grey.b, 1f);
        float grade = Sky.StormGrade(here);
        var air = Air.Of(Air.Clear, here.Dark, here.rainSheet, here.humidity, density, look, depth, murk, fogColour).ClearNear(Sky.ClearNearest * grade);
        Global("_Air", air.Shaders);
        Global("_AirLow", LowHaze.Shaders(air, Number("eye", 1.7f), WorldShapes.Now.ForShaders.x));
        Global("_FogLook", air.FogLook);
        var litBy = sky.GetProperty("_SunDirection");
        var litFrom = new Vector3(litBy[0].GetSingle(), litBy[1].GetSingle(), litBy[2].GetSingle());
        var line = Vector3.zero;
        for (int i = 0; i < 8; i++) line += Atmosphere.Sky(new Vector3(Mathf.Cos(i * Mathf.PI / 4f), 0.035f, Mathf.Sin(i * Mathf.PI / 4f)).normalized, litFrom) / 8f;
        Global("_AirAloft", FogAloft.Of(sky.GetProperty("_FogDrifts")[0].GetSingle(), air.Added, line, FogAloft.Over(litFrom, line, SkyDeep.Powers(SkyDeep.Strength(Array.Empty<string>()), litFrom.y)), Mathf.Max(Mathf.Max(seen.overcast, seen.stratus), Mathf.Max(seen.Dark, seen.rainSheet))));
        Global("_StormMurk", murk);
        Global("_StormGrade", grade);
        Global("_RaysFaded", 1f - air.RaysCaught);

        bool duskSteady = sky.GetProperty("_DuskSteady")[0].GetSingle() > 0.5f;
        var shine = SunBase.linear;
        var t = SunsDisc.Through(sun, duskSteady);
        var warm = Sky.SunWarmth(sun.y);
        var key = sky.GetProperty("_SunDirection");
        bool moonlit = sky.GetProperty("_SunDisc")[0].GetSingle() < 0.5f;
        if (moonlit)
        {
            var moon = sky.GetProperty("_SunColor");
            sun = new Vector3(key[0].GetSingle(), key[1].GetSingle(), key[2].GetSingle());
            t = SunsDisc.Through(sun, duskSteady);
            warm = Sky.SunWarmth(sun.y);
            throughFog = Mathf.Exp(-depth / Mathf.Max(sun.y, WeatherHereNow.SunLowest));
            shine = new Color(moon[0].GetSingle(), moon[1].GetSingle(), moon[2].GetSingle()) * (1f / (SunIntensity * adapt));
        }
        var lin = shine;
        float strength = SunIntensity * adapt * Mathf.Lerp(1f, 0.3f, seen.Dark) * Mathf.Lerp(1f, 0.7f, seen.overcast) * veiled * Mathf.Lerp(1f, 0.4f, seen.stratus) * throughFog;
        Global("_BenchSunLight", lin.r * t.x * warm.x * strength, lin.g * t.y * warm.y * strength, lin.b * t.z * warm.z * strength, 1f);
        var shines = SunsDisc.Way(sun, duskSteady);
        sunWay = shines;
        Global("_MainLightPosition", shines.x, shines.y, shines.z, 0f);
        float dry = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 0.75f, seen.humidity));
        float veil = (1f - seen.overcast) * (1f - seen.mid) * (1f - seen.rainSheet) * (1f - seen.stratus) * (1f - 0.5f * seen.high);
        float soon = Mathf.Asin(Mathf.Clamp(Sky.SunDirection(hour + 1f / 60f, Warmth.Latitude(at.y)).y, -1f, 1f));
        Global("_GreenFlash", Mathf.Clamp01(dry * veil * (1f - Mathf.Clamp01(look))), Mathf.Max(Mathf.Asin(Mathf.Clamp(sun.y, -1f, 1f)) - soon, 0f) / Mathf.Max((float)(pace.DaySeconds / 24.0) / 60f, 1e-4f), 0.12f, 0f);
    }

    static float[] Flat(Vector4[] v)
    {
        var f = new float[v.Length * 4];
        for (int i = 0; i < f.Length; i++) f[i] = (i % 4) switch { 0 => v[i / 4].x, 1 => v[i / 4].y, 2 => v[i / 4].z, _ => v[i / 4].w };
        return f;
    }

    static void Raw(string file, float[] data)
    {
        var bytes = new byte[data.Length * 4];
        Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, file), bytes);
    }

    static void Texture(string name, int w, int h, int mips, int channels, string wrap, float[] data)
    {
        string file = name.TrimStart('_') + ".f32";
        Raw(file, data);
        textures.Add($"    \"{name}\": {{ \"dims\": 2, \"width\": {w}, \"height\": {h}, \"depth\": 1, \"mips\": {mips}, \"channels\": {channels}, \"wrap\": \"{wrap}\", \"filter\": \"linear\", \"file\": \"{file}\" }}");
    }

    static string F(double v) => v.ToString("R", CultureInfo.InvariantCulture);

    static string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);

    static string List(float[] v) => "[" + string.Join(", ", Array.ConvertAll(v, F)) + "]";

    static void Global(string name, params float[] v) => globals.Add($"    \"{name}\": {List(v)}");

    static void Global(string name, Vector4 v) => Global(name, v.x, v.y, v.z, v.w);

    static void Global(string name, Vector4[] v) => Global(name, Flat(v));
}
