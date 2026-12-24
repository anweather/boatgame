using System.Collections.Generic;
using UnityEngine;

// The near village's twelve in the sailing world (#1571, D61; NearVillageAlive), drawn as the home village's people are (VillagePeople) with that village's own files of bodies and moves (Like), wherever the isle stands: laid with the village and let go with it. The boats afloat are looked at once a second; one that comes in by the gap brings Maru down to the landing.
public sealed class NearPeople : VillagePeople
{
    public const float BoatsEvery = 1f;

    public HomeVillagePlan plan;
    public Vector2 at;

    float nextBoats;
    bool met;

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
        if (!GameClock.Reached(nextBoats)) return;
        nextBoats = GameClock.Next(BoatsEvery);
        bool comes = false;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (!b.Stowed && alive.ComesIn(new Vector2(b.transform.position.x, b.transform.position.z))) comes = true;
        if (comes && alive.Meet(t) && !met) Debug.Log("NEAR ISLE a boat comes in by the gap: Maru walks down to the landing");
        met = comes;
    }

    public NearVillageAlive Now { get; private set; }

    public float Time { get; private set; }
}
