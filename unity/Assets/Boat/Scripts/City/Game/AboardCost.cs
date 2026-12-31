using System.Collections.Generic;
using UnityEngine;

// How near one of the village's people aboard the ship must be to be drawn as what (#1631), beside CrowdCost's for a village ashore: her rooms are drawn only for an eye that can see into them (ShipRooms), and so are the people in them; on her decks few enough stand in front of one to keep the whole bodies to six, and past her lighter shape's distance the baked ones are enough.
public static class AboardCost
{
    public const int MostWhole = 6;
    public const float Near = 7f, ByTheHatch = 3f;

    public static bool Seen(Vector3 feet, Vector3 eye)
    {
        bool under = feet.y < ShipPlan.MainDeck - 0.3f, room = under || feet.y < ShipPlan.MainDeck + 0.3f && (feet.z < ShipPlan.Break || feet.z > ShipPlan.Forecastle);
        if (under && eye.y > ShipPlan.MainDeck && Mathf.Abs(feet.z - (ShipPlan.HatchAft + ShipPlan.HatchFore) * 0.5f) > ByTheHatch) return false;
        return !room || ShipRooms.Drawn(under ? ShipRooms.Lower : feet.z < ShipPlan.Break ? ShipRooms.Stern : ShipRooms.Cabin, eye);
    }

    public static List<CrowdLevel> Levels(IReadOnlyList<float> metres) => Levels(metres, new CrowdLevels(), new List<int>());

    public static List<CrowdLevel> Levels(IReadOnlyList<float> metres, CrowdLevels by, List<int> whole)
    {
        var levels = by.Of(metres);
        whole.Clear();
        for (int i = 0; i < levels.Count; i++)
            if (levels[i] == CrowdLevel.Whole) whole.Add(i);
        CrowdLevels.NearestFirst(metres, whole);
        for (int k = 0; k < whole.Count; k++)
            if (k >= MostWhole || metres[whole[k]] > Near) levels[whole[k]] = CrowdLevel.Baked;
        return levels;
    }

    public static List<PersonAct> Acts()
    {
        var all = new List<PersonAct>(PersonActs.Aboard);
        if (!EmberPot.On) all.RemoveAll(a => a.hands is HandJob.PotClose or HandJob.BlowsLow);
        void Add(PersonAct a)
        {
            if (a != null && !all.Contains(a)) all.Add(a);
        }
        foreach (string name in new[] { "walking", "running away", "carrying a basket", "listening, standing" }) Add(PersonActs.Of(name));
        foreach (var g in new[] { DeckHours.Day, DeckHours.Night, DeckHours.Below })
            for (int i = 0; i < CarryPlan.People; i++)
                foreach (string a in CarryPlan.SeatOf(i, g).acts) Add(VillageLife.ActFor(a, CarryPlan.SeatOf(i, g).posture));
        foreach (var (name, posture) in AboardAlive.Besides) Add(VillageLife.ActFor(name, posture));
        return all;
    }
}
