using System.Collections.Generic;
using UnityEngine;

// The way up the mountain on foot (brief 312): three loops cut into the slope, each beginning and ending at a landing of the lift, so that one may change from feet to basket at each; five stages by what the light is like, each with its reason to look back, and the sights along it, none more than two minutes from the next at a walk. The line is found on the mountain's own ground: at each step it rises by its stage's grade and lies where the ground is that high.
public sealed class CloudPeakWay
{
    public const float Step = 4f, Half = 1.5f, Shoulder = 7f, StartsOff = 2.2f, MostMinutes = 25f, SightsApart = 120f;

    public enum Stage
    {
        Wood,
        MossyWood,
        GreyHour,
        BareRidge,
        Out,
    }

    public readonly struct Part
    {
        public readonly Stage stage;
        public readonly float from, to, grade;
        public readonly string light, back;

        public Part(Stage stage, float from, float to, float grade, string light, string back)
        {
            this.stage = stage;
            this.from = from;
            this.to = to;
            this.grade = grade;
            this.light = light;
            this.back = back;
        }
    }

    public readonly struct Sight
    {
        public readonly float height;
        public readonly string what;

        public Sight(float height, string what)
        {
            this.height = height;
            this.what = what;
        }
    }

    public static readonly Part[] Parts =
    {
        new(Stage.Wood, CloudPeakGround.Harbour, 1100f, 0.53f, "green shade, the sun in coins", "one's own ship, smaller at each turn"),
        new(Stage.MossyWood, 1100f, 1500f, 0.56f, "grey-green, no shadow, everything drips", "the sea goes out like a lamp"),
        new(Stage.GreyHour, 1500f, 1850f, 0.56f, "one's own hands and the next post", "nothing, and a bell below that says how far one has come"),
        new(Stage.BareRidge, 1850f, 2060f, 0.56f, "white, brighter overhead than ahead", "one's own shadow on the cloud, with a ring round its head"),
        new(Stage.Out, 2060f, CloudPeakGround.Town, 0.56f, "gold, from the side and from below", "the sea of cloud, and the hole one came out of already shut"),
    };

    public static readonly Sight[] Sights =
    {
        new(5f, "the rope that goes up into the cloud"),
        new(110f, "a fall that crosses the way, and a plank behind it"),
        new(220f, "a carrier's rest: a shelf at the height of a back, worn smooth"),
        new(330f, "a gap in the leaves: the ship at her anchor, a thumb long"),
        new(430f, "a tree as wide as a house, hollow, with a bench in it"),
        new(480f, "the turn: the whole bay from end to end"),
        new(530f, "a second fall, and the first one far under it"),
        new(630f, "the wall seen from its side: a basket going up it, tiny"),
        new(750f, "the first landing: a cistern, a wheel, a kettle"),
        new(860f, "ferns higher than a head, a bird that walks ahead"),
        new(960f, "three stones on a stump, and one adds a fourth"),
        new(1060f, "the last look at the sea: the islands under a grey ceiling, close"),
        new(1160f, "the first beards of moss; the drip begins"),
        new(1290f, "a wood of one's own height, every twig a finger thick with moss"),
        new(1410f, "a gutter of split bamboo, heard before it is seen; one drinks"),
        new(1500f, "the second landing: the wheel turns by itself in the grey"),
        new(1610f, "posts with cords, each knotted with how far it is"),
        new(1720f, "a bell one rings, and one answers from above"),
        new(1830f, "the first net, taller than a mast, streaming"),
        new(1930f, "a brightness with no place; the ground is dry"),
        new(2020f, "one's own shadow on the cloud, a ring of light round its head"),
        new(2080f, "out"),
        new(2170f, "the first tips far off, islands in the white"),
        new(2250f, "the town's plank street, from its end"),
    };

    public readonly List<Vector3> line = new();
    public readonly List<Stage> stages = new();
    public readonly List<float> turnsAt = new();
    readonly Dictionary<long, List<int>> near = new();
    const float Cell = 16f;

    public static readonly CloudPeakWay Made = new();

    static Part PartAt(float height)
    {
        foreach (var p in Parts)
            if (height < p.to) return p;
        return Parts[^1];
    }

