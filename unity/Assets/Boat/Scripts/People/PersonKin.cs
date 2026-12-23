using UnityEngine;

// One of the forty people taken by name, dressed in a place's own cloth, and a child made to look like both parents: its own build, hair and clothes, but its skin, its hair's colour, its eyes and every number of its face from between the two, at a different place between them for each, and a little of its own besides, so brothers and sisters differ and all are plainly theirs.
public static class PersonKin
{
    public const int Salt = 1497;
    public const float Own = 0.18f, Apart = 0.4f;

    public static PersonRow Named(PeopleRows rows, string name)
    {
        string kind = null, called = name;
        if (name.StartsWith("ten ")) (kind, called) = ("ten", name.Substring(4));
        PersonRow found = null;
        foreach (var p in rows.All)
            if (p.name == called && (kind == null ? p.kind == "crowd" || found == null : p.kind == kind)) found = p;
        return found ?? throw new System.ArgumentException("nobody is called " + name);
    }

    static Color32 Hex(string s) => new((byte)System.Convert.ToInt32(s.Substring(0, 2), 16), (byte)System.Convert.ToInt32(s.Substring(2, 2), 16), (byte)System.Convert.ToInt32(s.Substring(4, 2), 16), 255);

    static PersonRow Copy(PersonRow p)
    {
        var o = new PersonRow { kind = p.kind, name = p.name, model = p.model, way = p.way, beard = p.beard, woman = p.woman, age = p.age, height = p.height, muscle = p.muscle, fat = p.fat, stoop = p.stoop, lat = p.lat, tone = p.tone, curl = p.curl, skin = p.skin, hair = p.hair, iris = p.iris, upper = p.upper, lower = p.lower, dye = p.dye, crew = p.crew };
        System.Array.Copy(p.build, o.build, p.build.Length);
        System.Array.Copy(p.face, o.face, p.face.Length);
        return o;
    }

    public static PersonRow Dressed(PersonRow p, string upper, string lower, string dye)
    {
        var o = Copy(p);
        o.upper = Hex(upper);
        o.lower = Hex(lower);
        o.dye = Hex(dye);
        return o;
    }

    public static PersonRow Another(PersonRow p, int seed)
    {
        var o = Copy(p);
        float Side(int k) => Seeded.Unit(seed, k, Salt) * 2f - 1f;
        for (int i = 0; i < o.face.Length; i++) o.face[i] = Mathf.Clamp(o.face[i] + Apart * Side(i), -1.05f, 1.15f);
        float light = 1f + 0.1f * Side(30);
        byte Lit(byte c) => (byte)Mathf.Clamp(Mathf.RoundToInt(c * light), 0, 255);
        o.skin = new Color32(Lit(o.skin.r), Lit(o.skin.g), Lit(o.skin.b), 255);
        o.height *= 1f + 0.03f * Side(31);
        return o;
    }

    static Color32 Between(Color32 a, Color32 b, float u) => new((byte)Mathf.RoundToInt(Mathf.Lerp(a.r, b.r, u)), (byte)Mathf.RoundToInt(Mathf.Lerp(a.g, b.g, u)), (byte)Mathf.RoundToInt(Mathf.Lerp(a.b, b.b, u)), 255);

    static int Light(Color32 c) => c.r + c.g + c.b;

    public static PersonRow ChildOf(PersonRow child, PersonRow mother, PersonRow father, int seed)
    {
        var o = Copy(child);
        float U(int k) => Seeded.Unit(seed, k, Salt);
        o.skin = Between(mother.skin, father.skin, 0.25f + 0.5f * U(1));
        o.tone = Mathf.Lerp(mother.tone, father.tone, 0.25f + 0.5f * U(1));
        Color32 Hair(PersonRow p) => p.Age == PersonAge.Old ? child.hair : p.hair;
        bool darker = Light(Hair(mother)) <= Light(Hair(father));
        o.hair = Between(Hair(darker ? mother : father), Hair(darker ? father : mother), 0.35f * U(2));
        o.iris = Light(mother.iris) <= Light(father.iris) == U(3) < 0.75f ? mother.iris : father.iris;
        for (int i = 0; i < o.face.Length; i++) o.face[i] = Mathf.Clamp(Mathf.Lerp(mother.face[i], father.face[i], U(10 + i)) * 0.8f + Own * (U(40 + i) * 2f - 1f), -1f, 1.1f);
        return o;
    }
}
