using System.Collections.Generic;
using UnityEngine;

// A crewmate's hand on a knocked-down sailor (D24, B296): the helper's free, empty hand held closed while their reach along the look meets the lying body (head to feet, Grasp of slack) is a hand on them, from a helper on its feet aboard or ashore alike (not swimming, in the air or digging: #1356); of several down, the one nearest along the look. The helper's machine judges it and sends it while it holds; the downed sailor's machine hears it (HelpHeard) and counts it on only while it keeps arriving, so a hand let go or a lost message stops the help. Plain C#, built in the core.
public static class HelpUp
{
    public const float BodyLong = 1.6f;
    public const float Grasp = 0.35f;
    public const float HeardFor = 0.3f;

    public readonly struct Lying
    {
        public readonly Vector3 head, feet;

        public Lying(Vector3 head, Vector3 feet)
        {
            this.head = head;
            this.feet = feet;
        }
    }

    public static Lying Body(Vector3 head, float bodyYaw)
    {
        float r = bodyYaw * Mathf.Deg2Rad;
        var along = new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r));
        return new Lying(head, head + along * BodyLong);
    }

    public static bool HandFree(bool closed, bool empty, bool helperDown) => closed && empty && !helperDown;

    public static bool HelperStands(bool swimming, bool inAir, bool digging) => !swimming && !inAir && !digging;

    public static float Gap(Vector3 eyes, Vector3 look, float reach, Lying body, out float along)
    {
        var d1 = look.normalized * reach;
        var d2 = body.feet - body.head;
        var r = eyes - body.head;
        float a = Vector3.Dot(d1, d1), e = Vector3.Dot(d2, d2), f = Vector3.Dot(d2, r);
        float c = Vector3.Dot(d1, r), b = Vector3.Dot(d1, d2);
        float denom = a * e - b * b;
        float s = denom > 1e-8f ? Mathf.Clamp01((b * f - c * e) / denom) : 0f;
        float t = e > 1e-8f ? (b * s + f) / e : 0f;
        if (t < 0f)
        {
            t = 0f;
            s = Mathf.Clamp01(-c / a);
        }
        else if (t > 1f)
        {
            t = 1f;
            s = Mathf.Clamp01((b - c) / a);
        }
        along = s * reach;
        return Vector3.Distance(eyes + d1 * s, body.head + d2 * t);
    }

    public static bool Reaches(Vector3 eyes, Vector3 look, float reach, Lying body) => Gap(eyes, look, reach, body, out _) <= Grasp;

    public static int Pick(Vector3 eyes, Vector3 look, float reach, IReadOnlyList<Lying> downed)
    {
        int best = -1;
        float nearest = float.MaxValue;
        for (int i = 0; i < downed.Count; i++)
        {
            if (Gap(eyes, look, reach, downed[i], out float along) > Grasp || along >= nearest) continue;
            nearest = along;
            best = i;
        }
        return best;
    }
}

public sealed class HelpHeard : IRemembersTime
{
    double last = double.NegativeInfinity;

    public HelpHeard() => WentBack.Tells(this);

    public void ClockWentBack(double was, double now) => Forget();

    public void Heard(double now) => last = System.Math.Max(last, now);

    public bool On(double now) => now >= last && now - last <= HelpUp.HeardFor;

    public void Forget() => last = double.NegativeInfinity;
}
