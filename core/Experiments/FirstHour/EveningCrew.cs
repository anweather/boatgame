// Scripted people who bring the hens home (-first-evening, HensOut), a quarter of a second at a time: they know only what they have seen. They go straight at the first hen, learn from a fright to come from behind her and to stand still with the lamp, and later not to walk close to whoever has a hen. Kinds: Good, who learn at the first fright; Clumsy, who learn late, run, and hold the lamp too near; Wanders, one of whom goes off after a while; Late, one of whom comes in the middle; Alone; Idle, who stand by the fire; Chases, who run after them in the dark. What was told is read back by a friend's copy each step, so both machines can be compared. How long they wonder, laugh and look on (Wonders, Laughs, Admires) is a guess.
using System;
using System.Collections.Generic;
using UnityEngine;

public enum EveningKind { Good, Clumsy, Wanders, Late, Alone, Idle, Chases }

public sealed class EveningCrew
{
    public const float Walks = 2.6f, Runs = 5.4f, Looks = 9f, SeesTo = 11f, HearsTo = 28f, WandersAt = 50f, ComesAt = 60f, Wonders = 14f, Laughs = 6f, Admires = 7f, Bends = 1.5f;

    sealed class One
    {
        public int who, hen = -1, frights;
        public Vector2 at, goal, was;
        public bool lamp, gone, here = true;
        public float waits, pace;
        public List<Vector2> way;
        public Vector2 wayTo;
        public Vector2? stood;
    }

    readonly EveningKind kind;
    VillageBeasts beasts;
    HensOut rule;
    readonly Vector2 fire;
    readonly List<One> all = new();
    readonly List<BeastCrew> crew = new();
    readonly List<HenLight> lights = new();
    readonly int learnsAfter;
    double world;
    int toldTo = -1, frights;

    public bool acts = true;
    public float slow = 1f;
    public readonly NightWaits night = new();
    public readonly List<string> book = new();
    public readonly List<double> moments = new();
    public HensOutSaid Friend { get; private set; } = new();
    public int Frights => frights;
    public int Spilt { get; private set; }
    public double Began { get; private set; } = double.NaN;
    public double Ended { get; private set; } = double.NaN;
    public int Brought => rule.said.brought;
    public double Took => Ended - Began;
    public int Words { get; private set; }

    public EveningCrew(VillageBeasts beasts, EveningKind kind, Vector2 from, bool lamp = true)
    {
        (this.beasts, this.kind, rule) = (beasts, kind, beasts.HensOut);
        fire = beasts.alive.plan.site.middle;
        learnsAfter = kind switch { EveningKind.Clumsy => 3, EveningKind.Chases => int.MaxValue, _ => 1 };
        all.Add(new One { who = 1, at = from, goal = from });
        if (kind is not (EveningKind.Alone or EveningKind.Chases)) all.Add(new One { who = 2, at = from + Vector2.right, goal = from, lamp = lamp, here = kind != EveningKind.Late });
        else all[0].lamp = lamp && kind == EveningKind.Alone;
        if (kind == EveningKind.Late) (all[0].lamp, all[1].lamp) = (lamp, false);
    }

    void Notes(string what)
    {
        moments.Add(world);
        book.Add($"{world - (double.IsNaN(Began) ? world : Began),5:0} s {what}");
    }

    public void Midnight(VillageBeasts next)
    {
        next.EveningTold(HensOutSaid.Read(rule.said.Text));
        (beasts, rule) = (next, next.HensOut);
    }

    public IEnumerable<(int who, Vector2 at, float turn, bool lamp)> Where(double now)
    {
        foreach (var p in all)
        {
            var to = p.at - p.was;
            if (p.pace < 0.8f || to.sqrMagnitude < 1e-4f)
                foreach (var h in rule.said.hens)
                    if (h.Out && (h.At(now) - p.at).magnitude is > 0.1f and < 9f) to = h.At(now) - p.at;
            yield return (p.who, p.at, Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg, p.lamp && p.stood == null);
        }
    }

    public Vector2 Middle => all[0].at;

