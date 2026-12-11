// A cliff face's relief (C171): how far a place on a face lies in or out of the face's plane, from the face's length, height, rock and seed, at three sizes that agree (the headland's form, the beds and blocks between their joints with a few deep clefts and proud ledges, and the stone's grain), its broken top edge, no step at its ends where it meets the height map, and the fallen blocks at its foot sized from the same joints.
using System.Collections.Generic;
using UnityEngine;

public enum CliffRock { Bedded, Granite, Basalt }

public readonly struct FaceBlock
{
    public readonly float left, right, bottom, top;

    public FaceBlock(float left, float right, float bottom, float top)
    {
        this.left = left;
        this.right = right;
        this.bottom = bottom;
        this.top = top;
    }

    public float Wide => right - left;
    public float Tall => top - bottom;
}

public readonly struct FallenBlock
{
    public readonly Vector2 source;
    public readonly float along, off, turn;
    public readonly Vector3 size;

    public FallenBlock(Vector2 source, float along, float off, float turn, Vector3 size)
    {
        this.source = source;
        this.along = along;
        this.off = off;
        this.turn = turn;
        this.size = size;
    }
}

public readonly struct Cleft
{
    public readonly float along, half, depth, from;

    public Cleft(float along, float half, float depth, float from)
    {
        this.along = along;
        this.half = half;
        this.depth = depth;
        this.from = from;
    }
}

public sealed class CliffRelief
{
    public const float EndBlend = 12f;
    public const float EndStep = 0.5f;
    public const float LedgeReach = 1.2f;
    public const float CleftLeast = 2.4f;
    public const float MostIn = 5f;
    public const float MostOut = 2.5f;
    public const float FormReach = 1.0f;
    public const float FormWave = 90f;
    public const float PanelReach = 0.7f;
    public const float GrainReach = 0.05f;
    public const float BedThinnest = 1f;
    public const float BedThickest = 2f;
    public const float BlockLongest = 6f;
    public const float SheetLift = 10f;

    public readonly CliffRock rock;
    public readonly int seed;
    public readonly float length, height;
    public readonly IReadOnlyList<float> bedBottoms;
    public readonly IReadOnlyList<Cleft> clefts;
    public readonly IReadOnlyList<FallenBlock> fallen;

    readonly int key;
    readonly float[] beds;
    readonly float[] setback;
    readonly int[] jointSet;
    readonly float[] spacing;

    public CliffRelief(CliffRock rock, int seed, float length, float height)
    {
        this.rock = rock;
        this.seed = seed;
        key = seed + 7919 * (int)rock;
        this.length = length;
        this.height = height;
        var bottoms = new List<float>();
        var backs = new List<float>();
        var sets = new List<int>();
        var spaces = new List<float>();
        float up = 0f;
        int set = 0, left = 0;
        float space = 0f;
        float highest = rock == CliffRock.Granite ? height + SheetLift + 0.18f * length + 10f : height + BedThickest;
        for (int b = 0; up < highest; b++)
        {
            bottoms.Add(up);
            if (left == 0)
            {
                set++;
                left = 2 + (int)(Seeded.Unit(key, b, 31) * 3f);
                space = rock == CliffRock.Basalt ? Mathf.Lerp(0.8f, 1.4f, Seeded.Unit(key, set, 37)) : rock == CliffRock.Granite ? Mathf.Lerp(4f, 8f, Seeded.Unit(key, set, 37)) : Mathf.Lerp(2.5f, 5.5f, Seeded.Unit(key, set, 37));
            }
            left--;
            sets.Add(set);
            spaces.Add(space);
            float r = Seeded.Unit(key, b, 33);
            bool ledge = rock != CliffRock.Basalt && r < 0.16f;
            bool soft = rock == CliffRock.Bedded && r > 0.72f;
            backs.Add(ledge ? -LedgeReach * Mathf.Lerp(0.6f, 0.85f, Seeded.Unit(key, b, 35)) : soft ? Mathf.Lerp(0.7f, 1.3f, Seeded.Unit(key, b, 35)) : Mathf.Lerp(-0.2f, 0.35f, r));
            up += BedThick(b);
        }
        beds = bottoms.ToArray();
        setback = backs.ToArray();
        jointSet = sets.ToArray();
        spacing = spaces.ToArray();
        bedBottoms = beds;
        clefts = Clefts();
        fallen = Fallen();
    }

