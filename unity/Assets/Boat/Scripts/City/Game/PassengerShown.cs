using System.Collections.Generic;
using UnityEngine;

// Those who sail along, drawn wherever they are when they are not at home (-somebody-comes; PassengerAlive, PassengerInPlay), as the villages' people are, with the home village's files of bodies and moves (VillagePeople.Like). What they say goes out from their mouth and is written beside it for whoever is near enough to read it; something of the one friend said to the other only that one can read. Whoever waits for them says their line from where they are, and lifts them, takes them by the arms or looks at them while they meet; what is said at home of a shore comes from whoever is home again.
public sealed class PassengerShown : VillagePeople
{
    public const float ReadsTo = 24f, CalledTo = 130f, Late = 20f, LooksFor = 14f, KeepsUp = 3.2f, ShufflesAt = 0.7f, SungSoftly = 0.5f;

    static readonly string[] alsoDoes = { "along a line, going", "wading, going", "asleep on the knees, knees up", "holding on, knees up", "holding on, on the ground", "pointing out to sea, standing", "pointing out to sea, on the ground", "a hand on the rudder, on a seat", "a bundle held, standing", "carrying a bundle, going", "swimming, standing", "holding her side, standing", "hauled in, standing", "holding each other by the arms, standing", "swung round, standing", "handing over, standing", "hands given, standing", "pulling a stalk, on the heels", "down the side, going", "arms round the knees, knees up", "asleep leaning back, on the ground", "a hand in the water, on the ground", "at the rail, standing", "holding on, standing", "hands on the knees, on a seat" };

    readonly List<TalkShown.Spoken> words = new();
    readonly List<(TalkShown.Spoken, float)> read = new();
    readonly Vector3?[] mouths = new Vector3?[PassengerWords.Many], stood = new Vector3?[PassengerWords.Many];
    readonly Vector3?[] onHer = new Vector3?[PassengerWords.Many];
    double sung;
    float sungFrom;
    PassengerInPlay now;
    PassengerAlive alive;
    WordsShown letters;
    readonly FetchedShown brings = new();
    int heard;

    static float Clock => GameClock.RealFrameTime;

    public static PassengerShown Begin(PassengerInPlay now)
    {
        foreach (var bodies in FindObjectsByType<VillagePeople>(FindObjectsSortMode.None))
        {
            if (bodies.GetType() != typeof(VillagePeople)) continue;
            var go = new GameObject("Somebody along, drawn");
            go.SetActive(false);
            var shown = go.AddComponent<PassengerShown>();
            shown.now = now;
            shown.Like(bodies);
            go.SetActive(true);
            return shown;
        }
        return null;
    }

    protected override bool Weathers => false;
    protected override bool Wanted => now != null && base.Wanted;
    protected override bool Talks => false;
    protected override bool Away => false;
    protected override bool IsHome => false;
    protected override bool KeepsAnimals => false;
    protected override bool GetsWet => true;

    protected override IEnumerable<PersonAct> Acts
    {
        get
        {
            var all = new List<PersonAct>(PersonActs.All);
            foreach (string a in alsoDoes) all.Add(PersonActs.Of(a));
            return all;
        }
    }

