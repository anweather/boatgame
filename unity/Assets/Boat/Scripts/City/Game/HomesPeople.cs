using System.Collections.Generic;
using UnityEngine;

// The people of an ordinary island's farmstead, hamlet or small village in the sailing world (HomesAlive), drawn as the home village's people are (VillagePeople) with that village's own files of bodies and moves (Like), read once for every such place. Once a second it is told how far from its landing the nearest boat afloat is; when one of the crew stands by the grown one who came down, the shore this place knows of and the crew has not walked is told (KnownHere), in this people's own words and with the arm along the way, once a visit and again to a raised hand; asked once more, and where nobody has a shore to tell of, what else the place knows is said (HomesTalk).
public sealed class HomesPeople : VillagePeople
{
    public const float BoatsEvery = 1f, MouthUp = 1.5f;

    public HomesLaid laid;
    public Vector2 at;

    readonly OneSpeaks speaks = new();
    HomesWalks walks;
    float nextBoats;
    bool shoreLast;
    int clothSaid;

    public HomesAlive Now { get; private set; }

    protected override bool Wanted => laid != null;

    protected override bool IsHome => false;

    protected override bool Shares => true;

    protected override bool Away => false;

    protected override Vector2 Middle => laid.middle + at;

    protected override LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due) => new HomesAlive(laid, at, people, frames, (float)(PeopleSettings.Default.daySeconds / 24.0), walks ??= new HomesWalks(laid), day);

    protected override Beasts Keeps(LiveVillage village, int day) => new FarmBeasts(laid, at, day, village.secondsAnHour);

    protected override void Before(LiveVillage village, float t)
    {
        Now = (HomesAlive)village;
        speaks.Written(t, talkLetters);
        if (!GameClock.Reached(nextBoats)) return;
        nextBoats = GameClock.Next(BoatsEvery);
        var landing = laid.landing + at;
        float nearest = float.PositiveInfinity;
        foreach (var b in HomesInWorld.Afloat) nearest = Mathf.Min(nearest, Vector2.Distance(b, landing));
        if (Now.Boat(t, nearest)) Debug.Log($"HOMES a boat comes in to {laid.home.name}: {Now.greeters.Count} go down to the landing");
        if (Now.Teller < 0) return;
        var told = KnownHere.From?.Invoke(World.Of(Middle));
        int cloth = KnownHere.ClothFor(World.Of(Middle));
        if (cloth == clothSaid) cloth = KnownHere.NoCloth;
        if (cloth != KnownHere.NoCloth) told = null;
        foreach (var ear in HomesInWorld.Ears)
        {
            Shows(told);
            string words = Now.Hears(t, ear);
            if (words == null) continue;
            Say(told, cloth != KnownHere.NoCloth ? OfTheCloth(cloth) : words, t);
            return;
        }
        foreach (var ear in HomesInWorld.Asking)
        {
            var next = shoreLast ? null : told;
            Shows(next);
            if (!Now.Asked(t, ear)) continue;
            Say(next, cloth != KnownHere.NoCloth ? OfTheCloth(cloth) : Now.reason.said, t);
            return;
        }
    }

    string OfTheCloth(int cloth)
    {
        clothSaid = cloth;
        return ClothWords.Lies(laid.home.people);
    }

    void Shows(ShoreTold told)
    {
        Now.shore = told != null ? Middle + KnownHere.Way(told) : (Vector2?)null;
        Now.armOff = told != null ? ArmOff(Now.Teller) : 0f;
    }

    void Say(ShoreTold told, string otherwise, float t)
    {
        shoreLast = told != null;
        string words = told != null ? KnownHere.Words(laid.home.people, told) : KnownHere.Whose?.Invoke(World.Of(Middle)) ?? otherwise;
        Debug.Log($"HOMES said at {laid.home.name}: {words}");
        var from = Now;
        var who = from.life.people[from.Teller];
        var line = HomesTalk.Line(from, words, GameClock.World);
        HomesTalk.Said?.Invoke(line, who, () => from.TellerNow(t).at + Vector3.up * MouthUp);
        speaks.Says(line, who.row, t, now => from.TellerNow(now).at + Vector3.up * MouthUp);
    }

    protected override void OnDestroy()
    {
        speaks.Dispose();
        base.OnDestroy();
    }
}