    public void Stands(Vector2 at)
    {
        foreach (var p in all) (p.at, p.goal, p.pace, p.waits) = (beasts.big.Nearest(at), at, 1f, 0f);
    }

    public double Plays(double fromWorld, float fromT, float toT, bool waits)
    {
        double now = fromWorld, daySeconds = 24.0 * beasts.alive.secondsAnHour;
        float t = fromT;
        while (t < toT && double.IsNaN(Ended))
        {
            float held = waits ? night.Step(HensOut.Tick, beasts.alive.HourAt(t), rule.Going, daySeconds) : 0f;
            beasts.EveningWaits(held);
            now += HensOut.Tick;
            t += HensOut.Tick - held;
            Steps(now + 0.01, t);
        }
        return now;
    }

    public void Steps(double now, float t)
    {
        world = now;
        Arrives(ComesAt);
        var was = Array.ConvertAll(rule.said.hens, h => h.does);
        if (acts && rule.said.evening == HensEvening.Out) foreach (var p in all) if (p.here) Acts(p);
        crew.Clear();
        lights.Clear();
        foreach (var p in all)
        {
            if (!p.here) continue;
            crew.Add(new BeastCrew { who = p.who, feet = new Vector3(p.at.x, 0f, p.at.y), hand = new Vector3(p.at.x, 1.2f, p.at.y), pace = p.pace });
            if (p.lamp) lights.Add(new HenLight { at = p.stood ?? p.at, reach = HensOut.ShineReach, pace = p.stood != null ? 0f : p.pace, loose = true });
        }
        beasts.Step(world, t, crew, null);
        bool told = beasts.EveningSteps(world, t, crew, lights, true);
        if (told || (int)(world / 3.0) != toldTo)
        {
            toldTo = (int)(world / 3.0);
            Friend = HensOutSaid.Read(rule.said.Text) ?? throw new InvalidOperationException("what was told is not read: " + rule.said.Text);
            Words = Math.Max(Words, rule.said.Text.Length);
        }
        Sees(was);
    }

    void Sees(HenDoes[] was)
    {
        if (double.IsNaN(Began) && rule.said.evening == HensEvening.Creaks) { Began = world; Notes("the pole creaks and slips"); foreach (var p in all) p.waits = Wonders * slow; }
        if (double.IsNaN(Began)) return;
        for (int k = 0; k < was.Length; k++)
        {
            var now = rule.said.hens[k].does;
            if (now == was[k]) continue;
            if (now == HenDoes.Flies && was[k] == HenDoes.Roosts) Notes($"hen {k + 1} flies out");
            else if (now == HenDoes.Flies && was[k] == HenDoes.Held) { Spilt++; Learns(k); Notes($"hen {k + 1} is out of their arms again"); }
            else if (now == HenDoes.Flies && was[k] is HenDoes.Sits or HenDoes.Stares) { frights++; Learns(k); Notes($"hen {k + 1} takes fright"); }
            else if (now == HenDoes.Held) Notes($"hen {k + 1} in somebody's arms");
            else if (now == HenDoes.Comes) Notes($"hen {k + 1} walks home by herself");
            else if (now == HenDoes.Roosts) 
            {
                Notes($"hen {k + 1} up on the pole");
                foreach (var p in all) if ((p.at - rule.foot).magnitude < 6f) p.waits = Mathf.Max(p.waits, Admires * slow);
            }
        }
        if (rule.said.evening is HensEvening.In or HensEvening.Over) { Ended = world; Notes("all in"); }
    }

    void Learns(int hen)
    {
        foreach (var p in all)
            if (p.here && (p.at - rule.said.hens[hen].At(world)).magnitude < Looks && kind != EveningKind.Chases)
            {
                p.frights++;
                p.waits = Mathf.Max(p.waits, Laughs * slow);
            }
        foreach (var p in all) if (p.hen == hen && rule.said.hens[hen].who != p.who) p.hen = -1;
    }

