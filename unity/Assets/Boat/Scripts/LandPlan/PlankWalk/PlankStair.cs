// The way up to a plank walk from the sea (703): a stair hewn into the same cliff, on the same line before its first board, so that wherever a walk can lie there is a way to its beginning. At its foot a small landing a swimmer can haul out on and a boat can come beside; two level places to breathe on; at the top it runs a little way on into the rock beside the first boards, and one steps across. The steps themselves are the kit's (699, StepsLaid), hewn.
using System.Collections.Generic;
using UnityEngine;

public sealed class PlankStair
{
    public const float Slope = 0.72f, Landing = 2.8f, LandingUp = 0.75f, Rests = 1.3f, PastTheFirst = 1.3f, TopLevel = 1.2f, Wide = 1.4f, Roof = 2.35f, Step = 0.25f, Sunk = 0.3f, Steepest = 0.45f, OutTo = 6f, StepsHalf = 0.62f, Age = 0.45f, Used = 0.6f;

    public readonly PlankWalk walk;
    public readonly float from, top;
    public readonly StepsLaid steps;
    readonly float[] outer;
    readonly float flight;

    public static float Long(float high) => Landing + 2f * Rests + TopLevel + (high + 0.5f - LandingUp) / Slope;

    public PlankStair(PlankWalk walk)
    {
        this.walk = walk;
        top = walk.Tread(0.01f);
        flight = (top - LandingUp) / Slope / 3f;
        from = -(Landing + 2f * Rests + TopLevel + 3f * flight);
        outer = Ledge();
        var points = new List<Vector2>();
        for (float s = from + Landing - 0.6f; s <= -TopLevel + 0.5f; s += 0.5f) points.Add(walk.line.At(s) + walk.line.Seaward(s) * (Outer(s) - Wide + StepsHalf + 0.06f));
        steps = new StepsLaid(WornPath.Along(points, StepsHalf, 0.7f, PathGround.Rock, walk.seed), at => Up(walk.line.Near(new Vector3(at.x, 0f, at.y)).x), StepStuff.Hewn, Age, Used);
    }

    public float Up(float along)
    {
        float s = along - from - Landing, up = LandingUp;
        for (int k = 0; k < 3 && s > 0f; k++)
        {
            up += Mathf.Min(s, flight) * Slope;
            s -= flight + Rests;
        }
        return Mathf.Min(up, top);
    }

    public bool Climbs(float along)
    {
        float s = along - from - Landing;
        for (int k = 0; k < 3; k++)
        {
            if (s > 0f && s < flight) return true;
            s -= flight + Rests;
        }
        return false;
    }

    public float Outer(float along)
    {
        float k = Mathf.Clamp((along - from) / Step, 0f, outer.Length - 1.001f);
        int i = (int)k;
        return Mathf.Lerp(outer[i], outer[i + 1], k - i);
    }

    float[] Ledge()
    {
        int n = Mathf.CeilToInt((PastTheFirst - from) / Step) + 2;
        float[] raw = new float[n], least = new float[n], even = new float[n];
        for (int k = 0; k < n; k++)
        {
            float s = from + k * Step, up = Up(s);
            raw[k] = float.MaxValue;
            foreach (float under in new[] { 0.05f, 0.5f, 1.1f }) raw[k] = Mathf.Min(raw[k], walk.rock.Face(s, up - under));
        }
        for (int k = 0; k < n; k++)
        {
            least[k] = float.MaxValue;
            for (int j = Mathf.Max(0, k - 2); j <= Mathf.Min(n - 1, k + 2); j++) least[k] = Mathf.Min(least[k], raw[j]);
        }
        for (int k = 1; k < n; k++) least[k] = Mathf.Min(least[k], least[k - 1] + Steepest * Step);
        for (int k = n - 2; k >= 0; k--) least[k] = Mathf.Min(least[k], least[k + 1] + Steepest * Step);
        for (int k = 0; k < n; k++)
        {
            float sum = 0f, share = 0f;
            for (int j = -4; j <= 4; j++)
            {
                sum += (5 - Mathf.Abs(j)) * least[Mathf.Clamp(k + j, 0, n - 1)];
                share += 5 - Mathf.Abs(j);
            }
            even[k] = sum / share;
        }
        return even;
    }

    public IEnumerable<(float from, float to, float up, bool landing)> Treads()
    {
        yield return (from, from + Landing, LandingUp, true);
        float s = from + Landing, up = LandingUp;
        foreach (var step in steps.steps)
        {
            var at = steps.Point(step.along);
            float next = walk.line.Near(new Vector3(at.x, 0f, at.y)).x;
            if (next > s + 0.02f) yield return (s, next, up, false);
            (s, up) = (Mathf.Max(s, next), step.top);
        }
        yield return (s, -TopLevel, up, false);
        yield return (-TopLevel, PastTheFirst, top, false);
    }

