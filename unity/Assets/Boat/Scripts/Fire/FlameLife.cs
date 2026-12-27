using UnityEngine;

// A flame's life (X34, the user on the bonfire: "the fire tongue on the top left"): every fire's flame particle is born whole and rooted in its fuel and only shrinks and fades as it rises, so none floats off whole; tall at birth, half its size by a little past halfway, nothing at its end, its light gone by four fifths of its life. The village's fire and hearths, the torches, the ship's and the huts' patches and the valley isle's meadow take their size and alpha over life from here.
public static class FlameLife
{
    public const float HalfAt = 0.55f, GoneAt = 0.8f;

    public static AnimationCurve Shrinks() => new(new Keyframe(0f, 1f), new Keyframe(0.3f, 0.8f), new Keyframe(HalfAt, 0.45f), new Keyframe(0.85f, 0.1f), new Keyframe(1f, 0f));

    public static ParticleSystem.MinMaxCurve Size => new(1f, Shrinks());

    public static GradientAlphaKey[] Fades => new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.05f), new GradientAlphaKey(0.8f, 0.3f), new GradientAlphaKey(0.35f, HalfAt), new GradientAlphaKey(0f, GoneAt) };
}
