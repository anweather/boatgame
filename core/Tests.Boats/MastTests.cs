// The raft's mast under each sail (B183): a table by wind level of the most the sail can bend the mast (its push stalled square across the wind, the usual gusts at their strongest) against the mast's limit, and the raft under it in the core's sea and gusts, sailing across the wind and held by the bow (as tied or aground, the wind's full push on a square sail): the woven sail's mast holds to wind level 5, creaking first, where the old mast under it broke short of wind level 4 by this sum and at 2.7 in play (B155).
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class MastTests
{
    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    const float UsualGusts = 0.15f;
    static float GustMost => 1f + UsualGusts * 1.4f;

    static float WindAt(float level) => SeaWeather.Table(SeaWeather.Speeds, level);

    static float MostBending(BoatDesign d, SailCloth cloth, float wind)
    {
        float cn = d.squareSail ? 1.15f : 1.3f;
        return 0.5f * 1.225f * wind * wind * d.SailAreaOf(cloth) * Mathf.Sqrt(cn * cn + 0.05f * 0.05f) * d.MastArm;
    }

    [Test]
    public void TheTableOfTheMastByWindLevel()
    {
        var d = BoatDesign.Raft;
        var t = new StringBuilder();
        t.AppendLine("level | wind m/s (gusts at most) | own sail: load N m, limit, holds | woven before: load, limit, holds | woven after: load, limit, holds");
        for (int level = 1; level <= 8; level++)
        {
            float wind = WindAt(level) * GustMost;
            float own = MostBending(d, SailCloth.Own, wind), woven = MostBending(d, SailCloth.Woven, wind);
            string Holds(float load, float limit) => load < limit ? "holds" : "breaks";
            t.AppendLine($"{level} | {WindAt(level):0} ({wind:0.0}) | {own:0}, {d.MastStrength:0}, {Holds(own, d.MastStrength)} | {woven:0}, {d.MastStrength:0}, {Holds(woven, d.MastStrength)} | {woven:0}, {d.MastStrengthUnder(SailCloth.Woven):0}, {Holds(woven, d.MastStrengthUnder(SailCloth.Woven))}");
        }
        TestContext.Out?.WriteLine(t.ToString());
        Assert.AreEqual(d.MastStrength, d.MastStrengthUnder(SailCloth.Own), "the old sail's mast as it was");
        Assert.Greater(MostBending(d, SailCloth.Woven, WindAt(3.5f) * GustMost), d.MastStrength, "before: the woven sail broke the old mast short of wind level 4");
        Assert.Less(MostBending(d, SailCloth.Woven, WindAt(5f) * GustMost), d.MastStrengthUnder(SailCloth.Woven), "the woven sail's mast holds at wind level 5 in its gusts");
        Assert.Greater(MostBending(d, SailCloth.Woven, WindAt(6f)), d.MastStrengthUnder(SailCloth.Woven), "and breaks at wind level 6 without them");
    }

    static (bool broken, float most, float brokeAt) Across(float level, float seconds, float heading = 0f, SailCloth cloth = SailCloth.Woven, bool held = false)
    {
        var toward = new Vector2(1f, 0f);
        var weather = new SeaWeather { windStrength = level, windToward = toward, gusts = UsualGusts };
        var waves = new SeaWaves();
        waves.Build(7, weather);
        var sea = new OpenSea(waves);
        var gusts = new WindGusts();
        var boat = new CoreBoat(BoatDesign.Raft, sea, Vector3.zero, heading);
        var steady = weather.Wind;
        boat.windAt = p =>
        {
            gusts.Set(7, boat.time);
            return steady * gusts.At(p, UsualGusts);
        };
        boat.crew.Add(new Hand { Place = new Vector3(0f, 0f, -1.2f), HasTiller = true });
        boat.Fit(cloth);
        boat.step.Sail.set = 1f;
        boat.LayOnSea();
        if (held)
        {
            boat.step.painterCleat = new Vector3(0f, 0f, BoatDesign.Raft.length * 0.5f);
            boat.step.post = boat.body.TransformPoint(boat.step.painterCleat);
            boat.step.tieLength = 0.5f;
            boat.step.tied = true;
        }
        float most = 0f, brokeAt = -1f;
        for (int i = 0; i < 80 * seconds; i++)
        {
            boat.step.Sail.sheet = held ? boat.step.Sail.maxBoom : boat.step.Sail.minBoom;
            float yawRate = boat.body.angularVelocity.y * Mathf.Rad2Deg;
            boat.steer = Mathf.Clamp(Mathf.DeltaAngle(boat.Yaw, heading) / 40f - yawRate / 60f, -1f, 1f);
            boat.Tick();
            most = Mathf.Max(most, boat.step.MastStrain);
            if (boat.step.MastBroken && brokeAt < 0f) brokeAt = i / 80f;
        }
        TestContext.Out?.WriteLine($"{(held ? "held by the bow" : "sailing")}, the {cloth} sail, the mast's limit {boat.step.MastStrength:0} N m: wind level {level} ({steady.magnitude:0.0} m/s, gusts {UsualGusts}) on the raft's beam for {seconds:0} s: the mast's strain at most {most:0.00}{(brokeAt >= 0f ? $", broken at {brokeAt:0.0} s" : ", whole")}");
        return (boat.step.MastBroken, most, brokeAt);
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void SailingUnderTheWovenSailAtWindLevel27TheMastDoesNotCreak()
    {
        var (broken, most, _) = Across(2.7f, 120f);
        Assert.False(broken);
        Assert.Less(most, 0.55f);
    }

    const float CreaksSinceB362 = 0.5f;

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void HeldStillUnderTheWovenSailAtWindLevel5TheMastCreaksAndHolds()
    {
        var (broken, most, _) = Across(5f, 120f, held: true);
        Assert.False(broken);
        Assert.Greater(most, CreaksSinceB362, "it creaks: the warning sign, and holds (B367, the user's ruling of 2026-11-30; since B398 the mast feels 1.5 of the sail's 4 shares of drive, and held still it reads 0.82)");
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void SailingUnderTheOldSailAtWindLevel5TheMastBreaks()
    {
        var (broken, _, _) = Across(5f, 120f, cloth: SailCloth.Own);
        Assert.True(broken);
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void HeldStillUnderTheOldSailAtWindLevel5TheMastBreaksAsBefore()
    {
        var (broken, _, _) = Across(5f, 120f, cloth: SailCloth.Own, held: true);
        Assert.True(broken);
    }
}
