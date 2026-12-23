using System.Collections.Generic;
using UnityEngine;

// What of a settlement laid light (TownLight) is drawn to an eye, kept from look to look (#1571): for each small cell the level it is drawn at or none, for each wide cell the same, for each home its rooms or its shut doors, and the far block in place of them all. Look works it out for an eye with how far the lines are brought in there (TownLight.DrawnIn, the caller's to ask for on a worker, for it looks sixteen ways) and says how many changed; the picture is TownLight.Seen's own.
public sealed class TownSeen
{
    public const int None = -1;

    public readonly TownLight town;
    public readonly int[] cells, wide;
    public readonly bool[] rooms;
    public bool Block { get; private set; }
    public bool Any { get; private set; }

    public TownSeen(TownLight town)
    {
        this.town = town;
        cells = new int[town.groups.Count];
        wide = new int[town.wider.Count];
        rooms = new bool[town.homes.Count];
        Clear();
    }

    void Clear()
    {
        for (int i = 0; i < cells.Length; i++) cells[i] = None;
        for (int i = 0; i < wide.Length; i++) wide[i] = None;
        for (int i = 0; i < rooms.Length; i++) rooms[i] = false;
    }

    public int Look(Vector3 eye, float drawnIn)
    {
        int changed = Any ? 0 : 1;
        Any = true;
        bool block = town.AsBlock(eye);
        if (block != Block) changed++;
        Block = block;
        void Put(int[] into, int i, int level)
        {
            if (into[i] == level) return;
            into[i] = level;
            changed++;
        }
        for (int i = 0; i < cells.Length; i++) Put(cells, i, block || town.groups[i].Whole(eye, drawnIn) ? None : town.groups[i].LevelFrom(eye, drawnIn));
        for (int i = 0; i < wide.Length; i++) Put(wide, i, block ? None : town.wider[i].Far(eye, drawnIn));
        for (int i = 0; i < rooms.Length; i++)
        {
            bool open = !block && town.homes[i].Drawn(eye, drawnIn);
            if (open == rooms[i]) continue;
            rooms[i] = open;
            changed++;
        }
        return changed;
    }

    public int Triangles()
    {
        if (Block) return town.BlockTriangles;
        int n = 0;
        for (int i = 0; i < cells.Length; i++)
            if (cells[i] != None)
                foreach (var k in town.groups[i].Laid(cells[i])) n += k.Triangles;
        for (int i = 0; i < wide.Length; i++)
            if (wide[i] != None) n += town.wider[i].Triangles(wide[i]);
        for (int i = 0; i < rooms.Length; i++) n += town.homes[i].Triangles(rooms[i]);
        return n;
    }
}
