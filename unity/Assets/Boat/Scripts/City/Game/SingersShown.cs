using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The singers of the old song in the sailing world (behind -song-in-pieces, with -people and the made village; SingersAlive, SongInPlay), drawn as the home village's people are, with their bodies and moves (VillagePeople.Like): on their city's quay (SongQuays), on their bundle by the gangway and on the boat it was carried onto, and at home. Their singing and humming go out from their mouths wherever these are, their words to the player they speak to and to nobody else. The machine that decides lays the bundle out, takes it in, and says what it sees of all this (SongSeen).
public sealed class SingersShown : VillagePeople
{
    public const float Ear = QuayTold.Ear, Raises = 4.5f, HeardWithin = 100f, HumEvery = 52f, HumsWithin = 40f, FloatsAway = 25f, Between = 0.9f, ComesUpFrom = 80f;
    const int VillagePeopleNow = 24;

    static SingersShown instance;

    public sealed class Voiced
    {
        public HumMouth mouth;
        public bool old, child;
    }

    readonly Dictionary<int, Vector3> mouths = new();
    readonly Dictionary<int, Vector2> landedFrom = new();
    readonly Dictionary<int, double> heardAt = new();
    readonly Dictionary<int, long> sungKey = new();
    readonly List<TalkShown.Spoken> words = new();
    Person[] speakers;
    SingersAlive alive;
    WordsShown letters;
    GuestThingsShown things;
    SingerStand stand, asked;
    int quay = SongKeeping.Nowhere, askedAt = SongKeeping.Nowhere, heardPlaces = -1, heardFor;
    readonly SortedDictionary<int, SingerStand> stands = new();
    readonly List<AtTheQuay> crew = new();
    readonly List<Vector3> boats = new();
    float now, hour;
    double fireAt = double.NegativeInfinity;
    int known = -1;
    ILandBoat lastBoat;
    Vector3 lastTop;

    static SongInPlay Song => SongInPlay.Instance;

    public static void Begin()
    {
        if (instance != null) return;
        foreach (var bodies in FindObjectsByType<VillagePeople>(FindObjectsSortMode.None))
        {
            if (bodies.GetType() != typeof(VillagePeople)) continue;
            var go = new GameObject("The singers");
            go.SetActive(false);
            instance = go.AddComponent<SingersShown>();
            instance.Like(bodies);
            instance.talkLetters = bodies.talkLetters;
            go.SetActive(true);
            return;
        }
    }

    protected override bool Weathers => false;

    protected override bool Wanted => SongPieces.InPlay && base.Wanted && Song != null && Song.Cities != null;

    protected override bool Talks => false;

    protected override bool Away => false;
    protected override bool IsHome => false;

    protected override bool GetsWet => AboardInPlay.Instance != null;

    protected override IEnumerable<PersonAct> Acts
    {
        get
        {
            if (AboardInPlay.Instance == null) return null;
            var all = new List<PersonAct>(PersonActs.All);
            foreach (string a in CarriesThem) all.Add(PersonActs.Of(a));
            return all;
        }
    }

    static readonly string[] CarriesThem = { "down the side, going", "along a line, going", "wading, going", "asleep on the knees, knees up", "holding on, knees up" };

    static readonly PersonFrame[] frames = new PersonFrame[CarryPlan.Singers];

    public static PersonFrame[] Frames => instance != null ? frames : null;

    public static int AtHomeNow => instance == null || instance.alive == null || Song?.Told is not { } told ? 0 : Mathf.Min(CarryPlan.Singers, told.story.HomeOn.Count);

    public static List<(int hut, HomeAge age)> Sheltered => instance == null || instance.alive == null || Song?.Told is not { } told ? new List<(int, HomeAge)>() : instance.alive.Sheltered(told.story);

    public static LiveNow StoodHere(int who)
    {
        if (instance == null || instance.alive == null || Song?.Told is not { } told) return default;
        var came = SingersAlive.InOrder(told.story);
        int k = who - CarryPlan.People;
        return k < 0 || k >= came.Count ? default : instance.alive.Now(instance.alive.IndexOf(came[k]), instance.now, GameClock.World, instance.hour, told, null, default, null);
    }

