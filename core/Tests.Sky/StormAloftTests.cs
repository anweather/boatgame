using NUnit.Framework;
using UnityEngine;

// A storm from over the clouds (StormAloft): its younger towers stand where the storm and the clock put them, never leap but where they are out of sight, and rise toward it; the floor of cloud heaves most in the arc before it; a flash climbs from low to high in three strokes, is whole at its first and gone by the time the picture is held again; only its own veils are taken off the map; and nothing of it is asked for from the sea.
public class StormAloftTests
{
    static readonly Vector4 Storm = new(14000f, 2000f, 4500f, 1f), Life = new(1f, 1f, 1f, 0f);
    static readonly Vector2 Way = new Vector2(-0.9f, 0.4f).normalized;
    const float Base = 1500f, Top = 10050f;

    static Vector4[] At(double clock)
    {
        var into = new Vector4[StormAloft.Turrets];
        Assert.That(StormAloft.Stand(Storm, Life, Way, StormAloft.Slice(Storm), clock, Base, Top, into), Is.EqualTo(StormAloft.Turrets));
        return into;
    }

    [Test]
    public void TheYoungerTowersStandWhereTheClockPutsThemForEveryone() => Assert.That(At(12345.6), Is.EqualTo(At(12345.6)));

    [Test]
    public void NoTowerLeapsWhileItCanBeSeen()
    {
        for (double clock = 0.0; clock < 2000.0; clock += 0.5)
        {
            Vector4[] now = At(clock), next = At(clock + 0.5);
            for (int k = 0; k < StormAloft.Turrets; k++)
            {
                float moved = new Vector2(next[k].x - now[k].x, next[k].y - now[k].y).magnitude;
                if (moved < 40f) Assert.That(Mathf.Abs(next[k].w - now[k].w), Is.LessThan(60f), $"tower {k} at {clock}");
                else Assert.That(next[k].z, Is.LessThan(60f), $"tower {k} begins again out of sight at {clock}");
            }
        }
    }

    [Test]
    public void TheLineBehindIsTallerTheNearerItStands()
    {
        var into = At(700.0);
        for (int a = 0; a < StormAloft.Flank; a++)
            for (int b = 0; b < StormAloft.Flank; b++)
                if (into[b].z > 60f && Off(into[a]) < Off(into[b]) - 1f) Assert.That(into[a].w, Is.GreaterThan(into[b].w));
        for (int k = 0; k < StormAloft.Flank; k++) Assert.That(Vector2.Dot(new Vector2(into[k].x - Storm.x, into[k].y - Storm.y), Way), Is.LessThan(0f), "behind it");
    }

    static float Off(Vector4 tower) => new Vector2(tower.x - Storm.x, tower.y - Storm.y).magnitude;

    [Test]
    public void ThoseAheadStandHigherThanATownAt2250Metres()
    {
        float most = 0f;
        for (double clock = 0.0; clock < StormAloft.AheadRisesIn; clock += 10.0) most = Mathf.Max(most, At(clock)[StormAloft.Flank].w);
        Assert.That(most, Is.GreaterThan(3500f));
    }

    [Test]
    public void TheFloorHeavesMostInTheArcBeforeItAndNotFarOff()
    {
        float Heaved(Vector2 way, float radii) => StormAloft.Heaved(way * (radii * Storm.z), Storm.z, Way, 1f);
        Assert.That(Heaved(Way, StormAloft.ArcAt), Is.GreaterThan(550f));
        Assert.That(Heaved(Way, StormAloft.ArcAt), Is.GreaterThan(3f * Heaved(-Way, StormAloft.ArcAt)));
        Assert.That(Heaved(Way, 4f), Is.LessThan(1f));
    }

    [Test]
    public void AFlashClimbsThroughTheTowerInThreeStrokes()
    {
        var hearts = new Vector4[StormAloft.Hearts];
        var place = new Vector3(15000f, 2100f, 3000f);
        StormAloft.Strike(place, new Vector2(Storm.x, Storm.y), Top, Base, 0.5f, 0f, 1f, hearts);
        Assert.That(hearts[0].w, Is.EqualTo(1f));
        Assert.That(hearts[1].w + hearts[2].w, Is.EqualTo(0f), "the first stroke alone");
        Assert.That(hearts[0].y, Is.LessThan(hearts[1].y));
        Assert.That(hearts[1].y, Is.LessThan(hearts[2].y));
        StormAloft.Strike(place, new Vector2(Storm.x, Storm.y), Top, Base, 0.5f, 0.27f, 1f, hearts);
        Assert.That(hearts[2].w, Is.GreaterThan(hearts[0].w));
        Assert.That(StormAloft.Lit(10.3, 10.0), Is.True);
        Assert.That(StormAloft.Lit(10.7, 10.0), Is.False);
        Assert.That(StormAloft.Lit(10.0, double.NegativeInfinity), Is.False);
    }

    [Test]
    public void OnlyTheStormsOwnVeilsAreTakenOffTheMap()
    {
        const int n = 128;
        var sheets = new uint[n * n];
        System.Array.Fill(sheets, 0x11223344u);
        StormAloft.ClearVeils(sheets, n, -60000f, -60000f, 937.5f, Storm);
        int At(Vector2 xz) => Mathf.FloorToInt((xz.y + 60000f) / 937.5f) * n + Mathf.FloorToInt((xz.x + 60000f) / 937.5f);
        Assert.That(sheets[At(new Vector2(Storm.x, Storm.y))], Is.EqualTo(0x11220000u));
        Assert.That(sheets[At(new Vector2(Storm.x - 30000f, Storm.y))], Is.EqualTo(0x11223344u));
    }

    [Test]
    public void NothingOfItIsAskedForFromTheSeaOrWithNoStormNear()
    {
        Assert.That(StormAloft.Seen(2250f, Base, 1, 1f), Is.True);
        Assert.That(StormAloft.Seen(1.7f, Base, 1, 1f), Is.False);
        Assert.That(StormAloft.Seen(2250f, Base, 0, 1f), Is.False);
        Assert.That(StormAloft.Seen(2250f, Base, 1, 0f), Is.False);
    }

    [Test]
    public void AFlashIsNotHeldBackByThePictureKept()
    {
        Assert.That(CloudSea.Untraced(false, true, true), Is.EqualTo(1f));
        Assert.That(CloudSea.Blend(false, true, 0.15f, true), Is.EqualTo(CloudSea.StruckBlend));
        Assert.That(CloudSea.Untraced(false, true), Is.EqualTo(CloudSea.HeldFromAbove));
    }
}
