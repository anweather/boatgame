// The cliff city tied to its hill (707, -city-on-its-hill), laid in world 1 as the scene lays it: its walls and yards stand clear of every other way, every square and every door, hold something at their feet and end on the ground or in the rock; with the switch off not one of them is laid and the houses are what they were; no wall is thicker or higher than a wall there may be.
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

[TestFixture, NonParallelizable, Property("Alone", "gives the game a command line of its own while it runs")]
public sealed class CityOnItsHillTests
{
    static FieldInfo Given => typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);
    static readonly string[] Played = { "Boat", "-land-first", LifeFirst.Flag, CityFloors.Flag, PavedStreets.Flag, SquaresLaid.Flag, "-city-houses-whole", "-gravel-streams", "-island-plants" };

    object before;
    LandFirstStands stands;
    CityBlocks tied, bare;
    HillTies ties;
    System.Func<Vector2, float> ground;

    [OneTimeSetUp]
    public void Laid()
    {
        before = Given.GetValue(null);
        Given.SetValue(null, Played);
        LandFirstStands.HandIn();
        stands = new LandFirstStands("cliff", 1);
        ground = p => Mathf.Max(stands.shape.Height(p), stands.shape.banks.Masonry(p));
        (bare, _) = City();
        Given.SetValue(null, Played.Append(HillLooks.Flag).ToArray());
        (tied, ties) = City();
    }

    [OneTimeTearDown]
    public void TakenBack()
    {
        LandFirst.By = null;
        Given.SetValue(null, before);
    }

    (CityBlocks, HillTies) City()
    {
        var blocks = new CityBlocks();
        foreach (var p in stands.plan.plots) blocks.Add(p, ground, 0f, stands.plan.slip);
        var fronts = new CityFronts();
        fronts.Lay(stands.plan, blocks, ground, 0f);
        return (blocks, fronts.ties);
    }

    IEnumerable<(CityBlocks.Laid laid, Vector3 centre, Vector3 size, Quaternion turn)> Boxes()
    {
        foreach (var (k, boxes) in tied.held)
            if (HillTies.Is(tied.kits[k].recipe))
                foreach (var (centre, size, turn) in boxes) yield return (tied.kits[k], tied.kits[k].corner + tied.kits[k].turn * centre, size, tied.kits[k].turn * turn);
    }

    [Test]
    public void WithoutTheSwitchNothingOfItIsLaid()
    {
        Assert.That(ties, Is.Not.Null);
        Assert.That(bare.kits.Any(k => HillTies.Is(k.recipe)), Is.False);
        Assert.That(tied.kits.Count(k => HillTies.Is(k.recipe)), Is.GreaterThan(200));
        Assert.That(ties.metres, Is.GreaterThan(1000f));
    }

    [Test]
    public void NothingOfItStandsOnAWay()
    {
        foreach (var (laid, centre, size, _) in Boxes())
        {
            var at = new Vector2(centre.x, centre.z);
            foreach (var s in stands.plan.streets)
                if (s.way.points.Count > 1 && s.way.Nearest(at, out float y) < s.way.halfWidth * 0.95f)
                    Assert.That(centre.y - size.y * 0.5f > y + 2f || centre.y + size.y * 0.5f < y + 0.3f, $"{laid.recipe.type} at {at} on {s.name}");
        }
    }

    [Test]
    public void NothingOfItStandsBeforeADoor()
    {
        var boxes = Boxes().ToList();
        foreach (var k in tied.kits.Where(k => k.plot != null))
        {
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            foreach (var d in k.recipe.doors)
            {
                var door = KitOnGround.Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z);
                float y = k.corner.y + d.at.y;
                foreach (var (laid, centre, size, turn) in boxes)
                    foreach (float ahead in new[] { 0.4f, 0.9f })
                    {
                        var p = door + front * ahead;
                        var local = Quaternion.Inverse(turn) * (new Vector3(p.x, y + 1f, p.y) - centre);
                        Assert.That(Mathf.Abs(local.x) < size.x * 0.5f && Mathf.Abs(local.y) < size.y * 0.5f && Mathf.Abs(local.z) < size.z * 0.5f, Is.False, $"{laid.recipe.type} before the door of {k.recipe.type} at {door}");
                    }
            }
        }
    }

    [Test]
    public void EveryWallStandsOnTheGroundOrInTheRock()
    {
        foreach (var (laid, centre, size, turn) in Boxes().Where(b => b.laid.recipe.type is "terrace wall" or HillYards.Wall))
        {
            float foot = (centre + turn * Vector3.down * (size.y * 0.5f)).y;
            Assert.That(foot, Is.LessThan(ground(new Vector2(centre.x, centre.z)) + 0.25f), $"{laid.recipe.type} at {centre} hangs");
        }
        Assert.That(ties.highest, Is.LessThan(HillTies.DeepestStair + HillTies.HoldsMost + 1f));
    }

    [Test]
    public void TheHousesKeepTheirDoorsAndTheirFootprint()
    {
        var was = bare.kits.Where(k => k.plot != null).ToDictionary(k => k.plot);
        foreach (var k in tied.kits.Where(k => k.plot != null))
        {
            Assert.That(k.corner, Is.EqualTo(was[k.plot].corner));
            Assert.That(k.recipe.doors.Select(d => d.at), Is.EqualTo(was[k.plot].recipe.doors.Select(d => d.at)));
            Assert.That(k.recipe.Looks.IsSubsetOf(new HashSet<string>(was.Values.SelectMany(w => w.recipe.Looks)) { RookeryParts.White, CityLooks.TussockOld }), $"{k.recipe.type}: {string.Join(" ", k.recipe.Looks)}");
        }
    }
}
