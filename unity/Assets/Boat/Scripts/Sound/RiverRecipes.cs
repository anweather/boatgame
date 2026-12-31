using UnityEngine;

// A river's four sounds made from numbers (#1756): the riffle, a quick bright chatter of many small drops over a band of noise that never holds still; the fall, a broad pour with a low beating where it strikes; the slack water, slow laps and now and then a glug under a stone; the spring, water welling up in soft rounds. Water with a middle made of noise (E1338): the drops are many and none rings. RiverHeard says which is heard and how loud.
public static class RiverRecipes
{
    public static readonly SoundRecipe Riffle = Riffling(), Fall = Pouring(), Slack = Lapping(), Spring = Welling(), Roar = Roaring();

    public static readonly SoundRecipe Whistle = new("River: kingfisher", 0.42f, 1760u, (ref Maker m) =>
    {
        float note = m.t < 0.2f ? m.t : m.t - 0.2f, long_ = m.t < 0.2f ? 0.15f : 0.2f, along = note / long_;
        if (along > 1f) return 0f;
        m.a += (5600f - 900f * along + 260f * Mathf.Sin(note * 210f)) / Noise.Rate;
        return Mathf.Sin(m.a * Mathf.PI * 2f) * Mathf.Sin(along * Mathf.PI) * 0.5f + 0.04f * m.White() * (1f - along);
    });

    public static readonly SoundRecipe Plop = new("River: plop", 0.3f, 1761u, (ref Maker m) =>
    {
        float n = m.White();
        m.b += (n - m.b) * 0.22f;
        m.a += (330f + 900f * m.t) / Noise.Rate;
        return m.b * Mathf.Exp(-m.t * 26f) * 0.9f + Mathf.Sin(m.a * Mathf.PI * 2f) * Mathf.Exp(-m.t * 22f) * Mathf.Clamp01(m.t * 60f) * 0.45f;
    });

    public static SoundRecipe Of(int kind) => kind == RiverHeard.Riffle ? Riffle : kind == RiverHeard.Fall ? Fall : kind == RiverHeard.Slack ? Slack : kind == RiverHeard.Roar ? Roar : Spring;

    static SoundRecipe Riffling()
    {
        Vector2 runs = Noise.Slow(0.32f), leaps = Noise.Slow(0.07f), turns = Noise.Slow(2.1f);
        float under = Noise.Pass(750f), low = Noise.Pass(420f), lowUnder = Noise.Pass(170f);
        return new("River: riffle", 21f, 1756u, (ref Maker m) =>
        {
            const int x = 2 * Noise.BubbleBank;
            var s = m.Bank(x + 12);
            float run = Noise.Wander(ref s[x], m.White(), runs), leap = Noise.Wander(ref s[x + 1], m.White(), leaps), turn = Noise.Wander(ref s[x + 2], m.White(), turns);
            float top = Noise.Pass(Mathf.Clamp(3100f * Mathf.Exp(0.3f * turn + 0.18f * leap), 1700f, 6000f)), n = m.White();
            float chatter = Noise.Low(ref s[x + 4], Noise.Low(ref s[x + 3], n, top), top) - Noise.Low(ref s[x + 5], n, under);
            float gurgle = Noise.Low(ref s[x + 7], Noise.Low(ref s[x + 6], n, low), low) - Noise.Low(ref s[x + 8], n, lowUnder);
            float drops = Noise.Bubbles(ref m, s, 0, 820f * Mathf.Exp(0.25f * run), 750f, 4600f, 0f, 2f, 5f), rounds = Noise.Bubbles(ref m, s, Noise.BubbleBank, 130f * Mathf.Exp(0.3f * run), 280f, 900f, 0.05f, 2f, 6f);
            return chatter * 0.5f * Mathf.Exp(0.22f * leap) + gurgle * 0.7f * Mathf.Exp(0.3f * run) + drops * 0.11f + rounds * 0.12f;
        }, 0.22f);
    }

    static SoundRecipe Pouring()
    {
        Vector2 churns = Noise.Slow(0.35f), beats = Noise.Slow(0.12f), swells = Noise.Slow(2.6f);
        float low = Noise.Pass(210f), top = Noise.Pass(4200f), under = Noise.Pass(480f), body = Noise.Pass(1050f), bodyUnder = Noise.Pass(230f);
        return new("River: fall", 23f, 1757u, (ref Maker m) =>
        {
            const int x = Noise.BubbleBank;
            var s = m.Bank(x + 12);
            float churn = Noise.Wander(ref s[x], m.White(), churns), beat = Noise.Wander(ref s[x + 1], m.White(), beats), swell = Noise.Wander(ref s[x + 2], m.White(), swells), n = m.White();
            float strikes = Noise.Low(ref s[x + 4], Noise.Low(ref s[x + 3], n, low), low);
            float pour = Noise.Low(ref s[x + 6], Noise.Low(ref s[x + 5], n, top), top) - Noise.Low(ref s[x + 7], n, under);
            float middle = Noise.Low(ref s[x + 9], Noise.Low(ref s[x + 8], n, body), body) - Noise.Low(ref s[x + 10], n, bodyUnder);
            float splashes = Noise.Bubbles(ref m, s, 0, 520f, 600f, 3800f, 0f, 2f, 4f);
            return (strikes * 1.5f * Mathf.Exp(0.35f * beat) + pour * 0.42f * Mathf.Exp(0.16f * churn) + middle * 0.45f + splashes * 0.07f) * Mathf.Exp(0.1f * swell);
        }, 0.21f);
    }

