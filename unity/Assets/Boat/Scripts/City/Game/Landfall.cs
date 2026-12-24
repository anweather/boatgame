using System;
using System.Collections.Generic;
using UnityEngine;

// The first evening on the new island, from the sand to the camp (#1631): what the new home is told of those who came out of the ship (CameAshore, from PeopleCarried's own text, so every machine and every save has the same), and what each of them does from the second they are the new home's until they are at its fire, as a list of legs worked out from that second alone. They stand where the ship's people stood, in the same act. Then the fire goes up first, in its pot; the old go on an arm; each lays down what they saved; four go back out along the line for the ship's sails and a fifth for the chest, and come up with them on the shoulder by the moment the plan says each sail is up (VillageRising), then go down once more for what they had left on the sand.
public sealed class CameAshore
{
    public readonly bool[] here = new bool[CarryPlan.Everybody];
    public readonly double[] since = new double[CarryPlan.Everybody], handed = new double[CarryPlan.Everybody];
    public Vector3[] at;
    public float[] turn;
    public Vector2 shore, inland, foot, bow;
    public int fire, seed;
    public bool woken;

    public int Wakes => fire >= 0 || !woken ? fire : CarryPlan.BringsTheFire;

    public Func<float> sea = () => 0f;

    public static string KeyOf(PeopleCarried c)
    {
        if (c == null || !c.begun) return "";
        var key = new System.Text.StringBuilder();
        for (int i = 0; i < CarryPlan.People; i++)
            if (c.people[i].where == CarriedAt.Home) key.Append(i).Append('@').Append(c.people[i].gate.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)).Append(' ');
        return key.ToString();
    }

    public static CameAshore Of(PeopleCarried c, CarryGround g, int seed, Func<Vector2, Vector2> inScene = null)
    {
        if (c == null || !c.begun) return null;
        var scene = inScene ?? (p => p);
        var came = new CameAshore { at = (Vector3[])g?.landed?.Clone(), turn = (float[])g?.landedTurn?.Clone(), shore = scene(c.land.shore), inland = c.land.inland, foot = c.land.foot == Vector2.zero ? Vector2.zero : scene(c.land.foot), bow = scene(c.land.bow), fire = c.Bears(c.fire) ? c.fire : -1, woken = c.pot != null, seed = seed };
        for (int i = 0; i < CarryPlan.Everybody; i++)
        {
            if (!c.Comes(i) || c.Of(i).where != CarriedAt.Home) continue;
            came.here[i] = true;
            (came.since[i], came.handed[i]) = (c.Of(i).at, c.Of(i).gate);
        }
        return came;
    }

    public bool Placed => at != null && at.Length >= CarryPlan.People && at[CarryPlan.OldOne] != Vector3.zero;
}

public sealed class Landfall
{
    public const float LooksRound = 5f, FireRises = 4f, Apart = 1.7f, HouseholdsApart = 3.2f, Rises = 1.4f, Laying = 2.2f, Raising = 15f, OnDeck = 9f, LadderTakes = 5.5f, WadesOut = 0.95f, WadesIn = 0.72f, Strides = 1.12f, Hurries = 1.3f, Beside = 0.47f, OutOfTheWay = 0.55f, Short = 2.6f, Kneels = 0.85f, StaysByIt = 7f, HeadHigh = 0.74f, MostStretch = 1.6f;

    public static readonly int[] Hands = { HomeCast.Niloth, HomeCast.Sukir, HomeCast.Zenogok, HomeCast.Rar, HomeCast.Loth, HomeCast.Viri, HomeCast.Sano };
    public const int FetchesTheChest = HomeCast.Moralik;

    sealed class Leg
    {
        public float from, to, turn, down = float.NaN;
        public Vector2[] line;
        public Vector2 at;
        public string act, wet;
        public Posture posture;
        public string[] acts;
        public bool onDeck, stays;

        public bool Goes => line != null;
    }

