using UnityEngine;

// Heave: a boat high on the sand and two ropes. A pull alone sits you down; two pulls in one moment move her, and most when the wave has her afloat.
public sealed class HeaveTogether : Challenge
{
    public const float Every = 3.4f, Lifted = 0.9f, Pull0 = 0.45f, Way0 = 6.4f;

    float gone, wave;
    readonly bool[] holds = new bool[2];
    readonly float[] pulls = { -9f, -9f };
    readonly bool[] spent = { true, true };
    int heaves;

    public HeaveTogether()
    {
        Starts(0, -2.6f, -1.5f, 2.6f);
        Starts(1, 2.4f, 0.6f, 3.6f);
    }

    public override float Ground(float x, float z) => Mathf.Lerp(-2.6f, 0.55f, Mathf.SmoothStep(0f, 1f, (z + 22f) / 20f)) + Hill(x, z, 12f, 20f, 14f, 6f) + Hill(x, z, -13f, 22f, 14f, 7f);
    public override float Along => gone / Way0;
    float Bow => -1.6f - gone;
    bool Afloat => wave > 0.5f;
    Vector3 End(int who) => holds[who] ? two[who].at + two[who].Ahead * 0.35f + new Vector3(0f, 1f, 0f) : new Vector3(who == 0 ? -1.1f : 1.1f, Ground(0f, Bow - 1.7f) + 0.08f, Bow - 1.7f);
    public override float Swell(float x, float z) => z > -14f - gone * 0.2f ? 0.7f * wave : 0.1f * Mathf.Sin(clock + z);
    protected override bool Holds(int who) => holds[who];

    protected override void Rules(float dt)
    {
        float t = Mathf.Repeat(clock, Every);
        wave = t < 1.6f ? Mathf.Sin(t / 1.6f * Mathf.PI) : 0f;
        if (Mathf.Abs(t - 0.2f) < dt) Heard(Hiss);
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            if (!holds[who])
            {
                if ((b.rightNow || b.leftNow) && b.Reaches(End(who), 1.9f))
                {
                    holds[who] = true;
                    b.rightTook = true;
                    Heard(Click);
                }
                continue;
            }
            b.at = new Vector3((who == 0 ? -1.15f : 1.15f), 0f, Bow - 2.1f - 0.25f * Mathf.Clamp01(1f - (clock - pulls[who]) * 1.5f));
            b.at.y = Ground(b.at.x, b.at.z);
            b.rightTook = b.Able;
            if (b.rightNow && clock - pulls[who] > 1.1f)
            {
                pulls[who] = clock;
                spent[who] = false;
            }
        }
        bool one = !spent[0], other = !spent[1];
        if (one && other && Mathf.Abs(pulls[0] - pulls[1]) < 0.35f)
        {
            spent[0] = spent[1] = true;
            gone += Afloat ? Lifted : 0.18f;
            heaves++;
            Heard(Afloat ? Whoosh : Creak);
        }
        for (int who = 0; who < 2; who++)
        {
            if (spent[who] || clock - pulls[who] < Pull0) continue;
            spent[who] = true;
            two[who].Falls(0.9f);
            slips++;
            Heard(Yelp);
        }
        if (gone >= Way0) Ends();
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who];
        if (!holds[who])
        {
            Friend.Walks(ref w, b, End(who), 0.9f);
            Friend.Looks(ref w, b, End(who));
            w.right = b.Reaches(End(who), 1.8f) && Mathf.Repeat(clock, 0.5f) < 0.2f;
            return;
        }
        Friend.Looks(ref w, b, new Vector3(0f, 0.8f, Bow));
        if (!holds[1 - who] || !two[1 - who].Able) return;
        int beat = (int)(clock / Every);
        float t = Mathf.Repeat(clock, Every), when = 0.55f + 0.35f * (f.Own(beat) - 0.5f) + (f.Wrong(beat) ? 0.55f : 0f);
        w.right = t > when && t < when + 0.3f;
        if (t > 0.35f && t < 0.6f && who == 0) Says(who, "Heave!", 1f);
    }

    protected override void Things(Shown s, int viewer)
    {
        float y = Ground(0f, Bow + 1.8f) + 0.3f + 0.3f * wave;
        Boat.Draws(s, new Vector3(0f, y, Bow + 2.2f), 0f, 0.05f + 0.04f * wave, 0.05f * (1f - wave), 5f);
        for (int who = 0; who < 2; who++) s.Rope(new Vector3(who == 0 ? -0.2f : 0.2f, y + 0.4f, Bow), End(who), clock - pulls[who] < 0.5f ? 0f : 0.2f, 0.06f, Hemp);
        for (int i = 0; i < 6; i++) s.Bar(new Vector3(-0.9f, Ground(0f, -3f - i * 1.4f) - 0.02f, -3f - i * 1.4f), new Vector3(0.9f, Ground(0f, -3f - i * 1.4f) - 0.02f, -3f - i * 1.4f), 0.16f, Wood);
        Palm(s, new Vector3(-5f, 0.5f, 3f), 1f, 0f, true);
        Palm(s, new Vector3(6f, 0.5f, 2f), 3f, 0f, true);
    }
}
