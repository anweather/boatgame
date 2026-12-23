using UnityEngine;

// A colony hushed (K43): the giant bird's shadow is coming, and the birds of the island fall silent, come down to their places and lie flat until it has gone, then rise and call again. The three moments are handed in on the world's clock. A bird is hushed for the whole of it or not at all, by whether it was near enough its place to be down in time when the silence fell; one far out over the fish goes on fishing. Beside the hunter's alarm, which sends them up.
public struct ColonyHush
{
    public double silent, flat, rises;
}

public sealed partial class Colony
{
    public const float HushReach = 18f, LeastRise = 12f;

    bool Hushed(int bird, float hour, double clock, float storm, Vector2? prey, in BirdAt now, ColonyHush hush, out BirdAt still)
    {
        still = now;
        if (clock < hush.silent) return false;
        var spot = Spot(bird);
        if (clock < hush.rises && now.perched)
        {
            still.doing = clock < hush.flat ? BirdDoing.Silent : BirdDoing.Flat;
            return true;
        }
        var then = Round(bird, HourThen(hour, clock, hush.silent), hush.silent, storm, prey, Fishing(hush.silent, prey));
        if ((then.at - spot).magnitude > kind.speed * HushReach) return false;
        if (clock < hush.rises)
        {
            float down = Mathf.SmoothStep(0f, 1f, (float)((clock - hush.silent) / (hush.flat - hush.silent)));
            still.at = Vector3.Lerp(now.at, spot, down);
            still.doing = clock < hush.flat ? BirdDoing.Silent : BirdDoing.Flat;
            still.perched = clock >= hush.flat;
            still.diving = false;
            return true;
        }
        var away = Round(bird, HourThen(hour, clock, hush.rises), hush.rises, storm, prey, Fishing(hush.rises, prey));
        float takes = Mathf.Max(LeastRise, 2f * (away.at - spot).magnitude / kind.speed), up = (float)(clock - hush.rises) / takes;
        if (up >= 1f || away.perched && now.perched) return false;
        still.at = Vector3.Lerp(spot, now.at, Mathf.SmoothStep(0f, 1f, up));
        still.perched = false;
        still.diving = false;
        return true;
    }

    static float HourThen(float hour, double clock, double then) => hourStandsStill ? hour : Mathf.Repeat(hour + (float)((then - clock) / Hour), 24f);
}
