using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;

// A bed for everybody of a house on the ordinary islands: the beds its own people furnished it with, each for as many as it takes, and for whoever has none a plaited mat laid down flat where the floor is free, along a wall, far from the door and off the fire (RoomFloor). A bed on the roof counts for nobody, for it rains.
public static class HouseMats
{
    public const string Mat = "sleeping mat", OnTheRoof = "bed under the sky";
    public const int Two = 2;
    static readonly string[] cloths = { CityLooks.Indigo, CityLooks.Saffron, CityLooks.LeafDeep, CityLooks.Madder };

    const int Remembers = 400;
    static readonly ConcurrentDictionary<(string, int, float, float, int), List<(RoomFloor.Mat mat, float up)>> known = new();

    public static bool Counts(KitRest rest) => rest.lying && rest.piece != OnTheRoof;

    public static int Beds(KitRecipe r)
    {
        int takes = 0;
        foreach (var rest in r.rests) if (Counts(rest)) takes += Mathf.Max(1, rest.takes);
        return takes;
    }

    public static int Wanted(int missing) => missing <= 2 ? Mathf.Max(0, missing) : 1 + missing / 2;

    public static int Lay(KitRecipe r, int people, System.Func<KitRecipe> alike)
    {
        int missing = people - Beds(r);
        if (missing <= 0 || r.rooms.Count == 0 || r.rests.Exists(rest => rest.piece == Mat)) return 0;
        var key = (r.type, r.seed, r.frontage, r.depth, people);
        if (!known.TryGetValue(key, out var mats))
        {
            var floor = new RoomFloor(alike());
            mats = floor.Mats(Wanted(missing)).ConvertAll(m => (m, floor.High(m.at)));
            if (known.Count > Remembers) known.Clear();
            known[key] = mats;
        }
        for (int k = 0; k < mats.Count; k++) Lay(r, mats[k].up, mats[k].mat, k);
        return mats.Count;
    }

    static void Lay(KitRecipe r, float up, RoomFloor.Mat mat, int k)
    {
        Vector2 at = mat.at, feet = mat.along;
        float facing = Mathf.Atan2(feet.x, feet.y) * Mathf.Rad2Deg;
        var turn = Quaternion.Euler(0f, facing, 0f);
        Vector3 On(float x, float y, float z) => new Vector3(at.x, up, at.y) + turn * new Vector3(x, y, z);
        float half = mat.length * 0.5f, side = mat.wide * 0.5f;
        string cloth = cloths[(int)(Seeded.Unit(r.seed, k, 14941) * cloths.Length) % cloths.Length];
        r.Within = true;
        r.Begin(KitPart.Plank, CityLooks.Mat);
        r.Add(SolidShape.Box, CityLooks.Mat, On(0f, 0.015f, 0f), new Vector3(side * 2f, 0.03f, half * 2f), turn);
        r.Add(SolidShape.Box, CityLooks.Pandanus, On(side - 0.05f, 0.032f, 0f), new Vector3(0.05f, 0.008f, half * 2f), turn);
        r.Add(SolidShape.Box, CityLooks.Pandanus, On(0.05f - side, 0.032f, 0f), new Vector3(0.05f, 0.008f, half * 2f), turn);
        r.Add(SolidShape.Round, CityLooks.Linen, On(0f, 0.08f, 0.14f - half), new Vector3(0.13f, side * 1.3f, 0.13f), turn * Quaternion.Euler(0f, 0f, 90f));
        r.Add(SolidShape.Box, cloth, On(0f, 0.05f, half - 0.2f), new Vector3(side * 1.6f, 0.04f, 0.3f), turn * Quaternion.Euler(0f, 7f, 0f));
        r.Within = false;
        r.rests.Add(new KitRest(On(0f, 0.04f, 0f), facing, RestPose.Lying, Two, Mat));
    }
}