    float BedThick(int b) => rock switch
    {
        CliffRock.Bedded => Mathf.Lerp(BedThinnest, BedThickest, Seeded.Unit(key, b, 30)),
        CliffRock.Basalt => Mathf.Lerp(8f, 14f, Seeded.Unit(key, b, 30)),
        _ => Mathf.Lerp(3f, 6f, Seeded.Unit(key, b, 30)),
    };

    List<Cleft> Clefts()
    {
        var list = new List<Cleft>();
        float at = EndBlend + 15f + 30f * Seeded.Unit(key, 0, 40);
        for (int k = 0; at < length - EndBlend - 10f; k++)
        {
            float half = rock == CliffRock.Basalt ? Mathf.Lerp(1.5f, 3.5f, Seeded.Unit(key, k, 41)) : Mathf.Lerp(2f, 5f, Seeded.Unit(key, k, 41));
            float depth = Mathf.Lerp(CleftLeast + 0.4f, MostIn - 1.2f, Seeded.Unit(key, k, 42));
            float from = Seeded.Unit(key, k, 43) < 0.6f ? 0f : height * Mathf.Lerp(0.15f, 0.5f, Seeded.Unit(key, k, 44));
            list.Add(new Cleft(SnapToJoint(at, from), half, depth, from));
            at += Mathf.Lerp(28f, 75f, Seeded.Unit(key, k, 45));
        }
        return list;
    }

    float SnapToJoint(float along, float from)
    {
        var block = BlockAt(along, Mathf.Max(from, 0.1f));
        return along - block.left < block.right - along ? block.left : block.right;
    }

    public int BedAt(float up)
    {
        if (up <= 0f) return 0;
        int lo = 0, hi = beds.Length - 1;
        while (lo < hi)
        {
            int mid = (lo + hi + 1) / 2;
            if (beds[mid] <= up) lo = mid; else hi = mid - 1;
        }
        return lo;
    }

    float BedTop(int b) => b + 1 < beds.Length ? beds[b + 1] : beds[b] + BedThick(b);

    public float SheetAt(float along, float up) => up + SheetLift + 0.18f * along + 6f * Smooth(along / 45f, 50) + 2f * Smooth(along / 14f, 51);

    public FaceBlock BlockAt(float along, float up)
    {
        if (rock == CliffRock.Granite)
        {
            float a = SheetAt(along, up);
            int k = BedAt(a);
            float shift = a - up;
            var (l, r) = Joints(along, k);
            return new FaceBlock(l, r, beds[k] - shift, BedTop(k) - shift);
        }
        int b = BedAt(up);
        var (left, right) = Joints(along, b);
        if (rock == CliffRock.Basalt)
        {
            float step = 0.6f + 0.8f * Seeded.Unit(key, Mathf.FloorToInt(left * 10f), b, 47);
            float bottom = beds[b] + Mathf.Floor((up - beds[b]) / step) * step;
            return new FaceBlock(left, right, bottom, Mathf.Min(bottom + step, BedTop(b)));
        }
        return new FaceBlock(left, right, beds[b], BedTop(b));
    }

    (float, float) Joints(float along, int b)
    {
        float s = spacing[b];
        int salt = jointSet[b];
        int c = Mathf.FloorToInt(along / s);
        float left = Joint(c - 1, s, salt), right = Joint(c + 2, s, salt);
        for (int k = c; k <= c + 1; k++)
        {
            float at = Joint(k, s, salt);
            if (at <= along) left = Mathf.Max(left, at); else right = Mathf.Min(right, at);
        }
        return (left, right);
    }

    float Joint(int c, float s, int salt) => (c + 0.25f * (Seeded.Unit(key, c, salt, 46) - 0.5f)) * s;

    public float Fade(float along) => Edge(Mathf.Min(along, length - along) / EndBlend);

    static float Edge(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    float Smooth(float x, int salt)
    {
        int i = Mathf.FloorToInt(x);
        float t = x - i;
        t = t * t * (3f - 2f * t);
        return Mathf.Lerp(Seeded.Unit(key, i, salt), Seeded.Unit(key, i + 1, salt), t) - 0.5f;
    }

    float Smooth2(float x, float y, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float tx = x - i, ty = y - j;
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);
        float a = Mathf.Lerp(Seeded.Unit(key, i, j, salt), Seeded.Unit(key, i + 1, j, salt), tx);
        float b = Mathf.Lerp(Seeded.Unit(key, i, j + 1, salt), Seeded.Unit(key, i + 1, j + 1, salt), tx);
        return Mathf.Lerp(a, b, ty) - 0.5f;
    }

    public float Form(float along, float up) => FormReach * (1.4f * Smooth(along / FormWave, 1) + 0.6f * Smooth(along / (FormWave * 0.4f), 2)) + 0.4f * FormReach * Smooth(up / 25f + along / 300f, 3) + Panel(along, up);

