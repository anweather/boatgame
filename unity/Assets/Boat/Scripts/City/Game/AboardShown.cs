using System.Collections.Generic;
using UnityEngine;

// The village's people drawn while they are carried over the sea (#1631, behind -everybody-aboard with -people and the made village; AboardAlive, AboardInPlay): the home village's own bodies and moves (VillagePeople.Like) on the beach, on her decks and ashore, their things in their hands or lying by them, the sail under the children at night, and the old song from the mouth of the one who has a line of it, hummed by the others from the second evening. Nobody in a room of hers that no eye sees into is drawn.
public sealed class AboardShown : VillagePeople
{
    public const float HeardWithin = 45f, HumsLoud = 0.32f, CoversFor = 20f;

    static AboardShown instance;
    static AboardAlive kept;
    static int keptSeed;

    readonly Vector3[] stand = new Vector3[CarryPlan.Everybody], local = new Vector3[CarryPlan.Everybody], mouths = new Vector3[CarryPlan.Everybody];
    readonly List<Vector3> crew = new();
    readonly HashSet<int> hidden = new();
    AboardAlive alive;
    ShipNow ship;
    double world;
    float hour;
    int line, evening, sung = -1;
    double lastSway = double.NaN, heardTo = double.MaxValue;
    readonly List<HeardThing> heard = new();
    readonly float[] trod = new float[CarryPlan.People];

    static AboardInPlay Now => AboardInPlay.Instance;

    public static void Begin()
    {
        if (instance != null) return;
        foreach (var bodies in FindObjectsByType<VillagePeople>(FindObjectsSortMode.None))
        {
            if (bodies.GetType() != typeof(VillagePeople)) continue;
            var go = new GameObject("Everybody aboard, drawn");
            go.SetActive(false);
            instance = go.AddComponent<AboardShown>();
            instance.Like(bodies);
            go.SetActive(true);
            return;
        }
    }

    protected override bool Weathers => false;

    protected override bool Wanted => base.Wanted && Now != null;

    protected override bool Talks => false;

    protected override bool GetsWet => true;

    protected override bool Away => Now == null || !Now.Shows || Now.Ground == null;

    protected override IEnumerable<PersonAct> Acts => AboardCost.Acts();

    protected override List<CrowdLevel> LevelsOf(IReadOnlyList<float> far) => AboardCost.Levels(far, byDistance, whole);

    readonly CrowdLevels byDistance = new();
    readonly List<int> whole = new();

    protected override LiveVillage Living(int seed, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due)
    {
        if (kept != null && keptSeed == seed) return kept;
        var made = new AboardAlive(people, frames, null, seed, (float)(TalkSettings.Default.daySeconds / 24.0));
        made.Prepare();
        (kept, keptSeed) = (made, seed);
        return made;
    }

    protected override void OnLaid(LiveVillage village)
    {
        Now.Alive = alive = (AboardAlive)village;
        alive.taken = who => NewHomePeople.Shows(who) || GameClock.World > Now.Told.people[who].gate + CoversFor;
    }

    public static int LineSung => instance != null ? instance.line : 0;

    public static int EveningNow => instance != null ? instance.evening : 0;

    static int Line()
    {
        if (Now.Told.singers > 0 && SingersShown.First() is { } first) return first.line;
        var heard = SongInPlay.Instance != null ? SongInPlay.Instance.Told?.story.Heard : null;
        for (int l = 0; heard != null && l < SongPieces.Lines; l++)
            if (heard.Knows(l)) return l;
        return 0;
    }

    protected override void Before(LiveVillage village, float t)
    {
        world = GameClock.World;
        hour = AboardInPlay.HourAboard(world);
        ship = AboardInPlay.Lies();
        var told = Now.Told;
        float dt = double.IsNaN(lastSway) ? 0f : Mathf.Clamp((float)(world - lastSway), 0f, 0.25f);
        lastSway = world;
        if (ship.there) alive.sway.Step(ship.turn, dt);
        line = Line();
        evening = told.sailedOn < 0 ? 0 : (int)TalkSettings.Default.Day(world, World.HomeCentre) - told.sailedOn;
        crew.Clear();
        if (ship.there)
            foreach (var c in SongInPlay.Crew()) crew.Add(ship.Local(c.feet));
        for (int i = 0; i < local.Length; i++)
        {
            var n = alive.Local(i, told, ship, Now.Ground, world, hour, line, evening, out bool onDeck);
            local[i] = !n.seen ? Vector3.down * 1000f : onDeck ? n.at : ship.there ? ship.Local(n.at) : n.at;
        }
        if (ship.there) alive.MakeRoom(told, ship, crew, local, dt, Carries(told));
        hidden.Clear();
        Sound(told);
        Hear(told);
    }

