using System.Collections.Generic;
using UnityEngine;

// The near village's twelve in the sailing world (#1571, D61; NearVillageAlive), drawn as the home village's people are (VillagePeople) with that village's own files of bodies and moves (Like), wherever the isle stands: laid with the village and let go with it. The boats afloat are looked at once a second; one that comes in by the gap brings Maru down to the landing, who tells the crew once a visit of the shore the village knows (KnownHere), as anybody there who stands does to a raised hand. A thing somebody left far off, carried up to the one it was for (Finds.To), is taken from the hand by the machine that keeps the world and counted on the shared list of pulls; every machine that sees it counted has them say their line to it, so all hear the same one.
public sealed class NearPeople : VillagePeople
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
    double heardTo = double.NaN;

    protected override bool Away => false;

    protected override bool Wanted => plan != null;

    protected override bool Talks => false;

    protected override bool IsHome => false;

    protected override LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due) => new NearVillageAlive(plan, at, people, frames, (float)(PeopleSettings.Default.daySeconds / 24.0));

    protected override void Before(LiveVillage village, float t)
    {
        var alive = (NearVillageAlive)village;
        Now = alive;
        Time = t;
        speaks.Written(t, talkLetters);
        if (!GameClock.Reached(nextBoats)) return;
        nextBoats = GameClock.Next(BoatsEvery);
        if (TrailsToViews.On) Brought(alive, t);
        Tells(alive, t);
        if (alive.TellsAt(t)) return;
        bool comes = false;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (!b.Stowed && alive.ComesIn(new Vector2(b.transform.position.x, b.transform.position.z))) comes = true;
        if (comes && alive.Meet(t) && !met) Debug.Log("NEAR ISLE a boat comes in by the gap: Maru walks down to the landing");
        if (!comes) toldNow = false;
        met = comes;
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
        Say(alive, who, KnownHere.Words(Voice, told), t);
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

    void Brought(NearVillageAlive alive, float t)
    {
        if (double.IsNaN(heardTo)) heardTo = GameClock.World;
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
