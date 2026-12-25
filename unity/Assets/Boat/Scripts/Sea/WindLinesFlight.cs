using UnityEngine;

// The wind lines' flight as plain sums (WindLines draws them): how many lines the wind here wants and when one is launched, where from and how it lives (a fixed scatter, D2), each line carried on the wind at its place over the sea's height, now and then curled in a loop, its trail laid point by point, and how faded it is by its age and its distance from the eye.
public sealed class WindLinesFlight
{
    public const int Points = 18;
    public const float LongestSeen = 9f, LongSeenWhole = 5f, HighestSeen = 5f, LowSeenWhole = 1.5f, Wavers = 0.14f, WaversPace = 5.5f;

    public sealed class Line
    {
        public Vector3 head;
        public float age, life, above, loopAt, loopSize, side;
        public bool alive;
        public readonly Vector3[] trail = new Vector3[Points];
        public int laid;
        public float sinceLaid;
    }

    public Line[] lines = new Line[0];
    public Vector3[] places, flows;
    public float[] heights;
    uint scatter = 2891336453u;
    float owed;

    public void NewLines(int most)
    {
        lines = new Line[most];
        for (int i = 0; i < most; i++) lines[i] = new Line();
    }

    float Next()
    {
        scatter ^= scatter << 13;
        scatter ^= scatter >> 17;
        scatter ^= scatter << 5;
        return (scatter >> 8) / 16777216f;
    }

    public int Living
    {
        get
        {
            int n = 0;
            foreach (var l in lines) if (l.alive) n++;
            return n;
        }
    }

    public void LayFrom(uint laidScatter)
    {
        foreach (var l in lines) l.alive = false;
        owed = 0f;
        scatter = laidScatter;
    }

    public float Launches(Vector3 eye, Vector3 here, float dt, int most, float from, float full, float reach)
    {
        float speed = here.magnitude;
        float share = Mathf.Clamp01((speed - from) / (full - from));
        int wanted = speed < from ? 0 : Mathf.Max(3, Mathf.RoundToInt(most * Mathf.Sqrt(share)));

        int living = 0;
        foreach (var l in lines) if (l.alive) living++;
        owed += dt * wanted / 2.5f;
        while (owed >= 1f)
        {
            owed -= 1f;
            if (living >= wanted) continue;
            foreach (var l in lines)
            {
                if (l.alive) continue;
                Launch(l, eye, here, speed, reach);
                living++;
                break;
            }
        }
        return share;
    }

    public void Places(Vector3 eye)
    {
        if (places == null || places.Length != lines.Length)
        {
            places = new Vector3[lines.Length];
            heights = new float[lines.Length];
            flows = new Vector3[lines.Length];
        }
        for (int i = 0; i < lines.Length; i++) places[i] = lines[i].alive ? lines[i].head : eye;
    }

    public static bool Dies(Line l, Vector3 eye, float dt, float reach)
    {
        l.age += dt;
        if (l.age >= l.life || (l.head - eye).sqrMagnitude > reach * reach * 2.2f)
        {
            l.alive = false;
            return true;
        }
        return false;
    }

    public static float Fly(Line l, Vector3 wind, float height, float dt, Vector3 eye, float pace, float tailStretched, float reach)
    {
        wind.y = 0f;
        l.head += wind * (pace * dt);
        l.head.y = height + l.above + 0.25f * Mathf.Sin(l.age * 2.3f + l.side * 5f);
        var at = l.head;
        float through = (l.age - l.loopAt) / 0.7f;
        if (through > 0f && through < 1f && wind.sqrMagnitude > 0.01f)
        {
            float turn = through * 2f * Mathf.PI;
            var along = wind.normalized;
            var across = Vector3.Cross(Vector3.up, along);
            at += (-along * Mathf.Sin(turn) + Vector3.up * (1f - Mathf.Cos(turn))) * l.loopSize + across * (l.side * l.loopSize * 0.6f * Mathf.Sin(turn * 0.5f));
        }

        if (wind.sqrMagnitude > 0.01f) at += Vector3.Cross(Vector3.up, wind.normalized) * (Wavers * Mathf.Sin(l.age * WaversPace + l.side * 2f + l.above * 3f));

        l.sinceLaid += dt;
        float every = tailStretched / (Points - 1);
        if (l.laid == 0 || l.sinceLaid >= every)
        {
            l.sinceLaid = 0f;
            for (int i = Mathf.Min(l.laid, Points - 1); i > 0; i--) l.trail[i] = l.trail[i - 1];
            l.laid = Mathf.Min(l.laid + 1, Points);
        }
        l.trail[0] = at;

        return Mathf.Clamp01(l.age / 0.4f) * Mathf.Clamp01((l.life - l.age) / 0.6f) * Mathf.Clamp01(1.6f - (l.head - eye).magnitude / reach)
            * Mathf.Clamp01(((l.head - eye).magnitude - 2.5f) / 4f) * SmallAndLow(l, eye);
    }

    public static float SmallAndLow(Line l, Vector3 eye)
    {
        float across = Vector3.Angle(l.trail[0] - eye, l.trail[l.laid - 1] - eye), up = -90f;
        for (int i = 0; i < l.laid; i++) up = Mathf.Max(up, 90f - Vector3.Angle(Vector3.up, l.trail[i] - eye));
        return Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(LongSeenWhole, LongestSeen, across)) * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(LowSeenWhole, HighestSeen, up));
    }

    void Launch(Line l, Vector3 eye, Vector3 wind, float speed, float reach)
    {
        var along = speed > 0.01f ? new Vector3(wind.x, 0f, wind.z).normalized : Vector3.forward;
        var across = Vector3.Cross(Vector3.up, along);
        float back = (0.15f + 0.85f * Next()) * reach * 0.8f, off = (Next() - 0.5f) * 2f * reach * 0.7f;
        l.head = eye - along * back + across * off + along * (Next() * reach * 0.5f);
        l.above = 0.6f + 6f * Next() * Next();
        l.head.y = 0f;
        l.age = 0f;
        l.life = 2.2f + 2.4f * Next();
        l.loopAt = Next() < 0.12f ? 0.5f + Next() * 1.5f : 100f;
        l.loopSize = 0.2f + 0.25f * Next();
        l.side = Next() < 0.5f ? -1f : 1f;
        l.laid = 0;
        l.sinceLaid = 0f;
        l.alive = true;
    }
}
