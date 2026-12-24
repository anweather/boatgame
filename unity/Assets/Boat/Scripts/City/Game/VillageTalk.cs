using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// A village's people talking in the sailing world (#1567, behind -talk: home's, and the same people at their new home once all of them have come, #1631; TalkRound, TalkShown, WordsShown): the machine that decides asks a few times a second who a raised hand is meant for and what they say, and sends only that; every machine shows it from there: who stops and turns, the murmur from their mouth, and the words for its own player alone. An open talk is told again every few seconds, so whoever joins late sees it too. That machine keeps the book of what was said (SpokenBook, in the save through WordsKept) and tells it what the village can see of the crew (CrewWatched): that they were gone two days, that the raft came home with no mast, that the ship is afloat; what it still lacks for a canoe (CrewLacks), which the first of them to meet a crew that has never talked says, their own hand raised first; the rest of what they could speak of the game does not say yet. Somebody may speak up to a player unasked (SpeaksUp: the stall's keeper at what is laid before him), which is as if that player had raised a hand to them, and whoever knows more of the crew adds it (Also: the trade says a fish was sold). What somebody asks from their own hand they say here and hold out (VillageHands, #1567); the board's asks are the board's.
public sealed class VillageTalk
{
    public const string Flag = "-talk";
    public const float StepsEvery = 0.2f, SignEvery = 10f, TellsEvery = 3f, Reaches = 110f, Moored = 300f, CallsFor = 0.7f;

    public static System.Func<CrewSeen, CrewSeen> Also;
    static readonly Dictionary<int, (int person, double until)> calls = new();

    public static void SpeaksUp(int person, int to) => calls[to] = (person, GameClock.World + CallsFor);

    public readonly TalkShown shown;
    readonly LiveVillage alive;
    readonly TalkRound round;
    readonly WordsShown words;
    readonly int seed;
    static SpokenBook Book = new();
    readonly TalkStand[] stands;
    readonly List<Hearer> hearers = new();
    readonly Queue<TalkSent> arrived = new();
    readonly Dictionary<int, TalkSent> open = new();
    readonly Dictionary<int, Vector3> mouths = new();
    Task<TalkSign> reading;
    readonly HandFirst first = CommandLine.Has(HandFirst.Flag) ? new HandFirst() : null;
    readonly List<Vector2> places = new();
    readonly List<bool> free = new();
    float next, nextSign, nextTell, seconds;

    public VillageTalk(LiveVillage alive, PersonActing acting, Material letters, int seed)
    {
        this.alive = alive;
        this.seed = seed;
        shown = new TalkShown(alive, acting);
        round = new TalkRound(alive.Folk) { book = Book, asked = who => VillageHands.Asked?.Invoke(who) };
        shown.Asked = round.asked;
        VillageHands.Folk = alive.Folk;
        VillageHands.Stands = Stands;
        WordsKept.Text = () => Book.Text();
        stands = new TalkStand[alive.life.people.Count];
        words = new WordsShown(letters);
        Shared.TalkSaid += Arrived;
    }

    public void Dispose()
    {
        Shared.TalkSaid -= Arrived;
        Hums.TalkedTo = false;
        VillageHands.Forgotten();
        words.Dispose();
    }

    Vector3? Stands(int person)
    {
        if (person < 0 || person >= stands.Length) return null;
        var n = shown.Now(person, seconds, null);
        if (!n.seen || TalkShown.MoodOf(n, false, false) is TalkMood.Asleep or TalkMood.Away) return null;
        return n.at + Vector3.up * VillageHands.HandUp + Quaternion.Euler(0f, n.turn, 0f) * Vector3.forward * VillageHands.HandAhead;
    }

    public void NobodysHands() => VillageHands.Out.Clear();

    public void HandIs(int person, VillagerShown body)
    {
        if (!shown.Offers(person) || body.Now.act == null || VillageLife.Does(body.Now.act) != TalkShown.HoldingOut || body.Now.share < 0.6f) return;
        var (at, up, ahead) = body.Palm;
        VillageHands.Out[person] = new VillageHands.Palm(at, up, ahead, shown.Pays(person));
    }

    void Arrived((int person, int to, int kind, int about, bool read) s, double at) => arrived.Enqueue(new TalkSent(s.person, s.to, s.kind, s.about, s.read, at));

    public void Step(float t, Vector3 eyes, Vector3 looks)
    {
        double now = GameClock.World;
        seconds = t;
        if (Shared.Keeper && GameClock.Reached(next))
        {
            next = GameClock.Next(StepsEvery);
            Decide(now, t, looks);
        }
        if (first != null && !first.Met) First(t);
        while (arrived.Count > 0) Hear(arrived.Dequeue(), now, t);
        bool toMe = false;
        for (int i = 0; i < stands.Length && !toMe; i++) toMe = shown.Talks(i) && shown.TalksTo(i) == Shared.Me;
        Hums.TalkedTo = toMe;
        foreach (var v in shown.Begun())
        {
            int who = v.person;
            Hums.Said(v.hum, () => mouths.TryGetValue(who, out var at) ? at : MouthOf(alive.life.Now(alive.life.people[who], t), who), t - v.from);
        }
        words.Draw(shown.Words(Shared.Me, t, who => mouths.TryGetValue(who, out var says) && (says - eyes).magnitude < OverhearsAt), t, who => mouths.TryGetValue(who, out var at) ? at : (Vector3?)null, eyes, looks);
    }