    static SoundRecipe Roaring()
    {
        Vector2 heaves = Noise.Slow(0.55f), beats = Noise.Slow(0.16f), swells = Noise.Slow(3.4f);
        float deep = Noise.Pass(120f), low = Noise.Pass(330f), top = Noise.Pass(2600f), under = Noise.Pass(420f), body = Noise.Pass(820f), bodyUnder = Noise.Pass(160f);
        return new("River: roar", 29f, 1762u, (ref Maker m) =>
        {
            const int x = Noise.BubbleBank;
            var s = m.Bank(x + 14);
            float heave = Noise.Wander(ref s[x], m.White(), heaves), beat = Noise.Wander(ref s[x + 1], m.White(), beats), swell = Noise.Wander(ref s[x + 2], m.White(), swells), n = m.White();
            float shakes = Noise.Low(ref s[x + 4], Noise.Low(ref s[x + 3], n, deep), deep), strikes = Noise.Low(ref s[x + 6], Noise.Low(ref s[x + 5], n, low), low);
            float pour = Noise.Low(ref s[x + 8], Noise.Low(ref s[x + 7], n, top), top) - Noise.Low(ref s[x + 9], n, under);
            float middle = Noise.Low(ref s[x + 11], Noise.Low(ref s[x + 10], n, body), body) - Noise.Low(ref s[x + 12], n, bodyUnder);
            float splashes = Noise.Bubbles(ref m, s, 0, 640f, 380f, 2400f, 0f, 2f, 4f);
            return (shakes * 2.1f * Mathf.Exp(0.4f * beat) + strikes * 1.2f * Mathf.Exp(0.3f * heave) + middle * 0.6f + pour * 0.24f * Mathf.Exp(0.2f * heave) + splashes * 0.05f) * Mathf.Exp(0.12f * swell);
        }, 0.22f);
    }

    static SoundRecipe Lapping()
    {
        Vector2 laps = Noise.Slow(0.55f), slow = Noise.Slow(1.9f);
        float low = Noise.Pass(620f), under = Noise.Pass(190f), airy = Noise.Pass(1700f), airyUnder = Noise.Pass(800f);
        return new("River: slack water", 27f, 1758u, (ref Maker m) =>
        {
            const int x = Noise.BubbleBank;
            var s = m.Bank(x + 9);
            float lap = Noise.Wander(ref s[x], m.White(), laps), tide = Noise.Wander(ref s[x + 1], m.White(), slow), n = m.White(), rises = Mathf.Clamp01(0.32f + 0.42f * lap + 0.15f * tide);
            float wash = Noise.Low(ref s[x + 3], Noise.Low(ref s[x + 2], n, low), low) - Noise.Low(ref s[x + 4], n, under);
            float lips = Noise.Low(ref s[x + 6], Noise.Low(ref s[x + 5], n, airy), airy) - Noise.Low(ref s[x + 7], n, airyUnder);
            float glugs = Noise.Bubbles(ref m, s, 0, 2.2f + 26f * rises * rises * rises, 190f, 620f, 0.25f, 3f, 8f);
            return wash * (0.12f + 1.1f * rises * rises) + lips * 0.32f * rises * rises * rises + glugs * 0.3f;
        }, 0.13f);
    }

    static SoundRecipe Welling()
    {
        Vector2 wells = Noise.Slow(0.8f), breathes = Noise.Slow(2.4f);
        float low = Noise.Pass(480f), under = Noise.Pass(140f), top = Noise.Pass(2300f), topUnder = Noise.Pass(900f);
        return new("River: spring", 25f, 1759u, (ref Maker m) =>
        {
            const int x = Noise.BubbleBank;
            var s = m.Bank(x + 9);
            float well = Noise.Wander(ref s[x], m.White(), wells), breath = Noise.Wander(ref s[x + 1], m.White(), breathes), n = m.White(), up = Mathf.Exp(0.5f * well + 0.2f * breath);
            float body = Noise.Low(ref s[x + 3], Noise.Low(ref s[x + 2], n, low), low) - Noise.Low(ref s[x + 4], n, under);
            float skin = Noise.Low(ref s[x + 6], Noise.Low(ref s[x + 5], n, top), top) - Noise.Low(ref s[x + 7], n, topUnder);
            float rounds = Noise.Bubbles(ref m, s, 0, 46f * up, 240f, 1150f, 0.12f, 2f, 7f);
            return body * 0.75f * up + skin * 0.16f + rounds * 0.2f;
        }, 0.16f);
    }
}
