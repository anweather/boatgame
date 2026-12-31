// Every town made of the kit's own kinds, laid light (TownLight): what a player on foot is drawn stays within the budget wherever they stand and whichever way they look, the sea's level and the far block within theirs, its rooms cost nothing from the street, and from the sea the far block has the whole town's outline, each dot of a screen counted as drawn when more than half of it is (a rope thinner than that, or a gull, is no outline), over the ground it stands on.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TownsOfTheKitTests
{
    public static readonly string[] Towns =
    {
        "fjord-town", "stilt-quarter", "stilt-quarter-low", "cap-landing", "hulk-landing", "hulk-landing-crest", "hulk-landing-trough", "giant-landing",
        "rookery-landing", "cone-landing", "chalk-quarter", "chalk-quarter-1", "chalk-quarter-3", "chalk-quarter-4", "chalk-quarter-5", "salt-quarter",
        "bone-landing", "peak-crown", "peak-hanging", "peak-foot", "peak-low-landing", "peak-high-landing",
    };

    static readonly HashSet<string> StandsOnlyOnceItsIslandIsLaid =
        new[] { HomeVillageMade.Places, HomeVillageAfter.Places, IslandHomePlaces.Places, NearVillageMade.Places }.SelectMany(p => p).Select(p => p.key).ToHashSet();

    [Test]
    public void EveryTownMadeOfTheKitsOwnKindsIsInTheListLaidLight() =>
        CollectionAssert.AreEqual(TestGroundVillages.Keys.Where(k => !StandsOnlyOnceItsIslandIsLaid.Contains(k) && TestGroundVillages.Plan(k).buildings.Any(b => b.kit != null)), Towns);
}

[TestFixtureSource(typeof(TownsOfTheKitTests), nameof(TownsOfTheKitTests.Towns))]
public class TownLightTests
{
    readonly string key;
    TownLight town;

    public TownLightTests(string key) => this.key = key;

    [OneTimeSetUp]
    public void Lay() => town = new TownLight(TestGroundVillages.Plan(key), TestGrounds.Of(key).Height);

    [OneTimeTearDown]
    public void LetGo() => town = null;

    [Test]
    public void OnFootItIsWithinItsBudgetWhereverOneStands()
    {
        var ground = TestGrounds.Of(key);
        int most = 0;
        for (float x = town.lo.x; x <= town.hi.x; x += 11f)
            for (float z = town.lo.z; z <= town.hi.z; z += 11f)
                for (int turn = 0; turn < 360; turn += 40)
                    most = Mathf.Max(most, town.InSight(new Vector3(x, Mathf.Max(0f, ground.Height(x, z)) + TownLight.EyeHigh, z), Quaternion.Euler(0f, turn, 0f) * Vector3.forward).triangles);
        TestContext.Out?.WriteLine($"{key}: {most} at most");
        Assert.LessOrEqual(most, TownLight.SightMost);
    }

    [Test]
    public void FromTheSeaItIsFarLess()
    {
        Assert.LessOrEqual(town.wider.Concat(town.groups).Sum(g => g.Triangles(TownLight.Drawn.Length - 1)), TownLight.SeaLevelMost);
        Assert.That(town.BlockTriangles, Is.InRange(PlaceList.Find(key)?.standsOn == null ? 1000 : 300, TownLight.FarMost));
    }

    [Test]
    public void ItsRoomsAreDrawnOnlyFromWithinOrBeforeADoor()
    {
        foreach (var h in town.homes.Where(h => h.doors.Count > 0 && h.rooms.Count > 0))
        {
            var (at, front) = h.doors[0];
            Assert.IsTrue(h.Drawn(h.Middle), "within");
            Assert.IsTrue(h.Drawn(at + front * 3f), "before the door");
            Assert.IsFalse(h.Drawn(at + front * 40f), "down the street");
        }
    }

    const int Fine = 3;

