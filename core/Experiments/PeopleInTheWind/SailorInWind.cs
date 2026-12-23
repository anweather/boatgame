using System;
using UnityEngine;

// A sailor on foot in the wind (the study of people in the great storm, docs/research/weather/people-in-the-wind/): from the wind at the chest, its gust and its lull, the ground and its wetness, how it rises downwind, the stance and what the hands hold, Says tells whether they stand, are slowed, are pushed and how fast, lose their feet, or are carried and how far. Two things undo a body: its feet slide when the wind's push passes their grip, and it topples when a gust comes quicker than a lean can follow. Every number is a setting of SailorWindSettings; its sources are docs/research/weather/storms-nobody-can-stand-in.md. No chance anywhere (D2).
public enum WindStance { Upright, Leaning, Crouching, Crawling, Flat }

public enum WindGround { Grass, Sand, Rock, Plank, Ice }

public enum WindHold { Nothing, OneHand, TwoHands, Rope }

public enum WindDoes { Stands, Slowed, Pushed, LosesFeet, Carried }

public sealed class SailorWindSettings
{
    public float mass = 75f, bigMass = 75f, areaByMass = 0.6f, air = 1.2f, gravity = 9.81f;
    public float[] area = { 0.75f, 0.60f, 0.40f, 0.25f, 0.12f };
    public float[] pushedAt = { 1.0f, 0.95f, 0.55f, 0.35f, 0.1f };
    public float[] feetApart = { 0.20f, 0.20f, 0.30f, 0.60f, 0.90f };
    public float[] leansOn = { 0.15f, 1.0f, 0.3f, 0.3f, 1.0f };
    public float[] pace = { 1f, 0.6f, 0.5f, 0.25f, 0.1f };
    public float fallenArea = 0.30f, tooQuickToLean = 0.5f, slidingGrips = 0.8f, slowedFrom = 0.15f, slowestShare = 0.2f;
    public float gripDryGrass = 0.7f, gripWetGrass = 0.4f, gripDrySand = 0.6f, gripWetSand = 0.55f, gripDryRock = 0.85f, gripWetRock = 0.5f, gripDryPlank = 0.7f, gripWetPlank = 0.4f, gripIce = 0.1f;
    public float oneHand = 300f, twoHands = 600f, rope = 2500f, ropeLong = 3f, handsAt = 1.1f, tiresAt = 18f, tiresBy = 2.14f;
    public float gustLasts = 3f, knocksAt = KnockedDown.KnocksAt, carriedFrom = 2f;
}

public struct WindOnSailor
{
    public float steady, gust, lull, rise, steep, heldFor;
    public WindGround ground;
    public bool wet;
    public WindStance stance;
    public WindHold hold;

    public static WindOnSailor Of(float steady, float gustiness, WindGround ground, bool wet, WindStance stance, WindHold hold = WindHold.Nothing) => new()
    {
        steady = steady, gust = steady * gustiness, lull = steady / gustiness, ground = ground, wet = wet, stance = stance, hold = hold,
    };
}

public struct WindSays
{
    public WindDoes does;
    public float push, grip, pace, speed, far;
    public bool handsLetGo, goesOn;

    public readonly bool KeepsFeet => does is WindDoes.Stands or WindDoes.Slowed;
}

public sealed class SailorInWind
{
    const float Step = 0.05f, FollowedFor = 30f;

    public readonly SailorWindSettings set;

    public SailorInWind(SailorWindSettings set = null) => this.set = set ?? new SailorWindSettings();

    public float Weight => set.mass * set.gravity;

    float Size => Mathf.Pow(set.mass / set.bigMass, set.areaByMass);

    public float Area(WindStance stance) => set.area[(int)stance] * Size;

    public float Push(float wind, float area) => 0.5f * set.air * area * wind * Mathf.Abs(wind);

    public float Grips(WindGround ground, bool wet) => ground switch
    {
        WindGround.Grass => wet ? set.gripWetGrass : set.gripDryGrass,
        WindGround.Sand => wet ? set.gripWetSand : set.gripDrySand,
        WindGround.Rock => wet ? set.gripWetRock : set.gripDryRock,
        WindGround.Plank => wet ? set.gripWetPlank : set.gripDryPlank,
        _ => set.gripIce,
    };

    public float SlidesAt(WindStance stance, WindGround ground, bool wet, float rise = 0f) =>
        Mathf.Sqrt(2f * Mathf.Max(0f, FeetHold(ground, wet, rise, Mathf.Abs(rise), 1f)) / (set.air * Area(stance)));

    float FeetHold(WindGround ground, bool wet, float rise, float steep, float sliding)
    {
        float flat = 1f / Mathf.Sqrt(1f + steep * steep);
        return Weight * flat * (Grips(ground, wet) * sliding + rise);
    }

    public float HandsFor(float share) => share <= 0f ? float.PositiveInfinity : set.tiresAt * Mathf.Pow(Mathf.Min(1f, share), -set.tiresBy);

