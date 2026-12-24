using UnityEngine;

// How the people of the hollow look in play (-hollow, TownFolkMade's body), as its cast is (docs/design/cities/hollow/people.md): undyed, clay and ash, green on who keeps the Light and who grows cress alone, a stiff white collar behind the head and a lamp on the shoulder; no straw hats, for there is no sun.
public static class HollowDress
{
    const string Hat = "person straw";
    public const float Collar = 0.25f;

    public static readonly Color[] Cloths = { new(0.8f, 0.77f, 0.7f), new(0.72f, 0.67f, 0.57f), new(0.62f, 0.44f, 0.33f), new(0.55f, 0.54f, 0.52f), new(0.66f, 0.56f, 0.45f), new(0.42f, 0.41f, 0.41f), new(0.7f, 0.52f, 0.4f) };
    public static readonly Color Green = new(0.36f, 0.56f, 0.32f), White = new(0.93f, 0.92f, 0.88f);
    static readonly Color Lit = new(1f, 0.82f, 0.5f), Hood = new(0.72f, 0.56f, 0.28f);

    public static readonly MadePlace Place = new("hollow", () => null, () => null) { dress = PersonDress.Tunic, body = Drawn };

    static void Drawn(PlacePerson p, PersonSkins into, float step)
    {
        var made = new PersonSkins();
        PersonBody.Drawn(p, made, step, p.dress ?? PersonDress.Tunic);
        foreach (var (look, skin) in made.all)
        {
            if (look == Hat && p.pose != PlacePose.Pole) continue;
            var to = into.Of(look, skin.colour);
            int first = to.vertices.Count;
            to.vertices.AddRange(skin.vertices);
            to.normals.AddRange(skin.normals);
            foreach (int t in skin.triangles) to.triangles.Add(first + t);
        }
        if (Neck(made) is not { } neck) return;
        float size = p.tall / PersonBody.Tall;
        var by = Quaternion.Euler(-14f, p.turn, 0f);
        into.Turned("hollow collar", White, neck + by * new Vector3(0f, -0.03f, -0.045f) * size, by, new[] { (0f, 0.075f), (0.05f, 0.1f), (0.13f, 0.155f), (0.135f, 0.15f), (0.05f, 0.09f) }, new Vector3(1f, 1f, 0.72f) * size, 14);
        if (p.Young) return;
        var on = neck + by * new Vector3(0.19f, -0.02f, 0.02f) * size;
        into.Ball("hollow lamp", Lit, on, by, new Vector3(0.036f, 0.045f, 0.036f) * size, 7);
        into.Turned("hollow lamp's hood", Hood, on, by, new[] { (0.04f, 0.045f), (0.065f, 0.03f), (0.085f, 0.004f) }, Vector3.one * size, 7);
    }

    static Vector3? Neck(PersonSkins body)
    {
        var top = Vector3.down * 1e6f;
        foreach (var (look, skin) in body.all)
        {
            if (look is not ("person hair" or "person grey hair")) continue;
            foreach (var v in skin.vertices) top = v.y > top.y ? v : top;
        }
        return top.y < -1e5f ? null : top + Vector3.down * Collar;
    }
}
