using System.Collections.Generic;
using UnityEngine;

// One's body in a cave: a stack of balls as thick as a chest from the side, from the knee to the crown, as tall as the roof allows. A pose counts only when every ball is clear of the rock and one step is shorter than a ball is thick, so it is never in a wall and never through one, and where it has been it can go back. A low roof bends it, a lower one brings it to its knees and then its belly when it pushes on; it gets up on what is waist high, and by itself never goes over an edge it could not get up again.
public sealed partial class CaveBody
{
    public const float Round = 0.13f, Upright = 1.7f, Bent = 1.15f, Knees = 0.62f, Least = 0.34f, Knee = 0.46f, GetsUp = 1.1f, Part = 0.04f, Tight = 0.004f, Air = 0.2f, Floats = 1.25f, Shoulders = 0.56f, Sideways = 0.32f, Steep = 1.25f, Tallness = 2.6f, DownTo = 2.9f;

    public readonly CaveBodyNumbers n;
    public readonly CaveSkin skin;
    public Vector3 at, way = new(0f, 0f, 1f);
    public float tall = Upright, up, turned, water = -1e6f, fell, eyes = 1.6f, went;
    public bool stands = true, swims, held;
    public float free = 2f, leftFree = 1f, rightFree = 1f;

    float will = Bent, leans, pushes, climbs = Knee, top, roomy;
    readonly List<Vector3> goes = new();
    float gone, goesIn, goesTall;
    Vector3 gatheredAt = new(1e6f, 0f, 0f);
    int mine = -1;

    public CaveBody(CaveSkin skin, CaveBodyNumbers n)
    {
        this.skin = skin;
        this.n = n;
    }

    public bool Going => goes.Count > 0;
    public bool Low => tall < Bent;
    public bool Wet => at.y < water;
    public float Depth => Mathf.Max(0f, water - at.y);
    public Vector3 Eyes => new(at.x, eyes, at.z);
    public Vector3 Chest => new(at.x, at.y + Mathf.Max(tall * 0.8f, Least - Round), at.z);

    public static float Lift(float tall) => Mathf.Min(Knee, tall - 2f * Round);

    void Near(float x, float lo, float hi, float z)
    {
        if (mine == skin.Gathered && Mathf.Abs(x - gatheredAt.x) < 0.3f && Mathf.Abs(z - gatheredAt.z) < 0.3f && lo - Round > gatheredAt.y - Tallness && hi + Round < gatheredAt.y + Tallness) return;
        gatheredAt = new Vector3(x, (lo + hi) * 0.5f, z);
        skin.Gather(x - 0.55f, gatheredAt.y - Tallness, z - 0.55f, x + 0.55f, gatheredAt.y + Tallness, z + 0.55f);
        mine = skin.Gathered;
    }

    public bool Fits(float x, float y, float z, float t)
    {
        float from = y + Lift(t) + Round, to = y + t - Round;
        Near(x, from, to, z);
        return skin.Deep(x, from, to, z, Round) <= Tight;
    }

    float Under5(float x, float h, float z)
    {
        Near(x, h - DownTo, h, z);
        return skin.Floor(x, h, z, 0.085f, DownTo);
    }

    public float Floor(float x, float y, float z, float t) => Under5(x, y + Lift(t) + Round, z);

    bool Clear(float x, float h, float z)
    {
        Near(x, h, h, z);
        return skin.Deep(x, h, z, Round) <= Tight;
    }

    bool Column(float x, float lo, float hi, float z)
    {
        Near(x, lo, hi, z);
        return skin.Deep(x, lo, hi, z, Round) <= Tight;
    }

