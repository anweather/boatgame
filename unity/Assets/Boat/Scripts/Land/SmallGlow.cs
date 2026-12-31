using UnityEngine;

// The soft glow round something small that burns near by, a coal, a pot of embers, a lamp in the hand: the raft lamp's own (LampGlow), as wide as is asked and brought only a little toward the eye, for it may be at arm's length. By day it is faint, and past a distance it is gone.
public sealed class SmallGlow
{
    public const float Before = 0.07f, ByDay = 0.25f, FadesFrom = 0.6f;

    static Material paint;
    readonly Transform under;
    ParticleSystem point;
    ParticleSystemRenderer drawn;

    public SmallGlow(Transform under) => this.under = under;

    public static float InTheHour() => SkyInScene.Handed.Here ? Mathf.Lerp(1f, ByDay, Torches.Daylight(SkyInScene.Handed.Hour)) : ByDay;

    public static float Seen(float away, float until) => Mathf.Clamp01((until - away) / (until * (1f - FadesFrom)));

    void Make(float wide, Color colour)
    {
        if (paint == null) paint = LampGlow.Paint("A small glow", Before);
        point = LampGlow.Made(under, "Its glow", paint, 1);
        var main = point.main;
        (main.startSize, main.startColor) = (wide, colour);
        point.Emit(1);
        drawn = point.GetComponent<ParticleSystemRenderer>();
    }

    public void Shows(Vector3 at, float wide, Color colour, float bright, float until)
    {
        var cam = Camera.main;
        float now = bright > 0f && cam != null ? bright * Seen((at - cam.transform.position).magnitude, until) : 0f;
        if (now <= 0.01f)
        {
            if (drawn != null) drawn.enabled = false;
            return;
        }
        if (point == null)
        {
            if (FireLooks.Flame == null) return;
            Make(wide, colour);
        }
        drawn.enabled = true;
        point.transform.position = at;
        LampGlow.Tint(drawn, now);
    }
}
