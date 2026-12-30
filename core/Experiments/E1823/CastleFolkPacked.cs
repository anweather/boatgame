using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The castle island's people as its page draws them (#1823): each of CastleIsleFolk's roles as one of the game's own bodies (People/: the crowd's shape, the acts, the pose) in the island's clothes, with its hat and what it holds, and the turns of its bones frame by frame as the game's crowd bakes them (CrowdBake's sums, a row a frame; the thing held is one bone more, and the neck's place comes last). Four acts are the island's own, laid here over the game's standing and walking: planting rice, carrying on a yoke, on guard, fishing with a rod.
public sealed class CastleFolkPacked
{
    const int Bones = CrowdMesh.Bones, Held = Bones, Columns = (Bones + 1) * 2 + 1;
    const float Grain = 9000f, Rate = 10f;
    readonly PersonActing acting;
    readonly Dictionary<string, PersonFrame> frames;
    readonly Dictionary<string, PersonShape> shapes = new();
    readonly PeopleRows rows;
    readonly string from;

    public CastleFolkPacked(string from)
    {
        this.from = from;
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(Path.Combine(from, "Moves"), "*.bytes").OrderBy(f => f, StringComparer.Ordinal)) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        acting = new PersonActing(moves);
        frames = PersonFrame.Read(File.ReadAllText(Path.Combine(from, "bodies.txt")));
        rows = new PeopleRows(File.ReadAllText(Path.Combine(from, "people.txt")), File.ReadAllText(Path.Combine(from, "parts.txt")));
    }

    static string N(float v) => Packed.N(v);

    readonly List<float> heads = new();

    public string Pack(Packed to, CastleIsleFolk folk)
    {
        var told = new List<string>();
        for (int k = 0; k < folk.all.Count; k++) told.Add(One(to, folk.all[k], $"folk{k}"));
        to.Floats("folktold", folk.all.SelectMany(o => new[] { o.line?.Length ?? 1, o.pace, o.at.x, o.at.y, o.at.z, o.facing }.Concat((o.line ?? new[] { o.at }).SelectMany(p => new[] { p.x, p.y, p.z }))));
        to.Floats("folkheads", heads);
        return string.Join(",", told);
    }

    PersonShape Shape(string body)
    {
        if (!shapes.TryGetValue(body, out var s)) shapes[body] = s = new PersonShape(body, File.ReadAllBytes(Path.Combine(from, "Crowd", body + ".bytes")));
        return s;
    }

    string One(Packed to, CastleIsleFolk.One o, string name)
    {
        var shape = Shape(o.body);
        var mesh = new CrowdMesh(shape);
        var frame = frames[o.body];
        var pose = new PersonPose(frame);
        var clips = new List<(int from, int many, float seconds)>();
        var halves = new List<byte>();
        float seated = 0f;
        foreach (string act in o.line != null ? new[] { o.act, "standing still" } : new[] { o.act })
        {
            float seconds = Seconds(act);
            int many = Mathf.Max(2, Mathf.RoundToInt(seconds * (seconds < 1.6f ? 2f * Rate : Rate)));
            clips.Add((halves.Count / (Columns * 8), many, seconds));
            for (int f = 0; f < many; f++)
            {
                var (at, turn) = Lay(pose, act == "standing still" && o.act == "carrying on a yoke" ? "resting under a yoke" : act, f * seconds / many, o);
                seated = PersonShape.SeatedShare(pose);
                Row(halves, pose, frame, at, turn);
            }
        }
        to.Part(name + "-bones", halves.ToArray());
        int triangles = Corners(to, name, mesh, shape, seated, o, frame);
        var second = clips.Count > 1 ? clips[1] : clips[0];
        heads.AddRange(new[] { Columns, halves.Count / (Columns * 8), Grain, o.starts, clips.Count, clips[0].from, clips[0].many, clips[0].seconds, second.from, second.many, second.seconds });
        Console.WriteLine($"{name}: {o.body} {o.act}, {triangles} triangles, {clips.Sum(c => c.many)} frames");
        return $"{{\"name\":\"{name}\",\"act\":\"{o.act}\",\"starts\":{N(o.starts)},\"grain\":{N(Grain)},\"wide\":{Columns},\"rows\":{halves.Count / (Columns * 8)},\"clips\":[{string.Join(",", clips.Select(c => $"[{c.from},{c.many},{N(c.seconds)}]"))}]}}";
    }

    static void Half(List<byte> to, params float[] v)
    {
        foreach (float x in v) to.AddRange(BitConverter.GetBytes(CrowdBake.Halved(x)));
    }

    static void Row(List<byte> to, PersonPose pose, PersonFrame frame, Vector3 at, Quaternion turn)
    {
        for (int b = 0; b < Bones; b++)
        {
            var q = pose.whole[b];
            var p = pose.at[b] - q * frame.joints[b];
            Half(to, q.x, q.y, q.z, q.w, p.x, p.y, p.z, 0f);
        }
        Half(to, turn.x, turn.y, turn.z, turn.w, at.x, at.y, at.z, 0f);
        var neck = pose.at[PersonBones.Neck];
        Half(to, neck.x, neck.y, neck.z, 0f);
    }

    float Seconds(string act) => act switch { "planting rice" => 3f, "carrying on a yoke" => acting.SecondsOf(PersonActs.Of("walking")), "on guard" or "fishing with a rod" or "standing still" => 6f, _ => acting.SecondsOf(PersonActs.Of(act)) };

    (Vector3, Quaternion) Lay(PersonPose p, string act, float t, CastleIsleFolk.One o)
    {
        string under = act switch { "planting rice" or "on guard" or "standing still" or "fishing with a rod" or "resting under a yoke" => "listening, standing", "carrying on a yoke" => "walking", _ => act };
        var a = PersonActs.Of(under);
        acting.Lay(p, a, t);
        float k = p.frame.share, breath = Mathf.Sin(t * 2f * Mathf.PI / 6f);
        if (act == "planting rice") return Plants(p, t, k);
        if (act == "standing still" && o.act == "carrying a basket") acting.Lay(p, a = PersonActs.Of(o.act), 0f);
        if (o.holds is "spear" or "staff")
        {
            var grip = p.at[PersonBones.UpperArm(1)] + new Vector3(0.12f, o.holds == "spear" ? -0.22f : -0.30f, 0.30f + 0.01f * breath) * k;
            p.Arm(1, grip, new Vector3(1f, -0.6f, -0.3f));
            p.Solve();
            return (new Vector3(p.PalmAt(1).x, 0f, p.PalmAt(1).z), PersonTurns.About(Vector3.right, 0.05f));
        }
        if (o.holds == "rod")
        {
            foreach (int s in new[] { 0, 1 }) p.Arm(s, p.at[PersonBones.Chest] + new Vector3(s == 0 ? -0.06f : 0.10f, -0.05f + 0.008f * breath, s == 0 ? 0.40f : 0.24f) * k, new Vector3(s == 0 ? -1f : 1f, -0.7f, -0.2f));
            p.Solve();
            return (p.PalmAt(1), PersonTurns.About(Vector3.right, -0.42f + 0.012f * breath));
        }
        if (o.holds == "yoke")
        {
            var on = p.at[PersonBones.UpperArm(1)] + new Vector3(-0.03f, 0.085f, 0f) * k;
            p.Arm(1, on + new Vector3(0.02f, 0.01f, 0.24f) * k, new Vector3(1f, -0.8f, 0.2f));
            p.Solve();
            return (on, PersonTurns.About(Vector3.right, 0.025f * Mathf.Sin(t * 11f)));
        }
        return a.thing == PersonThing.None ? (Vector3.zero, Quaternion.identity) : PersonThings.At(a.thing, p, a, false);
    }

    static (Vector3, Quaternion) Plants(PersonPose p, float t, float k)
    {
        Vector3 left = p.at[PersonBones.Foot(0)], right = p.at[PersonBones.Foot(1)];
        left += new Vector3(-0.09f, 0f, 0.05f) * k;
        right += new Vector3(0.09f, 0f, -0.06f) * k;
        float turn = t / 3f, dip = Mathf.Pow(0.5f - 0.5f * Mathf.Cos(turn * 2f * Mathf.PI), 1.6f), across = 0.13f * Mathf.Sin(turn * 2f * Mathf.PI);
        p.Turn(PersonBones.Hips, PersonTurns.About(Vector3.right, 0.72f + 0.05f * dip));
        p.Turn(PersonBones.Spine, PersonTurns.About(Vector3.right, 0.30f + 0.06f * dip));
        p.Turn(PersonBones.Chest, PersonTurns.About(Vector3.right, 0.26f));
        p.Turn(PersonBones.UpperChest, PersonTurns.About(Vector3.right, 0.16f));
        p.Turn(PersonBones.Neck, PersonTurns.About(Vector3.right, -0.30f));
        p.hips += new Vector3(0f, -0.09f, -0.24f) * k;
        p.Solve();
        p.Leg(0, left, new Vector3(-0.25f, 0f, 1f));
        p.Leg(1, right, new Vector3(0.25f, 0f, 1f));
        p.Solve();
        p.Arm(0, new Vector3(-0.17f, 0.52f, 0.46f) * k, new Vector3(-1f, 0.2f, -0.3f));
        p.Arm(1, Vector3.Lerp(new Vector3(0.02f, 0.55f, 0.44f), new Vector3(0.12f + across, 0.20f, 0.58f), dip) * k, new Vector3(1f, 0.4f, -0.2f));
        p.Solve();
        return (p.PalmAt(0), Quaternion.identity);
    }

    int Corners(Packed to, string name, CrowdMesh m, PersonShape shape, float seated, CastleIsleFolk.One o, PersonFrame frame)
    {
        var painted = rows.Squares(rows.Model(o.body), shape);
        var v = new List<byte>();
        var tris = new List<int>();
        int Put(Vector3 p, Vector3 n, int first, int second, float share, Color c)
        {
            foreach (float x in new[] { p.x, p.y, p.z, 0f }) v.AddRange(BitConverter.GetBytes((short)Mathf.Clamp(Mathf.RoundToInt(x * Grain), -32767, 32767)));
            foreach (float x in new[] { n.x, n.y, n.z, 0f }) v.Add((byte)(sbyte)Mathf.RoundToInt(Mathf.Clamp(x, -1f, 1f) * 127f));
            v.AddRange(new[] { (byte)first, (byte)second, (byte)Mathf.RoundToInt(share * 255f), (byte)0 });
            foreach (float x in new[] { c.r, c.g, c.b, 1f }) v.Add((byte)Mathf.RoundToInt(Mathf.Clamp01(x) * 255f));
            return v.Count / 20 - 1;
        }
        for (int i = 0; i < m.Vertices; i++)
        {
            Color32 c32 = painted[m.squares[i]];
            var own = m.parts[i] switch { PersonPiece.Upper => o.upper, PersonPiece.Lower => o.lower, PersonPiece.Dye or PersonPiece.Band => o.hat == "band" ? CastleIsleFolk.White : o.lower, _ => new Color(c32.r / 255f, c32.g / 255f, c32.b / 255f, 1f) };
            Put(m.points[i] + m.seated[i] * seated, m.normals[i], m.first[i], m.second[i], m.share[i], own);
        }
        for (int i = 0; i < m.triangles.Length; i += 3)
            if (m.parts[m.triangles[i]] != PersonPiece.Hat && (o.hat == "band" || m.parts[m.triangles[i]] != PersonPiece.Band)) tris.AddRange(new[] { m.triangles[i], m.triangles[i + 1], m.triangles[i + 2] });
        void Add(HeldShape s, int bone, Vector3 off)
        {
            for (int i = 0; i < s.points.Count; i++) tris.Add(Put(s.points[i] + off, s.normals[i], bone, bone, 1f, new Color(s.colours[i].r / 255f, s.colours[i].g / 255f, s.colours[i].b / 255f, 1f)));
        }
        if (o.hat is "sedge" or "lacquer") Add(Hat(o.hat == "sedge"), PersonBones.Head, frame.joints[PersonBones.Head] + frame.markAt[(int)BodyMark.Crown]);
        var act = PersonActs.Has(o.act) ? PersonActs.Of(o.act) : null;
        if (Own(o.holds) is { } held) Add(held, Held, Vector3.zero);
        else if (act != null && act.thing != PersonThing.None) Add(PersonThings.Of(act.thing), Held, Vector3.zero);
        to.Part(name, v.ToArray());
        to.Part(name + "-tris", tris.SelectMany(BitConverter.GetBytes).ToArray(), $"\"many\":{tris.Count}");
        return tris.Count / 3;
    }

    static Color32 C(int hex) => new((byte)(hex >> 16), (byte)(hex >> 8 & 255), (byte)(hex & 255), 255);

    static HeldShape Hat(bool sedge)
    {
        Color32 straw = C(sedge ? 0xC2A768 : 0x26221F), under = C(sedge ? 0x8E7544 : 0x4A2A20);
        var s = new HeldShape();
        float wide = sedge ? 0.29f : 0.21f, high = sedge ? 0.155f : 0.12f, down = sedge ? -0.10f : -0.075f;
        s.Tube(new Vector3(0f, down, -0.01f), new Vector3(0f, down + high * 0.62f, -0.01f), wide, wide * 0.42f, 14, straw, false, false);
        s.Tube(new Vector3(0f, down + high * 0.62f, -0.01f), new Vector3(0f, down + high, -0.01f), wide * 0.42f, 0.012f, 14, straw, false, true);
        s.Tube(new Vector3(0f, down + 0.002f, -0.01f), new Vector3(0f, down + high * 0.6f, -0.01f), wide * 0.995f, wide * 0.40f, 14, under, false, false, true);
        return s;
    }

    static HeldShape Own(string holds)
    {
        Color32 wood = C(0x5B4431), dark = C(0x33261E), iron = C(0xB9BEC2), water = C(0x53706E), pale = C(0xA98A5E), green = C(0x6E9A35), light = C(0x93B84C), red = C(0x9C2A1B);
        var s = new HeldShape();
        Vector3 Y(float y) => new(0f, y, 0f);
        switch (holds)
        {
            case "spear": return s.Tube(Y(0.02f), Y(2.25f), 0.017f, 0.015f, 7, dark).Tube(Y(2.02f), Y(2.10f), 0.034f, 0.02f, 8, red).Tube(Y(2.25f), Y(2.36f), 0.012f, 0.024f, 5, iron).Tube(Y(2.36f), Y(2.60f), 0.024f, 0.002f, 5, iron);
            case "staff": return s.Tube(Y(0.02f), Y(1.42f), 0.016f, 0.013f, 7, pale).Tube(Y(1.34f), Y(1.38f), 0.03f, 0.03f, 8, dark);
            case "rod": return s.Tube(new Vector3(0f, 0f, -0.35f), new Vector3(0f, 0f, 1.6f), 0.014f, 0.009f, 6, pale).Tube(new Vector3(0f, 0f, 1.6f), new Vector3(0f, -0.10f, 3.3f), 0.009f, 0.003f, 5, pale).Tube(new Vector3(0f, -0.10f, 3.3f), new Vector3(0f, -2.75f, 2.35f), 0.0025f, 0.0025f, 3, C(0xDDDDD5));
            case "seedlings":
                for (int k = 0; k < 9; k++)
                {
                    float a = k * 2.4f, o = 0.05f + 0.012f * (k % 4);
                    s.Tube(new Vector3(0f, -0.07f, 0f), new Vector3(Mathf.Cos(a) * o, 0.20f, Mathf.Sin(a) * o), 0.012f, 0.002f, 3, k % 2 == 0 ? green : light);
                }
                return s;
            case "yoke":
                s.Tube(new Vector3(0f, 0.03f, -0.82f), new Vector3(0f, 0.03f, 0.82f), 0.02f, 0.02f, 7, pale);
                foreach (float z in new[] { -0.76f, 0.76f })
                {
                    foreach (float x in new[] { -0.13f, 0.13f }) s.Tube(new Vector3(0f, 0.03f, z), new Vector3(x, -0.60f, z), 0.005f, 0.005f, 3, C(0xB49A63));
                    s.Tube(new Vector3(0f, -0.92f, z), new Vector3(0f, -0.58f, z), 0.125f, 0.155f, 12, wood, true, false).Tube(new Vector3(0f, -0.66f, z), new Vector3(0f, -0.655f, z), 0.14f, 0.14f, 12, water).Tube(new Vector3(0f, -0.74f, z), new Vector3(0f, -0.70f, z), 0.148f, 0.151f, 12, dark, false, false);
                }
                return s;
            default: return null;
        }
    }
}
