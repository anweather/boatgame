using UnityEngine;
using static TownWallPaint;

// What the walls and roofs of the seven great cities of -city-houses-whole are made of, as tones about one (KitGrain lays them on a look's own colour, #1785): the caps' daub over upright stalks and the skin of a cap, the shelf fungus sawn to boards; stone in courses, black, soft or cut from salt, each with its own joints; whitewash over rubble; hides sewn edge to edge, shed scales lapped like shells and laid cord; split palm bound by withies and leaf in rows; tarred strakes and patched sail; and what closes a house: a plaited mat, a pane of scraped skin. All but the fitted ones repeat by the metre and meet themselves at their edges.
public static class TownStuffPaint
{
    readonly struct Block
    {
        public readonly float off, fx, fy;
        public readonly int a, b;

        public Block(float off, float fx, float fy, int a, int b) => (this.off, this.fx, this.fy, this.a, this.b) = (off, fx, fy, a, b);
    }

    static Block Coursed(float u, float v, int across, int rows, float wide, float high, int salt, float stray)
    {
        float y = v * rows, x;
        int row = Mathf.FloorToInt(y);
        float Bed(int r) => r + stray * (U(Round(r, rows), 7, salt) - 0.5f);
        if (y < Bed(row)) row--;
        else if (y >= Bed(row + 1)) row++;
        int b = Round(row, rows);
        x = u * across + 0.5f * (b % 2) + 0.4f * U(b, 3, salt);
        int k = Mathf.FloorToInt(x);
        float Head(int i) => i + 0.55f * (U(Round(i, across), b, salt + 1) - 0.5f);
        if (x < Head(k)) k--;
        else if (x >= Head(k + 1)) k++;
        float left = Head(k), right = Head(k + 1), low = Bed(row), top = Bed(row + 1);
        float off = Mathf.Min(Mathf.Min(x - left, right - x) * wide / across, Mathf.Min(y - low, top - y) * high / rows);
        return new Block(off, (x - left) / (right - left), (y - low) / (top - low), Round(k, across), b);
    }

