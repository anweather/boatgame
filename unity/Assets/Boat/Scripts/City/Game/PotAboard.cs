using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Whose hands the village's fire is in on the way over the sea (#1744, behind -fire-in-a-pot, off; EmberPot is what the embers do). Kept inside PeopleCarried and sent with its text; the machine that decides steps it. A villager holds it by the watches as ever, and at each change holds it out first to a player near by with empty hands. Two hands held out over it take it; opened over somebody else's two hands they hand it on, over nobody's they set it down, where whoever sits beside takes it, or Nel comes for it. In a player's two hands it wants a breath now and then; a villager gives it one before it fails. Out is out: then two sticks make the first fire. With it goes what people do about it: a child who wants to look in, an old one who asks once a night, one sentence if it dies.
public struct PotHand
{
    public int id;
    public Vector3 at;
    public bool aboard, both, close, sheltered, inTheSea, atTheHearth;
    public float moves, turns;
}

public sealed class PotSeen
{
    public double world;
    public float seconds, hour, rain, spray;
    public bool over;
    public readonly List<PotHand> crew = new();
}

public enum PotSays { Nothing, Offers, Child, Asks, Glows, WentOut, Landed, Grey }

public sealed class PotAboard
{
    public const float Reach = 1.5f, OffersWithin = 4f, OffersFor = 15f, TakesAgain = 5f, StandsFor = 20f, Beside = 1.6f, VillagersBreathe = 0.4f;
    public const float LooksFirst = 12f, LooksFor = 9f, LooksEvery = 240f, Steady = 0.6f, SteadyFor = 6f, StandsOff = 0.62f, WalksAt = 1f;
    public const float AsksFrom = 3.3f, AsksUntil = 4.6f, Answers = 2.4f, HearthWaits = 240f, MoreRoom = 0.4f, SeesItGrey = 6f;

    public static readonly int[] Curious = { HomeCast.Pogok, HomeCast.Vikir, HomeCast.Kemu };

    public PotEmbers embers = PotEmbers.Fresh;
    public int crew = -1, offeredTo = -1, curious = -1, askedOn = -1, spoke = -1, says, looks;
    public bool stands;
    public Vector3 at, looksFrom;
    public double offeredAt = -1e6, looksAt = -1e6, saidAt = -1e6, stoodAt = -1e6, letGoAt = -1e6;

    float steady;
    bool warned;
    Vector3 was;

    public bool WithTheCrew => crew >= 0;

    public PotSays Says => (PotSays)says;

