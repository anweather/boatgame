using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The forest island's cliffs (C185), the half the core holds: how near the eye each chunk of the cut rock is shown at which level, the chunks made at 2 m on a worker with the island, which finer chunks a coarse one holds, and the joints' rows the cliff shader reads; drawing and streaming them in Unity is CliffRockStep.cs.
public sealed partial class CliffRockStep : RaisingStep
{
    public const float FineReach = 64f, FineLetGo = 80f, NearReach = 150f, NearLetGo = 180f, SliceMs = 2f;
    public const int MostMaking = 3;

    public sealed partial class Chunk
    {
        public ForestRock.Key key;
        public ForestRock.Piece piece;
        public Task<ForestRock.Piece> making;
        public Task baking;
        public bool ready;
        public int shown = ForestRock.Mid;
    }

    public sealed partial class Made
    {
        public ForestRock rock;
        public ForestRock.Piece[] midPieces;
        public readonly List<Chunk> mid = new();
        public HashSet<ForestRock.Key> fineListed;
        public readonly Dictionary<ForestRock.Key, Chunk> fine = new();
        public int fineMade;
        public bool busy;
    }

    public const int MostBeds = 128, JointTexels = 8192;
    public const float JointsFrom = -6f;

    public override int MakeOrder => 1;
    public override int RaiseOrder => 3;

    public override void Make(RaisedIsland island)
    {
        var rock = CliffsStep.RockOf(island);
        if (rock == null) return;
        var g = island.Of<Made>();
        g.rock = rock;
        var keys = rock.Chunks(ForestRock.Mid);
        var pieces = new ForestRock.Piece[keys.Count];
        LowWork.For(0, keys.Count, k => pieces[k] = rock.Mesh(keys[k]));
        g.midPieces = pieces;
        g.fineListed = new HashSet<ForestRock.Key>(rock.Chunks(ForestRock.Fine));
    }

    static float Texel(CliffFace face) => (face.frame.length - 2f * JointsFrom) / JointTexels;

    public static Vector2[] JointRows(ForestCliffs cliffs, out int count)
    {
        var beds = cliffs.beds.beds;
        count = Mathf.Min(beds.Count, MostBeds);
        int rows = count;
        var faces = new[] { cliffs.sea, cliffs.falls };
        var data = new Vector2[JointTexels * rows * 2];
        LowWork.For(0, rows * 2, row =>
        {
            var face = faces[row / rows];
            int b = row % rows;
            var joints = face.Columns(b);
            float texel = Texel(face);
            int lo = 0;
            for (int x = 0; x < JointTexels; x++)
            {
                float u = JointsFrom + (x + 0.5f) * texel;
                while (lo < joints.Length - 2 && joints[lo + 1] <= u) lo++;
                data[row * JointTexels + x] = new Vector2(u - joints[lo], joints[lo + 1] - joints[lo]);
            }
        });
        return data;
    }

    public override bool Busy(RaisedIsland island) => island.Of<Made>().busy;

    static float Away(ForestRock rock, ForestRock.Key key, Vector3 eye)
    {
        var min = rock.Min(key);
        float size = ForestRock.Size(key.level);
        var near = new Vector3(Mathf.Clamp(eye.x, min.x, min.x + size), Mathf.Clamp(eye.y, min.y, min.y + size), Mathf.Clamp(eye.z, min.z, min.z + size));
        return (near - eye).magnitude;
    }

    static IEnumerable<ForestRock.Key> Within(ForestRock.Key mid, int level)
    {
        if (level == ForestRock.Near)
        {
            yield return new ForestRock.Key(mid.x, mid.y, mid.z, ForestRock.Near);
            yield break;
        }
        for (int a = 0; a < 2; a++)
            for (int b = 0; b < 2; b++)
                for (int c = 0; c < 2; c++) yield return new ForestRock.Key(mid.x * 2 + a, mid.y * 2 + b, mid.z * 2 + c, ForestRock.Fine);
    }

    public static int Wanted(float away, int shown)
    {
        if (away < FineReach || shown == ForestRock.Fine && away < FineLetGo) return ForestRock.Fine;
        if (away < NearReach || shown <= ForestRock.Near && away < NearLetGo) return ForestRock.Near;
        return ForestRock.Mid;
    }

    static bool Kept(int other, int level) => other == ForestRock.Near && level == ForestRock.Fine;
}
