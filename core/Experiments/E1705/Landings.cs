// Experiment #1705's landings: #1694's 240 (40 beaches, three moments, without a tide and with it), each left twice, heaved up by one or by two and not heaved at all, followed for half an hour, and a line for each: how long the heave took and how far, or when she first knocked, when the sea had her, where she lay again and how far the walk to her was.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public static class Landings
{
    const float Dt = 2f * CoreBody.PhysicsStep;
    const float Stands = 1.4f, LosesHold = 3f;
    public const string Heading = "landing,seed,kind,side,slope,when,tide,way,people,hs,surf,aground,up_s,up_m,tugs,lies_high,knock1_s,knocks,taken_s,there_s,walk_m,seen_after_m,end,end_away,deep_at_end,bare30";

    sealed class One
    {
        public string way;
        public int people;
        public SandRaft she;
        public Vector2 left;
        public bool letGo;
        public float lostHold;
        public float upAt = -1f, upBy, knock1 = -1f, taken = -1f, there = -1f, walk;
        public RaftRound went;
    }

    public static void Run(string folder, int landings, float minutes, bool bare, bool heavedOnly)
    {
        Directory.CreateDirectory(folder);
        var jobs = (from s in Trials.Spots(40).Where((_, i) => i % Mathf.Max(1, 40 / landings) == 0) from w in Trials.Whens from tide in new[] { false, true } select (s, w, tide)).ToList();
        var lines = new string[jobs.Count][];
        int done = 0;
        Parallel.For(0, jobs.Count, k =>
        {
            lines[k] = Of(jobs[k].s, jobs[k].w, jobs[k].tide, minutes, bare, heavedOnly);
            if (Interlocked.Increment(ref done) % 40 == 0) Console.WriteLine($"{done} of {jobs.Count}, {Trials.Spent():0} s of the processors' time");
        });
        var all = lines.SelectMany(l => l).ToList();
        File.WriteAllText(Path.Combine(folder, "landings.csv"), Heading + "\n" + string.Join("\n", all) + "\n");
        Sums.Say(Path.Combine(folder, "landings.csv"));
    }

    static string[] Of(Trials.Spot spot, string when, bool tide, float minutes, bool bare, bool heavedOnly)
    {
        var beach = spot.beach;
        var isle = beach.isle;
        const double lands = 90.0;
        double begins = Trials.Begins(spot, when), t = begins - lands;
        var skies = new Skies(isle.seed, beach.shore, t - 20.0, minutes * 60.0 + lands + 40.0);
        var sea = new ShoreSea(skies, isle.bed, beach.shore, tide, TideTrial.RangeOf(isle.plan, false));
        sea.Advance(t, beach.shore);
        float line = 0f;
        while (line > -30f && isle.Height(beach.shore + beach.out_ * line) < sea.level) line -= 0.25f;
        while (line < 30f && isle.Height(beach.shore + beach.out_ * line) > sea.level) line += 0.25f;
        var edge = beach.shore + beach.out_ * line;
        var all = new List<One>();
        foreach (var (way, people) in new[] { ("heaved", 1), ("heaved", 2), ("left", 0) })
        {
            if (heavedOnly && people == 0) continue;
            var r = new LeftRaft(isle, sea, skies) { out_ = beach.out_ };
            r.Lie(edge + beach.out_ * 14f, -beach.out_);
            r.Boarded(2f);
            r.Row(1f);
            r.bringTo = edge - beach.out_ * 2f;
            all.Add(new One { way = way, people = people, she = new SandRaft(r, isle, sea) });
        }
        for (; t < begins; t += Dt)
        {
            sea.Advance(t, beach.shore);
            foreach (var o in all) o.she.raft.Tick(t, Dt);
        }
        float hs = sea.SignificantHeight, surf = sea.SurfHeightAt(edge + beach.out_ * 15f);
        LeftRaft copy = null;
        foreach (var o in all)
        {
            o.she.raft.Leave(Left.Sand);
            o.left = o.she.raft.At;
            o.she.people = o.people;
            o.she.way = -beach.out_;
        }
        for (float s = 0f; s < minutes * 60f; s += Dt, t += Dt)
        {
            sea.Advance(t, beach.shore);
            bool waits = false;
            foreach (var o in all)
            {
                var she = o.she;
                var rules = she.rules;
                if (o.people > 0 && o.upAt >= 0f) continue;
                if (o.there >= 0f) continue;
                waits = true;
                o.lostHold = sea.level - isle.Height(she.raft.At) < Stands ? 0f : o.lostHold + Dt;
                o.letGo |= o.lostHold > LosesHold;
                she.people = o.letGo ? 0 : o.people;
                she.Tick(t, Dt);
                if (o.people > 0 && rules.Now == PulledUp.Lies.Up)
                {
                    o.upAt = s;
                    o.upBy = (she.raft.At - o.left).magnitude;
                    if (bare && o.people == 1)
                    {
                        copy = new LeftRaft(isle, sea, skies) { out_ = beach.out_ };
                        copy.Lie(she.raft.At, -beach.out_);
                        (copy.body.position, copy.body.rotation) = (she.raft.body.position, she.raft.body.rotation);
                        copy.Leave(Left.Sand);
                    }
                }
                if (o.knock1 < 0f && rules.Knocks > 0) o.knock1 = s;
                if (o.taken < 0f && rules.Now == PulledUp.Lies.Taken) o.taken = s;
                if (she.round != null) o.went = she.round;
                if (she.found) (o.there, o.walk) = (s, o.went.Walk);
            }
            if (copy != null)
            {
                copy.Tick(t, Dt);
                copy.Watch(s, Dt);
                waits |= !copy.Gone;
            }
            if (!waits) break;
        }
        return all.Select(o =>
        {
            var at = o.she.raft.At;
            var rules = o.she.rules;
            string end = o.she.found ? "found" : o.she.round != null ? "going round" : rules.Now == PulledUp.Lies.Up ? "up" : rules.Now == PulledUp.Lies.Taken ? "taken" : rules.Slipping ? "half in" : "lies";
            return string.Join(",", new object[]
            {
                spot.number, isle.seed, isle.plan.kind, spot.side, F(beach.slope), when, tide ? 1 : 0, o.way, o.people, F(hs), F(surf), o.she.raft.landedIn >= 0f ? 1 : 0, F(o.upAt), F(o.upBy), rules.Tugs, F(isle.Height(at) - sea.level), F(o.knock1), rules.Knocks, F(o.taken), F(o.there), F(o.walk),
                o.went != null ? F(Seen.WalkBefore(isle, o.left, o.went)) : "-1", end, F((at - o.left).magnitude), F(sea.level - isle.Height(at)), o.people == 1 && copy != null ? F((copy.At - copy.leftAt).magnitude) : "-1",
            });
        }).ToArray();
    }

    static string F(float v) => v.ToString("0.##");
}
