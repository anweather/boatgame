using System.Collections.Generic;
using UnityEngine;

// How an ordinary island's wood sounds in the wind (#202), as plain sums of what stands on it: each plant speaks with one of four voices (broad leaves hiss, needles sigh, fronds clatter, dry grass whispers), as much as it holds; the island keeps them in squares, and what stands of each kind every 20 m for the groves (Groves), and at a place each voice is as loud as what stands near enough to hear and as the wind there works it, and comes from where most of it stands. A still day is silent, a clearing quieter than the wood's middle.
public sealed class WoodVoices
{
    public enum Voice { Leaves, Needles, Fronds, Grass }

    public const int Count = 4;
    public const float Cell = 8f, HeardWithin = 40f, Near = 9f, Fills = 14f, Stirs = 0.8f, Full = 11f;

    readonly Dictionary<long, float[]> cells = new();
    readonly Dictionary<long, WoodVoices> beside = new();

    public struct Heard
    {
        public float loud;
        public Vector2 from;
    }

    public struct Stood
    {
        public IslandPlant kind;
        public Vector2 at;
        public float amount;
    }

    public const float StoodWide = 20f;

    public IReadOnlyList<Stood> stood { get; private set; } = System.Array.Empty<Stood>();

    static readonly float[] stirsFrom = { 0.8f, 1.6f, 1.2f, 0.4f };

    public static (Voice voice, float amount) Of(IslandPlant kind) => kind switch
    {
        IslandPlant.Oak => (Voice.Leaves, 6f),
        IslandPlant.Birch or IslandPlant.Alder or IslandPlant.Willow or IslandPlant.Ash => (Voice.Leaves, 5f),
        IslandPlant.ButtressTree => (Voice.Leaves, 7f),
        IslandPlant.BrowsedTree => (Voice.Leaves, 6f),
        IslandPlant.StiltTree => (Voice.Leaves, 5f),
        IslandPlant.Hawthorn => (Voice.Leaves, 2f),
        IslandPlant.TreeMallow => (Voice.Leaves, 1.4f),
        IslandPlant.Hibiscus => (Voice.Leaves, 1.4f),
        IslandPlant.Bracken => (Voice.Leaves, 0.25f),
        IslandPlant.RedPine => (Voice.Needles, 6f),
        IslandPlant.UmbrellaThorn => (Voice.Needles, 3f),
        IslandPlant.Gorse => (Voice.Needles, 0.8f),
        IslandPlant.Heather => (Voice.Needles, 0.15f),
        IslandPlant.FanTree => (Voice.Fronds, 5f),
        IslandPlant.TreeFern => (Voice.Fronds, 1.6f),
        IslandPlant.Nipa => (Voice.Fronds, 3f),
        IslandPlant.Vane => (Voice.Fronds, 0.8f),
        IslandPlant.Thornbush => (Voice.Grass, 0.5f),
        IslandPlant.DeadThorn => (Voice.Grass, 0.6f),
        IslandPlant.DryGrass => (Voice.Grass, 0.4f),
        IslandPlant.MeadowGrass => (Voice.Grass, 0.3f),
        IslandPlant.Marram => (Voice.Grass, 0.4f),
        IslandPlant.Tussock => (Voice.Grass, 0.4f),
        IslandPlant.CottonGrass => (Voice.Grass, 0.2f),
        IslandPlant.Breadfruit => (Voice.Leaves, 5f),
        IslandPlant.TallBreadfruit => (Voice.Leaves, 9f),
        IslandPlant.Candlenut => (Voice.Leaves, 5f),
        IslandPlant.HillTree => (Voice.Leaves, 5f),
        IslandPlant.UncutTree => (Voice.Leaves, 14f),
        IslandPlant.Ironwood => (Voice.Needles, 5f),
        IslandPlant.Pandanus => (Voice.Fronds, 2f),
        IslandPlant.Bamboo => (Voice.Grass, 3f),
        IslandPlant.SwordGrass => (Voice.Grass, 0.4f),
        IslandPlant.Ginger => (Voice.Leaves, 0.2f),
        IslandPlant.LanternTree => (Voice.Leaves, 4f),
        IslandPlant.RustIronwood => (Voice.Leaves, 3f),
        IslandPlant.BrushTree => (Voice.Leaves, 1.4f),
        IslandPlant.Ohia => (Voice.Leaves, 4f),
        IslandPlant.OldThicket => (Voice.Leaves, 2f),
        IslandPlant.BackThicket => (Voice.Leaves, 0.8f),
        IslandPlant.TeaBush => (Voice.Leaves, 0.3f),
        IslandPlant.WallFern => (Voice.Fronds, 0.2f),
        IslandPlant.LightningTree => (Voice.Needles, 1f),
        IslandPlant.GlassPipes => (Voice.Needles, 0.6f),
        IslandPlant.CrustedThorn => (Voice.Needles, 0.6f),
        IslandPlant.BambooStand => (Voice.Fronds, 4f),
        IslandPlant.DatePalm => (Voice.Fronds, 3f),
        IslandPlant.Banana => (Voice.Fronds, 2f),
        IslandPlant.AirKelp => (Voice.Fronds, 1f),
        IslandPlant.SeaFan => (Voice.Fronds, 0.3f),
        IslandPlant.GiantHair => (Voice.Grass, 0.5f),
        IslandPlant.DuneGrass => (Voice.Grass, 0.3f),
        IslandPlant.RustScrub => (Voice.Grass, 0.4f),
        IslandPlant.LilacGrass => (Voice.Grass, 0.2f),
        _ => (Voice.Leaves, 0f),
    };

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    public static WoodVoices From(List<PlantedPiece> pieces)
    {
        var w = new WoodVoices();
        foreach (var p in pieces)
        {
            var (voice, amount) = Of(p.kind);
            if (amount <= 0f) continue;
            long key = Key(Mathf.FloorToInt(p.at.x / Cell), Mathf.FloorToInt(p.at.z / Cell));
            if (!w.cells.TryGetValue(key, out var held)) w.cells[key] = held = new float[Count];
            held[(int)voice] += amount * p.size;
        }
        return w;
    }

