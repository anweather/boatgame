using UnityEngine;

// The loose barrel: a raft in a swell, a barrel nobody tied, and nothing to hold it but where the two of them stand.
public sealed class LooseBarrel : Challenge
{
    const float HalfX = 2.5f, HalfZ = 2.9f, Deck = 0.35f, Round = 0.36f, Way0 = 52f, Pace0 = 1.05f;

    Vector2 barrel = new Vector2(0.3f, 0.2f), rolls;
    float tipX, tipZ, gone, turned, floats = -1f, best;
    Vector2 water;

    public LooseBarrel()
    {
        Starts(0, -1f, 0f, 1.2f);
        Starts(1, 1f, 0f, -1.2f);
        for (int i = 0; i < 2; i++) two[i].at.y = Deck;
    }

    public override float Ground(float x, float z) => -4f;
    public override float Drift => gone;
    public override float Restful(int who) => -0.35f;

    public override float Swell(float x, float z)
    {
        float off = Mathf.Sqrt(x * x + z * z), near = Mathf.SmoothStep(0f, 1f, (off - 3f) / 9f);
        return -0.12f - x * tipX * 0.4f * (1f - near) - z * tipZ * 0.4f * (1f - near) + near * (0.34f * Mathf.Sin(clock * 0.9f + x * 0.22f) + 0.3f * Mathf.Sin(clock * 0.67f + (z + gone) * 0.2f));
    }
    public override float Along => gone / Way0;

    protected override float Floor(int who, Vector3 at) => Mathf.Abs(at.x) < HalfX && Mathf.Abs(at.z) < HalfZ ? Deck - at.x * tipX - at.z * tipZ : float.NegativeInfinity;

