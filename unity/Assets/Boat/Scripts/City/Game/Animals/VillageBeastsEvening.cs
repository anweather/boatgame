using System.Collections.Generic;
using UnityEngine;

// The boatwrights' hens out in the dark among the village's other animals (-first-evening; the rule is HensOut): where their pole and their places are, the ground they run on, how each looks while she is out, the pole that has slipped at one end, and what is heard of it. The one of the two boatwrights whose evening has room walks over from wherever they are, ties the pole up again and stands by it, looking out into the dark, until the hens are in. On the machine that keeps the world EveningSteps decides; on every other it only shows what was told (EveningTold). Another day's animals take it over where it is.
public sealed partial class VillageBeasts
{
    public const float FireLight = 7f, OpenBy = 1.2f, RoomRound = 1.8f, SlipsBy = 0.27f, TiedAfter = 6f, OwnerLeaves = 1.5f, OwnerPace = 1.45f, ClucksEvery = 3.2f;
    public const string Ties = "tying up the hens' pole", Waits = "looking out for the hens";

    readonly List<(Yard yard, int from, int many)> henYards = new();
    Beast[] outHens = System.Array.Empty<Beast>();
    Vector3[] outPole;
    Vector2 poleFaces;
    HensOut evening;
    double eveningAt, eveningLast = double.NegativeInfinity;
    double ownerFor = double.NaN;

    public HensOut HensOut => evening;
    public IReadOnlyList<Beast> OutHens => outHens;
    public int Owner { get; private set; } = -1;
    public System.Func<int, float, double, bool> mayOpen;
    public float TiedUp { get; private set; } = float.PositiveInfinity;

    void Evening()
    {
        for (int y = henYards.Count - 1; y >= 0 && evening == null; y--)
        {
            var (yard, from, many) = henYards[y];
            if (yard.pole == null || many < HensOutSaid.Hens || hens.Count < from + many) continue;
            var foot = small.Nearest(Flat(yard.pole[1]) + yard.off);
            bool Open(Vector2 p) => big.Free(p) && !plan.huts.Exists(h => h.Outside(p) < OpenBy);
            bool Roomy(Vector2 p)
            {
                for (int k = 0; k < 8; k++)
                    if (!big.Free(p + HensOut.Toward(k * Mathf.PI * 0.25f) * RoomRound)) return false;
                return Open(p);
            }
            var hides = HensOut.Hides(small, foot, middle, Roomy);
            if (hides == null) continue;
            outHens = hens.GetRange(from, HensOutSaid.Hens).ToArray();
            outPole = yard.pole;
            poleFaces = yard.off.normalized;
            var perches = new Vector2[HensOutSaid.Hens];
            for (int k = 0; k < perches.Length; k++) perches[k] = Flat(yard.pole[k]);
            evening = new HensOut(small, foot, perches, new HenLight { at = middle, reach = FireLight }, hides, Open);
        }
    }

    int OutInTheDark(Beast b) => evening != null && evening.said.Shown ? System.Array.IndexOf(outHens, b) : -1;

    bool InSomebodysArms(Beast b) => OutInTheDark(b) is >= 0 and var k && evening.said.hens[k].does is HenDoes.Held or HenDoes.Roosts or HenDoes.Flies;

    public int HenOf(int which) => which >= 0 && which < all.Count ? OutInTheDark(all[which]) : -1;

    readonly List<HenCrew> outCrew = new();

    IReadOnlyList<HenCrew> OutCrew(IReadOnlyList<BeastCrew> with)
    {
        outCrew.Clear();
        foreach (var c in with) outCrew.Add(new HenCrew { who = c.who, at = Flat(c.feet), pace = c.pace, able = true });
        return outCrew;
    }

