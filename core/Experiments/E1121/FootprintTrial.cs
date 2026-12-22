// The experiment's Trial copy of a plain house's footprint: four given corners in the order front A, front B, back B, back A (A the end earlier along the lane) instead of the kit's rectangle; walls between consecutive corners, the ridge level along the line joining the two gables' midpoints, each gable's slopes meeting it, with its gables to the street or its eaves to the street.
using System.Collections.Generic;
using UnityEngine;

public enum RidgeTrial { GableToStreet, EavesToStreet }

public enum FaceTrial { Front, SideB, Back, SideA, Gable, Roof, Opening }

public readonly struct TriangleTrial
{
    public readonly Vector3 a, b, c;
    public readonly Color colour;
    public readonly int id;
    public readonly FaceTrial face;

    public TriangleTrial(Vector3 a, Vector3 b, Vector3 c, Color colour, int id, FaceTrial face)
    {
        this.a = a;
        this.b = b;
        this.c = c;
        this.colour = colour;
        this.id = id;
        this.face = face;
    }
}

public sealed class FootprintTrial
{
    public const float Below = 0.6f, Opening = 0.03f, GableRise = 0.8f, EavesRise = 0.42f;
    public static readonly Color Dark = new Color(0.16f, 0.14f, 0.13f), Straw = new Color(0.78f, 0.66f, 0.38f), Slate = new Color(0.42f, 0.4f, 0.42f);

    public readonly Vector2 frontA, frontB, backB, backA;
    public readonly float floor, eaves, rise;
    public readonly RidgeTrial ridge;
    public readonly Color wall;
    public readonly int id;

    public FootprintTrial(Vector2 frontA, Vector2 frontB, Vector2 backB, Vector2 backA, float floor, float eaves, float rise, RidgeTrial ridge, Color wall, int id)
    {
        this.frontA = frontA;
        this.frontB = frontB;
        this.backB = backB;
        this.backA = backA;
        this.floor = floor;
        this.eaves = eaves;
        this.rise = rise;
        this.ridge = ridge;
        this.wall = wall;
        this.id = id;
    }

    public static FootprintTrial Rectangle(Vector2 frontMiddle, Vector2 front, float width, float depth, float floor, float eaves, RidgeTrial ridge, Color wall, int id, Vector2 along)
    {
        var side = new Vector2(front.y, -front.x);
        if (Vector2.Dot(side, along) < 0f) side = -side;
        var a = frontMiddle - side * width * 0.5f;
        var b = frontMiddle + side * width * 0.5f;
        return new FootprintTrial(a, b, b - front * depth, a - front * depth, floor, eaves, RiseFor(ridge, width, depth), ridge, wall, id);
    }

    public static float RiseFor(RidgeTrial ridge, float width, float depth) => ridge == RidgeTrial.GableToStreet ? width * GableRise : depth * EavesRise;

    public FootprintTrial With(Vector2 frontA, Vector2 frontB, Vector2 backB, Vector2 backA) => new FootprintTrial(frontA, frontB, backB, backA, floor, eaves, rise, ridge, wall, id);

    public FootprintTrial Squared()
    {
        var f = Front;
        float d = Depth;
        return With(frontA, frontB, frontB - f * d, frontA - f * d);
    }

    public Vector2 Front
    {
        get
        {
            var along = (frontB - frontA).normalized;
            var n = new Vector2(-along.y, along.x);
            return Vector2.Dot(n, (frontA + frontB) * 0.5f - (backA + backB) * 0.5f) >= 0f ? n : -n;
        }
    }

    public float Depth => Vector2.Dot((frontA + frontB) * 0.5f - (backA + backB) * 0.5f, Front);

    public float FrontWidth => (frontB - frontA).magnitude;

    public float SkewA => Vector2.SignedAngle(-Front, backA - frontA);

    public float SkewB => Vector2.SignedAngle(-Front, backB - frontB);

    public float SkewOf(FaceTrial face) => face == FaceTrial.SideA ? Mathf.Abs(SkewA) : face == FaceTrial.SideB ? Mathf.Abs(SkewB) : 0f;

    public float Skew => Mathf.Max(Mathf.Abs(SkewA), Mathf.Abs(SkewB));

    public Vector2[] Corners => new[] { frontA, frontB, backB, backA };

    public bool Contains(Vector2 q)
    {
        var c = Corners;
        int sign = 0;
        for (int k = 0; k < 4; k++)
        {
            var e = c[(k + 1) % 4] - c[k];
            float len = e.magnitude;
            if (len < 1e-6f) continue;
            float cross = (e.x * (q.y - c[k].y) - e.y * (q.x - c[k].x)) / len;
            if (Mathf.Abs(cross) <= 1e-3f) continue;
            int s = cross > 0f ? 1 : -1;
            if (sign == 0) sign = s;
            else if (s != sign) return false;
        }
        return true;
    }

