// The counted chance adapter (D23): no draw. A chance p adds p as whole 1/65,536ths to a count kept per site and cell;
// when the count reaches the cell's threshold it happens and the threshold comes off. The threshold is a whole 65,536
// less up to an eighth, by WorldHash.Hash4 of the world's seed, the site and the cell: a ragged front by place alone,
// as the boat game's patches catch (its D38 raggedFrom 0.875). So "dry grass beside a burning cell" catches after a
// set number of ticks, the same every time. A count cools after its site's grace (ChanceSites.GraceOf) of ticks with
// nothing added, losing a quarter and one more a tick, worked out when it's next read; every 64 ticks the cold ones go,
// so the counts are sparse. That prune is a mark, not a walk: a count gone cold by the last prune tick, and held since
// before it, is gone to every read, and a share of the table is swept each tick to free them (chem-core 0.1.2). A roll is the dice' average, rounded down (5E's fixed damage, 10 for a d20). A choice
// (Below) and a raw draw (Unit) come from a Weyl sequence on a count per site: even calls on one constant, odd on
// another (the R2 pair), so paired draws (a scatter's cell, where a strike lands) cover the square evenly and each
// choice is dealt round fairly. The counts are saved, hashed, and in the checksum; the floats of p are read once a
// call, so nothing here compares doubles but the caller's p.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;

namespace Chem
{
    public sealed class CountedChance : IChance
    {
        public const int Whole = 65536, Ragged = Whole / 8, PruneEvery = 64;
        const int Salt = 0x434e5444;
        const uint EvenStep = 0xC13FA9A9u, OddStep = 0x91E10DA5u;

        struct Count
        {
            public (int site, int x, int y) Key;
            public int Amount, Last, Pruned;
        }

        readonly World world;
        readonly Dictionary<(int site, int x, int y), int> index = new Dictionary<(int site, int x, int y), int>();
        readonly List<Count> counts = new List<Count>();
        readonly int[] dealt = new int[ChanceSites.Count];
        int prunes, prunedAt, sweep;

        internal CountedChance(World world) => this.world = world;

        public string Name => ChanceParams.Counted;

        public static int Units(double p)
        {
            if (p <= 0) return 0;
            return p >= 1 ? Whole : Math.Max(1, (int)(p * Whole));
        }

        public int Threshold(ChanceSite site, int x, int y) =>
            Whole - (int)(WorldHash.Hash4(unchecked((int)world.Seed), Salt + (int)site, x, y) % (Ragged + 1));

        public int CountAt(ChanceSite site, int x, int y) =>
            Find(((int)site, x, y), out int at) ? Cooled(site, counts[at], world.Tick) : 0;

        public int CountsHeld => counts.Count;

        public bool Happens(ChanceSite site, int x, int y, double p)
        {
            int add = Units(p);
            if (add == 0) return false;
            var key = ((int)site, x, y);
            bool held = Find(key, out int at);
            int amount = held ? Cooled(site, counts[at], world.Tick) : 0;
            amount += add;
            int threshold = Threshold(site, x, y);
            bool hit = amount >= threshold;
            if (hit) amount -= threshold;
            var count = new Count { Key = key, Amount = amount, Last = world.Tick, Pruned = prunes };
            if (amount <= 0)
            {
                if (held) RemoveAt(at);
            }
            else if (held) counts[at] = count;
            else
            {
                index[key] = counts.Count;
                counts.Add(count);
            }
            return hit;
        }

        bool Find((int site, int x, int y) key, out int at)
        {
            if (!index.TryGetValue(key, out at)) return false;
            if (Live(counts[at])) return true;
            RemoveAt(at);
            return false;
        }

        bool Live(Count c) => c.Pruned == prunes || Cooled((ChanceSite)c.Key.site, c, prunedAt) > 0;

        void RemoveAt(int at)
        {
            int last = counts.Count - 1;
            index.Remove(counts[at].Key);
            if (at != last)
            {
                counts[at] = counts[last];
                index[counts[at].Key] = at;
            }
            counts.RemoveAt(last);
        }