    public float HandsHold(WindHold hold, float heldFor)
    {
        if (hold == WindHold.Nothing) return 0f;
        if (hold == WindHold.Rope) return set.rope;
        float whole = hold == WindHold.OneHand ? set.oneHand : set.twoHands;
        return heldFor <= set.tiresAt ? whole : whole * Mathf.Pow(set.tiresAt / heldFor, 1f / set.tiresBy);
    }

    public WindSays Says(in WindOnSailor w)
    {
        int s = (int)w.stance;
        float area = Area(w.stance), mean = Push(w.steady, area), peak = Push(Mathf.Max(w.gust, w.steady), area), least = Push(Mathf.Min(w.lull, w.steady), area);
        float feet = Mathf.Max(0f, FeetHold(w.ground, w.wet, w.rise, Mathf.Max(w.steep, Mathf.Abs(w.rise)), 1f)), hands = HandsHold(w.hold, w.heldFor);
        var said = new WindSays { push = peak, grip = feet + hands, pace = set.pace[s] };
        bool roped = w.hold == WindHold.Rope;
        float upholds = Weight * set.feetApart[s] + (roped ? 0f : hands * set.handsAt);
        float leaned = Mathf.Min(mean, set.leansOn[s] * Weight), blown = (mean - leaned + (peak - mean) * set.tooQuickToLean) * set.pushedAt[s], dropped = (leaned - Mathf.Min(leaned, least)) * set.tooQuickToLean * set.pushedAt[s];
        if (Mathf.Max(blown, dropped) > upholds) return Fallen(said, w);
        if (peak <= said.grip)
        {
            said.does = peak > set.slowedFrom * Weight || w.stance >= WindStance.Crouching ? WindDoes.Slowed : WindDoes.Stands;
            if (said.does == WindDoes.Slowed) said.pace *= Mathf.Clamp(1f - peak / Mathf.Max(1f, said.grip), set.slowestShare, 1f);
            return said;
        }
        Slid(w, area, hands, out said.speed, out said.far, out said.goesOn);
        said.pace = 0f;
        if (w.stance != WindStance.Flat && said.speed >= set.knocksAt) return Fallen(said, w);
        said.does = w.stance >= WindStance.Crouching && said.speed >= set.carriedFrom ? WindDoes.Carried : WindDoes.Pushed;
        said.handsLetGo = !roped && said.does == WindDoes.Carried;
        if (roped) Tied(ref said);
        return said;
    }

    WindSays Fallen(WindSays said, in WindOnSailor w)
    {
        bool roped = w.hold == WindHold.Rope;
        float area = set.fallenArea * Size;
        said.does = WindDoes.LosesFeet;
        said.handsLetGo = !roped;
        said.goesOn = false;
        said.pace = said.speed = said.far = 0f;
        if (Push(w.gust, area) <= FeetHold(w.ground, w.wet, w.rise, Mathf.Max(w.steep, Mathf.Abs(w.rise)), 1f)) return said;
        Slid(w, area, 0f, out said.speed, out said.far, out said.goesOn);
        if (said.speed >= set.carriedFrom) said.does = WindDoes.Carried;
        if (roped) Tied(ref said);
        return said;
    }

    void Tied(ref WindSays said)
    {
        said.goesOn = false;
        said.far = Mathf.Min(said.far, set.ropeLong);
        if (said.does == WindDoes.Carried) said.does = WindDoes.LosesFeet;
    }

    void Slid(in WindOnSailor w, float area, float hands, out float fastest, out float far, out bool goesOn)
    {
        float speed = 0f;
        fastest = far = 0f;
        goesOn = false;
        for (float t = 0f; t < FollowedFor; t += Step)
        {
            float before = speed;
            speed = Slides(speed, t < set.gustLasts ? w.gust : w.lull, area, w, hands, Step);
            fastest = Mathf.Max(fastest, speed);
            far += 0.5f * (before + speed) * Step;
            if (t >= set.gustLasts && speed <= 0f) return;
        }
        goesOn = true;
    }

    float Slides(float speed, float wind, float area, in WindOnSailor w, float hands, float dt)
    {
        float holds = Mathf.Max(0f, FeetHold(w.ground, w.wet, w.rise, Mathf.Max(w.steep, Mathf.Abs(w.rise)), set.slidingGrips)) + hands;
        return Mathf.Max(0f, speed + (Push(wind - speed, area) - holds) / set.mass * dt);
    }

    public float Tumbles(float speed, in WindOnSailor w, float dt) => Slides(speed, w.gust, set.fallenArea * Size, w, 0f, dt);

    public float FarIn(float wind, float seconds, WindGround ground, bool wet)
    {
        float speed = 0f, far = 0f;
        var w = WindOnSailor.Of(wind, 1f, ground, wet, WindStance.Upright);
        for (float t = 0f; t < seconds; t += Step) far += (speed = Tumbles(speed, w, Step)) * Step;
        return far;
    }
}
