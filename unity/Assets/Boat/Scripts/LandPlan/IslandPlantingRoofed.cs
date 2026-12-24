using UnityEngine;

// The wood of an ordinary or the home island closed by the wind (#1745, WindCushion, WindRoof): which trees go into the roof, which stand out of it bent, and the low trees that fill its gaps.
public sealed partial class IslandPlanting
{
    void Filled(PlantRule rule)
    {
        const int index = 1745;
        int cells = CellsOf(rule, half);
        for (int j = 0; j < cells; j++)
            for (int i = 0; i < cells; i++)
            {
                var p = new Vector2(-half + (i + R(index, 1, i, j)) * rule.every, -half + (j + R(index, 2, i, j)) * rule.every);
                if (!roof.Gap(p) || blown.Round(p) < WindCushion.FillFrom) continue;
                var at = At(p);
                if (!at.Green || !Suits(rule, at) || !Room(p, rule.room)) continue;
                if (WindCushion.OnAnEdge(Height, p, at.height, WindCushion.EdgeReach)) continue;
                var laid = Laid(rule, index, at, i, j, 0, 1f);
                if (!laid.stands || laid.piece.blown <= 0f) continue;
                var piece = laid.piece.sunk > 0f ? laid.piece : Lies(rule, at, laid.piece, WindCushion.Under(rule.kind), 1f);
                if (piece.sunk <= 0f || roof.Covered(p, rule.crown * piece.size) > 1f - WindCushion.FillsAtLeast) continue;
                piece.stem = 0f;
                pieces.Add(piece);
                Take(p, rule.room);
                shade.Add(ShadeOf(piece, laid.crown));
                roof.Lay(p, rule.crown * piece.size);
            }
    }

    PlantedPiece Closed(PlantRule rule, PlantPlace at, PlantedPiece piece, float high)
    {
        float under = WindCushion.Under(piece.kind);
        if (under <= 0f || piece.blown <= 0f) return piece;
        if (WindCushion.Alone(WindGrown.Own(piece.Local), piece.blown, at.ashore, WindCushion.OnACrest(Height, at.p, at.height), at.slope) || WindCushion.OnAnEdge(Height, at.p, at.height, WindCushion.EdgeReach)) return piece.blown < WindCushion.FillFrom ? piece : WindCushion.Old(piece, high, blown.wind);
        float closed = WindCushion.Closed(piece.high / high, piece.blown);
        if (closed <= 0f) return piece;
        return Lies(rule, at, piece, under, closed);
    }

    PlantedPiece Lies(PlantRule rule, PlantPlace at, PlantedPiece piece, float under, float closed)
    {
        var made = WindCushion.Of(piece, TallOf(rule, piece), rule.crown, under, WindCushion.Rise(Height, at.p, at.height), blown.wind, closed);
        float reach = rule.crown * made.size;
        if (Mathf.Min(at.way, at.round) < reach + WindCushion.FromAWay || planted.home != null && planted.home.Beside(piece.Local, reach, piece.at.y + TallOf(rule, piece) * piece.high)) return piece;
        return made;
    }
}
