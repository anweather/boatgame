using UnityEngine;

// Two oars: one each, a side each, and stakes to go between. The right hand pulls the boat on, the left one holds water and backs.
public sealed class TwoOars : Challenge
{
    const float Pulls = 0.75f, Rests = 0.4f, Push = 1.9f, Twist = 1.05f;
    static readonly Vector2[] Gates = { new Vector2(0f, 9f), new Vector2(5.5f, 18f), new Vector2(3f, 28f), new Vector2(-4.5f, 36f), new Vector2(-2f, 46f) };
    const float Gap = 2.1f;

    Vector2 at, goes;
    float yaw, spin, bump = -9f;
    int gate;
    readonly float[] stroke = { 9f, 9f }, way = { 1f, 1f };

    public TwoOars()
    {
        for (int i = 0; i < 2; i++) two[i].seated = true;
        Seats();
    }

    public override float Ground(float x, float z) => -3f + 3.6f * Mathf.SmoothStep(0f, 1f, (z - 48f) / 8f) + Hill(x, z, 14f, 62f, 18f, 9f) + Hill(x, z, 22f, 16f, 12f, 7f) + Hill(x, z, -20f, 28f, 13f, 6f);
    public override float Restful(int who) => -0.16f;
    public override float Along => Mathf.Clamp01(at.y / 50f);
    public override float Swell(float x, float z) => 0.05f * Mathf.Sin(clock * 1.3f + x * 0.5f + z * 0.3f);
    protected override bool Holds(int who) => true;

