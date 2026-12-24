using System;
using System.Linq;
using UnityEngine;

// The white salt city's landing quarter's test ground (docs/design/studies/city-from-ground/quarters/salt/): a low white island 480 m square with no seed, its top a metre and a half over the sea, dead level, rising inland to gypsum dunes; round the city a dike a little higher; inside it the low squares dug to just under the sea's level, so that the tide itself fills the pans through the gates in the dike and the brine lies level with the sea. White salt sand, crust cracked in many-sided plates, trodden grey where feet go, saltbush in the greens; every unevenness is a fixed hash of the place.
public sealed class SaltGround : ITestGround
{
    public const float Side = 480f, Land = SaltQuarter.Land, DikeTop = SaltQuarter.DikeTop, PanFloor = -0.16f, Lip = 0.8f;
    public const float West = 141f, East = 389f, South = 153f, North = 383f, DikeHalf = 2.4f;
    public static readonly Vector2 Hill = new(240f, 338f);
    public static Vector2 Dome => SaltQuarter.Dome;

    public static (string name, float x0, float z0, float x1, float z1, int pink)[] Pans => SaltQuarter.Pans;

    static readonly (float x0, float z0, float x1, float z1)[] Threads = { (266f, 224.4f, 329f, 227.6f), (172.8f, 159f, 175.6f, 203.4f), (172.8f, 208f, 175.6f, 251f), (147f, 203.2f, 205.6f, 208.2f) };

    public static readonly (float x0, float z0, float x1, float z1)[] Greens = { (298f, 158f, 332f, 187.4f), (183f, 259f, 202f, 282f) };

    public static readonly TestPalette Colours = new(new Color(0.46f, 0.58f, 0.3f), new Color(0.68f, 0.7f, 0.46f), new Color(0.66f, 0.62f, 0.5f), new Color(0.74f, 0.7f, 0.67f), new Color(0.72f, 0.66f, 0.64f), new Color(0.7f, 0.68f, 0.69f), new Color(0.8f, 0.7f, 0.68f), new Color(0.78f, 0.77f, 0.79f), new Color(0.93f, 0.92f, 0.92f), new Color(0.85f, 0.83f, 0.81f));

    public string Key => "salt-flats";
    public float Size => Side;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public TestPalette Palette => Colours;
    public float Folded(float v) => BiomeGrounds.Fold(v, Side);

    static float Noise(float x, float z, int salt) => TestGround.Noise(x, z, salt);

    static float Past(float x, float z, float x0, float z0, float x1, float z1)
    {
        float dx = Mathf.Max(x0 - x, x - x1), dz = Mathf.Max(z0 - z, z - z1);
        return dx > 0f && dz > 0f ? Mathf.Sqrt(dx * dx + dz * dz) : Mathf.Max(dx, dz);
    }

    public float Height(float x, float z) => HeightAt(x, z);

    public static float HeightAt(float x, float z)
    {
        float past = Past(x, z, West - DikeHalf, South - DikeHalf, East + DikeHalf, North + DikeHalf);
        if (past > 0f) return Shore(x, z, past);
        foreach (var t in Threads)
            if (Past(x, z, t.x0, t.z0, t.x1, t.z1) <= 0f) return PanFloor;
        foreach (var p in Pans)
        {
            float d = Past(x, z, p.x0, p.z0, p.x1, p.z1);
            if (d < Lip) return Mathf.Lerp(PanFloor + 0.05f * Noise(x / 2.5f, z / 2.5f, 8601), Land - 0.02f, EasedShare.Smooth((d - Lip * 0.55f) / (Lip * 0.45f)));
        }
        float well = Vector2.Distance(new Vector2(x, z), Dome);
        if (well < SaltGates.CisternPool + 1.5f) return Land - 1.2f;
        float inner = -Past(x, z, West + DikeHalf, South + DikeHalf, East - DikeHalf, North - DikeHalf);
        float dike = 1f - EasedShare.Smooth((inner + 0.4f) / 1.6f);
        float h = Land + 0.012f * Noise(x / 2f, z / 2f, 8603);
        foreach (var g in Greens)
        {
            float d = -Past(x, z, g.x0, g.z0, g.x1, g.z1);
            if (d > 0f) h += (0.12f + 0.1f * Noise(x / 7f, z / 7f, 8605)) * EasedShare.Smooth(d / 3f);
        }
        float gate = Mathf.Abs(x - 240f) - 9.5f, back = Mathf.Abs(x - 279f) - 5.5f;
        dike *= z < 200f ? EasedShare.Smooth(gate / 4f) : Mathf.Abs(x - 279f) < 14f && z > North - 9f ? EasedShare.Smooth(back / 3f) : 1f;
        return Mathf.Lerp(h, DikeTop, dike);
    }

