using UnityEngine;

// The old song at the home village's fire in the sailing world (behind -song-in-pieces; FireSung, SongInPlay): follows what is told of it, hands each line, and each breath before a line that does not come, to the sound a little ahead of its time, and says to the machine that decides how many are at the fire and whether it rains. Whoever is being talked to goes on talking.
public sealed class VillageSings : IRemembersTime
{
    public readonly FireSung shown;
    readonly HomeVillageAlive alive;
    readonly VillageTalk talk;
    double began = double.NegativeInfinity;
    float now;
    bool on;

    public VillageSings(HomeVillageAlive alive, VillageTalk talk)
    {
        this.alive = alive;
        this.talk = talk;
        WentBack.Tells(this);
        shown = new FireSung(alive) { SingsAlone = line => SingersShown.MouthOf(line) };
        if (talk != null) talk.shown.Held = shown.Own;
        if (SongInPlay.Instance != null) SongInPlay.Instance.AtHome = _ => (AtTheFire(), alive.WetAt(alive.HourAt(now)));
    }

    public void ClockWentBack(double was, double now)
    {
        began = double.NegativeInfinity;
        if (!on) return;
        on = false;
        shown.BreaksOff(this.now);
        SungHere.Hush();
    }

    int AtTheFire()
    {
        if (NewHomeInPlay.HasLeft(HomeVillageData.Kept)) return 0;
        int n = 0;
        for (int i = 0; i < alive.life.people.Count; i++)
            if (shown.AtTheFire(i, now)) n++;
        return n;
    }

    public void Step(float t)
    {
        now = t;
        var told = SongInPlay.Instance != null ? SongInPlay.Instance.Told : null;
        if (told == null) return;
        if (told.fire == null)
        {
            if (!on) return;
            on = false;
            if (GameClock.World >= began + shown.Seconds) return;
            shown.BreaksOff(t);
            SungHere.Hush();
            return;
        }
        if (told.fireAt == began) return;
        began = told.fireAt;
        on = true;
        float since = (float)(GameClock.World - began);
        shown.Begins(told.fire, t - since);
        Hears(told, since);
    }

    void Hears(SongTold told, float since)
    {
        var flames = shown.Flames;
        foreach (var l in told.fire.lines)
        {
            if (since > l.to) continue;
            int by = told.story.VoiceOf(l.line);
            var alone = l.alone ? SingersShown.Voice(by) : null;
            int line = l.line;
            var clip = !l.sung ? new SungLine { line = line, how = SungAs.BreathOnly } : alone is { } a ? new SungLine { line = line, how = SungAs.Alone, mouth = a.mouth, old = a.old, child = a.child } : new SungLine { line = line, how = SungAs.TheFire };
            SungHere.Sings(clip, () => l.alone && SingersShown.MouthOf(line) is { } at ? at : flames, since - l.breath);
        }
    }

    public LiveNow Now(int person, LiveNow n, float t) => talk != null && talk.shown.Speaking(person, t) ? n : shown.Now(person, n, t, SongInPlay.NearestEyes(shown.Flames));

    public float? Voice(int person, float t) => shown.Voice(person, t);
}
