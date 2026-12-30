// Scripted people who bring the last boat in (-last-boat, LastBoat), a quarter of a second at a time: they know only what they see, and stand a lamp where they see his light from. One takes the crew's lamp up the slope behind the old woman's, where they think the gap is (wrong by some metres), stands it down and looks; when he calls no they shift it to the other side of where his light stopped, and never quite enough. Kinds: Two, one at the low lamp who says left or right; Clumsy, who guess worse and fetch the lamp away while he is coming; Wanders, one of whom goes off; Late, one of whom comes in the middle; Alone, who runs down to look each time; Beach, who only waves a lamp by the water; Idle, who sit by the fire. Slow makes every walk and every wondering longer. What was told is read back by a friend's copy each step. How long they wonder and look on is a guess.
using System;
using System.Collections.Generic;
using UnityEngine;

public enum BoatKind { Two, Clumsy, Wanders, Late, Alone, Beach, Idle }

public sealed class BoatCrew
{
    public const float Walks = 2.4f, Wonders = 18f, Talks = 4f, RunsDown = 7f, StepsAside = 5f, FirstWrong = 12f, WorseWrong = 24f, Corrects = 0.75f, ComesAt = 90f, HeldHigh = 1.1f, StandsHigh = 0.17f;

    readonly BoatKind kind;
    readonly float slow;
    readonly int seed;
    LastBoatHome home;
    readonly List<BoatLamp> lamps = new();
    readonly List<Vector2> way = new();
    Vector2 at, lamp;
    bool carried = true, spoilt, came;
    float waits;
    double world, back = double.NaN;
    BoatDoes was;
    LastEvening before;
    int guesses;

    public readonly NightWaits night = new();
    public readonly List<string> book = new();
    public readonly List<double> moments = new();
    public double Began { get; private set; } = double.NaN;
    public double Ended { get; private set; } = double.NaN;
    public int Noes { get; private set; }
    public int Turned { get; private set; }
    public int Letters { get; private set; }
    public bool Helped => home.rule.said.helped;
    public LastBoatSaid Friend { get; private set; } = new();
    public LastBoatHome Home => home;
    public Vector2 At => at;
    public Vector2 Lamp => carried ? at : lamp;
    public bool Carried => carried;

    public BoatCrew(LastBoatHome home, BoatKind kind, int seed, float slow = 1f)
    {
        (this.home, this.kind, this.seed, this.slow) = (home, kind, seed, slow);
        at = home.water.home.near - home.water.home.Seaward * 12f;
        waits = Wonders * slow;
    }

    void Notes(string what)
    {
        moments.Add(world);
        book.Add(FormattableString.Invariant($"{world - (double.IsNaN(Began) ? world : Began),5:0} s {what}"));
    }

    public void Midnight(LastBoatHome next) => home = next.Follows(home);

    float High(Vector2 p, bool held) => home.water.height(p) + (held ? HeldHigh : StandsHigh);

    public bool Steps(double now, float t, int day, bool fair = true)
    {
        world = now;
        lamps.Clear();
        home.Lamps(now, t, lamps);
        var rule = home.rule;
        if (rule.said.Out && kind != BoatKind.Idle) Acts();
        if (kind != BoatKind.Idle) lamps.Add(new BoatLamp { at = Lamp, high = High(Lamp, carried) });
        bool told = rule.Step(now, day, home.alive.HourAt(t), fair, home.Dawn(now, t), home.Near(at), lamps);
        home.Step(now, t);
        if (rule.UnderWayByThem) night.Stirred();
        if (told)
        {
            Friend = LastBoatSaid.Read(rule.said.Text) ?? throw new InvalidOperationException("what was told is not read: " + rule.said.Text);
            Letters = Math.Max(Letters, rule.said.Text.Length);
        }
        Sees();
        return told;
    }

    void Sees()
    {
        var said = home.rule.said;
        if (said.evening == LastEvening.Out && before != LastEvening.Out) { Began = world; Notes("a call from the dark water, and a small light"); }
        if (said.does != was && said.evening != LastEvening.Not && !double.IsNaN(Began))
        {
            string what = said.does switch
            {
                BoatDoes.One => "he holds his light up and waits",
                BoatDoes.Seeks => "his light goes sideways and swings less",
                BoatDoes.Comes => "he has the line: the light is high and still, he comes",
                BoatDoes.Breaks => "it breaks before him: he waves it fast",
                BoatDoes.Backs => "he backs out",
                BoatDoes.Refuses => "he shakes it: not that way",
                BoatDoes.Inside => "through the gap",
                BoatDoes.Ashore => "ashore",
                _ => "he sees nothing",
            };
            Notes(what);
            if (said.does == BoatDoes.Breaks) Noes++;
            if (said.does == BoatDoes.Backs && was == BoatDoes.Comes) Turned++;
            if (said.does == BoatDoes.Ashore) Ended = world;
        }
        (was, before) = (said.does, said.evening);
    }

