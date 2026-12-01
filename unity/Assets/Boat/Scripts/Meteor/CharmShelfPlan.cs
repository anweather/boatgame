using System.Collections.Generic;
using UnityEngine;

// The charm board's plan (X22; the user, 2026-11-30: "You pull something off it and you get a copy of the charm", and "a board with pegs ... a symbol above it showing the spell"): a board of planks standing on two legs, a peg for each kind of charm (Kinds: the meteor, the big wave, the lightning strike and the iceberg) with its symbol above it in plain painted shapes that read from a few metres, where it stands at home (by the village's dock's foot, across the path from the mast) and in the ship's cabin (against the cabin's fore wall, past the beds, its front aft), and how a charm let go lasts: on a deck or the ground it fades after LaidLasts seconds, over the water it sinks in SinksFor. A kind gives a charm only once CharmHands can make its copy (the meteor, the wave and the lightning now); the iceberg's peg stands ready. The board's frame: +x along it to the right as it is faced, -z the way its front faces, its foot's middle at y = 0, the board's face at z = 0; a symbol's marks are in its square, +x right and +y up as seen, half a side 0.5. CharmShelfTests (core) hold its rules.
public static class CharmShelfPlan
{
    public static readonly string[] Kinds = { "meteor", "wave", "lightning", "iceberg" };

    public enum Paint { Fire, Spark, Sea, Foam, Ice }

    public readonly struct Mark
    {
        public readonly bool round;
        public readonly Vector2 from, to;
        public readonly float thick;
        public readonly Paint paint;

        public Mark(bool round, Vector2 from, Vector2 to, float thick, Paint paint)
        {
            this.round = round;
            this.from = from;
            this.to = to;
            this.thick = thick;
            this.paint = paint;
        }

        public static Mark Bar(float fx, float fy, float tx, float ty, float thick, Paint paint) => new Mark(false, new Vector2(fx, fy), new Vector2(tx, ty), thick, paint);

        public static Mark Ball(float x, float y, float size, Paint paint) => new Mark(true, new Vector2(x, y), new Vector2(x, y), size, paint);

        public float Reach => round ? Mathf.Max(Mathf.Abs(from.x), Mathf.Abs(from.y)) + thick * 0.5f : Mathf.Max(Mathf.Max(Mathf.Abs(from.x), Mathf.Abs(from.y)), Mathf.Max(Mathf.Abs(to.x), Mathf.Abs(to.y))) + thick * 0.5f;
    }

    public const float Long = 1.2f, BoardLow = 0.8f, BoardHigh = 1.62f, Board = 0.04f, Deep = 0.2f, StoneSize = 0.14f;
    public const float PegHigh = 1.02f, PegOut = 0.13f, PegThick = 0.028f, SymbolHigh = 1.36f, SymbolSize = 0.24f, SymbolOut = 0.015f, SymbolDeep = 0.025f;
    public const float LaidLasts = 120f, FadesOver = 3f, SinksFor = 2.5f, SinksTo = 1.5f;
    public const float FromTheDockAlong = 1.2f, FromTheDockAside = 1.4f, LeastHigh = 0.2f, FromTheForeWall = 0.12f;

    public static float SlotApart => Long / Mathf.Max(Kinds.Length, 1);

    public static float SlotX(int i) => (i - (Kinds.Length - 1) * 0.5f) * SlotApart;

    public static Vector3 Peg(int i) => new Vector3(SlotX(i), PegHigh, -PegOut);

    public static Vector3 Slot(int i) => new Vector3(SlotX(i), PegHigh + PegThick * 0.5f + StoneSize * 0.4f, -(PegOut - StoneSize * 0.45f));

    public static Vector3 SymbolAt(int i) => new Vector3(SlotX(i), SymbolHigh, -SymbolOut);

