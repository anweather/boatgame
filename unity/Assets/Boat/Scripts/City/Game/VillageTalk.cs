using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A village's people talking in the sailing world (#1567, #1724, behind -talk; VillageTalking, WordsShown), one of these for each village whose people are about, home's and the second one's alike: the machine that decides asks a few times a second who a raised hand is meant for and what they say, and sends only that, with which village it is of; every machine shows its own village's from there: who stops and turns, the murmur from their mouth, and the words for its own player alone. An open talk is told again every few seconds, so whoever joins late sees it too. That machine keeps the one book of what was said (SpokenBook, in the save through KeptText.Words) and tells it what this village can see of the crew (CrewWatched): that they were gone two days, that the raft came in with no mast, that the ship is afloat; what came to one of them or went from them (VillageHands.Came); the great storm over home, seen from the other village's beach; what it still lacks for a canoe (CrewLacks, home's alone to say), which the first of them to meet a crew that has never talked says, their own hand raised first; the rest of what they could speak of the game does not say yet. Somebody may speak up to a player unasked (VillageHands.SpeaksUp: a stall's keeper at what is laid before them, whoever comes down to meet a boat), which is as if that player had raised a hand to them, and whoever knows more of the crew adds it (Also: the trade says a fish was sold). What somebody asks from their own hand they say here and hold out (VillageHands, #1567); the board's asks are the board's.
public sealed class VillageTalk
{
    public const string Flag = "-talk";
    public const float StepsEvery = 0.2f, SignEvery = 10f, TellsEvery = 3f, Moored = 300f;

    public static System.Func<CrewSeen, CrewSeen> Also;

    public readonly TalkShown shown;
    public readonly VillageHands hands;
    readonly LiveVillage alive;
    readonly VillageTalking talking;
    readonly TalkRound round;
    readonly WordsShown words;
    readonly int seed;
    static SpokenBook Book => SpokenKept.Book;
    readonly List<Hearer> hearers = new();
    readonly Queue<TalkSent> arrived = new();
    readonly Dictionary<int, Vector3> mouths = new();
    Task<TalkSign> reading;
    readonly HandFirst first = CommandLine.Has(HandFirst.Flag) ? new HandFirst() : null;
    readonly List<Vector2> places = new();
    readonly List<bool> free = new();
    float next, nextSign, nextTell, seconds;
    bool decided;

    bool AtHome => alive.Number == LiveVillage.HomeNumber;

    public VillageTalk(LiveVillage alive, PersonActing acting, Material letters, int seed)
    {
        this.alive = alive;
        this.seed = seed;
        hands = VillageHands.Of(alive.Number);
        talking = new VillageTalking(alive, acting, Book, who => hands.Asked?.Invoke(who));
        shown = talking.shown;
        round = talking.round;
        hands.Folk = alive.Folk;
        hands.Stands = person => talking.HandOf(person, seconds);
        SpokenKept.IsSaved();
        words = new WordsShown(letters);
        Shared.TalkSaid += Arrived;
    }

    public void Dispose()
    {
        Shared.TalkSaid -= Arrived;
        if (Shared.Keeper && Shared.Together)
            foreach (var s in talking.Open) Send(new TalkSent(s.person, s.to, TalkSent.Ends, TalkSent.AtOnce, false, GameClock.World));
        Hums.TalksTo(this, false);
        hands.Forgotten(alive.Folk);
        words.Dispose();
    }

    public bool NeverTalked => round.NeverTalked;

    public int NearestTo(Vector3 at, float within)
    {
        int who = -1;
        foreach (var h in hearers)
        {
            float far = (h.at - new Vector2(at.x, at.z)).magnitude;
            if (far >= within) continue;
            (within, who) = (far, h.id);
        }
        return who;
    }

    public void NobodysHands() => hands.Out.Clear();

    public void HandIs(int person, VillagerShown body)
    {
        if (!shown.Offers(person) || body.Now.act == null || VillageLife.Does(body.Now.act) != TalkShown.HoldingOut || body.Now.share < 0.6f) return;
        var (at, up, ahead) = body.Palm;
        hands.Out[person] = new VillageHands.Palm(at, up, ahead, shown.Pays(person));
    }

    void Arrived((int village, int person, int to, int kind, int about, bool read) s, double at)
    {
        if (s.village == alive.Number) arrived.Enqueue(new TalkSent(s.person, s.to, s.kind, s.about, s.read, at));
    }

    public void Step(float t, Vector3 eyes, Vector3 looks)
    {
        double now = GameClock.World;
        seconds = t;
        if (!Shared.Keeper && decided) talking.DecidesNoMore(t);
        decided = Shared.Keeper;
        looksNow = looks;
        if (Shared.Keeper && GameClock.Reached(next))
        {
            next = GameClock.Next(StepsEvery);
            Decide(now, t, looks);
        }
        if (first != null && !first.Met && !(Shared.Keeper && !round.NeverTalked)) First(t);
        while (arrived.Count > 0) Hear(arrived.Dequeue(), now, t);
        Hums.TalksTo(this, talking.TalksWith(Shared.Me) >= 0);
        foreach (var v in shown.Begun()) Hummed(v, t);
        if (!shown.AnybodySpeaks && words.Standing == 0) return;
        eyesNow = eyes;
        words.Draw(shown.Words(Shared.Me, t, overhears ??= who => mouths.TryGetValue(who, out var says) && (says - eyesNow).magnitude < OverhearsAt), t, mouthNow ??= who => mouths.TryGetValue(who, out var at) ? at : (Vector3?)null, eyes, looks);
    }

    public const float OverhearsAt = 9f;

    Vector3 eyesNow;
    System.Func<int, bool> overhears;
    System.Func<int, Vector3?> mouthNow;

    void Hummed(TalkShown.Voiced v, float t)
    {
        int who = v.person;
        Hums.Said(v.hum, () => mouths.TryGetValue(who, out var at) ? at : MouthOf(alive.life.Now(alive.life.people[who], t), who), t - v.from);
    }

    public LiveNow Now(int person, float t, Vector3 eyes)
    {
        int to = shown.SpeaksTo(person, t);
        var n = shown.Now(person, t, to >= KnownHere.Neighbour ? mouths.TryGetValue(to - KnownHere.Neighbour, out var beside) ? beside : (Vector3?)null : to >= 0 ? EyesOf(to, eyes) : null, GameClock.Step);
        if (first != null && first.Holds == person && to < 0 && n.seen) shown.HoldsAHandUp(ref n, eyes);
        if (n.seen) mouths[person] = MouthOf(n, person);
        else mouths.Remove(person);
        return n;
    }

    void First(float t)
    {
        var me = Crews.Here;
        if (me == null) return;
        places.Clear();
        free.Clear();
        bool up = me.HandRaised || me.HandHeldOut, raised = !ToWhoAsks(Shared.Me, up, me.transform.position, looksNow) && up;
        int by = -1;
        for (int i = 0; i < alive.life.people.Count && by < 0; i++)
            if (shown.SpeaksTo(i, t) == Shared.Me) by = i;
        if (first.Spoken(by, raised)) return;
        foreach (var p in alive.life.people)
        {
            var n = alive.life.Now(p, t);
            places.Add(new Vector2(n.at.x, n.at.z));
            free.Add(n.seen && !n.walks && n.act.posture == Posture.Stand && !shown.Talks(places.Count - 1) && !TalkShown.KeepsAt(n.act));
        }
        var feet = me.transform.position;
        int answered = first.Step(places, free, new Vector2(feet.x, feet.z), raised);
        if (first.Met && Shared.Keeper) hands.SpeaksUp(answered, Shared.Me);
    }

    public const float AsideWithin = 14f;

    public void Aside(int person, string words, float t, Vector3 eyes)
    {
        var n = alive.life.Now(alive.life.people[person], t);
        if (n.seen && (n.at - eyes).magnitude < AsideWithin) shown.Aside(person, words, t, Shared.Me);
    }

    public void MouthIs(int person, Vector3 at) => mouths[person] = at;

    Vector3 MouthOf(LiveNow n, int person) => alive.life.Middle(alive.life.people[person], n);

    static Vector3? EyesOf(int player, Vector3 mine)
    {
        if (player == Shared.Me) return mine;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && c.Who == player) return c.Eyes;
        return null;
    }

    void Hear(TalkSent s, double now, float t)
    {
        talking.Hear(s, now, t);
        if (!Shared.Keeper || s.kind != (int)TalkKind.WayFar) return;
        var town = alive.Folk.town;
        if (s.about >= 0 && s.about < town.neighbours.Count) PlacesTold.Named?.Invoke(World.Of(town.centre + town.neighbours[s.about].offset), town.neighbours[s.about].name);
    }

    void Decide(double now, float t, Vector3 looks)
    {
        SpokenKept.TakeLoaded();
        if (arrived.Count == 0) talking.LetsGoOfTheUndecided(t);
        Hearers(looks);
        talking.Sees(Seen(t), now);
        while (hands.Came.Count > 0)
        {
            var (person, deed) = hands.Came.Dequeue();
            talking.ComesTo(person, deed, now);
        }
        if (AtHome)
        {
            round.lacks = Lacks();
            Stormed(now, round.WhenAt(now).evening);
        }
        else if (StormOverHome.On) talking.SeesTheStormOverHome(Pace.Settings, now);
        if (AtHome && LastBoatKept.Now.said.TellsOf(round.WhenAt(now).evening)) Book.DoneFirst(CrewWatched.LastBoat, round.WhenAt(now).evening);
        if (LidLamps.On && alive.Number == LiveVillage.NearNumber) Book.DoneFirst(CrewWatched.Lids, round.WhenAt(now).evening);
        if (hearers.Count == 0 && talking.Open.Count == 0) return;
        var centre = World.Of(alive.middle);
        if (GameClock.Reached(nextSign))
        {
            nextSign = GameClock.Next(SignEvery);
            var pace = Pace.Settings;
            float shift = SkyInScene.Handed.HourShift;
            reading = Task.Run(() => TalkTowns.SignAt(seed, centre, now, round.settings, pace, shift));
        }
        if (reading is { IsCompletedSuccessfully: true })
        {
            round.sign = reading.Result;
            reading = null;
        }
        while (hands.Told.Count > 0)
        {
            var (person, to, kind) = hands.Told.Dequeue();
            round.Tells(person, to, kind);
        }
        while (hands.OfTheBoard.Count > 0)
        {
            var (to, kind, place) = hands.OfTheBoard.Dequeue();
            round.SaysOfTheBoard(to, kind, place, now);
        }
        foreach (var s in talking.Decide(now, t, hearers))
        {
            arrived.Enqueue(s);
            if (Shared.Together) Send(s);
        }
        if (talking.Open.Count == 0 || !Shared.Together || !GameClock.Reached(nextTell)) return;
        nextTell = GameClock.Next(TellsEvery);
        foreach (var s in talking.Open) Send(s);
    }

    static void Stormed(double now, int evening)
    {
        if (VillagePeople.Storm?.Invoke() is not { } storm)
        {
            if (!RuiningStorm.Begun(Pace.Settings)) return;
            if (StormOverHome.On && RuiningStorm.SignAt(RuinSign.Swell, Pace.Settings, now) > 0.5f) Book.DoneFirst(CrewWatched.Swell, evening);
            return;
        }
        float since = RuiningStorm.Since(Pace.Settings, now);
        if (since > storm.LeavesFrom) Book.DoneFirst(CrewWatched.Ruin, evening);
        else if (RuiningStorm.SignAt(RuinSign.Swell, Pace.Settings, now) > 0.5f) Book.DoneFirst(CrewWatched.Swell, evening);
    }

    CrewSeen Seen(float t)
    {
        var raft = CityBoats.Raft;
        bool anyHome = hearers.Count > 0, raftHome = raft != null && (AtHome || !raft.Stowed) && Here(raft.transform.position), whole = raft != null && !raft.Rig.NeedsAMast;
        var seen = new CrewSeen
        {
            anyHome = anyHome,
            hasABoat = true,
            noMast = !AtHome && raftHome && !whole,
            hasASail = anyHome ? whole || !raftHome : whole && !raftHome,
            shipAfloat = OwnRafts.TheShip is { Stowed: false },
            sailsWithNoArrow = OwnRafts.TheShip is { Stowed: false } && CommandLine.Has("-no-arrow-at-sea"),
        };
        alive.Tells(t, ref seen);
        seen = CrewToldAtHome.Also(seen, CrewBook.Here, OwnRafts.TheStory, SongInPlay.Instance != null ? SongInPlay.Instance.Told?.story : null, (int)TalkSettings.Default.Day(GameClock.World, World.HomeCentre));
        return Also != null ? Also(seen) : seen;
    }

    static CrewLacks Lacks()
    {
        var yard = CanoeYard.Instance;
        var forACanoe = yard == null ? CrewLacks.Nothing : yard.LogsIn < CanoeBuild.Logs ? CrewLacks.Wood : yard.LumpsIn < CanoeBuild.Lumps ? CrewLacks.Resin : CrewLacks.Nothing;
        if (!FirstHour.On) return forACanoe;
        var raft = CityBoats.Raft;
        return FirstHour.AtTheDock(raft != null && raft.Rig.NeedsAMast, forACanoe, yard != null && yard.LogsIn > 0);
    }

    bool Here(Vector3 at) => (new Vector2(at.x, at.z) - alive.middle).magnitude <= Moored;

    void Send(TalkSent s) => Shared.Send.Talk(alive.Number, s.person, s.to, s.kind, s.about, s.read, s.at);

    void Hearers(Vector3 looks)
    {
        hearers.Clear();
        var me = Crews.Here;
        if (me != null) Add(Shared.Me, me.transform.position, looks, me.HandRaised, me.HandHeldOut);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) Add(c.Who, c.Feet, Quaternion.Euler(0f, c.LookYaw, 0f) * Vector3.forward, c.HandRaised, c.HandHeldOut);
    }

    const float AtArmsLength = 1.6f;

    static int FoundInHand(Vector3 feet)
    {
        if (KnownHere.Two.Found == null || LooseThings.Instance == null) return 0;
        foreach (var x in LooseThings.Instance.All)
            if (x != null && x.IsFound && x.State == LooseState.Held && (new Vector2(x.transform.position.x, x.transform.position.z) - new Vector2(feet.x, feet.z)).magnitude < AtArmsLength) return (int)FoundThings.FindOf(x.Kind);
        return 0;
    }

    static bool ToWhoAsks(int id, bool up, Vector3 feet, Vector3 looks) => PassengersKept.Now.on && PassengersKept.Now.hands.For(id, up, new Vector2(feet.x, feet.z), Mathf.Atan2(looks.x, looks.z) * Mathf.Rad2Deg);

    Vector3 looksNow;

    void Add(int id, Vector3 feet, Vector3 looks, bool raised, bool heldOut)
    {
        var at = new Vector2(feet.x, feet.z);
        if (ToWhoAsks(id, raised || heldOut, feet, looks)) (raised, heldOut) = (false, false);
        if (!talking.Hears(id, at)) return;
        int called = hands.CalledBy(id);
        hearers.Add(new Hearer { id = id, at = at, facing = new Vector2(looks.x, looks.z).normalized, waving = raised || called >= 0, called = called, handOut = heldOut, holds = AtHome ? FoundInHand(feet) : 0 });
    }
}
