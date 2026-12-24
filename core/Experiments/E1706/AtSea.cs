// The three answers to an ordinary storm for a boat off home (#1706): from how far each boat still gets in, turning for home at each sign, by the boats' measured speeds in the weather it meets (BoatWay); how much of the storm one meets who runs across its way instead; and what the near isle's far side is worth: the storm and the swell there against the open sea off home.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class AtSea
{
    const double Tick = 20.0;
    static readonly (string name, float lead)[] Signs = { ("the wisps", StormsAtHome.CirrusLead), ("the swell", StormsAtHome.SwellLead), ("the sail over the tree", HomeStorm.SailUpBy) };
    static readonly AskBoat[] Boats = { AskBoat.Raft, AskBoat.Canoe, AskBoat.Ship };

    static (float left, float worst, float level) Sail(EveningWeather sea, AskBoat boat, Vector2 from, Vector2 to, double at, double until, PaceSettings pace)
    {
        var p = from;
        float worst = 0f, level = 0f;
        for (; at < until; at += Tick)
        {
            var way = to - p;
            if (way.magnitude < 40f) break;
            var now = sea.At(p, at);
            level = Mathf.Max(level, now.level);
            worst = Mathf.Max(worst, now.overhead ? now.size : 0f);
            p += way.normalized * Mathf.Min(way.magnitude, BoatWay.MetresASecond(boat, now, way.normalized) * (float)Tick);
        }
        return ((to - p).magnitude, worst, level);
    }

    public static int Say(int from, int to)
    {
        var turned = new Dictionary<(int sign, int boat), List<float>>();
        var ran = new Dictionary<(int sign, int boat), List<bool>>();
        var isle = new List<string>();
        Parallel.For(from, to + 1, new ParallelOptions { MaxDegreeOfParallelism = 4 }, seed =>
        {
            var pace = PaceSettings.Default;
            pace[StormsAtHome.On] = 1f;
            var f = StormsAtHome.Until(seed, pace, 60000.0)[0];
            double comes = StormsAtHome.WorldOf(f.overheadAt, pace), goes = StormsAtHome.WorldOf(f.Leaves, pace);
            var sea = new EveningWeather(seed, pace);
            var home = IslandsSeen.Home(seed);
            var dock = home.DockHead;
            var seaward = home.VillageWay;
            var way = WeatherCells.Steering(seed);
            var across = new Vector2(way.y, -way.x);
            for (int s = 0; s < Signs.Length; s++)
                for (int b = 0; b < Boats.Length; b++)
                {
                    float most = 0f;
                    for (float d = 250f; d <= 6000f; d += 250f)
                    {
                        if (Sail(sea, Boats[b], dock + seaward * d, dock, comes - Signs[s].lead, comes, pace).left > 40f) break;
                        most = d;
                    }
                    var at = dock + seaward * 2000f;
                    float side = Vector2.Dot(at - StormsAtHome.Village(seed), across) >= 0f ? 1f : -1f;
                    bool clear = Sail(sea, Boats[b], at, at + across * side * 9000f, comes - Signs[s].lead, goes + 300.0, pace).worst <= 0f;
                    lock (turned)
                    {
                        if (!turned.TryGetValue((s, b), out var l)) (turned[(s, b)], ran[(s, b)]) = (l = new List<float>(), new List<bool>());
                        l.Add(most);
                        ran[(s, b)].Add(clear);
                    }
                }
            float open = 0f, hid = 0f, there = 0f, seaOpen = 0f, seaThere = 0f;
            var systems = new WeatherCells.Systems();
            var bend = new SwellBend();
            var toward = way;
            var isleSeen = new SwellBend.Island { centre = IslandPlan.NearIsleCentre, width = NearIsle.Radius, lee = SwellBend.LeeLength(NearIsle.Radius), reach = SwellBend.LeeLength(NearIsle.Radius) * SwellBend.ReachPerLee };
            var behind = IslandPlan.NearIsleCentre + way * 450f;
            var offHome = dock + seaward * 1500f;
            var swell = new StormSwell();
            for (double t = comes - 900.0; t < goes + 900.0; t += 30.0)
            {
                WeatherAhead.Moment a = WeatherAhead.At(seed, offHome, t, pace, 0f, 15f, systems), c = WeatherAhead.At(seed, behind, t, pace, 0f, 15f, systems);
                seaOpen = Mathf.Max(seaOpen, a.strength);
                seaThere = Mathf.Max(seaThere, c.strength);
                there = Mathf.Max(there, c.storm);
                swell.Find(seed, a.weather, pace, offHome, false);
                open = Mathf.Max(open, swell.Height());
                swell.Find(seed, a.weather, pace, behind, false);
                hid = Mathf.Max(hid, swell.Height() * SwellBend.Lee(isleSeen, toward, behind));
            }
            lock (isle) isle.Add($"{seed,2}: size {f.size:0.00}, the storm goes {Vector2.Dot(World.Offset(StormsAtHome.Village(seed), behind), across) / 1000f:0.0} km aside of the near isle: storm there {there:0.00}, wind {seaThere:0.0} against {seaOpen:0.0} off home, swell {hid:0.0} m against {open:0.0}");
        });
        isle.Sort();
        foreach (string l in isle) Console.WriteLine(l);
        for (int s = 0; s < Signs.Length; s++)
            for (int b = 0; b < Boats.Length; b++)
            {
                var l = turned[(s, b)];
                l.Sort();
                Console.WriteLine($"{Boats[b]} turning at {Signs[s].name} ({Signs[s].lead / 60f:0.0} min before): is in from {l[l.Count / 10] / 1000f:0.0#} km in nine worlds of ten, {l[l.Count / 2] / 1000f:0.0#} in the middle one, {l[^1] / 1000f:0.0#} at best; running across its way from 2 km out goes clear in {ran[(s, b)].Count(x => x)} of {l.Count}");
            }
        return 0;
    }
}
