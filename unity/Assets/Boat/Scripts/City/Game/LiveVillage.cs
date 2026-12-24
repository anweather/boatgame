using System.Collections.Generic;
using UnityEngine;

// A village's people for one day as whoever draws them needs them (VillagePeople): their life, how many seconds an hour of it is, the middle it is lived round, and who wears a hat by day. Somebody who stands may tell the crew something there and then (Telling): turned to them first, and then, when it is a shore they tell of, with the arm along the way to it and their eyes on the horizon over it. It says too what its weather has to ask of it (-village-weather, VillageRain, VillageFog, NoneThrough): the way from one place to another, how high the ground is, each one's door, what is a roof, and who takes what in. For a village whose people talk (VillageTalk) it says who they are to the talk (Folk), which day it is, whether they say why they are about, when it is wet, and what they can tell of their own days.
public class LiveVillage
{
    static readonly List<VillageTask> none = new();

    public VillageLife life;
    public float secondsAnHour;
    public Vector2 middle;
    public IReadOnlyList<bool> hats;
    public VillageDay weather;

    public virtual WayGround WaysGround() => null;

    public virtual IReadOnlyList<Vector2> Line(Vector2 a, Vector2 b) => new[] { a, b };

    public virtual float High(Vector2 p) => 0f;

    public virtual Vector2 DoorOf(int who) => middle;

    public virtual IEnumerable<VillageRain.Roof> Roofs() => new VillageRain.Roof[0];

    public virtual bool Walled(Vector2 p) => false;

    public virtual bool Old(int who) => life.people[who].row.Age == PersonAge.Old;

    public virtual bool Awake(int who, float t) => HourAt(t) is > 5.5f and < 20.5f;

    public virtual List<VillageTask> RainTasks => none;

    public virtual IReadOnlyList<int> LovesRain => new int[0];

    public virtual VillageWatch FogWatch => null;

    public virtual void WeatherLaid() { }

    public virtual HomeStormDue Due => null;

    public const string SaysIt = "talking", Shows = "pointing the way";
    public const float SaysFirst = 1.6f;

    public Vector2? shore;
    public float armOff;

    static Vector2 Level(Vector3 v) => new(v.x, v.z);

    protected void Telling(LivePerson one, LiveStay stay, float t, Vector3 ear, float seconds, string of)
    {
        var stood = stay.post;
        var to = Level(ear) - Level(stood.at);
        float turned = shore.HasValue ? t + SaysFirst : t + seconds;
        var says = new LivePost { at = stood.at, heading = to.sqrMagnitude > 0.01f ? to.normalized : stood.heading, posture = Posture.Stand, steady = 1f, acts = new[] { SaysIt }, place = "telling of " + of };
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

    public virtual Folk Folk => null;

    public virtual int Day => 0;

    public virtual bool SaysWhy => false;

    public virtual bool WetAt(float hour) => false;

    public virtual void Tells(float seconds, ref CrewSeen seen) { }

    public float SecondsAt(float skyHour) => WalkedTime.Clock(skyHour) * secondsAnHour;

    public float HourAt(float seconds) => WalkedTime.Sky(seconds / secondsAnHour);
}
