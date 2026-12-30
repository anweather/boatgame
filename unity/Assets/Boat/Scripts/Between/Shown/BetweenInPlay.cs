using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The things between two players in the game (-between-two, off: nothing here is made): the coal and the mast on the home island, kept by the machine that keeps the world and asked of by the others (BetweenTwo). This hands the rule what it sees, the player's own two hands, where everybody's eyes are, the ground and the sea, and gives back what the rule says: which hands are full, where the feet may go with a mast, who is knocked down, and what is sent and saved. BetweenDrawn draws it. The loose things of the world are in the same hands and the same list: LooseInPlay holds the two together, LooseDoes is what they do.
[DefaultExecutionOrder(100)]
public sealed class BetweenInPlay : MonoBehaviour
{
    public const int Rows = 169;
    public const float TellsOften = 0.1f, TellsSeldom = 1f, AsksAgain = 0.25f, WalksAt = 3.2f, EyesStanding = 1.6f, HeardTo = 40f, RunsAt = 6f, ComesWithin = 4f;

    public readonly BetweenTwo things = new();
    readonly HandsBetween hands = new();
    readonly GroundBetween ground = new();
    readonly List<HandsOfOne> crew = new();
    readonly bool[] full = new bool[2];
    readonly List<(int who, float[] said)> asksCame = new();
    LooseInPlay loose;
    LooseDoes does;
    LooseSeen seen;
    Vector3? stoodAt;
    Task<(BetweenSites sites, ThrowingPlace throws)> looking;
    CoalByHand coal;
    MastByTwo mast;
    BetweenDrawn drawn;
    ThrowingPlace throws;
    float[] arrived;
    Vector3? aimed;
    float nextTell, nextAsk, nextPage;
    int sent = -1, asked, burnt;
    bool carries, wasLit, wasStepped, wasHome = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => (Shared.Between.heard, Shared.Between.text, Shared.Between.loaded) = (null, null, null);

