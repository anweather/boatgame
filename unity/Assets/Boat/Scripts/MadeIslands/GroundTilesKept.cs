// A made island's ground tiles in its own file (brief 572, LandKept): each of their numbers over all the tiles in a row as a part of its own, so that as many cores read them as there are.
using System.IO;

public static class GroundTilesKept
{
    static readonly (string part, System.Func<MadeGround.TileMade, float[]> of, System.Action<MadeGround.TileMade, float[]> to)[] told =
    {
        ("ground heights", t => t.heights, (t, all) => t.heights = all),
        ("ground corals", t => t.corals, (t, all) => t.corals = all),
        ("ground rocks", t => t.rocks, (t, all) => t.rocks = all),
        ("ground inlands", t => t.inlands, (t, all) => t.inlands = all),
        ("ground sands", t => t.sands, (t, all) => t.sands = all),
    };

    const string Kinds = "ground kinds";

    const int Tile = MadeGround.Tile;

    public static void Warm(MadeGround ground, LandKept land)
    {
        int across = ground.TilesWarmed;
        if (Taken(ground, land, across)) return;
        ground.Warm();
        var made = new MadeGround.TileMade[across * across];
        for (int k = 0; k < made.Length; k++) made[k] = ground.TileAt(k % across, k / across);
        foreach (var (part, of, _) in told)
            land.Keep(part, w =>
            {
                var all = new float[made.Length * Tile * Tile];
                for (int k = 0; k < made.Length; k++) of(made[k]).CopyTo(all, k * Tile * Tile);
                w.PutNear(all, Tile);
            });
        land.Keep(Kinds, w =>
        {
            var all = new byte[made.Length * 2 * Tile * Tile];
            for (int k = 0; k < made.Length; k++) made[k].grounds.CopyTo(all, k * 2 * Tile * Tile);
            w.Put(all);
        });
    }

    static bool Taken(MadeGround ground, LandKept land, int across)
    {
        const int Many = Tile * Tile;
        var read = new MadeGround.TileMade[across * across];
        for (int k = 0; k < read.Length; k++) read[k] = new MadeGround.TileMade();
        if (!land.Read(Kinds, r =>
            {
                var all = r.Take<byte>();
                if (all.Length != read.Length * 2 * Many) throw new InvalidDataException("another island's ground");
                for (int k = 0; k < read.Length; k++) read[k].grounds = Cut(all, k * 2 * Many, 2 * Many);
            })) return false;
        int whole = 0;
        LowWork.For(0, told.Length, p =>
        {
            var (part, _, to) = told[p];
            if (land.Read(part, r =>
                {
                    var all = r.TakeNear();
                    if (all.Length != read.Length * Many) throw new InvalidDataException("another island's ground");
                    for (int k = 0; k < read.Length; k++) to(read[k], part == told[0].part || part == told[3].part ? Cut(all, k * Many, Many) : MadeGround.Kept(Cut(all, k * Many, Many)));
                })) System.Threading.Interlocked.Increment(ref whole);
        });
        if (whole < told.Length) return false;
        for (int k = 0; k < read.Length; k++) ground.Put(k % across, k / across, read[k]);
        return true;
    }

    static T[] Cut<T>(T[] all, int from, int count)
    {
        var one = new T[count];
        System.Array.Copy(all, from, one, 0, count);
        return one;
    }
}
