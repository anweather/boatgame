using System.Collections.Generic;
using UnityEngine;

// A walk takes its seconds, whatever the sun does (#1518): people's days are told by the sky's hours, and with the slow sun (Climate/SlowSun.cs) an hour near dusk is three times as long as at noon, so a walk told as "from five to a quarter past" went at a third of a walk's pace. Here is the one place where a day's walks become times: Walked lays a day's parts end to end again, each stay ending at its hour as before and each walk after it lasting the hours of the world's even clock it was planned to, so a person sets out by the hour and walks at their own pace; who arrives early begins their stay early, and who walks while the sun hurries is late by a fifth of the walk at most, but whoever must be home by midnight sets out in time for it. Clock and Sky go between the two kinds of hour within a day; Sun is a number that changes when the sun's pace does, for what keeps days made. With the even sun nothing is touched.
public static class WalkedTime
{
    const float AnEvening = 17.3f;

    public static float Sun => Clock(AnEvening);

    public static float Clock(float skyHour) => SlowSun.Now.On ? (float)(SlowSun.Now.ClockDays(skyHour / 24.0) * 24.0) : skyHour;

    public static float Sky(float clockHour) => SlowSun.Now.On ? (float)(SlowSun.Now.SkyDays(clockHour / 24.0) * 24.0) : clockHour;

    public static PersonDay Walked(PersonDay day)
    {
        if (SlowSun.Now.On) Lay(day.parts);
        return day;
    }

    static void Lay(List<DayPart> parts)
    {
        var latest = new float[parts.Count + 1];
        latest[parts.Count] = 24f;
        for (int i = parts.Count - 1; i >= 0; i--) latest[i] = latest[i + 1] - (parts[i].Walking ? parts[i].Hours : 0f);
        float now = 0f;
        for (int i = 0; i < parts.Count; i++)
        {
            var p = parts[i];
            float ends = p.Walking ? now + p.Hours : Mathf.Max(now, Clock(p.to));
            p.from = Sky(now);
            now = Mathf.Min(ends, latest[i + 1]);
            p.to = Sky(now);
        }
    }
}
