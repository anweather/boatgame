// A great old banyan as a shape (#1555), from numbers, by the forest trees' way (ForestShapes: colours, the flora palette's, and sway in the vertices): a ring of trunk strands leaning together over a room a body walks into by two gaps, one trunk above them, limbs spreading from it, pillars of its own roots let down from the limbs to the ground and thin roots that have not reached it, and a wide flat crown; whole, plain and as a block. Its feet are set on the ground it is given, so it stands on a slope; what a body meets (its strands and pillars) is handed out too.
using System.Collections.Generic;
using UnityEngine;

public static class GreatTreeShape
{
    public const float High = HomePlaces.TreeHigh, CrownFrom = 12f, CrownReach = 12f, RoomReach = 1.9f, StrandRing = 2.45f, StrandsMeet = 7.5f, DoorHalf = 24f, SecondDoor = 160f, HeadRoom = 2.4f;
    public const float PillarsFrom = 4.6f, PillarsTo = 6.6f, Sunk = 0.5f;
    public const int Strands = 15, Pillars = 11, Hanging = 9, Limbs = 9, Heaps = 88;
    static FloraColours Library => FloraPalette.Of(FloraKind.TropicalAlmond);

    static Color Plain(Color c, float shade) => new(c.r * shade, c.g * shade, c.b * shade, 0f);

    static Color Dark(float shade) => Plain(Library.mid, 0.7f * shade);

    static Color Lit(float shade) => Plain(Library.sunlit, 0.75f * shade);

    public enum Level { Whole, Plain, Block }

    public readonly struct Stem
    {
        public readonly Vector3 foot, top;
        public readonly float round;

        public Stem(Vector3 foot, Vector3 top, float round)
        {
            this.foot = foot;
            this.top = top;
            this.round = round;
        }
    }

    public static ForestShapes.Shape NoTallerThan(ForestShapes.Shape s, float high)
    {
        for (int k = 0; k < s.verts.Count; k++)
            if (s.verts[k].y > CrownFrom) s.verts[k] = new Vector3(s.verts[k].x, CrownFrom + (s.verts[k].y - CrownFrom) * (high - CrownFrom) / (High - CrownFrom), s.verts[k].z);
        return s;
    }

    static float U(int salt, int i) => Seeded.Short(1555 + salt, i);

