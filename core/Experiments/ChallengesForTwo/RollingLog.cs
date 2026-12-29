using UnityEngine;

// The rolling log: a wreck's mast afloat, and the way over the lagoon is on top of it. Both walk, it turns, and it only stays under you while you both walk the same.
public sealed class RollingLog : Challenge
{
    public const float Parts = 3.1f, Settles = 0.9f, Most = 2f, Turns = 3.2f, Runaway = 1.35f;
    const float Half = 2.6f, Round = 0.42f, Top = 0.38f, From = -11f, To = 13f;

    float z = From, spin, turned;
    readonly float[] lean = new float[2], step = new float[2], wants = new float[2];
    readonly bool[] on = new bool[2];
    readonly float[] fell = { -9f, -9f };

    public RollingLog()
    {
        Starts(0, -1.2f, From - 3.4f, 0f);
        Starts(1, 1.2f, From - 3.4f, 0f);
    }

    public override float Ground(float x, float at) => -2.6f + 2.9f * (1f - Mathf.SmoothStep(0f, 1f, (at + 13.6f) / 1.8f)) + 3.2f * Mathf.SmoothStep(0f, 1f, (at - 12.6f) / 2f) + Hill(x, at, 14f, 24f, 14f, 8f) + Hill(x, at, -16f, 20f, 11f, 5f);
    public override float Restful(int who) => -0.62f;
    public override float Along => Mathf.Clamp01((z - From) / (To - From));
    protected override bool Holds(int who) => on[who];
    public bool On(int who) => on[who];
    public float Lean(int who) => lean[who];

