// A canoe held in a crossing's sea (B323): the dugout or the village canoe, seated, its sail down, held at one heading to the swell with the wind's waves at a level, from a fresh start, for three minutes with nobody bailing or one: the water she ships from the breaking crests, the most in her, and whether she goes over or fills.
using UnityEngine;

public static partial class QuickRun
{
    public const float CrestHeld = 180f, CrestSettle = 8f, CrestStartsApart = 60f;
    public const int CrestTries = 6;

    public sealed class Held
    {
        public string boat, heading, line;
        public float wind, start, rollRms, rollMost, waterMost, hold, broke, filledAt = -1f, overAt = -1f;
        public int bailers;
        public bool Lived => filledAt < 0f && overAt < 0f;
        public float Share => hold > 0f ? waterMost / hold : 0f;
    }

    public static Held HeldInACrossing(bool outrigger, int heading, float wind, int start, int bailers = 0, float seconds = CrestHeld)
    {
        SwellSaid(out var weather);
        weather.windStrength = wind;
        weather.gusts = 0f;
        weather.windToward = new Vector2(0f, 1f);
        var sea = SeaOf(weather);
        float swellYaw = Mathf.Atan2(-weather.swellToward.x, -weather.swellToward.y) * Mathf.Rad2Deg;
        var (name, turn) = Headings[heading];
        var boat = SeatedCanoe(sea, Vector3.zero, swellYaw + turn, outrigger);
        boat.time = TourClock + start * CrestStartsApart;
        boat.wind = weather.Wind;
        boat.step.Sail.set = 0f;
        boat.body.freezeYaw = true;
        var r = new Held { boat = outrigger ? "the village canoe" : "the dugout", heading = name, wind = wind, start = start * CrestStartsApart, hold = boat.step.Bilge.Hold, bailers = bailers };
        Run(boat, CrestSettle);
        boat.step.Bilge.Empty();
        double rr = 0;
        int n = 0;
        Run(boat, seconds, () =>
        {
            Hands(boat, boat.step.Bilge.Fill > 0.01f ? bailers : 0);
            float roll = Heeled(boat.body), t = (n + 1) * Dt;
            n++;
            rr += roll * roll;
            r.rollMost = Mathf.Max(r.rollMost, Mathf.Abs(roll));
            r.waterMost = Mathf.Max(r.waterMost, boat.step.Bilge.Water);
            r.broke += boat.step.Bilge.Broke * Dt;
            if (r.filledAt < 0f && boat.step.Bilge.Swamped) r.filledAt = t;
            if (r.overAt < 0f && boat.body.Up.y < 0.17f) r.overAt = t;
        });
        r.rollRms = n > 0 ? (float)System.Math.Sqrt(rr / n) : 0f;
        r.line = string.Format(Inv, "B323 {0} held {1} at wind level {2:0.0}, from {3:0} s after the tour's clock, {4:0} s, {5}: roll {6:0.0} deg rms, {7:0} at most; {8:0.000} m3 poured in by breaking crests, {9:0.000} m3 in her at most ({10:P0} of her hold); {11}",
            r.boat, name, wind, r.start, seconds, bailers == 0 ? "nobody bailing" : bailers == 1 ? "one bailing" : bailers + " bailing", r.rollRms, r.rollMost, r.broke, r.waterMost, r.Share,
            r.overAt >= 0f ? string.Format(Inv, "OVER at {0:0} s", r.overAt) : r.filledAt >= 0f ? string.Format(Inv, "FILLED at {0:0} s", r.filledAt) : "lived");
        return r;
    }
}
