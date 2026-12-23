using System.Collections.Generic;
using UnityEngine;

// A village's people for one day as whoever draws them needs them (VillagePeople): their life, how many seconds an hour of it is, the middle it is lived round, and who wears a hat by day; and, for a village whose people talk (VillageTalk), who they are to the talk (Folk), which day it is, whether they say why they are about, when it is wet, and what they can tell of their own days.
public class LiveVillage
{
    public VillageLife life;
    public float secondsAnHour;
    public Vector2 middle;
    public IReadOnlyList<bool> hats;

    public virtual Folk Folk => null;

    public virtual int Day => 0;

    public virtual bool SaysWhy => false;

    public virtual bool WetAt(float hour) => false;

    public virtual void Tells(float seconds, ref CrewSeen seen) { }

    public float SecondsAt(float skyHour) => WalkedTime.Clock(skyHour) * secondsAnHour;

    public float HourAt(float seconds) => WalkedTime.Sky(seconds / secondsAnHour);
}
