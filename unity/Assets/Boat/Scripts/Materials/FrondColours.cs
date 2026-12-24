using UnityEngine;

// A palm frond's colour by its age, from fresh green through yellow to brown and dead, and along a leaflet from the frond's midrib to its tip: the fronds' texture (FrondPlan) and the cut leaves' sheet (SprayPaintPalms) are both painted with it.
public static class FrondColours
{
    public const float Yellowing = 0.7f;

    public static Color At(float age, float along)
    {
        var fresh = new Color(0.17f, 0.36f, 0.11f);
        var ripe = new Color(0.27f, 0.42f, 0.12f);
        var yellow = new Color(0.56f, 0.5f, 0.16f);
        var brown = new Color(0.42f, 0.3f, 0.17f);
        var dead = new Color(0.33f, 0.25f, 0.17f);
        Color c;
        if (age < 0.4f) c = Color.Lerp(fresh, ripe, age / 0.4f);
        else if (age < Yellowing) c = Color.Lerp(ripe, yellow, (age - 0.4f) / (Yellowing - 0.4f));
        else if (age < 0.88f) c = Color.Lerp(yellow, brown, (age - Yellowing) / (0.88f - Yellowing));
        else c = Color.Lerp(brown, dead, (age - 0.88f) / 0.12f);
        float shade = Mathf.Lerp(0.78f, 1.05f, Mathf.Clamp01(along / 0.45f));
        var tip = Color.Lerp(c, yellow, 0.18f * Mathf.Clamp01((along - 0.75f) / 0.25f) * (1f - Mathf.Clamp01((age - Yellowing) / 0.2f)));
        return new Color(tip.r * shade, tip.g * shade, tip.b * shade);
    }
}
