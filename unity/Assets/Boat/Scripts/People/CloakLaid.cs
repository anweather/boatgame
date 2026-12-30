using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A cloak as cloth (#578): a cloak open in front hangs from the shoulders of one body at one act after another, and where every point of it comes to lie is kept as rows a shader reads (CloakBake). Laid by a small sum of cloth: points in rows round the body, each no farther from the next than the cloth is long, drawn down by its weight, kept out of the body (CloakBody: rounds along its bones, as thick as what it wears) and off the ground, and slow to follow. What cloth is left over between two points stands out as a fold. The hands part it in front. While it is put on (HandJob.Dons) its neck goes with the hands, over the head and round, and the rest follows.
public sealed class CloakLaid
{
    public const int Across = 9, Down = 7, Columns = Across * 2 + 1, Points = Columns * Down;
    const int Steps = 3, Rounds = 5, Settles = 44;
    const float Falls = 9.8f, Slow = 0.86f,  NeckRound = 0.078f, FoldMost = 0.034f, Pad = 0.03f, OpenTop = 0.14f, OpenHem = 0.3f, OpenMost = 0.85f, HemOver = 0.02f, KeepsSide = 0.22f, KeepsEdge = 0.35f, Closest = 0.5f;

    static readonly float[] wide = { 0.6f, 1.5f, 1.9f, 2.05f, 2.15f, 2.25f, 2.3f };

    readonly PersonFrame frame;
    readonly CloakBody body;
    readonly float k, long_;
    readonly float[] apart = new float[Down], fold = new float[Columns];
    readonly Vector3[] at = new Vector3[(Across + 1) * Down], was = new Vector3[(Across + 1) * Down], pinned = new Vector3[Across + 1];
    readonly float[] open = new float[Down];

    static int I(int column, int row) => row * (Across + 1) + column;

    public CloakLaid(PersonFrame frame, PersonShape shape)
    {
        this.frame = frame;
        body = new CloakBody(frame, shape);
        k = frame.share;
        float neck = frame.joints[PersonBones.Neck].y, knee = frame.joints[PersonBones.Shin(0)].y;
        long_ = (neck - knee * (1f + HemOver)) * 1.07f / (Down - 1);
        for (int j = 0; j < Down; j++) apart[j] = wide[j] * k / Across;
        for (int i = 0; i < Columns; i++) fold[i] = i % 2 == 0 ? 0f : Mathf.Lerp(0.55f, 1.25f, Seeded.Unit(i, 5780));
    }

    static float Way(int column, float open) => Mathf.Lerp(open, 2f * Mathf.PI - open, (float)column / Across);

    static Vector3 Round(float a) => new(Mathf.Sin(a), 0f, Mathf.Cos(a));

    Vector3 Neck(PersonPose p, int column)
    {
        var about = Quaternion.Slerp(p.whole[PersonBones.UpperChest], p.whole[PersonBones.Neck], 0.35f);
        return p.at[PersonBones.Neck] + about * (Round(Way(column, OpenTop)) * (NeckRound * k) + new Vector3(0f, 0.018f, -0.012f) * k);
    }

    public static float Donned(PersonAct act, float t) => act.hands == HandJob.Dons ? Mathf.Clamp01(t / HandsInRain.DonSeconds(act)) : 1f;

    void Pin(PersonPose p, PersonAct act, float t)
    {
        float on = Donned(act, t), share = PersonTurns.Soft((on - 0.42f) / 0.2f), spread = PersonTurns.Soft((on - 0.08f) / 0.25f);
        for (int i = 0; i <= Across; i++)
        {
            pinned[i] = Neck(p, i);
            if (share >= 1f) continue;
            float u = (float)i / Across, hang = Mathf.Sin(u * Mathf.PI);
            Vector3 left = p.PalmAt(0), right = p.PalmAt(1), between = Vector3.Lerp(right, left, u);
            var held = between + new Vector3(0f, -0.05f, -0.03f) * (hang * k * spread);
            pinned[i] = Vector3.Lerp(held, pinned[i], share);
        }
    }

    void Opens(PersonPose p, PersonAct act)
    {
        var middle = p.at[PersonBones.UpperChest];
        for (int j = 0; j < Down; j++) open[j] = Mathf.Lerp(OpenTop, OpenHem, (float)j / (Down - 1));
        for (int s = 0; s < 2; s++)
        {
            var hand = p.at[PersonBones.Hand(s)] - middle;
            var elbow = p.at[PersonBones.LowerArm(s)] - middle;
            float ahead = Vector3.Dot(hand, Vector3.forward);
            body.Tucks(s, ahead < 0.17f * k && hand.y < 0f);
            if (ahead < 0.17f * k || hand.y > 0.25f * k) continue;
            float way = Mathf.Abs(Mathf.Atan2(Mathf.Lerp(elbow.x, hand.x, 0.35f), Mathf.Max(0.01f, Mathf.Lerp(elbow.z, hand.z, 0.35f)))), by = PersonTurns.Soft((ahead / k - 0.17f) / 0.12f);
            for (int j = 1; j < Down; j++) open[j] = Mathf.Max(open[j], Mathf.Lerp(open[j], Mathf.Clamp(way + 0.1f, open[j], Mathf.Lerp(0.5f, OpenMost, Mathf.Clamp01((j - 1) / 3f))), by));
        }
    }

    void Hung(PersonPose p, PersonAct act, float t)
    {
        Pin(p, act, t);
        Opens(p, act);
        bool held = Donned(act, t) < 0.5f;
        var middle = p.at[PersonBones.Neck];
        for (int i = 0; i <= Across; i++)
        {
            at[I(i, 0)] = pinned[i];
            for (int j = 1; j < Down; j++)
            {
                float round = Mathf.Min(0.2f + 0.16f * j, 0.52f) * k;
                var from = held ? pinned[i] : middle + Round(Way(i, open[j])) * round;
                at[I(i, j)] = held ? from + Vector3.down * (0.05f * j * k) : new Vector3(from.x, Mathf.Max(0.02f, middle.y - long_ * (j - 0.6f)), from.z);
            }
        }
        System.Array.Copy(at, was, at.Length);
    }

    void Pulled(int a, int b, float most, float share, bool firm)
    {
        var d = at[b] - at[a];
        float m = d.magnitude;
        if (m <= most || m < 1e-6f) return;
        var by = d * ((m - most) / m * share);
        if (firm) at[b] -= by;
        else
        {
            at[a] += by * 0.5f;
            at[b] -= by * 0.5f;
        }
    }

    void Pushed(int a, int b, float least)
    {
        var d = at[b] - at[a];
        float m = d.magnitude;
        if (m >= least || m < 1e-6f) return;
        var by = d * ((m - least) / m * 0.25f);
        at[a] += by;
        at[b] -= by;
    }

    void Step(PersonPose p, float dt, float most = 0.05f)
    {
        for (int i = 0; i <= Across; i++) at[I(i, 0)] = was[I(i, 0)] = pinned[i];
        for (int n = Across + 1; n < at.Length; n++)
        {
            var now = at[n];
            at[n] += Vector3.ClampMagnitude((now - was[n]) * Slow, most * k) + Vector3.down * (Falls * dt * dt);
            was[n] = now;
        }
        for (int round = 0; round < Rounds; round++)
        {
            for (int j = 1; j < Down; j++)
                for (int i = 0; i <= Across; i++) Pulled(I(i, j - 1), I(i, j), long_, 1f, j == 1);
            for (int j = 1; j < Down; j++)
                for (int i = 0; i < Across; i++)
                {
                    Pulled(I(i, j), I(i + 1, j), apart[j], 1f, false);
                    Pushed(I(i, j), I(i + 1, j), apart[j] * Closest);
                }
            for (int j = 1; j < Down; j++)
                for (int i = 1; i < Across; i++)
                {
                    var mean = (at[I(i - 1, j)] + at[I(i + 1, j)]) * 0.5f;
                    at[I(i, j)] = Vector3.Lerp(at[I(i, j)], new Vector3(mean.x, at[I(i, j)].y, mean.z), 0.06f);
                }
            for (int n = Across + 1; n < at.Length; n++)
            {
                at[n] = body.Out(at[n], Pad * k);
                if (round >= Rounds - 2) at[n] = body.PastTheArms(at[n], Pad * k);
                if (at[n].y < 0.012f) at[n].y = 0.012f;
            }
        }
        Parts(p);
    }

    void Parts(PersonPose p)
    {
        for (int j = 1; j < Down; j++)
        {
            var middle = Vector3.Lerp(p.at[PersonBones.UpperChest], p.at[PersonBones.Hips], Mathf.Clamp01((j - 1) * 0.5f));
            for (int i = 0; i <= Across; i++)
            {
                int n = I(i, j);
                var d = at[n] - middle;
                float r = new Vector2(d.x, d.z).magnitude, home = Way(i, open[j]);
                if (r < 0.03f * k) continue;
                float off = Mathf.DeltaAngle(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, home * Mathf.Rad2Deg) * Mathf.Deg2Rad;
                float a = home - off * (1f - (i is 0 or Across ? KeepsEdge : KeepsSide));
                at[n] = new Vector3(middle.x + Mathf.Sin(a) * r, at[n].y, middle.z + Mathf.Cos(a) * r);
            }
        }
    }

    public void Lay(PersonPose p, PersonActing acting, PersonAct act, float seconds, int frames, bool loops, float seat, System.Action<int, Vector3[]> kept)
    {
        float every = seconds / (loops ? frames : Mathf.Max(1, frames - 1));
        void Stand(float t)
        {
            acting.Lay(p, act, t, seat);
            body.At(p);
            Pin(p, act, t);
            Opens(p, act);
        }
        Stand(0f);
        Hung(p, act, 0f);
        for (int n = 0; n < (Donned(act, 0f) < 1f ? 6 : Settles); n++) Step(p, 1f / 40f, n < Settles / 2 ? 0.012f : 0.03f);
        int sub = Mathf.Max(1, Mathf.RoundToInt(every * 40f / Steps)) * Steps, first = loops ? -Mathf.Min(frames, Mathf.CeilToInt(0.9f / every)) : 0;
        for (int f = first; f < frames; f++)
        {
            for (int n = 1; n <= sub && f > first; n++)
            {
                Stand(loops ? Mathf.Repeat((f - 1 + (float)n / sub) * every, seconds) : (f - 1 + (float)n / sub) * every);
                Step(p, every / sub);
            }
            if (f >= 0) kept(f, Folded(p));
        }
    }

    readonly Vector3[] folded = new Vector3[Points];

    Vector3 Out(int i, int j)
    {
        Vector3 along = at[I(Mathf.Min(i + 1, Across), j)] - at[I(Mathf.Max(i - 1, 0), j)], down = at[I(i, Mathf.Min(j + 1, Down - 1))] - at[I(i, Mathf.Max(j - 1, 0))];
        return Vector3.Cross(down, along).normalized;
    }

    Vector3[] Folded(PersonPose p)
    {
        for (int j = 0; j < Down; j++)
            for (int i = 0; i < Columns; i++)
            {
                int a = i / 2;
                if (i % 2 == 0)
                {
                    folded[j * Columns + i] = at[I(a, j)];
                    continue;
                }
                Vector3 l = at[I(a, j)], r = at[I(a + 1, j)], n = (Out(a, j) + Out(a + 1, j)).normalized;
                float near = (r - l).magnitude, left = Mathf.Sqrt(Mathf.Max(0f, apart[j] * apart[j] - near * near)) * 0.5f, deep = Mathf.Min(left * fold[i], FoldMost * k * fold[i]) * Mathf.Clamp01(j * 0.5f);
                var middle = (l + r) * 0.5f + n * (0.01f * k + deep);
                folded[j * Columns + i] = j == 0 ? (l + r) * 0.5f + n * (0.006f * k) : body.PastTheArms(body.Out(middle, Pad * k * 0.6f), Pad * k * 0.6f);
            }
        return folded;
    }

    public static int[] Faces(int every) => Faces(Enumerable.Range(0, Down).ToArray(), every);

    public static int[] Faces(int[] rows, int every = 1)
    {
        var all = new List<int>();
        for (int n = 0; n + 1 < rows.Length; n++)
            for (int i = 0; i + every < Columns; i += every)
            {
                int a = rows[n] * Columns + i, b = a + every, d = rows[n + 1] * Columns + i, c = d + every;
                all.AddRange((i / every + n) % 2 == 0 ? new[] { a, c, b, a, d, c } : new[] { a, d, b, b, d, c });
            }
        return all.ToArray();
    }

    public static float Hang(int point) => PersonTurns.Soft(((float)(point / Columns) / (Down - 1) - 0.18f) / 0.82f);
}

public sealed class CloakBody
{
    readonly (int from, int to, float share, float a, float b, float wide)[] rounds;
    readonly (Vector3 a, Vector3 b, float ra, float rb)[] now;
    static readonly int[] arms = { 1, 2, 3, 4, 8, 9, 10, 11 };
    readonly bool[] tucked = new bool[2];
    Vector3 middle, high, low;

    public CloakBody(PersonFrame f, PersonShape s)
    {
        var on = Enumerable.Range(0, s.points.Length).Select(i => Enumerable.Range(i * 4, 4).OrderByDescending(x => s.weights[x]).Select(x => (int)s.bones[x]).First()).ToArray();
        float Thick(int bone, int to, float from, float until, float least, float most, float offX = 0f)
        {
            Vector3 a = f.joints[bone], d = f.joints[to] - a;
            a.x += offX;
            var all = new List<float>();
            for (int i = 0; i < on.Length; i++)
            {
                if (on[i] != bone && !(bone is PersonBones.Hips or PersonBones.Spine or PersonBones.Chest && on[i] is PersonBones.Hips or PersonBones.Spine or PersonBones.Chest or PersonBones.UpperChest)) continue;
                float t = Vector3.Dot(s.points[i] - a, d) / d.sqrMagnitude;
                if (t < from || t > until || offX != 0f && (s.points[i].x - f.joints[bone].x) * offX < 0f) continue;
                all.Add((s.points[i] - a - d * t).magnitude);
            }
            all.Sort();
            return Mathf.Clamp(all.Count == 0 ? least : all[(int)(all.Count * 0.92f)], least, most);
        }
        float k = f.share;
        var made = new List<(int, int, float, float, float, float)>();
        for (int side = 0; side < 2; side++)
        {
            int upper = PersonBones.UpperArm(side), lower = PersonBones.LowerArm(side), hand = PersonBones.Hand(side), thigh = PersonBones.Thigh(side), shin = PersonBones.Shin(side), foot = PersonBones.Foot(side);
            float x = side == 0 ? -1f : 1f, deep = Thick(PersonBones.Hips, PersonBones.UpperChest, 0f, 1f, 0.09f * k, 0.19f * k, x * 0.07f * k);
            made.Add((PersonBones.Hips, PersonBones.UpperChest, 1f, deep, deep, x * 0.07f * k));
            made.Add((PersonBones.UpperChest, upper, 1f, 0.085f * k, Thick(upper, lower, 0f, 0.3f, 0.055f * k, 0.085f * k), 0f));
            made.Add((upper, lower, 1f, Thick(upper, lower, 0f, 0.5f, 0.05f * k, 0.085f * k), Thick(upper, lower, 0.5f, 1f, 0.045f * k, 0.085f * k), 0f));
            made.Add((lower, hand, 1f, Thick(lower, hand, 0f, 0.5f, 0.042f * k, 0.08f * k), Thick(lower, hand, 0.5f, 1f, 0.035f * k, 0.08f * k), 0f));
            made.Add((hand, PersonBones.MiddleFinger(side), 1f, 0.04f * k, 0.035f * k, 0f));
            made.Add((thigh, shin, 1f, Thick(thigh, shin, 0f, 0.4f, 0.09f * k, 0.17f * k), Thick(thigh, shin, 0.5f, 1f, 0.075f * k, 0.17f * k), 0f));
            made.Add((shin, foot, 1f, Thick(shin, foot, 0f, 0.4f, 0.06f * k, 0.16f * k), Thick(shin, foot, 0.4f, 0.9f, 0.05f * k, 0.14f * k), 0f));
        }
        made.Add((PersonBones.Neck, PersonBones.Head, 1f, 0.06f * k, 0.09f * k, 0f));
        rounds = made.ToArray();
        now = new (Vector3, Vector3, float, float)[rounds.Length];
    }

    public void At(PersonPose p)
    {
        (middle, high, low) = (p.at[PersonBones.Chest], p.at[PersonBones.UpperChest], p.at[PersonBones.Hips]);
        for (int i = 0; i < rounds.Length; i++)
        {
            var r = rounds[i];
            Vector3 off = r.wide == 0f ? Vector3.zero : p.whole[PersonBones.Chest] * new Vector3(r.wide, 0f, 0f);
            now[i] = (p.at[r.from] + off, p.at[r.to] + off, r.a, r.b);
        }
    }

    public void Tucks(int side, bool under) => tucked[side] = under;

    public Vector3 PastTheArms(Vector3 q, float pad)
    {
        float down = Mathf.Clamp01((high.y - q.y) / Mathf.Max(0.01f, high.y - low.y));
        var axis = Vector3.Lerp(high, low, down);
        Vector3 from = new(axis.x, q.y, axis.z), way = q - from;
        float far = way.magnitude, most = far;
        if (far < 1e-3f) return q;
        way /= far;
        foreach (int i in arms)
            if (i is 1 or 2 or 8 or 9 || tucked[i / 7]) most = Mathf.Max(most, Leaves(from, way, now[i].a, now[i].b, Mathf.Max(now[i].ra, now[i].rb) + pad));
        return from + way * most;
    }

    static float Leaves(Vector3 from, Vector3 way, Vector3 a, Vector3 b, float r)
    {
        float most = 0f;
        foreach (var end in new[] { a, b })
        {
            var off = from - end;
            float half = Vector3.Dot(off, way), rest = half * half - off.sqrMagnitude + r * r;
            if (rest > 0f) most = Mathf.Max(most, -half + Mathf.Sqrt(rest));
        }
        Vector3 d = b - a, m = from - a;
        float dd = d.sqrMagnitude, md = Vector3.Dot(m, d), nd = Vector3.Dot(way, d), qa = dd - nd * nd, qb = dd * Vector3.Dot(m, way) - nd * md, qc = dd * (m.sqrMagnitude - r * r) - md * md, root = qb * qb - qa * qc;
        if (qa < 1e-6f || root < 0f) return most;
        float t = (-qb + Mathf.Sqrt(root)) / qa, along = md + t * nd;
        return along >= 0f && along <= dd ? Mathf.Max(most, t) : most;
    }

    public Vector3 Out(Vector3 q, float pad)
    {
        for (int i = 0; i < now.Length; i++)
        {
            var (a, b, ra, rb) = now[i];
            Vector3 d = b - a;
            float t = Mathf.Clamp01(Vector3.Dot(q - a, d) / Mathf.Max(1e-6f, d.sqrMagnitude)), r = Mathf.Lerp(ra, rb, t) + pad;
            var from = a + d * t;
            var off = q - from;
            float m = off.sqrMagnitude;
            if (m >= r * r) continue;
            m = Mathf.Sqrt(m);
            var away = m > 1e-4f ? off / m : (q - middle).normalized;
            q = from + away * r;
        }
        return q;
    }
}