    public static WoodVoices OfIsland(List<PlantedPiece> pieces)
    {
        var w = From(pieces);
        w.stood = Standing(pieces);
        return w;
    }

    static List<Stood> Standing(List<PlantedPiece> pieces)
    {
        var all = new List<Stood>();
        var known = new Dictionary<(int, int, IslandPlant), int>();
        foreach (var p in pieces)
        {
            float amount = Of(p.kind).amount * p.size;
            if (amount <= 0f) continue;
            var key = (Mathf.FloorToInt(p.at.x / StoodWide), Mathf.FloorToInt(p.at.z / StoodWide), p.kind);
            if (!known.TryGetValue(key, out int k))
            {
                known[key] = k = all.Count;
                all.Add(new Stood { kind = p.kind, at = p.Local });
            }
            var s = all[k];
            s.amount += amount;
            s.at += (p.Local - s.at) * (amount / s.amount);
            all[k] = s;
        }
        all.TrimExcess();
        return all;
    }

    public void Beside(int x, int z, WoodVoices low)
    {
        if (low == null) beside.Remove(Key(x, z));
        else beside[Key(x, z)] = low;
    }

    static readonly float[] none = new float[Count];

    float[] LowAt(int i, int j) => beside.TryGetValue(Key(Mathf.FloorToInt(i * Cell / PlantSquares.Wide), Mathf.FloorToInt(j * Cell / PlantSquares.Wide)), out var low) && low.cells.TryGetValue(Key(i, j), out var held) ? held : none;

    public static float Worked(Voice voice, float wind) => PlantFields.Step(stirsFrom[(int)voice] * Stirs, Full, wind);

    public void At(Vector2 local, float wind, Heard[] into)
    {
        int reach = Mathf.CeilToInt(HeardWithin / Cell), i0 = Mathf.FloorToInt(local.x / Cell), j0 = Mathf.FloorToInt(local.y / Cell);
        for (int v = 0; v < Count; v++) into[v] = default;
        for (int j = j0 - reach; j <= j0 + reach; j++)
            for (int i = i0 - reach; i <= i0 + reach; i++)
            {
                var low = beside.Count == 0 ? none : LowAt(i, j);
                if (!cells.TryGetValue(Key(i, j), out var held)) held = none;
                if (held == none && low == none) continue;
                var middle = new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell);
                float away = (middle - local).magnitude;
                if (away >= HeardWithin) continue;
                float share = (1f - away / HeardWithin) / (1f + away * away / (Near * Near));
                for (int v = 0; v < Count; v++)
                {
                    float here = (held[v] + low[v]) * share;
                    into[v].loud += here;
                    into[v].from += middle * here;
                }
            }
        for (int v = 0; v < Count; v++)
        {
            float sum = into[v].loud;
            into[v].from = sum > 0f ? into[v].from / sum : local;
            into[v].loud = (1f - Mathf.Exp(-sum / Fills)) * Worked((Voice)v, wind);
        }
    }
}