    public const float OverhearsAt = 9f;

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
        bool raised = me.HandRaised || me.HandHeldOut;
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
        if (first.Met && Shared.Keeper) SpeaksUp(answered, Shared.Me);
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
        float when = t - (float)System.Math.Max(0.0, System.Math.Min(now - s.at, 30.0));
        shown.Heard(s, when, round.settings);
        if (!Shared.Keeper || s.kind != (int)TalkKind.WayFar) return;
        var town = alive.Folk.town;
        if (s.about >= 0 && s.about < town.neighbours.Count) PlacesTold.Named?.Invoke(World.Of(town.centre + town.neighbours[s.about].offset), town.neighbours[s.about].name);
    }

    void Decide(double now, float t, Vector3 looks)
    {
        if (WordsKept.Loaded != null)
        {
            var read = Book.Take(WordsKept.Loaded);
            WordsKept.Loaded = null;
            if (read is SpokenBook.ReadAs.Newer or SpokenBook.ReadAs.WillNotRead) Debug.Log($"SAVE what was said would not read ({read}): forgotten");
        }
        Hearers(looks);
        bool old = alive is HomeVillageAlive;
        round.lacks = old ? Lacks() : CrewLacks.Nothing;
        CrewWatched.Step(Book, Seen(t), round.WhenAt(now).evening);
        if (old) Stormed(now, round.WhenAt(now).evening);
        if (hearers.Count == 0 && open.Count == 0) return;
        var centre = World.Of(alive.middle);
        if (GameClock.Reached(nextSign))
        {
            nextSign = GameClock.Next(SignEvery);
            var pace = Pace.Settings;
            reading = Task.Run(() => TalkTowns.SignAt(seed, centre, now, round.settings, pace));
        }
        if (reading is { IsCompletedSuccessfully: true })
        {
            round.sign = reading.Result;
            reading = null;
        }
        float hour = alive.HourAt(t);
        bool wet = round.sign is TalkSign.Rain or TalkSign.Storm || alive.WetAt(hour);
        for (int i = 0; i < stands.Length; i++)
        {
            var n = shown.Now(i, t, null);
            var p = alive.Folk.people[i];
            var parts = alive.Folk.Day(p, alive.Day).parts;
            int part = parts.FindIndex(x => hour >= x.from && hour < x.to);
            stands[i] = new TalkStand { at = new Vector2(n.at.x, n.at.z), mood = TalkShown.MoodOf(n, p.age == AgeBand.Child, wet), part = part, handsBusy = TalkShown.HandsBusy(n), byFire = n.stay is { Walks: false } && n.stay.post.circle == "fire", reason = part >= 0 && alive.SaysWhy ? alive.Folk.ReasonOf(p, parts[part], alive.Day) : null };
        }
        while (VillageHands.Told.Count > 0)
        {
            var (person, to, kind) = VillageHands.Told.Dequeue();
            round.Tells(person, to, kind);
        }
        foreach (var s in round.Step(now, stands, hearers)) Tell(s);
        if (open.Count == 0 || !Shared.Together || !GameClock.Reached(nextTell)) return;
        nextTell = GameClock.Next(TellsEvery);
        foreach (var s in open.Values) Send(s);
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
        bool anyHome = hearers.Count > 0, raftHome = raft != null && Home(raft.transform.position), whole = raft != null && !raft.Rig.NeedsAMast;
        var seen = new CrewSeen
        {
            anyHome = anyHome,
            hasABoat = true,
            hasASail = anyHome ? whole || !raftHome : whole && !raftHome,
            shipAfloat = CityBoats.Ship is { Stowed: false },
            sailsWithNoArrow = CityBoats.Ship is { Stowed: false } && CommandLine.Has("-no-arrow-at-sea"),
        };
        alive.Tells(t, ref seen);
        seen = CrewToldAtHome.Also(seen, CrewBook.Here, OwnRafts.Instance != null ? OwnRafts.Instance.Story : null, SongInPlay.Instance != null ? SongInPlay.Instance.Told?.story : null, (int)TalkSettings.Default.Day(GameClock.World, World.HomeCentre));
        return Also != null ? Also(seen) : seen;
    }

    static CrewLacks Lacks()
    {
        var yard = CanoeYard.Instance;
        return yard == null ? CrewLacks.Nothing : yard.LogsIn < CanoeBuild.Logs ? CrewLacks.Wood : yard.LumpsIn < CanoeBuild.Lumps ? CrewLacks.Resin : CrewLacks.Nothing;
    }

    bool Home(Vector3 at) => (new Vector2(at.x, at.z) - alive.middle).magnitude <= Moored;

    void Tell(TalkSent s)
    {
        if (s.kind == TalkSent.Opens) open[s.person] = s;
        if (s.kind == TalkSent.Ends) open.Remove(s.person);
        arrived.Enqueue(s);
        if (Shared.Together) Send(s);
    }

    static void Send(TalkSent s) => Shared.Send.Talk(s.person, s.to, s.kind, s.about, s.read, s.at);

    void Hearers(Vector3 looks)
    {
        hearers.Clear();
        var me = Crews.Here;
        if (me != null) Add(Shared.Me, me.transform.position, looks, me.HandRaised, me.HandHeldOut);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) Add(c.Who, c.Feet, Quaternion.Euler(0f, c.LookYaw, 0f) * Vector3.forward, c.HandRaised, c.HandHeldOut);
    }

    void Add(int id, Vector3 feet, Vector3 looks, bool raised, bool heldOut)
    {
        var at = new Vector2(feet.x, feet.z);
        bool near = false;
        for (int i = 0; i < stands.Length && !near; i++) near = shown.Talks(i) && shown.TalksTo(i) == id;
        if (!near && (at - alive.middle).magnitude > Reaches) return;
        int called = calls.TryGetValue(id, out var call) && GameClock.World < call.until ? call.person : -1;
        hearers.Add(new Hearer { id = id, at = at, facing = new Vector2(looks.x, looks.z).normalized, waving = raised || called >= 0, called = called, handOut = heldOut });
    }
}
