using System.IO;
using UnityEngine;

// A big island's ground as it stands on its grid, a part of the island's land (brief 572, LandKept): its points' heights and colours, and its layers.
public static class GroundKept
{
    public static bool Points(LandKept land, int n, ref float[] heights, ref Color32[] colours)
    {
        float[] high = null;
        Color32[] coloured = null;
        bool read = land.Read("points", r =>
        {
            (high, coloured) = (r.TakeNear(), r.Take<Color32>());
            if (high.Length != n * n || coloured.Length != n * n) throw new InvalidDataException("another island's points");
        });
        if (read) (heights, colours) = (high, coloured);
        var (stands, looks) = (heights, colours);
        if (!read) land.Keep("points", w =>
        {
            w.PutNear(stands, n);
            w.Put(looks);
        });
        return read;
    }

    public static GroundLayers.Map Layers(LandKept land, System.Func<GroundLayers.Map> make)
    {
        GroundLayers.Map map = null;
        if (land.Read("layers", r => map = new GroundLayers.Map { corner = r.Take<Vector2>()[0], texel = r.ReadSingle(), width = r.ReadInt32(), height = r.ReadInt32(), rgba = r.TakeNearBytes(4) })) return map;
        map = make();
        var (made, rgba) = (map, (byte[])map.rgba.Clone());
        land.Keep("layers", w =>
        {
            w.Put(new[] { made.corner });
            w.Write(made.texel);
            w.Write(made.width);
            w.Write(made.height);
            w.PutNearBytes(rgba, made.width, 4);
        });
        return map;
    }
}
