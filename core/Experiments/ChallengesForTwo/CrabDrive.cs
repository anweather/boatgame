using UnityEngine;

// The crabs: five of them, and a ring of stones with one way in. They run from whoever is near and creep home to the sea when nobody is; one drives, one stands in the door.
public sealed class CrabDrive : Challenge
{
    public const int Crabs = 5;
    const float Ring0 = 2.3f, Door = 0.62f, Fears = 2.7f, Runs = 3f, Creeps = 0.32f, SeaAt = -11f;
    static readonly Vector3 Pen = new Vector3(0f, 0f, 7f);

    readonly Vector3[] at = new Vector3[Crabs], goes = new Vector3[Crabs];
    readonly float[] pinched = { -9f, -9f };
    int inside, chased = -1;

    public CrabDrive()
    {
        for (int i = 0; i < Crabs; i++) at[i] = new Vector3(-5f + i * 2.6f, 0f, -3.5f + 1.7f * (i % 3));
        Starts(0, -3f, -7f, 0.3f);
        Starts(1, 4f, -6f, -0.3f);
    }

    public override float Ground(float x, float z) => Mathf.Lerp(-2.2f, 0.3f, Mathf.SmoothStep(0f, 1f, (z + 18f) / 10f)) + Hill(x, z, 14f, 22f, 15f, 7f) + Hill(x, z, -14f, 20f, 13f, 5f);

    public static bool InPen(Vector3 p) => (p.x - Pen.x) * (p.x - Pen.x) + (p.z - Pen.z) * (p.z - Pen.z) < (Ring0 - 0.1f) * (Ring0 - 0.1f);

    public override float Along => inside / (float)Crabs;

    Vector3 Fear(Vector3 p)
    {
        Vector3 away = Vector3.zero;
        for (int who = 0; who < 2; who++)
        {
            Vector3 d = p - two[who].at;
            d.y = 0f;
            float m = Mathf.Max(0.1f, d.magnitude), fears = InPen(p) ? 1.6f : Fears;
            if (m < fears) away += d / m * (1.15f - m / fears) * 1.6f;
        }
        return away;
    }

    protected override void Rules(float dt)
    {
        inside = 0;
        for (int i = 0; i < Crabs; i++)
        {
            bool pen = InPen(at[i]);
            Vector3 to = Fear(at[i]);
            if (to.magnitude < 0.05f) to = pen ? new Vector3(-(at[i].x - Pen.x) * 0.1f, 0f, -Creeps * 0.45f) : new Vector3(0.05f * Mathf.Sin(clock + i * 2f), 0f, -Creeps);
            else to = (to.magnitude > 1f ? to.normalized : to) * Runs + new Vector3(Mathf.Sin(clock * 5f + i * 2.2f), 0f, 0f) * 0.5f;
            for (int k = 0; k < Crabs; k++)
            {
                Vector3 d = at[i] - at[k];
                float m = d.magnitude;
                if (k != i && m < 0.55f && m > 0.001f) to += d / m * 1.2f;
            }
            goes[i] += (to - goes[i]) * Mathf.Min(1f, 7f * dt);
            Vector3 now = at[i] + goes[i] * dt, p = now - Pen;
            float r = Mathf.Sqrt(p.x * p.x + p.z * p.z), a = Mathf.Atan2(p.x, -p.z);
            if (Mathf.Abs(r - Ring0) < 0.32f && Mathf.Abs(a) > Door - 0.1f && r > 0.01f)
            {
                float side = pen || (at[i] - Pen).magnitude < Ring0 ? Ring0 - 0.33f : Ring0 + 0.33f;
                now = new Vector3(Pen.x + p.x / r * side, 0f, Pen.z + p.z / r * side);
            }
            if (now.z < SeaAt)
            {
                now = new Vector3(Mathf.Clamp(-now.x, -7f, 7f), 0f, SeaAt + 2.5f);
                goes[i] = new Vector3(0f, 0f, 3f);
                slips++;
                Heard(Splash);
            }
            now.x = Mathf.Clamp(now.x, -11f, 11f);
            if (now.z > 13f) now.z = 13f;
            now.y = Ground(now.x, now.z) + 0.12f;
            at[i] = now;
            if (InPen(now)) inside++;
            for (int who = 0; who < 2; who++)
            {
                Body b = two[who];
                if ((!b.leftNow && !b.rightNow) || clock - pinched[who] < 1f || (b.at - now).magnitude > 1.3f) continue;
                pinched[who] = clock;
                b.goes.y = 4f;
                b.stands = false;
                Heard(Yelp);
                slips++;
                Says(who, "Ow!", 0.5f);
            }
        }
        for (int who = 0; who < 2; who++)
        {
            Vector3 p = two[who].at - Pen;
            float r = Mathf.Sqrt(p.x * p.x + p.z * p.z), a = Mathf.Atan2(p.x, -p.z);
            if (Mathf.Abs(r - Ring0) > 0.5f || Mathf.Abs(a) < Door - 0.12f || r < 0.01f || two[who].at.y > 1f) continue;
            float side = r < Ring0 ? Ring0 - 0.5f : Ring0 + 0.5f;
            two[who].at = new Vector3(Pen.x + p.x / r * side, two[who].at.y, Pen.z + p.z / r * side);
        }
        if (inside == Crabs) Ends();
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        int far = -1;
        float most = -1f;
        for (int i = 0; i < Crabs; i++)
        {
            if (InPen(at[i])) continue;
            float d = (at[i] - Pen).magnitude + (i == chased ? 1.5f : 0f) - at[i].z * 0.3f;
            if (d > most)
            {
                most = d;
                far = i;
            }
        }
        if (far < 0) return;
        float mine = (b.at - at[far]).magnitude, theirs = (other.at - at[far]).magnitude;
        bool drives = inside == 0 || (who == 0 ? mine <= theirs + 0.5f : mine < theirs - 0.5f);
        if (drives && who == 0) chased = far;
        Vector3 door = new Vector3(0f, 0f, Pen.z - Ring0), way = (at[far].z > door.z - 0.6f ? new Vector3(Mathf.Clamp(at[far].x * 0.8f, -4f, 4f), 0f, door.z - 2.5f) : door + new Vector3(0f, 0f, 0.8f)) - at[far];
        way.y = 0f;
        way = way.normalized;
        if (!drives)
        {
            float near = (at[far] - door).magnitude;
            Vector3 post = near < 3.6f ? door + new Vector3(at[far].x > 0f ? -2.2f : 2.2f, 0f, -0.9f) : door + new Vector3(at[far].x > 0f ? -0.35f : 0.35f, 0f, -0.35f);
            Friend.Goes(ref w, b, post, 0.15f, 0.9f);
            Friend.Looks(ref w, b, at[far]);
            if (near < 3.6f) Says(who, "Bring it here!", 5f);
            return;
        }
        float aside = inside == 0 ? (who == 0 ? -0.9f : 0.9f) : 0f, back = f.Wrong((int)(clock / 5f)) ? 0.6f : 1.7f;
        Vector3 across = new Vector3(way.z, 0f, -way.x), behind = at[far] - way * back + across * aside, d0 = b.at - at[far];
        d0.y = 0f;
        if (Vector3.Dot(d0, way) > -0.4f && d0.magnitude < 4.5f)
        {
            float side = Vector3.Dot(d0, across) > 0f ? 1f : -1f;
            behind = at[far] + across * (side * 3.1f) - way * 1.4f;
        }
        if (InPen(b.at)) behind = door + new Vector3(0f, 0f, Mathf.Abs(b.at.x) < 0.5f ? -1.5f : 0.7f);
        else if (behind.z > door.z && Mathf.Abs(behind.x) < Ring0 + 0.8f && Mathf.Abs(b.at.x) < Ring0 + 0.9f && b.at.z < Pen.z + Ring0) behind = new Vector3((at[far].x > 0f ? 1f : -1f) * (Ring0 + 1.6f), 0f, Mathf.Min(b.at.z + 1f, Pen.z + Ring0 + 1f));
        Friend.Goes(ref w, b, behind, 0.1f, 0.95f);
        Friend.Looks(ref w, b, at[far]);
        if (inside > 0 && mine < 2.5f) Says(who, "Mind the door!", 6f);
    }