    void Goes(One p, Vector2 to, float pace)
    {
        if (p.way == null || (p.wayTo - to).magnitude > 0.6f || p.way.Count == 0)
        {
            p.wayTo = to;
            p.way = beasts.big.Way(p.at, beasts.big.Nearest(to));
            p.way?.RemoveAt(0);
        }
        night.Stirred();
        float left = pace / slow * HensOut.Tick;
        var was = p.was = p.at;
        while (p.way != null && p.way.Count > 0 && left > 0f)
        {
            float d = (p.way[0] - p.at).magnitude;
            if (d <= left)
            {
                p.at = p.way[0];
                p.way.RemoveAt(0);
                left -= d;
                continue;
            }
            p.at += (p.way[0] - p.at) / d * left;
            left = 0f;
        }
        p.pace = Mathf.Lerp(p.pace, (p.at - was).magnitude / HensOut.Tick, 0.6f);
    }

    void Stands(One p) => p.pace = Mathf.Lerp(p.pace, 0f, 0.6f);

    int Nearest(One p, float within)
    {
        int best = -1;
        for (int k = 0; k < rule.said.hens.Length; k++)
        {
            ref var h = ref rule.said.hens[k];
            if (h.does is not (HenDoes.Sits or HenDoes.Stares)) continue;
            float d = (h.At(world) - p.at).magnitude;
            if (d < within) (best, within) = (k, d);
        }
        return best;
    }

    One Other(One p) => all.Find(o => o != p && o.here && !o.gone && (o.at - p.at).magnitude < 60f);

    void Acts(One p)
    {
        double into = world - Began;
        if (kind == EveningKind.Idle) { Stands(p); return; }
        if (kind == EveningKind.Wanders && p.who == 2 && into > WandersAt)
        {
            if (p.lamp) (p.lamp, all[0].lamp, all[0].stood) = (false, true, p.at);
            p.gone = true;
            Goes(p, beasts.alive.plan.site.DockHead, Walks);
            return;
        }
        if (p.waits > 0f)
        {
            p.waits -= HensOut.Tick;
            Stands(p);
            return;
        }
        int held = Array.FindIndex(rule.said.hens, h => h.does == HenDoes.Held && h.who == p.who);
        if (held >= 0) { Carries(p, held); return; }
        var other = Other(p);
        if (kind == EveningKind.Chases) { Chases(p); return; }
        if (other == null) ByHimself(p);
        else if (p.lamp) Lights(p, other);
        else Catches(p, other);
    }

    void Carries(One p, int hen)
    {
        Goes(p, rule.foot, Walks);
        if ((p.at - rule.foot).magnitude < 1.2f && rule.LetsGo(hen, p.who, p.at, world)) p.waits = 2f;
    }

    void Chases(One p)
    {
        int k = Nearest(p, 99f);
        if (k < 0) { Stands(p); return; }
        var at = rule.said.hens[k].At(world);
        if ((at - p.at).magnitude < 2.2f) rule.Takes(k, p.who, p.at, world);
        else Goes(p, at, Runs);
    }

    bool Fetches(One p)
    {
        if (p.stood is not { } lamp) return false;
        Goes(p, lamp, Walks);
        if ((p.at - lamp).magnitude > 1f) return true;
        p.stood = null;
        p.waits = Bends * slow;
        return true;
    }

    void Lights(One p, One other)
    {
        if (Fetches(p)) return;
        int carried = Array.FindIndex(rule.said.hens, h => h.does == HenDoes.Held);
        if (carried >= 0)
        {
            float off = kind == EveningKind.Clumsy && Spilt == 0 ? 1.2f : 4f;
            if ((p.at - other.at).magnitude > off) Goes(p, other.at, Walks);
            else Stands(p);
            return;
        }
        int k = Aims(p);
        if (k < 0) { Searches(p); return; }
        var at = rule.said.hens[k].At(world);
        float stops = p.frights >= learnsAfter ? 4.8f : 1.6f;
        if ((at - p.at).magnitude > stops) Goes(p, at, Walks);
        else Stands(p);
    }

    int Aims(One p)
    {
        if (p.hen >= 0 && rule.said.hens[p.hen].does is HenDoes.Sits or HenDoes.Stares) return p.hen;
        int k = Nearest(p, SeesTo);
        if (k < 0) return -1;
        foreach (var o in all) o.hen = k;
        return k;
    }