    static Vector2 Way(float degrees) => new(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

    public static bool InADoor(float degrees, float slack = 0f) => Mathf.Abs(Mathf.DeltaAngle(degrees, 0f)) < DoorHalf + slack || Mathf.Abs(Mathf.DeltaAngle(degrees, SecondDoor)) < DoorHalf + slack;

    public static List<Stem> StrandsOf(System.Func<Vector2, float> ground)
    {
        var stems = new List<Stem>();
        for (int k = 0; k < Strands; k++)
        {
            float turn = (k + 0.5f) * 360f / Strands + (U(1, k) - 0.5f) * 5f;
            float round = Mathf.Lerp(0.4f, 0.52f, U(2, k));
            if (InADoor(turn, round / StrandRing * Mathf.Rad2Deg)) continue;
            var foot = Way(turn) * StrandRing;
            var top = Way(turn + 40f) * 0.75f;
            stems.Add(new Stem(new Vector3(foot.x, ground(foot), foot.y), new Vector3(top.x, StrandsMeet, top.y), round));
        }
        return stems;
    }

    public static List<Stem> PillarsOf(System.Func<Vector2, float> ground)
    {
        var stems = new List<Stem>();
        for (int k = 0; k < Pillars; k++)
        {
            float turn = LimbTurn(k % Limbs) + (k >= Limbs ? 14f : 0f), away = Mathf.Lerp(PillarsFrom, PillarsTo, U(3, k));
            if (InADoor(turn, -8f)) turn += DoorHalf;
            var foot = Way(turn) * away;
            stems.Add(new Stem(new Vector3(foot.x, ground(foot), foot.y), new Vector3(foot.x * 1.06f, LimbHigh(k % Limbs, away), foot.y * 1.06f), Mathf.Lerp(0.16f, 0.32f, U(4, k))));
        }
        return stems;
    }

    static float LimbTurn(int k) => k * 360f / Limbs + 20f + (U(5, k) - 0.5f) * 14f;

    static float LimbHigh(int k, float away) => Mathf.Lerp(9f, Mathf.Lerp(14.5f, 17f, U(6, k)), Mathf.Pow(Mathf.Clamp01(away / LimbReach(k)), 0.8f));

    static float LimbReach(int k) => Mathf.Lerp(8.5f, 10.5f, U(7, k));

    public static ForestShapes.Shape Of(Level level, System.Func<Vector2, float> ground)
    {
        var s = new ForestShapes.Shape();
        int sides = level == Level.Whole ? 9 : 4;
        if (level == Level.Block)
        {
            Tube(s, new[] { new Vector3(0f, -Sunk, 0f), new Vector3(0f, CrownFrom + 1f, 0f) }, new[] { StrandRing, 1.1f }, 4);
        }
        else
        {
            var strands = StrandsOf(ground);
            for (int k = 0; k < strands.Count; k++)
            {
                if (level == Level.Plain && k % 2 == 1) continue;
                Strand(s, strands[k], level, sides, k);
            }
            Tube(s, level == Level.Whole ? new[] { new Vector3(0f, 5.8f, 0f), new Vector3(0.1f, 8.5f, 0f), new Vector3(0.3f, 11.5f, 0.2f), new Vector3(0.2f, 15f, 0.3f) } : new[] { new Vector3(0f, 5.8f, 0f), new Vector3(0.2f, 14f, 0.2f) },
                level == Level.Whole ? new[] { 1.05f, 1.2f, 0.95f, 0.5f } : new[] { 1.15f, 0.6f }, level == Level.Whole ? 12 : 5);
            var pillars = PillarsOf(ground);
            for (int k = 0; k < pillars.Count; k++)
            {
                if (level == Level.Plain && k % 3 != 0) continue;
                Pillar(s, pillars[k], level, sides);
            }
            for (int k = 0; k < Limbs && level == Level.Whole; k++) Limb(s, k);
            for (int k = 0; k < Hanging && level == Level.Whole; k++) Hang(s, k);
        }
        int leaves = s.verts.Count;
        Crown(s, level);
        float top = float.MinValue;
        for (int i = leaves; i < s.verts.Count; i++) top = Mathf.Max(top, s.verts[i].y);
        for (int i = leaves; i < s.verts.Count; i++) s.verts[i] += new Vector3(0f, High - top, 0f);
        ForestShapes.Sways(s, leaves, High);
        return s;
    }

    static void Strand(ForestShapes.Shape s, Stem stem, Level level, int sides, int k)
    {
        int steps = level == Level.Whole ? 7 : 1;
        var at = new Vector3[steps + 2];
        var round = new float[steps + 2];
        at[0] = stem.foot - new Vector3(0f, Sunk, 0f);
        round[0] = stem.round * 1.7f;
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps, flare = Mathf.Pow(1f - t, 6f);
            var p = Vector3.Lerp(stem.foot, stem.top, t);
            float bow = Mathf.Sin(t * Mathf.PI) * 0.75f;
            var outward = new Vector3(p.x, 0f, p.z).normalized;
            at[i + 1] = p + outward * bow + new Vector3(U(20 + k, i) - 0.5f, 0f, U(40 + k, i) - 0.5f) * (0.16f * Mathf.Sin(t * Mathf.PI));
            round[i + 1] = stem.round * (1f + 0.7f * flare) * Mathf.Lerp(1f, 1.15f, t);
        }
        Tube(s, at, round, sides);
    }

    static void Pillar(ForestShapes.Shape s, Stem stem, Level level, int sides)
    {
        if (level == Level.Plain)
        {
            Tube(s, new[] { stem.foot - new Vector3(0f, Sunk, 0f), stem.top }, new[] { stem.round, stem.round }, 3);
            return;
        }
        var middle = Vector3.Lerp(stem.foot, stem.top, 0.45f) + new Vector3(0.12f, 0f, -0.1f);
        Tube(s, new[] { stem.foot - new Vector3(0f, Sunk, 0f), stem.foot + new Vector3(0f, 0.12f, 0f), stem.foot + new Vector3(0f, 0.9f, 0f), middle, stem.top },
            new[] { stem.round * 2f, stem.round * 1.7f, stem.round * 1.05f, stem.round * 0.85f, stem.round * 1.1f }, sides);
    }

