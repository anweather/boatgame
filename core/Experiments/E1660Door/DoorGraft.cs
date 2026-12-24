// A quick look at a changed piece of the ring (#1707): the squares made anew set into a rock.bin already made, a cube of 48 m at a time, the rest as it was; its stones, its ground's heights and its far view are taken as told. For trying a shape in minutes; what the game gets is made whole (`make`).
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEngine;

public static class DoorGraft
{
    public static byte[] Set(DoorRock old, DoorRock fresh, ICollection<(int i, int j)> squares)
    {
        bool Mine(DoorRockCube c)
        {
            var skin = c.levels.Append(c.feet).FirstOrDefault(s => s.Faces > 0);
            if (skin == null) return false;
            var middle = (skin.at[skin.tris[0]] + skin.at[skin.tris[1]] + skin.at[skin.tris[2]]) / 3f;
            return squares.Contains((Mathf.FloorToInt(middle.x / DoorBake.Tile), Mathf.FloorToInt(middle.z / DoorBake.Tile)));
        }
        var cubes = old.cubes.Where(c => !Mine(c)).Concat(fresh.cubes.Where(Mine)).ToList();
        using var all = new MemoryStream();
        using (var w = new BinaryWriter(all, System.Text.Encoding.UTF8, true))
        {
            void Put(DoorRockSkin s) => DoorLight.Skin(w, s.at, s.open, s.tris.ToList(), s.look.ToList());
            w.Write(DoorRock.Magic);
            w.Write(cubes.Count);
            foreach (var c in cubes)
            {
                foreach (var s in c.levels) Put(s);
                Put(c.feet);
            }
            Put(old.far);
            w.Write(old.shapes.Length);
            for (int s = 0; s < old.shapes.Length; s++)
            {
                w.Write(old.shapes[s].Length);
                foreach (var p in old.shapes[s])
                {
                    w.Write(p.x);
                    w.Write(p.y);
                    w.Write(p.z);
                }
                w.Write(old.shapeFaces[s].Length);
                foreach (int v in old.shapeFaces[s]) w.Write((byte)v);
            }
            w.Write(0);
            foreach (ushort h in fresh.ground) w.Write(h);
            DoorLight.Scars(w, fresh.scars);
        }
        using var small = new MemoryStream();
        using (var z = new DeflateStream(small, CompressionLevel.Fastest, true)) z.Write(all.GetBuffer(), 0, (int)all.Length);
        return small.ToArray();
    }
}
