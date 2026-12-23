// `dotnet run --project core/Islands -c Release -- village-weather <what>` (-village-weather): `spells <seed> <days>` the showers and the fogs over the home village day by day and what reading a day ahead costs.
using System;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

[PlaceTool("village-weather")]
public static class VillageWeatherTool
{
    public static int Run(string[] args)
    {
        HomeVillageLaid.Made = true;
        string what = args.Length > 1 ? args[1] : "spells";
        int N(int k, int usual) => args.Length > k ? int.Parse(args[k]) : usual;
        return what switch
        {
            "spells" => Spells(N(2, 1), N(3, 8)),
            "through" => Through(N(2, 1)),
            "shower" => Shower(N(2, 1), args.Length > 3 ? float.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture) : 15f, args.Length > 4),
            _ => 1,
        };
    }

    static string At(float t, float hour) => $"{(int)(t / hour):00}:{(int)(t / hour % 1f * 60f):00}";

    static int Through(int seed)
    {
        var alive = HomeVillageAlive.Of(IslandPlan.Home(seed), MakeWayTool.Rows, MakeWayTool.Frames, 3);
        Crossed(alive, "home");
        var clock = Stopwatch.StartNew();
        var g = alive.WaysGround();
        Console.WriteLine($"the way's ground {clock.ElapsedMilliseconds} ms, {g.Tiles} tiles");
        clock.Restart();
        var none = NoneThrough.Settle(alive.life, g, 24f * alive.secondsAnHour);
        Console.WriteLine($"settled in {clock.ElapsedMilliseconds} ms: {none.Found} met, {none.Left} left: {string.Join("; ", none.left)}");
        Crossed(alive, "home after");
        return 0;
    }

    static int Shower(int seed, float hour, bool told)
    {
        var alive = HomeVillageAlive.Of(IslandPlan.Home(seed), MakeWayTool.Rows, MakeWayTool.Frames, 3);
        float h = alive.secondsAnHour, drops = hour * h, from = drops + 25f, to = from + 140f;
        var clock = Stopwatch.StartNew();
        var g = alive.WaysGround();
        long ground = clock.ElapsedMilliseconds;
        clock.Restart();
        var day = VillageDay.Lay(alive, VillageSky.Shower((drops, from, to)).WithFog(8f * h, 12f * h), g);
        Console.WriteLine($"ground {ground} ms, the day laid in {clock.ElapsedMilliseconds} ms; {day.ways.Found} met, {day.ways.Left} left {string.Join("; ", day.ways.left)}; roofs {day.rain.roofs.Count}; never in {string.Join(", ", day.rain.neverIn.Select(n => alive.life.people[n.who].name))}; watches {string.Join(", ", day.fog.watches.Select(w => $"{At(w.from, h)}-{At(w.to, h)} {alive.life.people[w.who].name}"))}, {day.fog.strokes.Count} strokes");
        foreach (float t in new[] { drops - 5f, drops + 5f, drops + 12f, from, from + 15f, from + 30f, from + 45f, from + 60f, from + 100f, to, to + 10f, to + 25f, to + 60f, to + 120f })
        {
            int inn = 0, roof = 0, wet = 0;
            var out_ = new System.Collections.Generic.List<string>();
            foreach (var p in alive.life.people)
            {
                var n = alive.life.Now(p, t);
                if (!n.seen) inn++;
                else if (day.rain.Under(n.at) || !n.walks && n.stay.post.roofed) roof++;
                else
                {
                    wet++;
                    out_.Add($"{p.name} {n.act.name}{(n.walks ? "" : " at " + n.stay.post.place)}");
                }
            }
            Console.WriteLine($"{t - from,5:0} s: {inn} in, {roof} under a roof, {wet} out: {string.Join("; ", out_)}   lid {day.Put(HomeStorm.Fire, t):0.0} mats {day.Put(HomeStorm.Mats, t):0.0} washing {day.Put(HomeStorm.Washing, t):0.0} fish {day.Put(HomeStorm.FishRacks, t):0.0} flax {day.Put(HomeStorm.FlaxHung, t):0.0}");
        }
        if (told)
            foreach (var p in alive.life.people)
                Console.WriteLine($"{p.name}: {string.Join(" | ", p.stays.Where(s => s.to > drops - 5f && s.from < to + 100f).Select(s => $"{s.from - from:0}..{s.to - from:0} {(s.Walks ? $"{s.going} {s.Metres:0} m" : s.post.acts[0] + " @" + s.post.place)}"))}");
        return 0;
    }

    static void Crossed(LiveVillage v, string name)
    {
        var people = v.life.people;
        var least = new System.Collections.Generic.Dictionary<(int, int, string), (float d, float t, int many)>();
        var now = new LiveNow[people.Count];
        for (float t = 0f; t < 24f * v.secondsAnHour; t += 0.1f)
        {
            for (int i = 0; i < now.Length; i++) now[i] = v.life.Where(people[i], t);
            for (int i = 0; i < now.Length; i++)
                for (int j = i + 1; j < now.Length; j++)
                {
                    if (!now[i].seen || !now[j].seen) continue;
                    float d = new Vector2(now[i].at.x - now[j].at.x, now[i].at.z - now[j].at.z).magnitude;
                    if (d > 0.45f || Mathf.Abs(now[i].at.y - now[j].at.y) > 1.5f) continue;
                    string kind = (now[i].walks ? "walks" : now[i].act.name) + " / " + (now[j].walks ? "walks" : now[j].act.name);
                    if (now[i].walks || now[j].walks) kind = now[i].walks && now[j].walks ? "both walk" : "one walks";
                    else kind = "neither walks at " + now[i].stay.post?.place;
                    least.TryGetValue((i, j, kind), out var had);
                    least[(i, j, kind)] = (had.many == 0 ? d : Mathf.Min(had.d, d), had.many == 0 ? t : had.t, had.many + 1);
                }
        }
        foreach (var g in least.GroupBy(k => k.Key.Item3).OrderByDescending(g => g.Count()))
            Console.WriteLine($"{name}: {g.Key}: {g.Count()} pairs, {g.Sum(x => x.Value.many) * 0.1f:0} s; {string.Join("; ", g.OrderBy(x => x.Value.d).Take(8).Select(x => $"{people[x.Key.Item1].name}-{people[x.Key.Item2].name} {x.Value.d:0.00} at {At(x.Value.t, v.secondsAnHour)} {x.Value.many * 0.1f:0.0} s"))}");
    }

    static int Spells(int seed, int days)
    {
        var at = World.Of(IslandPlan.Home(seed).village);
        var s = TalkSettings.Default;
        float hour = (float)(s.daySeconds / 24.0);
        var clock = Stopwatch.StartNew();
        for (int day = 0; day < days; day++)
        {
            var sky = VillageSky.Of(seed, at, day, s, PaceSettings.Default);
            Console.WriteLine($"seed {seed} day {day}: rain {string.Join(", ", sky.rain.Select(r => $"{At(r.drops, hour)} {At(r.from, hour)}-{At(r.to, hour)} ({r.to - r.from:0} s)"))}; fog {string.Join(", ", sky.fog.Select(r => $"{At(r.from, hour)}-{At(r.to, hour)}"))}");
        }
        Console.WriteLine($"{clock.Elapsed.TotalMilliseconds / days:0} ms a day read ahead");
        return 0;
    }
}
