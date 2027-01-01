using System.Collections.Generic;
using UnityEngine;

// The dam's falling water by the game's own (702, LandPlan/FallingWater): the overflow's strands from the notch down its eleven steps into the pool, and a jet from each mouth of the sluice at three heads of water, for a high lake throws it farther than a low one. Each knows how much of it is seen for a lake and a gate as they stand.
public sealed class DamFalls
{
    public const float SpillFlow = 24f, JetFlow = 12f, JetUneven = 0.12f, SpillShows = 0.6f, PoolLies = DamBelow.Shallow + 4.3f, Fades = 3.2f;
    public static readonly float[] Heads = { 29.5f, 26.4f, 23.4f };

    public sealed class Fall
    {
        public FallingWater water;
        public Vector2 way;
        public int head = -1;
        public bool East;
    }

    public readonly List<Fall> all = new();

    public DamFalls(DamIsle isle)
    {
        var land = isle.land;
        var places = new List<(FallPlace place, int head, bool east)> { (Spill(), -1, true) };
        for (int h = 0; h < Heads.Length; h++)
            for (int side = 0; side < 2; side++) places.Add((Jet(side, h), h, side == 1));
        var made = new Fall[places.Count];
        LowWork.For(0, made.Length, k =>
        {
            var (place, head, east) = places[k];
            made[k] = new Fall { water = FallingWater.Of(place, (x, z, from) => Top(land, new Vector2(x, z), head < 0)), way = place.way, head = head, East = east };
        });
        all.AddRange(made);
    }

    static float Top(DamLand land, Vector2 p, bool spill)
    {
        var d = p - DamSpill.From;
        float along = Vector2.Dot(d, DamSpill.Goes), beside = Mathf.Abs(d.x * DamSpill.Goes.y - d.y * DamSpill.Goes.x);
        if (along > -5f && along < DamSpill.Long && beside < DamSite.SpillHalf + 0.1f) return DamSpill.High(along);
        if (along > -5f && along < DamSpill.Long && beside < DamSite.SpillHalf + 1.1f) return DamSpill.High(along) + 1.6f;
        var (s, off) = DamSite.On(p);
        float ground = land.Height(p);
        if (Mathf.Abs(s) > DamSite.HalfLong || off > DamSite.CrestHalf || spill) return ground;
        float face = DamSite.CrestHigh - (-off - DamSite.CrestHalf) / DamSite.Batter;
        bool mouth = Mathf.Abs(Mathf.Abs(s - DamSite.GateAt) - DamSite.MouthApart) < DamSite.MouthHalf + 0.3f;
        return Mathf.Max(ground, Mathf.Min(face, mouth ? DamSite.MouthSill - 0.4f : DamSite.CrestHigh));
    }

    static FallPlace Spill()
    {
        var from = DamSpill.From - DamSpill.Goes * 3.6f;
        return new FallPlace { lip = new Vector3(from.x, DamSite.SpillSill + 0.3f, from.y), way = DamSpill.Goes, line = new[] { from, DamSpill.Foot + DamSpill.Goes * 3f }, wide = 2f * DamSite.SpillHalf - 0.6f, flow = SpillFlow, level = PoolLies, seed = 702, sent = 3f };
    }

    static FallPlace Jet(int side, int head)
    {
        float s = DamSite.GateAt + (side * 2 - 1) * DamSite.MouthApart, a = s / DamSite.Bow, fast = Mathf.Sqrt(2f * 9.81f * (Heads[head] - DamWater.MouthMiddle));
        var at = DamSite.At(s, DamSite.Face(DamSite.MouthSill) - 1.2f);
        var way = -new Vector2(Mathf.Sin(a), Mathf.Cos(a));
        return new FallPlace { lip = new Vector3(at.x, DamSite.MouthSill + 0.15f, at.y), way = way, line = new[] { at, at + way * 40f }, wide = 2f * DamSite.MouthHalf - 0.8f, tall = DamSite.MouthHigh * 0.62f, flow = JetFlow, level = PoolLies, seed = (uint)(710 + side + head * 2), sent = fast, uneven = JetUneven };
    }

    public static float Misted(int head) => head < 0 ? 0.4f : 0.5f;

    public static float Seen(int head, float level, float over, float through)
    {
        if (head < 0) return SpillShows * Mathf.Clamp01(over / (0.6f * SpillFlow));
        float much = Mathf.Clamp01(through / 26f);
        return much <= 0f ? 0f : much * Mathf.Clamp01(1f - Mathf.Abs(Mathf.Clamp(level, Heads[^1], Heads[0]) - Heads[head]) / Fades);
    }
}
