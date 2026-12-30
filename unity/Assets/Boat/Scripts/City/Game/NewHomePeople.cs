using System.Collections.Generic;
using UnityEngine;

// The village's twenty-four at their new home in the sailing world (#1631; NewHomeAlive), drawn as they were at the old one (VillagePeople) with its own files of bodies and moves: made for the day from the deeds and the clock, and again when a deed changes them. In the evening they sing at the fire, the one line the crew brought home last (SongInPlay's story; without it the song's last), sung by everybody and once more, at the same second on every machine.
public sealed class NewHomePeople : VillagePeople
{
    public const float HeardWithin = 120f, StampEvery = 0.1f;

    public NewHomeInPlay play;

    double dawn;
    RisingDeeds deeds;
    string told;
    int stamp;
    NewHomeAlive alive;
    FireSung sung;
    float nextStamp, time, began = float.NaN;
    int line;
    CameAshore came;
    static NewHomePeople shown;

    public static bool Shows(int who) => shown != null && shown.isActiveAndEnabled && shown.laid is { came: not null } home && home.came.here[who];

    NewHomeAlive laid;

    public static NewHomePeople Shown => shown;

    public LiveNow Guest(int who) => laid == null ? default : laid.Now(who, time);

    protected override Vector2 Middle => EveningDoorPlace.Centre;

    protected override bool Weathers => false;

    protected override bool Wanted => play != null && CommandLine.Has(PeoplePicked.Flag);

    protected override bool Talks => base.Talks && NewHomeInPlay.AllHaveLeft;

    protected override bool Shares => true;

    protected override bool Away => false;

    protected override bool GetsWet => true;

    protected override bool HandsTheWall => NewHomeInPlay.AllHaveLeft;

    protected override int Stamp => Deeds * 7919 + (OurShelf.On ? WallStamp : 0);

    int Deeds
    {
        get
        {
            if (told != null && !GameClock.Reached(nextStamp)) return stamp;
            nextStamp = GameClock.Next(StampEvery);
            string text = play.Deeds.Text + CameAshore.KeyOf(AboardInPlay.Instance != null ? AboardInPlay.Instance.Told : null) + (AboardInPlay.Instance != null && AboardInPlay.Instance.Placed ? " placed" : "");
            if (text == told) return stamp;
            told = text;
            return ++stamp;
        }
    }

    protected override void Dawns(double world, float hour)
    {
        dawn = world - WalkedTime.Clock(hour) * (float)(PeopleSettings.Default.daySeconds / 24.0);
        RisingDeeds.TryRead(play.Deeds.Text, out deeds);
        var aboard = AboardInPlay.Instance;
        came = aboard == null ? null : CameAshore.Of(aboard.Told, aboard.Ground, Islands.Instance.seed, World.InScene);
        if (came != null) came.sea = () => aboard.Ground?.sea ?? 0f;
    }

    protected override LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due) => new NewHomeAlive(play.Laid.Plan, deeds, dawn, EveningDoorPlace.Centre, people, frames, (float)(PeopleSettings.Default.daySeconds / 24.0), came, SingersShown.Frames, world, day);

    protected override IEnumerable<PersonAct> Acts
    {
        get
        {
            var all = new List<PersonAct>(PersonActs.All);
            all.AddRange(Landfall.Acts());
            return all;
        }
    }

    protected override float Late(LiveVillage village, float t, int days) => t + days * village.SecondsAt(24f);

    protected override void OnLaid(LiveVillage village) => (laid, shown) = ((NewHomeAlive)village, this);

    protected override void Gone()
    {
        if (shown == this) shown = null;
    }

    protected override void Also(VillageCrowd drawn)
    {
        for (int i = 0; i < HomeCast.Count; i++)
            if (alive != null && alive.Lies(i, time, out var thing, out var at, out var turn)) drawn.Lies(thing, at, turn);
        for (int k = 0; k < VillageRising.ShipSails; k++)
            if (alive != null && alive.RollLies(k, time, out var lies, out var by)) drawn.Lies(PersonThing.SailRoll, lies, by);
    }

    protected override void Before(LiveVillage village, float t)
    {
        time = t;
        if (alive != village)
        {
            alive = (NewHomeAlive)village;
            sung = new FireSung(alive.life, alive.Flames(NewHomeAlive.SongFrom), NewHomeLaid.Seed);
            began = float.NaN;
        }
        float from = alive.SecondsAt(NewHomeAlive.SongFrom);
        if (!float.IsNaN(began) || t < from || t > from + 60f) return;
        began = from;
        line = Last();
        var song = FireSong.OneLine(line);
        sung.Begins(song, from);
        var flames = sung.Flames;
        var cam = Camera.main;
        if (cam == null || (cam.transform.position - flames).magnitude > HeardWithin) return;
        foreach (var l in song.lines)
            if (t - from < l.to) SungHere.Sings(new SungLine { line = l.line, how = SungAs.TheFire }, () => flames, t - from - l.breath);
    }

    static int Last()
    {
        var story = SongInPlay.Instance != null ? SongInPlay.Instance.Told?.story : null;
        int last = OldSong.Lines.Length - 1, day = int.MinValue;
        if (story == null) return last;
        foreach (var k in story.keepers)
            if (story.HomeOn.TryGetValue(k.place, out int on) && on >= day && story.Heard.Knows(k.line)) (last, day) = (k.line, on);
        return last;
    }

    protected override LiveNow Stands(int person, LiveNow n) => alive == null ? default : alive.Now(person, time) is var own && (sung == null || own.stay == null) ? own : sung.Now(person, own, time, SongInPlay.NearestEyes(sung.Flames));

    protected override float? Voice(int person, float t) => sung?.Voice(person, t);
}
