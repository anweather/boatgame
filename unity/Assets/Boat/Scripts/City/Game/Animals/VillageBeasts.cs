using System.Collections.Generic;
using UnityEngine;

// The home village's animals (#99): the old yellow dog of the two young fishers, who goes down to the dock with them at dawn and lies on it all day where everybody must step over him; the fishers' four hens and their cock, and the boatwrights' three; the old couple's two goats on long ropes, one always at the end of hers in the weaver's flowers; the growers' pig; and a cat nobody owns. Laid for one day from the people's own (HomeVillageAlive) and the day's sky: hens go under a house before rain, goats lie down before wind, and the dog is at the dock's end while a sail comes that nobody can see yet. Three children's days are changed by the hens they chase.
public sealed partial class VillageBeasts : Beasts
{
    public const float DogPace = 1.15f, SitsIn = 1.2f, KnowsWithin = 4.6f, RopeOf = 5.2f, Gives = 1.4f;
    public const int Salt = 9900;

    public readonly HomeVillageAlive alive;
    public readonly MadeApart apart = new();
    public Beast dog, cat, pig, cock;
    public readonly List<Beast> hens = new(), goats = new();
    public readonly Vector2 flowers, taro;
    public Vector3 dogLies, dogEnd;
    public readonly List<(float from, float to, int who)> begs = new();
    public readonly List<float> crows = new(), bowls = new();
    public readonly List<(float from, float to, int child, Beast hen)> chases = new();
    public float headGiven = float.NaN;

    readonly HomeVillagePlan plan;
    readonly float hour;
    readonly float outMost;
    readonly BeastStay dogsWay;

    float U(int k, int salt) => Seeded.Unit(plan.site.seed, alive.day, k, Salt + salt);

    float Kept(int k, int salt) => Seeded.Unit(plan.site.seed, k, Salt + salt);

    Vector2 At(float u, float v) => plan.site.At(u, v);

    Beast Add(AshoreKind kind, string name, string whose, YardGround ground, Vector3 night, float faces)
    {
        int k = all.Count;
        var b = new Beast { kind = kind, name = name, whose = whose, salt = Kept(k, 1), tint = Kept(k, 2), day = new BeastDay(ground, night, faces), low = ground == small };
        all.Add(b);
        return b;
    }

    public VillageBeasts(HomeVillageAlive alive, bool? firstEvening = null)
    {
        this.alive = alive;
        plan = alive.plan;
        hour = alive.secondsAnHour;
        middle = plan.site.middle;
        Grounds();
        flowers = Flowers(out var stake);
        taro = big.Nearest(At(6.9f, -21.2f));

        Alone("the old dog", () => dog = Dog());
        if (dog == null)
        {
            docks.Clear();
            begs.Clear();
            headGiven = float.NaN;
        }
        else dogsWay = Way(dogLies, dogEnd);
        outMost = BeastMoves.Rises(AshoreKind.Dog) + (dogsWay == null ? 0f : dogsWay.to - dogsWay.from + SitsIn);
        Flock();
        Alone("the pig", () => pig = Pig());
        Alone("the cat", () => cat = Cat());
        Alone("the goats", () => Goats(stake));
        foreach (var b in all) b.day.Until(24f * hour, BeastDoes.Sleep);
        if (firstEvening ?? FirstEvening.On) Alone("the hens out in the dark", Evening);
    }

    void Alone(string what, System.Action makes)
    {
        int had = all.Count;
        if (apart.Try(what, makes)) return;
        for (int k = all.Count - 1; k >= had; k--)
        {
            var half = all[k];
            hens.Remove(half);
            goats.Remove(half);
            chases.RemoveAll(c => c.hen == half);
            all.RemoveAt(k);
        }
    }

    BeastStay Way(Vector3 from, Vector3 to)
    {
        var d = new BeastDay(big, from, 0f);
        return d.Go(new Vector2(to.x, to.z), DogPace) && d.stays.Count > 0 ? d.stays[d.stays.Count - 1] : null;
    }

    public bool DogGoesOut => dogsWay != null;

    public bool SomebodyWithin(IReadOnlyList<BeastCrew> about, float reach)
    {
        foreach (var c in about)
            if ((Flat(c.feet) - middle).magnitude < reach) return true;
        return false;
    }

    float Clock(float skyHour) => WalkedTime.Clock(skyHour) * hour;

