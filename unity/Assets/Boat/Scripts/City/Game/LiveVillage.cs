using System.Collections.Generic;
using UnityEngine;

// A village's people for one day as whoever draws them needs them (VillagePeople): their life, how many seconds an hour of it is, the middle it is lived round, and who wears a hat by day. Somebody who stands may tell the crew something there and then (Telling): turned to them first, and then, when it is a shore they tell of, with the arm along the way to it and their eyes on the horizon over it.
public class LiveVillage
{
    public VillageLife life;
    public float secondsAnHour;
    public Vector2 middle;
    public IReadOnlyList<bool> hats;

    public const string Tells = "talking", Shows = "pointing the way";
    public const float SaysFirst = 1.6f;

    public Vector2? shore;
    public float armOff;

    static Vector2 Level(Vector3 v) => new(v.x, v.z);

    protected void Telling(LivePerson one, LiveStay stay, float t, Vector3 ear, float seconds, string of)
    {
        var stood = stay.post;
        var to = Level(ear) - Level(stood.at);
        float turned = shore.HasValue ? t + SaysFirst : t + seconds;
        var says = new LivePost { at = stood.at, heading = to.sqrMagnitude > 0.01f ? to.normalized : stood.heading, posture = Posture.Stand, steady = 1f, acts = new[] { Tells }, place = "telling of " + of };
        var stays = new List<LiveStay>();
        foreach (var s in one.stays)
        {
            if (s != stay)
            {
                stays.Add(s);
                continue;
            }
            stays.Add(new LiveStay { from = s.from, to = t, post = stood });
            stays.Add(new LiveStay { from = t, to = turned, post = says });
            if (shore is { } there)
            {
                var way = there - Level(stood.at);
                float bearing = Mathf.Atan2(way.x, way.y) - armOff * Mathf.Deg2Rad;
                stays.Add(new LiveStay { from = turned, to = t + seconds, post = new LivePost { at = stood.at, heading = new Vector2(Mathf.Sin(bearing), Mathf.Cos(bearing)), posture = Posture.Stand, steady = 1f, acts = new[] { Shows }, place = "showing the way from " + of, gaze = ShowsTheWay.Horizon(stood.at, there) } });
            }
            stays.Add(new LiveStay { from = t + seconds, to = s.to, post = stood });
        }
        life.Instead(one, stays);
    }

    public float SecondsAt(float skyHour) => WalkedTime.Clock(skyHour) * secondsAnHour;

    public float HourAt(float seconds) => WalkedTime.Sky(seconds / secondsAnHour);
}
