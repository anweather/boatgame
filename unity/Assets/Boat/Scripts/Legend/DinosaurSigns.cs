using System.Collections.Generic;
using UnityEngine;

// What the island tells before an animal is seen (K44, D2): the prints of the last day on the streets, the newest deepest, each holding rain; dung with beetles where a herd stood; the wallows; the pack's nest with three clean bones in it, and its small prints that stop short of the landings; and at the landing where the ship lies off an older crew's fire with torch stubs in a ring round it: they slept there, inside the light. The prints change as the herds walk, the rest is laid once.
public sealed class DinosaurSigns
{
    public const double PrintsKept = 1500.0;
    public const int MostPrints = 900, Dungs = 9;
    public const float DungOff = 5f;

    public struct Sign
    {
        public BeastLook look;
        public Vector3 at;
        public Vector3 up;
        public float turn, size, wet;
        public int nth;
    }

    readonly DinosaurIsle isle;
    public readonly BeastMesh laid = new();
    public readonly List<Sign> dung = new();
    public readonly Vector2? camp;
    public readonly Vector2 nest;

    public DinosaurSigns(DinosaurIsle isle)
    {
        this.isle = isle;
        var seen = new List<Vector2>();
        for (int h = 0; h < isle.herds.Herds; h++)
        {
            var ways = isle.herds.Ways(h);
            if (!ways.stream) Wallow(ways.places[0].at);
            for (int k = 1; k < ways.places.Count; k++)
                foreach (var spot in ways.places[k].spots)
                {
                    if (dung.Count >= Dungs * (h + 1) || U(dung.Count + k * 31, 1) < 0.25f) continue;
                    var at = spot.at - spot.facing * (DungOff + 1.5f * U(dung.Count, 2)) + new Vector2(spot.facing.y, -spot.facing.x) * (U(dung.Count, 3) - 0.5f) * 2f;
                    dung.Add(new Sign { look = BeastLook.Dung, at = On(at), up = Up(at), turn = U(dung.Count, 4) * 6.28f, size = 0.85f + 0.5f * U(dung.Count, 5), nth = dung.Count });
                }
        }
        nest = isle.pack.lair;
        BeastProps.Nest(laid, On, nest);
        camp = CampAt();
        if (camp.HasValue) BeastProps.Camp(laid, On, camp.Value);
    }

    float U(int k, int salt) => Seeded.Unit(isle.range.Mix(400 + salt), isle.key, k);

    public Vector3 On(Vector2 p) => new(p.x, isle.height(p), p.y);

    public Vector3 Up(Vector2 p)
    {
        Vector3 e = On(p + new Vector2(0.4f, 0f)) - On(p - new Vector2(0.4f, 0f)), n = On(p + new Vector2(0f, 0.4f)) - On(p - new Vector2(0f, 0.4f));
        return Vector3.Cross(n, e).normalized;
    }

    void Wallow(Vector2 at)
    {
        BeastProps.Draped(laid, On, at, DinosaurIsle.WallowRound * 1.25f, 9, 34, new Color(0.055f, 0.04f, 0.026f), BeastProps.Mud, t => 0.05f * Mathf.Sin(t * 9f) * (1f - t) + 0.05f);
        BeastProps.Draped(laid, On, at, DinosaurIsle.WallowRound * 0.86f, 8, 34, new Color(0.02f, 0.026f, 0.022f), BeastProps.Water, _ => 0.12f);
    }

    Vector2? CampAt()
    {
        Vector2? best = null;
        float least = float.MaxValue;
        var from = isle.range.anchor ?? Vector2.zero;
        foreach (var l in isle.range.landings)
            for (float d = 6f; d < 64f; d += 2f)
            {
                var p = l - l.normalized * d;
                float h = isle.height(p), score = (l - from).magnitude + Mathf.Abs(h - 1.6f) * 12f + d * 0.4f + (Up(p).y < 0.97f ? 60f : 0f) + (isle.range.wide.InASolid(p, 3.5f) ? 90f : 0f);
                foreach (var t in isle.trunks)
                    if ((new Vector2(t.x, t.y) - p).magnitude < 4f) score += 40f;
                if (h < 0.7f || score >= least) continue;
                least = score;
                best = p;
            }
        return best;
    }

    public List<Sign> Prints(double world)
    {
        var signs = new List<Sign>();
        var made = isle.herds.Prints(world, PrintsKept);
        made.Sort((a, b) => b.made.CompareTo(a.made));
        for (int k = 0; k < made.Count && signs.Count < MostPrints; k++)
        {
            var p = made[k];
            bool hidden = false;
            for (int back = Mathf.Max(0, signs.Count - 60); back < signs.Count && !hidden; back++) hidden = (new Vector2(signs[back].at.x, signs[back].at.z) - p.at).sqrMagnitude < 1.3f;
            if (hidden) continue;
            signs.Add(new Sign { look = p.hind ? BeastLook.HindPrint : BeastLook.ForePrint, at = On(p.at), up = Up(p.at), turn = Mathf.Atan2(p.heading.x, p.heading.y), size = Mathf.Lerp(1.04f, 0.9f, (float)((world - p.made) / PrintsKept)), wet = 1f });
        }
        long day = (long)System.Math.Floor(isle.range.DaysAt(world));
        for (long d = day - 1; d <= day; d++)
            for (int m = 0; m < RaptorPack.Count; m++)
                foreach (var leg in isle.pack.RoundsOf(m, d).legs)
                {
                    if (isle.range.WorldAt(d) + leg.leaves > world) continue;
                    for (float gone = m * 3.1f; gone < leg.trail.length; gone += 9.4f)
                    {
                        if (isle.range.WorldAt(d) + leg.leaves + gone / 3.0 > world) break;
                        for (int f = 0; f < 2; f++)
                        {
                            var foot = Gait.RaptorTrot.At(f, gone + f, leg.trail, RaptorPack.TurnOver);
                            signs.Add(new Sign { look = BeastLook.PackPrint, at = On(foot.at), up = Up(foot.at), turn = Mathf.Atan2(foot.heading.x, foot.heading.y), size = 1f });
                        }
                    }
                }
        return signs;
    }
}
