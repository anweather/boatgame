using UnityEngine;

// Every number the talk's rules use (D50), as fields, so play, the tests and the tool can each set their own: how near a wave opens talk (waveMetres) and is waved back at (greetMetres), how far off the look one may be waved at (waveDegrees), how near and how long a look earns a nod, how near and how often a person passing says why they are about, how far a voice carries, how long before a person says the same thing again, the hours of a person's day, and how directions are found and said. InPlay is how the game plays it (#1567): a talk lasts as long as the hand is up (handHolds), a line is finished before the next, a child and somebody laden say only a little; people on another floor (OneFloor) are out of reach and out of hearing however near they stand on a map (Apart); how near a crew that has never talked is met first (firstMetres), and how long the hand raised to them is left for an answer (firstWaitsSeconds).
public sealed class TalkSettings
{
    public float addressMetres = 3f, lookDegrees = 20f, lookSeconds = 0.6f;
    public float waveMetres = 5f, leaveMetres = 6f, waveDegrees = 40f, greetMetres = 12f;
    public float passMetres = 8f, passWordsMetres = 3f;
    public double reasonEverySeconds = 90.0;
    public float callMetres = 12f, hearMetres = 14f;
    public double callGapSeconds = 8.0;
    public float followSeconds = 3f;
    public float pointDegrees = 15f, pointBeyondMetres = 10f;
    public float offerSeconds = 20f;
    public double warnAgainSeconds = 300.0, callAgainSeconds = 600.0, repeatSeconds = 600.0;
    public double momentSeconds = 50.0;
    public double daySeconds = GameDay.Seconds;
    public float startHour = 7f;
    public float dawnHour = 6f, marketHour = 9f, noonHour = 12f, duskHour = 18f, bedHour = 21f;
    public float nodeEvery = 4f, joinMetres = 9f, endJoinMetres = 30f, apartJoinMetres = 100f, minorCost = 1.3f, laneCost = 1.8f;
    public float shortLegMetres = 20f, markMetres = 45f, towardMetres = 8f, hereMetres = 20f, reachMetres = 35f, arriveMetres = 45f;
    public int mostLegs = 2;
    public float straightDegrees = 30f, namedShare = 0.4f, onStreetMetres = 0.05f;
    public float pastDegrees = 12f, pastShare = 0.8f;
    public float morningDays = 0.375f, halfDays = 0.75f, oneDays = 1.5f;
    public int mostSentences = 2;
    public AskPace pace = AskPace.Default;

    public bool handHolds, saysWhereTheyLive = true;
    public double lowerSeconds = 1.2, breathSeconds = 0.7;
    public int childLines = 2, ladenLines = 3, ownLines = 2;
    public float firstMetres = 6f, firstLeaveMetres = 10f;
    public double firstWaitsSeconds = 6.0;
    public float farPointDegrees = 9f, farMostKm = 60f;

    public static readonly TalkSettings Default = new();

    public static readonly TalkSettings InPlay = new() { handHolds = true };

    public const float OneFloor = 2.6f;

    public static float Apart(Vector2 a, float highA, Vector2 b, float highB) => Mathf.Abs(highA - highB) > OneFloor ? float.PositiveInfinity : (a - b).magnitude;

    public long Moment(double now) => (long)System.Math.Floor(now / momentSeconds);

    public double Day(double now) => System.Math.Floor(now / daySeconds + startHour / 24.0 + SlowSun.Now.behind);

    public double Here(double now, Vector2 place) => now + Warmth.DaysEast(place.x) * daySeconds;

    public double Day(double now, Vector2 place) => Day(Here(now, place));

    public float HourAt(double now, Vector2 place) => HourAt(Here(now, place));

    public float HourAt(double now)
    {
        double d = SlowSun.Now.SkyDays(now / daySeconds + startHour / 24.0 + SlowSun.Now.behind);
        return (float)((d - System.Math.Floor(d)) * 24.0);
    }

    public double TimeOf(double day, float hour) => (SlowSun.Now.ClockDays(day + hour / 24.0) - startHour / 24.0 - SlowSun.Now.behind) * daySeconds;
}
