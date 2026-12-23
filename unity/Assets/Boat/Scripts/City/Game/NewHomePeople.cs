using System.Collections.Generic;
using UnityEngine;

// The village's twenty-four at their new home in the sailing world (#1631; NewHomeAlive), drawn as they were at the old one (VillagePeople) with its own files of bodies and moves: made for the day from the deeds and the clock, and again when a deed changes them. In the evening they sing at the fire, the one line the crew brought home last (SongInPlay's story; without it the song's last), sung by everybody and once more, at the same second on every machine.
public sealed class NewHomePeople : VillagePeople
{
    public const float HeardWithin = 120f;

    public NewHomeInPlay play;

    static RisingDeeds stands;

    public static bool Shows(int hut) => stands != null && stands.LandedAt(hut) <= GameClock.World;

    double dawn;
    RisingDeeds deeds;
    string told;
    int stamp;
    NewHomeAlive alive;
    FireSung sung;
    float time, began = float.NaN;
    int line;

    protected override bool Wanted => play != null && CommandLine.Has(PeoplePicked.Flag);

    protected override bool Talks => false;

    protected override bool Away => false;

    protected override void Gone() => stands = null;

    protected override int Stamp
    {
        get
        {
            string text = play.Deeds.Text;
            if (text == told) return stamp;
            told = text;
            return ++stamp;
        }
    }

    protected override void Dawns(double world, float hour)
    {
        dawn = world - WalkedTime.Clock(hour) * (float)(PeopleSettings.Default.daySeconds / 24.0);
        RisingDeeds.TryRead(play.Deeds.Text, out deeds);
    }

    protected override LiveVillage Living(int world, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names) => new NewHomeAlive(play.Laid.Plan, deeds, dawn, EveningDoorPlace.Centre, people, frames, (float)(PeopleSettings.Default.daySeconds / 24.0), AboardInPlay.Instance != null && AboardInPlay.Instance.Told.begun);

    protected override void Before(LiveVillage village, float t)
    {
        time = t;
        if (alive != village)
        {
            alive = (NewHomeAlive)village;
            stands = alive.deeds;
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

    protected override LiveNow Stands(int person, LiveNow n) => sung == null ? n : sung.Now(person, n, time, SongInPlay.NearestEyes(sung.Flames));

    protected override float? Voice(int person, float t) => sung?.Voice(person, t);
}
