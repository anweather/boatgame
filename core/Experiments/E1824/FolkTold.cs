using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// The castle town's people for its page (#1824): the chalk city's eight builds of the game's own people (Boat.People) in this town's wools (Resources/CastleFolk, the same files the game reads), whole with their faces close by, the crowd's figure farther off and a plain one past that; everything they are seen doing laid as rows of bones, and who stands where and until when. A corner is its place, way, colour's number, two bones, how much the first has it, whose hand's thing it is, and how it sits.
static class FolkTold
{
    const int Bones = CrowdMesh.Bones;

    static string Own => Path.Combine(Home, "../../Resources/CastleFolk");

    static string Home
    {
        get
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (!Directory.Exists(Path.Combine(d.FullName, "unity/Assets/Boat/People"))) d = d.Parent;
            return Path.Combine(d.FullName, "unity/Assets/Boat/People");
        }
    }

    static PersonThing[] Things(string act)
    {
        var a = PersonActs.Of(act);
        var all = new List<PersonThing> { a.thing, a.other };
        if (act == CastleFolk.Guarding) all.Add(PersonThing.Kettle);
        if (act == CastleFolk.Loosing) all.Add(PersonThing.Quiver);
        return all.Where(t => t != PersonThing.None).ToArray();
    }

    sealed class Mesh
    {
        public readonly List<(Vector3 at, Vector3 way, int square, int first, int second, float share, int thing, Vector3 seat)> corners = new();
        public readonly List<Color32> held = new();
        public PersonShape near, far;

        public bool Hat(int square) => square < near.painted.Count + far.painted.Count && (square < near.painted.Count ? near.painted[square] : far.painted[square - near.painted.Count]).part is PersonPiece.Hat or PersonPiece.Band;

        public int Square(Color32 c)
        {
            int k = held.IndexOf(c);
            if (k < 0) held.Add(c);
            return near.painted.Count + far.painted.Count + (k < 0 ? held.Count - 1 : k);
        }
    }

    static void Hold(Mesh mesh, PersonPose pose, int bone, int thing, HeldShape held, Func<Vector3, Vector3> at, Quaternion turn)
    {
        var back = Quaternion.Inverse(pose.whole[bone]);
        for (int v = 0; v < held.points.Count; v++)
            mesh.corners.Add((back * (at(held.points[v]) - pose.at[bone]) + pose.frame.joints[bone], (back * (turn * held.normals[v])).normalized, mesh.Square(held.colours[v]), bone, bone, 1f, thing, Vector3.zero));
    }

    static void Body(Mesh mesh, PersonShape shape, int from)
    {
        var crowd = new CrowdMesh(shape);
        foreach (int v in crowd.triangles) mesh.corners.Add((crowd.points[v], crowd.normals[v], crowd.squares[v] + from, crowd.first[v], crowd.second[v], crowd.share[v], 0, crowd.seated[v]));
    }

    static (Mesh mesh, int body, int things) Made(string model, PersonFrame frame, PersonActing acting, List<string> acts)
    {
        var mesh = new Mesh { near = new PersonShape(model, File.ReadAllBytes(Path.Combine(Own, "Near", model + ".bytes"))), far = new PersonShape(model, File.ReadAllBytes(Path.Combine(Own, "Far", model + ".bytes"))) };
        Body(mesh, mesh.near, 0);
        int body = mesh.corners.Count;
        var pose = new PersonPose(frame);
        foreach (var act in acts)
            foreach (var thing in Things(act))
            {
                int number = (int)thing;
                if (mesh.corners.Any(c => c.thing == number)) continue;
                var a = PersonActs.Of(act);
                acting.Lay(pose, a, act == CastleFolk.Loosing ? 0.55f * a.seconds : 0f);
                bool other = a.other == thing;
                var (at, turn) = PersonThings.At(thing, pose, a, other);
                int bone = thing switch { PersonThing.Jar or PersonThing.Kettle => PersonBones.Head, PersonThing.Quiver => PersonBones.Hips, PersonThing.FullBasket => PersonBones.UpperChest, _ => PersonBones.Hand(other ? 0 : 1) };
                Hold(mesh, pose, bone, number, thing == PersonThing.Net ? PersonThings.NetOver(pose) : PersonThings.Of(thing), p => at + turn * p * frame.share, turn);
            }
        int things = mesh.corners.Count;
        Body(mesh, mesh.far, mesh.near.painted.Count);
        return (mesh, body, things);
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

    public static IEnumerable<(string, byte[], object)> Parts(CastlePlan plan)
    {
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(Path.Combine(Home, "Moves"), "*.bytes").OrderBy(f => f, StringComparer.Ordinal)) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        var acting = new PersonActing(moves);
        var frames = PersonFrame.Read(File.ReadAllText(Path.Combine(Own, "bodies.txt")));
        var rows = new PeopleRows(File.ReadAllText(Path.Combine(Own, "people.txt")), "");
        var acts = plan.folk.Select(p => p.act).Distinct().OrderBy(a => a, StringComparer.Ordinal).ToList();
        var models = rows.Models.Select(r => r.model).ToList();
        var corners = new MemoryStream();
        var bones = new MemoryStream();
        BinaryWriter c = new(corners), b = new(bones);
        var figures = new List<object>();
        var meshes = new List<Mesh>();
        int row = 0, first = 0;
        foreach (string model in models)
        {
            var frame = frames[model];
            var (mesh, body, things) = Made(model, frame, acting, acts);
            meshes.Add(mesh);
            var plain = Plain(mesh.corners.GetRange(things, mesh.corners.Count - things));
            foreach (var v in mesh.corners.Concat(plain))
            {
                for (int k = 0; k < 3; k++) c.Write((short)Mathf.RoundToInt(v.at[k] * 8192f));
                c.Write((short)v.thing);
                for (int k = 0; k < 3; k++) c.Write((sbyte)Mathf.RoundToInt(Mathf.Clamp(v.way[k], -1f, 1f) * 127f));
                c.Write((byte)(v.square & 255));
                c.Write((byte)v.first);
                c.Write((byte)v.second);
                c.Write((byte)Mathf.RoundToInt(v.share * 255f));
                c.Write((byte)(mesh.Hat(v.square) ? 1 : 0));
                for (int k = 0; k < 3; k++) c.Write((sbyte)Mathf.Clamp(Mathf.RoundToInt(v.seat[k] * 400f), -127, 127));
                c.Write((byte)(v.square >> 8));
            }
            var done = new Dictionary<string, object>();
            var pose = new PersonPose(frame);
            foreach (var act in acts)
            {
                var a = PersonActs.Of(act);
                float seconds = acting.SecondsOf(a);
                int many = act == CastleFolk.Loosing ? 48 : Mathf.Clamp(Mathf.RoundToInt(seconds * (a.posture == Posture.Go || act is "hopping" or "hammering" ? 18f : 6f)), 8, 40);
                for (int n = 0; n < many; n++)
                {
                    acting.Lay(pose, a, n / (float)many * seconds);
                    float seat = PersonShape.SeatedShare(pose);
                    for (int j = 0; j < Bones; j++)
                    {
                        var q = pose.whole[j];
                        Vector3 at = pose.at[j] - q * frame.joints[j];
                        foreach (float v in new[] { q.x, q.y, q.z, q.w }) b.Write((short)Mathf.RoundToInt(Mathf.Clamp(v, -1f, 1f) * 32767f));
                        foreach (float v in new[] { at.x, at.y, at.z, j == 0 ? seat : 0f }) b.Write((short)Mathf.RoundToInt(Mathf.Clamp(v, -7.9f, 7.9f) * 4096f));
                    }
                }
                done[act] = new[] { row, many, seconds };
                row += many;
            }
            figures.Add(new { name = model, first, body, things, corners = mesh.corners.Count, plain = plain.Count, acts = done });
            Console.WriteLine($"{model}: {body / 3} triangles whole, {(mesh.corners.Count - things) / 3} in the crowd, {plain.Count / 3} from afar, {(things - body) / 3} in things, {mesh.near.painted.Count + mesh.far.painted.Count + mesh.held.Count} colours");
            first += mesh.corners.Count + plain.Count;
        }
        int widest = meshes.Max(m => m.near.painted.Count + m.far.painted.Count + m.held.Count);
        var paints = new byte[widest * rows.All.Count * 4];
        for (int r = 0; r < rows.All.Count; r++)
        {
            var mesh = meshes[models.IndexOf(rows.All[r].model)];
            var all = rows.Squares(rows.All[r], mesh.near).Concat(rows.Squares(rows.All[r], mesh.far)).Concat(mesh.held).ToArray();
            for (int k = 0; k < all.Length; k++) (paints[(r * widest + k) * 4], paints[(r * widest + k) * 4 + 1], paints[(r * widest + k) * 4 + 2], paints[(r * widest + k) * 4 + 3]) = (all[k].r, all[k].g, all[k].b, 255);
        }
        yield return ("folk", corners.ToArray(), new { figures, things = acts.ToDictionary(a => a, a => Things(a).Select(t => (int)t)), people = People(plan, rows, models) });
        yield return ("bones", bones.ToArray(), new { bones = Bones, rows = row });
        yield return ("paints", paints, new { wide = widest, deep = rows.All.Count });
    }

    static IEnumerable<object> People(CastlePlan plan, PeopleRows rows, List<string> models)
    {
        int n = 0;
        foreach (var p in plan.folk)
        {
            var (row, hat) = CastleCast.Row(rows, p, n++);
            var (from, to) = CastleCast.Hours(p, n);
            yield return new { at = new[] { R(p.at.x), R(p.at.y), R(p.high) }, turn = R(p.turn), figure = models.IndexOf(rows.All[row].model), variant = row, p.act, hat, from = R(from), to = R(to), phase = R(p.phase), pace = R(p.pace), route = p.route?.SelectMany(q => new[] { R(q.x), R(q.y) }) };
        }
    }

    static float R(float v) => Mathf.Round(v * 100f) / 100f;
}
