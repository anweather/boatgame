// A plank walk along a sheer cliff over the sea (brief 700), as numbers: how high it runs and how far out at each metre, the square holes hewn in the rock and the beam in each, the boards on them with the gaps one sees the surf through, the chain at hand's height, the empty holes of an older way, the footholds hewn where the rock stands out, the niche to sit in halfway and the hollow with the bell at its end. Made from the cliff and a seed: nothing in it is rolled while one plays.
using System.Collections.Generic;
using UnityEngine;

public enum BoardKind { Old, Newer, Split, Roped, Across }

public struct PlankBeam
{
    public float along, root, tip, up, droop, thick, turned, propFrom, propDown, propThick;
    public bool Propped => propThick > 0f;
}

public struct PlankBoard
{
    public Vector3 a, b;
    public Vector2 wideA, wideB;
    public float thick, own, from, to, offA, offB;
    public BoardKind kind;
    public int first, last;
}

public struct PlankPin
{
    public Vector3 at;
    public float along;
    public bool rope, cloth;
}

public struct PlankHole
{
    public float along, up, size, stub;
}

public struct PlankFoothold
{
    public float from, to, up, inner, outer;
}

public struct PlankRoom
{
    public float along, half, deep, high, up;
}

public sealed partial class PlankWalk
{
    public const float Width = 1.12f, EndWidth = 2f, HandHigh = 1.04f, GapLeast = 0.022f, GapMost = 0.078f, Clear = 0.05f, BodyHigh = 1.85f, Rise = 0.21f, Run = 0.36f, Step = 0.25f, EndRuns = 5f, CornerTurns = 0.09f, OldDown = 1.45f, RunnerThick = 0.06f, FootMost = 1.1f, LaneWide = 0.33f, Narrowest = 0.09f, Steepest = 0.7f, NicheHalf = 1.05f, NicheDeep = 1.25f, NicheHigh = 1.75f, HollowHalf = 0.72f, HollowDeep = 3.3f, HollowHigh = 1.95f, Cracked = 12f, WideInRock = 1.1f, NicheInRock = 1.8f, HighInRock = 2.05f;

    public readonly PlankLine line;
    public readonly IPlankRock rock;
    public readonly int seed;
    public readonly float length, high, openTo;
    public readonly List<PlankBeam> beams = new();
    public readonly List<PlankBoard> boards = new();
    public readonly List<PlankPin> pins = new();
    public readonly List<PlankHole> holes = new();
    public readonly List<PlankFoothold> footholds = new();
    public readonly List<Vector3> pebbles = new();
    public PlankRoom niche, hollow;
    public Vector3 bell;
    readonly float[] inner, up, foot, outer;
    readonly List<(float from, float to)> hewn = new();

    public PlankWalk(PlankLine line, IPlankRock rock, float length, float high, int seed, float openTo = 0f)
    {
        (this.line, this.rock, this.length, this.high, this.seed, this.openTo) = (line, rock, length, high, seed, openTo);
        int n = Mathf.CeilToInt(length / Step) + 1;
        (inner, up, foot, outer) = (new float[n], new float[n], new float[n], new float[n]);
        Heights();
        Inner();
        Rooms();
        Beams();
        Boards();
        Chain();
        Older();
        Loose();
    }

    float U(int a, int what) => Seeded.Unit(seed, a, 700 + what);