    readonly HomeVillagePlan plan;
    readonly NewCamp camp;
    readonly CameAshore came;
    readonly VillageRising rising;
    readonly Func<int, PersonFrame> frames;
    readonly Vector2 centre;
    readonly Func<Vector2, Vector2, IReadOnlyList<Vector2>> ways;
    readonly Func<int, Vector2> firstPlace;
    readonly double first;
    readonly List<Leg>[] legs = new List<Leg>[CarryPlan.Everybody];
    readonly (int hers, float from, Vector2 at, float turn)[] rolls = new (int, float, Vector2, float)[CarryPlan.Everybody];
    readonly float[] put = new float[CarryPlan.Everybody], took = new float[CarryPlan.Everybody];

    public Landfall(HomeVillagePlan plan, NewCamp camp, CameAshore came, VillageRising rising, Vector2 centre, Func<Vector2, Vector2, IReadOnlyList<Vector2>> ways, Func<int, Vector2> firstPlace, Func<int, PersonFrame> frames)
    {
        this.plan = plan;
        this.camp = camp;
        this.came = came;
        this.rising = rising;
        this.centre = centre;
        this.ways = ways;
        this.firstPlace = firstPlace;
        this.frames = frames;
        first = rising.deeds.FirstLanding;
        Everybody();
    }

    void Singers()
    {
        for (int who = CarryPlan.People; who < CarryPlan.Everybody; who++)
        {
            if (!came.here[who] || who >= came.at.Length) continue;
            var with = came.here[CarryPlan.Sings] ? legs[CarryPlan.Sings][0].to : LooksRound;
            legs[who] = new List<Leg> { new() { from = float.NegativeInfinity, to = with + Apart * (who - CarryPlan.People + 1), at = Sand(who), stays = true } };
            put[who] = took[who] = float.PositiveInfinity;
            Vector2 from = Sand(who), to = firstPlace(who);
            Go(who, ways(from, to), "walking", Pace(who));
        }
    }

    public bool Has(int who) => legs[who] != null;

    public double Until(int who) => came.handed[who] + legs[who][legs[who].Count - 1].to;

    public Vector2 Ends(int who)
    {
        var l = legs[who][legs[who].Count - 1];
        return l.Goes ? l.line[l.line.Length - 1] : l.at;
    }

    Vector2 Sand(int who) => Flat(came.at[who]);

    Vector2 Flat(Vector3 p) => new(p.x - centre.x, p.z - centre.y);

    static float Length(IReadOnlyList<Vector2> line)
    {
        float sum = 0f;
        for (int i = 1; i < line.Count; i++) sum += (line[i] - line[i - 1]).magnitude;
        return sum;
    }

    static Vector2 On(IReadOnlyList<Vector2> line, float metres, out Vector2 way)
    {
        way = Vector2.up;
        for (int i = 1; i < line.Count; i++)
        {
            float far = (line[i] - line[i - 1]).magnitude;
            if (far < 1e-4f) continue;
            way = (line[i] - line[i - 1]) / far;
            if (metres <= far || i == line.Count - 1) return line[i - 1] + way * Mathf.Min(metres, far);
            metres -= far;
        }
        return line[line.Count - 1];
    }

    static bool Alone(int who) => PeopleCarried.Leads(who) is var lead && (lead < 0 || CarryPlan.AgeOf(lead) != AgeBand.Old);

    static float Pace(int who) => CarryPlan.AgeOf(who) == AgeBand.Old ? 0.68f : CarryPlan.AgeOf(who) == AgeBand.Child ? 1.15f : 1.05f + 0.05f * (who % 3);

    void Go(int who, IReadOnlyList<Vector2> line, string act, float pace, string wet = null)
    {
        var l = legs[who];
        float from = l[l.Count - 1].to, far = Length(line);
        if (far < 0.05f) return;
        var all = new Vector2[line.Count];
        for (int i = 0; i < all.Length; i++) all[i] = line[i];
        l.Add(new Leg { from = from, to = from + far / pace, line = all, act = act, wet = wet });
    }

    void Stay(int who, float seconds, Vector2 at, Vector2 toward, Posture posture, params string[] acts)
    {
        var l = legs[who];
        float from = l[l.Count - 1].to;
        l.Add(new Leg { from = from, to = from + seconds, at = at, turn = Mathf.Atan2(toward.x - at.x, toward.y - at.y) * Mathf.Rad2Deg, posture = posture, acts = acts });
    }

