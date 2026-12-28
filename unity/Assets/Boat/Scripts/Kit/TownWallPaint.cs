using UnityEngine;

// What a great city's walls and roofs look like close to, as tones about one (KitGrain lays them on a look's own colour): flint knapped square on one face and set in pale lime, each stone its own dark, its broken face catching the light and some with their white skin left on; dressed chalk, one block to each part of its picture with its joint round it; the boulders of a wall's foot; combed straw in courses down a roof; the ridge's straw held by crossed spars over a cut edge; a window's small panes in lead, each with its own share of the sky. The first two and the boulders repeat by the metre, the blocks, the ridge and the panes are fitted whole to the face they are on (GrainWay.Fitted).
public static class TownWallPaint
{
    internal static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    internal static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    internal static float W(float u, float v, int around, int up, int salt) => HullPaint.Woven(u * around, v * up, around, up, salt);

    internal static Color Toned(float by, float warm = 0f) => new(by * (1f + warm), by, by * (1f - warm), 1f);

    internal static int Round(int i, int n) => ((i % n) + n) % n;

    internal readonly struct Stone
    {
        public readonly float edge, dx, dy;
        public readonly int a, b;

        public Stone(float edge, float dx, float dy, int a, int b) => (this.edge, this.dx, this.dy, this.a, this.b) = (edge, dx, dy, a, b);
    }

    internal static Stone StoneAt(float x, float y, int around, int up, int salt, float strays)
    {
        int iy = Mathf.FloorToInt(y);
        float near = 9f, next = 9f, nx = 0f, ny = 0f;
        int na = 0, nb = 0;
        for (int j = -1; j <= 1; j++)
        {
            float shift = 0.5f * Round(iy + j, 2);
            int ix = Mathf.FloorToInt(x - shift);
            for (int i = -1; i <= 1; i++)
            {
                int a = Round(ix + i, around), b = Round(iy + j, up);
                float cx = ix + i + shift + 0.5f + strays * (U(a, b, salt) - 0.5f), cy = iy + j + 0.5f + 0.6f * strays * (U(a, b, salt + 1) - 0.5f);
                float dx = x - cx, dy = y - cy, off = Mathf.Max(Mathf.Abs(dx) * 0.94f + 0.18f * Mathf.Abs(dy), Mathf.Abs(dy) * 1.02f + 0.2f * Mathf.Abs(dx)) + 0.14f * (dx * dx + dy * dy);
                if (off < near) (near, next, nx, ny, na, nb) = (off, near, dx, dy, a, b);
                else if (off < next) next = off;
            }
        }
        return new Stone(next - near, nx, ny, na, nb);
    }

    static readonly Color Broken = new(0.5f, 0.47f, 0.45f, 1f), Dull = new(0.86f, 0.83f, 0.78f, 1f), Stained = new(0.98f, 0.84f, 0.67f, 1f), Rind = new(1.62f, 1.55f, 1.38f, 1f), Glassy = new(0.68f, 0.69f, 0.71f, 1f);

    static Color FlintOf(float kind, float black, float honey, float rind) => kind < black ? Broken : kind < black + honey ? Stained : kind < black + honey + rind ? Rind : kind > 0.94f ? Glassy : Dull;

    static Color Limed(Color stone, float set, float grain, float broad)
    {
        float lime = (1.62f + 0.3f * (grain - 0.5f)) * (0.86f + 0.26f * broad);
        return Color.Lerp(new Color(lime * 1.03f, lime, lime * 0.9f, 1f), stone, set);
    }

