// The colours an island's broken rock is painted in (#1660), as light: from the colour its cliffs have in its own look, held between a darkest and a palest so chalk and basalt both keep their light and their shade, old stone, weather's dark runs, fresh pale breaks and soft beds; and its turf, whose fourth number says how much of the sea's wet black band stands on it (1 on an open shore, near 0 by still water).
using UnityEngine;

public readonly struct CliffLook
{
    public readonly Vector4 old, dark, fresh, soft, turf, lawn;

    public static CliffLook Of(LayerPage page, Color cliff, Color turf)
    {
        var plain = new CliffLook(cliff, turf);
        if (page == null) return plain;
        Vector3 At(Vector4 v) => new(v.x, v.y, v.z);
        var old = Vector3.Lerp(At(plain.old), page.colour, page.own);
        float bright = (old.x + old.y + old.z) / 3f;
        return new CliffLook(plain.lawn, old, old * 0.4f, Vector3.Lerp(old * 1.6f, new Vector3(1f, 0.96f, 0.88f) * (bright * 1.7f), 0.35f), page.softColour, page.floor != Vector3.zero ? page.floor : page.GrowsItsOwn ? page.growth : page.turfToTheRim ? Growing(At(plain.turf)) : At(plain.turf));
    }

    public static Vector3? LawnBy(BrokenCliffs of, IMadeGround made)
    {
        const float Every = 31f, Bright = 1.2f;
        if (made == null) return null;
        var sum = Vector3.zero;
        int many = 0;
        for (float z = -of.half; z < of.half; z += Every)
            for (float x = -of.half; x < of.half; x += Every)
            {
                var at = new Vector2(x, z);
                if (!of.ByAHeap(x, z) || of.Drawn(x, z) < 1f || !MadeLooks.Turf(made, at)) continue;
                var c = MadeLooks.Drawn(made, at, out bool water, out _);
                if (water) continue;
                sum += new Vector3(c.r, c.g, c.b);
                many++;
            }
        return many == 0 ? null : sum * (Bright / many);
    }

    public CliffLook OnLawn(Vector3 light) => new(Whole(light), old, dark, fresh, soft, turf);

    static readonly Vector3 SaltGrass = new(0.15f, 0.135f, 0.06f);

    static Vector3 Growing(Vector3 turf)
    {
        float most = Mathf.Max(turf.x, Mathf.Max(turf.y, turf.z)), least = Mathf.Min(turf.x, Mathf.Min(turf.y, turf.z));
        return Vector3.Lerp(turf, SaltGrass, Mathf.Clamp01((least / Mathf.Max(most, 0.01f) - 0.6f) / 0.2f));
    }

    public CliffLook(Color cliff, Color turf)
    {
        Vector3 c = Light(cliff), g = Light(turf);
        float bright = Mathf.Max(0.05f, (c.x + c.y + c.z) / 3f);
        var tone = c * Mathf.Clamp(0.9f, 0.07f / bright, 0.42f / bright);
        old = Whole(tone);
        dark = Whole(tone * 0.42f);
        fresh = Whole(Vector3.Lerp(tone * 1.75f, new Vector3(1f, 0.96f, 0.88f) * (bright * 1.9f), 0.35f));
        soft = Whole(new Vector3(tone.x * 1.12f, tone.y * 0.86f, tone.z * 0.7f));
        this.turf = Whole(g * 0.6f);
        lawn = Whole(g);
    }

    CliffLook(Vector3 old, Vector3 dark, Vector3 fresh, Vector3 soft, Vector3 turf) => (this.old, this.dark, this.fresh, this.soft, this.turf, lawn) = (Whole(old), Whole(dark), Whole(fresh), Whole(soft), Whole(turf), Whole(turf));

    const float WornShare = 0.45f, DarkShare = 0.45f, FreshShare = 0.05f;

    public Color StoneAfar => At(old * WornShare + dark * DarkShare + fresh * FreshShare);

    public Color TurfAfar => At((turf + lawn) * 0.5f);

    static Color At(Vector4 c) => new(c.x, c.y, c.z, 1f);

    public static readonly CliffLook Door = new(new Vector3(0.215f, 0.18f, 0.14f), new Vector3(0.07f, 0.061f, 0.052f), new Vector3(0.4f, 0.352f, 0.285f), new Vector3(0.235f, 0.125f, 0.075f), new Vector3(0.097f, 0.122f, 0.037f));

    public static readonly CliffLook Peak = new(new Vector3(0.3f, 0.235f, 0.15f), new Vector3(0.045f, 0.042f, 0.036f), new Vector3(0.44f, 0.38f, 0.28f), new Vector3(0.24f, 0.15f, 0.075f), new Vector3(0.075f, 0.085f, 0.03f));

    public static readonly CliffLook Stem = new(new Vector3(0.42f, 0.32f, 0.205f), new Vector3(0.15f, 0.12f, 0.085f), new Vector3(0.56f, 0.46f, 0.32f), new Vector3(0.27f, 0.16f, 0.085f), new Vector3(0.075f, 0.1f, 0.03f));

    public const float PaintKeeps = 0.38f;

    public static CliffLook Banded(Color light)
    {
        var seen = new Vector3(light.r, light.g, light.b);
        var grey = Vector3.one * ((seen.x + seen.y + seen.z) / 3f);
        var old = Vector3.Max(grey + (seen - grey) / PaintKeeps, Vector3.zero);
        return new(old, seen * 0.3f, seen * 1.5f, new Vector3(seen.x * 0.8f, seen.y * 0.55f, seen.z * 0.45f), new Vector3(0.13f, 0.135f, 0.045f));
    }

    CliffLook(CliffLook of, float lee)
    {
        this = of;
        turf.w = 1f - lee;
    }

    public CliffLook InTheLee(float lee) => new(this, lee);

    CliffLook(Vector4 lawn, Vector3 old, Vector3 dark, Vector3 fresh, Vector3 soft, Vector3 turf) : this(old, dark, fresh, soft, turf) => this.lawn = lawn;

    static Vector4 Whole(Vector3 v) => new(v.x, v.y, v.z, 1f);

    static Vector3 Light(Color c) => new(Mathf.Pow(c.r, 2.2f), Mathf.Pow(c.g, 2.2f), Mathf.Pow(c.b, 2.2f));
}