    void Everybody()
    {
        int queue = 0;
        bool crewOfHands = came.foot != Vector2.zero;
        var hands = new List<int>();
        int sails = 0;
        foreach (int k in rising.fromHer) sails += k >= 0 ? 1 : 0;
        for (int i = 0; crewOfHands && i < Hands.Length && hands.Count < sails; i++)
            if (OnTheFirst(Hands[i])) hands.Add(Hands[i]);
        if (crewOfHands && OnTheFirst(FetchesTheChest)) hands.Add(FetchesTheChest);
        for (int h = 0; h < CarryPlan.Households.Length; h++)
        {
            bool any = false;
            int n = 0;
            foreach (int who in InOrder(CarryPlan.Households[h]))
            {
                if (!came.here[who]) continue;
                any = true;
                int hand = hands.IndexOf(who);
                float leaves = who == came.Wakes ? FireRises : LooksRound + 2.5f + HouseholdsApart * queue + Apart * n;
                if (hand >= 0) leaves = LooksRound + 1.5f * hand;
                legs[who] = new List<Leg> { new() { from = float.NegativeInfinity, to = leaves, at = Sand(who), stays = true } };
                put[who] = took[who] = float.PositiveInfinity;
                if (hand < 0) n++;
                if (who == came.Wakes) TheFire(who);
                else if (hand >= 0) ForHer(who, hand, who == FetchesTheChest);
                else if (!Alone(who) && came.here[PeopleCarried.Leads(who)]) continue;
                else UpToTheCamp(who);
            }
            if (any) queue++;
        }
        for (int who = 0; who < CarryPlan.People; who++)
            if (legs[who] != null && legs[who].Count == 1 && !Alone(who)) OnTheArm(who, PeopleCarried.Leads(who));
        Singers();
    }

    static IEnumerable<int> InOrder(int[] household)
    {
        foreach (int who in household)
            if (CarryPlan.AgeOf(who) == AgeBand.Old) yield return who;
        foreach (int who in household)
            if (CarryPlan.AgeOf(who) != AgeBand.Old) yield return who;
    }

    bool OnTheFirst(int who) => came.here[who] && Math.Abs(came.handed[who] - first) < 1.0;

    static PersonThing Thing(int who) => CarryPlan.Saves[who].thing;

    public static SavedThing? StackOf(int who) => who switch
    {
        HomeCast.Famer or HomeCast.Niloth or HomeCast.Zenogok => SavedThing.Nets,
        HomeCast.Vikir => SavedThing.SeedNuts,
        HomeCast.Riramu => SavedThing.Cloth,
        HomeCast.Nek => SavedThing.Loom,
        HomeCast.Tarith or HomeCast.Viri => SavedThing.Food,
        _ => null,
    };

    CampSail SailOver(int who) => camp.sails.Find(s => s.huts.Contains(HomeCast.All[who].hut));

    public Vector2 PutsDown(int who)
    {
        if (StackOf(who) is { } thing)
        {
            var stack = camp.stacks.Find(s => s.thing == thing);
            var out_ = (stack.at - camp.fire).normalized;
            return stack.at + new Vector2(out_.y, -out_.x) * (0.45f * (who % 3 - 1));
        }
        if (Thing(who) == PersonThing.CookPot) return camp.fire + HomeVillageSite.Compass(camp.facing + 88f) * 1.25f;
        var sail = SailOver(who);
        int n = 0;
        for (int i = 0; i < who; i++) n += SailOver(i) == sail && StackOf(i) == null && CarryPlan.Saves[i].Any ? 1 : 0;
        return sail.World(sail.wide * 0.5f + 0.35f - 0.62f * n, sail.deep * 0.5f + 0.4f);
    }

