// The end walls under a roof of shingles (#1794): every spot of the gable up to the roof's underside has wall in it, however far the roof is bent, so no sky is seen between the two.
using NUnit.Framework;
using UnityEngine;

[TestFixture]
public sealed class GablesReachTheRoofTests
{
    const float Wide = 5.4f, Deep = 6.6f, Eaves = 2f;

    [Test]
    public void NoSkyBetweenAGableAndItsRoof([Values(0.3f, 1f)] float curve, [Values(2, 3, 4)] int bends, [Values(0.6f, 1.35f, 2.2f)] float rise, [Values(true, false)] bool ridgeAlongZ)
    {
        var r = new KitRecipe("giant", "roof", BuildingRole.House, false, 10f, 10f, 1);
        KitParts.ShingleRoof(r, CityLooks.Log, CityLooks.OldPlait, Vector3.up * Eaves, Wide, Deep, rise, ridgeAlongZ, curve, bends);
        float span = ridgeAlongZ ? Wide : Deep, run = ridgeAlongZ ? Deep : Wide;
        var wall = r.near.FindAll(s => s.look == CityLooks.OldPlait);
        foreach (float along in new[] { 0.08f, run - 0.08f })
            for (float across = span * 0.03f; across < span * 0.97f; across += 0.05f)
                for (float y = 0.03f; y < Under(across, span, rise, curve, bends) - 0.03f; y += 0.05f)
                {
                    var p = ridgeAlongZ ? new Vector3(across, Eaves + y, along) : new Vector3(along, Eaves + y, across);
                    Assert.IsTrue(wall.Exists(s => Holds(s, p)), $"sky at {across:0.00} across, {y:0.00} up");
                }
    }

    static float Under(float across, float span, float rise, float curve, int bends)
    {
        float t = (1f - Mathf.Abs(across / span * 2f - 1f)) * bends;
        int b = Mathf.Min(bends - 1, Mathf.FloorToInt(t));
        float At(int k) => rise * Mathf.Lerp((float)k / bends, Mathf.Sin((float)k / bends * Mathf.PI * 0.5f), curve);
        return Mathf.Lerp(At(b), At(b + 1), t - b);
    }

    static bool Holds(KitSolid s, Vector3 p)
    {
        var d = Quaternion.Inverse(s.turn) * (p - s.at);
        float x = Mathf.Abs(d.x / s.size.x), y = d.y / s.size.y;
        if (Mathf.Abs(y) > 0.5f || Mathf.Abs(d.z) > s.size.z * 0.5f) return false;
        return s.shape == SolidShape.Prism ? x <= (0.5f - y) * 0.5f : x <= 0.5f;
    }
}
