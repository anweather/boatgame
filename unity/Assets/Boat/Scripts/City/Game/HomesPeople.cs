using System.Collections.Generic;
using UnityEngine;

// The people of an ordinary island's farmstead, hamlet or small village in the sailing world (HomesAlive), drawn as the home village's people are (VillagePeople) with that village's own files of bodies and moves (Like), read once for every such place. Once a second it is told how far from its landing the nearest boat afloat is; when one of the crew stands by the grown one who came down, what the place knows is said (HomesTalk), once a visit.
public sealed class HomesPeople : VillagePeople
{
    public const float BoatsEvery = 1f;

    public HomesLaid laid;
    public Vector2 at;

    HomesWalks walks;
    float nextBoats;

    public HomesAlive Now { get; private set; }

    protected override bool Wanted => laid != null;

    protected override bool Talks => false;

    protected override bool IsHome => false;

    protected override bool Shares => true;

    protected override Vector2 Middle => laid.middle + at;

    protected override LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due) => new HomesAlive(laid, at, people, frames, (float)(PeopleSettings.Default.daySeconds / 24.0), walks ??= new HomesWalks(laid));

    protected override void Before(LiveVillage village, float t)
    {
        Now = (HomesAlive)village;
        if (!GameClock.Reached(nextBoats)) return;
        nextBoats = GameClock.Next(BoatsEvery);
        var landing = laid.landing + at;
        float nearest = float.PositiveInfinity;
        foreach (var b in HomesInWorld.Afloat) nearest = Mathf.Min(nearest, Vector2.Distance(b, landing));
        if (Now.Boat(t, nearest)) Debug.Log($"HOMES a boat comes in to {laid.home.name}: {Now.greeters.Count} go down to the landing");
        foreach (var ear in HomesInWorld.Ears)
        {
            string words = Now.Hears(t, ear);
            if (words == null) continue;
            var alive = Now;
            Debug.Log($"HOMES said at {laid.home.name}: {words}");
            HomesTalk.Said?.Invoke(HomesTalk.Line(alive, words, GameClock.World), alive.life.people[alive.Teller], () => alive.TellerNow(t).at + Vector3.up * 1.5f);
            break;
        }
    }
}
