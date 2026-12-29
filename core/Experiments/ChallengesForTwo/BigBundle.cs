using UnityEngine;

// The big bundle: the wreck's whole sail in one pair of arms, and a crooked beam to carry it over. Who carries sees nothing; who goes along sees for both.
public sealed class BigBundle : Challenge
{
    const float High = 1.35f, Wide = 0.62f, Slow = 0.4f, Swings = 0.95f;
    static readonly Vector2[] Turns = { new Vector2(0f, 0f), new Vector2(0f, 5f), new Vector2(2.6f, 9f), new Vector2(2.6f, 13f), new Vector2(-1.4f, 17f), new Vector2(-1.4f, 21f) };

    int carrier = -1;
    Vector3 bundle = new Vector3(0f, High + 0.7f, -1.4f);
    readonly int[] fell = new int[2];
    float far;

    public BigBundle()
    {
        Block(-2.6f, 2.6f, -2f, High, -5f, 0f, Wood);
        Block(-3.6f, 0.9f, -2f, High, 21f, 26f, Wood);
        Block(1.2f, 4f, -2f, High, 9.5f, 12.5f, Wood);
        for (int side = -1; side <= 1; side += 2)
        {
            Stairs(side * 2.6f, side, -5f, -2.2f);
            Stairs(side > 0 ? 4f : 1.2f, side, 10.2f, 11.8f);
        }
        Starts(0, 1f, -3.2f, 0f);
        Starts(1, -1.4f, -3.6f, 0.2f);
    }

    public override float Ground(float x, float z) => -0.85f + Hill(x, z, -14f, 0f, 8f, 3f) + Hill(x, z, -6f, 36f, 14f, 6f) + Hill(x, z, 15f, 12f, 8f, 2.2f) - 1.6f * Mathf.SmoothStep(0f, 1f, (Mathf.Abs(x) - 16f) / 14f);

    static float Off(Vector3 at, out float along)
    {
        float least = 99f, run = 0f;
        along = 0f;
        for (int i = 0; i + 1 < Turns.Length; i++)
        {
            Vector2 a = Turns[i], d = Turns[i + 1] - a, p = new Vector2(at.x, at.z) - a;
            float long0 = d.magnitude, t = Mathf.Clamp((p.x * d.x + p.y * d.y) / long0, 0f, long0);
            Vector2 near = p - d * (t / long0);
            if (near.magnitude < least)
            {
                least = near.magnitude;
                along = run + t;
            }
            run += long0;
        }
        return least;
    }

    static Vector3 At(float along)
    {
        for (int i = 0; i + 1 < Turns.Length; i++)
        {
            Vector2 d = Turns[i + 1] - Turns[i];
            float long0 = d.magnitude;
            if (along <= long0 || i + 2 == Turns.Length)
            {
                Vector2 p = Turns[i] + d * (along / long0);
                return new Vector3(p.x, High, p.y);
            }
            along -= long0;
        }
        return Vector3.zero;
    }

    protected override float Floor(int who, Vector3 at) => at.y > High - 0.4f && Off(at, out float _) < Wide ? High : float.NegativeInfinity;

    public override float Along
    {
        get
        {
            Off(bundle, out float along);
            return Mathf.Clamp01(along / 24f) * (carrier >= 0 ? 1f : 0.95f);
        }
    }