    Vector2 Behind(float aside, float metres = 34f)
    {
        var line = home.water.home;
        var side = new Vector2(line.Seaward.y, -line.Seaward.x);
        for (float b = metres; b > 10f; b -= 3f)
        {
            var p = home.lampAt - line.Seaward * b + side * aside;
            if (Stands(p)) return p;
        }
        return home.lampAt - line.Seaward * 10f + side * aside;
    }

    bool Stands(Vector2 p) => !home.alive.plan.huts.Exists(h => h.Outside(p) < 0.6f) && home.water.height(p) > 0.8f;

    Vector2 InSight(Vector2 p)
    {
        var line = home.water.home;
        var side = new Vector2(line.Seaward.y, -line.Seaward.x);
        var his = home.rule.said.At(world);
        for (float off = 0f; off <= StepsAside; off += 0.5f)
            foreach (float s in new[] { 1f, -1f })
                if (p + side * (s * off) is var q && Stands(q) && home.water.Sees(his, q, High(q, false))) return q;
        return p;
    }

    float guess = float.NaN;

    float Guess()
    {
        float wrong = kind == BoatKind.Clumsy ? WorseWrong : FirstWrong;
        if (float.IsNaN(guess)) return guess = (Seeded.Unit(seed, (int)kind, 5760) < 0.5f ? -1f : 1f) * wrong * (0.6f + 0.4f * Seeded.Unit(seed, (int)kind, 5761));
        var said = home.rule.said;
        float stopped = home.water.Aside(said.At(world)), between = Mathf.Max(10f, (lamp - home.lampAt).magnitude), gap = home.water.reef;
        return guess += stopped * between / gap * (kind == BoatKind.Clumsy && guesses < 2 ? 0.45f : Corrects);
    }

    bool Goes(Vector2 to)
    {
        if (way.Count == 0 || (way[way.Count - 1] - to).magnitude > 0.5f)
        {
            way.Clear();
            way.AddRange((at - to).magnitude > 25f ? home.alive.crowd.folk.routes.Walk(at, to, true) : new List<Vector2> { to });
        }
        float left = Walks / slow * LastBoat.Tick;
        night.Stirred();
        while (way.Count > 0 && left > 0f)
        {
            float d = (way[0] - at).magnitude;
            if (d > left)
            {
                at += (way[0] - at) / d * left;
                return false;
            }
            at = way[0];
            left -= d;
            way.RemoveAt(0);
        }
        return way.Count == 0;
    }

    void Acts()
    {
        var said = home.rule.said;
        double into = world - Began;
        if (kind == BoatKind.Late && !came && into < ComesAt) return;
        if (!came && kind == BoatKind.Late) Notes("a second one comes, with the lamp");
        came = true;
        if (waits > 0f) { waits -= LastBoat.Tick; night.Stirred(); return; }
        if (kind == BoatKind.Beach) { carried = true; Goes(home.lampAt + new Vector2(home.water.home.Seaward.y, -home.water.home.Seaward.x) * 8f * Mathf.Sin((float)into * 0.1f)); return; }
        if (!double.IsNaN(back) && carried)
        {
            if (!Goes(Behind(guess))) return;
            Stands();
            back = double.NaN;
            return;
        }
        if (kind == BoatKind.Clumsy && !spoilt && said.does == BoatDoes.Comes && world - said.doing > 12.0)
        {
            if (!Goes(lamp)) return;
            (spoilt, carried, back) = (true, true, world);
            guess -= 14f;
            Notes("somebody fetches the lamp nearer, to see better");
            return;
        }
        bool nothing = !carried && said.does is BoatDoes.One or BoatDoes.Lost && world - stood > 45.0 * slow && lamps.Count > 0;
        if (nothing) guess *= 0.4f;
        bool wants = guesses == 0 || nothing || !carried && said.does == BoatDoes.Refuses;
        if (carried && guesses > 0) { if (Goes(target)) Stands(); return; }
        if (!wants) return;
        if (guesses > 0 && !Goes(lamp)) return;
        target = InSight(Behind(nothing ? guess : Guess(), nothing ? 22f + 6f * (guesses % 3) : 34f));
        guesses++;
        carried = true;
        bool two = kind is BoatKind.Two or BoatKind.Clumsy || kind == BoatKind.Wanders && into < 60.0 || kind == BoatKind.Late;
        waits = (two ? Talks : RunsDown * 2f) * slow;
    }

    Vector2 target;
    double stood;

    void Stands()
    {
        (lamp, carried, stood) = (at, false, world);
        waits = 2f * slow;
        Notes("their lamp stands behind the other");
    }
}
