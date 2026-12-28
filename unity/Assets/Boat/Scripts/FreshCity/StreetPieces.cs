using System.Linq;
using UnityEngine;

// Which streets of a fresh city are one piece (#1792): two are when an end of one lies on the other, at its height where the city hangs in a face, or when both reach the same square. Each street is given the number of the first street of its piece.
public static class StreetPieces
{
    public static int[] Of(Levelled level)
    {
        var piece = Enumerable.Range(0, level.ways.Count).ToArray();
        int First(int k)
        {
            while (piece[k] != k) k = piece[k];
            return k;
        }
        for (int i = 0; i < piece.Length; i++)
            for (int j = 0; j < i; j++)
            {
                var (a, b) = (level.ways[i], level.ways[j]);
                bool touch = Touches(level, a, b) || Touches(level, b, a) || level.courts.Exists(c => Reaches(a, c) && Reaches(b, c));
                if (touch) piece[First(i)] = First(j);
            }
        for (int k = 0; k < piece.Length; k++) piece[k] = First(k);
        return piece;
    }

    static bool Reaches(FreshWay w, FreshCourt c)
    {
        if (c.form == null) return w.Nearest(c.at, out _) < c.radius + 1f;
        for (int k = 0; k < w.line.Count; k++)
            if (c.Off(w.Flat(k)) < 1f) return true;
        return false;
    }

    static bool Touches(Levelled level, FreshWay a, FreshWay b) => Touches(level, a.line[0], b) || Touches(level, a.line[a.line.Count - 1], b);

    static bool Touches(Levelled level, Vector3 end, FreshWay b) => b.Nearest(new Vector2(end.x, end.z), out float y) < b.half + 1.6f && (!level.Recipe.ground.rock || Mathf.Abs(y - end.y) < SideStreets.OneStep);
}
