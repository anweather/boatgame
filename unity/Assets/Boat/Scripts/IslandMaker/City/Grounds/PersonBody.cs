// The one person of a place (PlacePerson) as plain skins, drawn by the kit bench in every place and aboard the raft, and in play by the towns kept in files (TownFolkMade), who also walk with it (Strides): a stand-in for the game's rigged figure, its limbs laid from its hips to two hands and two feet by a two-bone reach, in skin, a dyed cloth and a straw hat. Posed gives the joints of each pose (PlacePose) in the person's own frame, at a height of 1.72 m; PersonBody lays them. To judge how many there are, where, how big and at what, never how they look.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class PersonSkins
{
    public sealed class Skin
    {
        public Color colour;
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<int> triangles = new();
    }

    public readonly Dictionary<string, Skin> all = new();

    public Skin Of(string look, Color colour)
    {
        if (!all.TryGetValue(look, out var s)) all[look] = s = new Skin { colour = colour };
        return s;
    }

    static (Vector3 x, Vector3 z) Square(Vector3 y)
    {
        var x = Vector3.Cross(y, Mathf.Abs(y.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        return (x, Vector3.Cross(x, y));
    }

    static void Grid(Skin s, int across, int along, Func<int, int, (Vector3 at, Vector3 facing)> on)
    {
        int first = s.vertices.Count;
        for (int j = 0; j <= along; j++)
            for (int i = 0; i <= across; i++)
            {
                var (at, facing) = on(i, j);
                s.vertices.Add(at);
                s.normals.Add(facing);
            }
        for (int j = 0; j < along; j++)
            for (int i = 0; i < across; i++)
            {
                int a = first + j * (across + 1) + i, b = a + across + 1;
                Turned(s, a, b, a + 1);
                Turned(s, a + 1, b, b + 1);
            }
    }

    static void Turned(Skin s, int a, int b, int c)
    {
        var face = Vector3.Cross(s.vertices[b] - s.vertices[a], s.vertices[c] - s.vertices[a]);
        bool back = Vector3.Dot(face, s.normals[a] + s.normals[b] + s.normals[c]) < 0f;
        s.triangles.Add(a);
        s.triangles.Add(back ? c : b);
        s.triangles.Add(back ? b : c);
    }

    public void Tube(string look, Color colour, IReadOnlyList<Vector3> line, Func<int, float> round, int sides)
    {
        Vector3 Way(int j) => (line[Mathf.Min(j + 1, line.Count - 1)] - line[Mathf.Max(j - 1, 0)]).normalized;
        int last = line.Count - 1;
        Grid(Of(look, colour), sides, last + 2, (i, j) =>
        {
            int k = Mathf.Clamp(j - 1, 0, last);
            var y = Way(k);
            var (x, z) = Square(y);
            float a = 2f * Mathf.PI * i / sides, end = j == 0 ? -1f : j == last + 2 ? 1f : 0f;
            var off = x * Mathf.Cos(a) + z * Mathf.Sin(a);
            return end == 0f ? (line[k] + off * round(k), off) : (line[k] + off * (round(k) * 0.35f) + y * (end * round(k) * 0.5f), (y * end + off * 0.3f).normalized);
        });
    }

    public void Turned(string look, Color colour, Vector3 at, Quaternion by, (float up, float round)[] profile, Vector3 squash, int sides)
    {
        Grid(Of(look, colour), sides, profile.Length - 1, (i, j) =>
        {
            var (h0, r0) = profile[Mathf.Max(0, j - 1)];
            var (h1, r1) = profile[Mathf.Min(profile.Length - 1, j + 1)];
            float a = 2f * Mathf.PI * i / sides, c = Mathf.Cos(a), s = Mathf.Sin(a), rise = h1 - h0, lean = r0 - r1;
            return (at + by * Vector3.Scale(new Vector3(c * profile[j].round, profile[j].up, s * profile[j].round), squash), (by * new Vector3(c * rise / squash.x, lean / squash.y, s * rise / squash.z)).normalized);
        });
    }

    public void Ball(string look, Color colour, Vector3 at, Quaternion by, Vector3 size, int sides = 12)
    {
        Grid(Of(look, colour), sides, 7, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / sides, u = Mathf.PI * (j / 7f - 0.5f);
            var n = new Vector3(Mathf.Cos(a) * Mathf.Cos(u), Mathf.Sin(u), Mathf.Sin(a) * Mathf.Cos(u));
            return (at + by * Vector3.Scale(n, size), (by * new Vector3(n.x / size.x, n.y / size.y, n.z / size.z)).normalized);
        });
    }
}

public sealed class PersonBody
{
    public Vector3 hips, handLeft, handRight, footLeft, footRight;
    public float yaw, lean, headYaw, headPitch, size = 1f, young = 1f;
    public int number;
    public bool own, hat = true, old, knees = true, skirt, seated, asleep;
    public PersonDress dress;
    public Color? cloth, wrap;

    public const float Tall = 1.72f, Thigh = 0.44f, Shin = 0.43f, Trunk = 0.5f, Upper = 0.29f, Fore = 0.27f;

    static readonly Color[] Browns = { new(0.6f, 0.4f, 0.28f), new(0.42f, 0.27f, 0.19f), new(0.72f, 0.51f, 0.38f), new(0.36f, 0.23f, 0.16f) };
    static readonly Color Dark = new(0.09f, 0.07f, 0.06f), Grey = new(0.6f, 0.58f, 0.55f), Hat = new(0.72f, 0.6f, 0.36f), White = new(0.85f, 0.83f, 0.8f), Linen = new(0.74f, 0.69f, 0.58f), Leather = new(0.22f, 0.16f, 0.12f), Fur = new(0.5f, 0.42f, 0.34f);
    public static readonly Color[] Cloths = { new(0.66f, 0.58f, 0.44f), new(0.42f, 0.2f, 0.14f), new(0.33f, 0.37f, 0.32f), new(0.47f, 0.25f, 0.53f), new(0.55f, 0.24f, 0.2f), new(0.72f, 0.66f, 0.55f), new(0.32f, 0.42f, 0.5f), new(0.46f, 0.38f, 0.24f), new(0.78f, 0.56f, 0.24f) };

    public static bool Hatted(int number) => Pick(number, 4, 5) < 2;

    static int Pick(int n, int salt, int of) => (int)((uint)(n * 7919 + salt * 104729) % (uint)of);

    static Vector3 Joint(Vector3 from, ref Vector3 to, float a, float b, Vector3 toward)
    {
        var way = to - from;
        float d = Mathf.Clamp(way.magnitude, 0.12f * (a + b), (a + b) * 0.995f);
        way = way.normalized;
        to = from + way * d;
        float along = (a * a - b * b + d * d) / (2f * d), off = Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
        var side = toward - way * Vector3.Dot(toward, way);
        return from + way * along + side.normalized * off;
    }

    void Limb(PersonSkins s, string look, Color c, Vector3 a, Vector3 b, Vector3 e, float r0, float r1, float r2)
    {
        var line = new List<Vector3>();
        var round = new List<float>();
        for (int i = 0; i <= 5; i++) { line.Add(Vector3.Lerp(a, b, i / 6f)); round.Add(size * Mathf.Lerp(r0, r1, i / 6f) * (1f + 0.12f * Mathf.Sin(Mathf.PI * i / 6f))); }
        line.Add(Vector3.Lerp(Vector3.Lerp(a, b, 0.96f), Vector3.Lerp(b, e, 0.04f), 0.5f));
        round.Add(size * r1);
        for (int i = 1; i <= 6; i++) { line.Add(Vector3.Lerp(b, e, i / 6f)); round.Add(size * Mathf.Lerp(r1, r2, i / 6f) * (1f + 0.16f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, i / 4f)))); }
        s.Tube(look, c, line, i => round[i], 9);
    }

    public Vector3 Eyes => hips + Quaternion.Euler(lean, yaw, 0f) * Vector3.up * ((Trunk + 0.015f) * size) + Vector3.up * (0.15f * size) + Quaternion.Euler(headPitch, yaw + headYaw, 0f) * new Vector3(0f, 0.02f, 0.09f) * size;

    public Vector3 Crown => hips + Quaternion.Euler(lean, yaw, 0f) * Vector3.up * ((Trunk + 0.015f) * size) + Vector3.up * ((0.15f + 0.1f * young) * size);

    static string ClothLook(Color dye) => System.FormattableString.Invariant($"person cloth {dye.r:0.00} {dye.g:0.00} {dye.b:0.00}");

    public PersonSkins Build(PersonSkins into = null)
    {
        var s = into ?? new PersonSkins();
        int brown = Pick(number, 1, 4), dye = Pick(number, 2, Cloths.Length), low = Pick(number, 3, Cloths.Length);
        Color skin = Browns[brown], dyed = cloth ?? Cloths[dye], wrapped = wrap ?? (cloth.HasValue ? cloth.Value : Cloths[low]), hair = old ? Grey : Dark;
        string flesh = $"person skin {brown}", top = ClothLook(dyed), under = ClothLook(wrapped), hairs = old ? "person grey hair" : "person hair";
        if (asleep) return Sleeper(s, flesh, skin, hairs, hair, dyed);
        var trunk = Quaternion.Euler(lean, yaw, 0f);
        Vector3 neck = hips + trunk * Vector3.up * ((Trunk + 0.015f) * size), fore = trunk * Vector3.forward, up = trunk * Vector3.up, right = trunk * Vector3.right;
        if (!own)
        {
            var squash = new Vector3(1.1f, 1f, 0.72f) * size;
            s.Turned(top, dyed, hips, trunk, new[] { (-0.1f, 0.1f), (-0.06f, 0.15f), (0.05f, 0.158f), (0.15f, 0.14f), (0.3f, 0.165f), (0.42f, 0.175f), (0.48f, 0.13f), (0.52f, 0.066f) }, squash, 14);
            s.Turned(dress == PersonDress.Tunic ? top : "person linen", dress == PersonDress.Tunic ? dyed : Linen, hips, trunk, new[] { (0f, 0.166f), (0.04f, 0.168f), (0.09f, 0.158f) }, squash, 14);
        }
        s.Ball(under, wrapped, hips + up * (-0.035f * size), trunk, new Vector3(0.178f, 0.115f, 0.125f) * size, 14);
        bool coat = dress == PersonDress.Coat;
        if (dress != PersonDress.Light && !own)
        {
            float hem = seated ? -0.02f : coat ? -0.42f : dress == PersonDress.Tunic ? -0.5f : -0.8f;
            var fall = Quaternion.Euler(0f, yaw, 0f);
            var full = (dress == PersonDress.Tunic && lean > 20f ? new Vector3(1.14f, 1f, 1.26f) : new Vector3(1.05f, 1f, 0.9f)) * size;
            if (coat) s.Turned(top, dyed, hips, trunk, new[] { (0.5f, 0.09f), (0.4f, 0.19f), (0.2f, 0.185f), (0f, 0.2f) }, new Vector3(1.1f, 1f, 0.8f) * size, 14);
            if (seated && dress == PersonDress.Tunic) s.Turned(top, dyed, hips, fall, new[] { (0.1f, 0.165f), (0.02f, 0.18f), (-0.06f, 0.172f), (-0.085f, 0.12f), (-0.09f, 0.02f) }, new Vector3(1.05f, 1f, 0.95f) * size, 14);
            else s.Turned(top, dyed, hips, fall, new[] { (0.1f, 0.165f), (0f, 0.195f), (hem * 0.5f, coat ? 0.225f : 0.21f), (hem, coat ? 0.25f : 0.27f), (hem - 0.005f, 0.23f), (hem * 0.5f, 0.19f) }, full, 16);
            if (!seated || dress != PersonDress.Tunic) s.Turned(coat ? "person fur" : under, coat ? Fur : wrapped, hips, fall, new[] { (hem + 0.05f, coat ? 0.25f : 0.265f), (hem + 0.03f, coat ? 0.268f : 0.275f), (hem - 0.01f, coat ? 0.262f : 0.275f) }, full, 16);
            if (dress == PersonDress.Tunic) s.Turned("person leather", Leather, hips, fall, new[] { (0.09f, 0.172f), (0.085f, 0.178f), (0.045f, 0.186f), (0.04f, 0.18f) }, new Vector3(1.05f, 1f, 0.9f) * size, 14);
            if (seated && dress != PersonDress.Tunic) s.Tube(top, dyed, new[] { hips, Vector3.Lerp(hips, (footLeft + footRight) * 0.5f + fore * (0.05f * size) + Vector3.up * (0.62f * size), 0.8f) }, _ => 0.2f * size, 12);
        }
        if (skirt && dress == PersonDress.Light) s.Turned(under, wrapped, hips, Quaternion.Euler(0f, yaw, 0f), new[] { (0.1f, 0.15f), (0f, 0.17f), (-0.3f, 0.2f), (-0.66f, 0.245f), (-0.665f, 0.23f), (-0.3f, 0.18f) }, new Vector3(1.05f, 1f, 0.9f) * size, 16);
        foreach (int side in new[] { -1, 1 })
        {
            var hip = hips + (right * (side * 0.095f) + up * -0.03f) * size;
            var foot = (side < 0 ? footLeft : footRight) + Vector3.up * (0.07f * size);
            var knee = Joint(hip, ref foot, Thigh * size, Shin * size, fore + Vector3.up * 0.7f + right * (side * (knees ? 0.35f : 1.6f)));
            Limb(s, coat ? "person leather" : flesh, coat ? Leather : skin, hip, knee, foot, 0.084f, 0.06f, coat ? 0.056f : 0.044f);
            if (seated && dress == PersonDress.Tunic && !own) s.Tube(top, dyed, new[] { hip, Vector3.LerpUnclamped(hip, knee, 0.4f), Vector3.LerpUnclamped(hip, knee, 0.85f), Vector3.LerpUnclamped(hip, knee, 1.02f), Vector3.LerpUnclamped(hip, knee, 1.16f) }, i => (i == 4 ? 0.06f : 0.122f - 0.007f * i) * size, 11);
            else s.Tube(under, wrapped, new[] { hip, Vector3.Lerp(hip, knee, 0.35f), Vector3.Lerp(hip, knee, 0.8f) }, i => (0.105f - 0.008f * i) * size, 10);
            var toe = foot + ((Vector3.Scale(fore, new Vector3(1f, 0f, 1f)).normalized + right * (side * 0.25f)).normalized * 0.13f + Vector3.down * 0.045f) * size;
            s.Tube(coat ? "person leather" : flesh, coat ? Leather : skin, new[] { foot + (Vector3.down * 0.045f - fore * 0.05f) * size, foot + Vector3.down * (0.03f * size), toe }, i => (i == 2 ? 0.026f : 0.036f) * (coat ? 1.35f : 1f) * size, 7);
            var shoulder = hips + trunk * new Vector3(side * 0.172f, 0.425f, 0f) * size;
            var hand = side < 0 ? handLeft : handRight;
            var elbow = Joint(shoulder, ref hand, Upper * size, Fore * size, Vector3.down * 0.8f + right * (side * 0.55f) - fore * 0.5f);
            float slim = own || dress == PersonDress.Light ? 1f : 0.74f;
            Limb(s, flesh, skin, shoulder, elbow, hand, 0.05f * slim, 0.041f * slim, 0.03f);
            if (!own && dress == PersonDress.Light) s.Tube(top, dyed, new[] { shoulder - right * (side * 0.085f * size), shoulder, Vector3.Lerp(shoulder, elbow, 0.45f) }, i => (0.066f - 0.003f * i) * size, 10);
            else if (!own && dress == PersonDress.Tunic) Limb(s, top, dyed, shoulder - right * (side * 0.02f * size), elbow, Vector3.Lerp(elbow, hand, 0.92f), 0.066f, 0.058f, 0.05f);
            else if (!own) s.Tube(top, dyed, new[] { shoulder - right * (side * 0.03f * size), shoulder, elbow, Vector3.Lerp(elbow, hand, 0.9f) }, i => (coat ? 0.08f - 0.006f * i : i == 3 ? 0.075f : 0.066f) * size, 10);
            var way = (hand - elbow).normalized;
            var palm = hand + way * (0.05f * size);
            s.Ball(flesh, skin, palm, Quaternion.LookRotation(way), new Vector3(0.037f, 0.027f, 0.06f) * size, 8);
            if (own) Fingers(s, flesh, skin, palm, way);
        }
        if (own) return s;
        float big = size * young;
        var head = Quaternion.Euler(headPitch, yaw + headYaw, 0f);
        var middle = neck + Vector3.up * (0.15f * size + 0.03f * (big - size));
        s.Tube(flesh, skin, new[] { neck + Vector3.down * (0.05f * size), middle }, _ => 0.05f * size, 9);
        s.Ball(flesh, skin, middle, head, new Vector3(0.078f, 0.115f, 0.095f) * big);
        s.Ball(hairs, hair, middle + head * new Vector3(0f, 0.03f, -0.022f) * big, head, new Vector3(0.086f, 0.105f, 0.09f) * big);
        s.Tube(flesh, skin, new[] { middle + head * new Vector3(0f, 0.02f, 0.09f) * big, middle + head * new Vector3(0f, -0.02f, 0.112f) * big }, _ => 0.012f * big, 6);
        foreach (int side in new[] { -1, 1 })
        {
            s.Ball("person white", White, middle + head * new Vector3(side * 0.031f, 0.012f, 0.082f) * big, head, new Vector3(0.012f, 0.0065f, 0.008f) * big, 6);
            s.Ball("person hair", Dark, middle + head * new Vector3(side * 0.031f, 0.012f, 0.089f) * big, head, new Vector3(0.0062f, 0.0065f, 0.004f) * big, 6);
        }
        if (coat && Pick(number, 7, 5) > 0)
        {
            s.Ball(top, dyed, middle + head * new Vector3(0f, 0.03f, -0.028f) * big, head, new Vector3(0.108f, 0.128f, 0.108f) * big);
            s.Tube("person fur", Fur, Enumerable.Range(0, 11).Select(i => middle + head * new Vector3(0.093f * Mathf.Sin(2f * Mathf.PI * i / 10f), 0.012f + 0.117f * Mathf.Cos(2f * Mathf.PI * i / 10f), 0.052f) * big).ToArray(), _ => 0.022f * big, 6);
        }
        if (dress == PersonDress.Robe && !hat)
        {
            s.Ball(under, wrapped, middle + head * new Vector3(0f, 0.038f, -0.026f) * big, head, new Vector3(0.1f, 0.113f, 0.103f) * big);
            s.Turned(under, wrapped, neck, trunk, new[] { (0.09f, 0.09f), (0.02f, 0.12f), (-0.09f, 0.2f), (-0.16f, 0.21f) }, new Vector3(1.05f, 1f, 0.8f) * size, 14);
        }
        if (hat) s.Turned("person straw", Hat, middle + head * new Vector3(0f, 0.072f, -0.005f) * big, head * Quaternion.Euler(-4f, 0f, 0f), new[] { (0.108f, 0.004f), (0.09f, 0.055f), (0.04f, 0.136f), (-0.012f, 0.2f), (0f, 0.202f), (0.045f, 0.14f), (0.095f, 0.06f), (0.115f, 0.004f) }, Vector3.one * big, 16);
        return s;
    }

    PersonSkins Sleeper(PersonSkins s, string flesh, Color skin, string hairs, Color hair, Color dyed)
    {
        var by = Quaternion.Euler(0f, yaw, 0f);
        float over = Pick(number, 8, 2) == 0 ? 1f : -1f, big = size * young;
        Vector3 W(float x, float y, float z) => hips + by * new Vector3(x * over, y, z) * size;
        var line = new[] { W(0f, 0.03f, -0.4f), W(0f, 0.04f, -0.28f), W(-0.01f, 0.03f, -0.08f), W(-0.03f, 0.04f, 0.1f), W(0.03f, 0.03f, 0.32f), W(0.03f, 0f, 0.52f), W(0f, 0f, 0.7f), W(0f, 0.01f, 0.8f) };
        var round = new[] { 0.15f, 0.2f, 0.18f, 0.21f, 0.18f, 0.14f, 0.12f, 0.12f };
        s.Tube(ClothLook(dyed), dyed, line, i => round[i] * size, 14);
        s.Tube("person linen", Linen, new[] { W(0f, 0.035f, -0.42f), W(0f, 0.045f, -0.34f), W(0f, 0.045f, -0.29f) }, i => (0.165f + 0.022f * i) * size, 14);
        var middle = W(0f, 0.1f, -0.62f);
        var head = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(-90f, 0f, 0f) * Quaternion.Euler(0f, 50f * over, 0f);
        s.Tube(flesh, skin, new[] { W(0f, 0.05f, -0.42f), middle }, _ => 0.05f * size, 9);
        s.Ball(flesh, skin, middle, head, new Vector3(0.078f, 0.115f, 0.095f) * big);
        s.Ball(hairs, hair, middle + head * new Vector3(0f, 0.03f, -0.022f) * big, head, new Vector3(0.086f, 0.105f, 0.09f) * big);
        s.Tube(flesh, skin, new[] { middle + head * new Vector3(0f, 0.02f, 0.09f) * big, middle + head * new Vector3(0f, -0.02f, 0.112f) * big }, _ => 0.012f * big, 6);
        foreach (int side in new[] { -1, 1 }) s.Tube("person hair", Dark, new[] { middle + head * new Vector3(side * 0.02f, 0.008f, 0.09f) * big, middle + head * new Vector3(side * 0.043f, 0.008f, 0.083f) * big }, _ => 0.0035f * big, 5);
        s.Ball(flesh, skin, W(0.1f, 0.2f, -0.3f), by, new Vector3(0.05f, 0.022f, 0.06f) * size, 8);
        return s;
    }

    void Fingers(PersonSkins s, string flesh, Color skin, Vector3 palm, Vector3 way)
    {
        var across = Vector3.Cross(way, Vector3.up).normalized;
        for (int f = 0; f < 4; f++)
        {
            var root = palm + way * 0.045f + across * (0.018f * (f - 1.5f));
            s.Tube(flesh, skin, new[] { root, root + way * 0.025f + Vector3.down * 0.008f, root + way * 0.028f + Vector3.down * 0.035f }, _ => 0.0095f, 6);
        }
    }

    public static PersonBody Posed(PlacePerson p, float step = float.NaN, PersonDress dress = PersonDress.Light)
    {
        dress = p.dress ?? dress;
        float s = p.tall / Tall, big = p.Young ? 1.24f : 1f;
        var by = Quaternion.Euler(0f, p.turn, 0f);
        Vector3 W(float x, float y, float z) => p.at + by * new Vector3(x, y, z) * s;
        var b = new PersonBody { yaw = p.turn, size = s, young = big, number = p.number, old = p.old, cloth = p.cloth, dress = dress, seated = PlacePerson.Seated(p.pose) || p.pose is PlacePose.Floor or PlacePose.Squat, hat = dress != PersonDress.Coat && !p.old && !p.Young && Hatted(p.number), headYaw = Pick(p.number, 5, 41) - 20, headPitch = 4f, skirt = !p.Young && p.pose is (PlacePose.Stand or PlacePose.Carry or PlacePose.Reach or PlacePose.Give or PlacePose.Wave) && Pick(p.number, 7, 5) < 2 };
        void Legs(float hip, float x, float left, float right, float lift = 0f)
        {
            b.hips = W(0f, hip, 0f);
            b.footLeft = W(-x, left < 0f ? lift : 0f, left);
            b.footRight = W(x, right < 0f ? lift : 0f, right);
        }
        void Hands(Vector3 left, Vector3 right)
        {
            b.handLeft = W(left.x, left.y, left.z);
            b.handRight = W(right.x, right.y, right.z);
        }
        Legs(0.93f, 0.1f, -0.03f, 0.05f);
        Hands(new(-0.25f, 0.83f, 0.07f), new(0.25f, 0.84f, 0.1f));
        switch (p.pose)
        {
            case PlacePose.Walk:
                Legs(0.9f, 0.09f, -0.24f, 0.27f, 0.05f);
                Hands(new(-0.24f, 0.88f, 0.22f), new(0.24f, 0.86f, -0.16f));
                b.lean = 4f;
                break;
            case PlacePose.Run:
                Legs(0.87f, 0.09f, -0.38f, 0.36f, 0.2f);
                Hands(new(-0.2f, 1.1f, 0.34f), new(0.24f, 1f, -0.22f));
                b.lean = 12f;
                break;
            case PlacePose.Carry:
                Legs(0.9f, 0.09f, -0.18f, 0.2f, 0.04f);
                Hands(new(-0.24f, 0.86f, 0.08f), new(0.18f, 1.79f, 0.05f));
                b.hat = false;
                break;
            case PlacePose.Sit:
                Legs(0.09f, 0.11f, 0.4f, 0.44f);
                b.footLeft += Vector3.down * (0.44f * s);
                b.footRight += Vector3.down * (0.44f * s);
                Hands(new(-0.12f, 0.17f, 0.32f), new(0.13f, 0.17f, 0.3f));
                b.lean = 3f;
                break;
            case PlacePose.Mend:
                Legs(0.09f, 0.11f, 0.4f, 0.44f);
                b.footLeft += Vector3.down * (0.44f * s);
                b.footRight += Vector3.down * (0.44f * s);
                Hands(new(-0.07f, 0.28f, 0.38f), new(0.09f, 0.22f, 0.36f));
                b.lean = 8f;
                b.headPitch = 24f;
                break;
            case PlacePose.Swing:
                Legs(0.09f, 0.1f, 0.55f, 0.6f);
                b.footLeft += Vector3.down * (0.36f * s);
                b.footRight += Vector3.down * (0.36f * s);
                Hands(new(-0.27f, 0.86f, 0.09f), new(0.27f, 0.86f, 0.09f));
                break;
            case PlacePose.Floor:
                Legs(0.1f, -0.1f, 0.3f, 0.36f);
                b.knees = false;
                Hands(new(-0.14f, 0.22f, 0.3f), new(0.14f, 0.22f, 0.28f));
                b.lean = 4f;
                break;
            case PlacePose.Squat:
                Legs(0.3f, 0.13f, 0.06f, 0.08f);
                Hands(new(-0.11f, 0.3f, 0.52f), new(0.11f, 0.28f, 0.54f));
                b.lean = 24f;
                b.headPitch = 18f;
                break;
            case PlacePose.Work:
                Legs(0.88f, 0.12f, -0.12f, 0.16f);
                Hands(new(-0.13f, 0.78f, 0.62f), new(0.14f, 0.74f, 0.6f));
                b.lean = 34f;
                b.headPitch = 28f;
                break;
            case PlacePose.Reach:
                Hands(new(-0.14f, 1.72f, 0.3f), new(0.15f, 1.74f, 0.28f));
                b.headPitch = -16f;
                break;
            case PlacePose.Wave:
                b.handRight = W(0.36f, 1.82f, 0.06f);
                break;
            case PlacePose.Play:
                Legs(0.88f, 0.1f, -0.2f, 0.22f, 0.08f);
                Hands(new(-0.52f, 1.56f, 0.08f), new(0.52f, 1.5f, 0.1f));
                break;
            case PlacePose.Pole:
                Legs(0.9f, 0.09f, -0.2f, 0.22f, 0.04f);
                Hands(new(-0.13f, 1.46f, 0.32f), new(0.24f, 0.86f, 0.08f));
                break;
            case PlacePose.Sack:
                Legs(0.87f, 0.09f, -0.3f, 0.32f, 0.12f);
                Hands(new(-0.17f, 1.66f, 0.1f), new(0.17f, 1.66f, 0.1f));
                b.lean = 11f;
                b.headPitch = 12f;
                b.hat = false;
                break;
            case PlacePose.Give:
                Hands(new(-0.12f, 1.12f, 0.46f), new(0.12f, 1.1f, 0.46f));
                break;
            case PlacePose.HandOut:
                b.handRight = W(0.12f, 1.06f, 0.52f);
                b.lean = 5f;
                b.headPitch = 6f;
                break;
            case PlacePose.BothOut:
                Hands(new(-0.17f, 1.05f, 0.48f), new(0.17f, 1.05f, 0.48f));
                b.lean = 6f;
                b.headPitch = 8f;
                break;
            case PlacePose.Sleep:
                b.hips = p.at;
                b.asleep = true;
                break;
            case PlacePose.Swim:
                Legs(-0.12f, 0.12f, -0.1f, 0.12f);
                b.footLeft += Vector3.down * (0.8f * s);
                b.footRight += Vector3.down * (0.8f * s);
                Hands(new(-0.5f, 0.35f, 0.24f), new(0.42f, 0.72f, 0.12f));
                b.hat = false;
                break;
        }
        if (!float.IsNaN(step)) Strides(b, W, p.pose, step);
        return b;
    }

    public static float Stride(PlacePose pose, float tall) => tall / Tall * pose switch { PlacePose.Walk => 0.3f, PlacePose.Carry => 0.22f, PlacePose.Pole => 0.24f, PlacePose.Run => 0.42f, _ => 0f };

    static void Strides(PersonBody b, Func<float, float, float, Vector3> at, PlacePose pose, float step)
    {
        float far = Stride(pose, Tall), side = pose == PlacePose.Carry || pose == PlacePose.Pole ? 0.085f : 0.09f;
        Vector3 Foot(float x, float s) => at(x, Mathf.Max(0f, Mathf.Cos(s)) * 0.11f, far * Mathf.Sin(s));
        b.footLeft = Foot(-side, step);
        b.footRight = Foot(side, step + Mathf.PI);
        b.hips = at(0f, 0.905f + 0.02f * Mathf.Cos(2f * step), 0f);
        if (pose != PlacePose.Walk) return;
        b.handLeft = at(-0.24f, 0.87f, 0.03f - 0.2f * Mathf.Sin(step));
        b.handRight = at(0.24f, 0.87f, 0.03f + 0.2f * Mathf.Sin(step));
    }

    public static PersonSkins Drawn(PlacePerson p, PersonSkins into, float step = float.NaN, PersonDress dress = PersonDress.Light)
    {
        var b = Posed(p, step, dress);
        b.Build(into);
        float s = b.size;
        var by = Quaternion.Euler(0f, p.turn, 0f);
        if (p.pose == PlacePose.Carry)
        {
            bool basket = Pick(p.number, 6, 2) == 0;
            var jar = basket ? new[] { (0f, 0.13f), (0.02f, 0.17f), (0.2f, 0.24f), (0.22f, 0.22f), (0.27f, 0f) } : new[] { (0f, 0.09f), (0.05f, 0.18f), (0.17f, 0.21f), (0.28f, 0.13f), (0.34f, 0.1f), (0.36f, 0.12f), (0.355f, 0f) };
            into.Turned(basket ? "person basket" : "person jar", basket ? new Color(0.72f, 0.58f, 0.34f) : new Color(0.55f, 0.38f, 0.27f), b.Crown, by, jar, Vector3.one * s, 14);
        }
        if (p.pose == PlacePose.Sack) into.Turned("person sack", new Color(0.62f, 0.52f, 0.36f), b.Crown + by * new Vector3(0f, -0.05f, -0.05f) * s, by * Quaternion.Euler(14f, 0f, 0f), new[] { (0.07f, 0.02f), (0.06f, 0.14f), (0f, 0.23f), (-0.16f, 0.27f), (-0.4f, 0.3f), (-0.39f, 0.28f), (-0.02f, 0.2f) }, new Vector3(0.95f, 1f, 0.9f) * s, 14);
        if (p.pose != PlacePose.Pole) return into;
        Vector3 W(float x, float y, float z) => p.at + by * new Vector3(x, y, z) * s;
        into.Tube("person straw", Hat, new[] { W(-0.13f, 1.43f, -0.85f), W(-0.13f, 1.46f, 0f), W(-0.13f, 1.43f, 0.85f) }, _ => 0.02f * s, 7);
        foreach (float e in new[] { -0.8f, 0.8f })
        {
            into.Tube("person straw", Hat, new[] { W(-0.13f, 1.43f, e), W(-0.13f, 0.86f, e) }, _ => 0.008f * s, 5);
            into.Turned("person basket", new Color(0.72f, 0.58f, 0.34f), W(-0.13f, 0f, e), by, new[] { (0.5f, 0.02f), (0.5f, 0.13f), (0.78f, 0.2f), (0.8f, 0.17f), (0.88f, 0f) }, Vector3.one * s, 12);
        }
        return into;
    }
}
