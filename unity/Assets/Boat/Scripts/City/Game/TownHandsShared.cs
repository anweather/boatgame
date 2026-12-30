using System.Globalization;
using System.Linq;
using UnityEngine;

// The small goods and the bells of a town between friends (-town-hands): what a hand does is done here at once and said to every machine with its stamp (TownDeeds), and each shows the same of it: the loaf in the friend's hand, then where it was laid, the bell heard from where it hangs. Of two hands on one loaf the later opens. Whoever goes away with something in the hand leaves it on its table. A machine whose town comes up while others have been there asks the host once for all that was done.
public sealed partial class TownHandsInWorld
{
    const string Crew = "the crew";
    static readonly TownDeeds deeds = new();
    ILandCrew hands;
    bool asks;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Listens()
    {
        deeds.Clear();
        if (On) Shared.Town.did = Heard;
    }

    static void Heard(Vector2 town, int[] what, double stamp, Vector3 at, float with)
    {
        if (what is not { Length: 4 }) return;
        var d = new TownDone { deed = (TownDeed)what[0], which = what[1], who = what[2], day = what[3], stamp = stamp, at = at, with = with };
        if (d.deed == TownDeed.Asks)
        {
            if (!Shared.Keeper) return;
            foreach (var done in deeds.All(town)) Says(town, done);
        }
        else if (deeds.Hears(town, d, GameClock.Now) && all.Find(t => KeptDoors.SameCity(t.Middle, town)) is { } here) here.Done(d);
    }

    static void Says(Vector2 town, in TownDone d) => Shared.Send.TownDid(town, new[] { (int)d.deed, d.which, d.who, d.day }, d.stamp, d.at, d.with);

    void Does(TownDeed deed, int which, int who, Vector3 at = default, float with = 0f)
    {
        var d = new TownDone { deed = deed, which = which, who = who, day = Today, stamp = GameClock.Now, at = at, with = with };
        if (!deeds.Hears(Middle, d, GameClock.Now)) return;
        if (Shared.Together) Says(Middle, d);
        Done(d);
    }

    void Remembers()
    {
        asks = Shared.Crew;
        Anew();
    }

    void Anew()
    {
        struck = new TownStruck(town.hands);
        taken = new TownGoodsTaken(town.hands, new Settlement(0, SettlementKind.Village, Mathf.Max(12, town.folk.Max(f => f.Count)), HandWords.Goods, new[] { HandWords.Caught }) { barters = true });
        for (int i = 0; i < goods.Length; i++) Lay(i);
        Again();
    }

    void Again()
    {
        foreach (var d in deeds.All(Middle).ToArray()) Done(d);
    }

    void Done(in TownDone d)
    {
        if (d.Struck)
        {
            if (d.which < struck.sounds.Count) Rings(d);
        }
        else if (d.which < goods.Length && goods[d.which] != null && deeds.Of(Middle, d.which) is { } now) Now(d.which, now);
    }

    void Now(int i, in TownDone d)
    {
        int holder = TownDeeds.Holder(d);
        for (int h = 0; h < 2; h++)
            if (held[h] == i && (holder != Shared.Me || d.Hand != h)) Opens(h);
        if (holder == Shared.Me) held[d.Hand] = i;
        if (holder != TownDeeds.Nobody)
        {
            string who = holder.ToString(CultureInfo.InvariantCulture);
            if (taken.HeldBy(i) != who) Said(i, taken.Take(i, Crew, who, d.day, d.Seen));
            if (d.deed == TownDeed.CarriesOff) taken.Walks(i, Crew, d.at);
        }
        else if (d.deed == TownDeed.PutsBack || d.day != Today)
        {
            taken.PutBack(i, town.hands.goods[i].at);
            Lay(i);
        }
        else
        {
            taken.LaidDown(i, d.day);
            goods[i].SetLocalPositionAndRotation(d.at, Quaternion.Euler(0f, d.with, 0f));
        }
    }

    void Opens(int hand)
    {
        held[hand] = -1;
        if (hands != null) hands.Laden[hand] = false;
    }