    static float[] Outline(IEnumerable<KitMesh.Skin> skins, Vector3 eye, Vector3 way, float wide, float high)
    {
        float dot = KitThinning.Pixel(1f);
        int across = Mathf.CeilToInt(wide / dot), up = Mathf.CeilToInt(high / dot);
        var drawn = new bool[across * Fine, up * Fine];
        var side = Vector3.Cross(Vector3.up, way);
        foreach (var k in skins)
            for (int f = 0; f < k.triangles.Count; f += 3)
            {
                var p = new Vector2[3];
                for (int c = 0; c < 3; c++)
                {
                    var to = k.vertices[k.triangles[f + c]] - eye;
                    float z = Vector3.Dot(to, way);
                    p[c] = new Vector2((Vector3.Dot(to, side) / z + wide * 0.5f) / dot * Fine, to.y / z / dot * Fine);
                }
                float Turn(Vector2 a, Vector2 b, float x, float y) => (b.x - a.x) * (y - a.y) - (b.y - a.y) * (x - a.x);
                for (int x = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(p[0].x, Mathf.Min(p[1].x, p[2].x)))); x <= Mathf.Min(across * Fine - 1, Mathf.FloorToInt(Mathf.Max(p[0].x, Mathf.Max(p[1].x, p[2].x)))); x++)
                    for (int y = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(p[0].y, Mathf.Min(p[1].y, p[2].y)))); y <= Mathf.Min(up * Fine - 1, Mathf.FloorToInt(Mathf.Max(p[0].y, Mathf.Max(p[1].y, p[2].y)))); y++)
                    {
                        float a = Turn(p[0], p[1], x, y), b = Turn(p[1], p[2], x, y), c = Turn(p[2], p[0], x, y);
                        if (a >= 0f && b >= 0f && c >= 0f || a <= 0f && b <= 0f && c <= 0f) drawn[x, y] = true;
                    }
            }
        var top = new float[across];
        for (int x = 0; x < across; x++)
            for (int y = up - 1; y >= 0 && top[x] == 0f; y--)
            {
                int n = 0;
                for (int i = 0; i < Fine * Fine; i++)
                    if (drawn[x * Fine + i % Fine, y * Fine + i / Fine]) n++;
                if (2 * n > Fine * Fine) top[x] = y + 1;
            }
        return top;
    }

    static float[] OverGround(float[] top, ITestGround ground, Vector3 eye, Vector3 way, float wide, float from, float to)
    {
        float dot = KitThinning.Pixel(1f);
        var side = Vector3.Cross(Vector3.up, way);
        return top.Select((t, i) =>
        {
            float across = (i + 0.5f) * dot - wide * 0.5f;
            for (float z = from; z <= to; z += 4f)
            {
                var at = eye + (way + side * across) * z;
                t = Mathf.Max(t, (ground.Stands(at.x, at.z) - eye.y) / z / dot);
            }
            return t;
        }).ToArray();
    }

    TownLight WithoutWhatMoves()
    {
        if (key != PeakCrown.Key) return town;
        var plan = PeakCrown.Settlement();
        var names = PeakWorks.Moving.Select(m => m.piece).ToHashSet();
        plan.pieces.RemoveAll(p => names.Contains(p.recipe.type));
        return new TownLight(plan, TestGrounds.Of(key).Height);
    }

    bool HangsInTheAir => key == PeakCrown.Key;

    [Test]
    public void ItsFarBlockHasTheTownsOutline()
    {
        var town = WithoutWhatMoves();
        var middle = (town.lo + town.hi) * 0.5f;
        var near = town.groups.SelectMany(g => g.levels[0]).ToList();
        for (int turn = 0; turn < 360; turn += 90)
        {
            var way = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            float away = TownLight.SeaTo + (town.hi - town.lo).magnitude * 0.5f, wide = (town.hi - town.lo).magnitude / away;
            var eye = new Vector3(middle.x, 2.5f, middle.z) - way * away;
            float high = town.hi.y / TownLight.SeaTo;
            float half = (town.hi - town.lo).magnitude * 0.5f;
            float[] Over(IEnumerable<KitMesh.Skin> skins) => OverGround(Outline(skins, eye, way, wide, high), TestGrounds.Of(key), eye, way, wide, away - half, away + half);
            var whole = Over(near);
            var block = Over(town.block);
            var rock = OverGround(new float[whole.Length], TestGrounds.Of(key), eye, way, wide, away - half, away + half);
            float off = whole.Zip(block, (a, b) => Mathf.Abs(a - b)).Where((_, i) => !HangsInTheAir || rock[i] > 0f).Average();
            TestContext.Out?.WriteLine($"{key} from {turn}: {off:0.0} dots off in the mean ({town.BlockTriangles} triangles), the town {whole.Max():0} high");
            Assert.Less(off, 5f, $"from {turn}");
        }
    }
}