    static float Ease(float from, float to, float v)
    {
        float t = Mathf.Clamp01((v - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    float Read(float[] of, float along)
    {
        float k = Mathf.Clamp(along / Step, 0f, of.Length - 1.001f);
        int i = (int)k;
        return Mathf.Lerp(of[i], of[i + 1], k - i);
    }

    public float Inner(float along) => Read(inner, along);

    public float Foot(float along) => Mathf.Clamp(Read(foot, along), Inner(along) - FootMost, Inner(along));

    public float Up(float along)
    {
        foreach (var f in footholds)
            if (along >= f.from && along < f.to) return f.up;
        return Read(up, along);
    }

    public float Tread(float along)
    {
        foreach (var f in footholds)
            if (along >= f.from && along < f.to) return f.up;
        float most = 0.045f;
        foreach (var b in boards)
            if (b.kind == BoardKind.Across && along >= b.from - GapMost && along <= b.to) most = RunnerThick + b.thick;
        return Read(up, along) + most;
    }

    public float WidthAt(float along) => Mathf.Lerp(Width * (1f + 0.06f * Mathf.Sin(along * 0.45f + 6f * U(0, 1))), EndWidth, Ease(length - EndRuns, length - EndRuns + 2.2f, along));

    public float Outer(float along) => Read(outer, along);

    public bool Hewn(float along)
    {
        foreach (var (from, to) in hewn)
            if (along > from && along < to) return true;
        return false;
    }

    float StandsOut(float along, float level)
    {
        float most = float.MinValue;
        for (float y = -0.15f; y < BodyHigh; y += 0.25f) most = Mathf.Max(most, rock.Face(along, level + y));
        return most;
    }

    float Nose(float from, float to, float level)
    {
        float best = from, most = float.MinValue;
        for (float s = from; s <= to; s += 0.5f)
        {
            if (Mathf.Abs(line.Turns(s, 4f)) > CornerTurns * 3f) continue;
            float o = StandsOut(s, level) - 0.5f * (StandsOut(s - 3f, level) + StandsOut(s + 3f, level));
            if (o > most) (most, best) = (o, s);
        }
        return best;
    }

    void Heights()
    {
        int climbs = 7, drops = 4;
        float a = Nose(length * 0.17f, length * 0.3f, high) - climbs * Run * 0.5f, b = Nose(length * 0.52f, length * 0.62f, high + climbs * Rise) - drops * Run * 0.5f;
        hewn.Add((a, a + climbs * Run));
        hewn.Add((b, b + drops * Run));
        for (int k = 0; k < up.Length; k++)
        {
            float s = k * Step, gentle = 0.35f * Mathf.Sin(s * 0.13f + 6f * U(1, 2)) + 0.12f * Mathf.Sin(s * 0.41f + 6f * U(2, 2));
            up[k] = high + gentle + (s > a + climbs * Run * 0.5f ? climbs * Rise : 0f) - (s > b + drops * Run * 0.5f ? drops * Rise : 0f);
        }
        Footholds(a, climbs, 1);
        Footholds(b, drops, -1);
    }

    void Footholds(float from, int count, int way)
    {
        float low = Read(up, from - Step), top = Read(up, from + count * Run + Step), rise = (top - low) / count;
        for (int k = 0; k < count; k++)
            footholds.Add(new PlankFoothold { from = from + k * Run, to = from + (k + 1) * Run, up = way > 0 ? low + rise * (k + 1) : low + rise * k });
    }

    void Inner()
    {
        int n = inner.Length, wide = Mathf.RoundToInt(0.75f / Step);
        var most = new float[n];
        for (int k = 0; k < n; k++)
        {
            most[k] = StandsOut(k * Step, Read(up, k * Step));
            foot[k] = StandsOutUnder(k * Step, Read(up, k * Step));
        }
        var held = new float[n];
        for (int k = 0; k < n; k++) held[k] = Most(most, k, wide) + Clear;
        for (int k = 1; k < n; k++) held[k] = Mathf.Max(held[k], held[k - 1] - Steepest * Step);
        for (int k = n - 2; k >= 0; k--) held[k] = Mathf.Max(held[k], held[k + 1] - Steepest * Step);
        for (int k = 0; k < n; k++)
        {
            inner[k] = Even(held, k, wide);
            outer[k] = inner[k] + WidthAt(k * Step);
        }
        for (int k = 0; k < footholds.Count; k++)
        {
            var f = footholds[k];
            f.inner = Inner((f.from + f.to) * 0.5f) - 0.05f;
            f.outer = f.inner + Width * (0.8f + 0.14f * U(k, 3));
            footholds[k] = f;
        }
    }

    float StandsOutUnder(float along, float level)
    {
        float most = float.MinValue;
        for (float s = -0.5f; s <= 0.5f; s += 0.125f)
            for (float y = -0.1f; y < 0.4f; y += 0.12f) most = Mathf.Max(most, rock.Face(along + s, level + y) + 0.03f);
        return most;
    }

    static float Most(float[] of, int k, int wide)
    {
        float most = float.MinValue;
        for (int j = Mathf.Max(0, k - wide); j <= Mathf.Min(of.Length - 1, k + wide); j++) most = Mathf.Max(most, of[j]);
        return most;
    }

    static float Even(float[] of, int k, int wide)
    {
        float sum = 0f, share = 0f;
        for (int j = -wide; j <= wide; j++)
        {
            float w = wide + 1 - Mathf.Abs(j);
            sum += w * of[Mathf.Clamp(k + j, 0, of.Length - 1)];
            share += w;
        }
        return sum / share;
    }

    float Standing(float s) => Mathf.Abs(line.Turns(s, 4f)) * 4f + Mathf.Abs(StandsOut(s, Read(up, s)) - Inner(s));

    void Rooms()
    {
        var whole = rock as IWholeRock;
        float half = NicheHalf, wide = whole == null ? HollowHalf : WideInRock, deep = whole == null ? NicheDeep : NicheInRock, high = whole == null ? NicheHigh : HighInRock;
        float best = length * 0.4f, most = float.MinValue, from = whole == null ? 0.36f : 0.3f, to = whole == null ? 0.5f : 0.66f, last = length - 1.7f - (wide - HollowHalf);
        for (float s = length * from; s < length * to; s += 0.5f)
        {
            if (Hewn(s) || Hewn(s - 2f) || Hewn(s + 2f)) continue;
            float o = -Standing(s) - (whole == null ? 0f : Cracked * whole.Gone(s, Read(up, s), half, high, deep));
            if (o > most) (most, best) = (o, s);
        }
        most = float.MinValue;
        for (float s = last; whole != null && s > length - EndRuns + 0.6f; s -= 0.25f)
        {
            float o = -Standing(s) - Cracked * whole.Gone(s, Read(up, s), wide, high, HollowDeep);
            if (o > most) (most, last) = (o, s);
        }
        niche = new PlankRoom { along = best, half = half, deep = deep, high = high, up = Read(up, best) };
        hollow = new PlankRoom { along = last, half = wide, deep = HollowDeep, high = whole == null ? HollowHigh : high, up = Read(up, last) };
        bell = line.Place(length + 0.55f, Read(up, length) + 2.35f, Inner(length) + 1.2f);
    }

    void Beams()
    {
        float s = 0.12f;
        for (int k = 0; s < length; k++)
        {
            if (!Hewn(s))
            {
                float y = Read(up, s), face = rock.Face(s, y - 0.15f), reach = Outer(s) - face, thick = 0.12f + 0.08f * U(k, 4);
                var beam = new PlankBeam
                {
                    along = s, root = face - 0.3f, tip = Outer(s) + 0.14f + 0.5f * U(k, 5) * U(k, 6), thick = thick, turned = 0.24f * (U(k, 7) - 0.5f),
                    droop = reach * (0.004f + 0.05f * U(k, 8) * U(k, 9)), up = y,
                };
                if (U(k, 10) < 0.42f)
                {
                    float down = 1.15f + 0.6f * U(k, 11);
                    (beam.propDown, beam.propThick, beam.propFrom) = (down, 0.085f + 0.04f * U(k, 12), Mathf.Lerp(face, beam.tip, 0.62f + 0.2f * U(k, 13)));
                }
                beams.Add(beam);
            }
            float last = s;
            s += Mathf.Lerp(1.05f, 1.75f, U(k, 14));
            foreach (var (from, to) in hewn)
                if (s > from - 0.8f && last < to) s = last < from - 0.3f ? from - 0.12f : to + 0.15f;
            if (s > length - 0.9f && s < length) s = length - 0.1f;
        }
    }

    void Chain()
    {
        float s = openTo + 0.35f;
        for (int k = 0; s < length - 0.6f; k++)
        {
            bool open = Mathf.Abs(s - niche.along) < niche.half + 0.2f || Mathf.Abs(s - hollow.along) < hollow.half + 0.15f;
            if (!open)
            {
                float y = Up(s) + HandHigh + 0.12f * (U(k, 32) - 0.5f);
                pins.Add(new PlankPin { along = s, at = line.Place(s, y, rock.Face(s, y) + 0.035f), rope = s > length * 0.6f && s < length * 0.72f, cloth = k < 5 || U(k, 33) < 0.16f });
            }
            s += Mathf.Lerp(2f, 3.1f, U(k, 34));
            if (Mathf.Abs(s - niche.along) < niche.half + 0.2f) s = niche.along + niche.half + 0.25f;
        }
    }

    public Vector3 ChainAt(int pin, float t)
    {
        PlankPin a = pins[pin], b = pins[pin + 1];
        float far = b.along - a.along, s = Mathf.Lerp(a.along, b.along, t), sag = far * far * 0.028f * (0.75f + 0.5f * U(pin, 35)) * 4f * t * (1f - t), y = Mathf.Lerp(a.at.y, b.at.y, t) - sag;
        float off = Mathf.Lerp(rock.Face(a.along, a.at.y), rock.Face(b.along, b.at.y), t), face = Mathf.Max(rock.Face(s, y), Mathf.Max(rock.Face(s - 0.12f, y), rock.Face(s + 0.12f, y)));
        return line.Place(s, y, Mathf.Max(off, face) + 0.04f);
    }

    void Older()
    {
        float s = -2.6f;
        for (int k = 0; s < length * 0.86f; k++)
        {
            float y = Read(up, s) - OldDown + 0.7f * Mathf.Sin(s * 0.075f + 1f) + 0.1f * (U(k, 36) - 0.5f);
            bool taken = false;
            foreach (var b in beams)
                if (b.Propped && Mathf.Abs(b.along - s) < 0.35f && Mathf.Abs(b.up - b.propDown - y) < 0.4f || Mathf.Abs(b.along - s) < 0.3f && Mathf.Abs(b.up - y) < 0.45f) taken = true;
            if (!taken) holes.Add(new PlankHole { along = s, up = y, size = 0.15f + 0.06f * U(k, 37), stub = U(k, 38) < 0.2f ? 0.12f + 0.4f * U(k, 39) : 0f });
            s += Mathf.Lerp(1.3f, 1.9f, U(k, 40));
        }
    }

    void Loose()
    {
        for (int k = 0; k < 9; k++)
        {
            float s = length * (k + 0.3f + 0.5f * U(k, 41)) / 9f;
            if (Hewn(s)) continue;
            pebbles.Add(line.Place(s, Up(s) + 0.07f, Outer(s) - 0.12f));
        }
    }

    public bool Cut(float along, float level, out float deep) => Cut(niche, along, level, out deep) || Cut(hollow, along, level, out deep);

    static bool Cut(in PlankRoom room, float along, float level, out float deep)
    {
        deep = room.deep;
        float x = Mathf.Abs(along - room.along) / room.half, y = (level - room.up) / room.high;
        if (y < 0f || y > 1f || x > 1f) return false;
        return y < 0.55f || x * x + (y - 0.55f) * (y - 0.55f) / 0.2025f < 1f;
    }
}
