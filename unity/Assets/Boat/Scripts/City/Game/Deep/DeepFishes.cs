using UnityEngine;

// The fish of the city under the sea (brief 361), as on its page (tools/deep-page/page/lives.js): the parrotfish in their pens, nose down to bite and up again, the first pen's driven out to graze in the morning and home again (DeepFolk.Herded), and three shoals going round. Where each is at any moment is a sum of the time alone.
public static class DeepFishes
{
    public const int Together = 110;
    public const string Kept = "parrotfish", Small = "smallfish";

    static readonly Vector4[] Rounds = { new(8f, -13f, 12f, 16f), new(52f, -19f, 17f, 11f), new(-28f, -27f, 14f, 13f) };
    static readonly Vector3[] Coats = { new(0.78f, 0.4f, 0.5f), new(0.2f, 0.66f, 0.62f), new(0.3f, 0.5f, 0.78f) };
    static readonly Vector3 Gold = new(0.9f, 0.7f, 0.25f), Silver = new(0.72f, 0.82f, 0.86f);

    static float Own(int i, float by) => Mathf.Repeat(Mathf.Abs(Mathf.Sin(i * by) * 43758.547f), 1f);

    static Vector3 Among(int i, float high, float up) => new((Own(i, 12.9898f) - 0.5f) * 7f, (Own(i, 78.233f) - up) * high, (Own(i, 37.719f) - 0.5f) * 7f);

    public static void All(DeepHeld into, Vector4[] pens, float time, float h, Vector3 eye)
    {
        bool moves = DeepFolk.Herded(h, out var herd, out var on, out float out_);
        for (int p = 0; p < pens.Length; p++) Pen(into, pens[p], pens[p].w, p == 0 ? out_ : 0f, herd, moves ? Mathf.Atan2(on.x, on.z) : 9f, time, eye);
        for (int s = 0; s < Rounds.Length; s++) Round(into, s, time, eye);
    }

    static void Pen(DeepHeld into, Vector3 pen, float wide, float out_, Vector3 herd, float heads, float time, Vector3 eye)
    {
        for (int i = 0; i < Mathf.RoundToInt(wide * 3.4f); i++)
        {
            float seed = i * 2.399f + pen.x, r = wide * 0.86f * Mathf.Sqrt(Mathf.Repeat(i * 0.618f, 1f) * 0.9f + 0.06f), pace = 0.1f + 0.05f * Mathf.Sin(seed), a = seed + time * pace, bites = Mathf.Max(0f, Mathf.Sin(time * 0.35f + seed * 5f)), bite = bites * bites * bites;
            var at = new Vector3(pen.x + Mathf.Cos(a) * r, pen.y + 0.35f + (1.2f + 0.7f * Mathf.Sin(seed * 3f + time * 0.2f)) * (1f - bite), pen.z + Mathf.Sin(a) * r);
            if (out_ > 0f) at = Vector3.Lerp(at, herd + Among(i, 1.9f, 0.35f) * (0.9f + 0.25f * Mathf.Sin(i)) + 0.3f * new Vector3(Mathf.Sin(time * 0.6f + i), Mathf.Sin(time * 0.6f + i + 1f), Mathf.Sin(time * 0.6f + i + 2f)), out_);
            into.Fish(i, Kept, at, 0.62f + 0.34f * Mathf.Repeat(i * 0.37f, 1f), 0.7f * bite, out_ > 0f && heads < 9f ? heads + 0.3f * Mathf.Sin(i) : -a, Coats[i % 3], Mathf.Repeat(seed, 1f), eye);
        }
    }

    static void Round(DeepHeld into, int s, float time, Vector3 eye)
    {
        var of = Rounds[s];
        float t = time * 0.11f + s * 2f, wide = of.w;
        Vector3 c = new(of.x + Mathf.Cos(t) * wide, of.y + 2.5f * Mathf.Sin(t * 1.7f), of.z + DeepRock.Edge(of.x) * 0.5f + Mathf.Sin(t * 1.3f) * 4f), v = new(-Mathf.Sin(t) * wide, 0f, Mathf.Cos(t * 1.3f) * 5f);
        if (Vector3.Distance(c, eye) > DeepHeld.FishTo + 8f) return;
        float yaw = Mathf.Atan2(v.x, v.z);
        for (int i = 0; i < Together; i++)
            into.Fish(i, Small, c + Among(s * Together + i, 2.6f, 0.5f) * (1f + 0.12f * Mathf.Sin(time * 0.7f + i)), 0.2f, 0.1f * Mathf.Sin(time + i), yaw + 0.25f * Mathf.Sin(time * 0.9f + i * 0.7f), s == 1 ? Gold : Silver, Own(s * Together + i, 12.9898f), eye);
    }
}
