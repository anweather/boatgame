using System.Collections;
using UnityEngine;

// The world's speed on a passage measured (-passage-rate): plain with the player standing, hurried at its top with the player seated, and plain again; the world's and the physics' seconds a real second, the frames, each frame's step, the boat's way and its largest step against it (CityPassage).
public sealed class PassageRate
{
    const float HurriedFor = 60f, PlainFor = 30f, RisesWithin = 20f;

    readonly Boat boat;
    readonly Autopilot pilot;
    readonly Hurrying h = Hurrying.Instance;

    public PassageRate(Boat boat, Autopilot pilot)
    {
        this.boat = boat;
        this.pilot = pilot;
    }

    public IEnumerator Play()
    {
        pilot.offWind = CityPassage.RunsOffWind;
        yield return MeasurerWait.Real(10f);
        yield return Measure(PlainFor, "plain, standing");
        yield return PassageCrew.Sit();
        float until = GameClock.RealSeconds + RisesWithin;
        while (GameClock.RealSeconds < until && (GameClock.Multiplier < h.hurry.Most - 0.06f || GameClock.Multiplier <= 1f)) yield return null;
        CityPassage.Say(CityPassage.F("sat: {0:0.00} times, its top {1:0.00}, at most {2:0.00}, the land nearest {3:0} m", GameClock.Multiplier, h.Top, h.hurry.Most, h.LandNear));
        yield return Measure(HurriedFor, "hurried, seated");
        yield return PassageCrew.Stand();
        yield return MeasurerWait.Real(2f);
        yield return Measure(PlainFor, "plain again, standing");
    }

    IEnumerator Measure(float seconds, string what)
    {
        float real = 0f, worstJump = 0f, mostStep = 0f, through = 0f, most = 0f, least = float.MaxValue;
        int frames = 0;
        double worldFrom = GameClock.World, timeFrom = GameClock.TimeAsDouble;
        var last = boat.transform.position;
        while (real < seconds)
        {
            yield return null;
            float step = GameClock.Step;
            real += GameClock.FrameTookSeconds;
            frames++;
            mostStep = Mathf.Max(mostStep, step);
            var pos = boat.transform.position;
            var moved = pos - last;
            moved.y = 0f;
            last = pos;
            var v = boat.Body.linearVelocity;
            float speed = new Vector2(v.x, v.z).magnitude;
            through += speed * step;
            if (step > 1e-4f && speed > 0.05f) worstJump = Mathf.Max(worstJump, moved.magnitude / (speed * step));
            most = Mathf.Max(most, GameClock.Multiplier);
            least = Mathf.Min(least, GameClock.Multiplier);
        }
        double world = GameClock.World - worldFrom, time = GameClock.TimeAsDouble - timeFrom;
        CityPassage.Say(CityPassage.F("RATE {0}: {1:0.0} real s, {2} frames ({3:0.0} a second); the world's clock {4:0.00} s a real second, the physics' {5:0.00}; the multiplier {6:0.00} to {7:0.00}, the hurry at most {8:0.00}; a frame's step {9:0.000} s on the mean, {10:0.000} at most (the cap {11:0.000}); the way {12:0.00} m/s of the world's time; the largest step {13:0.00} of the way that frame; the frames carrying over {14:0.00} s eased it: {15}",
            what, real, frames, frames / Mathf.Max(1e-3f, real), world / real, time / real, least, most, h.hurry.Most, time / Mathf.Max(1, frames), mostStep, GameClock.CatchUpAtMost, through / Mathf.Max(1e-3f, (float)time), worstJump, Hurry.FrameCarries, h.hurry.Most < h.Top - 0.01f && h.hurry.Most < 8f ? "yes" : "no"));
    }
}