    public void Lay(PlankFeet feet)
    {
        foreach (var (a, b, up, landing) in Treads())
        {
            Vector3 q(float along, float off) => walk.line.Place(along, up, off);
            float edgeA = a > -0.3f ? walk.Inner(0f) + 0.5f : Outer(a), edgeB = b > -0.3f ? walk.Inner(0f) + 0.5f : Outer(b);
            if (b <= -TopLevel + 0.01f)
            {
                feet.floors.Add(PlankFeet.Piece(q(a, Outer(a) - Wide + 0.25f), q(b, Outer(b) - Wide + 0.25f), q(b, Outer(b)), q(a, Outer(a)), true, landing));
                continue;
            }
            feet.floors.Add(PlankFeet.Piece(q(a, Outer(a) - Wide + 0.25f), q(b, Outer(b) - Wide + 0.25f), q(b, edgeB), q(a, edgeA), false));
        }
        feet.shoreFrom = from - 10f;
        feet.shoreEvery = 0.5f;
        feet.shore = new float[Mathf.CeilToInt((walk.length + 14f - feet.shoreFrom) / feet.shoreEvery)];
        for (int k = 0; k < feet.shore.Length; k++) feet.shore[k] = Mathf.Max(walk.rock.Face(feet.shoreFrom + k * feet.shoreEvery, -0.2f), walk.rock.Face(feet.shoreFrom + k * feet.shoreEvery, -1.2f));
    }
}

public sealed class StairCut : IRockShape
{
    const float Edge = 0.3f;

    readonly PlankStair stair;

    public Vector3 Lo { get; }
    public Vector3 Hi { get; }

    public StairCut(PlankStair stair)
    {
        this.stair = stair;
        var line = stair.walk.line;
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        for (float s = stair.from - Edge; s <= PlankStair.PastTheFirst + Edge; s += 0.5f)
            foreach (float off in new[] { stair.Outer(s) - PlankStair.Wide - Edge, stair.Outer(s) + PlankStair.OutTo })
            {
                var p = line.Place(s, 0f, off);
                (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
            }
        (lo.y, hi.y) = (PlankStair.LandingUp - 0.5f, stair.top + PlankStair.Roof + 0.3f);
        (Lo, Hi) = (lo, hi);
    }

    public float Into(Vector3 p)
    {
        var near = stair.walk.line.Near(p);
        float inner = stair.Outer(near.x) - PlankStair.Wide, off = near.y - inner, up = stair.Up(near.x) - (stair.Climbs(near.x) ? PlankStair.Sunk : 0.02f), over = p.y - up;
        if (over < -1f || over > 4f || off < -1f || near.x < stair.from - 1f || near.x > PlankStair.PastTheFirst + 1f) return -1f;
        float bent = Mathf.Max(0f, 0.8f - off), roof = PlankStair.Roof + (stair.Climbs(near.x) ? PlankStair.Sunk : 0f) - 0.55f * bent * bent, rough = 0.07f * BrokenCliffs.Noise(near.x * 1.3f, p.y * 1.7f, 71);
        float wall = Mathf.Min(off + rough, Mathf.Min(near.x - stair.from, PlankStair.PastTheFirst - near.x) + rough);
        return Mathf.Min(Mathf.Min(over, roof + rough - over), Mathf.Min(wall, PlankStair.OutTo - off));
    }
}

public sealed class RoomCut : IRockShape
{
    const float Before = 1.4f;

    readonly PlankRoom room;
    readonly Vector3 middle, on, out_;

    public Vector3 Lo { get; }
    public Vector3 Hi { get; }

    public RoomCut(PlankWalk walk, PlankRoom room)
    {
        this.room = room;
        middle = walk.line.Place(room.along, room.up, walk.rock.Face(room.along, room.up + 0.4f));
        (on, out_) = (walk.line.Onward(room.along), walk.line.Out(room.along));
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        for (int k = 0; k < 8; k++)
        {
            var p = middle + on * ((k & 1) == 0 ? -room.half - 0.2f : room.half + 0.2f) + out_ * ((k & 2) == 0 ? -room.deep - 0.2f : Before) + Vector3.up * ((k & 4) == 0 ? -0.1f : room.high + 0.2f);
            (lo, hi) = (Vector3.Min(lo, p), Vector3.Max(hi, p));
        }
        (Lo, Hi) = (lo, hi);
    }

    public float Into(Vector3 p)
    {
        var d = p - middle;
        float x = Mathf.Abs(Vector3.Dot(d, on)), deep = -Vector3.Dot(d, out_), y = d.y / room.high, rough = 0.06f * BrokenCliffs.Noise(Vector3.Dot(d, on) * 1.9f + deep * 0.7f, d.y * 2.1f, 72);
        float side = room.half - x;
        if (y > 0.55f)
        {
            float u = x / room.half, v = (y - 0.55f) / 0.45f;
            side = (1f - Mathf.Sqrt(u * u + v * v)) * room.half;
        }
        return Mathf.Min(Mathf.Min(d.y, side + rough), Mathf.Min(room.deep - deep + rough, Before + deep));
    }
}
