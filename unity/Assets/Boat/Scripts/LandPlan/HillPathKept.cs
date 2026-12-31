// Home's hill path kept on the disk after it was found once (brief 655): it is looked for twice over the whole hill each time home is planned, and the island a new game's player wakes on is laid by home, so the player waited for it at every start.
using System;
using System.Text;
using UnityEngine;

public static class HillPathKept
{
    public const string Today = "as the village has it", Again = "again on the grown island";

    public static HillPath Of(int worldSeed, string which, Func<HillPath> find)
    {
        if (!WorkKept.On) return find();
        var print = WorkKept.Print("home's hill path", null);
        print.Add(worldSeed);
        print.Add(Encoding.UTF8.GetBytes(which));
        string said = print.Said();
        HillPath path = null;
        if (WorkKept.Read(said, r => path = HillPath.Told(r.Take<Vector3>(), r.Take<float>(), r.ReadInt32()))) return path;
        path = find();
        if (path == null) return null;
        var points = path.points.ToArray();
        float[] sizes = { path.top.x, path.top.y, path.top.z, path.grade, path.length, path.straight };
        int turns = path.turns;
        WorkKept.Write(said, w =>
        {
            w.Put(points);
            w.Put(sizes);
            w.Write(turns);
        });
        return path;
    }
}
