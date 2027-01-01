using UnityEngine;

// The sounds asked for by name as plain sums (R12, T179), compiled by Unity and the core alike: each one-shot's recipe and the voice group it plays in (the bell, the switches, the peg, the hurry, the charm, the doors, the boat hook, the ice, the chart, a board game); AskedSounds makes their clips, and the thunder's (ThunderSound) beside them.
public static class AskedRecipes
{
    static float Coins(ref Maker m, int count, float apart)
    {
        float sum = 0f;
        for (int k = 0; k < count; k++)
        {
            float t = m.t - apart * k * (1f + 0.22f * Mathf.Sin(k * 2.3f));
            if (t < 0f || t > 0.3f) continue;
            float pitch = 3500f + 900f * Mathf.Sin(k * 1.9f + 0.6f);
            sum += (0.34f - 0.12f * k / count) * (Noise.Knock(t, pitch, 0.05f) + 0.5f * Noise.Knock(t, pitch * 1.62f, 0.028f));
        }
        return sum;
    }

    static readonly (string group, SoundRecipe recipe)[] plain =
    {
        ("Animals", new SoundRecipe("Cock: crow", 2.2f, 601u, (ref Maker m) => YardRecipes.Crow(ref m))),
        ("Animals", new SoundRecipe("Hen: talk", 1.5f, 607u, (ref Maker m) => YardRecipes.HenTalk(ref m))),
        ("Animals", new SoundRecipe("Hen: squawk", 0.9f, 613u, (ref Maker m) => YardRecipes.Squawk(ref m))),
        ("Animals", new SoundRecipe("Dog: bark", 0.45f, 617u, (ref Maker m) => YardRecipes.Bark(ref m))),
        ("Animals", new SoundRecipe("Dog: claws", 0.12f, 619u, (ref Maker m) => YardRecipes.Claws(ref m))),
        ("Animals", new SoundRecipe("Dog: tail", 0.2f, 631u, (ref Maker m) => YardRecipes.Tail(ref m))),
        ("Animals", new SoundRecipe("Dog: scratch", 0.8f, 641u, (ref Maker m) => YardRecipes.Scratch(ref m))),
        ("Animals", new SoundRecipe("Dog: sigh", 1.3f, 643u, (ref Maker m) => YardRecipes.Sigh(ref m))),
        ("Animals", new SoundRecipe("Dog: asleep", 3f, 647u, (ref Maker m) => YardRecipes.Asleep(ref m, 1.1f, 1.5f, 0.2f, 31f))),
        ("Animals", new SoundRecipe("Pig: asleep", 3.8f, 653u, (ref Maker m) => YardRecipes.Asleep(ref m, 1.4f, 1.9f, 0.1f, 23f))),
        ("Bell", new SoundRecipe("Bell: rung", 2.6f, 431u, (ref Maker m) =>
            Noise.Knock(m.t, 392f, 1.1f) + 0.6f * Noise.Knock(m.t, 784f * 1.01f, 0.7f) + 0.35f * Noise.Knock(m.t, 1176f * 1.03f, 0.35f) + 0.2f * Noise.Knock(m.t, 1650f, 0.15f) + 0.3f * m.White() * Noise.Decay(m.t, 0.004f))),
        ("Shout", new SoundRecipe("Shout: up", 2.4f, 983u, (ref Maker m) =>
        {
            m.bank ??= SungVoice.Sing(new Singer { home = 165f, size = 1.08f, breath = 1.6f, soft = 0.2f, tremble = 12f, trembleHz = 5f, slide = 0.08f, loose = 2f, words = 0.6f, age = 0.7f, seed = 983u }, CallsUp(), 2.4f);
            return m.bank[Mathf.Min(m.bank.Length - 1, Mathf.RoundToInt(m.t * Noise.Rate))];
        })),
        ("Game", new SoundRecipe("Fire: hiss", 1.7f, 509u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.35f;
            float spits = Mathf.Max(0f, Mathf.Sin(m.t * 29f) * Mathf.Sin(m.t * 17f + 0.7f) * Mathf.Sin(m.t * 11f + 2f));
            return Mathf.Clamp01(m.t / 0.05f) * Noise.Decay(m.t, 0.5f) * (m.White() - m.a) * (0.45f + 1.3f * spits);
        })),
        ("Chart", new SoundRecipe("Chart: inked", 0.9f, 449u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.08f;
            float swell = Mathf.Sin(Mathf.Clamp01(m.t / 0.9f) * Mathf.PI);
            return (m.White() - m.a) * 0.35f * swell * (0.7f + 0.3f * Mathf.Sin(m.t * 37f));
        })),
        ("Game", new SoundRecipe("Game: knock", 0.4f, 441u, (ref Maker m) =>
            Noise.Knock(m.t, 180f, 0.06f) + 0.6f * Noise.Knock(m.t, 410f, 0.03f) + 0.4f * m.White() * Noise.Decay(m.t, 0.003f))),
        ("Game", new SoundRecipe("Game: falling knock", 0.5f, 443u, (ref Maker m) =>
            Noise.Knock(m.t, 140f, 0.09f) + 0.5f * Noise.Knock(m.t, 300f, 0.05f) + 0.35f * m.White() * Noise.Decay(m.t, 0.004f))),
        ("Trade", new SoundRecipe("Trade: coins", 0.55f, 503u, (ref Maker m) =>
            0.5f * Noise.Knock(m.t, 3150f, 0.05f) + 0.35f * Noise.Knock(m.t, 4730f, 0.035f) + 0.4f * Noise.Knock(m.t - 0.07f, 2870f, 0.06f) + 0.25f * Noise.Knock(m.t - 0.07f, 5210f, 0.03f) + 0.3f * Noise.Knock(m.t - 0.16f, 3390f, 0.05f) + 0.12f * m.White() * Noise.Decay(m.t, 0.002f))),
        ("Trade", new SoundRecipe("Coins: one", 0.4f, 521u, (ref Maker m) =>
            0.55f * Noise.Knock(m.t, 4180f, 0.07f) + 0.3f * Noise.Knock(m.t, 6930f, 0.04f) + 0.22f * Noise.Knock(m.t - 0.06f, 4240f, 0.05f) + 0.1f * m.White() * Noise.Decay(m.t, 0.0012f))),
        ("Trade", new SoundRecipe("Coins: five", 0.6f, 523u, (ref Maker m) => Coins(ref m, 5, 0.055f))),
        ("Trade", new SoundRecipe("Coins: poured", 1.1f, 541u, (ref Maker m) => Coins(ref m, 16, 0.045f))),
        ("Trade", new SoundRecipe("Purse: at a run", 0.24f, 547u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.22f;
            return 0.5f * m.a * Noise.Decay(m.t, 0.025f) + 0.16f * Noise.Knock(m.t - 0.012f, 2650f, 0.022f) + 0.12f * Noise.Knock(m.t - 0.041f, 3120f, 0.018f) + 0.08f * Noise.Knock(m.t - 0.066f, 2880f, 0.016f);
        })),
        ("Trade", new SoundRecipe("Purse: out", 0.35f, 557u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.12f;
            return 0.55f * m.a * Mathf.Sin(Mathf.PI * Mathf.Clamp01(m.t / 0.3f)) + 0.14f * Noise.Knock(m.t - 0.16f, 3010f, 0.025f) + 0.1f * Noise.Knock(m.t - 0.21f, 3560f, 0.02f);
        })),
        ("Trade", new SoundRecipe("Chest: lid up", 0.8f, 563u, (ref Maker m) =>
        {
            float t = Mathf.Clamp01(m.t / 0.5f);
            m.a += (m.White() - m.a) * 0.3f;
            m.b += (92f + 60f * t) / Noise.Rate;
            float creak = (Mathf.Repeat(m.b, 1f) < 0.16f ? 1f : 0f) * (0.4f + 0.6f * m.a) * Mathf.Sin(Mathf.PI * t);
            m.c += (creak - m.c) * 0.35f;
            return 0.5f * m.c + 0.6f * Noise.Knock(m.t - 0.54f, 240f, 0.05f) + 0.3f * Noise.Knock(m.t - 0.54f, 610f, 0.03f);
        })),
        ("Trade", new SoundRecipe("Chest: lid down", 0.45f, 569u, (ref Maker m) =>
            0.8f * Noise.Knock(m.t, 150f, 0.07f) + 0.5f * Noise.Knock(m.t, 390f, 0.045f) + 0.25f * Noise.Knock(m.t - 0.035f, 260f, 0.05f) + 0.2f * m.White() * Noise.Decay(m.t, 0.004f))),
        ("Trade", new SoundRecipe("Trade: gull", 1.3f, 509u, (ref Maker m) =>
        {
            float cry = 0f;
            for (int k = 0; k < 3; k++)
            {
                float t = m.t - 0.4f * k;
                if (t < 0f || t > 0.34f) continue;
                float f = 1150f - 900f * t * (t < 0.08f ? -2f : 1f);
                cry += Mathf.Sin(Mathf.PI * t / 0.34f) * (0.5f * Mathf.Sin(2f * Mathf.PI * f * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * f * t) + 0.15f * Mathf.Sin(6f * Mathf.PI * f * t));
            }
            return 0.7f * cry;
        })),
        ("Hurry", new SoundRecipe("Hurry: sign", 1f, 463u, (ref Maker m) =>
            0.7f * Noise.Knock(m.t, 220f, 0.35f) + 0.6f * Noise.Knock(m.t - 0.3f, 165f, 0.45f) + 0.2f * m.White() * (Noise.Decay(m.t, 0.004f) + Noise.Decay(m.t - 0.3f, 0.004f)))),
        ("Hurry", new SoundRecipe("Hurry: light", 1.4f, 467u, (ref Maker m) =>
            0.6f * Noise.Knock(m.t, 660f, 0.7f) + 0.35f * Noise.Knock(m.t, 990f * 1.01f, 0.4f) + 0.4f * Noise.Knock(m.t - 0.25f, 880f, 0.6f))),
        ("Hurry", new SoundRecipe("Hurry: wind", 1.2f, 469u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * (0.03f + 0.05f * Mathf.Clamp01(m.t / 1.2f));
            float swell = Mathf.Sin(Mathf.Clamp01(m.t / 1.2f) * Mathf.PI);
            return swell * (0.8f * m.a + 0.12f * Mathf.Sin(m.t * Mathf.PI * 2f * (420f + 180f * m.t)));
        })),
        ("Bell", new SoundRecipe("Bell: flat", 0.35f, 433u, (ref Maker m) =>
            Noise.Knock(m.t, 260f, 0.05f) + 0.5f * Noise.Knock(m.t, 410f, 0.03f) + 0.3f * m.White() * Noise.Decay(m.t, 0.004f))),
        ("Switch", new SoundRecipe("Gong", 4f, 437u, (ref Maker m) =>
            Noise.Knock(m.t, 110f, 2.6f) + 0.7f * Noise.Knock(m.t, 167f, 1.9f) + 0.45f * Noise.Knock(m.t, 263f * 1.01f, 1.1f) + 0.25f * Noise.Knock(m.t, 410f, 0.5f) + 0.3f * m.White() * Noise.Decay(m.t, 0.006f))),
        ("Switch", new SoundRecipe("Offering", 1.2f, 439u, (ref Maker m) =>
            Noise.Knock(m.t, 196f, 0.4f) + 0.5f * Noise.Knock(m.t, 98f, 0.8f) + 0.4f * m.White() * Noise.Decay(m.t, 0.02f))),
        ("Switch", new SoundRecipe("Calm stone", 0.8f, 441u, (ref Maker m) =>
            Noise.Knock(m.t, 620f, 0.08f) + 0.6f * Noise.Knock(m.t, 930f, 0.05f) + 0.5f * m.White() * Noise.Decay(m.t, 0.003f))),
        ("Ice", new SoundRecipe("Ice: crack", 2.4f, 487u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.02f;
            m.b += (m.White() - m.b) * 0.3f;
            return 0.9f * (m.White() - m.b) * Noise.Decay(m.t, 0.008f) + 0.45f * Noise.Knock(m.t, 92f, 0.35f) + 0.3f * Noise.Knock(m.t - 0.04f, 61f, 0.6f) + 2.4f * m.a * Noise.Decay(m.t - 0.05f, 0.8f) * Mathf.Clamp01(m.t * 30f);
        })),
        ("Ice", new SoundRecipe("Ice: trickle", 1.8f, 491u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.05f;
            float swell = Mathf.Sin(Mathf.Clamp01(m.t / 1.8f) * Mathf.PI);
            float rattle = Mathf.Max(0f, Mathf.Sin(m.t * 61f) * Mathf.Sin(m.t * 37f + 1.3f) * Mathf.Sin(m.t * 23f + 0.4f));
            return swell * (0.55f * (m.White() - m.a) * rattle + 0.9f * m.a);
        })),
        ("Ice", new SoundRecipe("Ice: roar", 7f, 499u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.012f;
            m.b += (m.White() - m.b) * 0.08f;
            float rise = Mathf.Clamp01(m.t / 0.4f), fall = m.t < 1.5f ? 1f : Noise.Decay(m.t - 1.5f, 2.2f);
            return rise * fall * (3.2f * m.a + 0.35f * (m.b - m.a)) + 0.8f * Noise.Knock(m.t - 1.2f, 48f, 1.2f);
        })),
        ("Legend", LegendRecipes.Hush), ("Legend", LegendRecipes.Rush), ("Legend", LegendRecipes.FirstBird), ("Legend", LegendRecipes.Drip), ("Legend", LegendRecipes.Breath),
        ("Logs", new SoundRecipe("Raft: over the sand", 0.7f, 521u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.5f;
            m.b += (m.a - m.b) * 0.06f;
            float swell = Mathf.Clamp01(m.t / 0.08f) * Mathf.Clamp01((0.6f - m.t) / 0.3f);
            return swell * (0.7f * (m.a - m.b) * (0.8f + 0.2f * Mathf.Sin(m.t * 71f)) + 1.2f * m.b);
        })),
        ("Logs", new SoundRecipe("Raft: logs knock", 0.7f, 523u, (ref Maker m) =>
            Noise.Knock(m.t, 205f, 0.09f) + 0.7f * Noise.Knock(m.t, 325f, 0.06f) + 0.6f * Noise.Knock(m.t - 0.16f, 240f, 0.07f) + 0.3f * Noise.Knock(m.t - 0.16f, 560f, 0.03f) + 0.2f * m.White() * Noise.Decay(m.t, 0.004f))),
        ("Logs", new SoundRecipe("Raft: set down", 0.8f, 527u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.12f;
            return Noise.Knock(m.t, 62f, 0.14f) + 0.45f * Noise.Knock(m.t - 0.03f, 210f, 0.06f) + 1.2f * m.a * Noise.Decay(m.t, 0.1f);
        })),
        ("Peg", new SoundRecipe("Peg: knock", 0.3f, 443u, (ref Maker m) =>
            Noise.Knock(m.t, 520f, 0.04f) + 0.5f * Noise.Knock(m.t, 830f, 0.025f) + 0.4f * m.White() * Noise.Decay(m.t, 0.003f))),
        ("Pole", new SoundRecipe("Pole: strike", 0.35f, 487u, (ref Maker m) =>
            Noise.Knock(m.t, 210f, 0.06f) + 0.7f * Noise.Knock(m.t, 340f * 1.02f, 0.04f) + 0.35f * Noise.Knock(m.t, 95f, 0.09f) + 0.6f * m.White() * Noise.Decay(m.t, 0.006f))),
        ("Pole", new SoundRecipe("Pole: fend", 0.25f, 491u, (ref Maker m) =>
            0.8f * Noise.Knock(m.t, 140f, 0.07f) + 0.4f * Noise.Knock(m.t, 260f, 0.04f) + 0.25f * m.White() * Noise.Decay(m.t, 0.01f))),
        ("Charm", new SoundRecipe("Charm: swell", 0.8f, 471u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.04f;
            float rise = Mathf.Clamp01(m.t / 0.8f);
            float swell = Mathf.Sin(rise * Mathf.PI) * (0.4f + 0.6f * rise);
            float f = 320f + 260f * rise * rise;
            return swell * (0.35f * Mathf.Sin(m.t * Mathf.PI * 2f * f) + 0.2f * Mathf.Sin(m.t * Mathf.PI * 2f * f * 1.5f) + 0.5f * m.a);
        })),
        ("Charm", new SoundRecipe("Charm: chime", 0.9f, 473u, (ref Maker m) =>
            0.6f * Noise.Knock(m.t, 880f, 0.5f) + 0.4f * Noise.Knock(m.t, 1320f * 1.01f, 0.3f) + 0.25f * Noise.Knock(m.t, 1760f, 0.18f))),
        ("Charm", new SoundRecipe("Charm: dead", 0.35f, 477u, (ref Maker m) =>
            0.8f * Noise.Knock(m.t, 118f, 0.05f) + 0.4f * Noise.Knock(m.t, 173f, 0.03f) + 0.12f * m.White() * Noise.Decay(m.t, 0.006f))),
        ("Charm", new SoundRecipe("Charm: calls the sea", 6f, 487u, (ref Maker m) =>
        {
            float swell = Mathf.SmoothStep(0f, 1f, m.t / 1.2f) * (1f - Mathf.SmoothStep(0f, 1f, (m.t - 2.5f) / 3.5f));
            float air = m.White();
            Noise.Low(ref m.a, air, Noise.Pass(140f));
            Noise.Low(ref m.b, air, Noise.Pass(Mathf.Lerp(900f, 260f, m.t / 6f)));
            float low = Mathf.Sin(m.t * Mathf.PI * 2f * (52f - 2.2f * m.t)) + 0.6f * Mathf.Sin(m.t * Mathf.PI * 2f * (78.4f - 3f * m.t));
            return swell * (0.42f * low + 2.2f * m.a + 0.5f * m.b);
        })),
        ("Charm", new SoundRecipe("Charm: fizz", 0.5f, 479u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.3f;
            return 0.5f * (m.White() - m.a) * Noise.Decay(m.t, 0.15f) + 0.3f * Noise.Knock(m.t, 210f, 0.08f);
        })),
        ("Door", new SoundRecipe("Door: baleen", 0.7f, 451u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.05f;
            float creak = Mathf.Sin(m.t * Mathf.PI * 2f * (170f + 60f * m.t)) * (0.5f + 0.5f * Mathf.Sin(m.t * 63f));
            return (0.35f * creak + 0.4f * m.a) * Mathf.Sin(Mathf.Clamp01(m.t / 0.7f) * Mathf.PI) + 0.4f * Noise.Knock(m.t - 0.62f, 210f, 0.05f);
        })),
        ("Door", new SoundRecipe("Door: mat", 0.35f, 453u, (ref Maker m) =>
        {
            m.a += (m.White() - m.a) * 0.12f;
            return 0.6f * m.a * Noise.Decay(m.t, 0.07f) + 0.25f * Noise.Knock(m.t, 95f, 0.05f);
        })),
        ("Door", new SoundRecipe("Door: planks", 0.4f, 457u, (ref Maker m) =>
            Noise.Knock(m.t, 150f, 0.07f) + 0.5f * Noise.Knock(m.t, 340f, 0.04f) + 0.3f * m.White() * Noise.Decay(m.t, 0.004f))),
        ("Door", new SoundRecipe("Door: rattle", 0.45f, 459u, (ref Maker m) =>
            Noise.Knock(m.t, 260f, 0.03f) + 0.8f * Noise.Knock(m.t - 0.09f, 240f, 0.03f) + 0.6f * Noise.Knock(m.t - 0.2f, 275f, 0.03f) + 0.35f * m.White() * (Noise.Decay(m.t, 0.004f) + Noise.Decay(m.t - 0.09f, 0.004f)))),
        ("Door", new SoundRecipe("Door: bar", 0.5f, 461u, (ref Maker m) =>
            Noise.Knock(m.t, 410f, 0.09f) + 0.5f * Noise.Knock(m.t, 690f * 1.02f, 0.05f) + 0.3f * m.White() * Noise.Decay(m.t, 0.003f))),
    };

    public static readonly (string group, SoundRecipe recipe)[] All = System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Concat(System.Linq.Enumerable.Concat(plain, BeastRecipes.All), System.Linq.Enumerable.Concat(HereRecipes.All, System.Linq.Enumerable.Concat(CastleRecipes.All, DamRecipes.All))));

    public static readonly SoundRecipe[][] KnockTakes =
    {
        Knocked("Door: planks", 0.4f, 457u, new[] { 180f, 330f, 610f, 1050f, 1700f, 2600f }, new[] { 0.05f, 0.035f, 0.02f, 0.012f, 0.008f, 0.004f }, new[] { 1f, 0.9f, 0.8f, 0.6f, 0.4f, 0.25f }, 0.0004f, 0.3f, 0f, 1f),
        Knocked("Door: bar", 0.5f, 461u, new[] { 410f, 690f, 1150f, 1900f, 2800f, 4000f }, new[] { 0.08f, 0.05f, 0.03f, 0.015f, 0.008f, 0.004f }, new[] { 1f, 0.8f, 0.7f, 0.5f, 0.35f, 0.2f }, 0.0003f, 0.3f, 0f, 1f),
        Knocked("Door: rattle", 0.45f, 459u, new[] { 240f, 420f, 760f, 1300f, 2100f }, new[] { 0.03f, 0.025f, 0.015f, 0.008f, 0.005f }, new[] { 1f, 0.8f, 0.7f, 0.5f, 0.3f }, 0.0004f, 0.35f, 0f, 1f, 0.09f, 0.8f, 0.2f, 0.6f),
        Knocked("Peg: knock", 0.3f, 443u, new[] { 520f, 830f, 1400f, 2300f, 3400f }, new[] { 0.04f, 0.025f, 0.015f, 0.008f, 0.004f }, new[] { 1f, 0.8f, 0.6f, 0.4f, 0.25f }, 0.00025f, 0.4f, 0f, 1f),
        Knocked("Pole: strike", 0.35f, 487u, new[] { 300f, 520f, 1000f, 1600f, 2300f, 3300f }, new[] { 0.06f, 0.04f, 0.025f, 0.015f, 0.008f, 0.005f }, new[] { 0.6f, 0.7f, 0.8f, 1f, 0.7f, 0.4f }, 0.0003f, 0.5f, 0f, 1f),
        Knocked("Pole: fend", 0.25f, 491u, new[] { 140f, 260f, 480f, 900f, 1600f }, new[] { 0.07f, 0.04f, 0.025f, 0.012f, 0.006f }, new[] { 1f, 0.8f, 0.6f, 0.4f, 0.25f }, 0.0012f, 0.15f, 0f, 1f),
        Knocked("Game: knock", 0.4f, 441u, new[] { 180f, 410f, 900f, 1500f, 2400f, 3600f }, new[] { 0.05f, 0.03f, 0.015f, 0.008f, 0.005f, 0.003f }, new[] { 0.8f, 0.8f, 1f, 0.8f, 0.5f, 0.3f }, 0.0003f, 0.35f, 0f, 1f),
        Knocked("Game: falling knock", 0.5f, 443u, new[] { 140f, 300f, 700f, 1200f, 2000f }, new[] { 0.06f, 0.04f, 0.02f, 0.01f, 0.005f }, new[] { 1f, 0.9f, 0.8f, 0.5f, 0.3f }, 0.0004f, 0.35f, 0f, 1f, 0.11f, 0.55f, 0.18f, 0.35f, 0.23f, 0.2f, 0.26f, 0.1f),
    };

    public const int KnockSeed = 1348, Knocks = 4;

    public static readonly SoundRecipe[] Knocks2 = System.Array.ConvertAll(KnockTakes, t => t[0]);

    public const float Damped = 0.5f;

    public static readonly SoundRecipe Gong2 = new("Gong", 5f, 437u, (ref Maker m) =>
    {
        float bloom = (1f - Noise.Decay(m.t, 0.7f)) * Noise.Decay(m.t, 1.8f), wobble = 1f + 0.003f * Mathf.Sin(m.t * 5.3f);
        float shimmer = 0.5f * Mathf.Sin(m.t * Mathf.PI * 2f * 523f * wobble) + 0.4f * Mathf.Sin(m.t * Mathf.PI * 2f * 781f) + 0.35f * Mathf.Sin(m.t * Mathf.PI * 2f * 1153f * wobble) + 0.25f * Mathf.Sin(m.t * Mathf.PI * 2f * 1697f) + 0.15f * Mathf.Sin(m.t * Mathf.PI * 2f * 2411f);
        return Noise.Knock(m.t, 110f, 2.6f) + 0.7f * Noise.Knock(m.t, 167f, 1.9f) + 0.45f * Noise.Knock(m.t, 263f * 1.01f, 1.1f) + 0.25f * Noise.Knock(m.t, 410f, 0.5f) + 0.3f * m.White() * Noise.Decay(m.t, 0.006f) + 0.8f * bloom * shimmer;
    });

    public static readonly (string group, SoundRecipe recipe)[] All2 = Replaced(Replaced(All, Knocks2), new[] { Gong2 });

    public static (string group, SoundRecipe recipe)[] Played => NewSounds.Song ? WithSong(NewSounds.On ? All2 : All) : NewSounds.On ? All2 : All;

    static (string group, SoundRecipe recipe)[] WithSong((string group, SoundRecipe recipe)[] all)
    {
        var song = SongRecipes.All;
        var made = new (string group, SoundRecipe recipe)[all.Length + song.Length];
        all.CopyTo(made, 0);
        for (int i = 0; i < song.Length; i++) made[all.Length + i] = (SongRecipes.Group, song[i]);
        return made;
    }

    static SoundRecipe[] Knocked(string name, float seconds, uint seed, float[] hz, float[] decays, float[] gains, float hard, float grit, params float[] hits) =>
        SoundRecipe.Takes(name, seed, Knocks, (ref Maker m) =>
        {
            if (m.bank == null)
            {
                m.Bank(hz.Length * Noise.Mode + 2);
                var struck = new float[gains.Length];
                for (int i = 0; i < gains.Length; i++) struck[i] = gains[i] * (1f + Mathf.Min(0.7f, 0.2f * i) * m.White());
                float damped = Damped * (0.7f + 0.3f * m.Unit());
                Noise.Tune(ref m, 0, hz, System.Array.ConvertAll(decays, d => d * damped), struck, 0.08f);
                m.bank[hz.Length * Noise.Mode] = hard * (1f + 0.3f * m.e) * (0.85f + 0.3f * m.Unit());
                m.bank[hz.Length * Noise.Mode + 1] = grit * (0.3f + 1.4f * m.Unit());
            }
            float blow = m.bank[hz.Length * Noise.Mode], rough = m.bank[hz.Length * Noise.Mode + 1];
            float u = m.t - 1f / Noise.Rate, x = 0f;
            for (int h = 0; h < hits.Length; h += 2)
            {
                float at = u - hits[h];
                if (at < 0f || at > 0.05f) continue;
                x += hits[h + 1] * (Noise.Hit(at, blow) + rough * m.White() * Noise.Decay(at, 0.002f));
            }
            m.a += (x - m.a) * 0.5f;
            return Noise.Ring(m.bank, 0, hz.Length, x) + 1.5f * (x - m.a);
        }, seconds);

    static int Named(string name)
    {
        int h = 17;
        foreach (char c in name) h = unchecked(h * 31 + c);
        return h;
    }

    public static SoundRecipe[] TakesOf(string name)
    {
        if (NewSounds.On)
            foreach (var takes in KnockTakes)
                if (takes[0].name == name) return takes;
        return HereRecipes.TakesOf(name);
    }

    public static int TakeOf(string name, int count)
    {
        int block = count / Knocks, seed = KnockSeed ^ Named(name);
        int from = Mathf.Min((int)(Seeded.Unit(seed, block, 0) * Knocks), Knocks - 1), step = Seeded.Unit(seed, block, 3) < 0.5f ? 1 : Knocks - 1;
        return (from + step * (count % Knocks)) % Knocks;
    }

    public static float PitchOf(string name, int count) => TakesOf(name) == null ? 1f : 0.92f + 0.16f * Seeded.Unit(KnockSeed ^ Named(name), count, 1);

    public static float LoudOf(string name, int count) => TakesOf(name) == null ? 1f : 0.7f + 0.3f * Seeded.Unit(KnockSeed ^ Named(name), count, 2);

    static (string group, SoundRecipe recipe)[] Replaced((string group, SoundRecipe recipe)[] all, SoundRecipe[] with)
    {
        var made = ((string group, SoundRecipe recipe)[])all.Clone();
        for (int i = 0; i < made.Length; i++)
            foreach (var r in with)
                if (r.name == made[i].recipe.name) made[i] = (made[i].group, r);
        return made;
    }

    static Sung[] CallsUp()
    {
        Sung One(float at, float lasts, int degree, string on, string vowel, bool first, bool last) => new() { note = new SungNote("", degree, 1, on, vowel, ""), at = at, lasts = lasts, arc = 0.5f, line = 0, eighth = 1, first = first, last = last };
        return new[] { One(0.05f, 0.3f, 3, "h", "o", true, false), One(0.35f, 0.75f, 8, "", "o", false, true) };
    }
}
