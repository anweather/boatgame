// What moves in the hollow, made apart so the page can put it anywhere: the market's sledges, a rowing boat, the old people's chairs, the lamp in the walker's hand; each a plain list of corners with its looks, lit on the page by the lamps near it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Loose
{
    static readonly (string name, Action<HollowShapes> draw)[] All =
    {
        ("bread", s => HollowThings.Sledge(s, "bread")), ("fish", s => HollowThings.Sledge(s, "fish")), ("mushroom", s => HollowThings.Sledge(s, "mushroom")), ("cloth", s => HollowThings.Sledge(s, "cloth")), ("cress", s => HollowThings.Sledge(s, "cress")), ("clay", s => HollowThings.Sledge(s, "clay")), ("crystal", s => HollowThings.Sledge(s, "crystal")),
        ("chair", Chair), ("boat", s => HollowThings.Boat(s, 0f, 0f, 0f, 0f, 4.8f, "undyed", true)), ("lamp", s => HollowThings.Lamp(s, 0f, 0f, 0f, 1f, 0.11f)),
    };

    static void Chair(HollowShapes s)
    {
        s.Box("plank", -0.24f, 0.38f, -0.22f, 0.24f, 0.42f, 0.22f);
        foreach (float a in new[] { -0.21f, 0.21f })
        {
            s.Beam("pole", new Vector3(a, 0f, 0.2f), new Vector3(a, 0.4f, 0.2f), 0.04f, 0.04f);
            s.Beam("pole", new Vector3(a, 0f, -0.2f), new Vector3(a * 0.95f, 1f, -0.3f), 0.04f, 0.04f);
        }
        for (int i = 0; i < 3; i++) s.Beam("plank", new Vector3(-0.21f, 0.6f + i * 0.16f, -0.24f - i * 0.024f), new Vector3(0.21f, 0.6f + i * 0.16f, -0.24f - i * 0.024f), 0.02f, 0.09f);
        s.Box("rust", -0.22f, 0.42f, -0.2f, 0.22f, 0.45f, 0.2f);
    }

    public static string Told(string folder)
    {
        var told = new StringBuilder("[");
        using var f = File.Create(Path.Combine(folder, "loose.bin"));
        using var w = new BinaryWriter(f);
        foreach (var (name, draw) in All)
        {
            var s = new HollowShapes { salt = 500 + name.Length * 31 };
            draw(s);
            if (told.Length > 1) told.Append(',');
            told.Append($"{{\"name\":\"{name}\",\"corners\":{s.to.at.Count},\"tris\":{s.to.tris.Count}}}");
            for (int i = 0; i < s.to.at.Count; i++)
            {
                w.Write((short)Mathf.RoundToInt(s.to.at[i].x * 4000f));
                w.Write((short)Mathf.RoundToInt(s.to.at[i].y * 4000f));
                w.Write((short)Mathf.RoundToInt(s.to.at[i].z * 4000f));
                w.Write(s.to.look[i]);
                w.Write(s.to.tint[i]);
                var n = s.to.way[i];
                w.Write((sbyte)Mathf.RoundToInt(n.x * 127f));
                w.Write((sbyte)Mathf.RoundToInt(n.y * 127f));
                w.Write((sbyte)Mathf.RoundToInt(n.z * 127f));
                w.Write((byte)0);
            }
            foreach (int t in s.to.tris) w.Write((ushort)t);
            if (s.to.tris.Count % 2 == 1) w.Write((ushort)0);
        }
        return told.Append(']').ToString();
    }
}
