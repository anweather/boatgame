using System.Collections.Generic;
using UnityEngine;

// A big island's plants, each square of Wide metres worked out by itself, whatever was worked out before it and on whatever machine (#1727). Every place its rules try has a turn of its own, from the seed: of two that want the same room the one whose rule comes first has it, and of one rule the one whose turn is lower (Goes), asked back from neighbour to neighbour only as far as they touch. So no square knows how many came before it, and none shows a seam. What has a trunk, a crown or is seen from farther than Near is laid over the whole island as it is made (Standing), for the shade, the solid trunks, the animals and the woods from the sea; the rest, nine in ten of all, a square at a time as an eye comes near (Low).
public sealed class PlantSquares
{
    public const float Wide = 128f, From = 400f, Near = 520f, Bin = 8f;
    const int TurnSalt = 97, Unasked = 0, Asking = 1, Taken = 2, Refused = 3;

    readonly IslandPlanting ground;
    readonly PlantRule[] rules;
    readonly float half;
    readonly float[] most;
    readonly bool[] stands, laid;
    readonly int shading;
    readonly KnownRoom known;

    internal PlantSquares(IslandPlanting ground, PlantRule[] rules, float half)
    {
        this.ground = ground;
        this.rules = rules;
        this.half = half;
        known = new KnownRoom(half);
        most = new float[rules.Length];
        stands = new bool[rules.Length];
        laid = new bool[rules.Length];
        shading = rules.Length;
        for (int r = rules.Length - 1; r >= 0; r--)
        {
            most[r] = rules[r].room * rules[r].size.y;
            stands[r] = Stands(rules[r]);
            if (rules[r].crown <= 0f) shading = r;
        }
    }

    public static bool Stands(PlantRule rule) => rule.crown > 0f || rule.stem > 0f || SeenFar(rule.kind);

    public static bool SeenFar(IslandPlant kind) => kind is IslandPlant.AirKelp or IslandPlant.WhaleRibs or IslandPlant.IceWindow or IslandPlant.NailStone or IslandPlant.JawGate or IslandPlant.ShutEye or IslandPlant.DesertRose or IslandPlant.WarmPools or IslandPlant.RainClam or IslandPlant.EggSeat or IslandPlant.WindFlutes or IslandPlant.StormLeft;

    public int Across => 2 * Mathf.CeilToInt(half / Wide);

    internal void Standing(List<PlantedPiece> pieces, List<PalmPlan.Standing> shade)
    {
        Lay(r => r < shading, pieces, shade);
        ground.Shaded();
        Lay(r => r >= shading && stands[r], pieces, shade);
    }

    void Lay(System.Predicate<int> which, List<PlantedPiece> pieces, List<PalmPlan.Standing> shade)
    {
        int across = Across;
        var made = new List<Place>[across * across];
        GridRows.Each(made.Length, k => made[k] = new Asked(this).In(k % across - across / 2, k / across - across / 2, which));
        foreach (var square in made)
            foreach (var p in square)
            {
                pieces.Add(p.piece);
                known.Add(p.rule, p.piece.Local, p.room);
                if (p.crown > 0f) shade.Add(IslandPlanting.ShadeOf(p.piece, p.crown));
            }
        known.Sort();
        for (int r = 0; r < rules.Length; r++) laid[r] |= which(r);
    }

    internal void PutStanding(System.IO.BinaryWriter w) => known.Put(w);

    internal void TakeStanding(System.IO.BinaryReader r)
    {
        known.Take(r);
        for (int k = 0; k < rules.Length; k++) laid[k] |= k < shading || stands[k];
    }

    public void Raised(List<Vector2> standing)
    {
        standing.Clear();
        standing.TrimExcess();
        ground.pieces.Clear();
        ground.pieces.TrimExcess();
        ground.shade.Clear();
        ground.shade.TrimExcess();
    }

    public List<PlantedPiece> Low(int x, int z, System.Predicate<IslandPlant> only = null)
    {
        var pieces = new List<PlantedPiece>();
        foreach (var p in new Asked(this).In(x, z, r => !stands[r] && (only == null || only(rules[r].kind)))) pieces.Add(p.piece);
        return pieces;
    }

