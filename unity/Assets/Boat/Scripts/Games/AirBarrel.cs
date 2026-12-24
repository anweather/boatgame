// A barrel of air on a second line, weighted, its hole below: the hand on deck lets it run or hauls it; it comes down beside the bell and swings with the swell; whoever is below must catch it, and tip it up under the rim; two lines from its hose to the bell's edge lead it in below her as it passes the rim, and its air goes into the bell with a rush. Tipped anywhere else its air is lost. A found thing let go beside it lies in its net and goes up with it.
using UnityEngine;

public enum BarrelIs { Hanging, Caught }

public sealed class AirBarrel
{
    public const float Air = 1.6f, Runs = 1.7f, Hauls = 1.05f, Beside = 1f, Aside = 0.9f, Swings = 0.75f, Near = 1.5f, Leads = 1.1f, LeadsTo = 0.12f, TipsIn = 1.1f, FillsIn = 2.5f, OnDeck = -1.9f, Deepest = 38f, TornAway = 0.9f;

    public BarrelIs state;
    public int by = -1;
    public float depth = OnDeck, air = Air, tipped, lets, lost;
    public float pulledAway;

    public Vector3 At(Vector3 bell, float now)
    {
        float swell = BellSea.Swell(now), going = Mathf.Clamp01(depth / 4f), under = depth + bell.y;
        float led = bell.y > -1f ? 1f : Mathf.Lerp(1f, LeadsTo, Mathf.Clamp01(under / Leads));
        return new Vector3(bell.x + Aside * led + going * Swings * swell * Mathf.Sin(now * 0.9f), -depth, bell.z + Beside * led + going * Swings * swell * (0.5f + 0.5f * Mathf.Sin(now * 1.17f)));
    }

    public bool CanCatch(Vector3 hand, Vector3 bell, float now) => state == BarrelIs.Hanging && (hand - At(bell, now)).magnitude <= Near;

    public void Catch(int who)
    {
        state = BarrelIs.Caught;
        by = who;
        pulledAway = 0f;
    }

    public void LetGo()
    {
        state = BarrelIs.Hanging;
        by = -1;
        tipped = 0f;
    }

    public void Step(float dt, float haul, bool tips, float rim, BellAir bell)
    {
        lets = 0f;
        lost = 0f;
        float go = haul > 0f ? -Hauls * haul : -Runs * haul;
        if (state == BarrelIs.Caught)
        {
            pulledAway = Mathf.Max(0f, pulledAway + (go < 0f ? -go : -0.5f) * dt);
            if (pulledAway > TornAway) LetGo();
            else
            {
                tipped = Mathf.MoveTowards(tipped, tips ? 1f : 0f, dt / TipsIn);
                if (tipped >= 0.6f && air > 0f) Rush(dt, Mathf.Abs(depth - rim) < 1.6f, bell);
                return;
            }
        }
        depth = Mathf.Clamp(depth + go * dt, OnDeck, Deepest);
        if (depth < -0.8f) air = Mathf.Min(Air, air + Air / FillsIn * dt);
    }

    void Rush(float dt, bool under, BellAir bell)
    {
        float some = Mathf.Min(air, Air / 0.9f * dt);
        air -= some;
        if (under)
        {
            bell.Let(some);
            lets = some / dt;
        }
        else lost = some / dt;
    }
}
