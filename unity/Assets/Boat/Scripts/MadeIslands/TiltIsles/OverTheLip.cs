using System.Collections.Generic;
using UnityEngine;

// What is thrown over an edge in the wind that comes up it (brief 441, LipWind), in metres and seconds: a thing falls through still air at its own pace (Falls), and the air takes it along the sooner the lighter it is. So a leaf, a feather or a scrap of cloth falls, stops, comes up again over one's head and lands in the meadow behind; a stone falls and is counted to the white on the water. Rolls nothing: the same throw in the same wind ends at the same place.
public static class OverTheLip
{
    public const float Leaf = 1.3f, Feather = 0.7f, Cloth = 1.7f, Stone = 70f, Turf = 1.5f, G = 9.81f, Tick = 0.02f, Longest = 90f;

    public struct Flown
    {
        public List<Vector3> at;
        public float seconds, lowest, highest;
        public bool onLand;
        public Vector3 End => at[at.Count - 1];
    }

    public static Flown Of(ILip edge, LipWind wind, Vector2 open, float falls, Vector3 from, Vector3 thrown)
    {
        var flown = new Flown { at = new List<Vector3> { from }, lowest = from.y, highest = from.y };
        Vector3 p = from, v = thrown;
        for (float t = 0f; t < Longest; t += Tick)
        {
            var past = v - wind.At(p, open);
            v += (new Vector3(0f, -G, 0f) - past * (G * past.magnitude / (falls * falls))) * Tick;
            if (past.magnitude * G * Tick > falls * falls) v = wind.At(p, open) + new Vector3(0f, -falls, 0f);
            p += v * Tick;
            flown.at.Add(p);
            flown.seconds = t + Tick;
            (flown.lowest, flown.highest) = (Mathf.Min(flown.lowest, p.y), Mathf.Max(flown.highest, p.y));
            var flat = new Vector2(p.x, p.z);
            if (p.y <= 0f) return flown;
            if (edge.Behind(flat) <= 0f || p.y > edge.TopAt(flat)) continue;
            if (p.y < edge.TopAt(flat) - Turf)
            {
                p += new Vector3(edge.Outward(flat).x, 0f, edge.Outward(flat).y) * (edge.Behind(flat) + 0.05f);
                continue;
            }
            flown.onLand = true;
            return flown;
        }
        return flown;
    }
}
