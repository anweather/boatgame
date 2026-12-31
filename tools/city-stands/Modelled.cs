// What a piece of a city costs the drawing thread, reckoned: no Unity is here. An object with its parts so much, a box a body meets so much, and each corner so much, before copied through lists on the drawing thread and now handed over as it is. The three before were set so that the city of chalk comes to the 2.2 s the Mac measured for it at 100 ms a frame (#1818).
using System.Linq;

public static class Modelled
{
    public const double Thing = 0.06, Box = 0.012, CornerBefore = 0.00018, CornerNow = 0.00003, Part = 0.004;

    public static double Before(int things, int corners) => corners > 0 ? things * Thing + corners * CornerBefore : things * Box + Thing;

    public static double Now(LayingPieces pieces, LayingPiece p, out bool last, out int corners, out int meshes)
    {
        (last, corners, meshes) = (true, 0, 0);
        if (p.solid != null)
        {
            corners = p.solid.at.Length;
            return Thing + corners * CornerNow;
        }
        if (p.packed == null || p.packed.Count == 0) return p.kind == LayingKind.Box ? Boxes(pieces, p) : p.kind == LayingKind.Sign ? Thing * 6 : Thing;
        var next = p.packed[^1];
        p.packed.RemoveAt(p.packed.Count - 1);
        last = p.packed.Count == 0;
        (corners, meshes) = (next.Corners, 1);
        return Thing + next.parts.Length * Part + next.Corners * CornerNow;
    }

    static double Boxes(LayingPieces pieces, LayingPiece p)
    {
        var shell = pieces.shells.FirstOrDefault(s => s.piece == p);
        return Thing + (shell.boxes?.Count ?? LayingPieces.BoxesAPiece * 5) * Box;
    }
}
