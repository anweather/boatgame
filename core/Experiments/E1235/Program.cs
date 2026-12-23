// Experiment #1235: would a made island's river read as real if the waves shaped its mouth, a spit, a bar and a pond on a beaten coast and a fan on a sheltered one, and could a crew see it from a boat at 300 m? dotnet run --project core/Experiments/E1235 -c Release -- <folder> [islands a world], or -- pass-views for the places #1234's views are taken from
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    public const int Worlds = 10;
    public const float Off = 300f, ChangedBy = 0.06f, Swell = 0.4f;
    static readonly (string name, float up)[] Eyes = { ("the raft's eye", 1.9f), ("the ship's main deck", 3.9f), ("the ship's wheel deck", 6.7f), ("the crow's nest", 14.9f) };

    sealed class Isle
    {
        public int world;
        public PlacedIsland placed;
        public IslandShape shape, passed;
        public Vector2 wind;
        public MouthTrial trial, behindPass;
        public string line = "";
        public int landings, landingsAfter, waysMoved;
        public float arc, arcAfter;
        public bool fits = true, reaches = true, reachedToday = true;
        public int flooded;
        public Dictionary<string, (float tall, int across, float water, int changed)> seen = new();
        public Dictionary<float, (float tall, int across, float water)> larger = new();
    }

    static StringWriter log;

    static void Say(string s)
    {
        Console.WriteLine(s);
        log.WriteLine(s);
    }

    static void PassViews()
    {
        ReefPasses.On = true;
        var g = IslandPlan.MakeGrownHome(1).Grown;
        ReefPasses.On = false;
        int k = 0;
        foreach (var s in g.streams)
        {
            if (!g.ReefOff(s, out var at) || !g.Breaks.Any(b => Mathf.Abs(Mathf.DeltaAngle(g.BearingRound(at), b)) < 0.01f)) continue;
            k++;
            var way = (at - g.centre).normalized;
            foreach (float off in new[] { 600f, 1000f })
            {
                var eye = at + way * off;
                float shoalest = float.MinValue;
                for (float d = off; d > 60f; d -= 5f) shoalest = Mathf.Max(shoalest, g.Grown(at + way * d, out _, out _, out _, true, true));
                Console.WriteLine($"pass {k} at {at.x:0},{at.y:0}, from {off:0} m: xyz:{eye.x:0},3,{eye.y:0} yaw {IslandShape.Bearing(-way):0}; the ground between at its highest {shoalest:0.0} m; the mouth at {s.mouth.x:0},{s.mouth.y:0} bears {IslandShape.Bearing(s.mouth - eye):0}");
            }
        }
    }

    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "pass-views")
        {
            PassViews();
            return;
        }
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1235-wave-shaped-mouths";
        int most = args.Length > 1 ? int.Parse(args[1]) : 5;
        Directory.CreateDirectory(folder);
        log = new StringWriter();
        var wanted = new List<Isle>();
        for (int world = 1; world <= Worlds; world++)
        {
            var belts = new WindBelts(world);
            foreach (var p in IslandLayout.All(world).Where(p => !p.recipe.Grown && p.recipe.wetness >= IslandMaker.RiverWetness && p.recipe.peak >= IslandMaker.RiverPeak)
                .OrderBy(x => Seeded.Unit(world, x.key, 1235 + x.k)).Take(most))
                wanted.Add(new Isle { world = world, placed = p, wind = belts.Wind(p.centre).normalized });
        }
        var alone = wanted.Take(3).Select(i => Digest(Made(i.placed))).ToList();
        ReefPasses.On = false;
        Parallel.ForEach(wanted, i => i.shape = Made(i.placed));
        ReefPasses.On = true;
        Parallel.ForEach(wanted.Where(i => i.shape.rivers.Count > 0 && i.shape.recipe.reef != ReefKind.None), i => i.passed = Made(i.placed));
        ReefPasses.On = false;
        if (!alone.SequenceEqual(wanted.Take(3).Select(i => Digest(i.shape)))) throw new InvalidOperationException("islands made side by side differ from those made alone");
        var isles = wanted.Where(i => i.shape.rivers.Count > 0).ToList();
        Parallel.ForEach(isles, Measure);
        Report(isles, wanted.Count);
        Cost(isles);
        File.WriteAllText(Path.Combine(folder, "run.txt"), log.ToString().Replace("\r\n", "\n"));
        Pictures.Draw(folder, isles.Select(i => (i.world, i.shape, i.trial)).ToList());
    }

    static IslandShape Made(PlacedIsland p)
    {
        var shape = IslandMaker.Fitted(p.recipe, out int _);
        IslandMaker.Settle(shape, SiteGrant.None);
        return shape;
    }

    static ulong Digest(IslandShape shape)
    {
        ulong h = 1469598103934665603UL;
        float reach = shape.recipe.Reach;
        for (float y = -reach; y <= reach; y += 16f)
            for (float x = -reach; x <= reach; x += 16f) h = (h ^ (uint)BitConverter.SingleToInt32Bits(shape.Height(new Vector2(x, y)))) * 1099511628211UL;
        return h;
    }

    static void Measure(Isle i)
    {
        i.trial = new MouthTrial(i.shape, i.wind);
        if (i.passed != null && i.passed.rivers.Count > 0 && !float.IsNaN(i.passed.riverPass)) i.behindPass = new MouthTrial(i.passed, i.wind);
        var t = i.trial;
        float reach = i.shape.recipe.Reach;
        var before = IslandCheck.Landings(i.shape);
        i.landings = before.Count;
        i.arc = before.Sum(l => l.arc);
        if (t.kind == MouthKind.Straight) return;
        var after = IslandCheck.Landings(t.Height, p => t.GroundAt(p), reach);
        i.landingsAfter = after.Count;
        i.arcAfter = after.Sum(l => l.arc);
        i.fits = after.Count > 0;
        foreach (var w in i.shape.ways)
            foreach (var p in w.points)
            {
                var at = new Vector2(p.x, p.z);
                if (Mathf.Abs(t.Height(at) - i.shape.Height(at)) > 0.05f) i.waysMoved++;
            }
        i.reachedToday = Water(i, i.shape.Height, p => i.shape.GroundAt(p), false);
        i.reaches = Water(i, t.Height, p => t.GroundAt(p), t.kind == MouthKind.Spit);
        var today = new BakedGround((Vector2 p, out Color c, out int m) => Pictures.Today(i.shape, p, out c, out m), t.mouth, 1f);
        var shaped = new BakedGround((Vector2 p, out Color c, out int m) => Pictures.Shaped(t, p, out c, out m), t.mouth, 1f, today);
        if (t.kind == MouthKind.Fan) foreach (var e in Eyes) i.seen[e.name] = See(today, shaped, t, e.up, Off, 0f);
        if (t.kind != MouthKind.Spit) return;
        foreach (var e in Eyes)
        {
            i.seen[e.name] = See(today, shaped, t, e.up, Off, 0f);
            i.seen[e.name + ", waves"] = See(today, shaped, t, e.up, Off, Swell);
        }
        i.seen["150"] = See(today, shaped, t, Eyes[1].up, 150f, 0f);
        i.seen["75"] = See(today, shaped, t, Eyes[1].up, 75f, 0f);
        foreach (float k in new[] { 2f, 4f, 6f })
        {
            var big = new MouthTrial(i.shape, i.wind, k);
            var ground = new BakedGround((Vector2 p, out Color c, out int m) => Pictures.Shaped(big, p, out c, out m), t.mouth, k, today);
            var s = See(today, ground, big, Eyes[1].up, Off, 0f);
            i.larger[k] = (s.tall, s.across, s.water);
        }
    }

    static (float tall, int across, float water, int changed) See(BakedGround today, BakedGround shaped, MouthTrial t, float up, float off, float waves)
    {
        var from = t.mouth + t.seaward * off;
        float across = 40f * t.width / 5f + 40f;
        var before = new BoatEye(from, t.mouth, up, waves, across);
        before.See(today, 250f);
        var after = new BoatEye(from, t.mouth, up, waves, across);
        after.See(shaped, 250f);
        var sand = after.Seen(after.sand, 0.5f);
        return (sand.tall, sand.across, after.Seen(after.water, 0.5f).tall, after.Changed(before, ChangedBy));
    }

    static bool Water(Isle i, Func<Vector2, float> height, Func<Vector2, IslandGround> ground, bool counts)
    {
        var t = i.trial;
        const float step = 1f;
        float half = 14f * t.width + 40f;
        int n = Mathf.CeilToInt(2f * half / step) + 1;
        var h = new float[n * n];
        var was = new float[n * n];
        var wet = new bool[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var p = t.mouth + new Vector2(-half + x * step, -half + y * step);
                int c = y * n + x;
                was[c] = i.shape.Height(p);
                h[c] = height(p);
                wet[c] = h[c] <= 0f || ground(p) == IslandGround.River || i.shape.GroundAt(p) == IslandGround.River && h[c] <= was[c] + 0.21f;
            }
        var seen = new bool[n * n];
        var go = new Queue<int>();
        for (int c = 0; c < n * n; c++)
            if ((c < n || c >= n * (n - 1)) && h[c] < -1f || h[c] < -2f)
            {
                seen[c] = true;
                go.Enqueue(c);
            }
        while (go.Count > 0)
        {
            int c = go.Dequeue(), x = c % n, y = c / n;
            foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int ox = x + dx, oy = y + dy;
                if (ox < 0 || oy < 0 || ox >= n || oy >= n || seen[oy * n + ox] || !wet[oy * n + ox]) continue;
                seen[oy * n + ox] = true;
                go.Enqueue(oy * n + ox);
            }
        }
        var river = i.shape.rivers[0].plan.river;
        bool reaches = false;
        foreach (var r in river)
        {
            var q = (r.at - t.mouth) / step + new Vector2(half, half) / step;
            int x = Mathf.RoundToInt(q.x), y = Mathf.RoundToInt(q.y);
            float inland = -t.Across(r.at);
            if (x < 0 || y < 0 || x >= n || y >= n || inland < 2.5f * t.width || inland > 5f * t.width) continue;
            for (int oy = -2; oy <= 2; oy++)
                for (int ox = -2; ox <= 2; ox++)
                    if (x + ox >= 0 && y + oy >= 0 && x + ox < n && y + oy < n) reaches |= seen[(y + oy) * n + x + ox];
        }
        if (!counts) return reaches;
        for (int c = 0; c < n * n; c++)
        {
            var p = t.mouth + new Vector2(-half + c % n * step, -half + c / n * step);
            if (!wet[c] && was[c] > 0f && h[c] < MouthTrial.PondUp - 0.01f && t.Across(p) < -t.width) i.flooded++;
        }
        return reaches;
    }

    static float Median(IEnumerable<float> xs)
    {
        var s = xs.OrderBy(x => x).ToList();
        return s.Count == 0 ? float.NaN : s.Count % 2 == 1 ? s[s.Count / 2] : 0.5f * (s[s.Count / 2 - 1] + s[s.Count / 2]);
    }

    static string Row(List<Isle> of, string key) =>
        $"bar {Median(of.Select(i => i.seen[key].tall)):0.0} px tall ({of.Min(i => i.seen[key].tall):0.0} to {of.Max(i => i.seen[key].tall):0.0}), {Median(of.Select(i => (float)i.seen[key].across)):0} px long; water behind it {Median(of.Select(i => i.seen[key].water)):0.00} px tall (most {of.Max(i => i.seen[key].water):0.00}); pixels plainly changed {Median(of.Select(i => (float)i.seen[key].changed)):0}";

    static void Report(List<Isle> isles, int wanted)
    {
        Say($"worlds 1 to {Worlds}: {wanted} made islands whose recipe wants a river (wetness {IslandMaker.RiverWetness} or more, peak {IslandMaker.RiverPeak} m or more), {isles.Count} given one");
        var spits = isles.Where(i => i.trial.kind == MouthKind.Spit).ToList();
        var fans = isles.Where(i => i.trial.kind == MouthKind.Fan).ToList();
        var straight = isles.Where(i => i.trial.kind == MouthKind.Straight).ToList();
        Say($"mouths: {spits.Count} beaten (a spit, a bar and a pond), {fans.Count} sheltered (a fan), {straight.Count} left straight ({string.Join(", ", straight.GroupBy(i => i.trial.why).Select(g => g.Key))})");
        Say($"  the shore faces the wind at {isles.Count(i => i.trial.facing >= MouthTrial.BeatenFrom)} of {isles.Count}; of those {isles.Count(i => i.trial.facing >= MouthTrial.BeatenFrom && i.trial.share <= MouthTrial.BehindReef)} lie behind a whole reef and {isles.Count(i => i.trial.facing >= MouthTrial.BeatenFrom && i.trial.share < 1f && i.trial.share > MouthTrial.BehindReef)} behind its first gap");
        var passed = isles.Where(i => i.behindPass != null).ToList();
        Say($"  with -reef-passes: {passed.Count} mouths have a pass off them; spits among them {passed.Count(i => i.trial.kind == MouthKind.Spit)} without it, {passed.Count(i => i.behindPass.kind == MouthKind.Spit)} with it; the waves' share at the mouth {Median(passed.Select(i => i.trial.share)):0.00} to {Median(passed.Select(i => i.behindPass.share)):0.00} at the middle");
        foreach (var i in passed.Where(i => i.behindPass.kind != i.trial.kind)) Say($"    world {i.world} ({i.placed.i}, {i.placed.j}): the reef {i.behindPass.reefAway:0} m off, facing {i.behindPass.facing:0.00}, share {i.behindPass.share:0.00}: {i.trial.kind} to {i.behindPass.kind}");
        if (spits.Count > 0) Say($"spits: {Median(spits.Select(i => i.trial.length)):0} m past the mouth at the middle ({spits.Min(i => i.trial.length):0} to {spits.Max(i => i.trial.length):0}), {Median(spits.Select(i => i.trial.crest)):0.00} m high ({spits.Min(i => i.trial.crest):0.00} to {spits.Max(i => i.trial.crest):0.00}); the river {Median(spits.Select(i => i.trial.width)):0} m wide");
        if (fans.Count > 0) Say($"fans: {Median(fans.Select(i => i.trial.fan)):0} m out ({fans.Min(i => i.trial.fan):0} to {fans.Max(i => i.trial.fan):0})");
        foreach (var (name, of) in new[] { ("spits", spits), ("fans", fans) })
            Say($"{name}: landings {of.Sum(i => i.landings)} to {of.Sum(i => i.landingsAfter)}, the landable shore {of.Sum(i => i.arc):0} to {of.Sum(i => i.arcAfter):0} degrees, islands left with none {of.Count(i => !i.fits)}; way points moved {of.Sum(i => i.waysMoved)} on {of.Count(i => i.waysMoved > 0)} islands; the river reaches the sea on {of.Count(i => i.reaches)} of {of.Count} (today {of.Count(i => i.reachedToday)}); ground left under the pond's level and dry {of.Sum(i => i.flooded)} m2");
        Say("");
        Say($"seen from {Off:0} m off, {BoatEye.Wide} by {BoatEye.High}, {BoatEye.Fov:0} degrees (a metre is {BoatEye.Focal / Off:0.0} px)");
        foreach (var e in Eyes)
        {
            Say($"  {e.name}, {e.up} m up: {Row(spits, e.name)}");
            Say($"    over waves {Swell} m high: {Row(spits, e.name + ", waves")}");
        }
        Say($"  the ship's main deck at 150 m: {Row(spits, "150")}");
        Say($"  the ship's main deck at 75 m: {Row(spits, "75")}");
        foreach (float k in new[] { 2f, 4f, 6f }) Say($"  {k:0} times the size, the ship's main deck at {Off:0} m: bar {Median(spits.Select(i => i.larger[k].tall)):0.0} px tall, {Median(spits.Select(i => (float)i.larger[k].across)):0} px long, water behind it {Median(spits.Select(i => i.larger[k].water)):0.00} px");
        foreach (var e in Eyes) Say($"  fans, {e.name}: sand {Median(fans.Select(i => i.seen[e.name].tall)):0.0} px tall, {Median(fans.Select(i => (float)i.seen[e.name].across)):0} px across, pixels plainly changed {Median(fans.Select(i => (float)i.seen[e.name].changed)):0}");
        Say("");
        foreach (var i in isles)
        {
            var t = i.trial;
            Say($"world {i.world} ({i.placed.i}, {i.placed.j}) {i.shape.recipe.biome.id}, {i.shape.recipe.radius:0} m, reef {i.shape.recipe.reef}: {t.kind}{(t.why != "" ? " (" + t.why + ")" : "")}, facing {t.facing:0.00}, share {t.share:0.00}{(t.kind == MouthKind.Spit ? $", spit {t.length:0} m by {t.crest:0.00} m, {i.seen[Eyes[0].name].tall:0.0} px and {i.seen[Eyes[1].name].tall:0.0} px" : "")}; landings {i.landings}{(t.kind == MouthKind.Straight ? "" : $" to {i.landingsAfter}")}{(i.waysMoved > 0 ? $", way points moved {i.waysMoved}" : "")}{(i.reaches ? "" : i.reachedToday ? ", THE RIVER NO LONGER REACHES THE SEA" : ", the river stops short of the sea, today too")}; mouth at world {i.placed.centre.x + t.mouth.x:0}, {i.placed.centre.y + t.mouth.y:0}, seaward {IslandShape.Bearing(t.seaward):0} degrees");
        }
    }

    static double Best(Action act)
    {
        double best = double.MaxValue;
        for (int k = 0; k < 2; k++)
        {
            double from = Spent();
            int times = 0;
            while (Spent() - from < 120)
            {
                act();
                times++;
            }
            best = Math.Min(best, (Spent() - from) / times);
        }
        return best;
    }

    static double Spent() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static void Cost(List<Isle> isles)
    {
        double today = 0, shaped = 0, planned = 0;
        var of = isles.Where(i => i.trial.kind != MouthKind.Straight).Take(12).ToList();
        foreach (var i in of)
        {
            float reach = i.shape.recipe.Reach;
            void Grid(Func<Vector2, float> h)
            {
                for (int y = 0; y < 241; y++)
                    for (int x = 0; x < 241; x++) h(new Vector2(-reach + x * reach / 120f, -reach + y * reach / 120f));
            }
            today += Best(() => Grid(i.shape.Height));
            shaped += Best(() => Grid(i.trial.Height));
            planned += Best(() => new MouthTrial(i.shape, i.wind));
        }
        Say("");
        Say($"time, {of.Count} islands: the heights of a 241 x 241 grid {today / of.Count:0.0} ms an island today, {shaped / of.Count:0.0} ms with the mouth shaped; planning the mouth {planned / of.Count:0.00} ms");
    }
}