    public List<PlantedPiece> InEverySquare(System.Func<int, int, List<PlantedPiece>> of, List<PlantedPiece> before = null)
    {
        int across = Across;
        var made = new List<PlantedPiece>[across * across];
        GridRows.Each(made.Length, k => made[k] = of(k % across - across / 2, k / across - across / 2));
        var all = before == null ? new List<PlantedPiece>() : new List<PlantedPiece>(before);
        foreach (var square in made) all.AddRange(square);
        return all;
    }

    struct Place
    {
        public PlantedPiece piece;
        public float room, crown, turn;
        public int i, j;
        public byte k, rule, state;

        public bool Before(in Place o) => turn != o.turn ? turn < o.turn : j != o.j ? j < o.j : i != o.i ? i < o.i : k < o.k;
    }

    sealed class KnownRoom
    {
        readonly int across;
        readonly float half;
        readonly List<(int bin, Vector2 at, float room, int rule)> all = new();
        int[] first;

        public KnownRoom(float half)
        {
            this.half = half;
            across = Mathf.CeilToInt(half * 2f / Bin) + 1;
            first = new int[across * across + 1];
        }

        int Of(float at) => Mathf.Clamp(Mathf.FloorToInt((at + half) / Bin), 0, across - 1);

        public void Add(int rule, Vector2 at, float room)
        {
            if (room > 0f) all.Add((Of(at.y) * across + Of(at.x), at, room, rule));
        }

        public void Put(System.IO.BinaryWriter w)
        {
            w.Put(all.ConvertAll(o => o.at).ToArray());
            w.Put(all.ConvertAll(o => o.room).ToArray());
            w.Put(all.ConvertAll(o => (byte)o.rule).ToArray());
        }

        public void Take(System.IO.BinaryReader r)
        {
            var (at, room, rule) = (r.Take<Vector2>(), r.Take<float>(), r.Take<byte>());
            all.Clear();
            for (int k = 0; k < at.Length; k++) Add(rule[k], at[k], room[k]);
            Sort();
        }

        public void Sort()
        {
            all.Sort((a, b) => a.bin != b.bin ? a.bin.CompareTo(b.bin) : a.rule != b.rule ? a.rule.CompareTo(b.rule) : a.at.x != b.at.x ? a.at.x.CompareTo(b.at.x) : a.at.y.CompareTo(b.at.y));
            all.TrimExcess();
            first = new int[across * across + 1];
            foreach (var one in all) first[one.bin + 1]++;
            for (int b = 0; b < across * across; b++) first[b + 1] += first[b];
        }

        public bool Free(Vector2 p, float room, float reach, int rule)
        {
            int i0 = Of(p.x - reach), i1 = Of(p.x + reach), j0 = Of(p.y - reach), j1 = Of(p.y + reach);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                    if (!Free(j * across + i, p, room, rule)) return false;
            return true;
        }

        bool Free(int bin, Vector2 p, float room, int rule)
        {
            for (int k = first[bin]; k < first[bin + 1] && all[k].rule < rule; k++)
            {
                var o = all[k];
                float apart = room + o.room, x = o.at.x - p.x, y = o.at.y - p.y;
                if (x * x + y * y < apart * apart) return false;
            }
            return true;
        }
    }

    readonly struct Box
    {
        readonly float x0, z0, x1, z1;

        public Box(float x, float z, float wide) => (x0, z0, x1, z1) = (x * wide, z * wide, (x + 1f) * wide, (z + 1f) * wide);

        public bool Holds(Vector3 at) => at.x >= x0 && at.x < x1 && at.z >= z0 && at.z < z1;

        public (int i0, int i1, int j0, int j1) Cells(PlantRule rule, float half)
        {
            float past = rule.group > 0 ? rule.groupReach * Mathf.Sqrt((rule.group + 0.5f) / rule.group) * 1.001f : 0f;
            int last = IslandPlanting.CellsOf(rule, half) - 1;
            int Of(float at) => Mathf.Clamp(Mathf.FloorToInt((at + half) / rule.every), 0, last);
            return (Of(x0 - past), Of(x1 + past), Of(z0 - past), Of(z1 + past));
        }
    }