    static string N(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public string Text => string.Join(",", crew, stands ? 1 : 0, Kept(embers.life), EmberPot.Flare(embers) > 0.5f ? 1 : 0, N(at.x), N(at.y), N(at.z), offeredTo, N(offeredAt), curious, looks, N(looksAt), N(looksFrom.x), N(looksFrom.y), N(looksFrom.z), askedOn, says, N(saidAt), N(stoodAt), N(letGoAt), spoke);

    static string Kept(float life) => life <= 0f ? "0" : Mathf.Max(0.02f, Mathf.Round(life * 50f) / 50f).ToString("0.##", CultureInfo.InvariantCulture);

    public static bool TryRead(string text, out PotAboard pot)
    {
        pot = null;
        var p = text.Split(',');
        var v = new double[21];
        if (p.Length != v.Length) return false;
        for (int i = 0; i < v.Length; i++)
            if (!double.TryParse(p[i], NumberStyles.Float, CultureInfo.InvariantCulture, out v[i]) || double.IsNaN(v[i]) || double.IsInfinity(v[i])) return false;
        if (v[9] < -1 || v[9] >= CarryPlan.People || v[20] < -1 || v[20] >= CarryPlan.People || v[2] < 0 || v[2] > 1 || v[16] < 0 || v[16] > (int)PotSays.Grey) return false;
        pot = new PotAboard
        {
            crew = (int)v[0], stands = v[1] > 0.0, embers = new PotEmbers { life = (float)v[2], sinceBreath = v[3] > 0.0 ? 0f : 100f }, at = new Vector3((float)v[4], (float)v[5], (float)v[6]), offeredTo = (int)v[7], offeredAt = v[8],
            curious = (int)v[9], looks = (int)v[10], looksAt = v[11], looksFrom = new Vector3((float)v[12], (float)v[13], (float)v[14]), askedOn = (int)v[15], says = (int)v[16], saidAt = v[17], stoodAt = v[18], letGoAt = v[19], spoke = (int)v[20],
        };
        return true;
    }

    public static bool Sheltered(Vector3 onDeck) => onDeck.y < ShipPlan.MainDeck - 0.3f || onDeck.y < ShipPlan.MainDeck + 1.7f && (onDeck.z < ShipPlan.Break || onDeck.z > ShipPlan.Forecastle);

    public static bool Holds(int who, DeckHours g) => CarryPlan.AgeOf(who) != AgeBand.Child && CarryPlan.SeatOf(who, g).posture is Posture.Floor or Posture.KneesUp or Posture.Stand;

    void Says_(PotSays what, double world) => (says, saidAt) = ((int)what, world);

    static PotHand? Of(PotSeen s, int id)
    {
        foreach (var h in s.crew)
            if (h.id == id) return h;
        return null;
    }

    int Taker(PotSeen s, Vector3 from, int but)
    {
        int best = -1;
        float least = Reach;
        foreach (var h in s.crew)
            if (h.id != but && h.both && !h.inTheSea && (h.at - from).magnitude is var off && off < least) (least, best) = (off, h.id);
        return best;
    }

    public void Step(PeopleCarried c, PotSeen s)
    {
        bool wasOut = embers.Out;
        if (WithTheCrew) InTheirHands(c, s);
        else if (stands) Stands(c, s);
        else InTheVillagers(c, s);
        if (embers.Out && !wasOut) Says_(PotSays.WentOut, s.world);
        Child(c, s);
        Asks(c, s);
    }

    void InTheirHands(PeopleCarried c, PotSeen s)
    {
        if (Of(s, crew) is not { } h)
        {
            Down(c, s, at);
            return;
        }
        steady = (h.at - was).magnitude > Steady * Mathf.Max(s.seconds, 0.02f) + 0.02f ? 0f : steady + s.seconds;
        was = h.at;
        if ((h.at - at).magnitude > (steady >= SteadyFor ? 0.05f : 0.5f)) at = h.at;
        embers = EmberPot.Step(embers, new EmberAir { rain = s.rain, spray = s.spray, over = s.over, sheltered = h.aboard && h.sheltered, inTheSea = h.inTheSea, close = h.close }, new EmberHands { both = h.both, close = h.close, moves = h.moves, turns = h.turns }, s.seconds);
        if (h.both && !h.inTheSea)
        {
            Warns(c, s, h);
            return;
        }
        letGoAt = s.world;
        int next = Taker(s, h.at, crew);
        if (next >= 0) crew = next;
        else Down(c, s, h.at);
    }

    int By(PeopleCarried c, Vector3 where)
    {
        int by = -1;
        float least = SeesItGrey;
        for (int i = 0; i < CarryPlan.People; i++)
            if (c.InTheShip(i) && (c.now == DeckHours.Night ? i == CarryPlan.OldOne : CarryPlan.AgeOf(i) != AgeBand.Child) && (CarryPlan.SeatOf(i, c.now).at - where).magnitude is var off && off < least) (least, by) = (off, i);
        return by;
    }

    void Warns(PeopleCarried c, PotSeen s, PotHand h)
    {
        if (embers.life > EmberPot.Dull) warned = false;
        if (warned || embers.Out || embers.life > EmberPot.Grey || !c.Settled(s.world) || By(c, h.at) is var by && by < 0) return;
        warned = true;
        spoke = by;
        Says_(PotSays.Grey, s.world);
    }

    void Down(PeopleCarried c, PotSeen s, Vector3 where)
    {
        crew = -1;
        int beside = -1;
        float least = Beside;
        for (int i = 0; i < CarryPlan.People; i++)
            if (c.InTheShip(i) && Holds(i, c.now) && c.Settled(s.world) && (CarryPlan.SeatOf(i, c.now).at - where).magnitude is var off && off < least) (least, beside) = (off, i);
        if (beside >= 0) c.PotTo(beside, s.world);
        else (stands, at, stoodAt) = (true, where, s.world);
    }

    void Stands(PeopleCarried c, PotSeen s)
    {
        embers = EmberPot.Step(embers, new EmberAir { rain = s.rain, spray = s.spray, over = s.over, sheltered = Sheltered(at) }, default, s.seconds);
        int by = Taker(s, at, -1);
        if (by >= 0) Take(c, by, s);
        else if (s.world > stoodAt + StandsFor)
        {
            stands = false;
            c.PotTo(CarryPlan.BringsTheFire, s.world);
        }
    }

    void Take(PeopleCarried c, int by, PotSeen s)
    {
        (crew, stands, steady, offeredTo) = (by, false, 0f, -1);
        if (Of(s, by) is { } h) at = was = h.at;
        c.PotTo(-1, s.world);
    }

    void InTheVillagers(PeopleCarried c, PotSeen s)
    {
        if (c.fire < 0) return;
        bool inside = c.now == DeckHours.Below || !c.InTheShip(c.fire);
        embers = EmberPot.Step(embers, new EmberAir { rain = s.rain, spray = s.spray, sheltered = inside, close = true }, new EmberHands { both = true, close = embers.life < VillagersBreathe || embers.held > 0f }, s.seconds);
        if (!c.InTheShip(c.fire) || !c.Settled(s.world) || embers.Out) return;
        var seat = CarryPlan.SeatOf(c.fire, c.now).at;
        int by = s.world > letGoAt + TakesAgain ? Taker(s, seat, -1) : -1;
        if (by >= 0) Take(c, by, s);
    }

    public bool Offers(PeopleCarried c, double world, IReadOnlyList<PotHand> crewNear)
    {
        if (embers.Out || c.fire < 0 || c.now == DeckHours.Night || c.lively) return false;
        if (world < offeredAt + OffersFor) return true;
        if (offeredTo >= 0)
        {
            offeredTo = -1;
            return false;
        }
        var seat = CarryPlan.SeatOf(c.fire, c.now).at;
        float least = OffersWithin;
        foreach (var h in crewNear)
            if (h.aboard && (h.at - seat).magnitude is var off && off < least) (least, offeredTo, at) = (off, h.id, h.at);
        if (offeredTo < 0) return false;
        offeredAt = world;
        Says_(PotSays.Offers, world);
        return true;
    }

    public (double at, FireBy by)? Kindles(double landed, FireBy by, double fireAt, PeopleCarried c, PotSeen s)
    {
        if (double.IsInfinity(landed) || by is FireBy.Embers or FireBy.Sticks) return null;
        double planned = landed + RisingSettings.Default.fireHours * RisingSettings.Default.daySeconds / 24.0;
        if (embers.Out) return (System.Math.Max(s.world, planned), FireBy.Sticks);
        if (WithTheCrew && Of(s, crew) is { atTheHearth: true, close: true }) return (s.world, FireBy.Embers);
        if (!WithTheCrew && !stands) return (System.Math.Max(by == FireBy.Awaited ? s.world + WalksUp : 0.0, planned), FireBy.Embers);
        if (by == FireBy.Awaited) return s.world >= fireAt ? (s.world, FireBy.Sticks) : null;
        Says_(PotSays.Landed, s.world);
        return (landed + HearthWaits, FireBy.Awaited);
    }

    public const double WalksUp = 8.0;

    public Vector3? Where(PeopleCarried c) => WithTheCrew || stands ? at : c.fire >= 0 && c.InTheShip(c.fire) ? CarryPlan.SeatOf(c.fire, c.now).at : null;

    void Child(PeopleCarried c, PotSeen s)
    {
        if (embers.Out || c.now != DeckHours.Day || c.lively || !c.Settled(s.world) || s.world < looksAt + LooksEvery || s.world < c.fireAt + LooksFirst || WithTheCrew && steady < SteadyFor || Where(c) is not { } pot || Sheltered(pot)) return;
        int who = Curious[looks % Curious.Length];
        if (!c.InTheShip(who) || c.fire == who) return;
        if (!ByThePot(pot, CarryPlan.SeatOf(who, c.now).at, out var by)) return;
        (curious, looksAt, looksFrom) = (who, s.world, by);
        looks++;
        Says_(PotSays.Child, s.world);
    }

    public static bool ByThePot(Vector3 pot, Vector3 comes, out Vector3 by)
    {
        float first = Mathf.Atan2(comes.x - pot.x, comes.z - pot.z) * Mathf.Rad2Deg;
        by = default;
        for (int k = 0; k < 12; k++)
        {
            float turn = first + (k % 2 == 0 ? 1f : -1f) * 30f * ((k + 1) / 2);
            var p = pot + Quaternion.Euler(0f, turn, 0f) * Vector3.forward * StandsOff;
            if (!ShipWalk.SurfaceAt(p, out float y) || Mathf.Abs(y - pot.y) > 1.3f) continue;
            p.y = y;
            if (!DeckWays.Free(p, 0f)) continue;
            by = p;
            return true;
        }
        return false;
    }

    void Asks(PeopleCarried c, PotSeen s)
    {
        int night = (int)(s.world / GameDay.Seconds);
        if (Says == PotSays.Asks && s.world > saidAt + Answers && c.fire >= 0 && c.fire != CarryPlan.OldOne) Says_(PotSays.Glows, s.world);
        if (night == askedOn || s.hour < AsksFrom || s.hour > AsksUntil || embers.Out || !c.InTheShip(CarryPlan.OldOne) || c.fire == CarryPlan.OldOne) return;
        askedOn = night;
        Says_(PotSays.Asks, s.world);
    }

    public static string Words(PotSays what) => what switch
    {
        PotSays.Offers => "Hold it a while? It wants a breath, now and then.",
        PotSays.Child => "Can I look in?",
        PotSays.Asks => "Does it still glow?",
        PotSays.Glows => "It glows.",
        PotSays.WentOut => "Then we ask the wood for another.",
        PotSays.Landed => "Bring it here. Slowly.",
        PotSays.Grey => "It is going grey. Breathe on it.",
        _ => "",
    };

    public int Speaker(PeopleCarried c) => Says switch
    {
        PotSays.Offers => c.fire,
        PotSays.Child => curious,
        PotSays.Asks or PotSays.WentOut => CarryPlan.OldOne,
        PotSays.Glows => c.fire,
        PotSays.Landed => CarryPlan.BringsTheFire,
        PotSays.Grey => spoke,
        _ => -1,
    };
}