    public bool EveningSteps(double world, float t, IReadOnlyList<BeastCrew> with, IReadOnlyList<HenLight> lights, bool keeps)
    {
        if (evening == null) return false;
        eveningAt = world;
        bool told = false;
        long tick = (long)System.Math.Floor(world / HensOut.Tick), was = double.IsNegativeInfinity(eveningLast) ? tick - 1 : (long)System.Math.Floor(eveningLast / HensOut.Tick);
        if (tick == was) return false;
        eveningLast = world;
        if (evening.said.Shown) grips.RemoveAll(g => OutInTheDark(g.beast) >= 0);
        else if (System.Array.Exists(outHens, Held)) return false;
        if (keeps)
        {
            var people = OutCrew(with);
            float sky = alive.HourAt(t);
            double dawn = world + (24f * hour - t) + Clock(HensOut.Daybreak);
            bool opens = !Wet(sky) && (evening.Going || mayOpen == null || mayOpen(alive.day, sky, world));
            for (long k = System.Math.Max(was + 1, tick - 7); k <= tick; k++)
                told |= evening.Step(k == tick ? world : k * (double)HensOut.Tick, alive.day, sky, opens, dawn, people, lights);
        }
        Mends(world, t);
        return told;
    }

    public void EveningTold(HensOutSaid said)
    {
        if (evening != null && said != null) evening.said = said;
    }

    public void EveningOpens(HensOutSaid said, double clock)
    {
        grips.Clear();
        AtTheirStakes();
        evening?.Opens(said ?? new HensOutSaid(), clock);
    }

    public void EveningWaits(double seconds)
    {
        if (evening != null && evening.Going) evening.said.until += seconds;
    }

    public Vector3 PoleAt => outPole[outPole.Length - 1];

    public Vector2? FeetOf(int who)
    {
        foreach (var c in crew)
            if (c.who == who) return Flat(c.feet);
        return null;
    }

    float SlippedFor => (float)(eveningAt - evening.said.since);

    float Slipped(Vector3[] pole)
    {
        if (evening == null || pole != outPole || !evening.said.Shown) return 0f;
        float gone = BeastMoves.S(0.4f, HensOut.CreaksFor, SlippedFor), tied = BeastMoves.S(0f, 1.5f, (float)(eveningAt - evening.said.since) - Mathf.Min(TiedUp, 60f));
        return SlipsBy * gone * gone * (1f - tied);
    }

    void Mends(double world, float t)
    {
        if (evening.said.evening is not (HensEvening.Creaks or HensEvening.Out) || ownerFor == evening.said.since) return;
        ownerFor = evening.said.since;
        float began = t - (float)(world - evening.said.since);
        if (began < 0f) return;
        foreach (int who in new[] { HomeCast.Loth, HomeCast.Sukir })
            if (TiesItUp(Who(who), began + OwnerLeaves)) return;
    }

    bool TiesItUp(LivePerson one, float leaves)
    {
        var stay = one.stays.Find(s => s.from <= leaves && s.to > leaves);
        if (stay == null) return false;
        var from = HomeVillageAlive.PlaceAt(stay, leaves);
        var end = Flat(outPole[outPole.Length - 1]);
        var beside = big.Nearest(end + poleFaces * 0.75f, 2f);
        var way = big.Way(big.Nearest(from), beside);
        if (way == null) return false;
        way.Insert(0, from);
        var goes = OnFoot(way, leaves, OwnerPace, "walking");
        LivePost Stands(Vector2 to, string place, params string[] acts) => new() { at = Ground(beside), heading = (to - beside).normalized, posture = Posture.Stand, place = place, acts = acts, steady = 1f };
        var ties = new LiveStay { from = goes.to, to = goes.to + TiedAfter, post = Stands(end, Ties, "twisting cord") };
        float till = Mathf.Min(Clock(23.5f), 24f * hour - 20f);
        if (ties.to > till - 20f) return false;
        var waits = new LiveStay { from = ties.to, to = till, post = Stands(beside + poleFaces, Waits, "shading the eyes", "hands on the hips", "a hand to the ear") };
        var days = one.stays.FindAll(s => s.to <= leaves);
        if (stay.from < leaves) days.Add(HomeVillageAlive.CutAt(plan, stay, leaves));
        days.AddRange(new[] { goes, ties, waits });
        var bed = one.stays.FindLast(s => !s.Walks);
        var home = bed == null ? null : big.Way(beside, big.Nearest(HomeVillageAlive.Foot(bed.post)));
        if (home == null) return false;
        home.Add(HomeVillageAlive.Foot(bed.post));
        var back = OnFoot(home, till, 1.2f, "walking");
        days.Add(back);
        if (back.to < 24f * hour) days.Add(new LiveStay { from = back.to, to = 24f * hour, post = bed.post });
        alive.life.Instead(one, days);
        Owner = one.index;
        TiedUp = ties.to - (leaves - OwnerLeaves);
        return true;
    }

