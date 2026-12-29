using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The castle town's people for its page (#1824): the chalk city's eight builds of the game's own people (Boat.People), with spears, helmets and bows of this town's, everything they are seen doing laid as rows of bones, and who stands where. A corner is its place, way, colour's number, two bones, how much the first has it, whose hand's thing it is, and how it sits.
static class FolkTold
{
    const int Bones = CrowdMesh.Bones, Variants = 8, Gear = 40;

    static readonly string[] Models = { "chalk-wool-seller", "chalk-farmer", "chalk-fleece-carrier", "chalk-elder", "chalk-child", "chalk-framer", "chalk-shepherd", "chalk-knapper" };
    static readonly Color32[] Wools = { new(138, 82, 66, 255), new(92, 104, 118, 255), new(108, 112, 82, 255), new(156, 132, 94, 255), new(118, 98, 82, 255), new(174, 162, 138, 255), new(104, 84, 86, 255), new(84, 90, 86, 255) };
    static readonly Color32[] Linens = { new(198, 186, 160, 255), new(120, 96, 72, 255), new(88, 78, 66, 255), new(150, 130, 98, 255) };
    static readonly Color32 Steel = new(150, 152, 156, 255), Ash = new(150, 120, 80, 255), Coat = new(132, 40, 36, 255), Yew = new(116, 74, 44, 255);

