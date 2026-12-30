using System.Threading.Tasks;

// A big island's ground squares with fewer triangles from farther off (ThinGround), kept with the island's land (brief 572, LandKept): two seconds of one core to find, as they are raised. Read on a worker as the ground is made; where there are none, each is told as it is found and all are kept once the last is.
public sealed class ThinnedKept : IThinnedSquares
{
    const string Part = "ground thinned";

    readonly LandKept land;
    readonly int[][][] told;
    readonly Task<int[][][]> read;
    int left;

    public ThinnedKept(LandKept land, int squares)
    {
        this.land = land;
        (told, left) = (new int[squares][][], squares);
        read = LowWork.Run(Read);
    }

    int[][][] Read()
    {
        int[][][] all = null;
        bool whole = land.Read(Part, r =>
        {
            all = new int[r.ReadInt32()][][];
            for (int k = 0; k < all.Length; k++)
                if (r.ReadBoolean()) all[k] = System.Array.ConvertAll(ThinGround.Slacks, _ => r.TakeSteps());
        });
        return whole && all.Length == told.Length ? all : null;
    }

    public int[][] Of(int square) => read.Result?[square];

    public void Told(int square, int[][] thinned)
    {
        if (read.Result != null) return;
        told[square] = thinned;
        if (System.Threading.Interlocked.Decrement(ref left) != 0) return;
        land.Keep(Part, w =>
        {
            w.Write(told.Length);
            foreach (var one in told)
            {
                w.Write(one != null);
                if (one == null) continue;
                foreach (var tris in one) w.PutSteps(tris);
            }
        });
    }
}