    static void Limb(ForestShapes.Shape s, int k)
    {
        const int steps = 5;
        var at = new Vector3[steps + 1];
        var round = new float[steps + 1];
        float reach = LimbReach(k);
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            var way = Way(LimbTurn(k) + (U(8, k) - 0.5f) * 20f * t * (1f - t));
            at[i] = new Vector3(way.x * reach * t, LimbHigh(k, reach * t), way.y * reach * t);
            round[i] = Mathf.Lerp(0.6f, 0.16f, t);
        }
        Tube(s, at, round, 7);
    }

    static void Hang(ForestShapes.Shape s, int k)
    {
        int limb = (k * 2 + 1) % Limbs;
        float away = Mathf.Lerp(3.2f, 8f, U(9, k)), from = LimbHigh(limb, away), to = Mathf.Lerp(4.2f, 7.5f, U(10, k));
        var way = Way(LimbTurn(limb));
        var top = new Vector3(way.x * away, from, way.y * away);
        Tube(s, new[] { new Vector3(top.x + 0.1f, to, top.z), new Vector3(top.x, (from + to) * 0.5f, top.z + 0.08f), top }, new[] { 0.02f, 0.05f, 0.07f }, 4);
    }

    static void Crown(ForestShapes.Shape s, Level level)
    {
        int heaps = level == Level.Whole ? Heaps : level == Level.Plain ? 9 : 1;
        if (level == Level.Block)
        {
            ForestShapes.Heap(s, new Vector3(0f, 18.5f, 0f), CrownReach, 7, 3, 9, Dark(1f), Lit(1f), 0.5f);
            return;
        }
        for (int h = 0; h < heaps; h++)
        {
            float t = (h + 0.5f) / heaps, a = h * 2.39996f;
            bool under = level == Level.Whole && h % 4 == 3;
            float size = level == Level.Whole ? Mathf.Lerp(2f, 3.1f, U(11, h)) : 5.8f;
            float away = (CrownReach - size) * Mathf.Sqrt(t);
            float dome = Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(away / CrownReach, 2f)));
            float high = Mathf.Lerp(CrownFrom + 3f, High - 2f, dome) - (under ? 3.2f : 0f) + (U(12, h) - 0.5f) * 1.8f;
            var at = new Vector3(Mathf.Cos(a) * away, high, Mathf.Sin(a) * away);
            float shade = Mathf.Lerp(0.72f, 1.35f, U(13, h)) * (under ? 0.7f : 1f);
            if (level == Level.Whole) ForestShapes.Lumpy(s, at, size, 9, 5, 1555 + h, Dark(shade), Lit(shade), 0.6f, 0.45f);
            else ForestShapes.Heap(s, at, size, 5, 3, 1555 + h, Dark(shade), Lit(shade), 0.62f);
        }
    }

    static void Tube(ForestShapes.Shape s, Vector3[] at, float[] round, int sides)
    {
        int first = s.verts.Count;
        for (int j = 0; j < at.Length; j++)
        {
            var along = (at[Mathf.Min(j + 1, at.Length - 1)] - at[Mathf.Max(j - 1, 0)]).normalized;
            var side = Vector3.Cross(along, Mathf.Abs(along.z) > 0.9f ? Vector3.right : Vector3.forward).normalized;
            var up = Vector3.Cross(side, along);
            for (int i = 0; i <= sides; i++)
            {
                float a = 2f * Mathf.PI * i / sides, ridge = 1f + 0.16f * (U(60 + first % 97, i % sides) - 0.5f);
                var n = side * Mathf.Cos(a) + up * Mathf.Sin(a);
                s.verts.Add(at[j] + n * (round[j] * ridge));
                s.normals.Add(n);
                s.colors.Add(Plain(Library.bark, Mathf.Lerp(0.45f, 0.95f, Mathf.Clamp01(at[j].y / 3f + 0.25f)) * Mathf.Lerp(0.8f, 1.2f, U(70, i % sides + first % 31))));
            }
        }
        for (int j = 0; j + 1 < at.Length; j++)
            for (int i = 0; i < sides; i++)
            {
                int a = first + j * (sides + 1) + i, b = a + 1, c = a + sides + 1, d = c + 1;
                s.tris.Add(a); s.tris.Add(b); s.tris.Add(c);
                s.tris.Add(b); s.tris.Add(d); s.tris.Add(c);
            }
    }
}
