using System.Collections.Generic;
using UnityEngine;

// The beds of a city's boardwalks (#1794): a street of boards wants its ground cut or laid under it only where the boards lie on it; over mud and water they stand on posts, and a bed there would be a causeway of earth under every walk, so each street keeps the stretches of its bed that lie on land and no other.
public static class BedsOnLand
{
    public const float LiesWithin = 0.3f, Driest = 0.2f;

    public static StreetBeds Of(StreetBeds whole, FirstGround ground)
    {
        var kept = new StreetBeds { byTheMetre = whole.byTheMetre, planned = whole.planned };
        foreach (var bed in whole.All)
        {
            var stretch = new List<Vector3>();
            foreach (var p in bed.path)
            {
                float h = ground.Height(new Vector2(p.x, p.z));
                if (h > Driest && h > p.y - LiesWithin)
                {
                    stretch.Add(p);
                    continue;
                }
                Laid(kept, bed, stretch);
                stretch.Clear();
            }
            Laid(kept, bed, stretch);
        }
        return kept;
    }

    static void Laid(StreetBeds into, StreetBed of, List<Vector3> stretch)
    {
        if (stretch.Count < 2) return;
        var bed = new StreetBed { half = of.half, street = of.street, under = of.under };
        bed.path.AddRange(stretch);
        bed.before.AddRange(stretch);
        bed.stands = new float[stretch.Count];
        into.Add(bed);
    }
}
