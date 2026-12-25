using System.Collections.Generic;
using UnityEngine;

// The ship with a village in her, heard (what one hears; #1631), from what is told (PeopleCarried), the clock and the ship: every foot on the gangway's plank as twenty-four go up it, one after another, each by their own weight, the plank lower in its middle than at its ends; where they land, each foot through the shallows; at night, while she lies still, the children asleep under the sail, each breathing at their own pace, to be heard only by whoever sits down beside them; and her cable, taking up her weight and letting it go. Feet in the ship's or the world's frame as they are handed in; breaths in the ship's.
public static class AboardHeard
{
    public const float PlankShare = 0.72f, AStep = 0.52f, BreathEvery = 3.7f, CableEvery = 13f, StillUnder = 0.6f, MostStep = 0.5f, Hundred = 65f, WadesFrom = 0.06f;

    public static readonly Vector3 Bow = new(0f, ShipPlan.ForeDeck + 0.4f, ShipPlan.Bow - 1f);

    public static int Steps(float plank) => Mathf.Max(3, Mathf.RoundToInt(plank / AStep));

    public static void Plank(PeopleCarried told, Vector3 foot, Vector3 head, double from, double to, List<HeardThing> heard)
    {
        if (to <= from || to - from > MostStep) return;
        float takes = PeopleCarried.UpTheGangway * PlankShare;
        int steps = Steps((head - foot).magnitude);
        for (int i = 0; i < told.people.Length; i++)
        {
            var p = told.people[i];
            if (p.where != CarriedAt.Boarding || to < p.gate || from > p.gate + takes) continue;
            int was = Mathf.FloorToInt((float)(from - p.gate) / takes * steps), now = Mathf.FloorToInt((float)(to - p.gate) / takes * steps);
            if (now <= was || now >= steps) continue;
            float along = (now + 0.5f) / steps, weighs = CarryPlan.Weighs(i) / Hundred, bends = Mathf.Sin(Mathf.PI * along);
            heard.Add(new HeardThing { name = HeardHere.Plank, at = Vector3.Lerp(foot, head, along), loud = Mathf.Clamp01(0.45f + 0.5f * weighs) * (0.85f + 0.15f * Seeded.Unit(i, now, 7241)), pitch = (1.14f - 0.16f * bends) * Mathf.Lerp(1.18f, 0.94f, Mathf.Clamp01(weighs)) * (0.97f + 0.06f * Seeded.Unit(i, now, 7242)) });
        }
    }

    public static bool Wades(LiveNow n, float was, float deep) => n.walks && deep > WadesFrom && n.act != null && n.act.seconds > 0f && n.actTime > was && n.actTime - was < MostStep && Mathf.Floor(n.actTime / n.act.seconds * 2f) > Mathf.Floor(was / n.act.seconds * 2f);

    public static HeardThing Wading(int who, LiveNow n, float deep)
    {
        int step = Mathf.FloorToInt(n.actTime / n.act.seconds * 2f);
        return new HeardThing { name = HeardHere.Shallows, at = n.at + Vector3.up * deep, loud = Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(deep / 0.6f)) * (0.75f + 0.25f * Seeded.Unit(who, step, 7245)), pitch = Mathf.Lerp(1.2f, 0.85f, Mathf.Clamp01(deep / 0.8f)) * (0.95f + 0.1f * Seeded.Unit(who, step, 7246)) };
    }

    public static void Asleep(PeopleCarried told, double from, double to, List<HeardThing> heard)
    {
        if (to <= from || to - from > MostStep || told.now != DeckHours.Night) return;
        for (int i = 0; i < told.people.Length; i++)
        {
            if (!told.InTheShip(i) || CarryPlan.AgeOf(i) != AgeBand.Child) continue;
            var lies = CarryPlan.SeatOf(i, DeckHours.Night);
            if (!lies.Lies || !Uneven.Between(1631 + i, from, to, BreathEvery + 0.5f * Seeded.Unit(i, 7243), 0.14f, out long n)) continue;
            heard.Add(new HeardThing { name = HeardHere.Asleep, at = lies.at + Vector3.up * 0.15f, loud = 0.7f + 0.3f * Uneven.Of(1631 + i, n, 1), pitch = 0.9f + 0.25f * Seeded.Unit(i, 7244) });
        }
    }

    public static void Cable(Vector3 bow, float speed, double from, double to, List<HeardThing> heard)
    {
        if (speed > StillUnder || to - from > MostStep || !Uneven.Between(1632, from, to, CableEvery, 0.8f, out long n)) return;
        heard.Add(new HeardThing { name = HeardHere.Cable, at = bow, loud = 0.6f + 0.4f * Uneven.Of(1632, n, 1), pitch = 0.9f + 0.2f * Uneven.Of(1632, n, 2) });
    }
}