    public int PanelAt(float along)
    {
        int n = 0;
        foreach (var c in clefts) if (c.along <= along) n++;
        return n;
    }

    public float Panel(float along, float up)
    {
        int n = PanelAt(along);
        float lean = 0.02f * (Seeded.Unit(key, n, 21) - 0.5f) * (along - (n > 0 ? clefts[n - 1].along : 0f));
        return PanelReach * (2f * Seeded.Unit(key, n, 20) - 1f) + Mathf.Clamp(lean, -0.4f, 0.4f) + 0.3f * (up / height - 0.5f) * (Seeded.Unit(key, n, 22) - 0.5f);
    }

    public float Depth(float along, float up) => Fade(along) * Mathf.Clamp(Form(along, up) + Blocks(along, up) + CleftCut(along, up) + Grain(along, up), -MostOut, MostIn);

    public float Relief(float along, float up) => Fade(along) * (Blocks(along, up) + CleftCut(along, up));

    public float Blocks(float along, float up) => rock switch
    {
        CliffRock.Bedded => Bedded(along, up),
        CliffRock.Granite => Sheets(along, up),
        _ => Columns(along, up),
    };

    float Groove(float off, float half, float deep) => off >= half ? 0f : deep * (1f - Edge(off / half));

    float Bedded(float along, float up)
    {
        int b = BedAt(up);
        var block = BlockAt(along, up);
        float back = setback[b] + 0.15f * Smooth(along / 30f, 60 + b % 7);
        float own = 0.2f * (Seeded.Unit(key, Mathf.FloorToInt(block.left * 4f), b, 61) - 0.5f);
        float parting = Groove(Mathf.Min(up - block.bottom, block.top - up), 0.12f, 0.18f);
        bool openLeft = Seeded.Unit(key, Mathf.FloorToInt(block.left * 4f), 66) < 0.35f, openRight = Seeded.Unit(key, Mathf.FloorToInt(block.right * 4f), 66) < 0.35f;
        float joint = Mathf.Max(Groove(along - block.left, openLeft ? 0.2f : 0.06f, openLeft ? 0.5f : 0.05f), Groove(block.right - along, openRight ? 0.2f : 0.06f, openRight ? 0.5f : 0.05f));
        if (Seeded.Unit(key, Mathf.FloorToInt(block.left * 4f), b, 67) < 0.03f) own += 0.45f;
        float worn = 0.12f * Edge((up - block.bottom) / block.Tall) * (setback[b] < 0f ? 1f : 0f);
        return back + own + Mathf.Max(parting, joint) + worn;
    }

    float Sheets(float along, float up)
    {
        float a = SheetAt(along, up);
        int k = BedAt(a);
        var block = BlockAt(along, up);
        float back = setback[k] + 0.2f * Smooth(along / 25f, 62 + k % 7);
        float own = 0.1f * (Seeded.Unit(key, Mathf.FloorToInt(block.left * 4f), k, 63) - 0.5f);
        float within = (a - beds[k]) / (BedTop(k) - beds[k]);
        float lip = 0.35f * within;
        float sheet = Groove(Mathf.Min(a - beds[k], BedTop(k) - a), 0.2f, 0.35f);
        bool open = Seeded.Unit(key, Mathf.FloorToInt(block.left * 4f), 64) < 0.22f;
        float cross = Groove(Mathf.Min(along - block.left, block.right - along), open ? 0.3f : 0.04f, open ? 0.45f : 0.02f);
        return back + own + lip + Mathf.Max(sheet, cross);
    }

    float Columns(float along, float up)
    {
        int b = BedAt(up);
        var block = BlockAt(along, up);
        float own = 0.3f * (Seeded.Unit(key, Mathf.FloorToInt(block.left * 10f), b, 65) - 0.5f) + Mathf.Lerp(-0.4f, 0.6f, Seeded.Unit(key, Mathf.FloorToInt((block.left + 0.5f * block.Wide) / 7f), b, 69));
        float flowTop = (0.6f + 0.8f * Smooth(along / 40f, 71)) * (Groove(Mathf.Max(0f, BedTop(b) - up), 0.9f, 0.5f) + Groove(Mathf.Max(0f, up - beds[b]), 0.3f, 0.2f));
        float seam = Groove(Mathf.Min(along - block.left, block.right - along), 0.07f, 0.18f);
        float crack = Groove(Mathf.Min(up - block.bottom, block.top - up), 0.05f, 0.06f);
        float round = 0.05f * (1f - 4f * Sq((along - block.left) / block.Wide - 0.5f));
        return own + Mathf.Max(Mathf.Max(flowTop, seam), crack) - round;
    }