    public static List<PersonAct> Acts()
    {
        var all = new List<PersonAct>();
        foreach (string a in new[] { "carrying the fire, going", "carrying a sail, going", "carrying a chest, going", "a sail on the head, going", "a chest on the head, going", "a pot home on the head, going", "giving an arm, going", "on an arm, going", "wading, going", "along a line, going", "down the side, going" }) all.Add(PersonActs.Of(a));
        foreach (var s in CarryPlan.Saves)
            if (s.Any && s.going != "the pot between two, right hand") all.Add(PersonActs.Of(PersonActs.Has(s.going) ? s.going : s.going + ", going"));
        foreach (string a in new[] { "holding the fire" }) all.Add(VillageLife.ActFor(a, Posture.Stand));
        if (EmberPot.On) all.Add(VillageLife.ActFor("breathing on the embers", Posture.Squat));
        return all.FindAll(a => !Contained(a));
    }

    public bool RollLies(int hers, double world, out Vector3 at, out Quaternion turn)
    {
        (at, turn) = (default, Quaternion.identity);
        int k = rising.fromHer.IndexOf(hers), who = System.Array.FindIndex(rolls, r => r.hers == hers + 1);
        if (k < 0 || who < 0) return false;
        float t = (float)(world - came.handed[who]);
        if (t < rolls[who].from || world > rising.sails[k].upAt - VillageRising.RaisesFor) return false;
        at = Put(rolls[who].at, plan.Ground(rolls[who].at) + 0.14f);
        turn = Quaternion.Euler(0f, rolls[who].turn, 0f);
        return true;
    }

    static bool Contained(PersonAct act)
    {
        foreach (var a in PersonActs.All)
            if (a == act) return true;
        return false;
    }

    static string Going(int who) => who == HomeCast.Sano ? "a pot home on the head, going" : CarryPlan.Saves[who].Any && Thing(who) != PersonThing.FirePot ? PersonActs.Has(CarryPlan.Saves[who].going) ? CarryPlan.Saves[who].going : CarryPlan.Saves[who].going + ", going" : "walking";

    void LaysDown(int who)
    {
        var spot = PutsDown(who);
        var from = legs[who][legs[who].Count - 1].at;
        if (legs[who][legs[who].Count - 1].Goes) from = Ends(who);
        var stand = spot + (from - spot).normalized * Kneels;
        Go(who, ways(from, stand), Going(who), Pace(who));
        put[who] = legs[who][legs[who].Count - 1].to + Laying * 0.5f;
        Stay(who, Laying, stand, spot, Posture.Squat, "hands on the knees");
    }

    void UpToTheCamp(int who)
    {
        if (CarryPlan.Saves[who].Any && Thing(who) != PersonThing.FirePot)
        {
            LaysDown(who);
            return;
        }
        Vector2 from = Sand(who), to = firstPlace(who);
        bool runs = who is HomeCast.Pono or HomeCast.Kemu;
        Go(who, ways(from, to + (from - to).normalized * Short), runs ? "running away" : "walking", runs ? 1.9f : Pace(who));
    }

    void TheFire(int who)
    {
        Vector2 from = Sand(who), stand = camp.fire + (from - camp.fire).normalized * Kneels;
        Go(who, ways(from, stand), who == came.fire ? "carrying the fire, going" : "walking", 1.05f);
        put[who] = legs[who][legs[who].Count - 1].to + 1.6f;
        float lit = (float)(rising.FireLitAt - came.handed[who]);
        if (!came.woken)
        {
            Stay(who, Mathf.Max(4f, lit + StaysByIt - legs[who][legs[who].Count - 1].to), stand, camp.fire, Posture.Squat, "digging");
            return;
        }
        float first = (float)(rising.FireWholeAt - came.handed[who]) - FirstFire.WholeAt;
        Stay(who, Mathf.Max(1f, lit - End(who)), stand, camp.fire, Posture.Squat, "hands on the knees");
        if (first > lit) Stay(who, first - End(who), stand, camp.fire, Posture.Squat, "digging");
        Stay(who, FirstFire.FlameAt + 2f, stand, camp.fire, Posture.Squat, "breathing on the embers");
        Stay(who, FirstFire.SticksAt + StaysByIt - FirstFire.FlameAt, stand, camp.fire, Posture.Squat, "digging");
    }

