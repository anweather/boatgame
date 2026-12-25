// The chart's numbers (H10, H12): how far the crew's eyes reach and how well what they see is charted, how near a name learned must be to an island to name it, how the sea they pass is marked, how the chart's span is redrawn (each redraw doubling it) as the known world grows, the day's sail its cord is knotted by (the economy's pace of the crew's slowest boat), and how the chart is drawn on its wide bark cloth.
public sealed class ChartSettings
{
    public static readonly ChartSettings Default = new();

    public float curveRadius = 2000000f;
    public float deckEye = 2.5f;
    public float aloftFrom = 10f;
    public float narrowestNoticed = 0.0017f;
    public float closeMetres = 1500f;
    public float aloftMetres = 8000f;
    public float trees = 16f;
    public float deckFacing = 70f;
    public float aloftFacing = 100f;
    public float landedFacing = 100f;
    public float walkedFacing = 50f;
    public float landedWithin = 150f;
    public float summitShare = 0.8f;
    public float nameWithin = 600f;

    public float seaCell = 100f;
    public float seaSeenMetres = 600f;
    public float trackEvery = 400f;
    public float trackLifts = 800f;
    public int trackPointsMost = 800;
    public float trackLongest = 20000f;

    public float homesAcrossFirst = 3f;
    public float stepScale = 2f;
    public float margin = 0.08f;
    public float centreSnap = 0.03125f;
    public float aspect = 4f / 3f;
    public float easeSeconds = 4f;
    public int mostSteps = 24;

    public AskPace pace = AskPace.Default;
    public float lookEverySeconds = 1f;
    public bool wholeChartUnlocked;

    public ChartLook look = new();
}

public sealed class ChartLook
{
    public int width = 1400;
    public int border = 26;
    public float clothR = 0.80f, clothG = 0.68f, clothB = 0.50f;
    public float fibre = 0.07f;
    public float inkR = 0.17f, inkG = 0.11f, inkB = 0.07f;
    public float seaR = 0.86f, seaG = 0.79f, seaB = 0.64f;
    public float fogR = 0.91f, fogG = 0.90f, fogB = 0.87f;
    public float landR = 0.62f, landG = 0.45f, landB = 0.28f;
    public float redR = 0.55f, redG = 0.16f, redB = 0.09f;
    public float seaWash = 0.65f;
    public float fogWash = 0.55f;
    public float landWash = 0.45f;
    public float wobble = 0.35f;
    public float farInk = 0.38f;
    public float roughMetres = 45f;
    public float roughShare = 0.3f;
    public float hatchSpacing = 5f;
    public float contourMetres = 10f;
    public float shoreEcho = -3f;
    public float reefFrom = -2.5f;
    public int letter = 11;
    public int glyph = 7;
    public int roseRadius = 62;
    public int cordInset = 18;
    public int bigKnotEvery = 5;
    public float trackDots = 9f;
    public float canoeStroke = 8f, shipStroke = 20f;
    public float footLong = 3f, footEvery = 8f, footAside = 2f;
    public int tallyMost = 4;
    public float boatMark = 12f;
    public int markRings = 4;
    public float knot = 3.2f;
    public float leastIslandShare = 1f / 90f;
    public float islandGapShare = 1f / 350f;
}
