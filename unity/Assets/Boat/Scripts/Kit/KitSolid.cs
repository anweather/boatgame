using UnityEngine;

// One plain shape a building kit part is drawn from (C31, D18): a box, a gable's prism, a pyramid, a round post, a cone, a dome, or the kit's thatch, with its look, its place, size and turn in a plot's frame (x along the street, z back from it, y up from the ground), the part it belongs to and the triangles it costs, and in a bone look how its bone is drawn (BoneForm: fitted as the look's bone, a dressed block drawn plain, a vertebra laid along one of its axes, or, in a worn or an oiled bone look, the rib or the whole vertebra itself); the points it reaches, for the plot's bounds and the sheet's pictures.
public enum KitPart { Post, Beam, Lashing, Plank, Decking, Pitch, Panel, Footing, Floor, Tub, Wall, FlatRoof, ShingleRoof, Arch, Stair, Bridge, Tower, Screen }

public enum SolidShape { Box, Prism, Pyramid, Round, Cone, Dome, Thatch, RoundThatch, Smooth }

public enum BoneForm { Fitted, Plain, AlongX, AlongY, AlongZ, Rib, Whole, InARow, OverARow, InTheGround }

public readonly struct KitSolid
{
    public readonly SolidShape shape;
    public readonly string look;
    public readonly int part;
    public readonly Vector3 at, size;
    public readonly Quaternion turn;
    public readonly int tris;
    public readonly float course;
    public readonly BoneForm bone;

    public KitSolid(SolidShape shape, string look, int part, Vector3 at, Vector3 size, Quaternion turn, int tris, float course = 0f, BoneForm bone = BoneForm.Fitted)
    {
        this.shape = shape;
        this.look = look;
        this.part = part;
        this.at = at;
        this.size = size;
        this.turn = turn;
        this.tris = tris > 0 ? tris : KitCost.Of(shape);
        this.course = course;
        this.bone = bone;
    }

    public KitSolid Moved(Quaternion by, Vector3 to, int newPart) =>
        new KitSolid(shape, look, newPart, to + by * at, size, by * turn, tris, course, bone);

    public KitSolid Looked(string other) => new KitSolid(shape, other, part, at, size, turn, tris, course, bone);

    public Vector3[] Points()
    {
        var local = Local(shape);
        var p = new Vector3[local.Length];
        for (int i = 0; i < local.Length; i++) p[i] = at + turn * Vector3.Scale(local[i], size);
        return p;
    }

    public void Bounds(out Vector3 lo, out Vector3 hi)
    {
        var p = Points();
        lo = p[0];
        hi = p[0];
        for (int i = 1; i < p.Length; i++)
        {
            lo = Vector3.Min(lo, p[i]);
            hi = Vector3.Max(hi, p[i]);
        }
    }

    static readonly Vector3[] box = Corners(), prism = PrismPoints(), pyramid = PyramidPoints(), round = RoundPoints(false), cone = RoundPoints(true), dome = DomePoints();

    static Vector3[] Local(SolidShape s) => s switch
    {
        SolidShape.Prism => prism,
        SolidShape.Pyramid or SolidShape.Thatch => pyramid,
        SolidShape.Round or SolidShape.Smooth => round,
        SolidShape.Cone or SolidShape.RoundThatch => cone,
        SolidShape.Dome => dome,
        _ => box,
    };

    static Vector3[] Corners()
    {
        var c = new Vector3[8];
        for (int i = 0; i < 8; i++) c[i] = new Vector3((i & 1) == 0 ? -0.5f : 0.5f, (i & 2) == 0 ? -0.5f : 0.5f, (i & 4) == 0 ? -0.5f : 0.5f);
        return c;
    }

    static Vector3[] PrismPoints() => new[]
    {
        new Vector3(-0.5f, -0.5f, -0.5f), new Vector3(0.5f, -0.5f, -0.5f), new Vector3(0f, 0.5f, -0.5f),
        new Vector3(-0.5f, -0.5f, 0.5f), new Vector3(0.5f, -0.5f, 0.5f), new Vector3(0f, 0.5f, 0.5f),
    };

    static Vector3[] PyramidPoints() => new[]
    {
        new Vector3(-0.5f, -0.5f, -0.5f), new Vector3(0.5f, -0.5f, -0.5f), new Vector3(-0.5f, -0.5f, 0.5f), new Vector3(0.5f, -0.5f, 0.5f), new Vector3(0f, 0.5f, 0f),
    };

    const int Ring = 12;

    static Vector3[] RoundPoints(bool pointed)
    {
        var p = new Vector3[pointed ? Ring + 1 : Ring * 2];
        for (int i = 0; i < Ring; i++)
        {
            float a = 2f * Mathf.PI * i / Ring;
            float x = 0.5f * Mathf.Cos(a), z = 0.5f * Mathf.Sin(a);
            p[i] = new Vector3(x, -0.5f, z);
            if (!pointed) p[Ring + i] = new Vector3(x, 0.5f, z);
        }
        if (pointed) p[Ring] = new Vector3(0f, 0.5f, 0f);
        return p;
    }

    static Vector3[] DomePoints()
    {
        const int rings = 4;
        var p = new Vector3[Ring * rings + 1];
        for (int r = 0; r < rings; r++)
        {
            float up = Mathf.PI * 0.5f * r / rings;
            for (int i = 0; i < Ring; i++)
            {
                float a = 2f * Mathf.PI * i / Ring;
                p[r * Ring + i] = new Vector3(0.5f * Mathf.Cos(up) * Mathf.Cos(a), -0.5f + Mathf.Sin(up), 0.5f * Mathf.Cos(up) * Mathf.Sin(a));
            }
        }
        p[Ring * rings] = new Vector3(0f, 0.5f, 0f);
        return p;
    }
}

public static class KitCost
{
    public const int RoundSides = 8, SmoothSides = 16, DomeSides = 12, DomeRings = 4;
    public const int ThatchFourSided = 3252, ThatchRound = 3968;

    public static int Block(SolidShape s) => s switch
    {
        SolidShape.Dome => 24,
        SolidShape.Round or SolidShape.Smooth => 20,
        SolidShape.Cone or SolidShape.RoundThatch => 10,
        SolidShape.Thatch => 6,
        _ => Of(s),
    };

    public static int Of(SolidShape s) => s switch
    {
        SolidShape.Box => 12,
        SolidShape.Prism => 8,
        SolidShape.Pyramid => 6,
        SolidShape.Round => RoundSides * 2 + (RoundSides - 2) * 2,
        SolidShape.Smooth => SmoothSides * 2 + (SmoothSides - 2) * 2,
        SolidShape.Cone => RoundSides + RoundSides - 2,
        SolidShape.Dome => DomeSides * DomeRings * 2 + DomeSides - 2,
        SolidShape.Thatch => ThatchFourSided,
        SolidShape.RoundThatch => ThatchRound,
        _ => 12,
    };
}
