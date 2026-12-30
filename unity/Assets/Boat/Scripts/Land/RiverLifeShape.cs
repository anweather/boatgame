// The bodies of what lives at a river (#1756, RiverLife), written for the moment they are drawn at: a body as rounds along its spine, wings as two bent sheets, legs as thin rounds; and the tracks pressed into wet sand and mud. Each corner has its own colour, drawn by Boat/River Things as a living thing. The river's page draws by the same file.
using System.Collections.Generic;
using UnityEngine;

public struct RiverRound
{
    public float along, up, wide, high;
    public Vector3 back, belly;

    public RiverRound(float along, float up, float wide, float high, Vector3 back, Vector3 belly)
    {
        this.along = along;
        this.up = up;
        this.wide = wide;
        this.high = high;
        this.back = back;
        this.belly = belly;
    }
}

public static partial class RiverLifeShape
{
    public const float Living = 3f, TroutLong = 1f, FisherSize = 1.45f, HeronSize = 1.1f, FrogSize = 1.35f;
    const int Around = 8;

    static readonly Vector3 olive = new(0.075f, 0.075f, 0.035f), bronze = new(0.2f, 0.15f, 0.07f), pale = new(0.38f, 0.34f, 0.24f);
    static readonly Vector3 azure = new(0.01f, 0.2f, 0.42f), bright = new(0.03f, 0.42f, 0.62f), rust = new(0.62f, 0.17f, 0.03f), black = new(0.015f, 0.015f, 0.018f), white = new(0.72f, 0.72f, 0.68f);
    static readonly Vector3 grey = new(0.27f, 0.31f, 0.36f), slate = new(0.06f, 0.07f, 0.09f), yellow = new(0.55f, 0.36f, 0.06f), leg = new(0.16f, 0.14f, 0.09f), leaf = new(0.11f, 0.19f, 0.03f), moss = new(0.05f, 0.09f, 0.02f), cream = new(0.45f, 0.43f, 0.24f);

    static void Frame(Vector3 ahead, out Vector3 side, out Vector3 up)
    {
        side = Vector3.Cross(Vector3.up, ahead).normalized;
        up = Vector3.Cross(ahead, side);
    }

    static void Corner(RiverPieces.Piece piece, Vector3 at, Vector3 normal, Vector3 colour, float gloss)
    {
        piece.at.Add(at);
        piece.normal.Add(normal);
        piece.tint.Add(new Vector4(colour.x, colour.y, colour.z, Living));
        piece.more.Add(new Vector4(1f, gloss, 0f, 0f));
    }

    static void Body(RiverPieces.Piece piece, Vector3 at, Vector3 ahead, float size, RiverRound[] rounds, float gloss, float sways, float beat)
    {
        Frame(ahead, out var side, out var up);
        int from = piece.at.Count;
        foreach (var r in rounds)
        {
            float tail = Mathf.Clamp01(0.4f - r.along), swing = sways * tail * tail * beat;
            var middle = at + (ahead * r.along + up * r.up + side * swing) * size;
            for (int k = 0; k <= Around; k++)
            {
                float turn = k / (float)Around * 6.2831853f, x = Mathf.Sin(turn), y = Mathf.Cos(turn), share = Mathf.Clamp01(y * 1.4f + 0.5f);
                Corner(piece, middle + (side * (x * r.wide) + up * (y * r.high)) * size, (side * (x * r.high) + up * (y * r.wide) + ahead * 0.0001f).normalized, r.belly + (r.back - r.belly) * share, gloss);
            }
        }
        for (int r = 0; r + 1 < rounds.Length; r++)
            for (int k = 0; k < Around; k++) Quad(piece, from + r * (Around + 1) + k, from + (r + 1) * (Around + 1) + k);
    }

    static void Quad(RiverPieces.Piece piece, int a, int b)
    {
        foreach (int k in new[] { a, a + 1, b, b, a + 1, b + 1 }) piece.tris.Add(k);
    }

    static void Sheet(RiverPieces.Piece piece, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 first, Vector3 last)
    {
        var n = Vector3.Cross(b - a, c - a).normalized;
        for (int turned = 0; turned < 2; turned++)
        {
            int from = piece.at.Count;
            var faces = turned == 0 ? n : n * -1f;
            Corner(piece, a, faces, first, 0.1f);
            Corner(piece, b, faces, first, 0.1f);
            Corner(piece, c, faces, last, 0.1f);
            Corner(piece, d, faces, last, 0.1f);
            foreach (int k in turned == 0 ? new[] { 0, 1, 2, 2, 1, 3 } : new[] { 0, 2, 1, 2, 3, 1 }) piece.tris.Add(from + k);
        }
    }