        static int Cooled(ChanceSite site, Count c, int tick)
        {
            int grace = ChanceSites.GraceOf(site);
            if (grace < 0) return c.Amount;
            int amount = c.Amount;
            for (int idle = tick - c.Last - 1 - grace; idle > 0 && amount > 0; idle--) amount -= (amount >> 2) + 1;
            return Math.Max(0, amount);
        }

        uint Next(ChanceSite site)
        {
            int k = dealt[(int)site]++;
            uint start = WorldHash.Hash4(unchecked((int)world.Seed), Salt + (int)site, k & 1, 0);
            return unchecked(start + (uint)(k >> 1) * ((k & 1) == 0 ? EvenStep : OddStep));
        }

        public int Below(ChanceSite site, int x, int y, int n) => n <= 1 ? 0 : (int)(((ulong)Next(site) * (uint)n) >> 32);

        public int Roll(ChanceSite site, int count, int sides) => count * (sides + 1) / 2;

        public double Unit(ChanceSite site) => Next(site) / 4294967296.0;

        internal void Ticked()
        {
            if (world.Tick % PruneEvery == 0)
            {
                prunes++;
                prunedAt = world.Tick;
            }
            Sweep((counts.Count + PruneEvery - 1) / PruneEvery);
        }

        void Sweep(int share)
        {
            for (int looked = 0; looked < share && counts.Count > 0; looked++)
            {
                if (sweep >= counts.Count) sweep = 0;
                if (Live(counts[sweep])) sweep++;
                else RemoveAt(sweep);
            }
        }

        public bool HasState => counts.Exists(Live) || dealt.Any(d => d != 0);

        IEnumerable<Count> Ordered =>
            counts.Where(Live).OrderBy(c => c.Key.site).ThenBy(c => c.Key.y).ThenBy(c => c.Key.x);

        public JToken Save() => new JObject
        {
            ["counts"] = new JArray(Ordered.Select(c => new JArray(ChanceSites.NameOf((ChanceSite)c.Key.site), c.Key.x, c.Key.y, c.Amount, c.Last))),
            ["dealt"] = new JArray(Enumerable.Range(0, ChanceSites.Count).Where(i => dealt[i] != 0).Select(i => new JArray(ChanceSites.NameOf((ChanceSite)i), dealt[i]))),
        };

        public void Load(JToken from)
        {
            counts.Clear();
            index.Clear();
            sweep = 0;
            Array.Clear(dealt, 0, dealt.Length);
            if (from == null) return;
            foreach (var c in from["counts"] ?? new JArray())
                if (ChanceSites.TryParse((string)c[0], out var site))
                {
                    var key = ((int)site, (int)c[1], (int)c[2]);
                    var count = new Count { Key = key, Amount = (int)c[3], Last = (int)c[4], Pruned = prunes };
                    if (index.TryGetValue(key, out int at)) counts[at] = count;
                    else
                    {
                        index[key] = counts.Count;
                        counts.Add(count);
                    }
                }
            foreach (var d in from["dealt"] ?? new JArray())
                if (ChanceSites.TryParse((string)d[0], out var site)) dealt[(int)site] = (int)d[1];
        }

        public string Text()
        {
            var inv = CultureInfo.InvariantCulture;
            var sb = new StringBuilder();
            foreach (var c in Ordered)
                sb.Append(c.Key.site.ToString(inv)).Append(':').Append(c.Key.x.ToString(inv)).Append(':').Append(c.Key.y.ToString(inv))
                    .Append(':').Append(c.Amount.ToString(inv)).Append(':').Append(c.Last.ToString(inv)).Append(';');
            for (int i = 0; i < ChanceSites.Count; i++)
                if (dealt[i] != 0) sb.Append('d').Append(i.ToString(inv)).Append(':').Append(dealt[i].ToString(inv)).Append(';');
            return sb.ToString();
        }
    }
}