    public bool RainSoon(float t)
    {
        float now = alive.HourAt(t);
        return Wet(now) || Wet(now + 1f);
    }

    bool Wet(float h) => h < 24f && alive.WetAt(h);

    public bool WindSoon(float t)
    {
        float now = alive.HourAt(t);
        return alive.SignAt(now) == TalkSign.WindRising || now < 23f && alive.SignAt(now + 1f) is TalkSign.WindRising or TalkSign.Storm;
    }

    LivePerson Who(int who) => alive.life.people[who];

    float dogOut, dogWas, dogWay = 1f, dogWayWas = 1f, gladness, gladWas;
    int glad = -1;
    public bool sail;

    public float DogOut => dogOut;

    public bool DogLiesThere(float t) => dog != null && LeavesDock(t) > t && !dog.Away(t);

    float LeavesDock(float t)
    {
        foreach (var (from, to) in docks)
            if (t >= from && t < to) return to;
        return float.MinValue;
    }

    public bool DogAtTheEnd => DogGoesOut && dogOut >= outMost - 0.3f;

    protected override void Once(float t, IReadOnlyList<Vector3> others, bool first)
    {
        Trace();
        LetGoOfTheGone(t);
        base.Once(t, others, first);
        if (dog == null) return;
        dogWas = dogOut;
        dogWayWas = dogWay;
        gladWas = gladness;
        float want = 0f, rises = BeastMoves.Rises(AshoreKind.Dog);
        float leaves = LeavesDock(t);
        bool there = DogLiesThere(t), greets = false;
        if (there && sail && DogGoesOut && t < leaves - outMost - 6f) want = outMost;
        else if (there)
        {
            float least = KnowsWithin;
            foreach (var c in crew)
            {
                float d = (new Vector2(c.feet.x, c.feet.z) - new Vector2(dogLies.x, dogLies.z)).magnitude;
                if (!c.known || d > least) continue;
                least = d;
                glad = c.who;
                greets = true;
            }
            if (greets && t < leaves - rises * 2f - 1f) want = rises;
        }
        Landed(t);
        Hears(t, others);
        Under(t, first);
        if (dog.Away(t)) return;
        if (there && fond > 0f && dogOut <= rises + 0.2f) want = 0f;
        else if (there && lands > 0f && DogGoesOut && dogOut > rises) want = outMost - SitsIn;
        if (!there)
        {
            dogOut = dogWas = 0f;
            return;
        }
        float step = 1f / PerSecond;
        dogOut = first ? want : want > dogOut ? Mathf.Min(want, dogOut + step) : Mathf.Max(want, dogOut - step);
        if (first) dogWas = dogOut;
        float way = want >= dogOut ? 1f : -1f;
        dogWay = Mathf.MoveTowards(dogWay, way, 1.6f * step);
        bool pleased = greets && dogOut >= rises - 0.1f && dogOut <= rises + 0.1f;
        gladness = Mathf.MoveTowards(gladness, pleased ? 1f : 0f, 1.5f * step);
    }

    public const float Greets = 14f;
    float lands, near = 99f, heard, heardWas, liftedAt = float.NegativeInfinity;
    bool cameNear;

    public bool landed;

    void Landed(float t)
    {
        if (landed) lands = Greets;
        landed = false;
        lands = Mathf.Max(0f, lands - 1f / PerSecond);
    }

    void Hears(float t, IReadOnlyList<Vector3> others)
    {
        var at = dog.day.At(t).at;
        float least = 99f;
        foreach (var c in crew) least = Mathf.Min(least, (c.feet - at).magnitude);
        if (others != null)
            for (int k = 0; k < others.Count; k++) least = Mathf.Min(least, (others[k] - at).magnitude);
        heardWas = heard;
        heard = Mathf.MoveTowards(heard, least < 5f && Mathf.Abs(least - near) > 0.07f ? 1f : 0f, 2.4f / PerSecond);
        bool now = least < 2.6f;
        if (now && !cameNear) liftedAt = t;
        cameNear = now || cameNear && least < 4f;
        near = least;
    }

    void Hearing(ref AshorePose p, float t)
    {
        if (p.fore < 0.9f || p.hind < 0.9f) return;
        float into = t - liftedAt;
        p.heard = Mathf.Max(p.heard, Mathf.Lerp(heardWas, heard, Part));
        if (into is >= 0f and < 1.6f) p.own = Mathf.Max(p.own, 0.8f * BeastMoves.S(0f, 0.35f, into) * (1f - BeastMoves.S(0.9f, 1.6f, into)));
    }

