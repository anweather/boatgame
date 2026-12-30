// Experiment #1770: erosion, one rule with two clocks. The long ages on two islands, a storm along a stream, measured beside Moorea and Kauai, with pictures. dotnet run --project core/Experiments/E1770 -c Release -- <what> <folder> ...
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static void Main(string[] args)
    {
        string what = args[0], folder = args[1];
        Directory.CreateDirectory(folder);
        if (args.Length > 2 && args[2] == "flows") ValleyRockSwitch.Now = ValleyRock.Flows;
        if (what == "dirt") Dirt.Run(folder, args[2..]);
        if (what == "city") DirtCity.Run(folder, args[2..]);
        if (what == "dirt-storm") DirtStorm.Run(folder);
        if (what == "dirt-sea") DirtSea.Run(folder, args[2..]);
        if (what == "dirt-sand") DirtSand.Run(folder, args[2..]);
        if (what == "why") DirtWhy.Run(args[2..]);
        if (what == "look") Look(folder, args);
        if (what == "worn-valley") WornValleyTried.Run(folder, args[2..]);
        if (what == "worn-file") WornValleyTried.Keep(folder);
        if (what == "worn-rock") WornValleyTried.KeepRock(folder);
        if (what == "worn-chokes") CleftsChoked.Write(folder);
        if (what == "measure") Measured.Run(folder, args[2]);
        if (what == "page") PageTold.Run(folder);
        if (what == "storm") StormTried.Run(folder, args[2], args.Length > 3 ? int.Parse(args[3]) : 0);
    }

    public static double Spent() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    public static Relief Grid(AgesAsked a, int[] ground)
    {
        var r = new Relief(a.wide, a.wide, a.cell / 256f) { origin = Asked.At(a, 0) };
        for (int c = 0; c < ground.Length; c++) r.h[c] = ground[c] / 65536f;
        r.Peaked();
        return r;
    }

    static void Look(string folder, string[] args)
    {
        foreach (string isle in new[] { "dome", "valley" })
        {
            if (args.Length > 2 && args[2] != isle) continue;
            var a = isle == "dome" ? Asked.OfDome(4f, 60f) : Asked.OfValley(6f, 60f);
            for (int k = 3; k < args.Length; k++)
            {
                var kv = args[k].Split('=');
                typeof(AgesAsked).GetField(kv[0]).SetValue(a, int.Parse(kv[1]));
            }
            double before = Spent();
            var ages = new LongAges(a);
            Console.WriteLine($"{isle}: {a.wide} wide, {Spent() - before:0} ms");
            var was = Grid(a, a.ground);
            before = Spent();
            var beds = new StreamBeds(ages, 12000.0);
            var laid = beds.Whole();
            Console.WriteLine($"{beds.all.Count} streams, {Spent() - before:0} ms; the longest {beds.all.Max(b => b.many) * 2} m");
            var now = Grid(a, laid);
            Console.WriteLine($"peak {was.peak:0} to {now.peak:0}");
            Console.WriteLine(Reading.Head);
            Console.WriteLine(Reading.Of(was).Row("today"));
            Console.WriteLine(Reading.Of(now).Row("worn"));
            Relief.Row(new List<Picture> { was.Hillshade(800), now.Hillshade(800) }).Save(Path.Combine(folder, isle + ".png"));
        }
    }
}

public static class StormTried
{
    public static void Run(string folder, string isle, int wanted)
    {
        var a = isle == "dome" ? Asked.OfDome(4f, 60f) : Asked.OfValley(6f, 60f);
        var ages = new LongAges(a);
        var beds = new StreamBeds(ages, 12000.0);
        var island = beds.Whole();
        var mouths = beds.all.Select((b, i) => (b, i)).Where(p => p.b.into < 0).OrderByDescending(p => p.b.water[p.b.many - 1]).Take(6).ToList();
        foreach (var (b, i) in mouths) Console.WriteLine($"stream {i}: {b.many * 2} m, {b.water[b.many - 1] / 1e6:0.000} km2, half {b.half[b.many - 1] / 256f:0.0} m, floor {b.floor.Max() / 256f:0.0}, bend most {b.bend.Max()}, slope last 100 m {b.slope.Skip(b.many - 50).Average() / 256f:0.000}, bed 100 m up {b.bed[Math.Max(0, b.many - 50)] / 65536f:0.0}");
        int which = mouths[wanted].i;
        foreach (int keep in new[] { 256, 130, 0 })
        {
            double before = Program.Spent();
            var storm = new StormGround(beds, island, which, 170, StormGround.Town(beds.all[which], keep, 1770));
            var calm = Of(storm, storm.start);
            double made = Program.Spent() - before;
            before = Program.Spent();
            for (int s = 0; s < 40; s++) storm.Step(StormGround.Flood(s, 40));
            double ran = Program.Spent() - before;
            double Deep(Func<int, bool> of) => Enumerable.Range(0, storm.many).Where(of).Select(c => (storm.start[c] - (double)storm.ground[c]) / 65536.0).DefaultIfEmpty().Max();
            Console.WriteLine($"kept {keep}: {storm.many} cells, made in {made:0} ms, 40 steps in {ran:0} ms; cut {storm.cutAll / 65536 / 4:0} m3, laid {storm.laidAll / 65536 / 4:0}, to the sea {storm.seaAll / 65536 / 4:0}; deepest bed {Deep(c => Math.Abs(storm.off[c]) < storm.half[storm.station[c]]):0.00}, bank {Deep(c => Math.Abs(storm.off[c]) >= storm.half[storm.station[c]] && storm.station[c] < storm.mouth - 12):0.00}, in town's bank {Deep(c => storm.station[c] + storm.first >= storm.kept.from && storm.station[c] + storm.first <= storm.kept.to && Math.Abs(storm.off[c]) >= storm.half[storm.station[c]]):0.00}");
            double Lost(int side) => Enumerable.Range(0, storm.many).Count(c => storm.off[c] * side > storm.half[storm.station[c]] && storm.station[c] + storm.first >= storm.kept.from + 3 && storm.station[c] + storm.first <= storm.kept.to - 3 && storm.start[c] - storm.ground[c] > 16000) / 4.0;
            Console.WriteLine($"kept {keep}: the town's banks lose {Lost(1):0} and {Lost(-1):0} m2 over {(storm.kept.to - storm.kept.from - 6) * 2} m; the wild banks {Enumerable.Range(0, storm.many).Count(c => Math.Abs(storm.off[c]) > storm.half[storm.station[c]] && storm.station[c] < storm.mouth - 14 && storm.start[c] - storm.ground[c] > 16000) / 4.0:0} m2 over {(storm.mouth - 14) * 2} m");
            var after = (int[])storm.ground.Clone();
            storm.Runs(0);
            var shown = Of(storm, after);
            using var kept1 = new MemoryStream();
            using (var packed = new System.IO.Compression.DeflateStream(kept1, System.IO.Compression.CompressionLevel.SmallestSize, true)) foreach (int c in Enumerable.Range(0, storm.many)) packed.WriteByte((byte)(sbyte)Math.Clamp((storm.ground[c] - storm.start[c]) / 1311, -127, 127));
            Console.WriteLine($"kept {keep}: its whole change is {kept1.Length} bytes, at 2 cm");
            for (int d = 0; d < 6; d++) storm.Day();
            Relief.Row(new List<Picture> { calm, shown, Of(storm, storm.ground) }).Save(Path.Combine(folder, $"storm-{isle}-{keep}.png"));
        }
    }

