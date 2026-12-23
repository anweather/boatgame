// The colours an island's broken rock is painted in (#1660), as light: from the colour its cliffs have in its own look, held between a darkest and a palest so chalk and basalt both keep their light and their shade, old stone, weather's dark runs, fresh pale breaks and soft beds; and its turf.
using UnityEngine;

public readonly struct CliffLook
{
    public readonly Vector4 old, dark, fresh, soft, turf;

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
    }

    static Vector4 Whole(Vector3 v) => new(v.x, v.y, v.z, 1f);

    static Vector3 Light(Color c) => new(Mathf.Pow(c.r, 2.2f), Mathf.Pow(c.g, 2.2f), Mathf.Pow(c.b, 2.2f));
}
