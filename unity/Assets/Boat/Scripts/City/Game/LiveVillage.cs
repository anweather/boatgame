using System.Collections.Generic;
using UnityEngine;

// A village's people for one day as whoever draws them needs them (VillagePeople): their life, how many seconds an hour of it is, the middle it is lived round, and who wears a hat by day; and what its weather has to ask of it (-village-weather, VillageRain, VillageFog, NoneThrough): the way from one place to another, how high the ground is, each one's door, what is a roof, and who takes what in.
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

    public float SecondsAt(float skyHour) => WalkedTime.Clock(skyHour) * secondsAnHour;

    public float HourAt(float seconds) => WalkedTime.Sky(seconds / secondsAnHour);
}
