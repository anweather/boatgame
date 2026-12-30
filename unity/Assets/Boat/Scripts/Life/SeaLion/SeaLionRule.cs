using System.Collections.Generic;
using UnityEngine;

// The sea lion that lies on a crew's oars (#1782, -sea-lion), stepped ten times a second of the world's clock by the machine that keeps the world: it minds noise and nearness, wakes with a warning, comes for whoever is loudest, is quick for ten metres and then has to sit and blow, shoves whoever it reaches and thinks no more of them, and lies down again on what is left. A thing that lands near it is looked at, once; a fish is eaten and is all it wanted; and it goes back to the sea by itself when it has had enough, so one alone, a crew that gives up and a crew that is clumsy all get their oars. What it does is told in SeaLionSaid.
public struct SeaLionHears
{
    public int who;
    public Vector2 at;
    public float loud;
    public bool able, high;
}

public struct SeaLionThing
{
    public int id;
    public Vector2 at;
    public bool fish;
}

public sealed class SeaLionRule
{
    public const float Tick = 0.1f, HearsTo = 13f, Close = 2.3f, Most = 3f, WakesAt = 0.9f, Fades = 0.6f, Above = 0.5f;
    public const float Rises = 1.3f, Quick = 4.6f, Breath = 10f, Leash = 11f, BlowsFor = 4.5f, HomePace = 1.1f, SniffPace = 2.2f, SeaPace = 1.7f, ComesPace = 1.3f;
    public const float ShovesAt = 1.4f, ShoveTakes = 0.9f, SniffsFor = 3.2f, EatsFor = 5f, NoticesTo = 9f, Under = 2.2f, Stays = 240f, RousedCosts = 35f, LastRest = 20f;
    public const float KeepsBelow = 2.4f;
    public const int Enough = 6, MostCrew = 8;
    public const float LeftAlone = 30f, ShyOf = 15f, AloneFor = 20f;

    public SeaLionSaid said;
    public readonly float[] minds = new float[MostCrew];
    public float breath = Breath;
    public int shoved = -1, ate = -1;
    public bool laid;

    public System.Func<Vector2, float> height;

    readonly List<int> known = new();
    double stepped = double.NaN, waryAt;
    float leashed, alone;

    public static float Loud(float pace, bool inAir, bool waves, bool carries, float voice = 0f)
    {
        float feet = pace < 3.2f ? Mathf.Lerp(0.12f, 1f, Mathf.Clamp01((pace - 1f) / 2.2f)) : Mathf.Lerp(1f, 1.8f, Mathf.Clamp01((pace - 3.2f) / 2.4f));
        return feet + (inAir ? 1f : 0f) + (waves ? 2.2f : 0f) + (carries ? 0.5f : 0f) + 2.4f * Mathf.Clamp01(voice);
    }

    public void Says(SeaLionDoes does, double clock, Vector2 to, float pace, int who = -1)
    {
        var at = said.At(clock);
        said.facing = said.Facing(clock);
        said.rear = said.Reared(clock);
        said.went = said.Went(clock) % 1000f;
        said.from = at;
        said.to = to;
        said.pace = pace;
        said.since = clock;
        said.does = does;
        said.who = who;
    }

    void Stands(SeaLionDoes does, double clock, int who = -1) => Says(does, clock, said.At(clock), 0f, who);

    public void Watches(long island, long day, SeaLionBed.Laid laid, double clock)
    {
        said = new SeaLionSaid { does = SeaLionDoes.Watches, island = island, day = day, since = clock, from = laid.watch, to = laid.watch, bed = laid.bed, sea = laid.sea, raft = laid.raft, facing = Mathf.Atan2(laid.raft.x - laid.watch.x, laid.raft.y - laid.watch.y), rear = 1f, who = -1, thing = -1 };
        alone = 0f;
    }

    public void Gone(double clock)
    {
        Stands(SeaLionDoes.Away, clock);
        stepped = double.NaN;
        System.Array.Clear(minds, 0, MostCrew);
        known.Clear();
        breath = Breath;
        leashed = alone = 0f;
    }

    public void Opens(string text, double clock)
    {
        Gone(clock);
        said = SeaLionSaid.Read(text, out var kept) ? kept : default;
        said.thing = -1;
    }

    public bool Clear(Vector2 oar, double clock) => !said.Ashore || (said.At(clock) - oar).magnitude > Under;

    public void Lifted(int who, bool last)
    {
        if (who >= 0 && who < MostCrew) minds[who] = Mathf.Min(Most, minds[who] + 1.3f);
        said.took++;
        if (last) said.until = System.Math.Min(said.until, said.since + LastRest);
    }

