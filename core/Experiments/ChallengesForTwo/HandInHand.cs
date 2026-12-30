using UnityEngine;

// Hand in hand: a current too strong to stand in, and posts just too far apart for one. Hold the post, hold your friend, and reach.
public sealed class HandInHand : Challenge
{
    public const float Arm = 1f, Link = 1.65f, Runs = 2.7f;
    const int Posts = 6;
    static readonly Vector3[] Stands = { new Vector3(0f, 0f, -6f), new Vector3(0.5f, 0f, -2.9f), new Vector3(-0.3f, 0f, 0.2f), new Vector3(0.6f, 0f, 3.3f), new Vector3(-0.2f, 0f, 6.4f), new Vector3(0f, 0f, 9.5f) };

    readonly int[] post = { -1, -1 }, postHand = { 0, 0 };
    bool linked;
    readonly int[] linkHand = { 0, 1 };
    readonly float[] swept = { -9f, -9f };

    public HandInHand()
    {
        Starts(0, -0.8f, -8f, 0f);
        Starts(1, 1f, -8.4f, 0f);
    }

    public override float Ground(float x, float z)
    {
        float bed = -0.75f, near = 0.3f, across = Mathf.SmoothStep(0f, 1f, (z + 6.6f) / 1.1f) * Mathf.SmoothStep(0f, 1f, (10.1f - z) / 1.1f);
        float y = Mathf.Lerp(near, bed, across), shoal = Mathf.SmoothStep(0f, 1f, (x - 11f) / 3f) * across * Mathf.SmoothStep(0f, 1f, (6f - z) / 4f);
        return y + 0.8f * shoal + Hill(x, z, -4f, 24f, 14f, 6f) + Hill(x, z, 6f, -22f, 13f, 5f) + 3.2f * Mathf.SmoothStep(0f, 1f, (-x - 15f) / 8f) * (1f - across);
    }

    static bool Wet(Vector3 p) => p.z > -6.1f && p.z < 9.6f && p.x > -14f && p.x < 12.5f;
    public override float Along => 0.5f * (Mathf.Clamp01((two[0].at.z + 7f) / 17f) + Mathf.Clamp01((two[1].at.z + 7f) / 17f));

    void Frees(int who, bool fromPost)
    {
        if (fromPost)
        {
            if (post[who] < 0) return;
            post[who] = -1;
            Took(who, postHand[who], false);
            return;
        }
        if (!linked) return;
        linked = false;
        for (int i = 0; i < 2; i++) Took(i, linkHand[i], false);
    }

    void Took(int who, int hand, bool took)
    {
        if (hand == 0) two[who].leftTook = took;
        else two[who].rightTook = took;
    }