    int Carried(int person, SongTold told)
    {
        if (!VillagePeople.Elsewhere || !alive.AtHome(person, told)) return -1;
        int k = SingersAlive.InOrder(told.story).IndexOf(alive.cities[person].place);
        return k < CarryPlan.Singers ? CarryPlan.People + k : -1;
    }

    LiveNow Aboard(int who, int person)
    {
        var frame = alive.life.people[person].frame;
        frames[who - CarryPlan.People] = frame;
        AboardInPlay.Instance.Alive?.Sings(who - CarryPlan.People, frame);
        return AboardInPlay.Guest(who, NewHomePeople.Shown);
    }

    public static (Vector3 at, CitySinger who, int line)? First()
    {
        if (instance == null || instance.alive == null || Song?.Told is not { } told) return null;
        var came = SingersAlive.InOrder(told.story);
        int i = came.Count == 0 ? -1 : instance.alive.IndexOf(came[0]);
        return i >= 0 && instance.mouths.TryGetValue(i, out var at) ? (at, instance.alive.singers[i], SongPieces.LineOf(told.story.keepers, came[0])) : null;
    }

    protected override LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due) =>
        Made(HomeVillageAlive.Of(IslandPlan.Home(world), people, frames, day, sky, names), world, people, frames, day, sky, ShiftNow);

    static SingersAlive Made(HomeVillageAlive home, int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, float shift) =>
        new(home, Song.Cities, people, frames, world, sky ?? TalkTowns.SkyOf(world, World.Of(home.plan.site.middle), day, TalkSettings.Default, Pace.Settings, shift));

    public static Voiced Voice(int place)
    {
        int i = Song?.Cities?.FindIndex(c => c.place == place) ?? -1;
        var singer = i < 0 ? null : Singers.Of(Song.Cities[i].kind);
        return singer == null ? null : new Voiced { mouth = MouthOf(singer), old = singer.age == AgeBand.Old, child = singer.age == AgeBand.Child };
    }

    public static HumMouth MouthOf(CitySinger s) => HumMouth.Of(1628 + s.name.Length * 31 + s.name[0], s.woman, s.age == AgeBand.Child, s.age == AgeBand.Old);

    public static Vector3? MouthOf(int line)
    {
        if (instance == null || instance.alive == null || Song?.Told is not { } told) return null;
        int i = instance.alive.IndexOf(told.story.VoiceOf(line));
        return i >= 0 && instance.mouths.TryGetValue(i, out var at) ? at : null;
    }

    public static List<GuestPlace> Places => instance != null && instance.alive != null ? instance.alive.Places : null;

    protected override void Before(LiveVillage village, float t)
    {
        if (Song == null || Song.Told == null) return;
        var told = Song.Told;
        double world = GameClock.World;
        if (alive != village)
        {
            alive = (SingersAlive)village;
            fireAt = double.NegativeInfinity;
            speakers = alive.singers.ConvertAll(s => new Person { town = new TalkTown { seed = Song.Seed, place = 1628, voice = s.kind }, index = alive.singers.IndexOf(s), name = s.name, age = s.age }).ToArray();
            letters ??= talkLetters != null ? new WordsShown(talkLetters) : null;
        }
        now = t;
        hour = alive.HourAt(t);
        alive.DayBegan = _ => world - t;
        Sees(told);
        alive.Settles(told, (int)TalkSettings.Default.Day(world, World.HomeCentre), place => landedFrom.TryGetValue(place, out var from) && (from - alive.home.plan.site.DockHead).magnitude < ComesUpFrom ? from : null, VillagePeople.Storm?.Invoke(), VillagePeople.Storm?.Invoke() != null ? StormHours((int)TalkSettings.Default.Day(world, World.HomeCentre)) : null);
        AtTheFire(told, t, world);
        things ??= new GuestThingsShown(transform);
        things.Step(alive, told, (int)TalkSettings.Default.Day(world, World.HomeCentre), alive.sky, t, hour, world, Here);
        Sound(told, world);
        Speak(told, t, world);
        Song.AtTheQuay = Seen;
        if (Shared.Keeper) Bundles(told);
    }

    void AtTheFire(SongTold told, float t, double world)
    {
        if (told.fire == null)
        {
            if (!double.IsNegativeInfinity(fireAt) && world < fireAt + alive.Fire.Seconds) alive.Fire.BreaksOff(t);
            fireAt = double.NegativeInfinity;
            return;
        }
        if (told.fireAt == fireAt) return;
        fireAt = told.fireAt;
        alive.Fire.BringerOf = line => alive.IndexOf(told.story.VoiceOf(line));
        alive.Fire.Begins(told.fire, t - (float)(world - fireAt));
    }

    void Sees(SongTold told)
    {
        var here = SongQuays.Here(alive.cities);
        quay = here?.place ?? SongKeeping.Nowhere;
        stand = here?.stand;
        if (stand != null) Shared.TellPlace(QuayTold.Under(Song.Seed) + quay.ToString(CultureInfo.InvariantCulture), QuayTold.Text(stand));
        if (Shared.Keeper) Asked(told);
        else (askedAt, asked) = (SongKeeping.Nowhere, null);
        if (Bundle(told) is { State: LooseState.Aboard } b && !LandFaces.Gone(b.On))
        {
            lastBoat = b.On;
            lastTop = b.On.transform.InverseTransformPoint(b.transform.position + Vector3.up * (GuestsBundle.High * 0.5f));
        }
        if (lastBoat != null && LandFaces.Gone(lastBoat)) lastBoat = null;
        foreach (int place in told.story.Heard.Aboard.Values)
            if (DeckOf(place).there) landedFrom[place] = new Vector2(DeckOf(place).top.x, DeckOf(place).top.z);
    }

    void Asked(SongTold told)
    {
        if (heardPlaces != Shared.Places.Changes || heardFor != Song.Seed)
        {
            (heardPlaces, heardFor) = (Shared.Places.Changes, Song.Seed);
            QuayTold.Known(Shared.Places, Song.Seed, stands);
        }
        crew.Clear();
        boats.Clear();
        foreach (var c in SongInPlay.Crew()) crew.Add(new AtTheQuay(c.id, c.feet));
        foreach (var b in LandFaces.BoatsHere)
            if (!b.Stowed) boats.Add(b.transform.position);
        askedAt = QuayTold.Which(stands, crew, boats, told.story.Waits);
        asked = askedAt >= 0 ? stands[askedAt] : null;
    }

    SingerStand StandAt(int place) => place == quay && stand != null ? stand : place == askedAt ? asked : null;

    static float HourAt(SingerStand at, float home) => SkyInScene.Handed is { Here: true } sky ? sky.HourAt(GameClock.World, new Vector2(at.seat.x, at.seat.z)) : home;

    float HourOf(int person) => StandAt(alive.cities[person].place) is { } at && !alive.AtHome(person, Song.Told) ? HourAt(at, hour) : hour;

    static Loose BundleOf(int i) => LooseThings.Instance != null ? LooseThings.Instance.Find(GuestsBundle.FirstId + i) : null;

    Loose Bundle(SongTold told)
    {
        foreach (int place in told.story.Heard.Aboard.Values)
            if (BundleOf(alive.IndexOf(place)) is { } b) return b;
        return null;
    }

    SingerDeck DeckOf(int place)
    {
        var b = BundleOf(alive.IndexOf(place));
        if (b != null && b.State == LooseState.Aboard && !LandFaces.Gone(b.On)) return new SingerDeck { there = true, top = b.transform.position + Vector3.up * (GuestsBundle.High * 0.5f), turn = b.On.transform.eulerAngles.y + 180f + 40f * alive.IndexOf(place) };
        return lastBoat != null ? new SingerDeck { there = true, top = lastBoat.transform.TransformPoint(lastTop), turn = lastBoat.transform.eulerAngles.y + 180f } : default;
    }

    protected override LiveNow Stands(int person, LiveNow n)
    {
        if (alive == null || Song?.Told is not { } told) return default;
        int place = alive.cities[person].place;
        if (Carried(person, told) is var who && who >= 0) n = Aboard(who, person);
        else n = alive.Now(person, now, GameClock.World, HourOf(person), told, StandAt(place), DeckOf(place), SongInPlay.NearestEyes(alive.Fire.Flames));
        if (n.seen) mouths[person] = n.at + Vector3.up * (n.act.Seated ? n.seat + 0.75f : alive.life.people[person].frame.height * VillageLife.EyeHigh);
        else mouths.Remove(person);
        return n;
    }

    protected override float? Voice(int person, float t)
    {
        foreach (var w in words)
            if (w.person == person && t >= w.from && t < w.from + w.seconds) return MurmurVoice.Loud(w.mouth, t - w.from);
        if (Song?.Told is { } carried && alive != null && Carried(person, carried) is var who && who >= 0) return AboardInPlay.Instance.Alive?.Voice(who, AboardInPlay.Instance.Told, GameClock.World, AboardInPlay.HourAboard(GameClock.World), AboardShown.LineSung, AboardShown.EveningNow);
        return Song?.Told is { } told && alive != null ? alive.Voice(person, t, GameClock.World, HourOf(person), told) : null;
    }

    protected override void MouthIs(int person, Vector3 at) => mouths[person] = at;

    static Vector3 Here => Camera.main != null ? Camera.main.transform.position : Vector3.zero;

    void Sound(SongTold told, double world)
    {
        for (int i = 0; i < alive.cities.Count; i++)
        {
            if (!mouths.TryGetValue(i, out var at) || (at - Here).magnitude > HeardWithin) continue;
            var singer = alive.singers[i];
            int line = SongPieces.LineOf(told.story.keepers, alive.cities[i].place), who = i;
            bool aboard = false;
            foreach (int p in told.story.Heard.Aboard.Values) aboard |= p == alive.cities[i].place;
            long key;
            float since;
            bool sung;
            if (alive.Sings(i, told, world, HourOf(i)))
            {
                var n = QuaySong.Now(line, alive.SungSince(i, told, world));
                (key, since, sung, line) = (n.round * 2L + (n.sung ? 0 : 1), alive.SungSince(i, told, world) - n.from, n.sung, n.line);
            }
            else if (aboard && (at - Here).magnitude < HumsWithin) (key, since, sung) = (-2L - (long)(world / HumEvery), (float)(world % HumEvery), false);
            else continue;
            if (sungKey.TryGetValue(i, out long was) && was == key) continue;
            sungKey[i] = key;
            SungHere.Sings(new SungLine { line = line, how = sung ? SungAs.Alone : SungAs.Hummed, mouth = MouthOf(singer), old = singer.age == AgeBand.Old, child = singer.age == AgeBand.Child, loud = aboard ? 0.35f : 1f }, () => mouths.TryGetValue(who, out var m) ? m : at, since);
        }
    }

    string NameOf(string cast) => typeof(HomeCast).GetField(cast)?.GetValue(null) is int k ? alive.home.life.people[k].name : cast;

    void Speak(SongTold told, float t, double world)
    {
        words.RemoveAll(w => t > w.from + WordsLaid.Lasts(w.line.words, w.seconds) + 1f || t < w.from - 60f);
        foreach (var w in told.said.Values)
        {
            int i = alive.IndexOf(w.place);
            if (i < 0 || world < w.at || heardAt.TryGetValue(w.place, out double was) && was == w.at) continue;
            heardAt[w.place] = w.at;
            if (world - w.at > SongKeeping.SaysFor || !mouths.TryGetValue(i, out var mouth)) continue;
            var from = World.Of(new Vector2(mouth.x, mouth.z));
            var spoken = new SpokenWhen { part = SpokenWhen.PartAt(hour), sign = alive.sky?.At(hour) ?? TalkSign.Fair, evening = (int)TalkSettings.Default.Day(world, World.HomeCentre) };
            float at = t - (float)(world - w.at);
            foreach (string said in SongWay.Lines(alive.singers[i], w, from, alive.cities, VillagePeopleNow + told.story.HomeOn.Count - 1, spoken, NameOf, TalkSettings.InPlay))
            {
                var line = new TalkLine { kind = TalkKind.Own, who = speakers[i], moment = (long)w.at + words.Count, words = said };
                var beats = Murmur.Said(line);
                float seconds = Murmur.Seconds(beats);
                words.Add(new TalkShown.Spoken { person = i, to = w.to, line = line, beats = beats, mouth = TalkHum.Mouthed(beats), from = at, seconds = seconds, read = true });
                Hums.Said(TalkHum.Of(line, MouthOf(alive.singers[i])), () => mouths.TryGetValue(i, out var m) ? m : mouth, t - at);
                at += seconds + Between;
            }
        }
        Finds(told, t);
        var eye = Camera.main;
        if (letters != null && eye != null) letters.Draw(Read(t), t, who => mouths.TryGetValue(who, out var m) ? m : (Vector3?)null, eye.transform.position, eye.transform.forward);
    }

    void Finds(SongTold told, float t)
    {
        int now = 0;
        for (int line = 0; line < SongPieces.Lines; line++)
            if (told.story.Heard.Knows(line)) now |= 1 << line;
        int fresh = known < 0 ? 0 : now & ~known;
        known = now;
        for (int line = 0; line < SongPieces.Lines; line++)
        {
            if ((fresh & 1 << line) == 0) continue;
            int i = alive.IndexOf(told.story.VoiceOf(line));
            if (i < 0 || !mouths.TryGetValue(i, out var mouth) || (mouth - Here).magnitude > Ear) continue;
            var said = new TalkLine { kind = TalkKind.Own, who = speakers[i], moment = 1628 + line, words = OldSong.Words[line] };
            var beats = Murmur.Said(said);
            words.Add(new TalkShown.Spoken { person = i, to = Shared.Me, line = said, beats = beats, mouth = new List<VoiceBeat>(), from = t, seconds = Murmur.Seconds(beats), read = true, moment = SpecialMoment.SongLineFound });
        }
    }

    IEnumerable<(TalkShown.Spoken said, float shown)> Read(float t)
    {
        foreach (var w in words)
            if (w.to == Shared.Me && t >= w.from && TalkShown.StillRead(w, t, false) is > 0f and var shown) yield return (w, shown);
    }

    SongSeen Seen(SongSeen s)
    {
        if (alive == null) return s;
        float least = Raises;
        foreach (var c in SongInPlay.Crew())
        {
            if (!c.raised) continue;
            foreach (var m in mouths)
            {
                float off = (m.Value - c.eyes).magnitude;
                if (off < least) (least, s.raisedTo, s.raisedBy) = (off, alive.cities[m.Key].place, c.id);
            }
        }
        if (asked == null) return s;
        var bundle = BundleOf(alive.IndexOf(askedAt));
        var lies = bundle == null ? BundleIs.Nowhere : bundle.State == LooseState.Aboard ? BundleIs.Aboard : bundle.State == LooseState.Held ? BundleIs.InAHand : BundleIs.OnTheQuay;
        return QuayTold.Seen(s, askedAt, asked, HourAt(asked, hour), crew, lies);
    }

    void Bundles(SongTold told)
    {
        var things = LooseThings.Instance;
        if (things == null) return;
        var story = told.story;
        for (int i = 0; i < alive.cities.Count; i++)
        {
            int place = alive.cities[i].place;
            var b = BundleOf(i);
            bool aboard = false;
            foreach (int p in story.Heard.Aboard.Values) aboard |= p == place;
            if (story.Waits == place && place == askedAt && asked is { } stand)
            {
                bool there = told.moments.TryGetValue(place, out var m) && GameClock.World - m.at > (stand.gangway - stand.seat).magnitude / SingersAlive.Walks;
                var at = stand.gangway + Vector3.up * (GuestsBundle.High * 0.5f);
                var turn = Quaternion.Euler(0f, stand.gangwayTurn, 0f);
                if (b == null && there) b = things.MakeThing(LooseKind.GuestsBundle, GuestsBundle.FirstId + i, at, turn);
                else if (b != null && b.State == LooseState.Free && (b.transform.position - at).magnitude > FloatsAway || b != null && b.State == LooseState.Free && b.transform.position.y < stand.gangway.y - 1.5f) things.PlaceStill(b, at, turn);
            }
            else if (aboard)
            {
                if (b != null || Shipped() is not { } boat) continue;
                b = things.MakeThing(LooseKind.GuestsBundle, GuestsBundle.FirstId + i, boat.transform.position, boat.transform.rotation);
                things.PutAboard(b, boat, LooseThings.Inside(boat.design, new Vector3(HullShape.HalfWidth(boat.design, 0f) * 0.5f, boat.Floor + GuestsBundle.High * 0.5f, -0.8f - 0.7f * i)), Quaternion.identity);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "SONG {0}'s bundle laid on the {1} again", alive.singers[i].name, boat.name));
            }
            else if (b != null) things.Remove(b);
        }
    }

    static ILandBoat Shipped() => CityBoats.Ship is { Stowed: false } ship ? ship : CityBoats.Raft;

    protected override void Gone()
    {
        letters?.Dispose();
        things?.Dispose();
        if (instance == this) instance = null;
    }
}