    AshorePose OnTheDock(AshorePose p, float t)
    {
        float out_ = Mathf.Lerp(dogWas, dogOut, Part), rises = BeastMoves.Rises(AshoreKind.Dog), walks = DogGoesOut ? dogsWay.to - dogsWay.from : 0f, way = Mathf.Lerp(dogWayWas, dogWay, Part);
        if (out_ <= 0.001f)
        {
            Hearing(ref p, t);
            Pleased(ref p, t);
            return p;
        }
        float lies = p.facing;
        p.at = dogLies;
        p.fore = p.hind = p.roll = p.go = p.paw = p.heard = 0f;
        if (out_ < rises)
        {
            BeastMoves.Rising(ref p, out_, true);
            p.facing = lies;
        }
        if (out_ >= rises && DogGoesOut)
        {
            float walked = Mathf.Clamp(out_ - rises, 0f, walks);
            var on = Walk(dogsWay, walked, out var going, out float gone, out float speed);
            p.at = on;
            float ahead = Mathf.Atan2(going.x, going.z);
            p.go = Mathf.Clamp01(speed / 0.5f);
            p.stride = gone / AshoreShapes.StrideOf(AshoreKind.Dog, false);
            float turned = Mathf.Clamp01((1f - way) * 0.5f);
            p.facing = BeastDay.Turned(lies, ahead + Mathf.PI * turned, Mathf.Clamp01(walked / 0.9f));
            p.bow = -0.35f;
            float sits = BeastMoves.S(rises + walks, outMost, out_);
            p.hind = sits;
            p.bow -= 0.35f * sits;
            if (lands > 0f) p.own = Mathf.Max(p.own, 1f - sits);
            p.facing = BeastDay.Turned(p.facing, plan.site.Facing * Mathf.Deg2Rad, sits);
        }
        float glee = Mathf.Lerp(gladWas, gladness, Part);
        if (glee > 0f)
        {
            foreach (var c in crew)
                if (c.who == glad)
                {
                    var to = c.feet - p.at;
                    p.facing = BeastDay.Turned(p.facing, Mathf.Atan2(to.x, to.z), glee * 0.85f);
                }
            p.own = Mathf.Max(p.own, glee);
            p.bow = Mathf.Lerp(p.bow, -0.8f, glee);
            p.look = 0.15f * Mathf.Sin(t * 2.3f) * glee;
        }
        Pleased(ref p, t);
        return p;
    }

    static Vector3 Walk(BeastStay s, float into, out Vector3 going, out float gone, out float speed)
    {
        float takes = s.to - s.from;
        gone = BeastMoves.S(0f, takes, into) * 0.35f * s.Metres + 0.65f * s.Metres * Mathf.Clamp01(into / takes);
        speed = into > 0.02f && into < takes - 0.02f ? s.Metres / takes * Mathf.Min(1f, Mathf.Min(into, takes - into) * 3f) : 0f;
        int k = 1;
        while (k < s.along.Length - 1 && s.along[k] < gone) k++;
        going = s.path[k] - s.path[k - 1];
        return Vector3.Lerp(s.path[k - 1], s.path[k], (gone - s.along[k - 1]) / Mathf.Max(1e-4f, s.along[k] - s.along[k - 1]));
    }

    public override AshorePose Pose(int k, float t)
    {
        var b = all[k];
        if (OutInTheDark(b) is >= 0 and var out_) return OutPose(out_, b, t);
        var n = At(b, t);
        var p = BeastMoves.Dressed(b.kind, n, t, b.salt, b.tint, b.size);
        if (b == dog && DogLiesThere(t)) return OnTheDock(p, t);
        Moved(b, ref p, n);
        InHand(k, b, ref p, t);
        if (b != dog) return p;
        Hearing(ref p, t);
        Pleased(ref p, t);
        return p;
    }

    protected override Vector3? RopeEnd(Beast b, float t)
    {
        if (HeldNow(b) is { } h && Hand(h.who) is { } hand) return hand;
        if (!b.Away(t)) return base.RopeEnd(b, t);
        return b.errand.At(t).stay.why == LedHome && alive.life.Now(Who(HomeCast.Neth), t) is { seen: true } old ? old.at + Vector3.up * 0.95f : null;
    }