    public bool Step(double clock, IReadOnlyList<SeaLionHears> crew, IReadOnlyList<SeaLionThing> landed, bool raftLies = true)
    {
        shoved = ate = -1;
        laid = false;
        if (double.IsNaN(stepped) || clock - stepped > 2.0 || clock < stepped)
        {
            stepped = clock - Tick;
            waryAt = 0.0;
        }
        bool stepping = false;
        while (clock - stepped >= Tick - 1e-4)
        {
            stepping = true;
            stepped += Tick;
            Once(stepped, crew, landed, raftLies);
            landed = null;
            if (!said.Here) break;
        }
        return stepping;
    }

    int Loudest()
    {
        int most = 0;
        for (int who = 1; who < MostCrew; who++)
            if (minds[who] > minds[most]) most = who;
        return most;
    }

    void Hears(double clock, IReadOnlyList<SeaLionHears> crew)
    {
        var at = said.At(clock);
        for (int who = 0; who < MostCrew; who++) minds[who] = Mathf.Max(0f, minds[who] - Fades * Tick);
        foreach (var c in crew)
        {
            if (c.who < 0 || c.who >= MostCrew || !c.able) continue;
            float far = (c.at - at).magnitude, hear = far < HearsTo ? c.loud * (1.25f - far / HearsTo) + (far < Close ? 1.2f : 0f) : 0f;
            minds[c.who] = Mathf.Min(Most, minds[c.who] + 1.1f * hear * Tick);
        }
    }

    static bool Where(IReadOnlyList<SeaLionHears> crew, int who, out SeaLionHears found)
    {
        foreach (var c in crew)
            if (c.who == who)
            {
                found = c;
                return true;
            }
        found = default;
        return false;
    }

