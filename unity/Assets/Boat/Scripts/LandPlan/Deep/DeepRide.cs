// The way down to the city under the sea and up again: a diving bell on its rope, let down and heaved by those on deck a pull at a time, and what a pull on its cord asks of them: stop when it goes, go when it stands, and the other way after each stop. The water climbs a little in the bell as it sinks, for the air in it is pressed smaller, and whoever is in its air goes with it.
using UnityEngine;

public sealed class DeepRide
{
    public const float Above = -2.7f, Below = -10.9f, Over = 27.5f, Out = 9.6f, Waits = 2.2f, Down = 24.8f, Up = 36f, PullAt = 0.55f, HeldFor = 0.7f, Wide = 1.29f, Sits = 0.82f, AirHigh = 2.5f;
    const float Pulls = 11f, PullShare = 0.82f, Eased = 0.35f, SwingsLeast = 0.025f, SwingsMost = 0.1f, Settles = 30f;

    public Vector3 at;
    public float along = 1f;
    public int goes;
    public int pulled;
    int last = 1;
    float waits, held, time = 90f;
    bool let;

    public DeepRide() => at = Hung();

    public static Vector3 Ship => new(Over - 1f, 0.1f, DeepRock.Edge(Over) + Out + 3.5f);

    static float Soft(float t) => t * t * (3f - 2f * t);

    public static float Low(float along)
    {
        float u = Mathf.Clamp01(along), pulls = u * Pulls, i = Mathf.Min(Mathf.Floor(pulls), Pulls - 1f);
        return Above + (Below - Above) * (Eased * Soft(u) + (1f - Eased) * (i + Soft(Mathf.Min(1f, (pulls - i) / PullShare))) / Pulls);
    }

    public static float WaterIn(float rim) => 0.06f + 0.3f * (-rim / (10f - rim));

    Vector3 Hung()
    {
        float swing = SwingsMost * Mathf.Exp(-time / Settles) + SwingsLeast;
        return new Vector3(Over + swing * Mathf.Sin(time * 0.83f), Low(along) + 0.02f * Mathf.Sin(time * 1.1f), DeepRock.Edge(Over) + Out + swing * Mathf.Cos(time * 0.71f));
    }

    public DeepAir Air
    {
        get
        {
            float up = WaterIn(at.y);
            return new DeepAir { at = new Vector3(at.x, at.y + up, at.z), wide = Wide - 0.17f * up, high = AirHigh, sits = Sits };
        }
    }

    public Vector3 Seat => at + new Vector3(-0.5f, 1.42f, 0.38f);

    public void FromTheTop()
    {
        along = 0f;
        time = 0f;
        waits = Waits;
        (goes, last) = (1, 1);
        at = Hung();
    }

    public void Hangs()
    {
        along = 1f;
        (goes, last) = (0, 1);
        time = 90f;
        at = Hung();
    }

    public void Pull()
    {
        pulled++;
        if (goes != 0) goes = 0;
        else goes = along >= 1f ? -1 : along <= 0f ? 1 : -last;
        if (goes != 0) last = goes;
    }

    public bool Asks(float up, bool atTheTop, float dt)
    {
        if (up < PullAt || !atTheTop)
        {
            let |= atTheTop;
            if (!atTheTop) let = false;
            held = 0f;
            return false;
        }
        if (!let) return false;
        held += dt;
        if (held < HeldFor) return false;
        let = false;
        held = 0f;
        Pull();
        return true;
    }

    public Vector3 Step(float dt)
    {
        var was = at;
        time += dt;
        waits = Mathf.Max(0f, waits - dt);
        if (waits <= 0f && goes != 0)
        {
            along = Mathf.Clamp01(along + goes * dt / (goes > 0 ? Down : Up));
            if (along <= 0f || along >= 1f) goes = 0;
        }
        at = Hung();
        return at - was;
    }
}
