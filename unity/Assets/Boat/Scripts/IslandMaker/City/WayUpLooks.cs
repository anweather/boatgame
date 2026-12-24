using UnityEngine;

// What the way up to the city above the clouds is made of (WayUpWorks, WayUpTrees, WayUpHarbour, WayUpTown): its looks by name, and the two ways its pieces are handed in: one made where it stands, or one made once and stood again wherever it is asked for.
public delegate void WayUpPut(string name, Vector3 at, System.Action<KitRecipe, Grown, Vector3> draw);

public delegate void WayUpAgain(string name, Vector3 at, float turn, System.Action<KitRecipe, Grown> draw);

public static class WayUpLooks
{
    public const string Bark = CityLooks.TreeBark, OldBark = CityLooks.OldLog, Needle = CityLooks.LeafDeep, Fern = CityLooks.Herb, FernPale = CityLooks.LeafLight, Beard = CityLooks.DryLeaf, Moss = CityLooks.Moss, Iron = CityLooks.HullTar, Step = PeakParts.Stone, StepDark = PeakParts.Deep, StepPale = PeakParts.Bare, Dry = CityLooks.Travertine, DryDark = CityLooks.AshStone, DryPale = CityLooks.PumiceWarm;

    public static float U(int k, int n, int salt) => PeakParts.U(k, n, salt);

    public static void Block(KitRecipe r, string look, Vector3 middle, Vector3 size, Quaternion turn) => r.near.Add(new KitSolid(SolidShape.Box, look, -1, middle, size, turn, 0));
}