    public static readonly KitStuff Knapped = new("knapped", GrainWay.Standing, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        const int across = 26, up = 16;
        float x = u * across + 0.35f * (W(u, v, across * 2, up * 2, 9601) - 0.5f), y = v * up + 0.35f * (W(u, v, across * 2, up * 2, 9602) - 0.5f);
        var s = StoneAt(x, y, across, up, 9603, 0.5f);
        float grain = W(u, v, 256, 160, 9606), broad = W(u, v, 5, 3, 9607), set = Ease(0.1f, 0.19f, s.edge + 0.13f * (W(u, v, across * 4, up * 4, 9608) - 0.5f) + 0.13f * (U(s.a, s.b, 9615) - 0.5f));
        float own = U(s.a, s.b, 9609), tilt = 6.28f * U(s.a, s.b, 9610), facet = (s.dx * Mathf.Cos(tilt) + s.dy * Mathf.Sin(tilt)) * 1.6f + 0.55f * (W(u, v, across * 3, up * 3, 9611) - 0.5f);
        float light = 0.74f + 0.34f * own + 0.3f * Ease(-0.1f, 0.12f, facet) + 0.12f * (grain - 0.5f) + 0.5f * Ease(0.82f, 0.94f, W(u, v, across * 3, up * 3, 9612)) * Ease(0.35f, 0.75f, own);
        float skin = U(s.a, s.b, 9613) < 0.24f ? Ease(0.42f, 0.2f, s.edge) : 0.25f * Ease(0.3f, 0.14f, s.edge);
        var face = Color.Lerp(FlintOf(U(s.a, s.b, 9614), 0.38f, 0.15f, 0.08f) * light, Rind, 0.75f * skin);
        return Limed(face, set, grain, broad);
    }, runsOn: true);

    public static readonly KitStuff FieldFlint = new("field flint", GrainWay.Standing, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        const int across = 22, up = 14;
        float x = u * across + 0.6f * (W(u, v, across, up, 9651) - 0.5f), y = v * up + 0.5f * (W(u, v, across, up, 9652) - 0.5f);
        var s = StoneAt(x, y, across, up, 9653, 0.75f);
        float grain = W(u, v, 256, 160, 9656), broad = W(u, v, 5, 3, 9657), size = 0.16f * U(s.a, s.b, 9655), set = Ease(0.1f + size, 0.18f + size, s.edge), own = U(s.a, s.b, 9659);
        float round = 0.72f + 0.4f * Ease(0.12f, 0.6f, s.edge) + 0.22f * s.dy, knob = W(u, v, across * 3, up * 3, 9658);
        var skin = FlintOf(U(s.a, s.b, 9654), 0.18f, 0.2f, 0.27f) * (round * (0.8f + 0.34f * own + 0.24f * (knob - 0.5f) + 0.1f * (grain - 0.5f)));
        float chip = Ease(0.7f, 0.76f, knob + 0.22f * (own - 0.5f));
        return Limed(Color.Lerp(skin, Broken * (0.8f + 0.5f * grain), 0.8f * chip), set, grain, broad);
    }, runsOn: true);

    public static readonly KitStuff Boulders = new("boulders", GrainWay.Standing, 3.84f, 1.92f, 0, 1024, 512, (u, v) =>
    {
        const int across = 9, up = 6;
        float x = u * across + 0.5f * (W(u, v, across * 2, up * 2, 9621) - 0.5f), y = v * up + 0.4f * (W(u, v, across * 2, up * 2, 9622) - 0.5f);
        var s = StoneAt(x, y, across, up, 9623, 0.55f);
        float fine = W(u, v, 200, 100, 9624), mid = W(u, v, 48, 24, 9625), pit = Ease(0.72f, 0.86f, W(u, v, 90, 45, 9626)), moss = Ease(0.62f, 0.8f, W(u, v, 14, 8, 9627)) * Ease(0.3f, 0.6f, mid);
        float round = Ease(0.02f, 0.42f, s.edge), c = (0.8f + 0.4f * U(s.a, s.b, 9628)) * (0.62f + 0.3f * round + 0.24f * mid + 0.2f * fine) * (1f - 0.35f * pit);
        c *= 1f + 0.18f * Ease(0f, 0.4f, s.dy);
        var stone = new Color(c * (1.02f - 0.08f * moss), c * (1f + 0.06f * moss), c * (0.98f - 0.22f * moss), 1f);
        float gap = 0.42f + 0.2f * fine;
        return Color.Lerp(Toned(gap, 0.04f), stone, Ease(0.03f, 0.12f, s.edge));
    }, runsOn: true);

    public static readonly KitStuff Blocks = new("chalk blocks", GrainWay.Fitted, 2.4f, 1.2f, 4, 1024, 512, (u, v) =>
    {
        const int n = 4;
        int a = Mathf.Min((int)(u * n), n - 1), b = Mathf.Min((int)(v * n), n - 1);
        float fx = u * n - a, fy = v * n - b, wander = 0.012f * (W(u, v, 40, 24, 9641) - 0.5f);
        float off = Mathf.Min(Mathf.Min(fx, 1f - fx) * 0.6f, Mathf.Min(fy, 1f - fy) * 0.3f) + wander;
        float broad = W(u, v, 7, 5, 9642), fine = W(u, v, 180, 90, 9643), tool = W(u + 0.5f * v, v, 90, 14, 9644), low = Ease(0.35f, 0f, fy);
        float c = (0.92f + 0.14f * U(a, b, 9645)) * (0.86f + 0.1f * broad + 0.1f * fine + 0.1f * tool) * (1f - 0.1f * low * broad);
        c *= 1f - 0.24f * Ease(0.8f, 0.92f, W(u, v, 60, 36, 9646));
        c *= 1f + 0.06f * Ease(0.028f, 0.018f, off);
        c *= 1f - 0.52f * Ease(0.016f, 0.006f, off);
        return Toned(c, 0.05f * (U(a, b, 9647) - 0.4f));
    }, 4);

    public static readonly KitStuff Combed = new("combed straw", GrainWay.Down, 2.8f, 2.8f, 0, 1024, 1024, (u, v) =>
    {
        const int courses = 6;
        float torn = 0.5f * (W(u, v, courses * 2, 150, 9661) - 0.5f) + 0.55f * (W(u, v, courses, 34, 9662) - 0.5f) + 0.5f * (W(u, v, courses, 5, 9670) - 0.5f), y = Mathf.Repeat(u * courses + torn, courses), f = y - Mathf.Floor(y);
        float leans = v + 0.012f * (W(u, v, 14, 30, 9663) - 0.5f);
        leans -= Mathf.Floor(leans);
        float strand = W(u, leans, 9, 210, 9664), thin = W(u, leans, 22, 440, 9665), clump = W(u, v, 5, 40, 9666), patch = 0.6f * W(u, v, 3, 3, 9667) + 0.4f * W(u, v, 7, 8, 9668), damp = Ease(0.55f, 0.85f, W(u, v, 2, 14, 9671));
        float c = 0.52f + 0.4f * strand + 0.34f * thin + 0.2f * clump + 0.24f * patch;
        c *= 1f - 0.2f * Ease(0.3f, 0f, f) * (0.5f + clump);
        c *= 1f + 0.1f * Ease(0.7f, 0.96f, f);
        c *= 1f - 0.3f * Ease(0.24f, 0.1f, thin) * Ease(0.6f, 0.3f, strand);
        c *= 1f - 0.12f * damp;
        return Toned(c, 0.16f * (patch - 0.5f) + 0.12f * (strand - 0.5f));
    });

    static float Spar(float across, float along, float thick) => Ease(thick, thick * 0.6f, Mathf.Abs(across)) * (0.92f + 0.16f * along);

    public static readonly KitStuff Ridge = new("ridge straw", GrainWay.Fitted, 4f, 0.7f, 1, 1024, 256, (u, v) =>
    {
        const int bays = 8;
        float bay = Mathf.Repeat(u * bays, 1f), across = Mathf.Abs(bay - 0.5f), strand = W(u, v, 340, 5, 9681), clump = W(u, v, 60, 3, 9682);
        float hem = 0.2f - 0.17f * Mathf.Cos((bay - 0.5f) * Mathf.PI) + 0.02f * (strand - 0.5f), c = 0.66f + 0.4f * strand + 0.2f * clump;
        if (v < hem) return Toned(0.62f * c * (0.5f + 0.5f * Ease(hem, hem - 0.13f, v)), -0.03f);
        c *= 1f + 0.2f * Ease(hem + 0.05f, hem + 0.01f, v);
        float inside = Mathf.InverseLerp(0.36f, 0.86f, v), cross = Mathf.Min(Mathf.Abs(across * 2f - inside), Mathf.Abs(across * 2f - (1f - inside)));
        float spar = Mathf.Max(Spar(v - 0.36f, clump, 0.028f), Spar(v - 0.86f, clump, 0.028f));
        if (v > 0.36f && v < 0.86f) spar = Mathf.Max(spar, Ease(0.075f, 0.045f, cross));
        float shade = Mathf.Max(Ease(0.05f, 0.02f, Mathf.Abs(v - 0.315f)), Ease(0.05f, 0.02f, Mathf.Abs(v - 0.815f)));
        c *= 1f - 0.3f * shade;
        return Color.Lerp(Toned(c, 0.05f * (clump - 0.5f)), new Color(0.62f, 0.44f, 0.3f, 1f), spar);
    }, 4);

    public static readonly KitStuff Panes = new("leaded panes", GrainWay.Fitted, 3.2f, 1f, 1, 1024, 256, (u, v) =>
    {
        const int windows = 4, wide = 4, high = 5;
        int w = Mathf.Min((int)(u * windows), windows - 1);
        float x = (u * windows - w) * wide, y = v * high;
        int i = Mathf.Min((int)x, wide - 1), j = Mathf.Min((int)y, high - 1);
        float fx = x - i, fy = y - j, off = Mathf.Min(Mathf.Min(fx, 1f - fx) * 0.2f, Mathf.Min(fy, 1f - fy) * 0.2f);
        float own = U(w * wide + i, j, 9701), ripple = W(u, v, 90, 26, 9702), sky = 0.45f + 1.2f * own * own + 0.55f * Ease(0.25f, 0.95f, 0.6f * fy + 0.4f * fx) * own + 0.24f * (ripple - 0.5f) + 0.25f * v;
        var glass = new Color(sky * 0.9f, sky, sky * 1.12f, 1f);
        return Color.Lerp(new Color(0.42f, 0.42f, 0.42f, 1f), glass, Ease(0.01f, 0.02f, off));
    }, 4);
}