    static Color Lit(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    public static readonly KitStuff StalkDaub = new("stalk daub", GrainWay.Standing, 3.84f, 3.84f, 0, 1024, 1024, (u, v) =>
    {
        const int stalks = 40;
        float sway = 0.35f * (W(u, v, 20, 3, 9801) - 0.5f), x = u * stalks + sway, f = x - Mathf.Floor(x);
        int s = Round(Mathf.FloorToInt(x), stalks);
        float round = Mathf.Sqrt(Mathf.Max(0f, 1f - (2f * f - 1f) * (2f * f - 1f))), fibre = W(u, v, 260, 12, 9802), grain = W(u, v, 256, 256, 9803), broad = W(u, v, 4, 4, 9804), mid = W(u, v, 15, 11, 9805);
        float bare = Ease(0.7f, 0.76f, 0.52f * W(u, v, 5, 4, 9806) + 0.33f * mid + 0.15f * W(u, v, 60, 40, 9807)), smear = W(u + 0.125f * v, v, 16, 70, 9808);
        float stalk = (0.42f + 0.5f * round) * (0.8f + 0.3f * U(s, 1, 9809)) * (0.84f + 0.3f * fibre);
        float daub = 0.9f + 0.17f * broad + 0.12f * mid + 0.1f * (smear - 0.5f) + 0.05f * (grain - 0.5f) + 0.03f * (round - 0.7f);
        daub *= 1f - 0.24f * GrainPaint.Crack(u, v, 7, 7, 9810, 0.012f) - 0.16f * GrainPaint.Spots(u, v, 60, 60, 9811, 0.3f, 0.05f, 0.28f, 0.7f);
        float edge = Ease(0f, 0.5f, bare) * Ease(1f, 0.5f, bare);
        var under = new Color(stalk * 0.98f, stalk * 0.86f, stalk * 0.66f, 1f);
        return Color.Lerp(Lit(Toned(daub, 0.05f * (0.5f - broad)), 1f - 0.3f * edge), under, bare);
    });

    public static readonly KitStuff CapRind = new("cap rind", GrainWay.Down, 3.84f, 3.84f, 0, 1024, 1024, (u, v) =>
    {
        float broad = W(u, v, 4, 4, 9821), ray = W(u, v, 5, 120, 9822), hair = W(u, v, 14, 300, 9823), mid = W(u, v, 13, 13, 9824);
        float c = 0.62f + 0.34f * broad + 0.3f * ray + 0.16f * hair + 0.18f * mid;
        float scale = GrainPaint.Spots(u, v, 15, 15, 9825, 0.55f, 0.1f, 0.36f, 0.5f) * Ease(0.1f, 0.4f, W(u, v, 90, 90, 9826)), split = GrainPaint.Crack(u, v, 5, 11, 9827, 0.016f);
        c *= 1f - 0.4f * split;
        var skin = new Color(c * (1f + 0.1f * (broad - 0.5f)), c, c * (1f - 0.12f * (broad - 0.5f)), 1f);
        float pale = 1.55f + 0.5f * (mid - 0.5f);
        return Color.Lerp(skin, new Color(pale, pale * 1.12f, pale * 1.16f, 1f), 0.72f * scale);
    });

    public static readonly KitStuff ShelfBoards = new("shelf boards", GrainWay.Along, 2.56f, 1.28f, 4, 1024, 512, (u, v) =>
    {
        const int rows = 4;
        int r = Mathf.Min((int)(v * rows), rows - 1);
        float f = v * rows - r, off = Mathf.Min(f, 1f - f) * 1.28f / rows, bent = v + 0.05f * (W(u, v, 3, 4, 9831) - 0.5f);
        bent -= Mathf.Floor(bent);
        float ring = W(u, bent, 2, 34, 9832), fine = W(u, bent, 6, 110, 9833), nap = W(u, v, 200, 100, 9834), broad = W(u, v, 5, 4, 9835);
        float c = (0.86f + 0.26f * U(r, 1, 9836)) * (0.6f + 0.42f * Ease(0.25f, 0.75f, ring) + 0.18f * fine + 0.1f * nap + 0.14f * broad);
        c *= 1f - 0.6f * Ease(0.008f, 0.002f, off);
        return Toned(c, 0.1f * (0.5f - ring));
    });

    static Color Rock(float u, float v, Block s, float grain, int salt, float own, float joint, float deep, float round, Color warm)
    {
        float mid = W(u, v, 40, 20, salt + 11), broad = W(u, v, 5, 3, salt + 12), face = Ease(joint, joint * 2.6f, s.off + 0.006f * (W(u, v, 90, 45, salt + 13) - 0.5f));
        float c = (1f - own * 0.5f + own * U(s.a, s.b, salt + 14)) * (0.74f + 0.22f * mid + 0.22f * grain + 0.12f * broad);
        c *= 1f + round * (Ease(0.45f, 0.95f, s.fy) - 0.8f * Ease(0.4f, 0.02f, s.fy));
        c *= 1f - 0.22f * Ease(0.62f, 0.86f, W(u, v, 26, 5, salt + 15)) * broad;
        float rust = U(s.a, s.b, salt + 16) * U(s.a, s.b, salt + 16);
        var stone = new Color(c * Mathf.Lerp(1f, warm.r, rust), c * Mathf.Lerp(1f, warm.g, rust), c * Mathf.Lerp(1f, warm.b, rust), 1f);
        return Color.Lerp(Toned(deep * (0.8f + 0.4f * grain)), stone, face);
    }

    public static readonly KitStuff BlackCourses = new("black courses", GrainWay.Standing, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        float bentU = u + 0.004f * (W(u, v, 30, 15, 9841) - 0.5f), bentV = v + 0.012f * (W(u, v, 22, 12, 9842) - 0.5f), grain = W(u, v, 230, 115, 9843), hole = GrainPaint.Spots(u, v, 110, 55, 9844, 0.55f, 0.08f, 0.4f, 0.5f);
        var s = Coursed(bentU, bentV, 9, 8, 3.84f, 1.92f, 9845, 0.34f);
        var c = Rock(u, v, s, grain, 9850, 0.62f, 0.009f, 0.46f, 0.16f, new Color(1.22f, 0.99f, 0.88f, 1f));
        float dust = 0.45f * Ease(0.64f, 0.8f, W(u, v, 24, 14, 9846)) * Ease(0.3f, 0.6f, grain);
        return Color.Lerp(Lit(c, 1f - 0.42f * hole), new Color(1.9f, 1.8f, 1.7f, 1f), dust);
    }, runsOn: true);

