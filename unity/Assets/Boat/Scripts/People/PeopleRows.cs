using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// People made from numbers, a line each (People/people.txt, written by making/ingame.py): the sixteen the game has models of, the first ten, and the crowd of thirty; each with the model nearest to them, their age, build, skin, hair, eyes and clothes, and the sixteen numbers of their face. A person is their model with its face moved by the difference and its small picture painted in their own colours (parts.txt says what each square of it is a colour of). A picture's square is recoloured by what the person's colour is to the model's, so shading stays.
public enum PersonAge { Child, Grown, Old }

public sealed class PersonRow
{
    public string kind, name, model, way, beard;
    public bool woman;
    public float age, height, muscle, fat, stoop, lat, tone, curl;
    public readonly float[] build = new float[4], face = new float[16];
    public Color32 skin, hair, iris, crew;
    public Color32? upper, lower, dye;

    public PersonAge Age => age < 0f ? PersonAge.Child : age > 0.75f ? PersonAge.Old : PersonAge.Grown;
}

public sealed class PeopleRows
{
    public const int Side = 32;

    public static readonly string[] FaceNumbers = { "Jaw", "Length", "Full", "Nose", "Nostrils", "Bridge", "Brow", "Lips", "Root", "Tip", "Cheek", "Set", "Open", "Tilt", "Fold", "Ears" };

    readonly Dictionary<string, PersonRow> models = new();
    readonly Dictionary<string, (string parts, Color32[] colours)> pictures = new();
    readonly List<PersonRow> all = new();

    public IReadOnlyList<PersonRow> All => all;
    public IEnumerable<PersonRow> Models => models.Values;

    public PersonRow Model(string name) => models[name];

    public PeopleRows(string people, string parts)
    {
        var lines = people.Split('\n');
        for (int i = 1; i < lines.Length; i++)
        {
            var w = lines[i].TrimEnd('\r').Split('\t');
            if (w.Length < 40) continue;
            var p = new PersonRow { kind = w[0], name = w[1], model = w[2], woman = w[3] == "female", age = F(w[4]), height = F(w[5]), muscle = F(w[6]), fat = F(w[7]), stoop = F(w[8]), lat = F(w[9]), tone = F(w[10]), curl = F(w[11]) };
            for (int k = 0; k < 4; k++) p.build[k] = F(w[12 + k]);
            p.skin = Hex(w[16]);
            p.hair = Hex(w[17]);
            p.iris = Hex(w[18]);
            p.upper = w[19] == "crew" ? null : Hex(w[19]);
            p.lower = w[20] == "crew" ? null : Hex(w[20]);
            p.crew = Hex(w[21]);
            p.way = w[22];
            p.beard = w[23];
            for (int k = 0; k < 16; k++) p.face[k] = F(w[24 + k]);
            if (p.kind == "model") models[p.name] = p;
            else all.Add(p);
        }
        foreach (var line in parts.Split('\n'))
        {
            var w = line.TrimEnd('\r').Split(' ');
            if (w.Length < 3) continue;
            var c = new Color32[w[1].Length];
            for (int i = 0; i < c.Length; i++) c[i] = Hex(w[2], i * 6);
            pictures[w[0]] = (w[1], c);
        }
    }

    static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static Color32 Hex(string s, int at = 0) => new(Two(s, at), Two(s, at + 2), Two(s, at + 4), 255);

    static byte Two(string s, int at) => byte.Parse(s.Substring(at, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);

    public float FaceMoved(PersonRow p, int number) => p.face[number] - models[p.model].face[number];

    public Color32[] Squares(PersonRow p, PersonShape shape)
    {
        var row = new Color32[shape.painted.Count];
        for (int i = 0; i < row.Length; i++) row[i] = Recoloured(p, shape.painted[i].part, shape.painted[i].colour);
        return row;
    }

    public const float WetCloth = 0.55f, WetSkin = 0.86f;

    public Color32[] Wet(PersonRow p, PersonShape shape)
    {
        var row = Squares(p, shape);
        for (int i = 0; i < row.Length; i++) row[i] = Wet(shape.painted[i].part, row[i]);
        return row;
    }

    public static Color32 Wet(PersonPiece part, Color32 c)
    {
        if (part is PersonPiece.Iris or PersonPiece.Rest) return c;
        float dark = part == PersonPiece.Skin ? WetSkin : WetCloth;
        return new Color32((byte)(c.r * dark), (byte)(c.g * dark), (byte)(c.b * Mathf.Min(1f, dark * 1.06f)), c.a);
    }

    public Color32 Recoloured(PersonRow p, PersonPiece part, Color32 c)
    {
        var model = models[p.model];
        var (from, to) = part switch
        {
            PersonPiece.Skin => (model.skin, p.skin),
            PersonPiece.Hair => (model.hair, p.hair),
            PersonPiece.Iris => (model.iris, p.iris),
            PersonPiece.Upper => (model.upper ?? model.crew, p.upper ?? p.dye ?? p.crew),
            PersonPiece.Lower => (model.lower ?? model.crew, p.lower ?? p.dye ?? p.crew),
            PersonPiece.Dye or PersonPiece.Band => (model.crew, p.dye ?? p.crew),
            _ => (c, c),
        };
        return new Color32(Over(c.r, from.r, to.r), Over(c.g, from.g, to.g), Over(c.b, from.b, to.b), 255);
    }

    public Color32[] Painted(PersonRow p)
    {
        var model = models[p.model];
        var (parts, colours) = pictures[p.model];
        var picture = new Color32[Side * Side];
        for (int i = 0; i < colours.Length; i++)
        {
            var (from, to) = parts[i] switch
            {
                's' => ((Color32?)model.skin, (Color32?)p.skin),
                'h' => (model.hair, p.hair),
                'i' => (model.iris, p.iris),
                'u' => (model.upper, p.upper),
                'l' => (model.lower, p.lower),
                _ => (null, null),
            };
            var c = colours[i];
            if (from is { } a && to is { } b) c = new Color32(Over(c.r, a.r, b.r), Over(c.g, a.g, b.g), Over(c.b, a.b, b.b), 255);
            picture[(Side - 1 - i / Side) * Side + i % Side] = c;
        }
        return picture;
    }

    static byte Over(byte c, byte from, byte to) => (byte)Mathf.Clamp(Mathf.RoundToInt(from == 0 ? c : c * (to / (float)from)), 0, 255);
}
