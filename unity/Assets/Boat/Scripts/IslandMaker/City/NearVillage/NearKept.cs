using System.Collections.Generic;
using UnityEngine;

// What a crew has given back to whoever it was for on the near isle (Finds, FindSort.Give; -three-hours) and is seen there from then on: a board on two posts by that one's door (Beside: clear of the walls and what leans on them, the ways and the door itself, its front the way the home's is), put up with the first thing, with as many of them side by side as were brought, Most at the most. How many is the count of what was given (FoundThings.Given), which every machine and every save has already, so nothing is sent or kept for it.
public static class NearKept
{
    public const int Most = 3;
    const int AWay = 24, Rounds = 20;
    const float Farther = 0.2f;
    public const float Up = 0.92f, Long = 1.3f, Deep = 0.3f, Thick = 0.05f, OffTheDoor = 1.2f, Farthest = OffTheDoor + Farther * Rounds, OffAWall = 0.75f, OffAWay = 0.9f, Apart = 0.42f, OffTheHut = 1.45f;

    public static readonly Find[] Given = { Find.CarvedTern, Find.RopeFid, Find.ShellString, Find.CountCord };

    public static HomeHut HomeOf(HomeVillagePlan plan, Find find)
    {
        int who = System.Array.FindIndex(NearVillageFolk.People, p => p.name == Finds.Of(find).to);
        return plan.huts.Find(h => h.index == NearVillageFolk.People[who].hut);
    }

    static bool InAWall(NearSolids.Box b, Vector2 at)
    {
        var off = Quaternion.Inverse(b.turn) * new Vector3(at.x - b.middle.x, 0f, at.y - b.middle.z);
        return Mathf.Abs(off.x) < b.size.x * 0.5f + OffAWall && Mathf.Abs(off.z) < b.size.z * 0.5f + OffAWall;
    }

    static bool OnAWay(HomeVillagePlan plan, Vector2 at)
    {
        foreach (var w in plan.ways)
            for (int k = 1; k < w.line.Length; k++)
                if (WornNet.Segment(at, w.line[k - 1], w.line[k]) < w.wide * 0.5f + OffAWay) return true;
        return false;
    }

    static bool Clear(HomeVillagePlan plan, IReadOnlyList<NearSolids.Box> solids, Vector2 at)
    {
        if (OnAWay(plan, at)) return false;
        foreach (var b in solids)
            if (InAWall(b, at)) return false;
        foreach (var h in plan.huts)
            if ((h.DoorOut - at).magnitude < OffTheDoor || h.Outside(at) < OffTheHut) return false;
        return true;
    }

    public static (Vector3 at, float turn)? Beside(HomeVillagePlan plan, IReadOnlyList<NearSolids.Box> solids, Find find)
    {
        var home = HomeOf(plan, find);
        for (int k = 0; k < Rounds * AWay; k++)
        {
            var at = home.DoorOut + HomeVillageSite.Compass(360f / AWay * (k % AWay)) * (OffTheDoor + Farther * (k / AWay));
            if (!Clear(plan, solids, at)) continue;
            return (new Vector3(at.x, plan.Ground(at), at.y), home.doorTo);
        }
        return null;
    }

    public static float SlotAt(int k, int many) => (k - (many - 1) * 0.5f) * Apart;

    public static KitRecipe Of(Find find, int times)
    {
        int many = Mathf.Min(times, Most);
        var r = KitRecipe.Made("plain", "given back: " + find, 0f, 0f);
        r.Begin(KitPart.Tub, CityLooks.Drift);
        foreach (float x in new[] { -Long * 0.4f, Long * 0.4f }) HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(x, -0.4f, 0f), new Vector3(x, Up - Thick, 0f), 0.09f);
        StiltParts.Slat(r, CityLooks.Drift, new Vector3(-Long * 0.5f, Up - Thick * 0.5f, 0f), new Vector3(Long * 0.5f, Up - Thick * 0.5f, 0f), Deep, Thick, Vector3.up);
        for (int k = 0; k < many; k++) FindPieces.Lay(r, find, new Vector3(SlotAt(k, many), Up + FindPieces.Thick(find) * 0.5f, 0f), Quaternion.Euler(0f, 14f * (k - 1), 0f));
        return r;
    }
}