    Vector3 At(Vector2 p, float y) => new Vector3(p.x, floor + y, p.y);

    public (Vector2 from, Vector2 to) RidgeLine => ridge == RidgeTrial.GableToStreet ? ((frontA + frontB) * 0.5f, (backA + backB) * 0.5f) : ((frontA + backA) * 0.5f, (frontB + backB) * 0.5f);

    public float Top => eaves + rise;

    public List<(Vector3 a, Vector3 b, Vector3 c, Vector3 d)> Slopes()
    {
        var (r0, r1) = RidgeLine;
        Vector3 R0 = At(r0, Top), R1 = At(r1, Top);
        if (ridge == RidgeTrial.GableToStreet)
            return new List<(Vector3, Vector3, Vector3, Vector3)> { (At(frontA, eaves), At(backA, eaves), R1, R0), (At(backB, eaves), At(frontB, eaves), R0, R1) };
        return new List<(Vector3, Vector3, Vector3, Vector3)> { (At(frontB, eaves), At(frontA, eaves), R0, R1), (At(backA, eaves), At(backB, eaves), R1, R0) };
    }

    public float Warp
    {
        get
        {
            float most = 0f;
            foreach (var (a, b, c, d) in Slopes())
            {
                var n = Vector3.Cross(b - a, c - a).normalized;
                most = Mathf.Max(most, Mathf.Abs(Vector3.Dot(d - a, n)));
            }
            return most;
        }
    }

    public float Fold
    {
        get
        {
            float most = 0f;
            foreach (var (a, b, c, d) in Slopes())
            {
                var n1 = Vector3.Cross(b - a, c - a).normalized;
                var n2 = Vector3.Cross(c - a, d - a).normalized;
                most = Mathf.Max(most, Vector3.Angle(n1, n2));
            }
            return most;
        }
    }

    public (float atA, float atB) GablePitches()
    {
        float Pitch(Vector2 p, Vector2 q) => Mathf.Atan2(rise, (q - p).magnitude * 0.5f) * Mathf.Rad2Deg;
        return ridge == RidgeTrial.GableToStreet ? (Pitch(frontA, frontB), Pitch(backA, backB)) : (Pitch(frontA, backA), Pitch(frontB, backB));
    }

    public List<TriangleTrial> Mesh(bool openings = true)
    {
        var t = new List<TriangleTrial>();
        var c = Corners;
        for (int k = 0; k < 4; k++)
        {
            Vector2 p = c[k], q = c[(k + 1) % 4];
            Quad(t, At(p, -Below), At(q, -Below), At(q, eaves), At(p, eaves), wall, (FaceTrial)k);
        }
        var (r0, r1) = RidgeLine;
        Vector3 R0 = At(r0, Top), R1 = At(r1, Top);
        var roof = ridge == RidgeTrial.GableToStreet ? Straw : Slate;
        if (ridge == RidgeTrial.GableToStreet)
        {
            t.Add(new TriangleTrial(At(frontA, eaves), At(frontB, eaves), R0, wall, id, FaceTrial.Front));
            t.Add(new TriangleTrial(At(backB, eaves), At(backA, eaves), R1, wall, id, FaceTrial.Back));
        }
        else
        {
            t.Add(new TriangleTrial(At(backA, eaves), At(frontA, eaves), R0, wall, id, FaceTrial.SideA));
            t.Add(new TriangleTrial(At(frontB, eaves), At(backB, eaves), R1, wall, id, FaceTrial.SideB));
        }
        foreach (var (a, b, cc, d) in Slopes()) Quad(t, a, b, cc, d, roof, FaceTrial.Roof);
        if (openings) Openings(t);
        return t;
    }

    void Quad(List<TriangleTrial> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color colour, FaceTrial face)
    {
        t.Add(new TriangleTrial(a, b, c, colour, id, face));
        t.Add(new TriangleTrial(a, c, d, colour, id, face));
    }

    void Openings(List<TriangleTrial> t)
    {
        var along = (frontB - frontA) / FrontWidth;
        var outward = Front * Opening;
        float w = FrontWidth;
        void Hole(float from, float wide, float lo, float hi)
        {
            var p = frontA + along * from + outward;
            var q = p + along * wide;
            Quad(t, At(p, lo), At(q, lo), At(q, hi), At(p, hi), Dark, FaceTrial.Opening);
        }
        Hole(w * 0.5f - 0.55f, 1.1f, 0f, 2.1f);
        for (float y = 0.9f; y + 1.1f < eaves - 0.2f; y += KitBuildings.Storey)
        {
            Hole(w * 0.18f, 0.8f, y, y + 1.1f);
            Hole(w * 0.82f - 0.8f, 0.8f, y, y + 1.1f);
        }
    }
}