    protected override void Rules(float dt)
    {
        float sum = 0f;
        int many = 0;
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            if (!on[who])
            {
                bool near = Mathf.Abs(b.at.z - z) < 0.95f && Mathf.Abs(b.at.x) < Half;
                if (clock - fell[who] > 0.8f && near && (b.swims || b.at.y > Top - 0.3f && b.goes.y <= 0.5f && b.at.y < Top + 0.5f))
                {
                    on[who] = true;
                    lean[who] = step[who] = 0f;
                    b.goes = Vector3.zero;
                    b.swims = false;
                    Heard(Thud);
                }
                continue;
            }
            step[who] = Mathf.MoveTowards(step[who], wants[who] * Most, 3.8f * dt);
            sum += step[who];
            many++;
        }
        float want = many > 0 ? sum / many : 0f;
        spin += (want - spin) * Mathf.Min(1f, Turns * (many == 2 ? 1f : 1.6f) * dt);
        turned += spin * dt / Round;
        if (many == 2) z += spin * 0.55f * dt;
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            if (!on[who]) continue;
            float over = Mathf.Max(0f, Mathf.Abs(spin) - Runaway) * Mathf.Sign(spin), sea = 0.22f * Mathf.Sin(clock * 0.9f) * Mathf.Sin(clock * 0.31f);
            lean[who] += ((step[who] - want) * Parts + (step[who] - spin) * 0.35f + over * 2.4f + sea - lean[who] * Settles) * dt;
            if (many == 1) lean[who] += lean[who] * 1.2f * dt;
            b.at = new Vector3(Mathf.Clamp(b.at.x, -Half + 0.4f, Half - 0.4f), Top, z + lean[who] * 0.35f);
            b.stands = false;
            b.stride += Mathf.Abs(step[who]) * dt;
            b.goes = new Vector3(0f, 0f, step[who]);
            if (Mathf.Abs(lean[who]) < 1f) continue;
            on[who] = false;
            fell[who] = clock;
            b.at.z += Mathf.Sign(lean[who]) * 0.7f;
            b.goes = new Vector3(0f, 2.6f, Mathf.Sign(lean[who]) * 2.4f);
            slips++;
            Heard(Yelp);
        }
        if (z > To - 1.2f && many == 2)
        {
            for (int who = 0; who < 2; who++)
            {
                on[who] = false;
                fell[who] = clock + 99f;
                two[who].goes = new Vector3(0f, 3.4f, 4.4f);
            }
            Ends();
        }
    }

    public void Pushes(int who, Wish w) => wants[who] = Mathf.Clamp(w.ahead * Mathf.Cos(two[who].yaw) - w.aside * Mathf.Sin(two[who].yaw), -1f, 1f);

    protected override void Feels(int who, Wish w) => Pushes(who, w);

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        float x = who == 0 ? -1.2f : 1.2f;
        if (!on[who])
        {
            Friend.Walks(ref w, b, new Vector3(x, 0f, z), 0.2f);
            w.jump = b.stands && Mathf.Abs(b.at.z - z) < 2.6f;
            return;
        }
        w.turn = Friend.Turn(b.yaw, 0f);
        int seen = f.Hears(on[1 - who] ? 1 : 0, Tick);
        int beat = (int)(clock / 2.5f);
        float drive = seen == 1 && on[1 - who] ? 0.62f + (f.Wrong(beat) ? 0.3f : 0f) - (f.Wrong(beat + 50) ? 0.5f : 0f) : 0f;
        if (seen == 1 && who == 1 && clock - fell[0] < 1f) drive = 0f;
        w.ahead = drive == 0f ? 0f : Mathf.Clamp(drive + (step[1 - who] - step[who]) * (0.5f - f.slow * 0.6f) - lean[who] * 0.5f, -1f, 1f);
        if (drive > 0f && who == 0 && Mathf.Repeat(clock, 1.2f) < 0.1f) Says(who, Mathf.Repeat(clock, 2.4f) < 1.2f ? "Left!" : "Right!", 1f);
        if (drive == 0f && Mathf.Repeat(clock, 4f) < 0.1f) Says(who, "Get on! Slowly!", 4f);
        if (Mathf.Abs(lean[who]) > 0.6f) Says(who, "Wo-o-oah!", 2f);
    }

    protected override void Things(Shown s, int viewer)
    {
        Vector3 a = new Vector3(0f, Mathf.Cos(turned), Mathf.Sin(turned)), axis = new Vector3(1f, 0f, 0f), b = Vector3.Cross(a, axis), at = new Vector3(0f, Top - Round, z);
        s.Puts(Shown.Post, at, a * (Round * 2f), axis * (Half * 2f), b * (Round * 2f), Wood);
        for (int i = 0; i < 6; i++)
        {
            float t = i * 1.047f;
            Vector3 way = a * Mathf.Cos(t) + b * Mathf.Sin(t);
            s.Puts(Shown.Box, at + way * (Round * 0.99f), way * 0.05f, axis * (Half * 1.96f), Vector3.Cross(way, axis) * 0.09f, i == 0 ? Straw : Pale);
        }
        for (int i = -1; i <= 1; i += 2) s.Puts(Shown.Post, at + axis * (i * (Half - 0.25f)), a * (Round * 2.08f), axis * 0.16f, b * (Round * 2.08f), Hemp);
        for (int i = 0; i < 6; i++) s.Balled(new Vector3(-2.4f + i * 0.95f, 0.02f, z - 0.55f - 0.1f * Mathf.Sin(clock * 5f + i)), 0.12f + 0.18f * Mathf.Min(1f, Mathf.Abs(spin)), Foam);
        Palm(s, new Vector3(-4.5f, 0.6f, 17f), 1f, 0f, true);
        Palm(s, new Vector3(5f, 0.6f, 18f), 4f, 0f, true);
        s.Boxed(new Vector3(1.6f, 0.9f, 16.5f), new Vector3(1f, 0.6f, 0.7f), 0.4f, Wood);
        s.Boxed(new Vector3(1.6f, 1.22f, 16.5f), new Vector3(1.06f, 0.1f, 0.76f), 0.4f, Straw);
    }
}
