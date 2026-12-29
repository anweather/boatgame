using UnityEngine;

// The sea lion: it sleeps on your oar. It minds whoever is loudest and comes for them; while it does, the other is behind it.
public sealed class SeaLion : Challenge
{
    const float Fast = 2.95f, Leash = 9f, Under0 = 2.3f, Sees = 11f, Big = 1.35f;
    static readonly Vector3 Bed = new Vector3(0f, 0f, 6f), Raft = new Vector3(0f, 0f, -9.5f);

    Vector3 lion = Bed;
    readonly Vector3[] oars = { new Vector3(0.3f, 0f, 6f), new Vector3(-0.4f, 0f, 6.6f) };
    int now;
    float yaw = Mathf.PI, awake, barks;
    readonly float[] minds = new float[2];
    int after = -1, with = -1;
    float[] shoved = { -9f, -9f };

    public SeaLion()
    {
        Block(-4.6f, -3f, -1f, 1.1f, 1.2f, 2.8f, Rock);
        Block(3.1f, 4.8f, -1f, 1f, 0.6f, 2f, Rock);
        Block(-7f, -5.4f, -1f, 1.4f, 7f, 9f, Rock);
        Block(5.8f, 7.4f, -1f, 1.2f, 7.4f, 9f, Rock);
        Starts(0, -1.5f, -7f, 0f);
        Starts(1, 1.5f, -7f, 0f);
    }

    public override float Ground(float x, float z) => Mathf.Lerp(-2.4f, 0.3f, Mathf.SmoothStep(0f, 1f, (z + 19f) / 11f)) + 5f * Mathf.SmoothStep(0f, 1f, (z - 14f) / 9f) + Hill(x, z, 17f, 6f, 9f, 6f) + Hill(x, z, -17f, 6f, 9f, 6f);

    public override float Along => 0.5f * now + 0.5f * Mathf.Clamp01(1f - (oars[Mathf.Min(1, now)] - Raft).magnitude / 15.7f);