    void OnTheArm(int who, int old)
    {
        var theirs = legs[old].Find(l => l.Goes);
        if (theirs == null)
        {
            UpToTheCamp(who);
            return;
        }
        legs[who][0].to = theirs.from;
        legs[who].Add(new Leg { from = theirs.from, to = theirs.to, line = theirs.line, act = "giving an arm, going" });
        theirs.act = "on an arm, going";
    }

    void ForHer(int who, int hand, bool chest)
    {
        var out_ = (came.foot - came.shore).normalized;
        Vector2 side;
        Vector2 sand = Sand(who), wet = Flat(new Vector3(came.shore.x, 0f, came.shore.y)), ladder = Flat(new Vector3(came.foot.x, 0f, came.foot.y));
        var joins = ShoreLine.Joins(came.bow, came.shore, came.foot) - centre;
        var line = (wet - joins).normalized;
        side = new Vector2(line.y, -line.x) * OutOfTheWay;
        Vector2 joinsOut = joins + side * 0.8f, joinsIn = joins - side * 0.8f;
        float aboard = (float)(rising.TakenAt(hand) - came.handed[who]), upAt = (float)((chest ? rising.ChestAt : rising.sails[rising.fromHer.IndexOf(hand)].upAt) - came.handed[who]);
        float leaves = legs[who][0].to, over = Length(new[] { sand, wet + side }) / Strides + Length(new[] { wet + side, joinsOut, ladder }) / WadesOut, room = aboard - LadderTakes - leaves;
        float slower = Mathf.Clamp(room / over, 1f / MostStretch, 1.35f);
        Go(who, new[] { sand, wet + side }, "walking", Strides / slower, "wading, going");
        Go(who, new[] { wet + side, joinsOut, ladder }, "wading, going", WadesOut / slower, "along a line, going");
        Climbs(who, ladder, out_, true);
        var deck = ladder + out_ * 1.1f;
        legs[who].Add(new Leg { from = End(who), to = Mathf.Max(End(who) + OnDeck, aboard + OnDeck), at = deck, turn = Mathf.Atan2(out_.x, out_.y) * Mathf.Rad2Deg, posture = Posture.Own, acts = new[] { "hauling" }, onDeck = true });
        Climbs(who, ladder, out_, false);
        string head = chest ? "a chest on the head, going" : "a sail on the head, going", up = chest ? "carrying a chest, going" : "carrying a sail, going";
        Vector2 to;
        if (chest)
        {
            var stack = camp.stacks.Find(s => s.thing == SavedThing.Chest).at;
            to = stack + (wet - stack).normalized * Kneels;
        }
        else
        {
            var sail = camp.sails.Find(s => s.huts.Contains(rising.sails[rising.fromHer.IndexOf(hand)].huts[0]));
            to = sail.World(0f, sail.deep * 0.5f + 0.75f);
        }
        var land = ways(wet - side, to);
        float takes = Length(new[] { ladder, joinsIn, wet - side }) / WadesIn + Length(land) / Strides, left = upAt - (chest ? Laying : Raising) - End(who);
        slower = Mathf.Clamp(left / takes, 1f / MostStretch, 1.25f);
        Go(who, new[] { ladder, joinsIn, wet - side }, up, WadesIn / slower, head);
        Go(who, land, up, Strides / slower);
        if (chest)
        {
            Stay(who, Laying, to, camp.stacks.Find(s => s.thing == SavedThing.Chest).at, Posture.Squat, "hands on the knees");
            return;
        }
        var spread = camp.sails.Find(s => s.huts.Contains(rising.sails[rising.fromHer.IndexOf(hand)].huts[0])).at;
        var ahead = (spread - to).normalized;
        rolls[who] = (hand + 1, End(who), to + ahead * 0.6f, Mathf.Atan2(ahead.x, ahead.y) * Mathf.Rad2Deg + 90f);
        Stay(who, Mathf.Max(3f, upAt + 3f - End(who)), to, spread, Posture.Own, "hauling");
        if (!CarryPlan.Saves[who].Any) return;
        Go(who, ways(to, sand), "walking", Hurries);
        took[who] = End(who) + Laying * 0.5f;
        Stay(who, Laying, sand, sand + (sand - to), Posture.Squat, "hands on the knees");
        LaysDown(who);
    }

