// A body walked over a square as it is laid (#1790), for the tests and the ashore bench: the boxes of its things and the houses by it are in the way on a fine grid, and every way in must reach every other, every door, the place before every counter and the water; what the houses by it shut before anything was laid is told apart (already).
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class SquareFeet
{
    public const float Cell = 0.2f, Body = 0.28f, Stepped = 0.3f, Overhead = 1.9f, Out = 6f;

    readonly Vector2 from;
    readonly int many;
    readonly bool[] shut, reached;

    public readonly List<string> blocked = new(), already = new();
    public int asked;

    public SquareFeet(SquareLaid laid, IEnumerable<(string kind, SquareOblong on)> inTheWay, bool empty = false)
    {
        if (!empty) already.AddRange(new SquareFeet(laid, new (string, SquareOblong)[0], true).blocked);
        var site = laid.site;
        from = site.at - Vector2.one * (site.radius + Out);
        many = Mathf.CeilToInt((site.radius + Out) * 2f / Cell);
        shut = new bool[many * many];
        reached = new bool[many * many];
        foreach (var (_, on) in inTheWay) Shut(on);
        foreach (var on in site.stands) Shut(on);
        foreach (var (stone, round) in site.stones) Shut(new SquareOblong(stone, Vector2.up, round, round));
        if (site.mouths.Count == 0) return;
        Flood(site.mouths[0].at + site.mouths[0].inward * 0.5f);
        for (int k = 1; k < site.mouths.Count; k++) Ask($"the way in {k}", site.mouths[k].at + site.mouths[k].inward * 0.5f);
        foreach (var (door, front) in site.doors) Ask("a door", door + front * 0.9f);
        foreach (var t in laid.things)
        {
            if (t.kind is SquareKind.ClothStall or SquareKind.Kiosk) Ask("the counter of a " + t.kind, t.on.At(0f, 1f) + t.on.front * 0.65f);
            if (t.kind == SquareKind.Fountain) Ask("the fountain", t.on.At(0f, 1f) + t.on.front * 0.3f);
            if (t.kind == SquareKind.WallFountain) Ask("the spout", t.on.At(0f, 1f) + t.on.front * 0.75f);
        }
    }

    public static IEnumerable<(string kind, SquareOblong on)> Boxes(SquareThing t, SquarePiece piece)
    {
        var turn = Quaternion.LookRotation(new Vector3(-t.on.front.x, 0f, -t.on.front.y), Vector3.up);
        var corner = new Vector3(t.on.mid.x, 0f, t.on.mid.y) - turn * new Vector3(piece.recipe.frontage * 0.5f, 0f, piece.recipe.depth * 0.5f);
        foreach (var (lo, hi) in piece.solid.Where(b => b.hi.y > Stepped && b.lo.y < Overhead))
        {
            var mid = corner + turn * ((lo + hi) * 0.5f);
            yield return (t.kind, new SquareOblong(new Vector2(mid.x, mid.z), t.on.front, hi.x - lo.x, hi.z - lo.z));
        }
    }

    void Shut(in SquareOblong on)
    {
        float r = (on.wide + on.deep) * 0.5f + Body;
        int i0 = At(on.mid.x - r - from.x), i1 = At(on.mid.x + r - from.x), j0 = At(on.mid.y - r - from.y), j1 = At(on.mid.y + r - from.y);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                if (on.Off(from + new Vector2(i + 0.5f, j + 0.5f) * Cell) < Body) shut[j * many + i] = true;
    }

    int At(float along) => Mathf.Clamp(Mathf.FloorToInt(along / Cell), 0, many - 1);

    void Flood(Vector2 start)
    {
        var next = new Queue<int>();
        int first = At(start.y - from.y) * many + At(start.x - from.x);
        reached[first] = true;
        next.Enqueue(first);
        while (next.Count > 0)
        {
            int c = next.Dequeue(), i = c % many, j = c / many;
            foreach (var (di, dj) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int a = i + di, b = j + dj, n = b * many + a;
                if (a < 0 || b < 0 || a >= many || b >= many || reached[n] || shut[n]) continue;
                reached[n] = true;
                next.Enqueue(n);
            }
        }
    }

    void Ask(string what, Vector2 at)
    {
        asked++;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                int i = At(at.x - from.x) + di, j = At(at.y - from.y) + dj;
                if (i >= 0 && j >= 0 && i < many && j < many && reached[j * many + i]) return;
            }
        string said = $"{what} at {at.x:0.0},{at.y:0.0}";
        if (!already.Contains(said)) blocked.Add(said);
    }
}