    static float Shore(float x, float z, float past)
    {
        float wander = 5f * Noise(x / 34f, z / 34f, 8611) + 2f * Noise(x / 9f, z / 9f, 8613), causeway = Mathf.Abs(x - 240f);
        float inland = EasedShare.Smooth((z - 372f) / 40f);
        float flat = 0.55f - 0.055f * Mathf.Max(0f, past - 4f + wander * 0.6f);
        if (flat < -0.3f) flat = -0.3f - (0.055f * (past - 19f + wander * 0.6f)) * 1.5f;
        float h = Mathf.Lerp(Land + 0.1f, Mathf.Max(flat, -5.5f), EasedShare.Smooth(past / 4.2f));
        if (z < 110f && causeway < 90f) h = Mathf.Min(h, Mathf.Lerp(-3.6f, h, EasedShare.Smooth((Mathf.Max(causeway - 58f, z - 88f)) / 22f)));
        float dunes = 1.3f + 0.4f * Noise(x / 20f, z / 20f, 8615) + Mathf.Max(0f, (z - 395f) * 0.12f) * (0.75f + 0.6f * Noise(x / 46f, z / 60f, 8617)) + 1.2f * Mathf.Max(0f, Noise(x / 17f + z / 60f, z / 22f, 8619)) * EasedShare.Smooth((z - 398f) / 30f);
        float beside = Mathf.Max(0f, Mathf.Max(West - x, x - East) - 30f - wander * 2f);
        return Mathf.Lerp(h, Mathf.Lerp(dunes, h, EasedShare.Smooth(beside / 40f)), inland);
    }

    public static float Plate(float x, float z, float size)
    {
        x /= size;
        z /= size;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z);
        float a = 9f, b = 9f;
        for (int di = -1; di <= 1; di++)
            for (int dj = -1; dj <= 1; dj++)
            {
                float px = i + di + 0.5f + 0.42f * TestGround.Hash(i + di, j + dj, 8621), pz = j + dj + 0.5f + 0.42f * TestGround.Hash(i + di, j + dj, 8623), d = Mathf.Sqrt((px - x) * (px - x) + (pz - z) * (pz - z));
                if (d < a) (a, b) = (d, a);
                else if (d < b) b = d;
            }
        return b - a;
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float edge = 1f - EasedShare.Smooth((Plate(x, z, 1.15f) - 0.03f) / 0.08f), wet = 1f - EasedShare.Smooth((height - 0.02f + 0.1f * Noise(x / 2f, z / 2f, 8631)) / 0.22f);
        foreach (var g in Greens)
        {
            float d = -Past(x, z, g.x0, g.z0, g.x1, g.z1) + 1.6f * Noise(x / 2.4f, z / 2.4f, 8633);
            if (d <= 0.4f) continue;
            float green = EasedShare.Smooth((d - 0.4f) / 1.4f) * Mathf.Clamp01(0.75f + 0.5f * Noise(x / 5f, z / 5f, 8635));
            return new TestLook(0f, 0f, 0f, (1f - green) * 0.4f, 0.55f + 0.45f * Noise(x / 4f, z / 4f, 8637), sand: (1f - green) * 0.6f);
        }
        float trod = height > 1.2f ? 0.3f + 0.35f * Noise(x / 5f, z / 5f, 8639) : 0.1f, grey = EasedShare.Smooth((slope - 0.35f) / 0.4f) * 0.6f;
        float rest = 1f - wet;
        float snow = rest * edge * 0.5f;
        rest -= snow;
        grey *= rest;
        rest -= grey;
        float earth = rest * Mathf.Clamp01(trod);
        return new TestLook(wet, 0f, grey, earth, 0f, snow: snow, sand: rest - earth);
    }

    TestGroundScatter scatter;

    static readonly PlaceKit Kit = new(SaltQuarterKit.Kinds, SaltQuarterKit.Make, SaltQuarterKit.Said, SaltQuarterKit.Features);

    static readonly Lazy<SaltQuarterPlan> plan = new(() => SaltQuarter.Make(Handed()));

    public static SaltQuarterPlan Plan => plan.Value;

    public static readonly MadePlace[] Places =
    {
        new(SaltQuarter.Key, () => SaltQuarter.Settlement(Plan), () => Laid(SaltQuarter.Key), Kit)
        {
            people = () => Plan.People,
            folk = SaltFolk.At,
            dress = PersonDress.Robe,
            ways = () => Plan.ways.Select(w => (w.name, w.line, w.half)),
            heights = () => Plan.ways.Select(w => (w.name, w.line.Select((p, i) => new Vector3(p.x, w.level[i], p.y)).ToArray(), w.half)),
            still = SaltParts.Waters,
            groundFine = 250f,
        },
    };

    public static ISettlementGround Handed() => new TestSettlementGround(new SaltGround(), HeightAt, new SiteMarks().Point("hill", Hill).Point("dome", Dome));

    public static WorkedGround Laid(string key) => new(key, new SaltGround(), _ => Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(TestGroundVillages.Plan(key), h, key));

    public TestGroundScatter Scatter()
    {
        if (scatter != null) return scatter;
        var s = new TestGroundScatter();
        foreach (var t in Plan.trees) s.trees.Add(t);
        for (int k = 0; k < 260; k++)
        {
            float U(int m) => 0.5f + 0.5f * TestGround.Hash(k * 5 + m, k - m * 3, 8641);
            bool side = U(1) < 0.5f;
            float x = side ? (U(2) < 0.5f ? West - 6f - 9f * U(3) : East + 6f + 9f * U(3)) : Mathf.Lerp(West, East, U(4)), z = side ? Mathf.Lerp(South - 8f, North, U(5)) : South - 5f - 8f * U(3);
            if (Mathf.Abs(x - 240f) < 7f) continue;
            float size = 0.25f + 0.7f * U(6) * U(6);
            s.stones.Add(new TestStone(new Vector3(x, HeightAt(x, z), z), size, 0.6f, 360f * U(7), 0.9f, 0));
        }
        return scatter = s;
    }
}
