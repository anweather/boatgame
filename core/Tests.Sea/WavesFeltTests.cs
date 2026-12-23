using NUnit.Framework;
using UnityEngine;

// The waves as a crew meets them: breaking crests run on at their waves' own speed, down the wind; a sea grows no higher than ten metres however long it blows, and a sea no higher than that is left alone; a great storm's crests strike harder and higher than a gale's; and a wave cast on the sea moves the water while it lasts and leaves nothing behind once it is taken away.
[NonParallelizable]
public class WavesFeltTests
{
    [SetUp, TearDown]
    public void NoCastWaves() => SeaHeightSources.Clear();

    static SeaWaves Swell(float height, float length, Vector2 toward)
    {
        var sea = new SeaWaves();
        sea.Bank(3);
        sea.Set(new float[SeaWaves.BankSize], new SeaWeather { swellHeight = height, swellLength = length, swellToward = toward });
        sea.Advance(0.0);
        return sea;
    }

    [Test]
    public void BreakingCrestsRunOnAtTheirWavesOwnSpeed()
    {
        var run = Breakers.CrestVelocity(Swell(4f, 100f, new Vector2(0f, 1f)));
        Assert.AreEqual(12.5f, run.z, 0.3f, "a hundred-metre wave runs twelve and a half metres a second");
        Assert.AreEqual(0f, run.x, 0.8f, "the swell's way");
        Assert.AreEqual(0f, run.y);
        Assert.AreEqual(run.z * 0.5f, Breakers.CrestVelocity(Swell(1f, 25f, new Vector2(0f, 1f))).z, 0.2f, "one a quarter as long half as fast, whatever its height");
        Assert.AreEqual(Vector3.zero, Breakers.CrestVelocity(new SeaWaves()), "a flat sea");
    }

    [Test]
    public void AGreatStormsCrestsStrikeOnlyWhatFacesThemAndReachFurtherOverAGunwale()
    {
        Assert.AreEqual((1f, BreakingWater.Reach, BreakingWater.Surge), (Breakers.SquareAt(4f), Breakers.ReachAt(4f), Breakers.SurgeAt(4f)), "a gale");
        Assert.AreEqual((3f, BreakingWater.Reach * 8.5f, BreakingWater.Surge * 0.25f), (Breakers.SquareAt(5.5f), Breakers.ReachAt(5.5f), Breakers.SurgeAt(5.5f)), "a great storm");
    }

    [Test]
    public void ASeaGrowsNoHigherThanTenMetres()
    {
        static float Height(float[] energy)
        {
            float sum = 0f;
            foreach (float e in energy) sum += e;
            return Mathf.Sqrt(8f * sum);
        }
        var storm = new[] { 10f, 30f, 10f };
        SeaWaves.Grown(storm);
        Assert.AreEqual(10f, Height(storm), 1e-3f);
        Assert.AreEqual(3f, storm[1] / storm[0], 1e-4f, "every wave of it held alike");
        var fresh = new[] { 1f, 2f };
        SeaWaves.Grown(fresh);
        Assert.AreEqual(new[] { 1f, 2f }, fresh);
    }

    sealed class Cast : ISeaHeightSource
    {
        public Vector3 flow;
        public bool Over(double world) => false;
        public float HeightAt(Vector3 at, double world) => 1f;
        public Vector3 FlowAt(Vector3 at, double world) => flow;
        public bool DrawnRing(double world, out Vector4 place, out Vector4 crest, out Vector4 way, out Vector4 more, out float white)
        {
            place = crest = way = more = Vector4.zero;
            white = 0f;
            return false;
        }
        public float SteepnessAt(Vector3 at, double world) => 0f;
        public float BreaksOver => 0f;
        public Vector3 CrestVelocity => Vector3.zero;
        public DeckBreak Deck => default;
        public void AddAt(Vector3 at, double world, ref SeaSourceSample sample) => sample.height += 1f;
        public bool Misses(Vector3 least, Vector3 most, double world) => false;
    }

    [Test]
    public void AWaveCastOnTheSeaMovesTheWaterAndLeavesNothingWhenItIsTakenAway()
    {
        var one = new Cast { flow = new Vector3(1f, 0f, 0f) };
        var two = new Cast { flow = new Vector3(0f, 0f, 2f) };
        SeaHeightSources.Add(one);
        SeaHeightSources.Add(two);
        Assert.AreEqual(new Vector3(1f, 0f, 2f), SeaHeightSources.FlowAt(Vector3.zero, 0.0));
        SeaHeightSources.Remove(one);
        Assert.AreEqual(1f, SeaHeightSources.HeightAt(Vector3.zero, 0.0));
        Assert.AreEqual(two.flow, SeaHeightSources.FlowAt(Vector3.zero, 0.0));
        SeaHeightSources.Remove(one);
        SeaHeightSources.Remove(two);
        Assert.AreEqual((0, 0f), (SeaHeightSources.Count, SeaHeightSources.HeightAt(Vector3.zero, 0.0)));
    }
}
