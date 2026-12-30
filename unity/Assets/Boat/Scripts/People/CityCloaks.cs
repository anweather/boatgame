using System.Linq;
using UnityEngine;

// What a city makes its rain cloaks of and what it rakes and digs in (#566), a row of People/Cities/stuffs.txt, from what each city's guide says keeps water off there (docs/design/cities/<id>/people.md, materials.md): two or three cloths and the hem's, each build and look a shade of its own; the two heaps before whoever works (WorkStands); and who has a cape of their own that the rain runs off, and puts no cloak over it (Caped).
public sealed class CityCloaks
{
    readonly Color32[] cloths;
    readonly Color32 hem;
    readonly string[] caped;

    public readonly Color32 raked, dug;

    public CityCloaks(string row)
    {
        var c = row.Split('\t');
        cloths = c[1].Split(' ').Select(Read).ToArray();
        hem = Read(c[2]);
        (raked, dug) = (Named(c[3]), Named(c[4]));
        caped = c.Length > 5 ? c[5].Split(' ') : new string[0];
    }

    public bool Caped(string outfit) => caped.Contains(outfit);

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

    public const int WetSteps = 5;

    public Color32 Painted(int build, int look, int tone, int wet)
    {
        bool edge = tone == CloakSheet.Hem;
        Color32 c = Of(build, look, edge);
        float down = edge ? 0.75f : (float)tone / (CloakSheet.Tones - 1), soaked = (float)wet / (WetSteps - 1), runs = Mathf.Clamp01(soaked * 1.9f - down * 0.9f), by = Mathf.Lerp(1f - 0.05f * (tone % 2), 0.5f, runs);
        float grey = (c.r + c.g + c.b) / 3f;
        byte Lit(byte v) => (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(v, grey, -0.12f * runs) * by), 0, 255);
        return new Color32(Lit(c.r), Lit(c.g), Lit(c.b), 255);
    }

    public Color32[] Picture(int build)
    {
        var all = new Color32[CloakSheet.Squares * CityWardrobe.Looks * WetSteps];
        for (int look = 0; look < CityWardrobe.Looks; look++)
            for (int wet = 0; wet < WetSteps; wet++)
                for (int tone = 0; tone < CloakSheet.Squares; tone++) all[(look * WetSteps + wet) * CloakSheet.Squares + tone] = Painted(build, look, tone, wet);
        return all;
    }

    public static int RowOf(int look, float wet) => look * WetSteps + Mathf.Clamp(Mathf.RoundToInt(wet * (WetSteps - 1)), 0, WetSteps - 1);
}