    public static IReadOnlyList<Mark> Symbol(string kind) => kind switch
    {
        "meteor" => new[]
        {
            Mark.Bar(-0.42f, 0.42f, 0.1f, -0.1f, 0.08f, Paint.Spark),
            Mark.Bar(-0.3f, 0.12f, 0.05f, -0.15f, 0.1f, Paint.Fire),
            Mark.Bar(-0.12f, 0.36f, 0.12f, 0.02f, 0.1f, Paint.Fire),
            Mark.Ball(0.16f, -0.16f, 0.42f, Paint.Fire),
        },
        "wave" => new[]
        {
            Mark.Bar(-0.46f, -0.38f, 0.46f, -0.38f, 0.14f, Paint.Sea),
            Mark.Bar(-0.4f, -0.36f, -0.22f, 0.1f, 0.15f, Paint.Sea),
            Mark.Bar(-0.24f, 0.08f, 0.0f, 0.34f, 0.15f, Paint.Sea),
            Mark.Bar(-0.02f, 0.34f, 0.3f, 0.32f, 0.15f, Paint.Sea),
            Mark.Bar(0.28f, 0.34f, 0.38f, 0.1f, 0.13f, Paint.Sea),
            Mark.Ball(0.3f, 0.04f, 0.16f, Paint.Foam),
        },
        "lightning" => new[]
        {
            Mark.Bar(0.24f, 0.46f, -0.14f, 0.02f, 0.13f, Paint.Spark),
            Mark.Bar(-0.16f, 0.02f, 0.16f, 0.02f, 0.13f, Paint.Spark),
            Mark.Bar(0.14f, 0.02f, -0.24f, -0.46f, 0.13f, Paint.Spark),
        },
        "iceberg" => new[]
        {
            Mark.Bar(-0.3f, -0.2f, 0.0f, 0.4f, 0.2f, Paint.Ice),
            Mark.Bar(0.0f, 0.4f, 0.28f, -0.2f, 0.2f, Paint.Ice),
            Mark.Bar(-0.24f, -0.12f, 0.22f, -0.12f, 0.22f, Paint.Ice),
            Mark.Bar(-0.47f, -0.3f, 0.47f, -0.3f, 0.1f, Paint.Sea),
        },
        _ => new Mark[0],
    };

    public static Color PaintOf(Paint p) => p switch
    {
        Paint.Fire => new Color(0.95f, 0.38f, 0.08f, 1f),
        Paint.Spark => new Color(1f, 0.84f, 0.2f, 1f),
        Paint.Sea => new Color(0.12f, 0.38f, 0.68f, 1f),
        Paint.Foam => new Color(0.92f, 0.96f, 1f, 1f),
        _ => new Color(0.78f, 0.9f, 0.97f, 1f),
    };

    public static (Vector3 foot, Vector3 front) Home(Vector2 dockFrom, Vector2 toSea, float dockWidth, System.Func<Vector2, float> height)
    {
        var way = new Vector3(toSea.x, 0f, toSea.y).normalized;
        var side = new Vector3(way.z, 0f, -way.x);
        var foot = new Vector3(dockFrom.x, 0f, dockFrom.y) - way * FromTheDockAlong - side * (dockWidth * 0.5f + FromTheDockAside);
        float low = float.MaxValue;
        for (int end = -1; end <= 1; end += 2)
        {
            var at = foot + way * (end * Long * 0.5f);
            low = Mathf.Min(low, height(new Vector2(at.x, at.z)));
        }
        foot.y = Mathf.Max(low, LeastHigh);
        return (foot, side);
    }

    public static (Vector3 foot, Vector3 front) Cabin(float floor, float foreWall) => (new Vector3(0f, floor, foreWall - FromTheForeWall - Deep * 0.5f), Vector3.back);

    public static float Shown(float laidFor) => Mathf.Clamp01((LaidLasts - laidFor) / FadesOver);

    public static float Sunk(float sinkingFor) => Mathf.Clamp01(sinkingFor / SinksFor) * SinksTo;
}
