using UnityEngine;

// What one hears on the way up beside the weather (WayUpInPlay): at a landing the brake hand calls up into the grey and is answered from above; on the stair the harbour's bell from below, fainter the higher one is, and once more as one comes to the bench where it is heard for the last time (PeakStairMet.BellAt); and the goat that will not move.
public sealed class WayUpHeard
{
    public const float CallsWithin = 26f, CallsEvery = 70f, AnswersAfter = 3.6f, BellEvery = 75f, BellWithin = 7f, BellFrom = 30f, GoatWithin = 8f, GoatEvery = 9f, LooksEvery = 0.5f;

    static readonly int caller = "the brake hand".Length;

    float next, called, rung, bleated;
    bool last, came;

    static Vector3 InWorld(Vector3 onTheStair, Vector3 corner) => corner + new Vector3(onTheStair.x, PeakMountain.Sea + onTheStair.y, onTheStair.z);

    public void Hears(PeakStop near, Vector3 eye, Vector3 corner)
    {
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(LooksEvery);
        if (near.run >= 0) Stair(near, eye, corner);
        else if (near.key != PeakStops.HarbourKey) Landing(near, eye, corner);
    }

    void Landing(PeakStop near, Vector3 eye, Vector3 corner)
    {
        foreach (var f in near.folk)
        {
            if (f.name.Length < caller || !f.name.StartsWith("the brake hand")) continue;
            var at = corner + near.Corner + f.at + Vector3.up * 1.6f;
            bool here = (at - eye).sqrMagnitude < CallsWithin * CallsWithin;
            if (!here || came && !GameClock.Reached(called)) return;
            came = true;
            called = GameClock.Next(CallsEvery);
            Sounds.Once("Shout: up", at, 0.8f, 0.94f, 4f, 90f);
            Sounds.Once("Shout: up", at + new Vector3(0f, 60f, 30f), 0.5f, 1.12f, 40f, 260f, AnswersAfter);
        }
    }

    void Stair(PeakStop near, Vector3 eye, Vector3 corner)
    {
        var goat = InWorld(PeakStairMet.At(PeakStairMet.Goat).at, corner);
        if ((goat - eye).sqrMagnitude < GoatWithin * GoatWithin && GameClock.Reached(bleated))
        {
            bleated = GameClock.Next(GoatEvery);
            Sounds.Once("Goat: bleat", goat + Vector3.up * 0.8f, 0.7f, 0.92f, 2f, 40f);
        }
        float loud = WayUpAir.Bell(eye.y - corner.y - PeakMountain.Sea);
        if (loud <= 0f) return;
        bool atTheBench = System.Array.Exists(PeakStair.Niches, n => Mathf.Abs(n.at.y - PeakStairMet.BellAt) < 2f && (InWorld(n.at, corner) - eye).sqrMagnitude < BellWithin * BellWithin);
        bool rings = GameClock.Reached(rung) || atTheBench && !last;
        last = atTheBench;
        if (!rings) return;
        rung = GameClock.Next(BellEvery);
        var from = corner + PeakPitch.All[0].foot - eye;
        Sounds.Once("Bell: rung", eye + from.normalized * BellFrom, loud, 0.8f, BellFrom, BellFrom * 6f);
    }
}
