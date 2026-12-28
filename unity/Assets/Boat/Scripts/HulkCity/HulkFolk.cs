using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Who is out in a city of hulks at an hour (#1794): so many at the market on the flagship's deck, on the landing, round the basin and along each way by its kind, each on the part of the deck kept clear for feet, none in another's place, with a heading and what they do. Plain and by the place alone; the game's own crowd (K33) asks a city plan of the land's sort, which this city has none of.
public enum HulkDoes { Walks, Carries, Stands, Works, Buys, Sits }

public readonly struct HulkPerson
{
    public readonly Vector3 at;
    public readonly Vector2 heading;
    public readonly HulkDoes does;
    public readonly string on;
    public readonly int who;

    public HulkPerson(Vector3 at, Vector2 heading, HulkDoes does, string on, int who) => (this.at, this.heading, this.does, this.on, this.who) = (at, heading, does, on, who);
}

public static class HulkFolk
{
    public const float Apart = 0.75f;

    static float Every(HulkWay w, bool dusk) => w.kind switch
    {
        HulkWayKind.Quay => dusk ? 6f : 4.2f,
        HulkWayKind.Street => dusk ? 3.6f : 4.6f,
        HulkWayKind.Ring => dusk ? 6f : 8f,
        HulkWayKind.Row => w.name is HulkPack.Windward or HulkPack.Leeward ? 34f : dusk ? 15f : 12f,
        HulkWayKind.Squeeze => 15f,
        HulkWayKind.Low => 11f,
        HulkWayKind.Fire => dusk ? 20f : 8f,
        _ => float.MaxValue,
    };

    public static List<HulkPerson> Out(HulkPack pack, float hour, int day)
    {
        bool dusk = hour > 17.5f;
        var p = pack.plan;
        var all = new List<HulkPerson>();
        int n = 0;
        float U(int salt) => Seeded.Unit(day * 977 + n, salt, 631);
        void Put(HulkWay w, Vector2 at, float up, Vector2 heading, HulkDoes does)
        {
            if (all.Any(o => (new Vector2(o.at.x, o.at.z) - at).magnitude < Apart && Mathf.Abs(o.at.y - up) < 1.8f)) return;
            all.Add(new HulkPerson(new Vector3(at.x, up, at.y), heading, does, w.name, n));
        }
        var market = p.Way($"{HulkLanding.Flag}'s deck");
        for (int k = 0; k < (dusk ? 34 : 24); k++, n++)
        {
            float side = U(1) < 0.5f ? -1f : 1f;
            var at = new Vector2(HulkLanding.FlagAt.x + side * (0.9f + 1.7f * U(2)), 304f + 24f * U(3));
            HulkLanding.Nearest(market.line, at, out float along);
            bool walks = U(4) < 0.35f;
            Put(market, at, HulkLandingWorks.Level(market, along), walks ? new Vector2(0.1f, U(5) < 0.5f ? 1f : -1f) : new Vector2(side, 0.4f * (U(5) - 0.5f)), walks ? U(6) < 0.4f ? HulkDoes.Carries : HulkDoes.Walks : HulkDoes.Buys);
        }
        foreach (var w in p.ways.Where(w => w.Afloat || pack.yards.Any(y => y.way == w)))
        {
            float length = HulkLanding.LengthOf(w.line), every = pack.yards.Any(y => y.way == w) ? 3.2f : Every(w, dusk);
            for (float s = every * 0.4f; s < length - 0.5f; s += every * (0.6f + 0.8f * U(7)), n++)
            {
                var on = HulkLanding.Along(w.line, s, out var way);
                float side = U(8) * 2f - 1f, half = Mathf.Max(0f, w.clear - 0.35f);
                var at = on + new Vector2(way.y, -way.x) * (side * half);
                bool stands = w.half > 1.5f && U(9) < 0.38f;
                float up = HulkLandingWorks.Level(w, s);
                if (!stands)
                {
                    Put(w, at, up, way * (U(10) < 0.5f ? 1f : -1f), U(11) < (w.kind is HulkWayKind.Quay or HulkWayKind.Fire ? 0.5f : 0.3f) ? HulkDoes.Carries : HulkDoes.Walks);
                    continue;
                }
                var across = new Vector2(way.y, -way.x) * Mathf.Sign(side);
                bool two = U(12) < 0.6f && w.clear > 0.9f;
                Put(w, at, up, two ? way : across, w.kind == HulkWayKind.Fire ? HulkDoes.Works : HulkDoes.Stands);
                if (two) Put(w, at + way * 1.05f, up, -way, HulkDoes.Stands);
            }
        }
        return all;
    }

    public static List<string> Amiss(HulkPack pack, List<HulkPerson> all, List<(KitRecipe recipe, Vector3 corner, float turn)> pieces)
    {
        var said = new List<string>();
        var lying = pieces.Where(q => HulkLandingWorks.Lying.Contains(q.recipe.type)).Select(q => q.corner).ToList();
        foreach (var o in all)
        {
            Vector2 at = new(o.at.x, o.at.z);
            if (o.at.y < 4f && pack.plan.OffDeck(at, w => w.Afloat || pack.yards.Any(y => y.way == w)) > -0.1f) said.Add($"one on {o.on} at {Mathf.RoundToInt(at.x)}:{Mathf.RoundToInt(at.y)} stands in the water");
            else if (o.at.y < 4f && pack.plan.buildings.Any(b => HulkLanding.OffPlot(b, at) < 0f)) said.Add($"one on {o.on} at {Mathf.RoundToInt(at.x)}:{Mathf.RoundToInt(at.y)} stands in a ship's side");
            else if (lying.Any(q => Mathf.Abs(q.y - o.at.y) < 1f && (new Vector2(q.x, q.z) - at).magnitude < 0.32f)) said.Add($"one on {o.on} at {Mathf.RoundToInt(at.x)}:{Mathf.RoundToInt(at.y)} stands in what lies there");
        }
        return said;
    }
}