    float Rests(float x, float h, float z)
    {
        float floor = Under5(x, h, z), goal = Mathf.Max(floor + Knee + Round, h - 1.2f), low = h;
        hereLow = Mathf.Min(h, goal);
        if (goal >= h) return floor;
        while (low > goal + 1e-4f)
        {
            float next = Mathf.Max(goal, low - 0.3f);
            if (Column(x, next, low, z))
            {
                low = next;
                continue;
            }
            for (int i = 0; i < 6; i++)
            {
                float mid = (low + next) * 0.5f;
                if (Column(x, mid, low, z)) low = mid;
                else next = mid;
            }
            hereLow = low;
            return low - Round - Knee;
        }
        return floor;
    }

    float Crown(float x, float h, float z, float most)
    {
        float top = h;
        while (top < most - 1e-4f)
        {
            float next = Mathf.Min(most, top + 0.3f);
            if (Column(x, top, next, z))
            {
                top = next;
                continue;
            }
            for (int i = 0; i < 6; i++)
            {
                float mid = (top + next) * 0.5f;
                if (Column(x, top, mid, z)) top = mid;
                else next = mid;
            }
            break;
        }
        return top;
    }

    float Room() => Crown(at.x, at.y + tall - Round, at.z, at.y + Upright - Round) + Round - at.y;

    float Lowest()
    {
        float h = at.y + Lift(tall) + Round;
        while (h > at.y + Least - Round + 1e-4f)
        {
            float next = Mathf.Max(at.y + Least - Round, h - 0.05f);
            if (!Column(at.x, next, h, at.z)) break;
            h = next;
        }
        return h;
    }

    float hereY, hereTall, hereLow;

    bool Poses(float x, float h, float z)
    {
        hereY = Rests(x, h, z);
        if (hereY < h - DownTo + 0.6f) return true;
        hereTall = Mathf.Min(Upright, Crown(x, h, z, hereY + Upright - Round) + Round - hereY);
        return hereTall >= Least;
    }

    public void Set(Vector3 to)
    {
        at = to;
        tall = Upright;
        while (tall > Least && !Fits(at.x, at.y, at.z, tall)) tall = Mathf.Max(Least, tall - 0.04f);
        up = fell = leans = pushes = turned = 0f;
        will = tall < Knees ? Least : tall < Bent ? Knees : Bent;
        climbs = Knee;
        top = at.y;
        stands = true;
        swims = held = false;
        goes.Clear();
        trail.Clear();
        float rests = Rests(at.x, at.y + Lift(tall) + Round, at.z);
        if (rests > at.y - 2f && Fits(at.x, rests, at.z, tall)) at.y = rests;
        eyes = at.y + EyeOver;
    }

    float EyeOver => tall - 0.1f;

    float tryX, tryY, tryZ;

    public void Step(float dt, Vector3 wish, bool runs, bool leaps)
    {
        went = 0f;
        fell = 0f;
        if (Going)
        {
            Goes(dt);
            Looks(dt);
            return;
        }
        var flat = new Vector3(wish.x, 0f, wish.z);
        float push = Mathf.Min(1f, flat.magnitude);
        if (push > 0.05f) way = flat.normalized;
        Widths();
        Heights(dt, push);
        if (push > 0.05f) Walks(dt, push, runs);
        else
        {
            leans = pushes = ahead = 0f;
            backTo = -1;
        }
        if (Going) return;
        Falls(dt, leaps);
        Looks(dt);
    }

    void Widths()
    {
        var side = new Vector3(way.z, 0f, -way.x);
        float y = at.y + Mathf.Max(Lift(tall) + Round, tall * 0.72f);
        Near(at.x, y, y, at.z);
        rightFree = skin.Meets(at.x, y, at.z, side.x * 0.5f, 0f, side.z * 0.5f) * 0.5f;
        leftFree = skin.Meets(at.x, y, at.z, -side.x * 0.5f, 0f, -side.z * 0.5f) * 0.5f;
        free = leftFree + rightFree;
    }

    float seen = Upright;
    int looked;

