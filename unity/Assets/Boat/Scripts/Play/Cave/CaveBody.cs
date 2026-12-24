using System.Collections.Generic;
using UnityEngine;

// One's body in a cave: a stack of balls as thick as a chest from the side, from the knee to the crown, as tall as the roof allows. A pose counts only when every ball is clear of the rock and one step is shorter than a ball is thick, so it is never in a wall and never through one, and where it has been it can go back. A low roof bends it, a lower one brings it to its knees and then its belly when it pushes on; it gets up on what is waist high, and by itself never goes over an edge it could not get up again.
public sealed class CaveBody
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

    bool Eased(float x, float y, float z, float t, float most)
    {
        tryX = x;
        tryY = y;
        tryZ = z;
        float from = y + Lift(t) + Round, to = y + t - Round;
        Near(x, from, to, z);
        for (int turn = 0; turn < 10; turn++)
        {
            float worst = skin.Deep(tryX, from, to, tryZ, Round), ox = skin.outX, oz = skin.outZ, side = Mathf.Sqrt(ox * ox + oz * oz);
            if (worst <= Tight * 0.5f) return true;
            if (side < 0.2f) return false;
            float by = (worst + 0.0005f) / Mathf.Max(side, 0.45f);
            tryX += ox / side * by;
            tryZ += oz / side * by;
            if ((tryX - x) * (tryX - x) + (tryZ - z) * (tryZ - z) > most * most) return false;
        }
        return Fits(tryX, y, tryZ, t);
    }

    enum Said { Went, Walled, Low, Edge, High }

    Said Tries(float dx, float dz)
    {
        float step = Mathf.Sqrt(dx * dx + dz * dz), x = at.x + dx, z = at.z + dz, crown = at.y + tall - Round;
        if (Eased(x, at.y, z, tall, Part * 1.6f) && Forward(dx, dz, step) && Poses(tryX, crown, tryZ))
        {
            var said = Goes(dx, dz, step);
            if (said != Said.High && said != Said.Low) return said;
        }
        if (pushes > 0.15f && looked % 5 != 0 && (ways - way).sqrMagnitude < 1e-4f)
        {
            needs = needed;
            return stopped;
        }
        ways = way;
        needed = 0f;
        stopped = Lower(x, z, dx, dz, step, crown);
        needed = needs;
        return stopped;
    }

    Said stopped;
    Vector3 ways;
    float needed;

    Said Lower(float x, float z, float dx, float dz, float step, float crown)
    {
        var how = Said.Walled;
        float low = Lowest();
        for (float h = crown; h > low - 1e-4f; h -= 0.05f)
        {
            if (!Eased(x, h - Least + Round, z, Least, Part * 1.6f) || !Forward(dx, dz, step) || !Poses(tryX, h, tryZ)) continue;
            var said = Goes(dx, dz, step);
            if (said == Said.High || said == Said.Edge)
            {
                how = said;
                h = Mathf.Min(h, hereLow);
                continue;
            }
            return said;
        }
        return how;
    }

    bool Forward(float dx, float dz, float step) => (tryX - at.x) * dx + (tryZ - at.z) * dz > step * step * 0.12f;

    Said Goes(float dx, float dz, float step)
    {
        float y = at.y, to = hereY, t = hereTall;
        bool over = to < y - Knee;
        if (swims && to < water - Floats)
        {
            to = y;
            over = false;
            t = Mathf.Min(Upright, tall);
            if (!Fits(tryX, to, tryZ, t)) return Said.Walled;
        }
        else if (over)
        {
            if (stands && !Safe(tryX, y, tryZ, to, dx / step, dz / step)) return Said.Edge;
            to = y;
            t = tall;
            if (!Fits(tryX, to, tryZ, t)) return Said.Walled;
        }
        else if (!stands && !swims)
        {
            to = Mathf.Max(y, to);
            t = Mathf.Min(t, tall);
            if (!Fits(tryX, to, tryZ, t)) return Said.Walled;
        }
        if (to - y > climbs || stands && y - to > climbs) return Said.High;
        if (to + t < water + Air) return Said.Walled;
        if (t < tall - 0.02f)
        {
            needs = Mathf.Max(needs, t);
            return Said.Low;
        }
        float moved = Mathf.Sqrt((tryX - at.x) * (tryX - at.x) + (tryZ - at.z) * (tryZ - at.z));
        float gives = Mathf.Max(Least, Mathf.Min(tall, t - 0.001f));
        if (!Fits(tryX, to, tryZ, gives)) return Said.Walled;
        tall = gives;
        climbs = Mathf.Clamp(climbs + moved * Steep - Mathf.Abs(to - y), 0f, Knee);
        at = new Vector3(tryX, to, tryZ);
        Trails();
        return Said.Went;
    }

    readonly List<Vector4> trail = new();
    float backed;

    void Trails()
    {
        if (trail.Count > 0)
        {
            var last = trail[trail.Count - 1];
            if ((last.x - at.x) * (last.x - at.x) + (last.y - at.y) * (last.y - at.y) + (last.z - at.z) * (last.z - at.z) < 0.0016f) return;
        }
        for (int i = 0; i < trail.Count - 4; i++)
        {
            float dx = trail[i].x - at.x, dy = trail[i].y - at.y, dz = trail[i].z - at.z;
            if (dx * dx + dy * dy + dz * dz > 0.0016f || Mathf.Abs(trail[i].w - tall) > 0.08f) continue;
            trail.RemoveRange(i + 1, trail.Count - i - 1);
            return;
        }
        if (trail.Count > 1200) trail.RemoveRange(0, 400);
        trail.Add(new Vector4(at.x, at.y, at.z, tall));
    }

    bool Behind()
    {
        for (int i = trail.Count - 1; i >= 0; i--)
        {
            float dx = trail[i].x - at.x, dz = trail[i].z - at.z, d = Mathf.Sqrt(dx * dx + dz * dz);
            if (d < 0.16f || (trail.Count - i) * Part < retreat && i > 0 || dx * way.x + dz * way.z < d * 0.6f) continue;
            backTo = i;
            retreat = Mathf.Min(6f, retreat * 1.8f);
            easy = 0f;
            return true;
        }
        return false;
    }

    int backTo = -1;
    float retreat = 0.16f, easy;

    bool Backs(float far)
    {
        if (backTo < 0 || backTo >= trail.Count)
        {
            backTo = -1;
            if (!Behind()) return false;
        }
        backed += far;
        while (backed > 0f && trail.Count > backTo)
        {
            var last = trail[trail.Count - 1];
            float dx = last.x - at.x, dy = last.y - at.y, dz = last.z - at.z;
            if (dx * dx + dz * dz > 0.04f || Mathf.Abs(dy) > 0.6f)
            {
                trail.Clear();
                break;
            }
            backed -= Mathf.Sqrt(dx * dx + dz * dz);
            at = new Vector3(last.x, last.y, last.z);
            tall = last.w;
            trail.RemoveAt(trail.Count - 1);
        }
        climbs = Knee;
        if (tall < Bent) will = Mathf.Min(will, tall < Knees ? Least : Knees);
        if (trail.Count <= backTo) backTo = -1;
        return true;
    }

    float needs, ahead;

    bool Safe(float x, float y, float z, float under, float dx, float dz)
    {
        if (water > y - 0.9f && under < water - 0.5f) return true;
        if (under < y - GetsUp) return false;
        return Under5(x + dx * 0.25f, y + 0.2f, z + dz * 0.25f) > under - 0.3f;
    }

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

    bool Hoists()
    {
        if (!stands && !swims) return false;
        for (float ahead = 0.2f; ahead < 0.75f; ahead += 0.09f)
        {
            float x = at.x + way.x * ahead, z = at.z + way.z * ahead, most = swims ? water + 0.7f : at.y + GetsUp;
            float floor = Under(x, z, most + 0.2f, most + 0.2f - at.y);
            if (floor < at.y + 0.1f || floor > most) continue;
            var over = new Vector3(x, floor, z);
            for (int k = 0; k < 4; k++)
            {
                float t = k == 0 ? tall : k == 1 ? Bent : k == 2 ? Knees : Least;
                if (t > tall) continue;
                if (Takes(over, t, n.hoistsIn)) return true;
            }
        }
        return false;
    }

    public float Under(float x, float z, float from, float far)
    {
        skin.Gather(x - 0.05f, from - far, z - 0.05f, x + 0.05f, from, z + 0.05f);
        float k = skin.Meets(x, from, z, 0f, -far, 0f);
        return k < 1f ? from - far * k : float.NegativeInfinity;
    }

    public bool Takes(Vector3 to, float t, float takes)
    {
        if (to.y >= at.y)
        {
            for (float raised = 0f; raised < 0.16f; raised += 0.05f)
                if (Goes(new Vector3(at.x, to.y + raised, at.z), new Vector3(to.x, to.y + raised, to.z), t, takes)) return true;
            return false;
        }
        return Goes(new Vector3(to.x, at.y, to.z), to, t, takes);
    }

    bool Goes(Vector3 corner, Vector3 to, float t, float takes)
    {
        if (!Fits(to.x, to.y, to.z, t) || !Fits(corner.x, corner.y, corner.z, t) || !Clears(at, at, t) || !Clears(at, corner, t) || !Clears(corner, to, t)) return false;
        goes.Clear();
        goes.Add(at);
        goes.Add(corner);
        goes.Add(to);
        trail.Clear();
        gone = 0f;
        goesIn = takes;
        goesTall = t;
        if (t < Bent) will = t < Knees ? Least : Knees;
        up = 0f;
        return true;
    }

    bool Clears(Vector3 a, Vector3 b, float t)
    {
        var d = b - a;
        int parts = Mathf.CeilToInt(d.magnitude / 0.05f);
        for (int i = 0; i <= parts; i++)
        {
            var p = parts == 0 ? a : a + d * ((float)i / parts);
            if (!Fits(p.x, p.y, p.z, t)) return false;
        }
        return true;
    }

    void Goes(float dt)
    {
        tall = goesTall;
        gone += dt / goesIn;
        float one = (goes[1] - goes[0]).magnitude, two = (goes[2] - goes[1]).magnitude, s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(gone)) * (one + two);
        at = s < one ? goes[0] + (goes[1] - goes[0]) * (s / one) : goes[1] + (goes[2] - goes[1]) * Mathf.Clamp01((s - one) / Mathf.Max(two, 1e-4f));
        if (gone < 1f) return;
        at = goes[2];
        goes.Clear();
        stands = !held;
        swims = false;
        top = at.y;
        climbs = Knee;
        up = 0f;
    }

    void Falls(float dt, bool leaps)
    {
        float floor = Rests(at.x, at.y + Lift(tall) + Round, at.z), afloat = water - Floats;
        if (floor < afloat && at.y <= afloat + 0.03f)
        {
            if (!swims && up < -1f) fell = Mathf.Max(0f, (top - at.y) * 0.3f);
            swims = true;
            stands = false;
            up = 0f;
            top = at.y;
            float rise = (afloat - at.y) * Mathf.Min(1f, dt * 4f);
            if (Fits(at.x, at.y + rise, at.z, tall)) at.y += rise;
            return;
        }
        swims = false;
        if (leaps && stands && tall > Bent)
        {
            up = n.leap;
            stands = false;
            top = at.y;
        }
        if (stands && floor > at.y - 0.02f) return;
        if (stands) top = at.y;
        stands = false;
        up -= n.falls * dt;
        top = Mathf.Max(top, at.y);
        float left = up * dt;
        while (Mathf.Abs(left) > 1e-6f)
        {
            float part = Mathf.Clamp(left, -0.08f, 0.08f), y = at.y + part;
            left -= part;
            floor = Rests(at.x, at.y + Lift(tall) + Round, at.z);
            if (part < 0f && floor >= y)
            {
                if (Fits(at.x, floor, at.z, tall)) at.y = floor;
                Lands();
                return;
            }
            if (Fits(at.x, y, at.z, tall))
            {
                at.y = y;
                continue;
            }
            if (Eased(at.x, y, at.z, tall, 0.09f))
            {
                at = new Vector3(tryX, tryY, tryZ);
                continue;
            }
            if (part > 0f)
            {
                up = 0f;
                return;
            }
            Lands();
            return;
        }
    }

    void Lands()
    {
        fell = Mathf.Max(0f, top - at.y);
        if (fell > 0.5f) trail.Clear();
        stands = true;
        up = 0f;
        top = at.y;
        climbs = Knee;
    }

    public void LetsGo()
    {
        held = false;
        stands = false;
        up = 0f;
        top = at.y;
    }

    public bool Drifts(Vector3 to)
    {
        if (to.y < at.y) to.y = Mathf.Min(at.y, Mathf.Max(to.y, Floor(to.x, at.y, to.z, tall)));
        var d = to - at;
        int parts = Mathf.CeilToInt(d.magnitude / 0.05f);
        if (parts == 0) return true;
        d /= parts;
        for (int i = 0; i < parts; i++)
        {
            if (Eased(at.x + d.x, at.y + d.y, at.z + d.z, tall, 0.12f)) at = new Vector3(tryX, tryY, tryZ);
            else if (Eased(at.x + d.x, at.y, at.z + d.z, tall, 0.12f)) at = new Vector3(tryX, tryY, tryZ);
            else if (Fits(at.x, at.y + d.y, at.z, tall)) at.y += d.y;
            else return false;
        }
        top = at.y;
        stands = swims = false;
        return true;
    }

    public void Hangs(float dt)
    {
        went = fell = 0f;
        held = true;
        stands = false;
        float room = Room();
        if (room > tall + 0.04f) tall = Mathf.Min(room - 0.02f, tall + n.risesBy * dt);
        Widths();
        Looks(dt);
    }

    public bool FeetDown()
    {
        float floor = Floor(at.x, at.y, at.z, tall);
        return floor > at.y - 0.06f && floor < at.y + 0.1f;
    }

    public void StandsHere()
    {
        held = false;
        stands = true;
        up = 0f;
        top = at.y;
        climbs = Knee;
        float floor = Floor(at.x, at.y, at.z, tall);
        if (floor > at.y - 0.1f && Fits(at.x, floor, at.z, tall)) at.y = floor;
    }

    void Looks(float dt)
    {
        float sideways = Mathf.Clamp01((Shoulders - free) / (Shoulders - Sideways));
        turned = Mathf.MoveTowards(turned, tall < Knees ? sideways * 0.3f : sideways, dt * 3f);
        float to = at.y + EyeOver, share = 1f - Mathf.Exp(-dt * 13f);
        eyes += (to - eyes) * share;
        eyes = Mathf.Clamp(eyes, at.y + Lift(tall) + Round * 0.5f, at.y + tall - 0.08f);
    }
}