    float End(int who) => legs[who][legs[who].Count - 1].to;

    void Climbs(int who, Vector2 ladder, Vector2 out_, bool up)
    {
        float from = End(who);
        legs[who].Add(new Leg { from = from, to = from + LadderTakes, at = ladder, turn = Mathf.Atan2(out_.x, out_.y) * Mathf.Rad2Deg, act = "down the side, going", down = up ? 0f : 1f });
    }

    Vector3 Put(Vector2 p, float high) => new(p.x + centre.x, high, p.y + centre.y);

    float Feet(int who, Vector2 p, float sea) => Mathf.Max(plan.Ground(p), sea - HeadHigh * frames(who).height);

    public const float DeckOverWater = ShipPlan.MainDeck - ShipPlan.Waterline;

    public LiveNow Now(int who, double world)
    {
        var n = Does(who, world);
        CrossingFaces.Lay(ref n, who, world < came.handed[who] + LooksRound ? CrossingPart.Ashore : CrossingPart.FirstEvening);
        n.wet = Wet(who, world);
        Watches(ref n, world);
        return n;
    }

    public const float WatchesWithin = 9f, OverTheEmbers = 0.25f;

    public void Watches(ref LiveNow n, double world)
    {
        if (!came.woken || !n.seen || n.walks || n.act.look == FaceShape.Blink || world < rising.FireLitAt || world > rising.FireWholeAt + 30.0) return;
        if ((Flat(n.at) - camp.fire).magnitude < WatchesWithin) n.looks = Put(camp.fire, plan.Ground(camp.fire) + OverTheEmbers);
    }

    public bool Wet(int who, double world) => who != CarryPlan.OldOne && world < came.since[who] + AboardAlive.StaysWet;

    LiveNow Does(int who, double world)
    {
        float t = (float)(world - came.handed[who]), sea = came.sea();
        var mine = legs[who];
        int k = mine.FindIndex(l => t < l.to);
        if (k < 0) k = mine.Count - 1;
        var leg = mine[k];
        if (leg.stays)
        {
            var n = AboardAlive.StaysAshore(came.seed, who, who == came.fire, came.at, came.turn, world, came.since[who]);
            float left = leg.to - t;
            return left > Rises || n.act.posture == Posture.Stand ? n : AboardAlive.Eased(n, PersonActs.Of("listening, standing"), 1f - left / Rises);
        }
        if (!float.IsNaN(leg.down)) return OnTheLadder(who, leg, t, sea);
        if (!leg.Goes) return Rests(who, leg, t, world, sea, k > 0 && Stays(mine[k - 1], leg) ? mine[k - 1] : null, k + 1 < mine.Count && Stays(mine[k + 1], leg));
        return Goes(who, leg, t, sea);
    }

    LiveNow OnTheLadder(int who, Leg leg, float t, float sea)
    {
        float s = Mathf.Clamp01((t - leg.from) / LadderTakes);
        if (leg.down > 0.5f) s = 1f - s;
        float low = Feet(who, leg.at, sea);
        var way = HomeVillageSite.Compass(leg.turn);
        var at = Put(leg.at + way * (1.1f * Mathf.Clamp01((s - 0.85f) / 0.15f)), Mathf.Lerp(low, sea + DeckOverWater, Mathf.Clamp01(s / 0.85f)));
        return Walk(who, at, leg.turn, s * LadderTakes * 0.7f, leg.act, 0.6f);
    }

    static bool Stays(Leg a, Leg b) => !a.stays && !a.Goes && float.IsNaN(a.down) && a.at == b.at && a.posture == b.posture && a.posture == Posture.Squat;

