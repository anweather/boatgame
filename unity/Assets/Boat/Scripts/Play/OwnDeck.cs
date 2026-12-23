using UnityEngine;

// One's own body on a small boat's deck, in the boat's own frame: walking it (Walks), sliding down it when it tips too far to stand on and going over its side (Slides), and kept within it (Keeps). The deck's tilt, its half width where one stands and its length are handed in.
public static class OwnDeck
{
    public enum Now { Stands, Slides, GoesOver }

    public static Vector3 Walks(BodyNumbers n, BodyState s, Vector2 move, bool runs, bool laden, float crouches, float dt)
    {
        float pace = n.deckPace * OwnWalk.RunsBy(n, runs, laden) * crouches;
        if (n.startsIn <= 0f && n.stopsIn <= 0f && n.turnsRoundIn <= 0f) return SailorSums.Walked(s.yaw, move, pace * dt);
        s.pace = OwnWalk.Quickened(n, s.pace, SailorSums.Walked(s.yaw, move, pace), dt);
        return s.pace * dt;
    }

    public static float SlipsAt(BodyNumbers n, bool awash) => AboardSums.SlipsAt(awash, n.slipsOnRaft, n.slipsInHull);

    public static Now Slides(BodyNumbers n, BodyState s, Vector3 down, float half, float length, bool awash, float dt)
    {
        var slope = SailorDeeds.Flat(down);
        float steep = slope.magnitude, slipAt = SlipsAt(n, awash);
        if (steep <= slipAt) return Now.Stands;
        s.feet = SailorSums.Slid(s.feet, slope, steep, slipAt, n.slidesBy, n.slidesAtMost, dt);
        return SailorSums.SlidOff(s.feet, half, length, steep, slipAt, awash, n.tippedOffFrom) ? Now.GoesOver : Now.Slides;
    }

    public static void Keeps(BodyState s, float half, float length, float floor)
    {
        s.feet.z = SailorSums.AlongAboard(s.feet.z, length);
        s.feet.x = AboardSums.Across(s.feet.x, half);
        s.feet.y = floor;
    }
}