    static IShared Friend(int who)
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && c.Who == who) return c;
        return null;
    }

    void InHands(ILandCrew s)
    {
        hands = s;
        if (deeds.Becomes(Shared.Me))
            foreach (var t in all) t.Again();
        if (asks && Shared.Crew)
        {
            deeds.Forgets(Middle);
            Anew();
            Says(Middle, new TownDone { deed = TownDeed.Asks, which = -1, who = Shared.Me });
        }
        asks = !Shared.Crew;
        for (int i = 0; i < goods.Length; i++)
        {
            if (goods[i] == null || taken.HeldBy(i) == null && taken.InItsPlace(i) || deeds.Of(Middle, i) is not { } d) continue;
            int holder = TownDeeds.Holder(d);
            if (taken.Lies(i, Today) && taken.InItsPlace(i))
            {
                if (holder == Shared.Me) Opens(d.Hand);
                if (holder != TownDeeds.Nobody) Does(TownDeed.PutsBack, i, holder);
                Lay(i);
            }
            else if (holder == Shared.Me && s != null) Carried(s, i, d);
            else if (holder != TownDeeds.Nobody && Friend(holder) is { } friend) goods[i].SetPositionAndRotation(friend.Palm(d.Hand, out var facing), Quaternion.LookRotation(facing, Vector3.up));
            else if (holder != TownDeeds.Nobody && Shared.Keeper) Does(TownDeed.PutsBack, i, holder);
        }
    }

    void Take(ILandCrew s, int good, int hand)
    {
        var at = goods[good].localPosition;
        bool seen = town.folk[laid.Hour].Any(f => !f.Walks && TownGoodsTaken.Sees(at, f.who.at, f.who.turn));
        Does(TownDeed.Takes, good, Shared.Me, with: TownDone.With(hand, seen));
        s.Laden[hand] = held[hand] == good;
    }

    void Carried(ILandCrew s, int good, in TownDone d)
    {
        int hand = d.Hand;
        var palm = s.Palm(hand, out var facing);
        var at = palm - transform.position;
        if (s.Down(hand))
        {
            s.Laden[hand] = true;
            goods[good].SetPositionAndRotation(palm, Quaternion.LookRotation(facing, Vector3.up));
            if (d.deed == TownDeed.CarriesOff) return;
            var walks = taken.Walks(good, Crew, at);
            if (walks != TownSays.Nods) Said(good, walks);
            if ((at - town.hands.goods[good].at).magnitude > TownGoodsTaken.OwedAt) Does(TownDeed.CarriesOff, good, Shared.Me, at, d.with);
            return;
        }
        s.Laden[hand] = false;
        if ((at - town.hands.goods[good].at).magnitude <= TownGoodsTaken.BackWithin) Does(TownDeed.PutsBack, good, Shared.Me);
        else Does(TownDeed.Lays, good, Shared.Me, Physics.Raycast(palm, Vector3.down, out var under, 3f) ? under.point - transform.position + Vector3.up * (town.hands.goods[good].size.y * 0.5f) : at, goods[good].localEulerAngles.y);
    }

    void Said(int good, TownSays says) => Debug.Log($"TOWN HANDS {town.hands.goods[good].good} of {town.hands.goods[good].who}: {says}{(says is TownSays.HoldsOutAHand or TownSays.AsksWhatIsOwedFirst ? ", worth " + taken.Price(good, Crew) : "")}");

    bool Danger => theSky.Here && theSky.StormAt(Middle) > Stormy;

    void Strike(int i) => Does(Danger ? TownDeed.Warns : TownDeed.Rings, i, Shared.Me);

    void Rings(in TownDone d)
    {
        var s = struck.sounds[d.which];
        var answer = struck.Strike(d.which, d.stamp, d.deed == TownDeed.Warns);
        if (System.Math.Abs(GameClock.Now - d.stamp) > TownDeeds.HeardWithin) return;
        float far = struck.HeardTo(d.which, answer);
        string sound = answer == TownAnswer.OnlyKnocks || s.what is HandWords.Drum or HandWords.Rattle or HandWords.ShellString ? "Peg: knock" : s.what == HandWords.Gong ? "Gong" : "Bell: rung";
        if (sound != "Peg: knock") ScarHeard.Struck(transform.position + s.at, GameClock.World);
        Sounds.Once(sound, transform.position + s.at, 0.8f, s.what == HandWords.ShellBell ? 1.7f : s.what == HandWords.Drum ? 0.5f : 1f, 3f, far);
        Debug.Log($"TOWN HANDS struck {s.what} of {s.who} by {d.who}: {answer}, {struck.LookUp(d.which, answer, bodies).Count()} on their feet look up");
    }
}
