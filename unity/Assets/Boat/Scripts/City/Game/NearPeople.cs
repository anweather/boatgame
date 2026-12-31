using System.Collections.Generic;
using UnityEngine;

// The near village's twelve in the sailing world (#1571, D61; NearVillageAlive), drawn as the home village's people are (VillagePeople) with that village's own files of bodies and moves (Like), wherever the isle stands: laid with the village and let go with it. The boats afloat are looked at once a second; one that comes in by the gap brings Maru down to the landing. With -talk they talk as home's do (VillageTalk, #1724), and Maru speaks first, once a visit; without it Maru tells the crew once a visit of the shore the village knows (KnownHere), as anybody there who stands does to a raised hand. The machine that decides has them wherever one of the crew is by the isle, though its own player is far off and sees nobody of them (NearIsleInWorld). A thing somebody left far off, carried up to the one it was for (Finds.To), is taken from the hand by the machine that keeps the world and counted on the shared list of pulls; every machine that sees it counted has them say their line to it, so all hear the same one.
public sealed class NearPeople : VillagePeople, IRemembersTime
{
    public const float BoatsEvery = 1f;

    public HomeVillagePlan plan;
    public Vector2 at;

    public const string Voice = "near";

    readonly OneSpeaks speaks = new();
    readonly List<Vector3> ears = new(), asking = new();
    TalkTown town;
    float nextBoats;
    bool met, toldNow;
    int clothSaid;
    double heardTo = double.NaN;

    protected override bool MeetsWhoSails => true;

    protected override bool Away => false;

    protected override bool Wanted => plan != null;

    protected override Vector2 Middle => plan != null ? plan.site.middle + at : at;

    protected override bool IsHome => false;

    protected override LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due) => new NearVillageAlive(plan, at, people, frames, (float)(PeopleSettings.Default.daySeconds / 24.0), day, VillageDay.On ? VillageDay.Dry(sky) : sky, world, names);

    protected override void Before(LiveVillage village, float t)
    {
        var alive = (NearVillageAlive)village;
        Now = alive;
        Time = t;
        speaks.Written(t, talkLetters);
        if (!GameClock.Reached(nextBoats)) return;
        nextBoats = GameClock.Next(BoatsEvery);
        if (TrailsToViews.On) Brought(alive, t);
        if (Talk != null) Greets(alive, t);
        else Tells(alive, t);
        if (alive.TellsAt(t)) return;
        bool comes = false;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (!b.Stowed && alive.ComesIn(new Vector2(b.transform.position.x, b.transform.position.z))) comes = true;
        if (comes && alive.Meet(t) && !met) Debug.Log("NEAR ISLE a boat comes in by the gap: Maru walks down to the landing");
        if (!comes) toldNow = false;
        met = comes;
    }

    public const float Welcomes = 9f;

    void Greets(NearVillageAlive alive, float t)
    {
        const int maru = NearVillageFolk.Maru;
        if (Talk.shown.Talks(maru)) toldNow = true;
        if (toldNow || !Shared.Keeper || Talk.NeverTalked || !alive.Meeting(t) || Talk.shown.Now(maru, t, null) is not { seen: true, walks: false } now || now.stay is not { Walks: false }) return;
        int to = Talk.NearestTo(now.at, NearVillageAlive.Unasked);
        if (to < 0) return;
        toldNow = true;
        Talk.hands.SpeaksUp(maru, to, Welcomes);
    }

    public static NearPeople Begin(Transform under, HomeVillagePlan plan, Vector2 at, VillagePeople bodies)
    {
        var go = new GameObject("Near village's people");
        go.SetActive(false);
        go.transform.SetParent(under, false);
        var people = go.AddComponent<NearPeople>();
        people.Like(bodies);
        people.plan = plan;
        people.at = at;
        go.SetActive(true);
        return people;
    }

    void Tells(NearVillageAlive alive, float t)
    {
        if (KnownHere.From?.Invoke(World.Of(alive.middle)) is not { } told) return;
        ears.Clear();
        asking.Clear();
        HomesInWorld.Heard(ears, asking);
        alive.shore = alive.middle + KnownHere.Way(told);
        alive.armOff = ArmOff(NearVillageFolk.Maru);
        int who = -1;
        foreach (var ear in asking)
            if (who < 0) who = alive.Telling(t, ear, true);
        if (!toldNow)
            foreach (var ear in ears)
                if (who < 0) who = alive.Telling(t, ear, false);
        if (who < 0) return;
        toldNow = true;
        int cloth = KnownHere.ClothFor(World.Of(alive.middle));
        bool ofTheCloth = cloth != KnownHere.NoCloth && cloth != clothSaid;
        if (ofTheCloth) clothSaid = cloth;
        Say(alive, who, ofTheCloth ? ClothWords.Lies(Voice) : KnownHere.Words(Voice, told), t);
    }

    void Say(NearVillageAlive alive, int who, string words, float t)
    {
        var one = alive.life.people[who];
        var person = new Person { town = town ??= new TalkTown { seed = plan.site.seed, centre = alive.middle, name = "", voice = Voice, kind = SettlementKind.SmallVillage }, index = who, name = one.name, trade = "", age = AgeBand.Grown };
        Debug.Log($"NEAR ISLE {one.name} said: {words}");
        speaks.Says(new TalkLine { kind = TalkKind.Reason, who = person, words = words, moment = TalkSettings.Default.Moment(GameClock.World) }, one.row, t, now => alive.life.Now(one, now).at + Vector3.up * HomesPeople.MouthUp);
    }

    static readonly long Isle = FoundThings.IslandKey(IslandPlan.NearIsleCentre);

    static int WhoFor(FindRow row) => System.Array.FindIndex(NearVillageFolk.People, p => p.name == row.to);

    public void ClockWentBack(double was, double now) => heardTo = double.NaN;

    void Brought(NearVillageAlive alive, float t)
    {
        if (double.IsNaN(heardTo))
        {
            heardTo = GameClock.World;
            WentBack.Tells(this);
        }
        var things = LooseThings.Instance;
        if (LooseThings.Keeper && things != null && !alive.TellsAt(t))
            foreach (var x in things.All)
            {
                if (x == null || !x.IsFound || x.State != LooseState.Held || Finds.Of(FoundThings.FindOf(x.Kind)) is not { to: not null } row) continue;
                int stand = FoundThings.Given(row.find);
                if (!row.TheirsToKeep && Flax.Left(Isle, stand) <= 0 || !alive.Takes(WhoFor(row), t, x.transform.position)) continue;
                Flax.Count(Isle, stand);
                if (row.TheirsToKeep) things.Remove(x);
                break;
            }
        foreach (var row in Finds.All)
        {
            if (row.to == null) continue;
            var (times, last) = Flax.Counted(Isle, FoundThings.Given(row.find));
            if (times == 0 || last <= heardTo) continue;
            heardTo = last;
            ears.Clear();
            asking.Clear();
            HomesInWorld.Heard(ears, asking);
            int who = WhoFor(row);
            var at = alive.life.Now(alive.life.people[who], t).at;
            var ear = at + Vector3.forward;
            foreach (var e in ears)
                if ((e - at).sqrMagnitude < (ear - at).sqrMagnitude || ear == at + Vector3.forward) ear = e;
            alive.Answers(who, t, ear);
            Say(alive, who, times > 1 && row.again != null ? row.again : row.says, t);
        }
    }

    protected override void OnDestroy()
    {
        speaks.Dispose();
        base.OnDestroy();
    }

    public NearVillageAlive Now { get; private set; }

    public float Time { get; private set; }
}