    CloudPeakWay()
    {
        float home = CloudPeakGround.LiftBearing + StartsOff;
        var stand = new Stand { bearing = home, height = CloudPeakGround.Harbour, off = CloudPeakGround.RadiusAt(home, 6f) };
        for (int k = 1; k < CloudPeakGround.LedgeHeights.Length; k++)
        {
            float to = CloudPeakGround.LedgeHeights[k], low = stand.height, high = to;
            for (int tries = 0; tries < 9; tries++)
            {
                float turn = (low + high) * 0.5f;
                if (Loop(stand, to, turn, null).bearing > home) high = turn;
                else low = turn;
            }
            turnsAt.Add((low + high) * 0.5f);
            stand = Loop(stand, to, turnsAt[^1], line);
        }
        for (int i = 0; i < line.Count; i++)
        {
            stages.Add(PartAt(line[i].y).stage);
            long key = Key(line[i].x, line[i].z);
            if (!near.TryGetValue(key, out var list)) near[key] = list = new List<int>();
            list.Add(i);
        }
    }

    struct Stand
    {
        public float bearing, height, off;
    }

    static Stand Loop(Stand s, float to, float turn, List<Vector3> into)
    {
        while (s.height < to)
        {
            if (into != null)
            {
                var way = CloudPeakGround.Compass(s.bearing) * s.off;
                into.Add(new Vector3(way.x, s.height, way.y));
            }
            float rise = PartAt(s.height).grade * Step, side = s.height < turn ? 1f : -1f, across = 0f, least = 0f, most = Step, next = s.off;
            for (int k = 0; k < 8; k++)
            {
                across = (least + most) * 0.5f;
                next = CloudPeakGround.RadiusNear(s.bearing + side * across / s.off * Mathf.Rad2Deg, Mathf.Max(s.height + rise, 6f), s.off);
                if (across * across + (next - s.off) * (next - s.off) > Step * Step) most = across;
                else least = across;
            }
            s.bearing += side * across / s.off * Mathf.Rad2Deg;
            s.off = next;
            s.height += rise;
        }
        return s;
    }

    static long Key(float x, float z) => ((long)Mathf.FloorToInt(x / Cell) << 32) ^ (uint)Mathf.FloorToInt(z / Cell);

    public float Off(Vector2 p, out float height)
    {
        float best = float.MaxValue;
        height = 0f;
        for (int k = 0; k < 9; k++)
            if (near.TryGetValue(Key(p.x + (k % 3 - 1) * Cell, p.y + (k / 3 - 1) * Cell), out var some)) best = Nearest(some, p, best, ref height);
        return best;
    }

    float Nearest(List<int> some, Vector2 p, float best, ref float height)
    {
        foreach (int i in some)
        {
            int j = Mathf.Min(i + 1, line.Count - 1);
            Vector2 from = new(line[i].x, line[i].z), along = new Vector2(line[j].x, line[j].z) - from;
            float t = Mathf.Clamp01(Vector2.Dot(p - from, along) / Mathf.Max(along.sqrMagnitude, 1e-4f)), off = (p - from - along * t).magnitude;
            if (off >= best) continue;
            best = off;
            height = Mathf.Lerp(line[i].y, line[j].y, t);
        }
        return best;
    }

    public float Ground(Vector2 p)
    {
        float natural = CloudPeakGround.Natural(p), off = Off(p, out float cut);
        return off > Shoulder ? natural : Mathf.Lerp(cut, natural, CloudPeakGround.Eased(Half, Shoulder, off));
    }

    public float Seconds(float fromHeight, float toHeight, float pace, System.Func<float, float> climb)
    {
        float seconds = 0f;
        for (int i = 1; i < line.Count; i++)
        {
            if (line[i].y <= fromHeight || line[i].y > toHeight) continue;
            var d = line[i] - line[i - 1];
            float flat = new Vector2(d.x, d.z).magnitude;
            seconds += flat / (pace * climb(d.y / Mathf.Max(flat, 0.01f)));
        }
        return seconds;
    }

    public Vector3 At(float height)
    {
        foreach (var p in line)
            if (p.y >= height) return p;
        return line[^1];
    }
}