    static string Home
    {
        get
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (!Directory.Exists(Path.Combine(d.FullName, "unity/Assets/Boat/People"))) d = d.Parent;
            return Path.Combine(d.FullName, "unity/Assets/Boat/People");
        }
    }

    static int[] Fits(CastleRole role) => role switch
    {
        CastleRole.Woman => new[] { 0, 1, 2 },
        CastleRole.Old => new[] { 3 },
        CastleRole.Child => new[] { 4 },
        CastleRole.Guard or CastleRole.Archer => new[] { 5, 7 },
        _ => new[] { 5, 6, 7 },
    };

    static PersonThing[] Things(string act)
    {
        var a = Known(act);
        return a == null ? Array.Empty<PersonThing>() : new[] { a.thing, a.other }.Where(t => t != PersonThing.None).ToArray();
    }

    static PersonAct Known(string act) => act is CastleFolk.Guarding or CastleFolk.Loosing ? null : PersonActs.Of(act);

    static Quaternion Pitch(float a) => Quaternion.Euler(a, 0f, 0f);

    static float Lay(PersonActing acting, PersonPose p, string act, float u)
    {
        if (Known(act) is { } a)
        {
            float seconds = acting.SecondsOf(a);
            acting.Lay(p, a, u * seconds);
            return seconds;
        }
        acting.Lay(p, PersonActs.Of(CastleFolk.Standing), 0f);
        float k = p.frame.share, w = 2f * Mathf.PI * u;
        if (act == CastleFolk.Guarding)
        {
            p.turned[PersonBones.Chest] = Pitch(0.7f * Mathf.Sin(w)) * p.turned[PersonBones.Chest];
            p.turned[PersonBones.Head] = Quaternion.Euler(0f, 24f * Mathf.Sin(w) * Mathf.Abs(Mathf.Sin(w)), 0f) * p.turned[PersonBones.Head];
            p.Solve();
            p.Arm(1, p.at[PersonBones.UpperArm(1)] + new Vector3(0.12f, -0.14f, 0.3f) * k, new Vector3(1f, -0.6f, -0.3f), Quaternion.Euler(-78f, 0f, 0f));
            p.Arm(0, p.at[PersonBones.UpperArm(0)] + new Vector3(-0.1f, -0.49f, 0.05f) * k, new Vector3(-0.5f, 0f, -1f), Quaternion.Euler(0f, 0f, 82f));
            return 7f;
        }
        float nocks = Ease(0.05f, 0.2f, u) - Ease(0.9f, 1f, u), raised = Ease(0.22f, 0.36f, u) - Ease(0.72f, 0.88f, u), drawn = Ease(0.34f, 0.5f, u) - Ease(0.6f, 0.615f, u);
        p.turned[PersonBones.Hips] = Quaternion.Euler(0f, 62f, 0f) * p.turned[PersonBones.Hips];
        p.turned[PersonBones.Neck] = Quaternion.Euler(0f, -26f, 0f) * p.turned[PersonBones.Neck];
        p.turned[PersonBones.Head] = Quaternion.Euler(0f, -30f, 0f) * p.turned[PersonBones.Head];
        p.Solve();
        Vector3 bow = Vector3.Lerp(new Vector3(-0.05f, 1.02f, 0.42f), new Vector3(-0.02f, 1.44f, 0.72f), raised) * k, rest = Vector3.Lerp(new Vector3(0.24f, 0.86f, 0.05f) * k, bow + new Vector3(0.05f, 0f, -0.16f) * k, nocks), full = new Vector3(0.06f, 1.47f, 0.06f) * k;
        p.Arm(0, bow, new Vector3(-0.6f, -0.7f, 0f), Quaternion.Euler(-90f, 0f, 0f));
        p.Arm(1, Vector3.Lerp(rest, full, drawn), new Vector3(0.6f, 0.25f, -1f));
        return 6f;
    }

    static float Ease(float from, float to, float x) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((x - from) / (to - from)));

    sealed class Mesh
    {
        public readonly List<(Vector3 at, Vector3 way, int square, int first, int second, float share, int thing, Vector3 seat)> corners = new();
        public readonly List<Color32> colours = new();
        public readonly List<PersonPiece> pieces = new();

        public int Square(Color32 c, PersonPiece piece)
        {
            for (int k = 0; k < colours.Count; k++)
                if (pieces[k] == piece && Mathf.Abs(colours[k].r - c.r) + Mathf.Abs(colours[k].g - c.g) + Mathf.Abs(colours[k].b - c.b) < 14) return k;
            colours.Add(c);
            pieces.Add(piece);
            return colours.Count - 1;
        }
    }

    static void Hold(Mesh mesh, PersonPose pose, int bone, int thing, HeldShape held, Func<Vector3, Vector3> at, Quaternion turn)
    {
        var back = Quaternion.Inverse(pose.whole[bone]);
        for (int v = 0; v < held.points.Count; v++)
            mesh.corners.Add((back * (at(held.points[v]) - pose.at[bone]) + pose.frame.joints[bone], (back * (turn * held.normals[v])).normalized, mesh.Square(held.colours[v], PersonPiece.Rest), bone, bone, 1f, thing, Vector3.zero));
    }

    static Mesh Made(string model, PersonFrame frame, PersonActing acting, List<string> acts)
    {
        var shape = new PersonShape(model, File.ReadAllBytes(Path.Combine(Home, "Cities", model + ".bytes")));
        var crowd = new CrowdMesh(shape);
        var mesh = new Mesh();
        foreach (int v in crowd.triangles)
        {
            var painted = shape.painted[crowd.squares[v]];
            mesh.corners.Add((crowd.points[v], crowd.normals[v], mesh.Square(painted.colour, painted.part), crowd.first[v], crowd.second[v], crowd.share[v], 0, crowd.seated[v]));
        }
        var pose = new PersonPose(frame);
        foreach (var act in acts)
            foreach (var thing in Things(act))
            {
                int number = (int)thing;
                if (mesh.corners.Any(c => c.thing == number)) continue;
                var a = Known(act);
                acting.Lay(pose, a, 0f);
                bool other = a.other == thing;
                var (at, turn) = PersonThings.At(thing, pose, a, other);
                int bone = thing switch { PersonThing.Jar => PersonBones.Head, PersonThing.FullBasket => PersonBones.UpperChest, _ => PersonBones.Hand(other ? 0 : 1) };
                Hold(mesh, pose, bone, number, PersonThings.Of(thing), p => at + turn * p * frame.share, turn);
            }
        Armed(mesh, pose, acting);
        return mesh;
    }

    static void Armed(Mesh mesh, PersonPose pose, PersonActing acting)
    {
        float k = pose.frame.share;
        Lay(acting, pose, CastleFolk.Guarding, 0f);
        Vector3 head = pose.at[PersonBones.Head], crown = pose.MarkAt(BodyMark.Crown, 0), chest = pose.at[PersonBones.UpperChest], hips = pose.at[PersonBones.Hips], hand = pose.PalmAt(1);
        float top = Mathf.Max(crown.y, head.y + 0.16f * k) + 0.02f;
        var hat = new HeldShape().Tube(new Vector3(head.x, top - 0.115f, head.z + 0.02f), new Vector3(head.x, top - 0.08f, head.z + 0.02f), 0.19f * k, 0.118f * k, 14, Steel, true, false).Tube(new Vector3(head.x, top - 0.08f, head.z + 0.02f), new Vector3(head.x, top + 0.01f, head.z + 0.01f), 0.118f * k, 0.085f * k, 14, Steel, false, false).Tube(new Vector3(head.x, top + 0.01f, head.z + 0.01f), new Vector3(head.x, top + 0.05f, head.z), 0.085f * k, 0.015f, 14, Steel, false, true);
        Hold(mesh, pose, PersonBones.Head, Gear, hat, p => p, Quaternion.identity);
        var spear = new HeldShape().Tube(new Vector3(hand.x, 0.02f, hand.z), new Vector3(hand.x, 2.25f, hand.z), 0.018f, 0.016f, 7, Ash).Tube(new Vector3(hand.x, 2.24f, hand.z), new Vector3(hand.x, 2.34f, hand.z), 0.02f, 0.045f, 4, Steel).Tube(new Vector3(hand.x, 2.34f, hand.z), new Vector3(hand.x, 2.58f, hand.z), 0.045f, 0.002f, 4, Steel);
        Hold(mesh, pose, PersonBones.Hand(1), Gear, spear, p => p, Quaternion.identity);
        var coat = new HeldShape();
        Oval(coat, chest + Vector3.up * 0.09f * k, chest - Vector3.up * 0.14f * k, new Vector2(0.17f, 0.13f) * k, new Vector2(0.185f, 0.145f) * k, Coat);
        Oval(coat, chest - Vector3.up * 0.14f * k, hips + Vector3.up * 0.02f * k, new Vector2(0.185f, 0.145f) * k, new Vector2(0.18f, 0.145f) * k, Coat);
        Hold(mesh, pose, PersonBones.Chest, Gear, coat, p => p, Quaternion.identity);
        var skirt = new HeldShape();
        Oval(skirt, hips + Vector3.up * 0.03f * k, hips - Vector3.up * 0.36f * k, new Vector2(0.182f, 0.148f) * k, new Vector2(0.25f, 0.22f) * k, Coat);
        Hold(mesh, pose, PersonBones.Hips, Gear, skirt, p => p, Quaternion.identity);
        Lay(acting, pose, CastleFolk.Loosing, 0.55f);
        Vector3 grip = pose.PalmAt(0);
        var bow = new HeldShape();
        Vector3 Limb(float t) => grip + new Vector3(0f, t * 0.8f, 0.03f - 0.24f * t * t);
        for (int i = -5; i < 5; i++) bow.Tube(Limb(i / 5f), Limb((i + 1f) / 5f), 0.016f - 0.0016f * Mathf.Abs(i), 0.016f - 0.0016f * Mathf.Abs(i + 1), 6, Yew);
        bow.Tube(Limb(-1f), Limb(1f), 0.003f, 0.003f, 3, new Color32(214, 204, 180, 255));
        Hold(mesh, pose, PersonBones.Hand(0), Gear + 1, bow, p => p, Quaternion.identity);
        Vector3 hip = pose.at[PersonBones.Hips] + pose.whole[PersonBones.Hips] * new Vector3(0.2f, 0.02f, -0.06f) * k;
        var quiver = new HeldShape().Tube(hip + new Vector3(0f, -0.36f, 0f), hip + new Vector3(0.02f, 0.12f, -0.06f), 0.045f, 0.06f, 9, new Color32(96, 62, 40, 255));
        for (int i = 0; i < 6; i++) quiver.Tube(hip + new Vector3(0.02f + 0.03f * (i % 3 - 1), 0.1f, -0.06f + 0.03f * (i % 2)), hip + new Vector3(0.03f + 0.035f * (i % 3 - 1), 0.26f, -0.08f + 0.03f * (i % 2)), 0.012f, 0.016f, 4, new Color32(222, 214, 196, 255));
        Hold(mesh, pose, PersonBones.Hips, Gear + 1, quiver, p => p, Quaternion.identity);
    }

    static void Oval(HeldShape to, Vector3 a, Vector3 b, Vector2 ra, Vector2 rb, Color32 colour)
    {
        const int sides = 14;
        Vector3 Way(int i) => new(Mathf.Cos(2f * Mathf.PI * i / sides), 0f, Mathf.Sin(2f * Mathf.PI * i / sides));
        Vector3 On(Vector3 c, Vector2 r, int i) => c + new Vector3(Way(i).x * r.x, 0f, Way(i).z * r.y);
        for (int i = 0; i < sides; i++)
        {
            Vector3 p = On(a, ra, i), q = On(a, ra, i + 1), r = On(b, rb, i + 1), s = On(b, rb, i), n = Way(i), o = Way(i + 1);
            to.Smooth(p, r, q, n, o, o, colour);
            to.Smooth(p, s, r, n, n, o, colour);
        }
    }

    static List<(Vector3 at, Vector3 way, int square, int first, int second, float share, int thing, Vector3 seat)> Plain(List<(Vector3 at, Vector3 way, int square, int first, int second, float share, int thing, Vector3 seat)> from)
    {
        const float cell = 0.075f;
        (int, int, int, int) Key(Vector3 p, int bone) => (Mathf.RoundToInt(p.x / cell), Mathf.RoundToInt(p.y / cell), Mathf.RoundToInt(p.z / cell), (int)PersonBones.Groups[bone]);
        var sums = new Dictionary<(int, int, int, int), (Vector3 at, Vector3 way, int many)>();
        foreach (var v in from)
        {
            var key = Key(v.at, v.first);
            var was = sums.TryGetValue(key, out var s) ? s : default;
            sums[key] = (was.at + v.at, was.way + v.way, was.many + 1);
        }
        var made = new List<(Vector3, Vector3, int, int, int, float, int, Vector3)>();
        for (int t = 0; t < from.Count; t += 3)
        {
            var keys = new[] { 0, 1, 2 }.Select(k => Key(from[t + k].at, from[t + k].first)).ToArray();
            if (keys[0] == keys[1] || keys[1] == keys[2] || keys[2] == keys[0]) continue;
            for (int k = 0; k < 3; k++)
            {
                var v = from[t + k];
                var s = sums[keys[k]];
                made.Add((s.at / s.many, s.way.sqrMagnitude > 1e-4f ? s.way.normalized : v.way, v.square, v.first, v.second, v.share, 0, v.seat));
            }
        }
        return made;
    }

    static Color32 Worn(PersonRow row, Color32 was, PersonPiece piece, int figure, int variant, bool soldier)
    {
        Color32 wool = Wools[(figure * 3 + variant) % Wools.Length], linen = Linens[(figure + variant) % Linens.Length];
        return piece switch
        {
            PersonPiece.Skin => row.skin,
            PersonPiece.Hair => row.hair,
            PersonPiece.Upper => soldier ? new Color32(112, 112, 116, 255) : wool,
            PersonPiece.Lower => soldier ? new Color32(84, 72, 60, 255) : linen,
            PersonPiece.Dye => soldier ? new Color32(84, 72, 60, 255) : Wools[(figure + variant * 3 + 2) % Wools.Length],
            PersonPiece.Iris => row.iris,
            _ => was,
        };
    }

    public static IEnumerable<(string, byte[], object)> Parts(CastlePlan plan)
    {
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(Path.Combine(Home, "Moves"), "*.bytes").OrderBy(f => f, StringComparer.Ordinal)) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        var acting = new PersonActing(moves);
        var frames = PersonFrame.Read(File.ReadAllText(Path.Combine(Home, "Cities/bodies.txt")));
        var rows = new PeopleRows(File.ReadAllText(Path.Combine(Home, "Cities/people.txt")), "");
        var acts = plan.folk.Select(p => p.act).Distinct().OrderBy(a => a, StringComparer.Ordinal).ToList();
        var corners = new MemoryStream();
        var bones = new MemoryStream();
        var paints = new MemoryStream();
        BinaryWriter c = new(corners), b = new(bones);
        var figures = new List<object>();
        int row = 0, first = 0;
        const int widest = 256;
        for (int f = 0; f < Models.Length; f++)
        {
            var frame = frames[Models[f]];
            var mesh = Made(Models[f], frame, acting, acts);
            int body = mesh.corners.FindIndex(v => v.thing != 0);
            var plain = Plain(mesh.corners.GetRange(0, body));
            foreach (var v in mesh.corners.Concat(plain))
            {
                for (int k = 0; k < 3; k++) c.Write((short)Mathf.RoundToInt(v.at[k] * 8192f));
                c.Write((short)v.thing);
                for (int k = 0; k < 3; k++) c.Write((sbyte)Mathf.RoundToInt(Mathf.Clamp(v.way[k], -1f, 1f) * 127f));
                c.Write((byte)v.square);
                c.Write((byte)v.first);
                c.Write((byte)v.second);
                c.Write((byte)Mathf.RoundToInt(v.share * 255f));
                c.Write((byte)0);
                for (int k = 0; k < 3; k++) c.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(v.seat[k] * 400f), -127, 127));
                c.Write((byte)0);
            }
            var done = new Dictionary<string, object>();
            var pose = new PersonPose(frame);
            foreach (var act in acts)
            {
                float seconds = Lay(acting, pose, act, 0f);
                int many = act == CastleFolk.Loosing ? 48 : Mathf.Clamp(Mathf.RoundToInt(seconds * (act.EndsWith("going") || act is CastleFolk.Walking or "hopping" ? 18f : 6f)), 8, 40);
                for (int n = 0; n < many; n++)
                {
                    Lay(acting, pose, act, n / (float)many);
                    float seat = PersonShape.SeatedShare(pose);
                    for (int j = 0; j < Bones; j++)
                    {
                        var q = PersonTurns.Whole(pose.whole[j]);
                        Vector3 at = pose.at[j] - q * frame.joints[j];
                        foreach (float v in new[] { q.x, q.y, q.z, q.w }) b.Write((short)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 32767f));
                        foreach (float v in new[] { at.x, at.y, at.z, j == 0 ? seat : 0f }) b.Write((short)Mathf.RoundToInt(Mathf.Clamp(v, -7.9f, 7.9f) * 4096f));
                    }
                }
                done[act] = new[] { row, many, seconds };
                row += many;
            }
            var person = rows.All.First(r => r.model == Models[f]);
            for (int variant = 0; variant < Variants * 2; variant++)
                for (int s = 0; s < widest; s++)
                {
                    var colour = s < mesh.colours.Count ? Worn(person, mesh.colours[s], mesh.pieces[s], f, variant % Variants, variant >= Variants) : default;
                    paints.Write(new[] { colour.r, colour.g, colour.b, (byte)255 });
                }
            figures.Add(new { name = Models[f], first, body, corners = mesh.corners.Count, plain = plain.Count, acts = done });
            Console.WriteLine($"{Models[f]}: {body / 3} triangles, {plain.Count / 3} from afar, {(mesh.corners.Count - body) / 3} in things, {mesh.colours.Count} colours");
            first += mesh.corners.Count + plain.Count;
        }
        yield return ("folk", corners.ToArray(), new { figures, things = acts.ToDictionary(a => a, a => Things(a).Select(t => (int)t)), people = People(plan) });
        yield return ("bones", bones.ToArray(), new { bones = Bones, rows = row });
        yield return ("paints", paints.ToArray(), new { wide = widest, deep = Models.Length * Variants * 2 });
    }

    static IEnumerable<object> People(CastlePlan plan)
    {
        int n = 0;
        foreach (var p in plan.folk)
        {
            var fits = Fits(p.role);
            int figure = fits[(int)(Seeded.Unit(301, n, 1) * fits.Length) % fits.Length], variant = (int)(Seeded.Unit(301, n, 2) * Variants) % Variants;
            bool soldier = p.role is CastleRole.Guard or CastleRole.Archer;
            n++;
            yield return new { at = new[] { R(p.at.x), R(p.at.y), R(p.high) }, turn = R(p.turn), figure, variant = figure * Variants * 2 + variant + (soldier ? Variants : 0), p.act, gear = p.role == CastleRole.Guard ? Gear : p.role == CastleRole.Archer ? Gear + 1 : 0, phase = R(p.phase), pace = R(p.pace), route = p.route?.SelectMany(q => new[] { R(q.x), R(q.y) }) };
        }
    }

    static float R(float v) => Mathf.Round(v * 100f) / 100f;
}
