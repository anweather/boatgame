// Every town made of the kit's own kinds, laid light (TownLight): what a player on foot is drawn stays within the budget wherever they stand and whichever way they look, the sea's level and the far block within theirs, its rooms cost nothing from the street, and from the sea the far block has the whole town's outline.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TownLightTests
{
    static readonly string[] Towns = TestGroundVillages.Keys.Where(k => TestGroundVillages.Plan(k).buildings.Any(b => b.kit != null)).ToArray();
    static readonly Dictionary<string, TownLight> laid = new();

    static TownLight Of(string key)
    {
        lock (laid) return laid.TryGetValue(key, out var t) ? t : laid[key] = new TownLight(TestGroundVillages.Plan(key), TestGrounds.Of(key).Height);
    }

    [TestCaseSource(nameof(Towns))]
    public void OnFootItIsWithinItsBudgetWhereverOneStands(string key)
    {
        var town = Of(key);
        var ground = TestGrounds.Of(key);
        int most = 0;
        for (float x = town.lo.x; x <= town.hi.x; x += 11f)
            for (float z = town.lo.z; z <= town.hi.z; z += 11f)
                for (int turn = 0; turn < 360; turn += 40)
                    most = Mathf.Max(most, town.InSight(new Vector3(x, Mathf.Max(0f, ground.Height(x, z)) + TownLight.EyeHigh, z), Quaternion.Euler(0f, turn, 0f) * Vector3.forward).triangles);
        TestContext.Out?.WriteLine($"{key}: {most} at most");
        Assert.LessOrEqual(most, TownLight.SightMost);
    }

    [TestCaseSource(nameof(Towns))]
    public void FromTheSeaItIsFarLess(string key)
    {
        var town = Of(key);
        Assert.LessOrEqual(town.wider.Concat(town.groups).Sum(g => g.Triangles(TownLight.Drawn.Length - 1)), TownLight.SeaLevelMost);
        Assert.That(town.BlockTriangles, Is.InRange(1000, TownLight.FarMost));
    }

    [TestCaseSource(nameof(Towns))]
    public void ItsRoomsAreDrawnOnlyFromWithinOrBeforeADoor(string key)
    {
        foreach (var h in Of(key).homes.Where(h => h.doors.Count > 0 && h.rooms.Count > 0))
        {
            var (at, front) = h.doors[0];
            Assert.IsTrue(h.Drawn(h.Middle), "within");
            Assert.IsTrue(h.Drawn(at + front * 3f), "before the door");
            Assert.IsFalse(h.Drawn(at + front * 40f), "down the street");
        }
    }

    static float[] Outline(IEnumerable<KitMesh.Skin> skins, Vector3 eye, Vector3 way, int across, float wide)
    {
        var top = new float[across];
        var side = Vector3.Cross(Vector3.up, way);
        foreach (var k in skins)
            for (int f = 0; f < k.triangles.Count; f += 3)
            {
                var p = new Vector2[3];
                for (int c = 0; c < 3; c++)
                {
                    var to = k.vertices[k.triangles[f + c]] - eye;
                    float z = Vector3.Dot(to, way);
                    p[c] = new Vector2((Vector3.Dot(to, side) / z / wide + 0.5f) * across, to.y / z);
                }
                for (int c = 0; c < 3; c++)
                {
                    var (a, b) = p[c].x < p[(c + 1) % 3].x ? (p[c], p[(c + 1) % 3]) : (p[(c + 1) % 3], p[c]);
                    for (int i = Mathf.Max(0, Mathf.CeilToInt(a.x)); i <= Mathf.Min(across - 1, Mathf.FloorToInt(b.x)); i++) top[i] = Mathf.Max(top[i], Mathf.Lerp(a.y, b.y, (i - a.x) / Mathf.Max(1e-5f, b.x - a.x)));
                }
            }
        return top;
    }

    [TestCaseSource(nameof(Towns))]
    public void ItsFarBlockHasTheTownsOutline(string key)
    {
        var town = Of(key);
        var middle = (town.lo + town.hi) * 0.5f;
        var near = town.groups.SelectMany(g => g.levels[0]).ToList();
        for (int turn = 0; turn < 360; turn += 90)
        {
            var way = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            float away = TownLight.SeaTo + (town.hi - town.lo).magnitude * 0.5f, wide = (town.hi - town.lo).magnitude / away;
            var eye = new Vector3(middle.x, 2.5f, middle.z) - way * away;
            var whole = Outline(near, eye, way, 600, wide);
            var block = Outline(town.block, eye, way, 600, wide);
            float dot = KitThinning.Pixel(1f), off = whole.Zip(block, (a, b) => Mathf.Abs(a - b)).Average() / dot;
            TestContext.Out?.WriteLine($"{key} from {turn}: {off:0.0} dots off in the mean, the town {whole.Max() / dot:0} high");
            Assert.Less(off, 5f, $"from {turn}");
        }
    }
}