    protected override void Rules(float dt)
    {
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            b.pace = carrier == who ? Slow : 1f;
            b.swings = carrier == who ? Swings : 99f;
            if (carrier == who && (b.at.y < High - 0.6f || !b.Able))
            {
                carrier = -1;
                b.leftTook = b.rightTook = false;
                slips++;
                fell[who]++;
                bundle = Lies;
                Says(1 - who, "Oh no!", 1f);
                continue;
            }
            if (carrier < 0 && (b.leftNow || b.rightNow) && b.at.y > High - 0.3f && b.Reaches(bundle, 1.9f))
            {
                carrier = who;
                b.leftTook = b.rightTook = true;
                Heard(Click);
            }
        }
        if (carrier < 0) return;
        Body c = two[carrier];
        c.pitch = Mathf.Clamp(c.pitch, -0.25f, 0.2f);
        bundle = c.at + new Vector3(0f, 1.42f, 0f) + c.Ahead * 0.72f;
        far = Mathf.Max(far, Along);
        if (c.at.z < 21.9f || c.at.x > 0.5f || !c.stands) return;
        c.leftTook = c.rightTook = false;
        carrier = -1;
        bundle = new Vector3(-1.4f, High + 0.7f, 23.6f);
        Heard(Thud);
        Ends();
    }

    bool Half => far > 0.43f;
    Vector3 Lies => Half ? new Vector3(2.6f, High + 0.7f, 11.6f) : new Vector3(0.6f, High + 0.7f, -1.4f);

    void Stairs(float edge, float side, float back, float front)
    {
        for (int i = 0; i < 6; i++)
        {
            float near = edge + side * i * 0.4f, far0 = near + side * 0.4f;
            Block(Mathf.Min(near, far0), Mathf.Max(near, far0), -2f, High - 0.36f * (i + 1), back, front, i % 2 == 0 ? Pale : Hemp);
        }
    }

    bool Climbs(int who, ref Wish w)
    {
        Body b = two[who];
        if (b.at.y > High - 0.35f) return false;
        float middle = Half ? 2.6f : 0f, line = Half ? 11f : -3.6f, side = b.at.x < middle ? -1f : 1f, edge = Half ? 1.4f : 2.6f, off = Mathf.Abs(b.at.x - middle), foot = edge + 2.9f;
        Vector3 to = Mathf.Abs(b.at.z - line) < 0.6f && off > edge - 0.3f ? new Vector3(middle + side * (edge - 0.8f), 0f, line) : off < foot - 0.3f ? new Vector3(middle + side * (foot + 0.3f), 0f, Half || b.at.z < -6f || b.at.z > 1f ? b.at.z : 1.2f) : new Vector3(middle + side * (foot + 0.2f), 0f, line);
        Friend.Walks(ref w, b, to, 0.05f);
        return true;
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        if (Climbs(who, ref w)) return;
        if (carrier == who)
        {
            int said = f.Hears(other.Sign, Tick);
            w.left = w.right = false;
            if (said == 3) return;
            w.turn = (said == 1 ? -1f : said == 2 ? 1f : 0f) * 1.1f * Tick;
            w.ahead = said == 0 ? 1f : 0.35f;
            return;
        }
        if (carrier < 0)
        {
            bool mine = who == 1;
            if (!mine)
            {
                Friend.Walks(ref w, b, Half ? new Vector3(3.5f, 0f, 12f) : new Vector3(1.6f, 0f, -0.8f), 0.3f);
                return;
            }
            Friend.Walks(ref w, b, bundle - new Vector3(0f, 0f, Half ? 0.9f : 1.1f), 0.2f);
            Friend.Looks(ref w, b, bundle);
            w.right = b.Reaches(bundle, 1.7f) && Mathf.Repeat(clock, 0.4f) < 0.2f;
            return;
        }
        Off(other.at, out float along);
        Off(b.at, out float mineAlong);
        float turn = 0f, ahead = Mathf.Min(24.3f, along + 3.6f);
        Vector3 aim = other.at.z < -0.2f ? new Vector3(0f, 0f, 0.8f) : other.at.z > 20.6f ? new Vector3(-1.4f, 0f, 23f) : At(along + 0.95f), way = aim - other.at;
        turn = Mathf.Repeat(Mathf.Atan2(way.x, way.z) - other.yaw + Mathf.PI, Mathf.PI * 2f) - Mathf.PI;
        float off = other.at.z < -0.2f ? 0f : Off(other.at + other.Ahead * 0.75f, out float _);
        bool mixes = f.Wrong((int)(clock / 3f)) && f.Wrong((int)(clock / 3f) + 50);
        if (Mathf.Abs(turn) > 0.9f && off > 0.3f)
        {
            w.left = w.right = true;
            Says(who, "Stop!", 1.6f);
            if (Mathf.Repeat(clock, 1.2f) > 0.5f)
            {
                w.left = turn < 0f;
                w.right = turn > 0f;
            }
        }
        else if (Mathf.Abs(turn) > 0.16f)
        {
            bool right = turn > 0f != mixes;
            w.left = !right;
            w.right = right;
            Says(who, right ? "Right!" : "Left!", 1.1f);
        }
        else Says(who, "Straight on!", 2.8f);
        if (b.at.z < -0.4f && Mathf.Abs(b.at.x) > 0.25f) Friend.Goes(ref w, b, new Vector3(0f, 0f, -0.5f), 0.15f);
        else if (other.at.z > -2.6f || mineAlong > 0.1f)
        {
            float next = Mathf.Min(ahead, mineAlong + 0.5f);
            Friend.Goes(ref w, b, ahead > 24.2f ? new Vector3(-2.4f, 0f, 24.4f) : At(next), 0.1f, 0.8f);
        }
        Friend.Looks(ref w, b, other.Eyes);
    }

    protected override void Things(Shown s, int viewer)
    {
        for (int i = 0; i + 1 < Turns.Length; i++)
        {
            Vector3 a = new Vector3(Turns[i].x, High - 0.12f, Turns[i].y), c = new Vector3(Turns[i + 1].x, High - 0.12f, Turns[i + 1].y), y = (c - a).normalized;
            Vector3 x = Vector3.Cross(new Vector3(0f, 1f, 0f), y);
            s.Puts(Shown.Box, (a + c) * 0.5f, x * (Wide * 1.75f), new Vector3(0f, 0.24f, 0f), (c - a) + y * 0.6f, i % 2 == 0 ? Pale : Hemp);
            s.Bar(new Vector3(a.x, -2f, a.z), a, 0.3f, Wood);
        }
        for (int i = 0; i < 7; i++)
        {
            float z = -1f + i * 4f, curve = 4.6f - 0.02f * (z - 10f) * (z - 10f);
            for (int side = -1; side <= 1; side += 2)
            {
                if (i == 0 && side < 0) continue;
                s.Bar(new Vector3(side * curve * 0.75f, -1.4f, z), new Vector3(side * (curve + 0.8f), 0.9f, z), 0.28f, Wood);
                s.Bar(new Vector3(side * (curve + 0.8f), 0.8f, z), new Vector3(side * (curve + 0.5f), 2.6f - 0.3f * (i % 3), z), 0.22f, Wood);
            }
        }
        bool eyes = viewer >= 0 && viewer == carrier;
        Vector3 at = bundle;
        s.Turned(Shown.Ball, at, new Vector3(1.75f, eyes ? 1.15f : 1.35f, 1.1f), carrier >= 0 ? two[carrier].yaw : 0.2f, 0f, 0f, new Color(0.87f, 0.8f, 0.64f));
        float yaw = carrier >= 0 ? two[carrier].yaw : 0.2f;
        Vector3 aside = new Vector3(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));
        for (int i = -1; i <= 1; i++) s.Turned(Shown.Post, at + aside * (0.42f * i), new Vector3(i == 0 ? 1.4f : 1.18f, 0.06f, i == 0 ? 1.16f : 0.98f), yaw, 0f, Mathf.PI / 2f, Wood);
    }
}