    protected override LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due) => new PassengerAlive(people, frames, world);

    protected override void Before(LiveVillage village, float t)
    {
        if (now == null) return;
        if (alive == null) System.Threading.Tasks.Task.Run(PassengerDecks.Prepare);
        if (alive == null) heard = now.Told.next;
        alive = (PassengerAlive)village;
        if (now.scene.raft.there) alive.sway.Step(now.scene.raft.turn, GameClock.Step);
        brings.Shows(now.Told, now.Boards, now.scene.villages[PassengerShores.Home] as HomeVillageAlive, now.Day, transform);
        letters ??= talkLetters != null ? new WordsShown(talkLetters) : null;
        Hears();
        Sings();
        Written();
    }

    protected override LiveNow Stands(int person, LiveNow n)
    {
        if (now == null || alive == null) return default;
        n = alive.Now(person, now.Told, now.scene, GameClock.World);
        var one = now.Told.all[person];
        PassengersKept.Now.held[person] = alive.Meeting(person, now.Told, now.scene, (float)(GameClock.World - one.since))?.kin;
        if (n.seen && one.at == PassengerIs.Stays && stood[person] is { } was && (was - n.at).magnitude < 3f) n.at = Vector3.MoveTowards(was, n.at, KeepsUp * GameClock.Step);
        stood[person] = n.seen ? n.at : null;
        Shuffles(person, one.at == PassengerIs.Aboard && n.seen, ref n);
        mouths[person] = n.seen ? alive.Mouth(person, n) : null;
        PassengersKept.Now.faces[person] = mouths[person];
        PassengersKept.Now.meets[person] = one.shore != PassengerShores.Told && (one.at == PassengerIs.Stays && GameClock.World - one.since < LooksFor || one.at is PassengerIs.ComesAshore or PassengerIs.IsMet);
        return n;
    }

    void Shuffles(int person, bool aboard, ref LiveNow n)
    {
        if (aboard && !now.Told.railed && onHer[person] is { } was && now.scene.raft.Local(n.at) is var to && (was - to).magnitude < 3f) n.at = now.scene.raft.World(Vector3.MoveTowards(was, to, ShufflesAt * GameClock.Step));
        onHer[person] = aboard ? now.scene.raft.Local(n.at) : null;
    }

    public (Vector3 at, Quaternion turn, LiveNow paddler)? Rides(PassengerCanoe c, LiveVillage village)
    {
        if (alive == null) return null;
        double world = GameClock.World;
        var lies = alive.CanoeAt(c, now.scene, village, world);
        return (c.OutOfSight(world) ? lies.at + Vector3.down * 40f : lies.at, lies.turn, alive.Paddler(c, now.scene, world));
    }

    static bool IsCalled(PassengerSays when) => when is PassengerSays.InTheMorning or PassengerSays.Agreed or PassengerSays.CallsAfter or PassengerSays.SheDrifts;

    static HumMouth Mouth(int who) => HumMouth.Of(5880 + who, false, who == PassengerWords.Keo, who == PassengerWords.NetMender);

    float SungFor => Clock - sungFrom;

    void Sings()
    {
        if (now.Told.does != PassengerDoes.Sings) sungFrom = Clock;
        int who = now.Told.Along, part = who >= 0 && now.Told.all[who].at == PassengerIs.Aboard && now.Told.does == PassengerDoes.Sings ? Mathf.FloorToInt(SungFor / PassengerVoyage.SingsALine) : -1;
        double key = part is 0 or 1 ? now.Told.doesSince + part * 0.5 : 0.0;
        if (key == sung) return;
        sung = key;
        if (part is not (0 or 1)) return;
        SungHere.Sings(new SungLine { line = FireSong.Villages, how = part == 0 ? SungAs.Alone : SungAs.Hummed, mouth = Mouth(who), old = who == PassengerWords.NetMender, child = who == PassengerWords.Keo, loud = SungSoftly }, () => mouths[who] ?? Vector3.down * 1000f, SungFor - part * PassengerVoyage.SingsALine);
    }

    public (Vector3 left, Vector3 right, Vector3 inboard, float share)? HaulingHands(double world) => alive?.HaulingHands(now.Told, now.scene, world);

    protected override void MouthIs(int person, Vector3 at) => mouths[person] = at;

    static bool OfTheOther(PassengerSays when) => when is PassengerSays.Other or PassengerSays.OtherRowed or PassengerSays.OtherSteered or PassengerSays.OtherSwam or PassengerSays.OtherSat;

    void Hears()
    {
        var told = now.Told;
        if (told.next < heard) heard = 0;
        foreach (var s in told.said)
        {
            if (s.number <= heard || GameClock.World - s.at > Late || PassengerWords.Named(s.line) is not { } line) continue;
            bool theirs = line.when is PassengerSays.Met or PassengerSays.MetAgain or PassengerSays.MetGlad or PassengerSays.MetNot;
            int shore = theirs ? told.all[line.who].shore : PassengerTold.OwnShore(line.who), person = theirs ? PassengersKept.MeetsThem(line.who, shore) : PassengersKept.IndexOf(line.who), speaker = theirs ? PassengerWords.Many + line.who : line.who;
            var who = theirs && now.scene.villages[shore]?.Folk is { } folk ? folk.people[person] : new Person { town = new TalkTown { seed = PassengerInPlay.Isles.seed, place = 5880, voice = PassengerWords.Names[line.who] }, index = person, name = PassengerWords.Names[line.who], age = line.who switch { PassengerWords.Keo => AgeBand.Child, PassengerWords.NetMender => AgeBand.Old, _ => AgeBand.Grown } };
            var said = new TalkLine { kind = TalkKind.Own, who = who, moment = 5880 + s.number, words = line.words };
            var beats = Murmur.Said(said);
            words.RemoveAll(w => w.person == speaker);
            words.Add(new TalkShown.Spoken { person = speaker, to = s.to, line = said, beats = beats, mouth = TalkHum.Mouthed(beats), from = Clock, seconds = Murmur.Seconds(beats), read = !OfTheOther(line.when) || s.to == Shared.Me, called = IsCalled(line.when) });
            Hums.Said(TalkHum.Of(said, theirs ? HumMouth.Of(5880 + person, false, false, shore == PassengerShores.Near) : Mouth(line.who)), () => MouthOf(speaker) ?? Vector3.down * 1000f);
        }
        heard = Mathf.Max(heard, told.next);
    }

    Vector3? MouthOf(int speaker)
    {
        if (speaker < PassengerWords.Many && mouths[speaker] is { } own) return own;
        bool theirs = speaker >= PassengerWords.Many;
        int who = theirs ? speaker - PassengerWords.Many : speaker, shore = now.Told.all[who].shore, person = theirs ? PassengersKept.MeetsThem(who, shore) : PassengersKept.IndexOf(who);
        if (shore == PassengerShores.Told || now.scene.villages[shore] is not { } village) return null;
        var one = village.life.people[person];
        var n = village.life.Now(one, now.scene.t[shore]);
        return n.seen ? village.life.Middle(one, n) : null;
    }

    void Written()
    {
        float at = Clock;
        words.RemoveAll(w => at > w.from + WordsLaid.Lasts(w.line.words, w.seconds) + 1f);
        var eye = Camera.main;
        if (letters == null || eye == null) return;
        read.Clear();
        foreach (var w in words)
            if (w.read && MouthOf(w.person) is { } mouth && (mouth - eye.transform.position).magnitude < (w.called ? CalledTo : ReadsTo) && TalkShown.StillRead(w, at, false) is > 0f and var shown) read.Add((w, shown));
        letters.Draw(read, at, MouthOf, eye.transform.position, eye.transform.forward);
    }

    protected override float? Voice(int person, float t)
    {
        foreach (var w in words)
            if (w.person == person && Clock < w.from + w.seconds) return MurmurVoice.Loud(w.mouth, Clock - w.from);
        if (now != null && person == now.Told.Along && now.Told.does == PassengerDoes.Sings && SungFor < PassengerVoyage.SingsALine) return FireSong.Mouth(FireSong.Villages, SungFor - FireSong.Breath);
        return null;
    }

    protected override void Gone()
    {
        letters?.Dispose();
        brings.Gone();
    }
}
