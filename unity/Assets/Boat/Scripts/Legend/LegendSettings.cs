// Every number of the three creatures of legend that are met (K43, K44, K45; the user, 2026-12-22: "a few, rarely seen"), as fields, so play, the tests and the tool can each set their own: how often the giant bird's shadow passes and how high its bird is, how often the unicorn drinks and how long its prints glow, how the long-necks and the pack go about, and what the pack does to a sailor. Hours are the game's own day's; metres, seconds and metres a second otherwise.
public sealed class LegendSettings
{
    public static readonly LegendSettings Default = new();

    public float shadowStrangeFrom = 0.55f, shadowEverySeconds = 600f, shadowSpeed = 25f, shadowSpan = 90f, birdHigh = 600f, runIn = 1000f;
    public float leastSun = 25f, clearHumidity = 0.8f, clearOvercast = 0.3f, clearSheet = 0.2f, cloudBase = 1500f;
    public float hushBefore = 30f, flatBefore = 10f, riseAfter = 60f, showsOver = 8f, firstBirdBefore = 9f;
    public float beatTakes = 4.4f, beatLift = 0.62f, rushWide = 70f, rushAhead = 26f, rushBehind = 95f;
    public int shadowTries = 96, birdsCrowd = 9;

    public float tracksStrangeFrom = 0.6f;
    public int nightsBetween = 3, trackTries = 36;
    public float darkSun = -12f, hoursAfterDark = 1f, trackPace = 1.5f, stride = 0.9f, glowSeconds = 420f;
    public float shortestTrack = 220f, longestTrack = 520f, alongWater = 60f, drawDetour = 1.35f;

    public int herdsLeast = 2, herdsMost = 3, herdLeast = 2, herdMost = 4;
    public float longNeckPace = 2f, longNeckSteepest = 0.42f, longNeckApartSeconds = 22f, standApart = 70f, herdRange = 420f;
    public float bedUntil = 5f, leaveBed = 7f, leaveStand = 11.5f, atWater = 17.5f, leaveWater = 19f, abedBy = 23.5f;
    public float shakeWithin = 150f, strippedDays = 6f;

    public float packPace = 3f, packRush = 11f, packSteepest = 0.6f, packApartSeconds = 2.5f, packOffTheLanding = 120f, campRound = 70f;
    public float dawnHuntFrom = 4.5f, dawnHuntTo = 7.5f, duskHuntFrom = 17f, duskHuntTo = 20f;
    public float clicksWithin = 120f, clicksLeast = 10f, silenceLeast = 20f, stalkRing = 45f, turnSeconds = 1.5f, rushWithin = 70f, rushMost = 9f, losesPast = 160f;
    public float torchKeepsOff = 14f, deepWater = 0.9f, knockReach = 1.6f, knockDownSeconds = 2.5f, knockPush = 3f;
}