    static void Stick(RiverPieces.Piece piece, Vector3 a, Vector3 b, float thick, Vector3 colour)
    {
        const int Sides = 5;
        int from = piece.at.Count;
        var way = (b - a).normalized;
        var side = Vector3.Cross(way, Mathf.Abs(way.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var up = Vector3.Cross(side, way);
        for (int end = 0; end < 2; end++)
            for (int k = 0; k <= Sides; k++)
            {
                float turn = k / (float)Sides * 6.2831853f;
                var n = side * Mathf.Cos(turn) + up * Mathf.Sin(turn);
                Corner(piece, (end == 0 ? a : b) + n * (end == 0 ? thick : thick * 0.7f), n, colour, 0.2f);
            }
        for (int k = 0; k < Sides; k++)
            foreach (int c in new[] { from + k, from + k + Sides + 1, from + k + 1, from + k + 1, from + k + Sides + 1, from + k + Sides + 2 }) piece.tris.Add(c);
    }

    static void Wings(RiverPieces.Piece piece, in RiverBeast b, float size, float span, float broad, float root, Vector3 inner, Vector3 outer)
    {
        Frame(b.ahead, out var side, out var up);
        float beat = b.beat * 0.75f + 0.12f;
        for (int hand = -1; hand <= 1; hand += 2)
        {
            Vector3 Out(float share, float lifts) => side * (hand * share * span * Mathf.Cos(beat * lifts)) + up * (share * span * Mathf.Sin(beat * lifts));
            Vector3 shoulder = b.at + (up * root + b.ahead * (broad * 0.45f)) * size, back = shoulder - b.ahead * (broad * size), wrist = shoulder + (Out(0.45f, 1f) + b.ahead * (broad * 0.12f)) * size, trail = wrist - b.ahead * (broad * 0.95f * size), tip = shoulder + (Out(1f, 0.75f) - b.ahead * (broad * 0.45f)) * size;
            Sheet(piece, shoulder, back, wrist, trail, inner, inner);
            Sheet(piece, wrist, trail, tip, tip - b.ahead * (broad * 0.22f * size), inner, outer);
        }
    }

    public static void Trout(RiverPieces.Piece piece, in RiverBeast b)
    {
        var rounds = new RiverRound[] { new(0.5f, 0f, 0.01f, 0.01f, olive, bronze), new(0.42f, 0f, 0.05f, 0.06f, olive, pale), new(0.2f, 0.005f, 0.075f, 0.105f, olive, bronze), new(-0.05f, 0.005f, 0.065f, 0.1f, olive, bronze), new(-0.3f, 0f, 0.03f, 0.05f, olive, bronze), new(-0.4f, 0f, 0.012f, 0.04f, olive, olive), new(-0.5f, 0f, 0.006f, 0.1f, bronze, bronze) };
        Body(piece, b.at, b.ahead, b.size * TroutLong, rounds, 0.5f, 0.16f, b.beat);
    }

    public static void Fisher(RiverPieces.Piece piece, in RiverBeast b)
    {
        float size = FisherSize * b.size;
        var ahead = b.wings ? b.ahead : (b.ahead * 0.62f + Vector3.up * 0.8f).normalized;
        Frame(ahead, out _, out var up);
        var rounds = new RiverRound[] { new(-0.1f, 0.012f, 0.01f, 0.004f, azure, azure), new(-0.055f, 0.008f, 0.016f, 0.01f, bright, rust), new(-0.02f, 0f, 0.028f, 0.026f, bright, rust), new(0.02f, 0f, 0.03f, 0.03f, azure, rust), new(0.045f, 0.004f, 0.022f, 0.022f, azure, white) };
        Body(piece, b.at, ahead, size, rounds, 0.25f, 0f, 0f);
        var looks = b.wings ? b.ahead : (b.ahead - Vector3.up * (0.12f + 0.5f * b.bow)).normalized;
        var head = b.at + (ahead * 0.062f + up * 0.006f) * size;
        Body(piece, head, looks, size, new RiverRound[] { new(-0.028f, 0f, 0.008f, 0.008f, azure, white), new(-0.012f, 0f, 0.022f, 0.021f, azure, rust), new(0.01f, 0f, 0.02f, 0.019f, azure, rust), new(0.024f, 0f, 0.008f, 0.009f, black, black), new(0.068f, -0.002f, 0.001f, 0.001f, black, black) }, 0.25f, 0f, 0f);
        if (b.wings) Wings(piece, b, size, 0.12f, 0.055f, 0.012f, bright, azure);
    }

    public static void Heron(RiverPieces.Piece piece, in RiverBeast b)
    {
        float size = HeronSize * b.size, stands = b.wings ? 0f : 0.46f, bow = b.wings ? 0f : b.bow;
        var ahead = b.wings ? b.ahead : (b.ahead * 0.86f + Vector3.up * (0.5f - 0.35f * bow)).normalized;
        var middle = b.at + Vector3.up * ((stands + 0.06f) * size);
        Frame(b.ahead, out var side, out _);
        Body(piece, middle, ahead, size, new RiverRound[] { new(-0.3f, -0.02f, 0.02f, 0.012f, slate, grey), new(-0.16f, 0f, 0.07f, 0.06f, grey, grey), new(0f, 0f, 0.09f, 0.095f, grey, white), new(0.13f, 0f, 0.06f, 0.07f, grey, white), new(0.2f, 0.01f, 0.03f, 0.035f, white, white) }, 0.1f, 0f, 0f);
        Vector3 chest = middle + ahead * (0.19f * size), crook, head;
        if (b.wings) (crook, head) = (chest + (b.ahead * 0.05f + Vector3.up * 0.09f) * size, chest + (b.ahead * 0.13f + Vector3.up * 0.05f) * size);
        else (crook, head) = (chest + (b.ahead * (0.1f + 0.12f * bow) + Vector3.up * (0.16f - 0.12f * bow)) * size, chest + (b.ahead * (0.12f + 0.3f * bow) + Vector3.up * (0.37f - 0.5f * bow)) * size);
        Stick(piece, chest, crook, 0.026f * size, white);
        Stick(piece, crook, head, 0.021f * size, white);
        var looks = (b.ahead - Vector3.up * (b.wings ? 0.05f : 0.12f + 0.9f * bow)).normalized;
        Body(piece, head, looks, size, new RiverRound[] { new(-0.13f, 0.01f, 0.003f, 0.003f, black, black), new(-0.035f, 0.006f, 0.02f, 0.02f, black, white), new(0.02f, 0f, 0.024f, 0.022f, white, white), new(0.05f, 0f, 0.012f, 0.013f, yellow, yellow), new(0.19f, -0.004f, 0.002f, 0.002f, yellow, yellow) }, 0.2f, 0f, 0f);
        for (int hand = -1; hand <= 1; hand += 2)
        {
            var hip = middle + side * (0.035f * hand * size) - Vector3.up * (0.05f * size);
            if (b.wings) Stick(piece, hip - ahead * (0.12f * size), hip - ahead * (0.62f * size), 0.009f * size, leg);
            else
            {
                var knee = b.at + (side * (0.04f * hand) - b.ahead * 0.035f + Vector3.up * 0.24f) * size;
                Stick(piece, hip, knee, 0.01f * size, leg);
                Stick(piece, knee, b.at + side * (0.04f * hand * size) - Vector3.up * 0.04f, 0.008f * size, leg);
            }
        }
        if (b.wings) Wings(piece, b, size, 0.85f, 0.34f, 0.06f, grey, slate);
    }

    public static void Frog(RiverPieces.Piece piece, in RiverBeast b)
    {
        float size = FrogSize * b.size;
        Frame(b.ahead, out var side, out var up);
        var ahead = b.wings ? b.ahead : (b.ahead + up * 0.35f).normalized;
        float throat = b.wings ? 0f : 0.004f * b.bow;
        Body(piece, b.at + up * (0.024f * size), ahead, size, new RiverRound[] { new(-0.045f, 0f, 0.008f, 0.006f, moss, cream), new(-0.02f, 0f, 0.026f, 0.017f, leaf, cream), new(0.012f, 0f, 0.028f, 0.02f, leaf, cream), new(0.034f, 0f, 0.02f, 0.014f + throat, leaf, cream), new(0.046f, 0f, 0.006f, 0.005f, leaf, cream) }, 0.6f, 0f, 0f);
        for (int hand = -1; hand <= 1; hand += 2)
        {
            var hip = b.at + (side * (0.02f * hand) + up * 0.016f - b.ahead * 0.025f) * size;
            var knee = b.wings ? hip + (side * (0.02f * hand) - b.ahead * 0.04f) * size : hip + (side * (0.024f * hand) + b.ahead * 0.03f + up * 0.006f) * size;
            var foot = b.wings ? knee - b.ahead * (0.05f * size) : b.at + (side * (0.046f * hand) - b.ahead * 0.03f + up * 0.002f) * size;
            Stick(piece, hip, knee, 0.009f * size, leaf);
            Stick(piece, knee, foot, 0.006f * size, moss);
            Stick(piece, b.at + (side * (0.02f * hand) + b.ahead * 0.02f + up * 0.018f) * size, b.at + (side * (0.034f * hand) + b.ahead * 0.036f) * size, 0.005f * size, leaf);
            Body(piece, b.at + (side * (0.013f * hand) + ahead * 0.028f + up * 0.037f) * size, b.ahead, size, new RiverRound[] { new(-0.007f, 0f, 0.001f, 0.001f, leaf, leaf), new(0f, 0f, 0.006f, 0.006f, black, black), new(0.007f, 0f, 0.001f, 0.001f, black, black) }, 1f, 0f, 0f);
        }
    }

    public static void Seen(RiverPieces.Piece piece, RiverLife life, Vector3 eye)
    {
        for (int k = 0; k < life.trout.Count; k++)
            if ((life.trout[k].home - eye).sqrMagnitude < (life.trout[k].body == RiverBody.Trout ? 34f * 34f : 16f * 16f)) Small(piece, life.trout[k], life.Trout(k));
        for (int k = 0; k < life.frogs.Count; k++)
            if ((life.frogs[k].sits - eye).sqrMagnitude < 26f * 26f && life.Frog(k) is { gone: false } frog) Frog(piece, frog);
        var fisher = life.Fisher();
        if (!fisher.gone && (fisher.at - eye).magnitude < RiverLife.SeenTo) Fisher(piece, fisher);
        var heron = life.Heron();
        if (!heron.gone && (heron.at - eye).magnitude < RiverLife.SeenTo * 2.5f) Heron(piece, heron);
    }

    public static void Into(RiverPieces.Piece piece, RiverTrack t, RiverLand land)
    {
        var here = land.At(t.at);
        var colour = here.sand > 0.5f ? new Vector3(0.23f, 0.185f, 0.12f) : new Vector3(0.05f, 0.042f, 0.03f);
        var side = new Vector2(-t.ahead.y, t.ahead.x);
        void Toe(Vector2 from, Vector2 to, float wide)
        {
            var across = new Vector2(to.y - from.y, from.x - to.x).normalized * wide;
            int first = piece.at.Count;
            foreach (var p in new[] { from - across * 0.5f, from + across * 0.5f, Vector2.Lerp(from, to, 0.55f) + across, to, Vector2.Lerp(from, to, 0.55f) - across })
            {
                var q = t.at + p;
                Corner(piece, new Vector3(q.x, land.At(q).ground + 0.018f, q.y), Vector3.up, colour, 0f);
            }
            foreach (int k in new[] { 0, 2, 1, 0, 4, 2, 4, 3, 2 }) piece.tris.Add(first + k);
        }
        if (t.hoof)
        {
            Toe(side * 0.016f - t.ahead * (t.size * 0.5f), side * 0.012f + t.ahead * (t.size * 0.6f), 0.013f);
            Toe(side * -0.016f - t.ahead * (t.size * 0.5f), side * -0.012f + t.ahead * (t.size * 0.6f), 0.013f);
            return;
        }
        Toe(Vector2.zero, t.ahead * t.size, 0.008f);
        Toe(Vector2.zero, (t.ahead * 0.8f + side * 0.6f) * (t.size * 0.85f), 0.007f);
        Toe(Vector2.zero, (t.ahead * 0.8f - side * 0.6f) * (t.size * 0.85f), 0.007f);
        Toe(Vector2.zero, t.ahead * (t.size * -0.5f), 0.006f);
    }
}