    public const float PolesTo = 45f;

    static void Stick(AshoreBody body, Vector3 from, Vector3 to, float thick)
    {
        body.rings[0] = new AshoreBody.Ring(from, thick, thick, StakeColour, StakeColour);
        body.rings[1] = new AshoreBody.Ring(to, thick, thick, StakeColour, StakeColour);
        body.Tube(2, 3);
    }

    protected override void More(AshoreBody body, Vector3 origin, Vector3 eye, float t)
    {
        foreach (var pole in poles)
        {
            if ((pole[0] - eye).magnitude > PolesTo) continue;
            Vector3 a = pole[0] - origin, b = pole[pole.Length - 1] - origin - Vector3.up * Slipped(pole), on = (b - a).normalized * 0.22f;
            Stick(body, a - on, b + on, 0.022f);
            foreach (var e in new[] { a - on * 0.4f, b + on * 0.4f + Vector3.up * Slipped(pole) })
            {
                float foot = small.height(new Vector2(e.x + origin.x, e.z + origin.z)) - origin.y - 0.1f;
                Stick(body, new Vector3(e.x, foot, e.z), e + Vector3.up * 0.08f, 0.026f);
            }
        }
        if (dog == null || float.IsNaN(headGiven) || t < headGiven - 1.2f || t > headGiven + 10f || dog.Away(t)) return;
        var p = Pose(all.IndexOf(dog), t);
        var mouth = p.at + p.Ahead * 0.62f - origin;
        float falls = BeastMoves.S(headGiven - 0.6f, headGiven, t);
        var at = mouth + Vector3.up * Mathf.Lerp(0.75f, 0.03f, falls);
        body.Bead(at, 0.045f, new Color(0.33f, 0.36f, 0.38f, 0f));
        body.Bead(at + p.Ahead * 0.05f, 0.028f, new Color(0.45f, 0.4f, 0.34f, 0f));
    }

    public void Seen(int who, ref LiveNow n, float t)
    {
        if (!n.seen) return;
        if (n.walks && DogLiesThere(t) && dogOut < 1f)
        {
            var l = plan.site.Local(new Vector2(n.at.x, n.at.z)) - plan.site.Local(new Vector2(dogLies.x, dogLies.z));
            if (Mathf.Abs(l.y) < 2.6f && Mathf.Abs(l.x) < 1.6f)
            {
                float near = BeastMoves.S(1.7f, 0.55f, Mathf.Abs(l.y)), want = -0.98f - l.x;
                var step = plan.site.Side * (want * near);
                n.at += new Vector3(step.x, 0f, step.y);
                n.looks = dogLies + Vector3.up * 0.15f;
            }
        }
        foreach (var (from, to, whom) in begs)
            if (whom == who && t >= from && t < to && !n.walks)
            {
                n.looks = Pose(all.IndexOf(dog), t).at + Vector3.up * 0.4f;
                if (Mathf.Abs(t - headGiven) < Gives && who == begs[begs.Count - 1].who && VillageLife.ActFor("beckoning", n.act.posture) is { } gives)
                {
                    n.act = gives;
                    n.actTime = t - headGiven + Gives;
                    n.share = 1f;
                }
            }
        foreach (var g in goats)
            if (Loose(g, t) && Notices(g, who, n)) n.looks = Pose(all.IndexOf(g), t).at + Vector3.up * 0.7f;
    }

    public int TalksToHim(float t)
    {
        if (!DogLiesThere(t)) return -1;
        foreach (int who in new[] { HomeCast.Rar, HomeCast.Niloth, HomeCast.Kal })
        {
            var n = alive.life.Now(Who(who), t);
            if (n.seen && n.walks && (new Vector2(n.at.x - dogLies.x, n.at.z - dogLies.z)).magnitude < 2.4f) return who;
        }
        return -1;
    }

    public const float NoticesWithin = 14f;

    public bool Loose(Beast goat, float t) => HeldNow(goat) != null || goat.Away(t);

    bool Notices(Beast goat, int who, in LiveNow n)
    {
        if (n.act != null && n.act.atWork && who != HomeCast.Zer && who != HomeCast.Neth && who != HomeCast.Nek) return false;
        var at = goat.errand != null ? goat.errand.Place : goat.stake;
        return (n.at - at).magnitude < (who is HomeCast.Zer or HomeCast.Neth ? 60f : NoticesWithin);
    }
}