    static float Sq(float x) => x * x;

    public float CleftCut(float along, float up)
    {
        float cut = 0f;
        foreach (var c in clefts)
        {
            float off = Mathf.Abs(along - c.along);
            float wide = c.half * (1f + 0.25f * Smooth(up / 6f, 70));
            if (off >= wide + 0.5f) continue;
            float rise = c.from <= 0f ? 1f : Edge((up - c.from) / 3f);
            float across = 1f - Edge(Mathf.Max(0f, off - 0.25f * wide) / (0.75f * wide + 0.5f));
            cut = Mathf.Max(cut, c.depth * across * rise);
        }
        return cut;
    }

    public float Top(float along) => height - Fade(along) * TopDrop(along);

    public float TopDrop(float along)
    {
        float drop;
        if (rock == CliffRock.Granite)
        {
            drop = 1.5f + 1.5f * Smooth(along / 20f, 80) + 0.8f * Smooth(along / 6f, 81);
        }
        else
        {
            int b = BedAt(height - 0.01f);
            var block = BlockAt(along, height - 0.01f);
            float run = Mathf.Clamp(1.2f + 3f * Smooth(along / 28f, 84) + 1.2f * Smooth(along / 9f, 85), 0f, 3.4f);
            bool chipped = Seeded.Unit(key, Mathf.FloorToInt(block.left * 10f), 82) < 0.2f;
            if (rock == CliffRock.Basalt)
            {
                drop = 0.8f * run + 0.5f * Seeded.Unit(key, Mathf.FloorToInt(block.left * 10f), 83) + (chipped ? 0.8f : 0f);
            }
            else
            {
                int gone = (int)run + (chipped ? 1 : 0);
                drop = height - beds[b];
                for (int k = 0; k < gone && b - 1 - k >= 0; k++) drop = height - beds[b - 1 - k];
            }
        }
        foreach (var c in clefts)
        {
            float off = Mathf.Abs(along - c.along);
            float reach = c.half * 2.5f + 2f;
            if (off < reach) drop = Mathf.Max(drop, c.depth * 1.3f * (1f - Edge(off / reach)));
        }
        return Mathf.Max(0f, drop);
    }

    public float Grain(float along, float up) => rock switch
    {
        CliffRock.Bedded => GrainReach * (0.6f * Smooth2(along / 0.9f, up / 0.12f, 90) + 0.4f * Smooth2(along / 0.25f, up / 0.25f, 91)),
        CliffRock.Granite => GrainReach * (0.7f * Smooth2(along / 0.35f, up / 0.35f, 92) + 0.3f * Smooth2(along / 0.1f, up / 0.1f, 93)),
        _ => GrainReach * 0.6f * Smooth2(along / 0.2f, up / 0.2f, 94),
    };

    List<FallenBlock> Fallen()
    {
        var list = new List<FallenBlock>();
        int n = 0;
        foreach (var c in clefts)
        {
            int count = 2 + (int)(Seeded.Unit(key, n, 100) * 4f);
            for (int k = 0; k < count; k++, n++) list.Add(FallFrom(c.along + (Seeded.Unit(key, n, 101) - 0.5f) * 2f * c.half, n));
        }
        for (float at = EndBlend + 5f; at < length - EndBlend - 5f; at += 9f, n++)
            if (Seeded.Unit(key, n, 102) < 0.45f) list.Add(FallFrom(at + 6f * Seeded.Unit(key, n, 103), n));
        return list;
    }

    FallenBlock FallFrom(float along, int n)
    {
        float up = Mathf.Lerp(0.3f, Top(along) - 0.3f, Seeded.Unit(key, n, 104));
        var block = BlockAt(along, up);
        float wide = Mathf.Min(block.Wide, BlockLongest), tall = Mathf.Min(block.Tall, BlockLongest);
        float deep = Mathf.Min(wide, tall) * Mathf.Lerp(0.8f, 1.3f, Seeded.Unit(key, n, 105));
        float off = 0.6f * deep + 0.5f + (0.12f * up + 1f) * Seeded.Unit(key, n, 106);
        float at = Mathf.Clamp(along + 2f * (Seeded.Unit(key, n, 107) - 0.5f), EndBlend, length - EndBlend);
        return new FallenBlock(new Vector2(along, up), at, off, 360f * Seeded.Unit(key, n, 108), new Vector3(wide, tall, deep));
    }
}