    AshorePose OutPose(int k, Beast b, float t)
    {
        var h = evening.said.hens[k];
        float into = (float)(eveningAt - h.since);
        var at = h.At(eveningAt);
        var p = new AshorePose { kind = b.kind, size = b.size, tint = b.tint, up = Vector3.up, facing = h.Facing(eveningAt) };
        p.at = small.On(at);
        p.stride = h.Went(eveningAt) / AshoreShapes.StrideOf(b.kind, false);
        p.beat = t * 34f % 6283.18f;
        switch (h.does)
        {
            case HenDoes.Held when Hand(h.who) is { } hand:
                InTheArms(ref p, h.who, hand, Mathf.Max(Mathf.Clamp01(h.minds / HensOut.OutOfHand * 1.6f), 1f - BeastMoves.S(0.5f, 1.8f, into)), t);
                break;
            case HenDoes.Roosts:
                float up = BeastMoves.S(0f, 1f, (h.to - h.from).magnitude < 0.05f ? 1f : (at - h.from).magnitude / (h.to - h.from).magnitude);
                p.at.y = Mathf.Lerp(small.height(at), outPole[k].y - Slipped(outPole) * k / (outPole.Length - 1f), up) + 0.25f * Mathf.Sin(Mathf.PI * up);
                p.wings = up is > 0.02f and < 0.98f ? 1f : evening.said.evening == HensEvening.Creaks ? 0.5f * BeastMoves.S(1f, 3f, SlippedFor) : 0f;
                p.rest = up > 0.98f ? 1f - p.wings : 0f;
                if (up > 0.98f) p.facing = Mathf.Atan2(poleFaces.x, poleFaces.y);
                break;
            case HenDoes.Flies when !h.Arrived(eveningAt):
                p.wings = 0.9f;
                p.go = 1f;
                p.own = 1f;
                p.at.y += 0.16f * Mathf.Abs(Mathf.Sin(t * 5f));
                break;
            case HenDoes.Comes when !h.Arrived(eveningAt):
                p.go = 1f;
                break;
            case HenDoes.Stares:
                p.bow = -0.7f;
                break;
            default:
                p.rest = BeastMoves.S(0.8f, 2f, into);
                p.look = 0.5f * Mathf.Sin(t * 0.8f + k * 2f);
                break;
        }
        return p;
    }

    double heardTo = double.NaN;

    public void EveningHeard(System.Action<string, Vector3, float> heard)
    {
        if (evening == null) return;
        double was = heardTo;
        heardTo = eveningAt;
        if (double.IsNaN(was) || eveningAt <= was || eveningAt - was > 5.0 || !evening.said.Shown) return;
        bool In(double at) => at > was && at <= eveningAt;
        for (int k = 0; k < outHens.Length; k++)
        {
            var h = evening.said.hens[k];
            var at = small.On(h.At(eveningAt));
            if (h.does is HenDoes.Flies && In(h.since) || h.does == HenDoes.Held && (In(h.since) || h.minds > 0.8f && Every(was, 0.9, k))) heard(BeastSounds.Squawk, at, 1f);
            else if ((h.AtRest || evening.said.evening == HensEvening.Creaks) && Every(was, ClucksEvery, k * 1.1)) heard(BeastSounds.HenTalk, at, 0.9f);
        }
    }

    bool Every(double was, double every, double off) => System.Math.Floor((was + off) / every) != System.Math.Floor((eveningAt + off) / every);
}