    protected override void Things(Shown s, int viewer)
    {
        for (int i = 0; i < Crabs; i++)
        {
            Vector3 p = at[i], ahead = goes[i].magnitude > 0.1f ? new Vector3(goes[i].z, 0f, -goes[i].x).normalized : new Vector3(0f, 0f, 1f), aside = new Vector3(ahead.z, 0f, -ahead.x);
            float yaw = Mathf.Atan2(ahead.x, ahead.z), legs = Mathf.Sin(clock * 24f) * Mathf.Min(1f, goes[i].magnitude) * 0.06f;
            Color shell = new Color(0.9f, 0.36f + 0.04f * i, 0.16f);
            s.Turned(Shown.Ball, p + new Vector3(0f, 0.08f, 0f), new Vector3(0.5f, 0.24f, 0.36f), yaw, 0f, 0f, shell);
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = -1; k <= 1; k++) s.Bar(p + aside * (0.18f * side) + ahead * (0.1f * k), p + aside * (0.4f * side) + ahead * (0.16f * k + legs * side * (k == 0 ? -1f : 1f)) - new Vector3(0f, 0.1f, 0f), 0.05f, shell);
                s.Balled(p + aside * (0.3f * side) + ahead * 0.24f + new Vector3(0f, 0.12f, 0f), 0.17f, shell);
                s.Bar(p + aside * (0.08f * side) + ahead * 0.13f + new Vector3(0f, 0.15f, 0f), p + aside * (0.1f * side) + ahead * 0.17f + new Vector3(0f, 0.31f, 0f), 0.03f, shell);
                s.Balled(p + aside * (0.1f * side) + ahead * 0.17f + new Vector3(0f, 0.32f, 0f), 0.08f, Dark);
            }
        }
        for (int i = 0; i < 26; i++)
        {
            float a = i / 26f * 2f * Mathf.PI - Mathf.PI + 0.12f;
            if (Mathf.Abs(a) < Door) continue;
            s.Turned(Shown.Ball, Pen + new Vector3(Mathf.Sin(a) * Ring0, 0.42f, -Mathf.Cos(a) * Ring0), new Vector3(0.62f, 0.55f + 0.2f * (i % 3), 0.5f), a, 0f, 0f, Rock);
        }
        s.Bar(new Vector3(-3.2f, 0f, 9.6f), new Vector3(-3.2f, 2.4f, 9.6f), 0.12f, Wood);
        s.Turned(Shown.Post, new Vector3(-3.2f, 2.2f, 9.3f), new Vector3(0.8f, 0.6f, 0.8f), 0f, 0f, 0f, Hemp);
        Palm(s, new Vector3(5.5f, 0.3f, 9f), 1f, 0f, true);
        Palm(s, new Vector3(-7f, 0.3f, 7f), 5f, 0f, true);
    }
}