    public static readonly KitStuff LedgeRock = new("ledge rock", GrainWay.Standing, 7.68f, 7.68f, 0, 1024, 1024, (u, v) =>
    {
        const int beds = 6;
        float broad = W(u, v, 3, 3, 9934), mid = W(u, v, 14, 12, 9935), fine = W(u, v, 70, 64, 9942), grain = W(u, v, 256, 256, 9933), up = Mathf.Repeat(v + 0.1f * (broad - 0.5f) + 0.035f * (mid - 0.5f) + 0.008f * (fine - 0.5f), 1f) * beds;
        int bed = Mathf.Min((int)up, beds - 1);
        float within = up - bed, own = U(bed, 1, 9936), side = u + 0.05f * (W(u, v, 5, 9, 9943) - 0.5f) + own;
        int many = 5 + (int)(4f * U(bed, 2, 9944)), block = (int)Mathf.Floor(Mathf.Repeat(side, 1f) * many);
        float across = Mathf.Repeat(side, 1f) * many - block, proud = U(bed * 17 + block, 3, 9945), open = Ease(0.35f, 0.6f, W(u, v, 11, 10, 9946));
        float c = (0.66f + 0.34f * proud) * (0.62f + 0.2f * broad + 0.22f * mid + 0.16f * fine + 0.12f * grain);
        c *= 1f - 0.55f * open * Ease(0.09f, 0.015f, within) - 0.4f * open * Ease(0.045f, 0.01f, Mathf.Min(across, 1f - across));
        c *= 1f + 0.2f * Ease(0.8f, 0.97f, within) - 0.16f * Ease(0.35f, 0.05f, within);
        float sat = Ease(0.36f, 0.62f, W(u, v, 9, 7, 9941)), spilt = Ease(0.5f, 0.8f, W(u, v, 48, 5, 9939)) * Ease(0f, 0.85f, within), white = Mathf.Clamp01(0.42f + 0.3f * sat + 0.5f * Ease(0.8f, 0.96f, within) + 0.4f * spilt) * (0.75f + 0.35f * fine), runs = Ease(0.6f, 0.78f, W(u, v, 26, 2, 9947)) * (0.5f + 0.5f * mid);
        return Color.Lerp(Toned(0.7f * c, 0.04f * (0.5f - broad)), Toned(0.72f + 0.3f * c), Mathf.Min(1f, white * 1.35f) * (1f - 0.75f * runs));
    }, runsOn: true);

