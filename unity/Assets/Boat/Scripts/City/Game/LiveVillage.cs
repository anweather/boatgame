using System.Collections.Generic;
using UnityEngine;

// A village's people for one day as whoever draws them needs them (VillagePeople): their life, how many seconds an hour of it is, the middle it is lived round, and who wears a hat by day.
public class LiveVillage
{
    public VillageLife life;
    public float secondsAnHour;
    public Vector2 middle;
    public IReadOnlyList<bool> hats;

    public virtual WayGround WaysGround() => null;

    public float SecondsAt(float skyHour) => WalkedTime.Clock(skyHour) * secondsAnHour;

    public float HourAt(float seconds) => WalkedTime.Sky(seconds / secondsAnHour);
}
