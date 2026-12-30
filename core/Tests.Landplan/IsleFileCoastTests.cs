// The valley isle's coast as an island's (#1720, IsleFileGround.Shored): no side of it is straight any more, its corners are rounded, and the valley, the circles its places stand in and its landing are the file's own, cell for cell.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IsleFileCoastTests
{
    const float SideFrom = 850f, StraightMost = 110f, BayLeast = 160f, CornerSquare = 300f;

    static readonly System.Lazy<IsleFileGround> shored = new(() => IsleFileGroundTests.Isle().Shored());

    static IsleFileGround File => IsleFileGroundTests.Isle();

    static float Shore(IsleFileGround ground, Vector2 out_, float along)
    {
        var side = new Vector2(-out_.y, out_.x);
        for (float d = 1290f; d > 0f; d -= 3f)
            if (ground.GroundAt(out_ * d + side * along) != MadeLook.Sea) return d;
        return 0f;
    }

    static float InAndOut(IsleFileGround ground, Vector2 out_, float from)
    {
        var shore = new List<float>();
        for (float a = -SideFrom; a <= SideFrom; a += 25f)
            if (a >= from) shore.Add(Shore(ground, out_, a));
        return shore.Max() - shore.Min();
    }

    [TestCase(-1f, 0f, -850f)]
    [TestCase(0f, 1f, -850f)]
    [TestCase(1f, 0f, -100f)]
    public void ASideThatWasStraightGoesInAndOut(float east, float north, float from)
    {
        float was = InAndOut(File, new Vector2(east, north), from), now = InAndOut(shored.Value, new Vector2(east, north), from);
        TestContext.Out?.WriteLine($"the shore toward {east}, {north} goes in and out by {was:0} m in the file, {now:0} m with the coast on");
        Assert.That(was, Is.LessThan(StraightMost), "the file's straight side");
        Assert.That(now, Is.GreaterThan(BayLeast));
    }

    static float LandInTheCorner(IsleFileGround ground, float east, float north)
    {
        int land = 0, all = 0;
        for (float a = 0f; a < CornerSquare; a += 6f)
            for (float b = 0f; b < CornerSquare; b += 6f, all++)
                if (ground.GroundAt(new Vector2(east * (1130f - a), north * (1130f - b))) != MadeLook.Sea) land++;
        return land / (float)all;
    }

    [TestCase(-1f, 1f)]
    [TestCase(-1f, -1f)]
    public void ACornerIsRounded(float east, float north)
    {
        Assert.That(LandInTheCorner(File, east, north), Is.GreaterThan(0.6f), "the file's corner");
        Assert.That(LandInTheCorner(shored.Value, east, north), Is.LessThan(0.5f));
    }

    [Test]
    public void TheValleyThePlacesAndTheLandingAreTheFilesOwn()
    {
        var landing = new Vector2(219f, -219f);
        int kept = 0;
        for (int y = 0; y < File.h; y++)
            for (int x = 0; x < File.w; x++)
            {
                var p = File.Middle(x, y);
                bool held = Mathf.Abs(p.x) <= 432f && Mathf.Abs(p.y) <= 432f || (p - landing).magnitude < 200f || IsleFileGround.KeptRound.Any(c => new Vector2((p.x - c.middle.x) / c.half.x, (p.y - c.middle.y) / c.half.y).magnitude <= 1f);
                if (!held) continue;
                kept++;
                if (File.HeightOf(x, y) != shored.Value.HeightOf(x, y) || File.LookOf(x, y) != shored.Value.LookOf(x, y)) Assert.Fail($"the ground at {p} is not the file's");
            }
        Assert.That(kept, Is.GreaterThan(500000));
    }

    [Test]
    public void TheIslesFivePlacesStandWhereTheyStood()
    {
        string Places(IsleFileGround ground) => string.Join("; ", ValleyIsleDress.Of(ground).places.Select(p => $"{p.Id} {p.at}"));
        string now = Places(shored.Value.Eased());
        Assert.That(now.Split(';').Length, Is.EqualTo(5));
        Assert.That(now, Is.EqualTo(Places(File.Eased())));
    }

    [Test]
    public void ItIsOneIslandWithSeaAllRoundAndItsBeachRunsOut()
    {
        for (int k = 0; k < File.w; k++)
            foreach (var look in new[] { shored.Value.LookOf(k, 0), shored.Value.LookOf(k, File.h - 1), shored.Value.LookOf(0, k), shored.Value.LookOf(File.w - 1, k) }) Assert.That(look, Is.EqualTo(MadeLook.Sea));
        var eased = shored.Value.Eased();
        int shore = 0, sand = 0;
        for (int y = 2; y < File.h; y += 5)
            for (int x = 2; x < File.w; x += 5)
            {
                eased.Shape(eased.Middle(x, y), out _, out _, out float ashore);
                if (ashore is < 3f or > 9f) continue;
                shore++;
                if (eased.LookOf(x, y) == MadeLook.Beach) sand++;
            }
        TestContext.Out?.WriteLine($"{100f * sand / shore:0} in 100 of the shore is sand");
        Assert.That(sand, Is.GreaterThan(shore * 0.75f));
    }
}
