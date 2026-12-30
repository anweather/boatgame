using UnityEngine;

// The blowholes: a gully over a cave the sea runs into. From the rock one sees the waves come and calls; the one in the gully sees only walls, and goes, or flies.
public sealed class Blowholes : Challenge
{
    public const float Speed = 7f, From = 62f, Lip = -7f, Blow = 1.1f, Holed = 1.35f, Ends0 = 7.2f;
    const int Holes = 3, Waves = 40;

    readonly float[] lands = new float[Waves];
    static readonly float[] Gaps = { 2.6f, 2.7f, 7.4f, 2.5f, 7.8f, 2.6f, 2.5f, 2.8f, 7.2f, 2.6f, 7.6f, 2.7f };
    readonly bool[] sent = new bool[2];
    readonly int[] tries = new int[2];
    int blown = -1;

    public Blowholes()
    {
        float t = 7f;
        for (int i = 0; i < Waves; i++)
        {
            lands[i] = t;
            t += Gaps[i % Gaps.Length];
        }
        Block(-7f, 7f, -2f, 3.6f, 1.7f, 3f, Rock);
        Block(-7f, 7f, -2f, 4.4f, -3f, -1.7f, Rock);
        Block(6f, 7.4f, -2f, 3.6f, 3f, 24f, Rock);
        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 9.4f;
            Block(x - 1.5f, x + 1.5f, -2f, 3.4f, -6.6f, -4.6f, Rock);
            Block(x - 1.3f, x + 1.3f, -2f, 2.6f, -4.6f, -3.8f, Rock);
            Block(x - 1.3f, x + 1.3f, -2f, 1.8f, -3.8f, -3f, Rock);
            Block(x - 1.3f, x + 1.3f, -2f, 1f, -3f, -2.2f, Rock);
        }
        Starts(0, -9f, 1.6f, 1.6f);
        Starts(1, -11.2f, -0.2f, 1.2f);
    }

    public override float Ground(float x, float z)
    {
        float inland = Mathf.SmoothStep(0f, 1f, (z - Lip) / 1.6f);
        float lagoon = Mathf.SmoothStep(0f, 1f, (z - 3.5f) / 3f) * Mathf.SmoothStep(0f, 1f, (x + 9f) / 6f) * Mathf.SmoothStep(0f, 1f, (8f - x) / 2f);
        return Mathf.Lerp(-3f, 0.35f, inland) - 2.6f * lagoon + Hill(x, z, 3f, 30f, 14f, 9f) + Hill(x, z, -20f, 10f, 9f, 6f) + Hill(x, z, 20f, 8f, 9f, 6f);
    }

    public static float Hole(int i) => -4.3f + i * 4.3f;

    float Since(int i)
    {
        for (int k = 0; k < Waves; k++)
        {
            float t = clock - lands[k] - i * 0.35f;
            if (t >= -0.45f && t < Blow) return t;
        }
        return -9f;
    }

    float Next()
    {
        for (int k = 0; k < Waves; k++)
            if (lands[k] > clock - 0.7f - Blow) return lands[k] - clock;
        return 9f;
    }

    public override float Swell(float x, float z)
    {
        float y = 0f;
        for (int k = 0; k < Waves; k++)
        {
            float off = z - (Lip - (lands[k] - clock) * Speed);
            if (off > -3f && off < 3f) y += 1.5f * (1f - off * off / 9f) * (1f - off * off / 9f);
        }
        return z < Lip + 1f ? y : 0f;
    }

    public override float Along => 0.5f * (Mathf.Clamp01((two[0].at.x + 9f) / 17f) + Mathf.Clamp01((two[1].at.x + 9f) / 17f));

    protected override void Rules(float dt)
    {
        int now = -1;
        for (int k = 0; k < Waves; k++)
            if (clock >= lands[k]) now = k;
        if (now != blown)
        {
            blown = now;
            Heard(Whoosh);
        }
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            if (Mathf.Abs(b.at.z) > 1.7f || b.at.y > 1.5f) continue;
            for (int i = 0; i < Holes; i++)
            {
                float t = Since(i);
                if (t < 0f || t > 0.9f || Mathf.Abs(b.at.x - Hole(i)) > Holed - 0.25f) continue;
                b.goes = new Vector3(Mathf.Min(0f, 1.5f - b.at.x) * 0.25f, 11.5f, 4.6f);
                b.at.y += 0.4f;
                b.stands = false;
                slips++;
                Heard(Yelp);
            }
        }
        if (two[0].at.x > Ends0 && two[1].at.x > Ends0 && two[0].stands && two[1].stands) Ends();
    }

    bool Watch(int who) => two[who].at.y > 3f && two[who].at.z < -4f;

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        bool over = b.at.x > Ends0, theirs = other.at.x > Ends0;
        bool looks = over ? !theirs : !theirs && (who == 0 ? !Watch(1) || Watch(0) : Watch(1) && !Watch(0) ? true : false);
        if (who == 1 && !over && !theirs && Watch(0)) looks = false;
        if (over && theirs) return;
        if (b.at.z > 3f && b.at.x < 6f && !over)
        {
            if (b.stands || b.swims) Friend.Walks(ref w, b, b.at.x > -7.6f ? new Vector3(-9f, 0f, 6f) : new Vector3(-8.6f, 0f, 1f), 0.3f);
            return;
        }
        float side = over ? 9.4f : -9.4f;
        if (looks)
        {
            if (!Watch(who))
            {
                if (b.at.y < 0.6f && (b.at.z < -1.9f || Mathf.Abs(b.at.x - side) > 0.5f)) Friend.Walks(ref w, b, new Vector3(side, 0f, -1.2f), 0.3f);
                else
                {
                    Friend.Walks(ref w, b, new Vector3(side, 0f, -5.6f), 0.2f);
                    w.jump = b.stands;
                }
                return;
            }
            Friend.Looks(ref w, b, Mathf.Repeat(clock, 3f) < 2f ? new Vector3(side, 0f, -40f) : other.Eyes);
            Friend.Goes(ref w, b, new Vector3(side, 0f, -5.6f), 0.3f);
            float next = Next(), last = clock - (blown >= 0 ? lands[blown] : -9f);
            bool clear = next > 4.4f && last > 0.9f;
            if (f.Wrong(blown + 3)) clear = next > 2.2f;
            if (clear)
            {
                w.right = true;
                Says(who, "Now! Run!", 6f);
            }
            else if (next < 2.6f && other.at.x > -6.4f && other.at.x < -5.6f)
            {
                w.left = w.right = true;
                Says(who, "Wait!", 3f);
            }
            return;
        }
        int heard = f.Hears(Watch(1 - who) ? other.Sign : 0, Tick);
        if (over) return;
        if (b.at.x < -6.1f)
        {
            if (b.at.x < -7.2f) sent[who] = false;
            bool there = !sent[who] && Friend.Walks(ref w, b, new Vector3(-6.5f, 0f, 0f), 0.2f);
            if (there) Friend.Looks(ref w, b, new Vector3(0f, 1.4f, 0f));
            bool rash = f.Wrong(20 + tries[who]) && Mathf.Repeat(clock, 9f) < 0.1f;
            if (there && (heard == 1 || heard == 2 || rash)) sent[who] = true;
        }
        if (!sent[who] && b.at.x < -5.9f) return;
        if (sent[who] && b.at.x < -6f) tries[who]++;
        Friend.Walks(ref w, b, new Vector3(8.4f, 0f, 0f), 0.3f);
    }

    protected override void Things(Shown s, int viewer)
    {
        for (int i = 0; i < Holes; i++)
        {
            float x = Hole(i), t = Since(i);
            s.Turned(Shown.Post, new Vector3(x, 0.37f, 0f), new Vector3(Holed * 1.7f, 0.06f, Holed * 1.7f), 0f, 0f, 0f, Dark);
            for (int k = 0; k < 9; k++) s.Balled(new Vector3(x + Mathf.Sin(k * 0.7f) * Holed * 0.93f, 0.4f, Mathf.Cos(k * 0.7f) * Holed * 0.93f), 0.35f + 0.12f * (k % 3), Rock);
            if (t < -1f) continue;
            if (t < 0f)
            {
                for (int k = 0; k < 4; k++) s.Balled(new Vector3(x + Mathf.Sin(k * 1.9f) * 0.5f, 0.45f + 0.15f * Mathf.Abs(Mathf.Sin(t * 20f + k)), Mathf.Cos(k * 1.9f) * 0.5f), 0.25f, Foam);
                continue;
            }
            float high = 6.5f * Mathf.Sin(Mathf.Min(1f, t / Blow) * Mathf.PI);
            for (int k = 0; k < 16; k++)
            {
                float u = Mathf.Repeat(k * 0.0625f + t * 1.3f, 1f), out0 = 0.25f + 0.75f * u;
                s.Balled(new Vector3(x + Mathf.Sin(k * 2.4f) * out0, 0.3f + u * high, Mathf.Cos(k * 2.4f) * out0), 0.7f - 0.25f * u, Foam);
            }
        }
        for (int k = 0; k < Waves; k++)
        {
            float z = Lip - (lands[k] - clock) * Speed;
            if (z < -From || z > Lip + 0.5f) continue;
            for (int i = 0; i < 12; i++) s.Turned(Shown.Ball, new Vector3(-27f + i * 4.8f, 1.35f, z + 0.35f), new Vector3(5.2f, 0.35f, 0.8f), 0f, 0f, 0f, Foam);
        }
        s.Bar(new Vector3(9.6f, 0f, 2.6f), new Vector3(9.6f, 3.2f, 2.6f), 0.12f, Wood);
        s.Puts(Shown.Box, new Vector3(10.2f, 2.7f, 2.6f), new Vector3(1.1f, 0.15f * Mathf.Sin(clock * 3f), 0f), new Vector3(0f, 0.8f, 0f), new Vector3(0f, 0f, 0.04f), Straw);
        Boat.Draws(s, new Vector3(12f, 0.55f, 3f), 0.7f, 0f, 0.1f, 4.5f);
    }
}
