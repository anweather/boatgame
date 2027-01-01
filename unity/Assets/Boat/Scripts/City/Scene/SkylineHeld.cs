using System.Collections.Generic;
using UnityEngine;

// What stands in for a great city while it is laid behind its far-off shape (#1820): the shape stays, solid, from the first sight until all the city is seen whole and shown, and only then fades. From the water the houses come all together under it. Whoever is among the houses, or lands there by a jump, sees each tile as soon as it is laid, and the far-off shape of those houses goes in the same frame; a house with no shape of its own stands with the plain houses, which come first of all; but in a city of ships, whose bodies are no houses' tiles, every far-off shape stays until the whole is seen.
public sealed class SkylineHeld
{
    public const float AmongWithin = 150f;
    readonly List<int>[] tilesOf;
    readonly bool[] stands;
    readonly bool afloat;
    int standing;

    public SkylineHeld(IReadOnlyList<Vector2> mids, LayingPieces pieces) : this(mids, pieces.tiles.ConvertAll(t => (IEnumerable<CityPlot>)t.tile.plots), pieces.ships.Count > 0) { }

    public SkylineHeld(IReadOnlyList<Vector2> mids, IReadOnlyList<IEnumerable<CityPlot>> plotsOf, bool afloat)
    {
        this.afloat = afloat;
        tilesOf = new List<int>[mids.Count];
        stands = new bool[mids.Count];
        var at = new Dictionary<Vector2, List<int>>();
        for (int t = 0; t < plotsOf.Count; t++)
            foreach (var p in plotsOf[t])
            {
                if (!at.TryGetValue(p.Building, out var list)) at[p.Building] = list = new List<int>();
                list.Add(t);
            }
        for (int i = 0; i < tilesOf.Length; i++) at.TryGetValue(mids[i], out tilesOf[i]);
    }

    public int Buildings => tilesOf.Length;
    public int Standing => standing;

    public bool Tiled(int building) => tilesOf[building] != null;

    public bool Stands(int building) => stands[building];

    public bool Again(System.Func<int, bool> tileStands, bool plainStand)
    {
        int was = standing;
        for (int i = 0; i < stands.Length; i++)
        {
            if (stands[i] || (tilesOf[i] == null ? afloat || !plainStand : !tilesOf[i].TrueForAll(t => tileStands(t)))) continue;
            stands[i] = true;
            standing++;
        }
        return standing != was;
    }

    public static bool Among(LayingPieces pieces, Vector3 eye)
    {
        foreach (var t in pieces.tiles)
            if (LayingOrder.Away(t.plain, eye) < AmongWithin) return true;
        foreach (var s in pieces.ships)
            if (LayingOrder.Away(s.plain, eye) < AmongWithin) return true;
        return false;
    }

    public static bool Shows(bool islandShown, bool among, bool seenWhole) => islandShown && (among || seenWhole);

    public static bool Holds(bool islandShown, bool comesThere, bool seenWhole, bool stillShowing) => islandShown && comesThere && (!seenWhole || stillShowing);
}
