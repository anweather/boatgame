using System.Collections.Generic;
using UnityEngine;

// The people of an ordinary island's farmstead, hamlet or small village in the sailing world (HomesAlive), drawn as the home village's people are (VillagePeople) with that village's own files of bodies and moves (Like), read once for every such place. Once a second it is told how far from its landing the nearest boat afloat is; when one of the crew stands by the grown one who came down, what the place knows is said (HomesTalk), once a visit.
public sealed class HomesPeople : VillagePeople
{
    public const float BoatsEvery = 1f, MouthUp = 1.5f, ReadWithin = 9f;

    public HomesLaid laid;
    public Vector2 at;

    HomesWalks walks;
    WordsShown words;
    TalkShown.Spoken said;
    float nextBoats;

    public HomesAlive Now { get; private set; }

    protected override bool Wanted => laid != null;

    protected override bool IsHome => false;

    protected override bool Shares => true;

    protected override bool Away => false;

    protected override bool Talks => false;

    protected override Vector2 Middle => laid.middle + at;

    protected override LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due) => new HomesAlive(laid, at, people, frames, (float)(PeopleSettings.Default.daySeconds / 24.0), walks ??= new HomesWalks(laid));

    protected override Beasts Keeps(LiveVillage village, int day) => new FarmBeasts(laid, at, day, village.secondsAnHour);

    protected override void Before(LiveVillage village, float t)
    {
        Now = (HomesAlive)village;
        Written(t);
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
            Say(HomesTalk.Line(alive, words, GameClock.World), alive.life.people[alive.Teller], t);
            break;
        }
    }

    Vector3 Mouth(float t) => Now.TellerNow(t).at + Vector3.up * MouthUp;

    void Say(TalkLine line, LivePerson who, float t)
    {
        var from = Now;
        System.Func<Vector3> mouth = () => from.TellerNow(t).at + Vector3.up * MouthUp;
        HomesTalk.Said?.Invoke(line, who, mouth);
        if (!CommandLine.Has(VillageTalk.Flag)) return;
        Hums.Said(TalkHum.Of(line, TalkHum.MouthOf(line.who, who.row)), mouth);
        var beats = Murmur.Said(line);
        said = new TalkShown.Spoken { person = Now.Teller, line = line, beats = beats, from = t, seconds = Murmur.Seconds(beats), read = true };
    }

    void Written(float t)
    {
        if (said == null || talkLetters == null || Camera.main == null) return;
        float shown = TalkShown.StillRead(said, t, false);
        if (shown <= 0f)
        {
            said = null;
            words?.Dispose();
            words = null;
            return;
        }
        words ??= new WordsShown(talkLetters);
        var eyes = Camera.main.transform;
        bool near = (Mouth(t) - eyes.position).magnitude < ReadWithin;
        words.Draw(near ? new[] { (said, shown) } : System.Array.Empty<(TalkShown.Spoken, float)>(), t, _ => Mouth(t), eyes.position, eyes.forward);
    }

    protected override void OnDestroy()
    {
        words?.Dispose();
        base.OnDestroy();
    }
}