    static ILandCrew Me => Crews.Here as ILandCrew;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (BetweenSwitch.On) DontDestroyOnLoad(new GameObject("Between two", typeof(BetweenInPlay)));
    }

    void Awake()
    {
        Shared.Between.heard = Hears;
        loose = new LooseInPlay(things);
        Shared.Between.text = () => things.Heard ? things.Saved : "";
        CarriedElse.Now.Holds(Grip);
        MenuRows.Place(Rows, true, add =>
        {
            if (this == null || Me is not { } me) return;
            if (coal != null) add("Between two: to the coal", () => me.Strand(coal.coal.homeA + Vector3.back * 1.2f, 0f));
            if (seen != null && throws != null) add("Between two: to where things are thrown", () => me.Strand(throws.stand + Vector3.up * 0.2f, Mathf.Atan2(throws.way.x, throws.way.y) * Mathf.Rad2Deg));
            if (mast != null) add("Between two: to the long mast", () => me.Strand(mast.mast.homeA + Vector3.up - new Vector3(0f, 0f, 1f), 0f));
        });
    }

    void OnDestroy()
    {
        Forget();
        if (LandCrew.Things is { } world) world.Rule = null;
        CarriedElse.Now.Lets(Grip);
        Full(0, false);
        Full(1, false);
        Carries(false);
    }

    void Hears(int who, float[] said)
    {
        if (things.Keeps) asksCame.Add((who, said));
        else arrived = said;
    }

    bool Made()
    {
        if (drawn != null) return true;
        if (looking == null)
        {
            if (Me == null) return false;
            int seed = WashUp.Seed;
            looking = LowWork.Run(() => (HomeSites.AtHome(seed, LeadingMarks.On ? LeadingMarks.TakenAtHome(IslandPlan.Home(seed), LeadingMarks.Houses(VillageHomes.Laid, seed)) : null), HomeSites.ToThrowAt(seed)));
            return false;
        }
        if (!looking.IsCompleted) return false;
        if (looking.IsFaulted)
        {
            Debug.LogException(looking.Exception);
            enabled = false;
            return false;
        }
        var (s, there) = looking.Result;
        throws = there;
        ground.plan = IslandPlan.Home(WashUp.Seed);
        if (s.coal) coal = new CoalByHand(things, s.fire, s.beacon);
        if (s.grove) mast = new MastByTwo(things, s.mast + Vector3.up * MastByTwo.Mast.lies, s.along, s.palms, s.nuts, s.crutches);
        hands.May = May;
        hands.Goes = (x, h) => LandCrew.Things is { } world ? loose.Goes(world, x, h) : null;
        seen = gameObject.AddComponent<LooseSeen>();
        seen.Lays(throws);
        does = new LooseDoes(things, loose, seen, coal, throws, ground.plan.Height);
        drawn = gameObject.AddComponent<BetweenDrawn>();
        drawn.Lays(s, coal, mast);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "BETWEEN coal {0} from {1} to {2}; mast {3} from {4} to {5}, {6} palms", s.coal, s.fire, s.beacon, s.grove, s.mast, s.crutches, s.palms.Count));
        return true;
    }

    bool May(SharedThing x, int hand)
    {
        if (!LooseWays.Is(x)) return coal == null || coal.May(x, hand);
        return !x.OfTheWorld || LandCrew.Things != null && LandCrew.Things.Reached is { } reached && loose.LooseOf(x) == reached;
    }

    static Vector3 EyesOf(ILandCrew s) => Settings.ThirdPerson || Camera.main == null ? s.transform.position + Vector3.up * EyesStanding : Camera.main.transform.position;

    static HandsOfOne Mine(ILandCrew s) => HandsAt.Of(Shared.Me, EyesOf(s), s.Yaw);

    void Crew()
    {
        crew.Clear();
        if (Me is { } s) crew.Add(Mine(s));
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) crew.Add(HandsAt.Of(c.Who, c.Eyes, c.LookYaw));
    }

    HandsOfOne? Of(int who)
    {
        foreach (var c in crew)
            if (c.who == who) return c;
        return null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("BetweenInPlay.LateUpdate");
        if (!Made()) return;
        double now = GameClock.Now;
        var world = LandCrew.Things;
        if (things.Me != Shared.Me || things.Keeps != Shared.Keeper)
        {
            things.Becomes(Shared.Me, Shared.Keeper, now);
            asksCame.Clear();
            if (things.Keeps && world != null) loose.Shows(world, now);
            Debug.Log($"BETWEEN {(things.Keeps ? "kept here" : "kept by the host")}, player {things.Me}");
        }
        if (things.Keeps && Shared.Between.loaded is { } saved)
        {
            things.Loads(saved, now);
            Shared.Between.loaded = null;
        }
        if (world != null) loose.Reads(world, now);
        if (arrived != null) things.Hears(arrived);
        arrived = null;
        foreach (var (who, said) in asksCame) things.Hears(who, said, now);
        asksCame.Clear();
        loose.Takes();
        Crew();
        if (loose.InTheMouth(world, out var dog)) crew.Add(dog);
        things.Step(now, crew, ground);
        if (Me is { } me) Own(me, now);
        mast?.Step(now, crew);
        if (world != null)
        {
            loose.Shows(world, now);
            for (int i = 0; mast != null && i < mast.nuts.Count; i++)
                if (mast.Fallen(i) is { } nut) world.DropAt(world.MakeNew(LooseKind.Coconut, nut, Quaternion.identity), nut, Quaternion.identity, Vector3.down);
            does.Step(world, now, GameClock.Step);
            does.Rests(world, crew, now);
        }
        seen.Shows(now);
        Sends();
        Heard();
        drawn.Shows(now, coal, mast, Me is { } own ? Mine(own) : default);
    }

    void Own(ILandCrew s, double now)
    {
        var body = Mine(s);
        var look = Camera.main != null && !Settings.ThirdPerson ? Camera.main.transform.forward : Quaternion.Euler(0f, s.Yaw, 0f) * Vector3.forward;
        if (aimed != null && s.LooseAt == aimed) s.LooseAt = null;
        bool reaches = LandCrew.Things != null && LandCrew.Things.Reached != null;
        bool elsewhere = !reaches && !Coming(body.chest, now) && (s.LooseAt != null || s.LookedAt != null) || s.Carrying != 0;
        bool Free(int h) => full[h] || carries || !elsewhere && !s.Holds(h) && !s.Laden[h];
        var going = stoodAt is { } stood && GameClock.Step > 0f ? Vector3.ClampMagnitude((s.transform.position - stood) / GameClock.Step, RunsAt) : Vector3.zero;
        stoodAt = s.transform.position;
        hands.Step(things, new HandsSeen
        {
            left = s.Down(0), right = s.Down(1), freeLeft = Free(0), freeRight = Free(1), eyes = EyesOf(s), look = look, body = body,
            at = s.Shock.HandsOpen ? HandsAre.Helpless : s.Aboard || s.Hanging || s.Diving || s.Lies ? HandsAre.Aboard : s.Swimming ? HandsAre.Swimming : HandsAre.Afoot, going = going,
        }, now);
        coal?.Step(now, GameClock.Step, body, Quaternion.Euler(0f, s.Yaw, 0f) * Vector3.forward);
        does.Slips(body, Quaternion.Euler(0f, s.Yaw, 0f) * Vector3.forward, now);
        aimed = !elsewhere && !reaches && hands.Aims is { } aim ? aim.thing.EndAt(aim.end, now) : null;
        if (aimed != null) s.LooseAt = aimed;
        bool holdsMast = mast != null && mast.mast.EndOf(things.Me) >= 0;
        Carries(holdsMast);
        for (int h = 0; h < 2; h++) Full(h, !holdsMast && things.In(things.Me, h) is { } had && !LooseWays.Is(had));
        if (mast == null || !mast.Hits(EyesOf(s))) return;
        s.Shock.Knock(MastByTwo.DownFor);
        Debug.Log("BETWEEN a nut came down on this head");
    }

    bool Coming(Vector3 chest, double now)
    {
        foreach (var x in things.things)
            if (x.flies && x.by != things.Me && (x.EndAt(0, now) - chest).sqrMagnitude < ComesWithin * ComesWithin) return true;
        return false;
    }

    void Full(int hand, bool now)
    {
        if (full[hand] == now) return;
        full[hand] = now;
        CarriedElse.Now.Fills(hand, now);
    }

    void Carries(bool now)
    {
        if (now) CarriedElse.Now.Carries(true, WalksAt * mast.Pace);
        if (carries == now) return;
        carries = now;
        CarriedElse.Now.Steps = now ? Walks : null;
        if (!now) CarriedElse.Now.Carries(false, 0f);
    }

    Vector3 Walks(Vector3 step, float dt)
    {
        if (Me is not { } s || mast.mast.EndOf(things.Me) is not (>= 0 and var end)) return step;
        var other = mast.mast.grips[1 - end];
        return mast.Walks(step, Mine(s), other.Held && Of(other.who) is { } friend ? friend.Palm(other.hand) : null, dt);
    }

    void Sends()
    {
        if (!Shared.Together) return;
        if (!things.Keeps)
        {
            if (things.Unanswered == asked && !GameClock.Reached(nextAsk)) return;
            asked = things.Unanswered;
            if (things.Asked() is not { } asks) return;
            nextAsk = GameClock.Next(AsksAgain);
            Shared.Send.Between(asks);
            return;
        }
        if (things.Changes == sent && !GameClock.Reached(nextTell)) return;
        sent = things.Changes;
        bool stirs = things.Stirs();
        nextTell = GameClock.Next(TellsOften);
        if (!stirs && !GameClock.Reached(nextPage)) return;
        nextPage = GameClock.Next(TellsSeldom);
        Shared.Send.Between(things.Told());
    }

    void Heard()
    {
        if (coal != null)
        {
            bool home = coal.InTheFire;
            if (home && !wasHome) Sounds.Once("Fire: hiss", drawn.CoalSeen, 0.7f, 1.3f, 2f, HeardTo);
            if (coal.Burnt != burnt) Sounds.Once("Fire: hiss", drawn.CoalSeen, 0.4f, 1.8f, 2f, HeardTo);
            if (coal.Lit != wasLit) Debug.Log($"BETWEEN the beacon {(coal.Lit ? "burns" : "is cold")}");
            (wasHome, burnt, wasLit) = (home, coal.Burnt, coal.Lit);
        }
        if (mast == null) return;
        if (mast.Stepped && !wasStepped) Sounds.Once("Peg: knock", mast.mast.Middle, 0.9f, 0.7f, 2f, HeardTo);
        wasStepped = mast.Stepped;
        for (int i = 0; i < mast.palms.Count; i++)
            if (drawn.Begins(i, mast.Shaking(i, GameClock.Now) != 0f)) Sounds.Once("Pole: strike", mast.palms[i] + Vector3.up, 0.8f, 0.8f, 2f, HeardTo);
    }

    CarriedElse.Grip? Grip(int who, int hand)
    {
        if (who < 0) who = Shared.Me;
        if (drawn == null || things.In(who, hand) is not { } x || LooseWays.Is(x)) return null;
        var body = who == Shared.Me && Me is { } s ? (hands: Mine(s), yaw: s.Yaw) : Friend(who);
        if (body is not { } b) return null;
        if (x.kind.Ends == 1) return new CarriedElse.Grip(b.hands.Palm(hand) + (coal != null && x == coal.coal ? coal.Trembles(who, hand, GameClock.Now) : Vector3.zero), Quaternion.Euler(0f, b.yaw, 0f) * Vector3.right, x.kind.lies * 0.7f);
        var (on, along) = HandsAt.On(x, x.EndOf(who), hand, b.yaw);
        return new CarriedElse.Grip(on, along, MastByTwo.Thick);
    }

    static (HandsOfOne hands, float yaw)? Friend(int who)
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && c.Who == who) return (HandsAt.Of(who, c.Eyes, c.LookYaw), c.LookYaw);
        return null;
    }
}