    protected override void Rules(float dt)
    {
        float grow = Mathf.Clamp01(clock / 14f), wantX = grow * (0.085f * Mathf.Sin(clock * 0.83f) + 0.05f * Mathf.Sin(clock * 0.37f + 1f)), wantZ = grow * (0.07f * Mathf.Sin(clock * 0.61f + 2f) + 0.045f * Mathf.Sin(clock * 1.1f));
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            if (!b.stands || b.at.y < -0.5f) continue;
            wantX += b.at.x * 0.05f;
            wantZ += b.at.z * 0.042f;
        }
        if (floats < 0f)
        {
            wantX += barrel.x * 0.012f;
            wantZ += barrel.y * 0.01f;
        }
        tipX += (wantX - tipX) * 2.4f * dt;
        tipZ += (wantZ - tipZ) * 2.4f * dt;
        bool both = two[0].at.y > -0.4f && two[1].at.y > -0.4f;
        if (floats < 0f)
        {
            rolls.x += tipX * 5f * dt;
            rolls.y += tipZ * 5f * dt;
            rolls *= 1f - 0.45f * dt;
            barrel += rolls * dt;
            turned += rolls.magnitude * dt / Round;
            for (int who = 0; who < 2; who++)
            {
                Body b = two[who];
                Vector2 d = barrel - new Vector2(b.at.x, b.at.z);
                float m = d.magnitude;
                if (m > Round + Body.Wide || m < 0.001f || b.at.y > Deck + 0.9f || b.at.y < -0.4f) continue;
                Vector2 way = d / m;
                float into = -(rolls.x * way.x + rolls.y * way.y) + b.goes.x * way.x + b.goes.z * way.y;
                barrel = new Vector2(b.at.x, b.at.z) + way * (Round + Body.Wide);
                if (-(rolls.x * way.x + rolls.y * way.y) > 1.15f && b.Able)
                {
                    b.Falls(0.9f);
                    b.goes -= new Vector3(way.x, 0f, way.y) * 2.5f;
                    Heard(Yelp);
                }
                if (into > 0f) rolls += way * into * 0.75f;
            }
            if (both) gone += Pace0 * dt;
            if (Mathf.Abs(barrel.x) > HalfX || Mathf.Abs(barrel.y) > HalfZ)
            {
                floats = clock;
                water = new Vector2(Mathf.Clamp(barrel.x * 1.25f, -3.1f, 3.1f), Mathf.Clamp(barrel.y * 1.25f, -3.5f, 3.5f));
                slips++;
                Heard(Splash);
            }
        }
        else
        {
            int lifts = 0;
            for (int who = 0; who < 2; who++)
                if (two[who].left && two[who].right && two[who].at.y > -0.4f && (new Vector2(two[who].at.x, two[who].at.z) - water).magnitude < 2.1f) lifts++;
            if (lifts == 2)
            {
                floats = -1f;
                barrel = new Vector2(Mathf.Clamp(water.x, -1.2f, 1.2f), Mathf.Clamp(water.y, -1.4f, 1.4f));
                rolls = Vector2.zero;
                tipX = tipZ = 0f;
                Heard(Thud);
            }
        }
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            if (!b.swims || (!b.leftNow && !b.rightNow) || Mathf.Abs(b.at.x) > HalfX + 1.2f || Mathf.Abs(b.at.z) > HalfZ + 1.2f) continue;
            b.at = new Vector3(Mathf.Clamp(b.at.x, -HalfX + 0.4f, HalfX - 0.4f), Deck + 0.4f, Mathf.Clamp(b.at.z, -HalfZ + 0.4f, HalfZ - 0.4f));
            b.goes = Vector3.zero;
            b.swims = false;
        }
        best = Mathf.Max(best, gone);
        if (gone > Way0) Ends();
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who];
        if (b.swims)
        {
            Friend.Walks(ref w, b, Vector3.zero, 0.3f);
            w.right = Mathf.Repeat(clock, 0.5f) < 0.2f;
            return;
        }
        if (floats >= 0f)
        {
            Vector3 side = new Vector3(Mathf.Clamp(water.x, -HalfX + 0.5f, HalfX - 0.5f), 0f, Mathf.Clamp(water.y, -HalfZ + 0.5f, HalfZ - 0.5f));
            bool alongX = Mathf.Abs(water.x) > Mathf.Abs(water.y);
            side += new Vector3(alongX ? 0f : who == 0 ? -0.4f : 0.4f, 0f, alongX ? (who == 0 ? -0.4f : 0.4f) : 0f);
            bool there = Friend.Goes(ref w, b, side, 0.35f);
            Friend.Looks(ref w, b, new Vector3(water.x, 0f, water.y));
            w.left = w.right = there;
            if (there) Says(who, "Lift!", 2f);
            return;
        }
        Vector2 soon = barrel + rolls * (0.9f + f.slow);
        float share = f.Wrong((int)(clock / 3f)) ? -0.4f : 1f;
        Vector3 to = new Vector3(Mathf.Clamp(-soon.x * 1.7f * share, -1.9f, 1.9f), 0f, Mathf.Clamp(-soon.y * 1.7f * share, -2.2f, 2.2f));
        Vector2 across = new Vector2(-to.z, to.x);
        if (across.magnitude > 0.1f)
        {
            across = across / across.magnitude * (who == 0 ? 0.45f : -0.45f);
            to += new Vector3(across.x, 0f, across.y);
        }
        Vector2 mine = new Vector2(b.at.x, b.at.z), d = mine - barrel;
        if (d.magnitude < 1.15f)
        {
            Vector2 round = new Vector2(-d.y, d.x) / Mathf.Max(0.1f, d.magnitude);
            if (round.x * (to.x - mine.x) + round.y * (to.z - mine.y) < 0f) round = -round;
            to = b.at + new Vector3(round.x + d.x * 0.7f, 0f, round.y + d.y * 0.7f);
        }
        Friend.Goes(ref w, b, to, 0.15f, 0.8f);
        Friend.Looks(ref w, b, new Vector3(barrel.x, Deck + 0.3f, barrel.y));
        if (soon.magnitude > 1.7f) Says(who, soon.x > Mathf.Abs(soon.y) ? "Left! Go left!" : soon.x < -Mathf.Abs(soon.y) ? "Right! Go right!" : soon.y > 0f ? "Back! Go back!" : "Forward!", 2f);
    }

    protected override void Things(Shown s, int viewer)
    {
        Vector3 x = new Vector3(1f, -tipX, 0f), z = new Vector3(0f, -tipZ, 1f), up = Vector3.Cross(z, x).normalized;
        for (int i = 0; i < 9; i++) s.Puts(Shown.Post, x * (-HalfX + 0.28f + i * 0.555f) + new Vector3(0f, Deck - 0.24f, 0f), x * 0.5f, z * (HalfZ * 2f + 0.3f * (i % 2)), up * 0.5f, i % 2 == 0 ? Wood : Pale);
        for (int i = -1; i <= 1; i += 2) s.Puts(Shown.Box, z * (i * 2.2f) + new Vector3(0f, Deck - 0.02f, 0f), x * (HalfX * 2f), up * 0.08f, z * 0.22f, Pale);
        Vector3 at = floats < 0f ? new Vector3(barrel.x, Deck + Round - barrel.x * tipX - barrel.y * tipZ, barrel.y) : new Vector3(water.x, Swell(water.x, water.y) - 0.05f, water.y);
        Vector3 roll = rolls.magnitude > 0.05f ? new Vector3(rolls.x, 0f, rolls.y).normalized : new Vector3(0f, 0f, 1f), axis = new Vector3(roll.z, 0f, -roll.x);
        Vector3 a = roll * Mathf.Cos(turned) - new Vector3(0f, Mathf.Sin(turned), 0f), b = Vector3.Cross(a, axis);
        s.Puts(Shown.Post, at, a * (Round * 2f), axis * 0.95f, b * (Round * 2f), Wood);
        for (int i = -1; i <= 1; i += 2) s.Puts(Shown.Post, at + axis * (0.28f * i), a * (Round * 2.1f), axis * 0.07f, b * (Round * 2.1f), Dark);
        s.Puts(Shown.Box, at + a * Round, a * 0.05f, axis * 0.5f, b * 0.16f, Straw);
        float land = Way0 - gone + 9f;
        s.Turned(Shown.Ball, new Vector3(0f, -3f, land + 22f), new Vector3(70f, 9f, 40f), 0f, 0f, 0f, Sand);
        s.Turned(Shown.Ball, new Vector3(9f, -2f, land + 34f), new Vector3(40f, 22f, 26f), 0.4f, 0f, 0f, Leaf);
        for (int i = 0; i < 5; i++) Palm(s, new Vector3(-14f + i * 6.5f, 0.6f, land + 9f + 2f * (i % 2)), i, 0f, false);
    }
}
