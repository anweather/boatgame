// What of the ring's broken stone is held and what must fall (#1660): the whole ring as metre cubes, the very places its skin is made from, asked by RockHold a square with its surroundings at a time until nothing more falls; what fell is air to the skin from then on, and lies below as stones. The skin as drawn is asked too, but only for its small pieces: the great ones have been weighed as cubes, and a hair's gap in the skin would let an arch go. Last the file itself is asked (Loosed): a lip that making the skin light has folded inside out reads as a pillar of rock under it, so the whole pillar's height is trimmed.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class DoorHold
{
    public const int Half = 640, Side = 2 * Half + 1, Low = -16, Tall = 384, Words = Tall / 64;
    const int Square = 96, Beside = 32;

    readonly ulong[] rock = new ulong[Side * Side * Words], gone = new ulong[Side * Side * Words];
    public readonly List<(Vector3 at, float volume)> fell = new();

    static int Word(int x, int y, int z) => ((z + Half) * Side + x + Half) * Words + (y - Low) / 64;

    static bool Within(int x, int y, int z) => x >= -Half && z >= -Half && x <= Half && z <= Half && y >= Low && y < Low + Tall;

    public bool Gone(int x, int y, int z) => Within(x, y, z) && (gone[Word(x, y, z)] >> (y - Low & 63) & 1) != 0;

    public bool Gone(Vector3 p) => Gone(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), Mathf.RoundToInt(p.z));

    bool Rock(int x, int y, int z) => (rock[Word(x, y, z)] >> (y - Low & 63) & 1) != 0;

    public Vector3 Broken(Vector3 at)
    {
        var sum = Vector3.zero;
        int i = Mathf.RoundToInt(at.x), j = Mathf.RoundToInt(at.y), k = Mathf.RoundToInt(at.z);
        for (int c = 0; c < 27; c++)
        {
            int x = i + c % 3 - 1, y = j + c / 3 % 3 - 1, z = k + c / 9 - 1;
            if (Within(x, y, z) && Rock(x, y, z)) sum += at - new Vector3(x, y, z);
        }
        return sum.sqrMagnitude > 0f ? sum.normalized : Vector3.up;
    }

    public DoorHold(DoorBake bake, IReadOnlyList<(int i, int j)> tiles, string kept, Action<string> say)
    {
        if (!File.Exists(kept))
        {
            int done = 0;
            Parallel.ForEach(tiles, new ParallelOptions { MaxDegreeOfParallelism = 4 }, t =>
            {
                var body = bake.Body(t.i, t.j);
                Parallel.For(0, Square, dz =>
                {
                    int z = t.j * Square + dz;
                    for (int x = t.i * Square; x < (t.i + 1) * Square; x++)
                        for (int y = Low; y < Low + Tall; y++)
                        {
                            var p = new Vector3(x, y, z);
                            float old = bake.field.Old(p);
                            if (old > 26f && y > 34 || old >= -13f && !body.Solid(p)) continue;
                            rock[Word(x, y, z)] |= 1UL << (y - Low & 63);
                        }
                });
                if (System.Threading.Interlocked.Increment(ref done) % 20 == 0) say($"{done} squares asked");
            });
            using var w = new BinaryWriter(File.Create(kept));
            foreach (ulong u in rock) w.Write(u);
        }
        else
        {
            using var r = new BinaryReader(new MemoryStream(File.ReadAllBytes(kept)));
            for (int k = 0; k < rock.Length; k++) rock[k] = r.ReadUInt64();
        }
        this.bake = bake;
        this.tiles = tiles;
        Settle(say);
    }

    readonly DoorBake bake;
    readonly IReadOnlyList<(int i, int j)> tiles;
    public readonly HashSet<(int, int, int)> drums = new();
    const float WholeFrom = 0.4f;
    const int Crumb = 3, Beyond = 10, MostSeen = 500, LipOver = 26;
    const float Trusted = 0.7f;
    static readonly Vector3[] Offs = { new(0.004f, 0f, 0.004f), new(0.0137f, 0.5f, 0.0171f) };

    static bool Mine(int v) => v >= Beside && v < Square + Beside;

    public void Settle(Action<string> say)
    {
        for (int pass = 1; pass <= 9; pass++)
        {
            int before = fell.Count, blocks = 0;
            var had = (ulong[])gone.Clone();
            for (int turn = 0; turn < 4; turn++)
                Parallel.ForEach(tiles.Where(t => (t.i & 1) + 2 * (t.j & 1) == turn), new ParallelOptions { MaxDegreeOfParallelism = 4 }, t => Ask(t.i, t.j));
            var hurt = tiles.Where(t => New(had, t).Any()).ToList();
            var whole = new HashSet<(int, int, int)>[hurt.Count];
            Parallel.For(0, hurt.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k => whole[k] = Broken(hurt[k], had));
            foreach (var some in whole)
                foreach (var block in some)
                    if (drums.Add(block)) blocks++;
            say($"asked {pass} times: {fell.Count} stones without a hold, {fell.Sum(f => f.volume):0} m3; {blocks} blocks more went whole; the largest {string.Join(", ", fell.OrderByDescending(f => f.volume).Take(4).Select(f => $"{f.volume:0} m3 at {f.at}"))}");
            if (fell.Count == before && blocks == 0) break;
        }
        fell.Sort((a, b) => (a.at.x, a.at.y, a.at.z).CompareTo((b.at.x, b.at.y, b.at.z)));
    }

    IEnumerable<(int x, int y, int z)> New(ulong[] had, (int i, int j) t)
    {
        for (int z = t.j * Square; z < (t.j + 1) * Square; z++)
            for (int x = t.i * Square; x < (t.i + 1) * Square; x++)
                for (int w = 0; w < Words; w++)
                {
                    int o = Word(x, Low, z) + w;
                    ulong more = gone[o] & ~had[o];
                    for (int y = 0; more != 0UL; y++, more >>= 1)
                        if ((more & 1UL) != 0UL) yield return (x, Low + w * 64 + y, z);
                }
    }

    HashSet<(int, int, int)> Broken((int i, int j) t, ulong[] had)
    {
        var body = bake.Body(t.i, t.j);
        var whole = new HashSet<(int, int, int)>();
        var asked = new HashSet<(int, int, int)>();
        var line = new List<(int x, int y, int z)>();
        foreach (var from in New(had, t).ToList())
        {
            if (!asked.Add(from)) continue;
            var own = body.BlockAt(new Vector3(from.x, from.y, from.z));
            if (own == default) continue;
            line.Clear();
            line.Add(from);
            int went = 0;
            for (int at = 0; at < line.Count && line.Count < 4000; at++)
            {
                var (x, y, z) = line[at];
                if (Gone(x, y, z)) went++;
                for (int s = 0; s < 6; s++)
                {
                    var o = (x: x + (s == 0 ? 1 : s == 1 ? -1 : 0), y: y + (s == 2 ? 1 : s == 3 ? -1 : 0), z: z + (s == 4 ? 1 : s == 5 ? -1 : 0));
                    if (!Within(o.x, o.y, o.z) || !Rock(o.x, o.y, o.z) && !Gone(o.x, o.y, o.z) || asked.Contains(o) || !body.BlockAt(new Vector3(o.x, o.y, o.z)).Equals(own)) continue;
                    asked.Add(o);
                    line.Add(o);
                }
            }
            if (went < WholeFrom * line.Count) continue;
            whole.Add(own);
            lock (gone)
                foreach (var (x, y, z) in line)
                {
                    int o = Word(x, y, z);
                    ulong bit = 1UL << (y - Low & 63);
                    rock[o] &= ~bit;
                    gone[o] &= ~bit;
                }
        }
        return whole;
    }

    public List<(int i, int j)> Seen(Vector3[] at, int[] tris)
    {
        const int N = Square + 2 * Beside;
        var hurt = new System.Collections.Concurrent.ConcurrentDictionary<(int i, int j), bool>();
        Parallel.ForEach(tiles, new ParallelOptions { MaxDegreeOfParallelism = 4 }, t =>
        {
            int x0 = t.i * Square - Beside, z0 = t.j * Square - Beside;
            var near = new List<int>();
            for (int k = 0; k < tris.Length; k += 3)
            {
                Vector3 a = at[tris[k]], b = at[tris[k + 1]], c = at[tris[k + 2]];
                if (Mathf.Max(a.x, Mathf.Max(b.x, c.x)) < x0 || Mathf.Min(a.x, Mathf.Min(b.x, c.x)) > x0 + N || Mathf.Max(a.z, Mathf.Max(b.z, c.z)) < z0 || Mathf.Min(a.z, Mathf.Min(b.z, c.z)) > z0 + N) continue;
                near.Add(tris[k]);
                near.Add(tris[k + 1]);
                near.Add(tris[k + 2]);
            }
            foreach (var off in Offs)
            {
                var cubes = new SkinCubes(new Vector3(x0, Low, z0) + off, N, Tall, N, 1f);
                cubes.Add(at, near);
                var hold = new RockHold(N, Tall, N);
                hold.Fall(cubes.Grid(), 1f, Trusted);
                int first = 0;
                foreach (var (count, _) in hold.fell)
                {
                    for (int k = first; k < first + count && count is >= Crumb and <= MostSeen; k++)
                        for (int over = 0; over <= (off.y > 0f ? 1 : 0); over++)
                        {
                            int c = hold.went[k] / Tall, x = c % N, z = c / N, y = Mathf.Min(Tall - 1, hold.went[k] % Tall + over);
                            if (!Mine(x) || !Mine(z) || !Within(x0 + x, Low + y, z0 + z)) continue;
                            bool still = Gone(x0 + x, Low + y, z0 + z);
                            if (still && !Round(x0 + x, Low + y, z0 + z).Any(o => Rock(o.x, o.y, o.z))) continue;
                            int Edge(int v) => v < Beside + Beyond ? -1 : v >= Beside + Square - Beyond ? 1 : 0;
                            foreach (int a in new[] { 0, Edge(x) })
                                foreach (int b in new[] { 0, Edge(z) }) hurt.TryAdd((t.i + a, t.j + b), true);
                            lock (gone)
                            {
                                rock[Word(x0 + x, Low + y, z0 + z)] &= ~(1UL << (y & 63));
                                gone[Word(x0 + x, Low + y, z0 + z)] |= 1UL << (y & 63);
                                foreach (var o in Round(x0 + x, Low + y, z0 + z))
                                    if (still)
                                    {
                                        rock[Word(o.x, o.y, o.z)] &= ~(1UL << (o.y - Low & 63));
                                        gone[Word(o.x, o.y, o.z)] |= 1UL << (o.y - Low & 63);
                                    }
                            }
                        }
                    first += count;
                }
            }
        });
        return hurt.Keys.Where(tiles.Contains).OrderBy(t => t).ToList();
    }

    public List<(int i, int j)> Loosed(IEnumerable<(int cubes, Vector3 at)> hanging, float wider = 1f)
    {
        var hurt = new HashSet<(int i, int j)>();
        foreach (var (cubes, at) in hanging.Where(h => h.cubes is >= Crumb and <= MostSeen))
        {
            float round = wider * (1.5f + 0.7f * Mathf.Pow(cubes, 0.3333f));
            int far = Mathf.CeilToInt(round), tall = Mathf.Max(far, Mathf.Min(LipOver, Mathf.CeilToInt(1.4f * cubes)));
            for (int z = -far; z <= far; z++)
                for (int y = -tall; y <= tall; y++)
                    for (int x = -far; x <= far; x++)
                    {
                        var o = (x: Mathf.RoundToInt(at.x) + x, y: Mathf.RoundToInt(at.y) + y, z: Mathf.RoundToInt(at.z) + z);
                        if (new Vector2(o.x - at.x, o.z - at.z).magnitude > round || !Within(o.x, o.y, o.z)) continue;
                        rock[Word(o.x, o.y, o.z)] &= ~(1UL << (o.y - Low & 63));
                        gone[Word(o.x, o.y, o.z)] |= 1UL << (o.y - Low & 63);
                        foreach (int a in new[] { -Beyond, Beyond })
                            foreach (int b in new[] { -Beyond, Beyond }) hurt.Add((Mathf.FloorToInt((o.x + a) / (float)Square), Mathf.FloorToInt((o.z + b) / (float)Square)));
                    }
        }
        return hurt.Where(tiles.Contains).OrderBy(t => t).ToList();
    }

    static IEnumerable<(int x, int y, int z)> Round(int x, int y, int z) => new (int x, int y, int z)[] { (x + 1, y, z), (x - 1, y, z), (x, y + 1, z), (x, y - 1, z), (x, y, z + 1), (x, y, z - 1) }.Where(o => Within(o.x, o.y, o.z));

    void Ask(int i, int j)
    {
        const int N = Square + 2 * Beside;
        int x0 = i * Square - Beside, z0 = j * Square - Beside;
        var some = new ulong[N * N * Words];
        for (int z = 0; z < N; z++)
            for (int x = 0; x < N; x++)
                if (Within(x0 + x, Low, z0 + z)) Array.Copy(rock, Word(x0 + x, Low, z0 + z), some, (z * N + x) * Words, Words);
        var hold = new RockHold(N, Tall, N);
        hold.Fall(some, 1f, Trusted);
        for (int z = Beside; z < N - Beside; z++)
            for (int x = Beside; x < N - Beside; x++)
                for (int w = 0; w < Words && Within(x0 + x, Low, z0 + z); w++)
                {
                    int o = Word(x0 + x, Low, z0 + z) + w;
                    ulong went = rock[o] & ~some[(z * N + x) * Words + w];
                    if (went == 0UL) continue;
                    rock[o] &= ~went;
                    gone[o] |= went;
                }
        lock (fell)
            foreach (var (cubes, middle) in hold.fell)
                if (Mine(Mathf.RoundToInt(middle.x)) && Mine(Mathf.RoundToInt(middle.z))) fell.Add((middle + new Vector3(x0, Low, z0), cubes));
    }
}
