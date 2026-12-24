using UnityEngine;

// The water the town combs out of the cloud (brief 312), hour by hour: what the nets on the crown give in the hours when the cloud rises over it (the evening; a little spills over at others), by how much cloud there is and how the wind drives it through, what the town drinks, and what is left in the cistern for the lift. The town drinks first: under DrinkKept the lift rests and one walks. One barrel works all three pitches, for each pitch empties into the next one's cistern below. Litres and hours; the weather is handed in.
public sealed class CloudPeakNets
{
    public const float SquareMetres = 1100f, LitresPerMetreHour = 1.5f, BestWind = 8f, People = 140f, LitresEachDay = 9f, Holds = 12800f, DrinkKept = 3800f, FaintestCloud = 0.12f, RisesFrom = 16f, RisesTill = 21.5f, SpillsElse = 0.08f;

    public const int LongestAsked = 1000;

    public float cistern = Holds;

    public static float Gives(float cloud, float wind)
    {
        float thick = Mathf.Clamp01((cloud - FaintestCloud) / (1f - FaintestCloud));
        float through = Mathf.Clamp01(wind / BestWind);
        return SquareMetres * LitresPerMetreHour * thick * (0.12f + 0.88f * through);
    }

    public static float Risen(float hour) => hour >= RisesFrom && hour <= RisesTill ? 1f : SpillsElse;

    public void Hour(float cloud, float wind, float hour) => cistern = Mathf.Clamp(cistern + Gives(cloud, wind) * Risen(hour) - People * LitresEachDay / 24f, 0f, Holds);

    public int Rides(float litres) => Mathf.Max(0, Mathf.FloorToInt((cistern - DrinkKept) / litres));

    public bool Rests(float litres) => Rides(litres) == 0;

    public bool Ride(float litres)
    {
        if (Rests(litres)) return false;
        cistern -= litres;
        return true;
    }

    public static int DryHoursTillRest(float litres, float ridesADay)
    {
        float each = People * LitresEachDay / 24f + litres * ridesADay / 24f;
        for (int hours = 0; hours < LongestAsked; hours++)
            if (Holds - each * hours - DrinkKept < litres) return hours;
        return LongestAsked;
    }
}