    LiveNow Rests(int who, Leg leg, float t, double world, float sea, Leg before, bool goesOn)
    {
        var n = AboardAlive.Rests(came.seed, who, Put(leg.at, leg.onDeck ? sea + DeckOverWater : plan.Ground(leg.at)), leg.turn, leg.posture, 0f, leg.acts, world);
        float in_ = before != null ? float.PositiveInfinity : t - leg.from, out_ = goesOn ? float.PositiveInfinity : leg.to - t;
        if (before != null && t - leg.from < AboardAlive.Changes)
        {
            var was = VillageLife.ActFor(before.acts[0], before.posture);
            (n.was, n.wasTime, n.wasSeat, n.share) = (was, was.once ? before.to - before.from : (float)(world % 3600.0) + 7f * who, n.seat, (t - leg.from) / AboardAlive.Changes);
        }
        return AboardAlive.Upright(n, Mathf.Min(in_, out_), 0.7f);
    }

    LiveNow Goes(int who, Leg leg, float t, float sea)
    {
        float long_ = Length(leg.line), pace = long_ / (leg.to - leg.from), gone = (t - leg.from) * pace;
        var p = On(leg.line, gone, out var way);
        var ahead = On(leg.line, Mathf.Min(long_, gone + 0.35f), out var next);
        var heads = (way + next).sqrMagnitude > 0.01f ? (way + next).normalized : way;
        if (leg.act == "giving an arm, going")
        {
            var beside = p + new Vector2(heads.y, -heads.x) * Beside;
            Vector2 mine = Sand(who);
            float share = PersonTurns.Soft(gone / 2.5f);
            if (share < 0.5f && (beside - mine).sqrMagnitude > 0.5f) heads = (beside - mine).normalized;
            p = Vector2.Lerp(mine, beside, share);
        }
        float ground = plan.Ground(p), feet = Feet(who, p, sea);
        bool swims = feet > ground + 0.02f, wades = sea - feet > 0.3f;
        string act = leg.wet != null && (leg.act == "wading, going" ? swims : wades) ? leg.wet : leg.act;
        return Walk(who, Put(p, feet), Mathf.Atan2(heads.x, heads.y) * Mathf.Rad2Deg, gone, act, pace);
    }

    LiveNow Walk(int who, Vector3 at, float turn, float metres, string act, float pace)
    {
        var a = PersonActs.Of(act);
        return new LiveNow { seen = true, walks = true, share = 1f, pace = pace, act = a, actTime = metres / ((pace > 1.6f ? VillageLife.RunMetres : VillageLife.StrideMetres * a.stride) * frames(who).share) * a.seconds, at = at, turn = turn, seat = PersonActing.SeatHigh };
    }

    public double PutAt(int who) => came.handed[who] + put[who];

    public bool Lies(int who, double world, out PersonThing thing, out Vector3 at, out Quaternion turn)
    {
        thing = Thing(who);
        (at, turn) = (default, Quaternion.Euler(0f, 40f * who, 0f));
        if (thing == PersonThing.None || legs[who] == null) return false;
        float t = (float)(world - came.handed[who]);
        if (t < put[who])
        {
            var now = Now(who, world);
            if (now.act.thing == thing) return false;
            bool sits = t < legs[who][0].to;
            if (!sits && t > took[who]) return false;
            at = came.at[who] + Quaternion.Euler(0f, came.turn[who], 0f) * new Vector3(0.52f, 0f, 0.1f);
            at.y = plan.Ground(Flat(at)) + High(thing);
            turn = Quaternion.Euler(0f, came.turn[who] + 35f, 0f);
            return true;
        }
        return LiesAtTheCamp(who, world, out at);
    }

    public bool LiesAtTheCamp(int who, double world, out Vector3 at)
    {
        var spot = who == came.fire ? camp.fire + HomeVillageSite.Compass(camp.facing + 150f) * 1.05f : PutsDown(who);
        at = Put(spot, plan.Ground(spot) + High(Thing(who)));
        if (who == HomeCast.Loth && rising.sails.Count > 0) return world < rising.sails[0].upAt;
        if (StackOf(who) != null) return world < rising.StacksAt;
        return true;
    }

    public static float High(PersonThing thing) => thing switch { PersonThing.NetRoll => 0.12f, PersonThing.CookPot => 0.34f, PersonThing.Gourd => 0.09f, PersonThing.FirePot => 0.1f, PersonThing.Comb or PersonThing.Toy => 0.03f, _ => 0.14f };
}