    void Searches(One p)
    {
        int k = Nearest(p, HearsTo);
        if (k < 0) k = Nearest(p, 99f);
        if (k < 0) { Goes(p, rule.foot, Walks); return; }
        var at = rule.said.hens[k].At(world);
        float wrong = Seeded.Unit(k, (int)((world - Began) / 12.0), p.who, 568) * Mathf.PI * 2f, off = Mathf.Max(0f, (at - p.at).magnitude - 5f) * 0.6f;
        Goes(p, at + HensOut.Toward(wrong) * off, Walks);
    }

    void Catches(One p, One other)
    {
        int k = other.hen >= 0 && rule.said.hens[other.hen].does is HenDoes.Sits or HenDoes.Stares ? other.hen : -1;
        if (k < 0)
        {
            if ((other.at - p.at).magnitude > 3f) Goes(p, other.at, Walks);
            else Stands(p);
            return;
        }
        if (!StillIn(k)) { if ((other.at - p.at).magnitude > 4f) Goes(p, other.at, Walks); else Stands(p); return; }
        if (other.pace > 0.5f && p.frights >= learnsAfter) { Stands(p); return; }
        Comes(p, k);
    }

    bool StillIn(int k) => rule.said.hens[k].does == HenDoes.Stares;

    void Comes(One p, int k)
    {
        ref var h = ref rule.said.hens[k];
        var at = h.At(world);
        var behind = at - HensOut.Toward(h.faces) * 1.4f;
        bool Room(Vector2 q) => (beasts.big.Nearest(q) - q).magnitude < 0.8f && beasts.big.Clear(at, beasts.big.Nearest(q));
        if (!Room(behind)) behind = at;
        bool knows = p.frights >= learnsAfter, isBehind = Vector2.Angle(HensOut.Toward(h.faces), p.at - at) > 78f;
        if ((p.at - at).magnitude < (isBehind ? 2.1f : 1.7f))
        {
            if (rule.Takes(k, p.who, p.at, world)) p.waits = Bends * slow;
            return;
        }
        if (!knows || isBehind) { Goes(p, knows ? behind : at, knows || kind != EveningKind.Clumsy ? Walks : Runs); return; }
        var side = new Vector2(Mathf.Cos(h.faces), -Mathf.Sin(h.faces));
        float left = Vector2.Dot(p.at - at, side) < 0f ? -1f : 1f;
        float turned = h.faces;
        Vector2 Beside(float way) => at + side * (way * 3f) - HensOut.Toward(turned) * 1.2f;
        var to = Room(Beside(left)) ? Beside(left) : Room(Beside(-left)) ? Beside(-left) : behind;
        Goes(p, (p.at - to).magnitude < 0.9f ? behind : to, Walks);
    }

    bool ByTheFire(int k) => (rule.said.hens[k].At(world) - fire).magnitude < VillageBeasts.FireLight;

    void ByHimself(One p)
    {
        if (!p.lamp) { if (Nearest(p, 99f) is >= 0 and var any && StillIn(any)) Comes(p, any); else Searches(p); return; }
        int k = Aims(p);
        if (p.stood is { } lamp)
        {
            if (k >= 0 && StillIn(k) && ((rule.said.hens[k].At(world) - lamp).magnitude < HensOut.ShineReach || ByTheFire(k))) Comes(p, k);
            else Fetches(p);
            return;
        }
        if (k < 0) { Searches(p); return; }
        if (StillIn(k) && ByTheFire(k)) { p.stood = p.at; return; }
        if ((rule.said.hens[k].At(world) - p.at).magnitude > 4.8f) { Goes(p, rule.said.hens[k].At(world), Walks); return; }
        p.stood = p.at;
        p.waits = 1.5f;
    }

    void Arrives(double into)
    {
        if (kind == EveningKind.Late && !all[1].here && !double.IsNaN(Began) && world - Began > into) { all[1].here = true; all[1].at = all[1].goal; Notes("a second one comes"); }
    }
}
