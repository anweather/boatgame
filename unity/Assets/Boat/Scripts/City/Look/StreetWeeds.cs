using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The weeds of a great city's paved streets round an eye (#1769): which of the chalk downs' plants stands for each growth of the paving (Kinds: a tuft, a weed, a flower), and, kept in squares, those near enough to be drawn (Near), each with its place, its plant's shape and its level by its distance, as PavingWeeds thins them, sooner where they crowd (more than Roomy in a square). The places are the city's own.
public sealed class StreetWeeds
{
    public const float Square = 8f;
    public const int Roomy = 90;

    public readonly struct Weed
    {
        public readonly IslandPlant plant;
        public readonly int shape;
        public readonly Vector3 at;
        public readonly float size, tall, rank, turn;
        public readonly Vector2 slope;

        public Weed(IslandPlant plant, int shape, Vector3 at, float size, float tall, float rank, float turn, Vector2 slope)
        {
            this.plant = plant;
            this.shape = shape;
            this.at = at;
            this.size = size;
            this.tall = tall;
            this.rank = rank;
            this.turn = turn;
            this.slope = slope;
        }
    }

    static readonly (IslandPlant plant, float size)[][] Kinds =
    {
        new[] { (IslandPlant.Marram, 0.3f), (IslandPlant.MeadowGrass, 0.6f), (IslandPlant.Marram, 0.42f) },
        new[] { (IslandPlant.Bracken, 0.3f), (IslandPlant.MeadowGrass, 0.45f), (IslandPlant.Bracken, 0.2f) },
        new[] { (IslandPlant.Daisy, 0.6f), (IslandPlant.Poppy, 0.5f), (IslandPlant.Daisy, 0.5f) },
    };

    public static IEnumerable<IslandPlant> Plants => Kinds.SelectMany(k => k.Select(p => p.plant));

    readonly Dictionary<(int, int), List<Weed>> squares = new();

    public int Count { get; private set; }

    public StreetWeeds(IEnumerable<(PavingGrowth growth, Vector3 at, Vector2 slope)> growths)
    {
        foreach (var (g, at, slope) in growths)
        {
            var (plant, size) = Kinds[(int)g.kind][(int)(g.turn * 7.3f) % 3];
            var key = (Mathf.FloorToInt(at.x / Square), Mathf.FloorToInt(at.z / Square));
            if (!squares.TryGetValue(key, out var list)) squares[key] = list = new List<Weed>();
            list.Add(new Weed(plant, (int)(g.turn * 3.1f), at, g.size * size, g.size, g.rank, g.turn, slope));
            Count++;
        }
    }

    public void Near(Vector3 eye, float dot, System.Action<Weed, int, Matrix4x4> found)
    {
        int x0 = Mathf.FloorToInt((eye.x - PavingWeeds.Farthest) / Square), x1 = Mathf.FloorToInt((eye.x + PavingWeeds.Farthest) / Square), z0 = Mathf.FloorToInt((eye.z - PavingWeeds.Farthest) / Square), z1 = Mathf.FloorToInt((eye.z + PavingWeeds.Farthest) / Square);
        for (int x = x0; x <= x1; x++)
            for (int z = z0; z <= z1; z++)
            {
                if (squares.TryGetValue((x, z), out var list)) Near(list, eye, dot, found);
            }
    }

    static void Near(List<Weed> list, Vector3 eye, float dot, System.Action<Weed, int, Matrix4x4> found)
    {
        float room = Mathf.Min(1f, Mathf.Sqrt(Roomy / (float)list.Count));
        foreach (var w in list)
        {
            float away = (w.at - eye).magnitude / room, shown = PavingWeeds.Shown(w.tall, w.rank, away, dot);
            if (shown > 0.02f) found(w, PavingWeeds.LevelAt(w.tall, away * room), Placed(w, w.size * shown));
        }
    }

    static Matrix4x4 Placed(in Weed w, float size)
    {
        var m = Matrix4x4.TRS(w.at, Quaternion.Euler(0f, w.turn, 0f), Vector3.one * size);
        m.m10 += w.slope.x * m.m00 + w.slope.y * m.m20;
        m.m12 += w.slope.x * m.m02 + w.slope.y * m.m22;
        return m;
    }
}