    static float Nearest(IReadOnlyList<SeaLionHears> crew, Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var c in crew) best = Mathf.Min(best, (c.at - p).magnitude);
        return best;
    }

    bool Notices(double clock, IReadOnlyList<SeaLionThing> landed)
    {
        if (landed == null) return false;
        var at = said.At(clock);
        bool any = false;
        var best = default(SeaLionThing);
        foreach (var t in landed)
        {
            if ((t.at - at).magnitude > NoticesTo || (t.at - said.bed).magnitude > Leash + 2f || known.Contains(t.id) || any && (best.fish || !t.fish)) continue;
            any = true;
            best = t;
        }
        if (!any) return false;
        known.Add(best.id);
        said.thing = best.id;
        fishy = best.fish;
        Says(SeaLionDoes.Sniffs, clock, best.at, SniffPace);
        return true;
    }

    bool fishy;

    void Once(double clock, IReadOnlyList<SeaLionHears> crew, IReadOnlyList<SeaLionThing> landed, bool raftLies)
    {
        Hears(clock, crew);
        float into = (float)(clock - said.since);
        int most = Loudest();
        switch (said.does)
        {
            case SeaLionDoes.Watches:
            case SeaLionDoes.Comes:
                Coming(clock, crew, raftLies);
                return;
            case SeaLionDoes.Sleeps:
                Asleep(clock, landed, most);
                return;
            case SeaLionDoes.Wakes:
                said.wary = 1f;
                if (Notices(clock, landed) || into < Rises) return;
                if (minds[most] > 0.5f)
                {
                    said.roused++;
                    said.until -= RousedCosts;
                    leashed = 0f;
                    Chases(clock, crew, most);
                }
                else LiesDown(clock);
                return;
            case SeaLionDoes.Chases:
                if (Notices(clock, landed)) return;
                breath -= said.Moves(clock) ? said.pace * Tick : 0f;
                Chases(clock, crew, said.who >= 0 && minds[most] > minds[said.who] + Above ? most : said.who);
                return;
            case SeaLionDoes.Shoves:
                if (into < ShoveTakes) return;
                Homeward(clock);
                return;
            case SeaLionDoes.Blows:
                breath = Mathf.Min(Breath, breath + 0.6f * Tick);
                if (into >= BlowsFor) Homeward(clock);
                return;
            case SeaLionDoes.Returns:
                breath = Mathf.Min(Breath, breath + 0.6f * Tick);
                if (Notices(clock, landed)) return;
                if (said.Arrived(clock)) LiesDown(clock);
                else if (breath > Breath * 0.55f && minds[most] > 1.5f) Stands(SeaLionDoes.Wakes, clock, most);
                return;
            case SeaLionDoes.Sniffs:
            case SeaLionDoes.Eats:
                Looks(clock, into);
                return;
            case SeaLionDoes.Leaves:
                if (said.Arrived(clock)) Gone(clock);
                return;
        }
    }

    void Coming(double clock, IReadOnlyList<SeaLionHears> crew, bool raftLies)
    {
        if (said.does == SeaLionDoes.Watches)
        {
            alone = raftLies && Nearest(crew, said.raft) > LeftAlone ? alone + Tick : 0f;
            if (alone >= AloneFor) Says(SeaLionDoes.Comes, clock, said.bed, ComesPace);
        }
        else if (Nearest(crew, said.At(clock)) < ShyOf || !raftLies) Leaves(clock);
        else if (said.Arrived(clock))
        {
            laid = true;
            said.until = clock + Stays;
            LiesDown(clock);
        }
    }

    void Asleep(double clock, IReadOnlyList<SeaLionThing> landed, int most)
    {
        breath = Mathf.Min(Breath, breath + 1.2f * Tick);
        if (Notices(clock, landed)) return;
        float wary = Mathf.Round(Mathf.Clamp01(minds[most] / WakesAt) * 4f) * 0.25f;
        if (minds[most] > WakesAt) Stands(SeaLionDoes.Wakes, clock, most);
        else if (clock >= said.until) Leaves(clock);
        else if (wary != said.wary && clock - waryAt > 0.4)
        {
            waryAt = clock;
            said.wary = wary;
        }
    }

    void Looks(double clock, float into)
    {
        if (said.does == SeaLionDoes.Eats)
        {
            if (into < EatsFor) return;
            ate = said.thing;
            Leaves(clock);
        }
        else if (said.pace > 0f)
        {
            if (said.Arrived(clock)) Stands(fishy ? SeaLionDoes.Eats : SeaLionDoes.Sniffs, clock);
        }
        else if (into >= SniffsFor) Homeward(clock);
    }

    void LiesDown(double clock)
    {
        Stands(SeaLionDoes.Sleeps, clock);
        said.wary = 0f;
        for (int who = 0; who < MostCrew; who++) minds[who] = Mathf.Min(minds[who], 0.3f);
    }

    void Homeward(double clock)
    {
        said.wary = 0.5f;
        if (said.roused >= Enough || clock >= said.until) Leaves(clock);
        else Says(SeaLionDoes.Returns, clock, said.bed, HomePace);
    }

    void Leaves(double clock) => Says(SeaLionDoes.Leaves, clock, said.sea, SeaPace);

    Vector2 OnTheBeach(Vector2 at, Vector2 to)
    {
        if (height == null) return to;
        float far = (to - at).magnitude, from = height(at);
        for (float d = 0.5f; d < far; d += 0.5f)
        {
            float h = height(at + (to - at) * (d / far));
            if (h > KeepsBelow && h > from) return at + (to - at) * ((d - 0.5f) / far);
        }
        return to;
    }

    void Chases(double clock, IReadOnlyList<SeaLionHears> crew, int who)
    {
        if (who < 0 || !Where(crew, who, out var c) || !c.able || minds[who] < 0.2f)
        {
            Homeward(clock);
            return;
        }
        var at = said.At(clock);
        var to = c.at;
        float far = (to - at).magnitude;
        foreach (var other in crew)
            if (other.able && !other.high && other.who >= 0 && other.who < MostCrew && (other.at - at).magnitude < ShovesAt)
            {
                shoved = other.who;
                for (int k = 0; k < MostCrew; k++) minds[k] = 0f;
                Says(SeaLionDoes.Shoves, clock, at + (other.at - at) * 0.3f, 1.2f, other.who);
                return;
            }
        var off = to - said.bed;
        if (off.magnitude > Leash) to = said.bed + off.normalized * Leash;
        to = OnTheBeach(at, to);
        if ((to - c.at).magnitude > 0.1f && (to - at).magnitude < 0.6f) leashed += Tick;
        if (breath <= 0f || leashed > 0.8f || c.high && far < ShovesAt + 0.4f)
        {
            Stands(SeaLionDoes.Blows, clock, who);
            return;
        }
        float turned = Mathf.Abs(Mathf.DeltaAngle(said.Facing(clock) * Mathf.Rad2Deg, Mathf.Atan2(c.at.x - at.x, c.at.y - at.y) * Mathf.Rad2Deg)), pace = Quick * Mathf.Lerp(1f, 0.15f, Mathf.Clamp01((turned - 15f) / 75f));
        bool same = said.does == SeaLionDoes.Chases && said.who == who && (to - said.to).magnitude < 0.25f + 0.08f * far && Mathf.Abs(pace - said.pace) < 0.5f && clock - said.since < 0.5;
        if (!same) Says(SeaLionDoes.Chases, clock, to, pace, who);
    }
}