    protected override void Rules(float dt)
    {
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            Vector3 d = b.at - lion;
            d.y = 0f;
            float far = d.magnitude, speed = Mathf.Sqrt(b.goes.x * b.goes.x + b.goes.z * b.goes.z), loud = (b.Sign == 3 ? 3f : b.Sign > 0 ? 1.2f : 0f) + (b.stands ? 0f : 1.4f) + (speed > 2.2f ? 1f : 0f) + (with == who ? 0.7f : 0f);
            float hear = far < Sees && b.Able ? loud * (1.3f - far / Sees) + (far < 1.9f ? 0.8f : 0f) : 0f;
            minds[who] = Mathf.Clamp(minds[who] + (hear * 1.3f - 0.55f) * dt, 0f, 3f);
        }
        int most = minds[0] >= minds[1] ? 0 : 1;
        if (after < 0 || minds[after] < 0.25f || minds[most] > minds[after] + 0.7f) after = minds[most] > 0.8f ? most : -1;
        Vector3 to = after >= 0 ? two[after].at : Bed;
        to.y = 0f;
        Vector3 leash = to - Bed;
        if (leash.magnitude > Leash) to = Bed + leash.normalized * Leash;
        Vector3 way = to - lion;
        way.y = 0f;
        awake = Mathf.MoveTowards(awake, after >= 0 || way.magnitude > 0.6f ? 1f : 0f, dt * 1.6f);
        if (awake > 0.9f && way.magnitude > 0.25f)
        {
            yaw += Mathf.Clamp(Mathf.Repeat(Mathf.Atan2(way.x, way.z) - yaw + Mathf.PI, 2f * Mathf.PI) - Mathf.PI, -2.6f * dt, 2.6f * dt);
            float facing = Mathf.Max(0f, Vector3.Dot(way.normalized, new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw))));
            lion += new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)) * (Mathf.Min(way.magnitude * 3f, after >= 0 ? Fast : 1.5f) * facing * dt);
        }
        barks -= dt;
        if (after >= 0 && barks < 0f)
        {
            barks = 1.1f;
            Heard(Bark);
        }
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            Vector3 d = b.at - lion;
            d.y = 0f;
            if (d.magnitude < 1.4f && b.Able && b.at.y < lion.y + 0.9f && clock - shoved[who] > 1.5f)
            {
                if (awake < 0.5f)
                {
                    minds[who] = 3f;
                    continue;
                }
                shoved[who] = clock;
                b.goes = d.normalized * 6.5f + new Vector3(0f, 4f, 0f);
                b.stands = false;
                b.Falls(1.5f);
                minds[0] = minds[1] = 0f;
                slips++;
                Heard(Yelp);
                if (with == who) with = -1;
            }
            if (with == who)
            {
                b.leftTook = b.rightTook = true;
                b.pace = 0.8f;
                oars[now] = b.at + b.Ahead * 0.3f + new Vector3(0f, 1f, 0f);
                if ((b.at - Raft).magnitude < 2f)
                {
                    with = -1;
                    b.leftTook = b.rightTook = false;
                    oars[now] = Raft + new Vector3(0.6f - 0.4f * now, 0.55f, 0f);
                    now++;
                    Heard(Thud);
                    if (now < 2) continue;
                    now = 1;
                    Ends();
                    return;
                }
                else if (b.leftNow || b.rightNow)
                {
                    with = -1;
                    b.leftTook = b.rightTook = false;
                }
                continue;
            }
            b.pace = 1f;
            if (with < 0 && !done && (b.leftNow || b.rightNow) && b.Reaches(oars[now], 1.9f) && (lion - oars[now]).magnitude > Under0)
            {
                with = who;
                minds[who] = Mathf.Max(minds[who], 1f);
                Heard(Click);
            }
        }
        lion.y = Ground(lion.x, lion.z);
        if (with < 0 && !done) oars[now].y = Mathf.MoveTowards(oars[now].y, Ground(oars[now].x, oars[now].z) + 0.1f, 4f * dt);
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        Vector3 d = b.at - lion, oar = oars[now];
        d.y = 0f;
        if (with == who)
        {
            Friend.Walks(ref w, b, Raft + new Vector3(0f, 0f, 1f), 0.2f);
            w.left = w.right = false;
            if (after == who) Says(who, "It is behind me!", 3f);
            return;
        }
        bool lures = after == who || (after < 0 && who == now) || with == 1 - who ;
        if (lures)
        {
            Vector3 side = new Vector3(b.at.x < 0f ? -7f : 7f, 0f, oar.z > 1.5f ? -1.5f : 8f);
            if (with == 1 - who) side = lion + (other.at - lion).normalized * 3.2f;
            float far = d.magnitude;
            if (after == who)
            {
                bool slow = f.Wrong((int)(clock / 5f));
                if (far < (slow ? 1.5f : 3f)) Friend.Walks(ref w, b, (b.at - side).magnitude < 1f ? b.at + d.normalized * 3f : side, 0.4f);
                else if ((lion - oar).magnitude < Under0 + 1f) Friend.Walks(ref w, b, far > 5.5f ? lion : side, 0.4f);
                else
                {
                    Friend.Looks(ref w, b, lion);
                    w.left = w.right = true;
                }
                Says(who, "Over here! Ha ha!", 4f);
                return;
            }
            Vector3 call = lion + new Vector3(who == 0 ? -3f : 3f, 0f, -4.2f);
            if (with == 1 - who) call = side;
            if (Friend.Walks(ref w, b, call, 0.5f)) Friend.Looks(ref w, b, lion);
            w.left = w.right = far < 6.5f;
            return;
        }
        float room = (lion - oar).magnitude;
        int clear = f.Hears(room > Under0 + 0.6f ? 1 : 0, Tick);
        Vector3 wait = new Vector3(who == 0 ? -5f : 5f, 0f, oar.z - 1.5f + 1f);
        if (clear == 0 && !(f.Wrong(5) && clock < 12f))
        {
            Friend.Walks(ref w, b, wait, 0.4f, 0.55f);
            if (after < 0) Says(1 - who == 0 ? who : who, "You wake it.", 9f);
            return;
        }
        Friend.Walks(ref w, b, oar, 0.7f, 0.62f);
        Friend.Looks(ref w, b, oar);
        w.right = b.Reaches(oar, 1.7f) && Mathf.Repeat(clock, 0.4f) < 0.2f;
    }

    protected override void Things(Shown s, int viewer)
    {
        Color hide = new Color(0.36f, 0.26f, 0.2f), chest = new Color(0.47f, 0.35f, 0.26f);
        Vector3 ahead = new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)), aside = new Vector3(ahead.z, 0f, -ahead.x), at = lion;
        float hop = awake > 0.9f ? Mathf.Abs(Mathf.Sin(clock * 7f)) * 0.14f : 0.03f * Mathf.Sin(clock * 1.6f), rear = awake * 0.75f;
        int balls = s.many[Shown.Ball], bars = s.many[Shown.Post];
        s.Turned(Shown.Ball, at + new Vector3(0f, 0.42f + hop, 0f) - ahead * 0.35f, new Vector3(1.1f, 0.85f, 1.9f), yaw, 0f, 0f, hide);
        Vector3 neck = at + ahead * 0.5f + new Vector3(0f, 0.55f + rear * 0.55f + hop, 0f), head = at + ahead * (1.15f - rear * 0.35f) + new Vector3(0f, 0.32f + rear * 1.25f + hop, 0f);
        s.Long(Shown.Ball, neck - ahead * 0.5f - new Vector3(0f, 0.4f, 0f), head + new Vector3(0f, 0.1f, 0f), 0.8f, chest);
        s.Turned(Shown.Ball, head, new Vector3(0.5f, 0.46f, 0.62f), yaw, 0f, 0f, hide);
        s.Turned(Shown.Ball, head + ahead * 0.3f - new Vector3(0f, 0.05f, 0f), new Vector3(0.3f, 0.24f, 0.26f), yaw, 0f, 0f, chest);
        s.Balled(head + ahead * 0.43f, 0.09f, Dark);
        float eye = awake > 0.3f ? 0.1f : 0.03f;
        for (int side = -1; side <= 1; side += 2)
        {
            s.Turned(Shown.Ball, head + ahead * 0.2f + aside * (0.17f * side) + new Vector3(0f, 0.1f, 0f), new Vector3(0.1f, eye, 0.1f), yaw, 0f, 0f, Dark);
            for (int k = 0; k < 2; k++) s.Bar(head + ahead * 0.36f + aside * (0.08f * side) - new Vector3(0f, 0.06f, 0f), head + ahead * 0.42f + aside * (0.42f * side) - new Vector3(0f, 0.1f + 0.1f * k, 0f), 0.02f, Foam);
            s.Turned(Shown.Ball, at + ahead * 0.35f + aside * (0.62f * side) + new Vector3(0f, 0.12f + hop, 0f), new Vector3(0.75f, 0.14f, 0.4f), yaw + 0.5f * side, 0f, 0f, hide);
        }
        s.Turned(Shown.Ball, at - ahead * 1.4f + new Vector3(0f, 0.18f, 0f), new Vector3(0.9f, 0.16f, 0.55f), yaw, 0f, 0f, hide);
        s.Grows(Shown.Ball, balls, at, Big);
        s.Grows(Shown.Post, bars, at, Big);
        for (int i = 0; i < 2; i++)
        {
            Vector3 along = with >= 0 && i == now ? two[with].Aside : i < now || done ? new Vector3(0f, 0f, 1f) : new Vector3(0.94f, 0f, 0.34f - 0.7f * i), oar = oars[i];
            s.Bar(oar - along * 1.5f, oar + along * 1.2f, 0.08f, Straw);
            s.Long(Shown.Box, oar + along * 1.1f, oar + along * 1.75f, 0.24f, Straw);
        }
        for (int i = 0; i < 6; i++) s.Bar(Raft + new Vector3(-1.4f + i * 0.55f, 0.15f, -1.6f), Raft + new Vector3(-1.4f + i * 0.55f, 0.15f, 1.6f), 0.5f, i % 2 == 0 ? Wood : Pale);
        s.Bar(Raft + new Vector3(0f, 0.2f, 0f), Raft + new Vector3(0f, 3.4f, 0f), 0.14f, Wood);
        s.Puts(Shown.Box, Raft + new Vector3(0.6f, 2.6f, 0f), new Vector3(1.1f, 0.2f * Mathf.Sin(clock * 2f), 0f), new Vector3(0f, 0.8f, 0f), new Vector3(0f, 0f, 0.04f), Red);
    }
}
