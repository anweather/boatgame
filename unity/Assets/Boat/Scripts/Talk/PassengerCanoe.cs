using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// The village's own canoe with somebody who sails along (-somebody-comes, PassengerVoyage): out to a ship that lies too far off to swim to, or in from her, and over the water next morning when the crew has no boat that can take them (far). One of the village walks to where she lies on the beach, pushes her down the sand, steps in and paddles to her end, and when she leaves it all goes the same way back; so where she is at any second comes from when they set out and when they turned (Gone), and every machine and a late friend have her in the same place. Its points are from her place on the beach to where she floats (wet) and on to her end.
public enum CanoeStage { WalksToHer, Pushes, StepsIn, Paddles, AtTheEnd, Ashore }

public sealed class PassengerCanoe
{
    public const float PaddlesAt = 1.7f, PushesAt = 0.7f, StepsInFor = 3f, ClimbsFor = 6f, FloatFrom = 5.5f, FloatOut = 1.75f;
    public const int MostPoints = 60;
    public const double NotYet = double.PositiveInfinity;

    public int shore, paddler, rider = PassengerTold.Nobody, wet;
    public string name = "";
    public double began, leaves = NotYet;
    public float walk, homeTurn, length = 4.6f, side = 1f;
    public bool far;
    public readonly List<Vector2> points = new();

    float Metres(int from, int to)
    {
        float all = 0f;
        for (int i = from + 1; i <= to; i++) all += (points[i] - points[i - 1]).magnitude;
        return all;
    }

    public bool HasAFloat => length > FloatFrom;

    public Vector2 Home => points[0];

    public Vector2 Afloat => points[wet];

    public Vector2 End => points[points.Count - 1];

    public float Sand => Metres(0, wet);

    public float Water => Metres(wet, points.Count - 1);

    public float AfloatAfter => walk + Sand / PushesAt;

    public float Paddling => Water / PaddlesAt;

    public float Reaches => AfloatAfter + StepsInFor + Paddling;

    float Turned => Mathf.Clamp((float)(leaves - began), 0f, Reaches);

    public bool GoesBack(double world) => world >= leaves;

    public float Gone(double world) => GoesBack(world) ? Mathf.Max(0f, Turned - (float)(world - leaves)) : Mathf.Clamp((float)(world - began), 0f, Reaches);

    public bool Over(double world) => leaves < NotYet && world - leaves >= Turned;

    public bool IsThere(double world) => !GoesBack(world) && world - began >= Reaches;

    public bool InTheWater(double world) => Gone(world) > AfloatAfter;

    public bool OutOfSight(double world) => far && Gone(world) >= Reaches - 0.01f;

    public CanoeStage StageAt(double world)
    {
        float gone = Gone(world);
        if (gone < walk) return CanoeStage.WalksToHer;
        if (gone < AfloatAfter) return CanoeStage.Pushes;
        if (gone < AfloatAfter + StepsInFor) return CanoeStage.StepsIn;
        return gone < Reaches ? CanoeStage.Paddles : CanoeStage.AtTheEnd;
    }

    public float MetresGone(double world)
    {
        float gone = Gone(world);
        return gone < walk ? 0f : gone < AfloatAfter ? (gone - walk) * PushesAt : Sand + Mathf.Max(0f, gone - AfloatAfter - StepsInFor) * PaddlesAt;
    }

    public (Vector2 at, Vector2 way) Along(float metres)
    {
        for (int i = 1; i < points.Count; i++)
        {
            var step = points[i] - points[i - 1];
            float far = step.magnitude;
            if (metres <= far || i == points.Count - 1) return (points[i - 1] + step * (far > 0f ? Mathf.Clamp01(metres / far) : 1f), far > 0f ? step / far : Vector2.up);
            metres -= far;
        }
        return (points[0], Vector2.up);
    }

    public PassengerCanoe SetsOut(int rider, double world, double leaves)
    {
        var c = new PassengerCanoe { shore = shore, paddler = paddler, rider = rider, wet = wet, name = name, began = world, leaves = leaves, walk = walk, homeTurn = homeTurn, length = length, side = side, far = far };
        c.points.AddRange(points);
        return c;
    }

    public void TurnsBack(double world) => leaves = System.Math.Min(leaves, world);

    static string N(double x) => x.ToString("0.##", CultureInfo.InvariantCulture);

    public void Write(StringBuilder sb)
    {
        sb.Append("canoe ").Append(shore).Append(' ').Append(paddler).Append(' ').Append(rider).Append(' ').Append(N(began)).Append(' ').Append(leaves == NotYet ? "-" : N(leaves)).Append(' ').Append(N(walk)).Append(' ').Append(N(homeTurn)).Append(' ').Append(N(length)).Append(' ').Append(side < 0f ? -1 : 1).Append(' ').Append(far ? 1 : 0).Append(' ').Append(wet).Append(' ').Append(points.Count);
        foreach (var p in points) sb.Append(' ').Append(N(p.x)).Append(' ').Append(N(p.y));
        sb.Append(' ').Append(name).Append('\n');
    }

    public static PassengerCanoe Read(string[] w, System.Func<string, int> whole, System.Func<string, double> number)
    {
        const int Before = 13;
        if (w.Length < Before) return null;
        int many = whole(w[12]);
        if (many < 2 || many > MostPoints || w.Length < Before + 2 * many + 1) return null;
        var c = new PassengerCanoe { shore = whole(w[1]), paddler = whole(w[2]), rider = whole(w[3]), began = number(w[4]), leaves = w[5] == "-" ? NotYet : number(w[5]), walk = (float)number(w[6]), homeTurn = (float)number(w[7]), length = (float)number(w[8]), side = (float)number(w[9]), far = w[10] == "1", wet = whole(w[11]) };
        for (int i = 0; i < many; i++) c.points.Add(new Vector2((float)number(w[Before + 2 * i]), (float)number(w[Before + 2 * i + 1])));
        for (int i = Before + 2 * many; i < w.Length; i++) c.name += c.name.Length > 0 ? " " + w[i] : w[i];
        return c.shore is PassengerShores.Home or PassengerShores.Near && c.wet > 0 && c.wet < many && c.paddler >= 0 ? c : null;
    }
}
