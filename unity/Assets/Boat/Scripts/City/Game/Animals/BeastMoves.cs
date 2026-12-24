using UnityEngine;

// How each of the animals that live with people gets up, lies down, begs and crows (#99), as a pose by the seconds into it. The old dog's way of getting up: the head first, then his front end, a while sitting to think about it, then the back end, which slips once; then he stretches and shakes. A pig heaves up like him but quicker, a cat pours, a sheep or goat gets up all at once.
public static class BeastMoves
{
    public static float S(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Rises(AshoreKind kind) => kind switch { AshoreKind.Dog => 5.4f, AshoreKind.Pig => 2.4f, AshoreKind.Cat => 2.6f, AshoreKind.Goat or AshoreKind.Sheep => 1.4f, _ => 0.6f };

    public static float LiesDown(AshoreKind kind) => kind switch { AshoreKind.Dog => 5f, AshoreKind.Pig => 2f, AshoreKind.Cat => 2.4f, AshoreKind.Goat or AshoreKind.Sheep => 1.6f, _ => 0.8f };

    public static void Rising(ref AshorePose p, float t, bool slept)
    {
        switch (p.kind)
        {
            case AshoreKind.Dog:
            {
                p.fore = 1f - S(1.2f, 1.9f, t);
                float slip = 0.22f * S(2.9f, 3.05f, t) * (1f - S(3.05f, 3.3f, t));
                p.hind = Mathf.Clamp01(1f - 0.5f * S(2.5f, 2.95f, t) + slip - 0.5f * S(3.2f, 3.85f, t));
                p.roll = 1f - S(0.35f, 1.25f, t);
                p.bow = Mathf.Lerp(slept ? 1f : 0f, 0f, S(0f, 0.7f, t)) - 0.45f * S(0.5f, 0.9f, t) * (1f - S(1.8f, 2.4f, t));
                float stretch = S(3.95f, 4.35f, t) * (1f - S(4.5f, 4.85f, t));
                p.fore += 0.52f * stretch;
                p.bow -= 0.5f * stretch;
                float shake = S(4.8f, 4.9f, t) * (1f - S(5.1f, 5.4f, t));
                p.look += 0.75f * shake * Mathf.Sin(t * 42f);
                return;
            }
            case AshoreKind.Cat:
            {
                p.bow = slept ? 1f - S(0f, 0.5f, t) : 0f;
                p.fore = 1f - S(0.4f, 1.9f, t) + 0.25f * S(0.4f, 0.8f, t) * (1f - S(1.6f, 1.9f, t));
                p.fore = Mathf.Clamp01(p.fore);
                p.hind = 1f - S(0.5f, 1.1f, t);
                p.roll = 1f - S(0.1f, 0.8f, t);
                return;
            }
            case AshoreKind.Pig:
                p.bow = slept ? 1f - S(0f, 0.4f, t) : 0f;
                p.fore = 1f - S(0.8f, 1.35f, t);
                p.hind = 1f - S(1.35f, 2.1f, t);
                p.roll = 1f - S(0.1f, 0.9f, t);
                return;
            case AshoreKind.Sheep:
                p.hind = 1f - S(0f, 0.7f, t);
                p.fore = 1f - S(0.6f, 1.3f, t);
                return;
            default:
                p.rest = 1f - S(0f, Rises(p.kind), t);
                return;
        }
    }

    public static float Lying(ref AshorePose p, float t, bool sleeps)
    {
        float round = 0f;
        switch (p.kind)
        {
            case AshoreKind.Dog:
                round = S(0.2f, 2.2f, t);
                p.go = 0.75f * S(0.1f, 0.4f, t) * (1f - S(1.9f, 2.3f, t));
                p.stride += round * 1.8f;
                p.bow = 0.45f * S(0.1f, 0.5f, t) * (1f - S(2f, 2.5f, t));
                p.hind = S(2.4f, 3.2f, t);
                p.fore = S(3f, 3.8f, t);
                p.roll = S(3.4f, 4.4f, t);
                break;
            case AshoreKind.Cat:
                p.hind = S(0.1f, 0.8f, t);
                p.fore = S(1.1f, 2f, t);
                p.roll = S(1.6f, 2.4f, t);
                break;
            case AshoreKind.Pig:
                p.fore = S(0.1f, 0.8f, t);
                p.hind = S(0.8f, 1.7f, t);
                p.roll = S(1.3f, 2f, t);
                break;
            case AshoreKind.Sheep:
                p.fore = S(0f, 0.8f, t);
                p.hind = S(0.6f, 1.5f, t);
                break;
            default:
                p.rest = S(0f, LiesDown(p.kind), t);
                break;
        }
        if (sleeps) p.bow = Mathf.Max(p.bow, S(LiesDown(p.kind), LiesDown(p.kind) + 1.6f, t));
        return round * Mathf.PI * 2f;
    }

    static float Now(float t, float every, float share, float salt)
    {
        float turned = t / every + salt;
        int k = Mathf.FloorToInt(turned);
        float into = (turned - k) * every, on = Seeded.Unit(k, 9911) < share ? 1f : 0f, before = Seeded.Unit(k - 1, 9911) < share ? 1f : 0f;
        return Mathf.Lerp(before, on, S(0f, Mathf.Min(0.7f, every * 0.4f), into));
    }

    public static bool Down(BeastDoes d) => d is BeastDoes.Lie or BeastDoes.Sleep;

    static bool Fowl(AshoreKind k) => k is AshoreKind.Hen or AshoreKind.Cock or AshoreKind.Duck or AshoreKind.Flamingo or AshoreKind.Goose;

    public static AshorePose Dressed(AshoreKind kind, in BeastAt n, float t, float salt, float tint, float size)
    {
        var p = new AshorePose { kind = kind, at = n.at, up = Vector3.up, facing = n.facing, size = size, tint = tint, beat = (t * (0.9f + 0.2f * salt) + salt * 40f) % 6283.18f, lies = n.stay.lies };
        float slow = AshoreShapes.StrideOf(kind, false), quick = AshoreShapes.StrideOf(kind, true);
        if (n.stay.Goes)
        {
            float run = S(slow * 2.1f, slow * 3.4f, n.speed);
            p.go = Mathf.Clamp01(n.speed / (slow * 0.7f)) + run;
            p.stride = n.walked / Mathf.Lerp(slow, quick, run > 0.5f ? 1f : 0f);
            p.bow = kind == AshoreKind.Pig ? 0.12f : 0f;
            if (n.stay.leaps)
            {
                float part = Mathf.Clamp01(n.into / (n.stay.to - n.stay.from));
                p.go = 0f;
                p.fore = 0.3f * S(0.75f, 1f, part);
                p.hind = 0.5f * (1f - S(0f, 0.2f, part));
            }
            if (n.stay.flaps)
            {
                p.wings = Fowl(kind) ? 0.36f : 0f;
                p.beat = t * 34f % 6283.18f;
                p.go = 1f;
                p.own = 1f;
                p.at.y += Fowl(kind) && !n.stay.leaps ? 0.06f + 0.1f * Mathf.Abs(Mathf.Sin(t * 5f)) + 0.1f * S(0f, 0.4f, n.into) : 0f;
            }
            return p;
        }
        p.look = 0.55f * Mathf.Sin(p.beat * 0.31f) * Now(t, 5f, 0.5f, salt);
        switch (n.stay.does)
        {
            case BeastDoes.Lie:
            case BeastDoes.Sleep:
            {
                bool sleeps = n.stay.does == BeastDoes.Sleep, begun = n.was == null, ends = n.next == null;
                float rises = Rises(kind);
                p.look *= sleeps ? 0f : 0.7f;
                if (!ends && n.left < rises) Rising(ref p, rises - n.left, sleeps);
                else p.facing += Lying(ref p, begun ? 60f : n.into, sleeps);
                if (!sleeps || p.bow < 0.9f) break;
                p.heard = 0.6f * Now(t, 7f, 0.2f, salt + 0.31f);
                if (kind == AshoreKind.Dog && p.lies == AshoreShapes.FlatOut) p.paw = 0.3f * Now(t, 11f, 0.16f, salt + 0.57f);
                break;
            }
            case BeastDoes.Sit:
            case BeastDoes.Beg:
                if (Fowl(kind) || kind is AshoreKind.Goat or AshoreKind.Sheep) break;
                p.hind = S(0f, 1f, n.into) * S(0f, 0.9f, n.left);
                p.bow = -0.35f * p.hind;
                if (n.stay.does == BeastDoes.Beg)
                {
                    p.bow = -0.9f * p.hind;
                    p.look = 0.12f * Mathf.Sin(t * 0.8f);
                    p.own = 0.5f * p.hind;
                }
                break;
            case BeastDoes.Feed:
                p.bow = Fowl(kind) ? Pecks(t, salt) * S(0f, 0.3f, n.into) * S(0f, 0.25f, n.left) : Now(t, 7f, 0.75f, salt) * S(0.2f, 1f, n.into) * S(0f, 0.7f, n.left);
                p.own = kind == AshoreKind.Pig ? 1f : 0f;
                break;
            case BeastDoes.Eat:
                p.bow = S(0f, 0.7f, n.into) * S(0f, 0.5f, n.left) * (0.93f + 0.07f * Mathf.Sin(t * 9f));
                p.look = 0f;
                p.own = kind == AshoreKind.Dog ? 0.35f : 1f;
                break;
            case BeastDoes.Lean:
                p.bow = 0.35f + 0.25f * Mathf.Sin(t * 0.7f + salt * 6f);
                p.look = 0.5f * Mathf.Sin(t * 0.5f);
                break;
            case BeastDoes.Crow:
                p.bow = -S(0f, 0.35f, n.into) * S(0f, 0.4f, n.left);
                p.own = S(0.3f, 0.45f, n.into) * S(0.15f, 0.5f, n.left);
                p.look = 0f;
                break;
            case BeastDoes.Rear:
                p.climb = S(0.1f, 1f, n.into) * S(0f, 0.8f, n.left);
                p.bow = -0.3f * p.climb;
                p.look = 0.35f * Mathf.Sin(t * 1.3f);
                break;
            case BeastDoes.Scratch:
                p.hind = S(0f, 0.8f, n.into) * S(0f, 0.8f, n.left);
                p.bow = -0.2f * p.hind;
                p.look = 0f;
                p.paw = S(0.8f, 1.2f, n.into) * S(0.8f, 1.2f, n.left) * Now(t, 1.9f, 0.8f, salt);
                break;
            case BeastDoes.Settle:
                p.rest = S(0f, 1.2f, n.into) * S(0f, 0.6f, n.left);
                p.look *= 0.5f;
                if (n.stay.perched) (p.look, p.bow) = (p.look + 1.1f * Mathf.Sin(salt * 37f), 0.22f * p.rest * Mathf.Abs(Mathf.Cos(salt * 23f)));
                break;
        }
        return p;
    }

    static float Pecks(float t, float salt)
    {
        float turn = t * 1.9f + salt * 13f;
        int k = Mathf.FloorToInt(turn);
        float into = turn - k;
        return Seeded.Unit(k, (int)(salt * 1000f), 9913) < 0.62f ? S(0f, 0.25f, into) * (1f - S(0.55f, 0.85f, into)) : 0f;
    }
}