    protected override void Rules(float dt)
    {
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who], other = two[1 - who];
            for (int k = 0; k < 2; k++)
            {
                if (!(k == 0 ? b.leftNow : b.rightNow)) continue;
                if (post[who] >= 0 && postHand[who] == k)
                {
                    Frees(who, true);
                    continue;
                }
                if (linked && linkHand[who] == k)
                {
                    Frees(who, false);
                    continue;
                }
                int near = -1;
                float least = Arm + 0.35f;
                for (int i = 0; i < Posts; i++)
                {
                    float d = Flat(b.at - Stands[i]);
                    if (d < least)
                    {
                        least = d;
                        near = i;
                    }
                }
                float apart = Flat(b.at - other.at);
                int free = post[1 - who] >= 0 && postHand[1 - who] == 0 ? 1 : 0;
                bool likes = near < 0 || Vector3.Dot(other.at - b.at, b.Ahead) > Vector3.Dot(Stands[near] - b.at, b.Ahead) + 0.3f || post[who] >= 0;
                if (!linked && apart < Link + 0.3f && likes)
                {
                    linked = true;
                    linkHand[who] = k;
                    linkHand[1 - who] = free;
                    Took(who, k, true);
                    Took(1 - who, free, true);
                    Heard(Click);
                }
                else if (near >= 0 && post[who] < 0)
                {
                    post[who] = near;
                    postHand[who] = k;
                    Took(who, k, true);
                    Heard(Click);
                }
            }
        }
        for (int turn = 0; turn < 3; turn++)
        {
            for (int who = 0; who < 2; who++)
                if (post[who] >= 0) Keeps(who, Stands[post[who]], Arm, 1f);
            if (!linked) continue;
            float mine = post[0] >= 0 ? 0f : post[1] >= 0 ? 1f : 0.5f;
            Vector3 d = two[1].at - two[0].at;
            d.y = 0f;
            float m = d.magnitude;
            if (m <= Link) continue;
            Vector3 by = d / m * (m - Link);
            if (post[0] >= 0 && post[1] >= 0)
            {
                if (m > Link + 0.45f) Frees(0, false);
                continue;
            }
            two[0].at += by * mine;
            two[1].at -= by * (1f - mine);
        }
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            bool wet = Wet(b.at) && b.at.y < 0.1f, firm = post[who] >= 0 || linked && post[1 - who] >= 0;
            b.pace = wet ? 0.38f : 1f;
            if (!wet) continue;
            float push = firm ? 0.55f : Runs;
            b.at.x += push * dt;
            if (firm)
            {
                if (post[who] >= 0) Keeps(who, Stands[post[who]], Arm, 1f);
                continue;
            }
            if (b.at.x > 3.2f && clock - swept[who] > 6f)
            {
                swept[who] = clock;
                slips++;
                Heard(Splash);
                b.Falls(1.6f);
                Frees(who, true);
                Frees(who, false);
                Says(who, "Aaah!", 1f);
            }
        }
        if (two[0].at.z > 10f && two[1].at.z > 10f && two[0].at.x < 10f && two[1].at.x < 10f) Ends();
    }

    static float Flat(Vector3 d) => Mathf.Sqrt(d.x * d.x + d.z * d.z);

    void Keeps(int who, Vector3 to, float most, float share)
    {
        Vector3 d = two[who].at - to;
        d.y = 0f;
        float m = d.magnitude;
        if (m > most) two[who].at -= d / m * ((m - most) * share);
    }

    int Where(int who)
    {
        if (post[who] >= 0) return post[who];
        int best = 0;
        for (int i = 0; i < Posts; i++)
            if (two[who].at.z > Stands[i].z - 0.9f) best = i;
        return best;
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        bool pulse = Mathf.Repeat(clock + who * 0.13f, 0.4f) < 0.2f;
        if (b.at.z > 10f && post[who] < 0 && !linked) return;
        bool ashore = b.at.z < -5.7f;
        if (post[who] < 0 && !linked && !ashore)
        {
            if (b.at.x > 7f || b.at.x > 2f) Friend.Walks(ref w, b, new Vector3(13f, 0f, -8f), 0.5f);
            else
            {
                Friend.Walks(ref w, b, Stands[Where(who)], 0.3f);
                w.left = pulse;
            }
            return;
        }
        int mine = post[who], theirs = post[1 - who];
        if (mine < 0 && !linked)
        {
            if (f.Wrong(9) && clock < 9f)
            {
                Friend.Walks(ref w, b, new Vector3(0f, 0f, 0f), 0.3f);
                return;
            }
            Friend.Walks(ref w, b, Stands[0] + new Vector3(who == 0 ? -0.6f : 0.6f, 0f, -0.4f), 0.35f);
            if (b.at.x > 3f) Friend.Walks(ref w, b, new Vector3(0f, 0f, -8f), 0.5f);
            Friend.Looks(ref w, b, Stands[0] + new Vector3(0f, 1f, 0f));
            w.left = pulse && Flat(b.at - Stands[0]) < Arm + 0.2f;
            return;
        }
        if (!linked)
        {
            if (mine >= 0 && theirs == mine || mine >= 0 && theirs < 0 && Flat(b.at - other.at) < Link)
            {
                if (who == 0 && theirs == mine)
                {
                    Friend.Looks(ref w, b, other.at + new Vector3(0f, 1.2f, 0f));
                    if (postHand[who] == 0) w.right = pulse;
                    else w.left = pulse;
                    Says(who, "Give me your hand!", 3f);
                }
                return;
            }
            Friend.Looks(ref w, b, other.Eyes);
            if (mine > 0 && theirs >= 0 && mine > theirs && Mathf.Repeat(clock, 8f) > 6f) w.aside = 0.4f;
            if (theirs >= 0 && mine < theirs && Flat(b.at - other.at) < Link + 0.2f)
            {
                if (postHand[who] == 0) w.right = pulse;
                else w.left = pulse;
            }
            else if (mine >= 0) Friend.Goes(ref w, b, other.at, 0.6f);
            if (mine > theirs && theirs >= 0) Friend.Goes(ref w, b, other.at, 0.6f);
            return;
        }
        int at = Mathf.Max(mine, theirs), next = Mathf.Min(Posts - 1, at + 1);
        bool leads = mine >= 0 && theirs >= 0 ? (mine == theirs ? who == 1 : mine < theirs) : mine < 0;
        if (mine >= 0 && theirs >= 0 && leads)
        {
            if (f.Hears(1, Tick) == 1)
            {
                w.left = postHand[who] == 0 && pulse;
                w.right = postHand[who] == 1 && pulse;
            }
            return;
        }
        if (mine < 0)
        {
            int free = linkHand[who] == 0 ? 1 : 0;
            Vector3 aim = Stands[theirs < 0 ? next : b.at.z > other.at.z - 0.2f || Flat(b.at - Stands[theirs]) < 1.2f || theirs == Where(who) ? Mathf.Min(Posts - 1, theirs + 1) : theirs];
            Vector3 to = aim + new Vector3(-0.35f, 0f, theirs == Posts - 1 || aim.z > 9f ? 1.4f : -0.1f);
            Friend.Walks(ref w, b, to, 0.25f);
            Friend.Looks(ref w, b, aim + new Vector3(0f, 0.9f, 0f));
            if (Flat(b.at - aim) < Arm + 0.25f)
            {
                w.left = free == 0 && pulse;
                w.right = free == 1 && pulse;
            }
            return;
        }
        Friend.Looks(ref w, b, other.Eyes);
        Friend.Goes(ref w, b, Stands[mine] + (Stands[Mathf.Min(Posts - 1, mine + 1)] - Stands[mine]).normalized * 0.95f, 0.1f);
        if (mine == Posts - 1) Friend.Goes(ref w, b, new Vector3(0f, 0f, 10.7f), 0.1f);
        Says(who, "I have you! Reach!", 4f);
        if (f.Wrong((int)(clock / 5f) + 70) && f.Wrong((int)(clock / 5f) + 90) && Mathf.Repeat(clock, 5f) < 0.05f)
        {
            w.left = postHand[who] == 0;
            w.right = postHand[who] == 1;
        }
    }

    protected override void Things(Shown s, int viewer)
    {
        for (int i = 0; i < Posts; i++)
        {
            Vector3 p = Stands[i];
            s.Bar(p - new Vector3(0f, 1.2f, 0f), p + new Vector3(0.06f, 1.5f, 0f), 0.26f, Wood);
            s.Bar(p + new Vector3(0.03f, 0.95f, 0f), p + new Vector3(0.05f, 1.15f, 0f), 0.32f, Hemp);
            if (i > 0 && i < Posts - 1)
                for (int k = 0; k < 3; k++) s.Balled(p + new Vector3(0.3f + 0.35f * k + 0.1f * Mathf.Sin(clock * 6f + k), 0.02f, 0.18f * (k % 2 == 0 ? 1 : -1)), 0.32f - 0.06f * k, Foam);
        }
        for (int i = 0; i < 34; i++)
        {
            float z = -5.4f + (i * 0.618f - Mathf.Floor(i * 0.618f)) * 14.4f, x = -13f + Mathf.Repeat(i * 3.7f + clock * Runs, 25f);
            s.Boxed(new Vector3(x, 0.03f, z), new Vector3(1.3f, 0.02f, 0.07f), 0.05f * Mathf.Sin(i), Foam);
        }
        if (linked)
        {
            Vector3 a = two[0].Hand(linkHand[0] == 1, false), b = two[1].Hand(linkHand[1] == 1, false), m = (a + b) * 0.5f;
            s.Bar(a, m, 0.1f, Skin);
            s.Bar(b, m, 0.1f, Skin);
            s.Balled(m, 0.2f, Skin);
        }
        for (int who = 0; who < 2; who++)
            if (post[who] >= 0) s.Bar(two[who].Hand(postHand[who] == 1, false), Stands[post[who]] + new Vector3(0.04f, 1.05f, 0f), 0.1f, Skin);
        s.Boxed(new Vector3(1.6f, 0.6f, 9.4f), new Vector3(1f, 0.6f, 0.7f), 0.4f, Wood);
        Palm(s, new Vector3(-4f, 0.4f, 13f), 1f, 0f, true);
        Palm(s, new Vector3(5f, 0.4f, -10f), 4f, 0f, true);
    }
}
