using System.Linq;
using UnityEngine;

// What a city makes its rain cloaks of and what it rakes and digs in (#566), a row of People/Cities/stuffs.txt, from what each city's guide says keeps water off there (docs/design/cities/<id>/people.md, materials.md): two or three cloths and the hem's, each build and look a shade of its own; and the two heaps before whoever works (WorkStands).
public sealed class CityCloaks
{
    readonly Color32[] cloths;
    readonly Color32 hem;

    public readonly Color32 raked, dug;

    public CityCloaks(string row)
    {
        var c = row.Split('\t');
        cloths = c[1].Split(' ').Select(Read).ToArray();
        hem = Read(c[2]);
        (raked, dug) = (Named(c[3]), Named(c[4]));
    }

    static Color32 Named(string stuff) => stuff switch
    {
        "shell" => PersonThings.shell,
        "leaf" => PersonThings.leaf,
        "straw" => PersonThings.straw,
        "iron" => PersonThings.iron,
        "dark" => PersonThings.dark,
        _ => throw new System.ArgumentException("no stuff " + stuff),
    };

    static Color32 Read(string hex)
    {
        int v = System.Convert.ToInt32(hex, 16);
        return new Color32((byte)(v >> 16), (byte)(v >> 8 & 255), (byte)(v & 255), 255);
    }

    public Color32 Of(int build, int look, bool edge)
    {
        var c = edge ? hem : cloths[(build + look) % cloths.Length];
        float by = Mathf.Lerp(0.86f, 1.12f, Seeded.Unit(build, look, 5665));
        byte Lit(byte v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v * by), 0, 255);
        return new Color32(Lit(c.r), Lit(c.g), Lit(c.b), 255);
    }
}