    static Picture Of(StormGround s, int[] g)
    {
        var p = new Picture(s.wide, s.tall);
        for (int y = 0; y < s.tall; y++)
            for (int x = 0; x < s.wide; x++)
            {
                int i = s.At(x, y), e = s.At(x + 1, y), n = s.At(x, y + 1);
                if (i < 0 || e < 0 || n < 0) continue;
                float h = g[i] / 65536f, dx = (g[e] - g[i]) / 32768f, dy = (g[n] - g[i]) / 32768f, light = Mathf.Clamp01((0.75f + dx * 0.6f - dy * 0.4f) / Mathf.Sqrt(1f + dx * dx + dy * dy));
                bool wet = g[i] < s.Level(i) && Math.Abs(s.off[i]) < s.half[s.station[i]] + 300 || h < 0f;
                var c = wet ? new Color(0.35f, 0.5f, 0.6f) : h < 1.2f ? new Color(0.9f, 0.82f, 0.62f) : new Color(0.5f, 0.62f, 0.35f);
                p.Set(x, s.tall - 1 - y, c.r * light * 1.2f, c.g * light * 1.2f, c.b * light * 1.2f);
            }
        return p;
    }
}

public static class PageTold
{
    public static void Run(string folder)
    {
        Tell(folder, "dome", "A jungle island", Asked.OfDome(4f, 60f));
        Tell(folder, "valley", "The Valley Island", Asked.OfValley(6f, 60f));
    }

    static void Tell(string folder, string name, string title, AgesAsked a)
    {
        var bytes = new byte[a.ground.Length * 3];
        for (int c = 0; c < a.ground.Length; c++)
        {
            short cm = (short)(a.ground[c] / 655);
            bytes[c] = (byte)(cm & 255);
            bytes[a.ground.Length + c] = (byte)((cm >> 8) & 255);
            bytes[a.ground.Length * 2 + c] = (byte)Math.Min(255, a.holds[c]);
        }
        using var to = new MemoryStream();
        using (var packed = new System.IO.Compression.DeflateStream(to, System.IO.Compression.CompressionLevel.SmallestSize, true)) packed.Write(bytes);
        File.WriteAllText(Path.Combine(folder, name + ".json"), FormattableString.Invariant($"{{\"title\":\"{title}\",\"wide\":{a.wide},\"cell\":{a.cell},\"seed\":{a.seed},\"digest\":{Digest(a)},\"packed\":\"{Convert.ToBase64String(to.ToArray())}\"}}\n"));
        Console.WriteLine($"{name}: {new FileInfo(Path.Combine(folder, name + ".json")).Length} bytes");
    }

    static uint Digest(AgesAsked a)
    {
        for (int c = 0; c < a.holds.Length; c++) a.holds[c] = Math.Min(255, a.holds[c]);
        a.RainFrom(87, 50);
        var beds = new StreamBeds(new LongAges(a), 12000.0);
        var island = beds.Whole();
        int which = Biggest(beds);
        var storm = new StormGround(beds, island, which, 170, StormGround.Town(beds.all[which], 130, 1770));
        for (int s = 0; s < 40; s++) storm.Step(StormGround.Flood(s, 40));
        uint sum = 2166136261;
        foreach (int g in island) sum = unchecked((sum ^ (uint)g) * 16777619);
        foreach (int g in storm.ground) sum = unchecked((sum ^ (uint)g) * 16777619);
        return sum;
    }

    public static int Biggest(StreamBeds beds)
    {
        int best = -1;
        for (int k = 0; k < beds.all.Count; k++)
            if (beds.all[k].into < 0 && (best < 0 || beds.all[k].water[beds.all[k].many - 1] > beds.all[best].water[beds.all[best].many - 1])) best = k;
        return best;
    }
}