    static int Carries(PeopleCarried told)
    {
        if (told.pot is not { WithTheCrew: true }) return -1;
        int k = 0;
        foreach (var c in SongInPlay.Crew())
        {
            if (c.id == told.pot.crew) return k;
            k++;
        }
        return -1;
    }

    protected override LiveNow Stands(int person, LiveNow n)
    {
        var told = Now.Told;
        n = alive.Now(person, told, ship, Now.Ground, world, hour, line, evening);
        if (!n.seen) return n;
        stand[person] = n.at;
        Wades(person, n);
        mouths[person] = n.at + n.Turned * Vector3.up * (n.act.Seated ? n.seat + 0.75f : n.act.posture is Posture.Stand or Posture.Go ? alive.life.people[person].frame.height * VillageLife.EyeHigh : 0.8f);
        Now.Stand = stand;
        var eye = Camera.main;
        if (!told.InTheShip(person) || !ship.there || eye == null || AboardCost.Seen(ship.Local(n.at), ship.Local(eye.transform.position))) return n;
        hidden.Add(person);
        return default;
    }

    protected override float? Voice(int person, float t) => alive.Voice(person, Now.Told, world, hour, line, evening);

    protected override void MouthIs(int person, Vector3 at) => mouths[person] = at;

    protected override void Also(VillageCrowd drawn)
    {
        var told = Now.Told;
        for (int i = 0; i < CarryPlan.People; i++)
            if (!hidden.Contains(i) && alive.Lies(i, told, ship, Now.Ground, world, out var thing, out var at, out var turn)) drawn.Lies(thing, at, turn);
        if (alive.SailSpread(told, ship, world, out var spread, out var lies)) drawn.Lies(PersonThing.SailSpread, spread, lies);
    }

    void Wades(int person, in LiveNow n)
    {
        float was = trod[person];
        trod[person] = n.actTime;
        if (Now.Told.people[person].where != CarriedAt.Landing || Camera.main is not { } eye) return;
        float deep = Now.Ground.sea - Now.Ground.height(new Vector2(n.at.x, n.at.z));
        if (AboardHeard.Wades(n, was, deep)) HeardHere.Play(AboardHeard.Wading(person, n, deep), eye.transform.position);
    }

    void Hear(PeopleCarried told)
    {
        double from = heardTo;
        heardTo = world;
        if (Camera.main is not { } eye || !ship.there) return;
        var ear = eye.transform.position;
        var way = Now.Ground.toTheGangway;
        if (way != null && way.Length > 0) AboardHeard.Plank(told, way[way.Length - 1], ship.World(AboardAlive.Head(Now.Ground.gangwaySide)), from, world, heard);
        HeardHere.Play(heard, Vector3.zero, ear);
        AboardHeard.Asleep(told, from, world, heard);
        if (OwnRafts.TheShip is { } hers && hers.Anchor != null && hers.Anchor.Holding) AboardHeard.Cable(AboardHeard.Bow, hers.Body.linearVelocity.magnitude, from, world, heard);
        foreach (var h in heard)
        {
            var there = h;
            there.at = ship.World(h.at);
            HeardHere.Play(there, ear);
        }
        heard.Clear();
    }

    void Sound(PeopleCarried told)
    {
        if (!alive.AtSong(CarryPlan.Sings, told, world) || told.sailedOn < 0 || !CrossingSong.At(hour, alive.secondsAnHour, line, out int round, out float since))
        {
            sung = -1;
            return;
        }
        if (sung == round) return;
        sung = round;
        var ear = Camera.main;
        if (told.singers > 0 && SingersShown.First() is { } first && ear != null && (first.at - ear.transform.position).magnitude < HeardWithin)
            SungHere.Sings(new SungLine { line = line, how = SungAs.Alone, mouth = SingersShown.MouthOf(first.who), old = first.who.age == AgeBand.Old, child = first.who.age == AgeBand.Child, loud = 1f }, () => SingersShown.First()?.at ?? first.at, since);
        for (int i = 0; i < CarryPlan.People; i++)
        {
            bool sings = i == CrossingSong.Leads(told.singers);
            if (!sings && (round == 0 || !CrossingSong.HumsIn(i, evening, told.singers)) || !alive.AtSong(i, told, world) || ear == null || (mouths[i] - ear.transform.position).magnitude > HeardWithin) continue;
            int who = i;
            var age = CarryPlan.AgeOf(i);
            bool woman = alive.life.people[i].row.woman;
            SungHere.Sings(new SungLine { line = line, how = sings ? SungAs.Alone : SungAs.Hummed, mouth = HumMouth.Of(1631 + i * 31, woman, age == AgeBand.Child, age == AgeBand.Old), old = age == AgeBand.Old, child = age == AgeBand.Child, loud = sings ? 1f : HumsLoud }, () => mouths[who], since);
        }
    }

    protected override void Gone()
    {
        if (Now != null) Now.Alive = null;
        if (instance == this) instance = null;
    }
}
