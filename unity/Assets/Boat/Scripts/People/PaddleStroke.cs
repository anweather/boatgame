using UnityEngine;

// How a canoe is paddled, as plain sums of a second (PaddlingHands has the body for it): one stroke in Seconds, the blade set in ahead, drawn back beside the hull while it is in the water, lifted out behind and swung forward again over it; ASide strokes on one side, and then a beat is missed while the paddle goes over the bow to the other. All of it is told in the paddler's own frame, the hips at nought over the seat, right and ahead as they look, for the hull all the villages' canoes have (Seat, Gunwale, Water; Thwart says where along her one sits), so any of them may be paddled by anybody grown. And how she answers: she gathers way while the blade is in and loses it after, rolls a little to the blade's side, and her bow turns from it (Answers). Time run backwards is a canoe backed out.
public static class PaddleStroke
{
    public const float Seconds = 1.5f, DrawnFor = 0.42f, Long = 1.5f, Blade = 0.5f, BladeWide = 0.18f, Seat = 0.36f, Floor = 0.04f, Gunwale = 0.4f, Water = 0.09f, UpperHand = 0f, LowerHand = 0.4f, Passes = 0.07f, ChangesFrom = 0.1f, ChangesTo = 0.8f, OverTheBow = 0.45f, AheadOfTheKnees = 0.6f;
    public const float Surges = 0.45f, RollMost = 2.2f, YawMost = 2.4f, PitchMost = 0.7f;
    public const int ASide = 3;
    public const float Loop = Seconds * (ASide + 1) * 2;
    public static readonly float[] Thwarts = { 0.26f, 0.52f, 0.76f };

    public struct Now
    {
        public Vector3 grip, way;
        public float side, change, drawn, twist, lean;
        public int right;

        public Vector3 Tip => grip + way * Long;
        public Vector3 On(float along) => grip + way * along;
        public bool InTheWater => Tip.y < Water;
    }

    static readonly float[] at = { 0f, 0.21f, 0.42f, 0.56f, 0.84f, 1f };
    static readonly Vector3[] tips = { new(0.7f, -0.2f, 0.66f), new(0.71f, -0.38f, 0.32f), new(0.7f, -0.2f, -0.2f), new(0.84f, 0.5f, 0f), new(0.7f, 0.56f, 0.42f), new(0.7f, -0.2f, 0.66f) };
    static readonly Vector3[] grips = { new(0.14f, 1.01f, 0.45f), new(0.17f, 0.98f, 0.42f), new(0.21f, 0.95f, 0.36f), new(0.08f, 0.86f, 0.42f), new(0.05f, 0.9f, 0.43f), new(0.14f, 1.01f, 0.45f) };

    static Vector3 Through(Vector3[] p, float u)
    {
        int n = at.Length - 1, k = 0;
        while (k < n - 1 && u > at[k + 1]) k++;
        Vector3 Slope(int i) => i == 0 || i == n ? (p[1] - p[n - 1]) / (at[1] + 1f - at[n - 1]) : (p[i + 1] - p[i - 1]) / (at[i + 1] - at[i - 1]);
        float h = at[k + 1] - at[k], t = (u - at[k]) / h, t2 = t * t, t3 = t2 * t;
        return p[k] * (2f * t3 - 3f * t2 + 1f) + Slope(k) * (h * (t3 - 2f * t2 + t)) + p[k + 1] * (3f * t2 - 2f * t3) + Slope(k + 1) * (h * (t3 - t2));
    }

    static (float side, float into, float change) Of(float t)
    {
        const int Beats = ASide + 1;
        float s = Mathf.Repeat(t, Loop) / Seconds, side = s < Beats ? 1f : -1f, beat = s < Beats ? s : s - Beats, forward = (beat - (ASide - 1 + DrawnFor)) / (2f - DrawnFor);
        if (forward <= 0f) return (side, beat - Mathf.Floor(beat), 0f);
        return (side, DrawnFor + (1f - DrawnFor) * Mathf.Min(forward, 1f), PersonTurns.Soft((forward - ChangesFrom) / (ChangesTo - ChangesFrom)));
    }

    public static Now At(float t)
    {
        var (side, u, change) = Of(t);
        float across = side * (1f - 2f * change), over = Mathf.Sin(Mathf.PI * change);
        Vector3 tip = Through(tips, u), grip = Through(grips, u);
        tip = new Vector3(tip.x * across, tip.y + OverTheBow * over, tip.z + AheadOfTheKnees * over);
        grip = new Vector3(grip.x * across, grip.y - 0.04f * over, grip.z + 0.04f * over);
        float drawn = u < DrawnFor ? u / DrawnFor : 1f - PersonTurns.Soft((u - DrawnFor) / (1f - DrawnFor));
        return new Now { grip = grip, way = (tip - grip).normalized, side = side, change = change, drawn = drawn, right = side > 0f ? 1 : 0, twist = across * Mathf.Lerp(-0.34f, 0.22f, drawn), lean = Mathf.Lerp(0.36f, 0.16f, drawn) };
    }

    public struct Answer
    {
        public float ahead, roll, yaw, pitch;
    }

    public static Answer Answers(float t, float pace)
    {
        var (side, u, change) = Of(t);
        float wave = 2f * Mathf.PI * u, pull = Mathf.Sin(Mathf.PI * Mathf.Clamp01(u / DrawnFor)), after = 1f - 2f * change;
        return new Answer { ahead = Surges * pace * Seconds / (2f * Mathf.PI) * (1f - Mathf.Cos(wave)), roll = -side * RollMost * pull, yaw = -side * after * YawMost * Mathf.Sin(wave * 0.5f), pitch = -PitchMost * Mathf.Sin(wave) };
    }

    public static bool Dips(float was, float now)
    {
        if (now == was || Mathf.Abs(now - was) > Seconds) return false;
        bool back = now < was;
        float off = back ? DrawnFor : 0f;
        int before = Mathf.FloorToInt(was / Seconds - off), after = Mathf.FloorToInt(now / Seconds - off), beat = back ? before : after;
        return before != after && (beat % (ASide + 1) + ASide + 1) % (ASide + 1) != ASide;
    }

    public static float Thwart(float length, int which) => (2f * Thwarts[which] - 1f) * length * 0.5f;
}