    public static readonly KitStuff SoftCourses = new("soft courses", GrainWay.Standing, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        float bentU = u + 0.007f * (W(u, v, 24, 12, 9861) - 0.5f), bentV = v + 0.018f * (W(u, v, 18, 10, 9862) - 0.5f), grain = W(u, v, 180, 90, 9863), hole = GrainPaint.Spots(u, v, 70, 35, 9864, 0.5f, 0.08f, 0.4f, 0.55f);
        var s = Coursed(bentU, bentV, 8, 7, 3.84f, 1.92f, 9865, 0.4f);
        var c = Rock(u, v, s, grain, 9870, 0.36f, 0.011f, 0.58f, 0.13f, new Color(1.14f, 0.96f, 0.84f, 1f));
        return Lit(c, 1f - 0.34f * hole);
    }, runsOn: true);

    public static readonly KitStuff SaltCourses = new("salt courses", GrainWay.Standing, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        float bentV = v + 0.008f * (W(u, v, 14, 8, 9881) - 0.5f), grain = W(u, v, 256, 128, 9882), layer = W(u, v, 4, 44, 9883), glint = Ease(0.8f, 0.92f, W(u, v, 210, 105, 9884));
        var s = Coursed(u, bentV, 7, 6, 3.84f, 1.92f, 9885, 0.12f);
        float shift = U(s.a, s.b, 9886), bed = W(u, Mathf.Repeat(v + shift, 1f), 5, 40, 9887), worn = GrainPaint.Spots(u, v, 40, 20, 9888, 0.35f, 0.08f, 0.4f, 0.9f);
        float c = (0.84f + 0.22f * U(s.a, s.b, 9889)) * (0.84f + 0.14f * bed + 0.1f * grain + 0.06f * layer) + 0.1f * glint;
        c *= 1f - 0.18f * worn - 0.12f * Ease(0.3f, 0f, s.fy);
        float rose = 0.16f * Ease(0.45f, 0.85f, bed) * U(s.a, s.b, 9890) + 0.05f * worn;
        var block = new Color(c * (1f + 0.2f * rose), c * (1f - 0.65f * rose), c * (1f - 0.35f * rose), 1f);
        return Color.Lerp(new Color(0.66f, 0.58f, 0.58f, 1f), block, Ease(0.004f, 0.014f, s.off));
    }, runsOn: true);

    public static readonly KitStuff DressedCourses = new("dressed courses", GrainWay.Standing, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        float grain = W(u, v, 256, 128, 9941), mid = W(u, v, 34, 17, 9942), broad = W(u, v, 5, 3, 9943), run = W(u, v, 46, 3, 9944);
        var s = Coursed(u, v + 0.004f * (W(u, v, 14, 8, 9945) - 0.5f), 6, 6, 3.84f, 1.92f, 9946, 0.1f);
        float c = (0.90f + 0.15f * U(s.a, s.b, 9947)) * (0.86f + 0.10f * mid + 0.09f * grain + 0.07f * broad) * (1f - 0.09f * Ease(0.62f, 0.9f, run)) * (1f - 0.09f * Ease(0.16f, 0f, s.fy));
        c *= 1f - 0.16f * GrainPaint.Spots(u, v, 60, 30, 9948, 0.3f, 0.05f, 0.25f, 0.6f);
        float warm = 0.055f * (U(s.a, s.b, 9949) - 0.35f);
        return Color.Lerp(new Color(0.60f, 0.545f, 0.465f, 1f), new Color(c * (1f + warm), c, c * (1f - 1.5f * warm), 1f), Ease(0.003f, 0.012f, s.off + 0.004f * (grain - 0.5f)));
    }, runsOn: true);

    public static readonly KitStuff RoughCourses = new("rough courses", GrainWay.Standing, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        float bentU = u + 0.009f * (W(u, v, 30, 15, 9951) - 0.5f), bentV = v + 0.022f * (W(u, v, 24, 12, 9952) - 0.5f), grain = W(u, v, 220, 110, 9953), mid = W(u, v, 48, 24, 9954), broad = W(u, v, 4, 3, 9955);
        var s = Coursed(bentU, bentV, 11, 8, 3.84f, 1.92f, 9956, 0.62f);
        float own = U(s.a, s.b, 9957), c = (0.80f + 0.26f * own) * (0.80f + 0.17f * mid + 0.13f * grain + 0.09f * broad) * (1f + 0.12f * (Ease(0.4f, 0.95f, s.fy) - Ease(0.35f, 0f, s.fy)));
        float hue = U(s.a, s.b, 9958), warm = hue > 0.74f ? 0.032f : hue < 0.25f ? -0.02f : 0.006f;
        var stone = new Color(c * (1f + warm), c, c * (1f - 1.3f * warm), 1f);
        var mortar = 0.90f + 0.12f * grain;
        return Color.Lerp(new Color(0.76f * mortar, 0.715f * mortar, 0.64f * mortar, 1f), stone, Ease(0.004f, 0.018f, s.off + 0.010f * (mid - 0.5f)));
    }, runsOn: true);

    public static readonly KitStuff SaltPlaster = new("salt plaster", GrainWay.Standing, 5.12f, 2.56f, 0, 1024, 512, (u, v) =>
    {
        float broad = W(u, v, 5, 3, 9901), mid = W(u, v, 22, 12, 9902), hand = W(u + 4f / 14f * v, v, 14, 44, 9903), grain = W(u, v, 256, 128, 9904), drip = Ease(0.6f, 0.86f, W(u, v, 60, 3, 9905));
        var s = Coursed(u, v, 9, 8, 5.12f, 2.56f, 9906, 0.12f);
        float off = Ease(0.69f, 0.73f, 0.55f * W(u, v, 8, 5, 9907) + 0.35f * mid + 0.1f * grain), rim = Ease(0f, 0.5f, off) * Ease(1f, 0.5f, off);
        float c = 0.86f + 0.13f * broad + 0.07f * mid + 0.1f * hand + 0.05f * grain;
        c *= 1f - 0.12f * drip * broad - 0.3f * GrainPaint.Crack(u, v, 6, 4, 9908, 0.007f);
        float under = (0.76f + 0.16f * U(s.a, s.b, 9909) + 0.16f * grain) * (0.62f + 0.38f * Ease(0.004f, 0.02f, s.off));
        return Lit(Color.Lerp(Toned(c, 0.03f * (0.5f - broad)), new Color(under * 1.03f, under * 0.93f, under * 0.93f, 1f), off), 1f - 0.22f * rim);
    }, runsOn: true);

    public static readonly KitStuff LimedRubble = new("limed rubble", GrainWay.Standing, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        const int across = 11, up = 8;
        float x = u * across + 0.5f * (W(u, v, across * 2, up * 2, 9921) - 0.5f), y = v * up + 0.4f * (W(u, v, across * 2, up * 2, 9922) - 0.5f);
        var s = StoneAt(x, y, across, up, 9923, 0.55f);
        float grain = W(u, v, 256, 128, 9924), broad = W(u, v, 5, 3, 9925), mid = W(u, v, 34, 17, 9926), brush = W(u, v, 90, 7, 9927), gap = Ease(0.2f, 0.02f, s.edge);
        float lime = 0.93f + 0.1f * broad + 0.08f * brush + 0.07f * grain;
        lime *= 1f + 0.2f * s.dy - 0.15f * gap;
        lime *= 1f - 0.14f * Ease(0.62f, 0.88f, W(u, v, 48, 3, 9928));
        float worn = Ease(0.7f, 0.77f, 0.5f * U(s.a, s.b, 9929) + 0.35f * W(u, v, 9, 6, 9930) + 0.15f * mid) * Ease(0.03f, 0.16f, s.edge + 0.1f * (mid - 0.5f));
        float bare = (0.46f + 0.2f * U(s.a, s.b, 9931)) * (0.75f + 0.3f * grain + 0.25f * mid) * (1f + 0.35f * s.dy);
        return Color.Lerp(Toned(lime, 0.04f * (0.6f - broad)), new Color(bare, bare * 0.99f, bare * 1.02f, 1f), 0.92f * worn);
    }, runsOn: true);

    public static readonly KitStuff SewnHide = new("sewn hide", GrainWay.Standing, 3.84f, 3.84f, 0, 1024, 1024, (u, v) =>
    {
        const int across = 4, rows = 4;
        float bentU = u + 0.03f * (W(u, v, 5, 5, 9941) - 0.5f), bentV = v + 0.03f * (W(u, v, 5, 5, 9942) - 0.5f);
        var s = Coursed(bentU, bentV, across, rows, 3.84f, 3.84f, 9943, 0.3f);
        float broad = W(u, v, 7, 7, 9944), grain = W(u, v, 256, 256, 9945), hair = W(u, v, 150, 26, 9946), crease = GrainPaint.Crack(u, v, 9, 9, 9947, 0.02f), blotch = Ease(0.5f, 0.75f, W(u, v, 9, 7, 9948));
        float own = U(s.a, s.b, 9949), c = (0.7f + 0.5f * own) * (0.74f + 0.26f * broad + 0.16f * hair + 0.1f * grain) * (1f - 0.22f * crease) * (1f - 0.24f * blotch * U(s.a, s.b, 9950));
        c *= 1f + 0.14f * Ease(0.07f, 0.03f, s.off);
        bool up = Mathf.Min(s.fx, 1f - s.fx) * 0.96f < Mathf.Min(s.fy, 1f - s.fy) * 0.96f;
        float along = (up ? v : u) * 3.84f / 0.06f, tick = Mathf.Abs(along - Mathf.Floor(along) - 0.5f);
        float seam = Ease(0.012f, 0.005f, s.off), stitch = Ease(0.3f, 0.2f, tick) * Ease(0.036f, 0.03f, s.off);
        var hide = new Color(c * (1.05f + 0.1f * (own - 0.5f)), c, c * (0.94f - 0.12f * (own - 0.5f)), 1f);
        return Color.Lerp(Color.Lerp(hide, Toned(0.28f), seam), new Color(1.7f, 1.5f, 1.2f, 1f), 0.85f * stitch);
    }, runsOn: true);

    public static readonly KitStuff ShellLaps = new("shell laps", GrainWay.Down, 2.56f, 2.56f, 0, 1024, 1024, (u, v) =>
    {
        const int rows = 8, across = 9;
        float y = (1f - u) * rows;
        for (int step = 0; step <= 1; step++)
        {
            int row = Mathf.FloorToInt(y) + 1 - step, b = Round(row, rows);
            float x = v * across + 0.5f * (b % 2), k = Mathf.Floor(x), fx = (x - k - 0.5f) * 2f;
            int a = Round((int)k, across);
            float foot = row - 0.42f + 0.34f * fx * fx + 0.1f * (U(a, b, 9961) - 0.5f), up = y - foot;
            if (up < 0f && step == 0) continue;
            float ridge = W(u, v, 30, 170, 9962), ring = 0.5f + 0.5f * Mathf.Sin(24f * Mathf.Sqrt(fx * fx * 0.5f + (up - 1.2f) * (up - 1.2f))), own = U(a, b, 9963), gleam = Ease(0.7f, 0.05f, Mathf.Abs(fx + 0.35f)) * Ease(0f, 0.3f, up);
            float c = (0.66f + 0.4f * own) * (0.78f + 0.16f * ridge + 0.12f * ring + 0.28f * gleam) * (1f - 0.3f * Ease(0.72f, 1f, Mathf.Abs(fx)));
            c *= 1f + 0.4f * Ease(0.09f, 0.02f, up);
            c *= 1f - 0.5f * Ease(0.75f, 1.15f, up);
            float hue = U(a, b, 9964) - 0.5f;
            return new Color(c * (1f + 0.16f * hue), c * (1f - 0.04f * hue), c * (1f - 0.12f * hue), 1f);
        }
        return Toned(0.3f);
    });

    public static readonly KitStuff Cord = new("laid cord", GrainWay.Along, 0.64f, 0.32f, 0, 256, 128, (u, v) =>
    {
        float turn = u * 12f + v * 4f, f = turn - Mathf.Floor(turn), strand = Mathf.Sqrt(Mathf.Max(0f, 1f - (2f * f - 1f) * (2f * f - 1f)));
        return Toned((0.4f + 0.72f * strand) * (0.8f + 0.36f * W(u, v, 70, 60, 9971)), 0.05f * (strand - 0.5f));
    });

    public static readonly KitStuff SplitPalm = new("split palm", GrainWay.Standing, 2.56f, 2.56f, 0, 1024, 1024, (u, v) =>
    {
        const int boards = 26, bands = 4;
        float x = u * boards + 0.5f + 0.18f * (W(u, v, 26, 3, 9981) - 0.5f), f = x - Mathf.Floor(x);
        int s = Round(Mathf.FloorToInt(x), boards);
        float round = Mathf.Sqrt(Mathf.Max(0f, 1f - (2f * f - 1f) * (2f * f - 1f))), gap = Ease(0.12f, 0.03f, Mathf.Min(f, 1f - f)), fibre = W(u, v, 230, 7, 9982), fleck = Ease(0.66f, 0.8f, W(u, v, 180, 26, 9983)), ring = W(u, Mathf.Repeat(v + U(s, 4, 9984), 1f), boards, 20, 9985);
        float c = (0.8f + 0.36f * U(s, 1, 9986)) * (0.6f + 0.32f * round + 0.22f * fibre + 0.1f * ring) * (1f - 0.3f * fleck);
        c *= 1f - 0.3f * Ease(0.6f, 0.85f, W(u, v, 9, 4, 9987));
        float hue = 0.14f * (U(s, 2, 9986) - 0.5f);
        var board = Color.Lerp(new Color(c * (1f + hue), c, c * (1f - 1.4f * hue), 1f), Toned(0.26f), 0.85f * gap);
        float y = v * bands + 0.02f * (W(u, v, 9, 4, 9988) - 0.5f), at = Mathf.Abs(y - Mathf.Floor(y) - 0.5f) * 2.56f / bands, withy = Ease(0.026f, 0.021f, at), under = Ease(0.05f, 0.026f, at);
        float cross = Mathf.Abs(f - 0.5f), tie = s % 3 == 0 ? Ease(0.32f, 0.22f, cross) * Ease(0.045f, 0.038f, at) : 0f, w = (0.55f + 0.4f * Ease(0.026f, 0.004f, at)) * (0.85f + 0.3f * W(u, v, 40, 90, 9989));
        board = Lit(board, 1f - 0.35f * under);
        board = Color.Lerp(board, new Color(w * 0.95f, w * 0.72f, w * 0.6f, 1f), withy);
        return Color.Lerp(board, new Color(1.25f, 1.12f, 0.9f, 1f), 0.85f * tie);
    }, runsOn: true);

    public static readonly KitStuff LeafRows = new("leaf rows", GrainWay.Down, 2.56f, 2.56f, 0, 1024, 1024, (u, v) =>
    {
        const int rows = 10, leaves = 44;
        float y = (1f - u) * rows;
        for (int step = 0; step <= 1; step++)
        {
            int row = Mathf.FloorToInt(y) + 1 - step, b = Round(row, rows);
            float x = v * leaves + 0.37f * b, k = Mathf.Floor(x), fx = Mathf.Abs(x - k - 0.5f) * 2f;
            int a = Round((int)k, leaves);
            float foot = row - 0.3f - 0.3f * U(a, b, 9991) + 0.24f * fx * fx + 0.16f * (W(u, v, rows, 8, 9992) - 0.5f), up = y - foot;
            if (up < 0f && step == 0) continue;
            float vein = W(u, v, 12, 330, 9993), own = U(a, b, 9994), patch = W(u, v, 3, 4, 9995);
            float c = (0.62f + 0.55f * own) * (0.72f + 0.32f * vein) * (0.84f + 0.3f * patch) * (1f - 0.35f * Ease(0.7f, 1f, fx));
            c *= 1f + 0.22f * Ease(0.16f, 0.02f, up);
            c *= 1f - 0.55f * Ease(0.6f, 1.05f, up);
            return Toned(c, 0.12f * (U(a, b, 9996) - 0.5f) + 0.08f * (patch - 0.5f));
        }
        return Toned(0.3f);
    });

    public static readonly KitStuff TarredStrakes = new("tarred strakes", GrainWay.Along, 3.84f, 1.28f, 5, 1024, 512, (u, v) =>
    {
        const int rows = 5;
        int r = Mathf.Min((int)(v * rows), rows - 1);
        float f = v * rows - r, off = Mathf.Min(f, 1f - f) * 1.28f / rows, ring = W(u, v, 5, 60, 10001), fine = W(u, v, 16, 190, 10002), broad = W(u, v, 5, 5, 10003), run = W(u, v, 90, 7, 10004), gloss = Ease(0.62f, 0.86f, W(u, v, 12, 30, 10005));
        float c = (0.78f + 0.4f * U(r, 1, 10006)) * (0.62f + 0.3f * ring + 0.22f * fine + 0.24f * broad) + 0.5f * gloss * Ease(0.35f, 0.7f, run);
        float worn = Ease(0.6f, 0.72f, 0.5f * W(u, v, 8, 9, 10007) + 0.3f * ring + 0.2f * fine), butt = Mathf.Abs(Mathf.Repeat(u * 2f + U(r, 2, 10006), 1f) - 0.5f) * 1.92f;
        var plank = Color.Lerp(Toned(c, -0.02f), new Color(2.9f, 2.35f, 1.8f, 1f), 0.62f * worn * (0.6f + 0.6f * fine));
        float nail = Mathf.Sqrt(Mathf.Pow((Mathf.Repeat(u * 16f, 1f) - 0.5f) * 0.24f, 2f) + Mathf.Pow((Mathf.Min(f, 1f - f) - 0.16f) * 0.256f, 2f));
        plank = Color.Lerp(plank, new Color(1.9f, 1.2f, 0.75f, 1f), 0.8f * Ease(0.011f, 0.006f, nail));
        return Lit(plank, (1f - 0.72f * Ease(0.012f, 0.004f, off)) * (1f + 0.35f * Ease(0.024f, 0.013f, off)) * (1f - 0.6f * Ease(0.009f, 0.004f, butt)));
    });

    public static readonly KitStuff PatchedSail = new("patched sail", GrainWay.Along, 2.56f, 2.56f, 0, 1024, 1024, (u, v) =>
    {
        const int cloths = 5;
        float weave = 0.5f * W(u, v, 256, 40, 10021) + 0.5f * W(u, v, 40, 256, 10022), fold = W(u, v, 3, 9, 10023), broad = W(u, v, 4, 4, 10024), f = Mathf.Abs(Mathf.Repeat(v * cloths, 1f) - 0.5f), seam = (0.5f - f) * 2.56f / cloths;
        var s = Coursed(u, v, 4, 5, 2.56f, 2.56f, 10025, 0.5f);
        float dx = Mathf.Abs(s.fx - 0.5f), dy = Mathf.Abs(s.fy - 0.5f), inX = (0.18f + 0.18f * U(s.a, s.b, 10026) - dx) * 0.64f, inY = (0.2f + 0.16f * U(s.a, s.b, 10027) - dy) * 0.51f, inside = Mathf.Min(inX, inY);
        bool patched = U(s.a, s.b, 10028) < 0.42f && inside > 0f;
        float c = (0.8f + 0.2f * weave) * (0.72f + 0.26f * fold + 0.22f * broad) * (1f - 0.4f * Ease(0.007f, 0.003f, seam)) * (1f - 0.22f * Ease(0.6f, 0.8f, W(u, v, 9, 6, 10029)));
        if (!patched) return Toned(c, 0.06f * (broad - 0.4f));
        float own = 0.72f + 0.6f * U(s.a, s.b, 10030), hue = 0.24f * (U(s.a, s.b, 10031) - 0.5f), tick = Mathf.Repeat((inX < inY ? v : u) * 2.56f / 0.035f, 1f), sewn = Ease(0.024f, 0.02f, inside) * Ease(0.008f, 0.012f, inside) * (tick < 0.5f ? 1f : 0f);
        return Lit(Toned(c * own, hue), (1f - 0.5f * Ease(0.006f, 0.001f, inside)) * (1f - 0.45f * sewn));
    });

    public static readonly KitStuff Trodden = new("trodden floor", GrainWay.Standing, 3.84f, 3.84f, 0, 1024, 1024, (u, v) =>
    {
        float broad = W(u, v, 4, 4, 10041), mid = W(u, v, 17, 17, 10042), grain = W(u, v, 256, 256, 10043), stone = GrainPaint.Spots(u, v, 46, 46, 10044, 0.4f, 0.08f, 0.42f, 0.5f), scuff = W(u + 6f / 22f * v, v, 22, 60, 10045);
        float c = 0.66f + 0.3f * broad + 0.2f * mid + 0.16f * grain + 0.12f * scuff;
        c *= 1f + 0.35f * stone * (W(u, v, 46, 46, 10046) - 0.35f);
        c *= 1f - 0.2f * GrainPaint.Crack(u, v, 9, 9, 10047, 0.014f);
        return Toned(c, 0.08f * (0.5f - broad));
    });

    public static readonly KitStuff Plaited = new("plaited mat", GrainWay.Fitted, 2.4f, 1.8f, 1, 1024, 768, (u, v) =>
    {
        const int across = 48, up = 36;
        float x = u * across, y = v * up;
        int i = (int)x, j = (int)y;
        bool over = (i / 2 + j / 2) % 2 == 0;
        float fx = x - i, fy = y - j, lie = over ? fx : fy, end = over ? Mathf.Repeat(y, 2f) * 0.5f : Mathf.Repeat(x, 2f) * 0.5f, edge = Mathf.Min(lie, 1f - lie);
        float c = (0.86f + 0.22f * (over ? U(i, j / 2, 10061) : U(i / 2, j, 10062))) * (0.7f + 0.3f * Ease(0f, 0.3f, edge) + 0.14f * W(u, v, 240, 180, 10063)) * (0.72f + 0.28f * Ease(0f, 0.35f, Mathf.Min(end, 1f - end)));
        int panel = (int)(u * 3f);
        float side = Mathf.Repeat(u * 3f, 1f), rim = Mathf.Min(Mathf.Min(side, 1f - side) * 0.8f, Mathf.Min(v, 1f - v) * 1.8f), dye = Ease(0.03f, 0.024f, Mathf.Abs(rim - 0.13f)) * (U(panel, 1, 10064) < 0.7f ? 1f : 0f);
        return Lit(Color.Lerp(Toned(c, 0.05f), new Color(0.62f * c, 0.4f * c, 0.34f * c, 1f), 0.8f * dye), 1f - 0.4f * Ease(0.03f, 0.01f, rim));
    }, 3);

    public static readonly KitStuff SkinPane = new("skin pane", GrainWay.Fitted, 3.2f, 1f, 1, 1024, 256, (u, v) =>
    {
        const int panes = 4;
        int w = Mathf.Min((int)(u * panes), panes - 1);
        float x = u * panes - w, broad = W(u, v, 11, 4, 10081), vein = GrainPaint.Crack(u, v, 14, 5, 10082, 0.03f), grain = W(u, v, 256, 80, 10083);
        float rim = Mathf.Min(Mathf.Min(x, 1f - x) * 0.8f, Mathf.Min(v, 1f - v)), thong = Mathf.Repeat((Mathf.Min(x, 1f - x) * 0.8f < Mathf.Min(v, 1f - v) ? v : x * 0.8f) * 11f, 1f);
        float c = 0.76f + 0.3f * broad + 0.12f * grain + 0.24f * Ease(0f, 0.3f, rim) - 0.26f * vein;
        c *= 1f - 0.55f * Ease(0.045f, 0.03f, rim) * Ease(0.2f, 0.12f, Mathf.Abs(thong - 0.5f));
        return Toned(c, 0.12f * (0.6f - broad));
    }, 4);
}
