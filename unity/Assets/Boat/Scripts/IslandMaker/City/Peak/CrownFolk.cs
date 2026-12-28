using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Who is out of doors on the crown of the peak at noon and at dusk, by hand (docs/design/studies/city-from-ground/quarters/peak-crown/plan.md): net menders, weavers, the kite crew, a goatherd, children on the green, those who read the weather at the watchers' house, and people on their way over the bridges.
public static class CrownFolk
{
    static readonly Color Undyed = new(0.8f, 0.75f, 0.64f), Wool = new(0.68f, 0.6f, 0.48f), Grey = new(0.55f, 0.52f, 0.47f), Blue = new(0.13f, 0.19f, 0.4f), Brown = new(0.44f, 0.35f, 0.26f);

    static readonly (string house, float side, float out_, float turn, PlacePose pose, bool old)[] ByDoors =
    {
        ("the net loft", 2.4f, 1.6f, 160f, PlacePose.Work, false),
        ("the net mother's", -1.9f, 1.4f, 40f, PlacePose.Stand, false),
        ("the drop counter's", 1.8f, 1.6f, 170f, PlacePose.Squat, false),
        ("the long loom", 2.6f, 1.3f, 30f, PlacePose.Stand, false),
        ("the cloth mother's", -1.6f, 1.6f, -40f, PlacePose.Stand, true),
        ("the wool comber's", 1.8f, 1.4f, 20f, PlacePose.Work, false),
        ("the milking byre", 2f, 1.3f, 200f, PlacePose.Squat, false),
        ("the cheese maker's", -1.8f, 1.3f, 0f, PlacePose.Stand, false),
        ("the porter's", 1.8f, 1.7f, 10f, PlacePose.Stand, false),
        ("the rope walk", 2.2f, 1.6f, 150f, PlacePose.Work, false),
        ("the toll woman's", 1.4f, 1f, 0f, PlacePose.Stand, true),
        ("the bowl keeper's", 1.6f, 1.5f, 20f, PlacePose.Stand, false),
    };

    static readonly (float x, float z, float turn, PlacePose pose, float tall, bool old)[] GreenByDay =
    {
        (312.6f, 280.4f, 60f, PlacePose.Run, 1.2f, false),
        (311.4f, 283.6f, 200f, PlacePose.Run, 1.12f, false),
        (322f, 280f, 118f, PlacePose.Reach, 1.26f, false),
        (323.4f, 281.2f, 200f, PlacePose.Stand, 1.1f, false),
        (325f, 271.5f, 300f, PlacePose.Play, 1.15f, false),
    };

    static readonly (float x, float z, float turn, PlacePose pose, float tall, bool old)[] GreenAtDusk =
    {
        (309.8f, 279.4f, 270f, PlacePose.Stand, 1.2f, false),
        (310.4f, 277.9f, 270f, PlacePose.Stand, 0f, false),
        (312f, 281.2f, 262f, PlacePose.Stand, 0f, true),
        (326.2f, 273.4f, 285f, PlacePose.Stand, 0f, false),
        (327f, 275f, 270f, PlacePose.Stand, 1.16f, false),
    };

    public static IEnumerable<PlacePerson> At(PlaceHour hour)
    {
        var p = PeakCrown.Plan;
        var all = new List<PlacePerson>();
        Color[] cloths = { Undyed, Wool, Grey, Undyed, Brown, Blue, Wool };
        void One(float x, float z, float turn, PlacePose pose, float tall = 0f, bool old = false, float up = float.NaN)
        {
            int n = all.Count + 1;
            float y = float.IsNaN(up) ? PeakCrown.TopAt(p, new Vector2(x, z)) : up;
            all.Add(new PlacePerson(new Vector3(x, y, z), turn, pose, n, tall > 0f ? tall : 1.62f + 0.05f * (n % 4), cloths[n % cloths.Length], old));
        }
        void By(string house, float side, float out_, float turn, PlacePose pose, float tall = 0f, bool old = false)
        {
            var h = p.houses.First(x => x.name == house);
            var at = h.Door + h.front * out_ + h.Across * side;
            One(at.x, at.y, Mathf.Atan2(h.front.x, h.front.y) * Mathf.Rad2Deg + turn, pose, tall, old);
        }
        bool dusk = hour == PlaceHour.Dusk;
        var deck = p.deckAt;
        Vector2 out_ = p.deckWay, side = new(p.deckWay.y, -p.deckWay.x);
        void OnDeck(float x, float z, float turn, PlacePose pose, float tall = 0f)
        {
            var at = deck + side * x + out_ * z;
            One(at.x, at.y, turn, pose, tall, false, p.deckLevel);
        }
        OnDeck(1.1f, 5.7f, 118f, PlacePose.Reach);
        OnDeck(-1.2f, 5.6f, 112f, PlacePose.Work);
        OnDeck(3.4f, 3.4f, 100f, PlacePose.Reach);
        OnDeck(-3.4f, 3.2f, 126f, PlacePose.Stand);
        OnDeck(-2.6f, 1.6f, 90f, PlacePose.Stand, 1.24f);
        foreach (var d in ByDoors) By(d.house, d.side, d.out_, d.turn, d.pose, 0f, d.old);
        One(268.2f, 382.5f, 280f, PlacePose.Squat);
        One(266.6f, 397.5f, 262f, PlacePose.Stand, 0f, true, 96.31f);
        One(258.7f, 398.4f, 240f, PlacePose.Reach, 0f, false, 96.31f);
        One(263f, 396.4f, 330f, PlacePose.Stand, 0f, false, 96.31f);
        One(245.2f, 400.9f, 300f, PlacePose.Reach);
        One(326f, 318f, 40f, PlacePose.Walk);
        One(318f, 262f, 0f, PlacePose.Carry);
        One(319f, 221.5f, 40f, PlacePose.Carry);
        One(252f, 277f, 300f, PlacePose.Walk);
        One(250f, 186f, 20f, PlacePose.Carry);
        One(272f, 380f, 0f, PlacePose.Walk);
        One(381f, 249f, 90f, PlacePose.Walk);
        One(334f, 327f, 90f, PlacePose.Walk);
        foreach (var c in dusk ? GreenAtDusk : GreenByDay) One(c.x, c.z, c.turn, c.pose, c.tall, c.old);
        return all;
    }
}
