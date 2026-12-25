using System.Collections.Generic;
using UnityEngine;

// A flight for the camera of a film (tools/views/flying/, a view's way=<file>, ViewList and ViewTaker): a file of points, a line a point, "x y z speed hour" in metres, metres a second and hours, then what it may say besides: look=x:y:z a place looked at there (eased to and from), lead=<s> how far ahead along the way it looks, fov=<degrees>, bank=<times>. The way is a smooth line through the points, the speed and the hour eased from each to the next, the turns banked by how fast they turn. Every frame's eye is worked out before the first is drawn, sixty a second by the frame's number, so that no hitch of the machine is in the film and the same file is the same flight after every build.
public sealed class FilmWay
{
    public struct Eye
    {
        public Vector3 at;
        public Quaternion turn;
        public float hour, fov, speed;
    }

    public sealed class Point
    {
        public Vector3 at;
        public float speed, hour, fov = 60f, lead = 0.45f, bank = 1f;
        public Vector3? look;
    }

    public const float Rate = 60f, BankPerTurn = 0.62f, BankMost = 58f;
    const int StepsAPart = 96, StepsAFrame = 8, Longest = 60 * 60 * 5;
    const float PlaceEased = 9f, LookEased = 9f, BankEased = 16f;

    readonly List<Eye> eyes = new();

    public int Frames => eyes.Count;
    public float Seconds => Frames / Rate;

    public Eye At(int frame) => eyes[Mathf.Clamp(frame, 0, eyes.Count - 1)];

    public FilmWay(List<Point> points)
    {
        if (points.Count < 3) throw new System.FormatException("a way needs three points or more");
        var places = new List<Vector3>();
        var along = new List<float>();
        Flown(points, places, along);
        var at = Smooth(places, PlaceEased);
        var looks = new List<Vector3>();
        for (int f = 0; f < at.Count; f++) looks.Add(LookAt(points, along[f], at, f));
        looks = Smooth(looks, LookEased);
        var banks = Smooth(Banks(points, along, looks), BankEased);
        for (int f = 0; f < at.Count; f++)
        {
            var (a, b, share) = Between(points, along[f]);
            eyes.Add(new Eye
            {
                at = at[f],
                turn = Quaternion.LookRotation(looks[f].normalized, Vector3.up) * Quaternion.Euler(0f, 0f, banks[f].x),
                hour = Mathf.Lerp(a.hour, b.hour, share),
                fov = Mathf.Lerp(a.fov, b.fov, Mathf.SmoothStep(0f, 1f, share)),
                speed = (at[Mathf.Min(f + 1, at.Count - 1)] - at[Mathf.Max(f - 1, 0)]).magnitude * Rate * (f == 0 || f == at.Count - 1 ? 1f : 0.5f),
            });
        }
    }

    static (Point a, Point b, float share) Between(List<Point> points, float along)
    {
        int k = Mathf.Clamp((int)along, 0, points.Count - 2);
        return (points[k], points[k + 1], Mathf.Clamp01(along - k));
    }

    static Vector3 On(List<Point> points, int k, float t)
    {
        Vector3 b = points[k].at, c = points[k + 1].at, a = k > 0 ? points[k - 1].at : 2f * b - c, d = k + 2 < points.Count ? points[k + 2].at : 2f * c - b;
        float ab = Mathf.Sqrt((b - a).magnitude), bc = Mathf.Sqrt((c - b).magnitude), cd = Mathf.Sqrt((d - c).magnitude);
        Vector3 into = ((b - a) / ab - (c - a) / (ab + bc) + (c - b) / bc) * bc, outOf = ((c - b) / bc - (d - b) / (bc + cd) + (d - c) / cd) * bc;
        float tt = t * t, ttt = tt * t;
        return (2f * ttt - 3f * tt + 1f) * b + (ttt - 2f * tt + t) * into + (3f * tt - 2f * ttt) * c + (ttt - tt) * outOf;
    }

    static void Flown(List<Point> points, List<Vector3> places, List<float> along)
    {
        int k = 0;
        float gone = 0f;
        var lengths = Lengths(points, 0);
        for (int step = 0; places.Count < Longest; step++)
        {
            float whole = lengths[StepsAPart], share = Mathf.Clamp01(gone / whole), t = Share(lengths, gone);
            if (step % StepsAFrame == 0)
            {
                places.Add(On(points, k, t));
                along.Add(k + share);
            }
            gone += Mathf.Lerp(points[k].speed, points[k + 1].speed, Mathf.SmoothStep(0f, 1f, share)) / (Rate * StepsAFrame);
            while (gone >= lengths[StepsAPart])
            {
                gone -= lengths[StepsAPart];
                if (++k > points.Count - 2) return;
                lengths = Lengths(points, k);
            }
        }
    }

    static float[] Lengths(List<Point> points, int k)
    {
        var lengths = new float[StepsAPart + 1];
        var was = points[k].at;
        for (int i = 1; i <= StepsAPart; i++)
        {
            var now = On(points, k, i / (float)StepsAPart);
            lengths[i] = lengths[i - 1] + (now - was).magnitude;
            was = now;
        }
        return lengths;
    }

    static float Share(float[] lengths, float gone)
    {
        int i = 1;
        while (i < StepsAPart && lengths[i] < gone) i++;
        return (i - 1 + Mathf.InverseLerp(lengths[i - 1], lengths[i], gone)) / StepsAPart;
    }

    static Vector3 LookAt(List<Point> points, float along, List<Vector3> at, int f)
    {
        var (a, b, share) = Between(points, along);
        float ahead = Mathf.Lerp(a.lead, b.lead, share) * Rate;
        int last = at.Count - 1, to = Mathf.Min(f + Mathf.Max(1, Mathf.RoundToInt(ahead)), last), from = Mathf.Min(f, to - 1);
        var way = (at[to] - at[from]).normalized;
        Vector3 At(Point p) => p.look is { } look ? (look - at[f]).normalized : way;
        return Vector3.Slerp(At(a), At(b), Mathf.SmoothStep(0f, 1f, share)).normalized;
    }

    static List<Vector3> Banks(List<Point> points, List<float> along, List<Vector3> looks)
    {
        var banks = new List<Vector3>();
        for (int f = 0; f < looks.Count; f++)
        {
            Vector3 was = looks[Mathf.Max(f - 1, 0)], next = looks[Mathf.Min(f + 1, looks.Count - 1)];
            float turned = Vector3.SignedAngle(new Vector3(was.x, 0f, was.z), new Vector3(next.x, 0f, next.z), Vector3.up) * Rate * 0.5f;
            var (a, b, share) = Between(points, along[f]);
            banks.Add(new Vector3(-Mathf.Clamp(turned * BankPerTurn * Mathf.Lerp(a.bank, b.bank, share), -BankMost, BankMost), 0f, 0f));
        }
        return banks;
    }

    static List<Vector3> Smooth(List<Vector3> v, float frames)
    {
        int reach = Mathf.CeilToInt(frames * 3f), last = v.Count - 1;
        var smooth = new List<Vector3>(v.Count);
        for (int f = 0; f < v.Count; f++)
        {
            var sum = Vector3.zero;
            float whole = 0f;
            for (int k = -reach; k <= reach; k++)
            {
                float w = Mathf.Exp(-0.5f * k * k / (frames * frames));
                int i = f + k;
                sum += w * (i < 0 ? 2f * v[0] - v[Mathf.Min(-i, last)] : i > last ? 2f * v[last] - v[Mathf.Max(2 * last - i, 0)] : v[i]);
                whole += w;
            }
            smooth.Add(sum / whole);
        }
        return smooth;
    }
}
