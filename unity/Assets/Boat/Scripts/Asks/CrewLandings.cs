using System.Collections.Generic;

// Whether one of the crew has just come ashore at a place where others live (TradeInPlay): at another place than they were last seen at, a minute away from one not counting as having left it. Somebody seen for the first time, as after a save is opened there or a friend joins there, has not landed.
public sealed class CrewLandings
{
    public const double LeftAfter = 60.0;

    readonly Dictionary<int, (int place, double at)> ashoreAt = new();

    public void Opened() => ashoreAt.Clear();

    public bool Lands(int who, int place, double now)
    {
        bool seen = ashoreAt.TryGetValue(who, out var was);
        if (place == 0 && was.place != 0 && now >= was.at && now - was.at < LeftAfter) return false;
        ashoreAt[who] = (place, now);
        return seen && place != 0 && was.place != place;
    }
}