    void Heights(float dt, float push)
    {
        float here = Room(), want = here, crown = at.y + tall - Round;
        looked++;
        if (push <= 0.05f || !stands) seen = Upright;
        else if (looked % 4 == 0)
        {
            seen = Upright;
            for (int i = 1; i <= 2; i++)
            {
                float x = at.x + way.x * 0.24f * i, z = at.z + way.z * 0.24f * i, h = crown;
                while (h > at.y + will - Round && !Clear(x, h, z)) h -= 0.08f;
                if (!Clear(x, h, z) || !Poses(x, h, z) || hereY < at.y - Knee || hereY > at.y + Knee) break;
                seen = Mathf.Min(seen, hereTall);
            }
        }
        want = Mathf.Min(want, Mathf.Max(seen, will));
        roomy = here >= Bent + 0.1f && want >= Bent && pushes <= 0f ? roomy + dt : 0f;
        if (roomy > 0.35f) will = Bent;
        if (want < tall) Lowers(Mathf.Max(want, tall - n.lowersBy * dt));
        else if (want > tall + 0.05f && (push <= 0.05f || pushes <= 0f)) tall = Mathf.Min(want - 0.02f, tall + n.risesBy * dt);
    }

    bool Lowers(float to)
    {
        if (to >= tall || !Fits(at.x, at.y, at.z, to)) return false;
        tall = to;
        return true;
    }

    public float Pace(bool runs)
    {
        float pace = tall >= Bent ? Mathf.Lerp(n.bent, runs ? n.run : n.walk, (tall - Bent) / (Upright - 0.1f - Bent)) : tall >= Knees ? Mathf.Lerp(n.knees, n.bent, (tall - Knees) / (Bent - Knees)) : Mathf.Lerp(n.belly, n.knees, (tall - Least) / (Knees - Least));
        if (swims) pace = n.swim;
        else if (Wet) pace *= Mathf.Lerp(1f, n.wade, Depth / 0.6f);
        return pace * Mathf.Lerp(1f, n.squeezed, turned);
    }

    void Walks(float dt, float push, bool runs)
    {
        float far = Pace(runs) * push * dt;
        var step = way * far;
        if (free < 0.7f)
        {
            float aside = Mathf.Clamp((rightFree - leftFree) * 0.5f, -1f, 1f) * Mathf.Min(1f, far * 4f);
            step += new Vector3(way.z, 0f, -way.x) * aside;
        }
        if (step.sqrMagnitude < 1e-10f) return;
        int parts = Mathf.Max(1, Mathf.CeilToInt(step.magnitude / Part));
        var from = at;
        var said = Said.Went;
        needs = 0f;
        if (backTo >= 0 && Backs(far))
        {
            went = far;
            return;
        }
        for (int i = 0; i < parts; i++)
        {
            said = Tries(step.x / parts, step.z / parts);
            if (said != Said.Went) break;
        }
        went = new Vector3(at.x - from.x, 0f, at.z - from.z).magnitude;
        ahead += ((at.x - from.x) * way.x + (at.z - from.z) * way.z - far * 0.12f - ahead) * Mathf.Min(1f, dt * 5f);
        if (ahead > 0f && (said == Said.Went || went > far * 0.3f))
        {
            leans = pushes = 0f;
            easy += dt;
            if (easy > 2.5f) retreat = 0.16f;
            return;
        }
        if (said == Said.Low) Leans(dt);
        pushes += dt;
        if (stands && pushes > 0.12f && Backs(far)) return;
        if (pushes > n.hoistsAfter && said != Said.Edge && Hoists()) pushes = 0f;
    }

    void Leans(float dt)
    {
        if (needs >= will)
        {
            Lowers(Mathf.Max(needs - 0.004f, tall - n.lowersBy * dt));
            return;
        }
        leans += dt;
        if (leans < (will > Knees ? n.kneelsAfter : n.liesAfter)) return;
        will = needs >= Knees && will > Knees ? Knees : Least;
        leans = 0f;
    }
}
