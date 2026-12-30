using System.Collections.Generic;
using UnityEngine;

// A storm's dangers in play as plain rules (B163, B292, B511, X24; StormRoguesComing, Lightnings, MastLightningInPlay and Meteors play them): when the rogues are looked for and how far, the way a rogue runs from the wind, each crewed boat's drift kept over the last seconds, a bolt's harm to a player near her mast and its flash on the eyes, the mast's glow by its sign, and the gunwale's points a rogue's crest is felt at.
public static class StormsInPlay
{
    public const float RoguesReach = 1500f;
    public const double DriftOver = 10.0;
    public const float FlashFor = 0.6f;
    public const long FromTheStorm = -1;
    public const float CrestEvery = 0.5f, CrestReach = 2.5f, CrestBreaks = 0.05f;
    public const int CrestStations = 7;

    public static bool Great(float seaStrength) => seaStrength >= StormRogues.GreatFrom;

    public static bool Watched(ref double watchedTo, double now, out double from)
    {
        from = double.NaN;
        if (double.IsNaN(watchedTo) || now < watchedTo || now - watchedTo > 60.0)
        {
            watchedTo = now;
            return false;
        }
        if (now - watchedTo < 1.0) return false;
        from = watchedTo;
        watchedTo = now;
        return true;
    }

    public static bool Near(Vector3 at, Vector3 eye) => new Vector2(at.x - eye.x, at.z - eye.z).magnitude <= RoguesReach;

    public static Vector2 Way(Vector3 wind)
    {
        var way = new Vector2(wind.x, wind.z);
        if (way.sqrMagnitude < 1e-6f) way = Vector2.up;
        return way;
    }

    public sealed class Drifts<T> : IRemembersTime
    {
        readonly Dictionary<T, Queue<(double t, Vector3 at)>> track = new();

        public Drifts() => WentBack.Tells(this);

        public void ClockWentBack(double was, double now) => track.Clear();

        public void Keep(T boat, double now, Vector3 at)
        {
            if (!track.TryGetValue(boat, out var q)) track[boat] = q = new Queue<(double, Vector3)>();
            q.Enqueue((now, at));
            while (q.Count > 1 && now - q.Peek().t > DriftOver) q.Dequeue();
        }

        public Vector3 Drift(T boat, double now, Vector3 at)
        {
            if (!track.TryGetValue(boat, out var q) || q.Count < 2) return Vector3.zero;
            var (t0, p0) = q.Peek();
            double dt = now - t0;
            if (dt < 1.0) return Vector3.zero;
            var d = (at - p0) / (float)dt;
            return new Vector3(d.x, 0f, d.z);
        }
    }

    public static string MastKnock(Vector3 feet, Vector3 foot, float deck, StrikeRules rules)
    {
        float overDeck = feet.y - deck;
        float fromMast = new Vector2(feet.x - foot.x, feet.z - foot.z).magnitude;
        if (fromMast < 1.5f && LightningStrike.ThrowsDown(overDeck, rules)) return $"thrown down from {overDeck:0.0} m up her mast";
        if (LightningStrike.SideFlash(fromMast, rules)) return $"the side flash {fromMast:0.0} m from her mast's foot";
        return null;
    }

    public static float Flash(float now, float flashedAt) => 1f - (now - flashedAt) / FlashFor;

    public static float MastGlow(float bright) => Mathf.Clamp01(bright / ChanceRule.Lightning.most * 2f);

    public static Vector3 Station(float beam, float depth, float length, int s, int side) => new Vector3(side * beam * 0.5f, depth, -length * 0.5f + (s + 0.5f) * length / CrestStations);
}
