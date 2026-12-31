using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// A way between a boat and a place ashore as somebody who sails along goes it (-somebody-comes; found by StepsAshore, told with the rest in PassengerTold): point after point in the scene's or the world's metres, each with how one comes to it, walking, wading, swimming, in one jump or climbing up a ledge, and how long each takes them. Turned round it is the way back.
public enum ShoreMove { Walks, Wades, Swims, Jumps, Climbs }

public enum ShoreNo { None, Steep, Far, Grown }

public sealed class ShoreWay
{
    public const float WadesAt = 0.6f, SwimsAt = 0.9f, JumpsFor = 0.75f, ClimbsFor = 1.6f;
    public const int MostPoints = 200;

    public readonly List<(Vector2 at, ShoreMove how)> points = new();

    public Vector2 From => points[0].at;

    public Vector2 To => points[points.Count - 1].at;

    static float Seconds(float metres, ShoreMove how, float pace) => how switch
    {
        ShoreMove.Jumps => JumpsFor,
        ShoreMove.Climbs => ClimbsFor,
        ShoreMove.Swims => metres / SwimsAt,
        ShoreMove.Wades => metres / (pace * WadesAt),
        _ => metres / pace,
    };

    public float Lasts(float pace)
    {
        float all = 0f;
        for (int i = 1; i < points.Count; i++) all += Seconds((points[i].at - points[i - 1].at).magnitude, points[i].how, pace);
        return all;
    }

    public (Vector2 at, Vector2 from, Vector2 to, ShoreMove how, float share) At(float seconds, float pace)
    {
        for (int i = 1; i < points.Count; i++)
        {
            var (a, b) = (points[i - 1].at, points[i].at);
            float takes = Seconds((b - a).magnitude, points[i].how, pace);
            if (seconds < takes || i == points.Count - 1)
            {
                float share = takes > 0f ? Mathf.Clamp01(seconds / takes) : 1f;
                return (Vector2.Lerp(a, b, share), a, b, points[i].how, share);
            }
            seconds -= takes;
        }
        return (From, From, From, ShoreMove.Walks, 1f);
    }

    public float ChangedAt(float seconds, float pace)
    {
        float gone = 0f, changed = float.NegativeInfinity;
        for (int i = 1; i < points.Count && gone <= seconds; i++)
        {
            if (i > 1 && points[i].how != points[i - 1].how) changed = gone;
            gone += Seconds((points[i].at - points[i - 1].at).magnitude, points[i].how, pace);
        }
        return changed;
    }

    public ShoreWay Back()
    {
        var back = new ShoreWay();
        for (int i = points.Count - 1; i >= 0; i--) back.points.Add((points[i].at, i == points.Count - 1 ? ShoreMove.Walks : points[i + 1].how));
        return back;
    }

    public ShoreWay Moved(System.Func<Vector2, Vector2> to)
    {
        var moved = new ShoreWay();
        foreach (var (at, how) in points) moved.points.Add((to(at), how));
        return moved;
    }

    public static ShoreWay Read(string[] words, System.Func<string, float> number)
    {
        if (words.Length < 4 || words.Length > 3 * MostPoints + 1 || words.Length % 3 != 1) return null;
        var way = new ShoreWay();
        for (int k = 1; k < words.Length; k += 3)
        {
            if (words[k + 2].Length != 1 || words[k + 2][0] < '0' || words[k + 2][0] > '4') return null;
            way.points.Add((new Vector2(number(words[k]), number(words[k + 1])), (ShoreMove)(words[k + 2][0] - '0')));
        }
        return way;
    }

    public void Write(StringBuilder sb, string name)
    {
        sb.Append(name);
        foreach (var (at, how) in points) sb.Append(' ').Append(at.x.ToString("0.##", CultureInfo.InvariantCulture)).Append(' ').Append(at.y.ToString("0.##", CultureInfo.InvariantCulture)).Append(' ').Append((int)how);
        sb.Append('\n');
    }
}