    sealed class Asked
    {
        readonly PlantSquares all;
        readonly Dictionary<long, (int from, int count)> cells = new();
        readonly Dictionary<long, int[]> bins = new();
        readonly List<IslandPlanting.Tried> tried = new();
        readonly List<int> held = new();
        Place[] places = new Place[1024];
        int count;

        public Asked(PlantSquares all) => this.all = all;

        static long Key(int rule, int i, int j) => ((long)rule << 48) ^ ((long)(i + (1 << 22)) << 24) ^ (long)(j + (1 << 22));

        public List<Place> In(int x, int z, System.Predicate<int> which)
        {
            var found = new List<Place>();
            var box = new Box(x, z, Wide);
            for (int r = 0; r < all.rules.Length; r++)
                if (which(r)) Going(Within(r, box), found);
            return found;
        }

        void Going(int[] tried, List<Place> found)
        {
            foreach (int k in tried)
                if (Goes(k)) found.Add(places[k]);
        }

        int[] Within(int r, Box box)
        {
            held.Clear();
            var (i0, i1, j0, j1) = box.Cells(all.rules[r], all.half);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++) Hold(Cell(r, i, j), box);
            return held.Count == 0 ? System.Array.Empty<int>() : held.ToArray();
        }

        void Hold((int from, int count) cell, Box box)
        {
            for (int k = cell.from; k < cell.from + cell.count; k++)
                if (box.Holds(places[k].piece.at)) held.Add(k);
        }

        (int from, int count) Cell(int r, int i, int j)
        {
            long key = Key(r, i, j);
            if (cells.TryGetValue(key, out var known)) return known;
            tried.Clear();
            all.ground.Try(all.rules[r], r, i, j, tried);
            int from = count;
            if (tried.Count > 0)
            {
                float turn = all.ground.R(r, TurnSalt, i, j);
                while (count + tried.Count > places.Length) System.Array.Resize(ref places, places.Length * 2);
                for (int k = 0; k < tried.Count; k++) places[count++] = new Place { piece = tried[k].piece, room = tried[k].room, crown = tried[k].crown, turn = turn, i = i, j = j, k = (byte)k, rule = (byte)r };
            }
            return cells[key] = (from, count - from);
        }

        int[] InBin(int r, int x, int z)
        {
            long key = Key(r, x, z);
            return bins.TryGetValue(key, out var known) ? known : bins[key] = Within(r, new Box(x, z, Bin));
        }

        bool Goes(int which)
        {
            if (places[which].state != Unasked) return places[which].state == Taken;
            places[which].state = Asking;
            bool goes = Free(which);
            places[which].state = goes ? (byte)Taken : (byte)Refused;
            return goes;
        }

        bool Free(int which)
        {
            var me = places[which];
            var p = me.piece.Local;
            if (!all.ground.Room(p, me.room) || !all.known.Free(p, me.room, me.room + all.ground.Roomiest, me.rule)) return false;
            for (int r = 0; r <= me.rule; r++)
                if (!all.laid[r] && all.most[r] > 0f && (r < me.rule || me.room > 0f) && !FreeOf(r, which)) return false;
            return true;
        }

        bool FreeOf(int r, int which)
        {
            var p = places[which].piece.Local;
            float reach = places[which].room + all.most[r];
            int x0 = Mathf.FloorToInt((p.x - reach) / Bin), x1 = Mathf.FloorToInt((p.x + reach) / Bin), z0 = Mathf.FloorToInt((p.y - reach) / Bin), z1 = Mathf.FloorToInt((p.y + reach) / Bin);
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                    if (YieldsAny(which, InBin(r, x, z))) return false;
            return true;
        }

        bool YieldsAny(int which, int[] to)
        {
            foreach (int o in to)
                if (Yields(which, o)) return true;
            return false;
        }

        bool Yields(int which, int to)
        {
            if (to == which || places[to].room <= 0f || places[to].rule == places[which].rule && !places[to].Before(places[which])) return false;
            float apart = places[which].room + places[to].room, dx = places[to].piece.at.x - places[which].piece.at.x, dz = places[to].piece.at.z - places[which].piece.at.z;
            return dx * dx + dz * dz < apart * apart && Goes(to);
        }
    }
}
