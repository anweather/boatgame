using System.Collections.Generic;
using UnityEngine;

// The wood of an ordinary island closed by the wind (#1745, WindCushion, WindRoof): which trees go into the roof and which stand out of it bent; and on the home island, which keeps its wood, the few that bend at its cape's edge (WindSign).
public sealed partial class IslandPlanting
{
    PlantedPiece Closed(PlantRule rule, PlantPlace at, PlantedPiece piece, float high)
    {
        float under = WindCushion.Under(piece.kind);
        if (under <= 0f || piece.blown <= 0f) return piece;
        if (WindCushion.Alone(WindGrown.Own(piece.Local), piece.blown, at.ashore, WindCushion.OnACrest(Height, at.p, at.height), at.slope) || WindCushion.OnAnEdge(Height, at.p, at.height, WindCushion.EdgeReach)) return piece.blown < WindCushion.OldFrom ? piece : WindCushion.Old(piece, high, blown.wind);
        float closed = WindCushion.Closed(piece.high / high, piece.blown);
        if (closed <= 0f) return piece;
        return Lies(rule, at, piece, under, closed);
    }

    PlantedPiece Lies(PlantRule rule, PlantPlace at, PlantedPiece piece, float under, float closed)
    {
        var made = WindCushion.Of(piece, TallOf(rule, piece), rule.crown, under, WindCushion.Rise(Height, at.p, at.height), blown.wind, closed);
        float reach = rule.crown * made.size;
        if (Mathf.Min(at.way, at.round) < reach + WindCushion.FromAWay) return piece;
        return made;
    }

    void Signed(PlantRule[] rules)
    {
        var rim = new WindGrown(Height, planted.home.rimWind);
        var trees = new List<WindSign.Stands>();
        var tall = new Dictionary<int, float>();
        for (int k = 0; k < pieces.Count; k++)
        {
            var p = pieces[k];
            if (!WindGrown.Tree(p.kind) || p.stem <= 0f) continue;
            var rule = System.Array.Find(rules, r => r.kind == p.kind && p.shape >= r.firstShape && p.shape < r.firstShape + r.shapes);
            if (rule == null || rule.crown < WindSign.LeastCrown) continue;
            tall[k] = TallOf(rule, p);
            trees.Add(new WindSign.Stands { at = p.Local, blown = rim.At(p.Local), ashore = planted.home.Ashore(p.Local), index = k });
        }
        foreach (int k in WindSign.Row(trees, rim.wind)) pieces[k] = WindCushion.Old(rim.Of(pieces[k], tall[k]), pieces[k].high, rim.wind);
    }
}