    void Seats()
    {
        Vector3 ahead = new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)), aside = new Vector3(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw)), middle = new Vector3(at.x, 0.05f, at.y);
        two[0].at = middle - aside * 0.36f - ahead * 0.1f;
        two[1].at = middle + aside * 0.36f + ahead * 0.1f;
    }

    protected override void Rules(float dt)
    {
        Vector2 ahead = new Vector2(Mathf.Sin(yaw), Mathf.Cos(yaw));
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            stroke[who] += dt;
            if (stroke[who] > Pulls + Rests && (b.right || b.left))
            {
                stroke[who] = 0f;
                way[who] = b.right ? 1f : -0.8f;
                Heard(Creak);
            }
            if (stroke[who] > Pulls) continue;
            float force = way[who] * Mathf.Sin(stroke[who] / Pulls * Mathf.PI) * Push;
            goes += ahead * (force * dt);
            spin += (who == 0 ? 1f : -1f) * force * Twist * dt;
        }
        spin *= 1f - 1.5f * dt;
        float along = goes.x * ahead.x + goes.y * ahead.y;
        Vector2 slip = goes - ahead * along;
        goes = ahead * (along * (1f - 0.42f * dt)) + slip * (1f - 2.2f * dt);
        at += goes * dt;
        yaw += spin * dt;
        for (int i = 0; i < 2; i++) two[i].yaw += spin * dt;
        for (int g = 0; g < Gates.Length; g++)
            for (int side = -1; side <= 1; side += 2) Strikes(Gates[g] + new Vector2(side * Gap, 0f), 0.35f);
        if (gate < Gates.Length && at.y > Gates[gate].y + 0.5f)
        {
            if (Mathf.Abs(at.x - Gates[gate].x) > Gap) slips++;
            gate++;
        }
        Seats();
        if (at.y > 50.5f) Ends();
        if (Mathf.Abs(at.x) > 12f) goes.x -= Mathf.Sign(at.x) * 2f * dt;
        if (at.y < -4f) goes.y += 2f * dt;
    }

    void Strikes(Vector2 rock, float round)
    {
        Vector2 ahead = new Vector2(Mathf.Sin(yaw), Mathf.Cos(yaw));
        for (int k = -1; k <= 1; k++)
        {
            Vector2 p = at + ahead * (k * 1.2f), d = p - rock;
            float m = d.magnitude, wide = round + (k == 0 ? 0.72f : 0.5f);
            if (m > wide || m < 0.001f) continue;
            Vector2 n = d / m;
            at += n * (wide - m);
            float into = -(goes.x * n.x + goes.y * n.y);
            if (into <= 0f) continue;
            goes += n * into * 1.4f;
            spin += k * 0.35f * (n.x * ahead.y - n.y * ahead.x);
            if (into > 0.5f && clock - bump > 1.5f)
            {
                bump = clock;
                slips++;
                Heard(Thud);
            }
        }
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who];
        Vector2 to = gate < Gates.Length ? Gates[gate] + new Vector2(0f, at.y > Gates[gate].y - 1.5f ? 3f : 0.4f) : new Vector2(0f, 60f), d = to - at;
        float turn = Mathf.Repeat(Mathf.Atan2(d.x, d.y) - yaw + Mathf.PI, Mathf.PI * 2f) - Mathf.PI - spin * (0.75f + f.slow);
        float mine = who == 0 ? turn : -turn;
        bool wrong = f.Wrong((int)(clock / 4f)) && f.Own((int)(clock / 4f)) > 0.5f;
        int wants = mine < -0.5f ? 2 : mine < -0.1f ? 0 : 1;
        if (wrong) wants = 1;
        int does = f.Hears(wants, Tick);
        w.right = does == 1;
        w.left = does == 2;
        Friend.Looks(ref w, b, new Vector3(to.x, 0.4f, to.y));
        if (mine < -0.22f) Says(who, "You pull! You!", 3f);
        else if (mine > 0.45f) Says(who, "Stop! Let me!", 3f);
    }

    protected override void Things(Shown s, int viewer)
    {
        Vector3 ahead = new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)), aside = new Vector3(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw)), middle = new Vector3(at.x, 0.1f + Swell(at.x, at.y), at.y);
        Boat.Draws(s, middle, yaw, 0f, 0.03f * Mathf.Sin(clock * 1.7f), 3.6f);
        for (int who = 0; who < 2; who++)
        {
            float side = who == 0 ? -1f : 1f, t = stroke[who] / Pulls, swing = t < 1f ? Mathf.Lerp(0.75f, -0.75f, t) * Mathf.Sign(way[who]) : Mathf.Lerp(-0.75f, 0.75f, (t - 1f) / 0.55f) * Mathf.Sign(way[who]), high = t < 1f ? -0.35f : 0.3f;
            Vector3 lock0 = middle + aside * (side * 0.66f) + ahead * (side * 0.1f + 0.4f) + new Vector3(0f, 0.36f, 0f), out0 = aside * (side * Mathf.Cos(swing)) + ahead * Mathf.Sin(swing), blade = lock0 + out0 * 1.6f + new Vector3(0f, high - 0.15f, 0f), grip = lock0 - out0 * 0.6f + new Vector3(0f, 0.12f - high * 0.25f, 0f);
            s.Bar(grip, blade, 0.07f, Pale);
            s.Long(Shown.Box, lock0 + (blade - lock0) * 0.75f, blade + (blade - lock0) * 0.1f, 0.16f, who == 0 ? Red : Teal);
            if (t < 1f)
                for (int k = 0; k < 3; k++) s.Balled(new Vector3(blade.x + 0.2f * Mathf.Sin(k * 2f), 0.05f, blade.z + 0.2f * Mathf.Cos(k * 2f)), 0.22f, Foam);
        }
        for (int g = 0; g < Gates.Length; g++)
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 p = new Vector3(Gates[g].x + side * Gap, 0f, Gates[g].y);
                s.Bar(p - new Vector3(0f, 3f, 0f), p + new Vector3(0.1f * side, 1.9f, 0f), 0.3f, Wood);
                s.Bar(p + new Vector3(0.08f * side, 1.45f, 0f), p + new Vector3(0.09f * side, 1.75f, 0f), 0.36f, g == gate ? Straw : Foam);
            }
        for (int i = 0; i < 4; i++) Palm(s, new Vector3(-9f + i * 5f, 0.6f, 58f), i * 1.3f, 0f, false);
    }
}
