using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

// The hollow's own clothes in play (-hollow, docs/design/cities/hollow/people.md): its twelve people as the cities' figures have them (People/Cities: dark layered cloth, caps, the stiff pale collar, the lamp on the shoulder), carried in the city's kept file with the few moves they need, and laid on whoever stands, sits, works or walks there (MadePlace.body) at the act they were given. A person's number says which of the twelve they are and what they do (Number); TownFolkMade's walkers keep the first of the two alone.
public sealed class HollowWardrobe
{
    public const string City = "hollow";
    public const int Twelve = 12, SeatsAt = 42;
    const float Seat = SeatsAt / 100f;

    public static readonly string[] Acts =
    {
        "hands in the lap, on a seat", "talking, on a seat", "a cup in the hand, on a seat", "eating, on a seat", "hands on the knees, on a seat", "listening, standing", "talking, standing", "a cup in the hand, standing", "hands on the hips, standing",
        "hands in the lap, on the ground", "talking, on the ground", "arms round the knees, knees up", "mending a net", "twisting cord, on a seat", "whittling, on a seat", "weaving", "filling a gourd, on the heels", "digging, on the heels", "stirring a pot", "hammering",
        "packing a basket, standing", "paying out a rope, standing", "hauling", "shading the eyes, standing", "hushing, standing", "chin in hand, on a seat", "playing with a canoe, on the ground",
    };

    public const string Walks = "walking", Carries = "carrying a basket", Stands = "listening, standing", Rests = "hands in the lap, on a seat", Lies = "hands in the lap, on the ground";

    enum Trade { Keeper, LakeHand, Cress, Child, Cutter, Mushroom, Elder, Smith, LakeWoman, SmallChild, OldKeeper, OldMan }

    static readonly int[] Grown = { 1, 4, 5, 7, 8, 1, 4, 5 }, Young = { 3, 9 }, Old = { 6, 11, 10 };

    readonly byte[] kept;
    readonly string[] builds;
    readonly Dictionary<string, PersonShape> shapes = new();
    readonly Dictionary<string, PersonFrame> frames;
    readonly PersonMoves moves = new();
    readonly PersonRow[] people;
    readonly Color32[][] colours;

    public readonly MadePlace place;

    public byte[] Kept => kept;

    public static int Number(int who, string act, int own) => who + Twelve * (Array.IndexOf(Acts, act) + Acts.Length * own);

    public static int Own(int number) => number / Twelve / Acts.Length;

    public static int OfAge(int number, bool young, bool old) => (young ? Young : old ? Old : Grown) is var of ? of[(int)((uint)(number * 7919) % (uint)of.Length)] : 0;

    public static int Of(string does) => (int)(does switch
    {
        "gathers" => Trade.Cress,
        "fishes" or "hauls" or "pumps" => Trade.LakeHand,
        "hammers" => Trade.Smith,
        "cuts" => Trade.Cutter,
        "stirs" or "cooks" => Trade.Mushroom,
        "teaches" => Trade.Keeper,
        _ => (Trade)(-1),
    });

    public static HollowWardrobe From(string folder)
    {
        using var all = new MemoryStream();
        using (var w = new BinaryWriter(all, Encoding.UTF8, true))
        {
            var lines = File.ReadAllLines(Path.Combine(folder, "Cities", "people.txt"));
            w.Write(string.Join("\n", lines.Where((l, i) => i == 0 || l.Split('\t')[1].StartsWith(City))));
            w.Write(Bodies(File.ReadAllLines(Path.Combine(folder, "Cities", "bodies.txt"))));
            var acts = Acts.Append(Walks).Append(Carries).Select(PersonActs.Of);
            Files(w, Directory.GetFiles(Path.Combine(folder, "Cities"), City + "-*.bytes"));
            Files(w, acts.Select(a => a.move).Where(m => m != null).Append("Stand").Append("Hark").Distinct().Select(m => Path.Combine(folder, "Moves", m + ".bytes")));
        }
        return new HollowWardrobe(all.ToArray());
    }

    static string Bodies(string[] lines)
    {
        var own = new List<string>();
        bool ours = false;
        foreach (string l in lines)
        {
            if (l.StartsWith("body ")) ours = l.StartsWith("body " + City + "-");
            if (ours) own.Add(l);
        }
        return string.Join("\n", own);
    }

    static void Files(BinaryWriter w, IEnumerable<string> files)
    {
        var all = files.OrderBy(f => f, StringComparer.Ordinal).ToArray();
        w.Write(all.Length);
        foreach (string f in all)
        {
            byte[] bytes = File.ReadAllBytes(f);
            w.Write(Path.GetFileNameWithoutExtension(f));
            w.Write(bytes.Length);
            w.Write(bytes);
        }
    }

    public HollowWardrobe(byte[] kept)
    {
        this.kept = kept;
        using var r = new BinaryReader(new MemoryStream(kept), Encoding.UTF8);
        var rows = new PeopleRows(r.ReadString(), "");
        frames = PersonFrame.Read(r.ReadString());
        for (int n = r.ReadInt32(); n > 0; n--)
        {
            string name = r.ReadString();
            shapes[name] = new PersonShape(name, r.ReadBytes(r.ReadInt32()));
        }
        for (int n = r.ReadInt32(); n > 0; n--) moves.Add(r.ReadString(), r.ReadBytes(r.ReadInt32()));
        people = rows.All.ToArray();
        colours = people.Select(p => rows.Squares(p, shapes[p.model])).ToArray();
        place = new MadePlace(City, () => null, () => null) { dress = PersonDress.Tunic, body = Drawn, wears = Worn };
    }

    int Who(PlacePerson p)
    {
        int who = p.number % Twelve;
        return people[who].Age == PersonAge.Child != p.Young ? OfAge(p.number, p.Young, p.old) : who;
    }

    (string outfit, string act) Worn(PlacePerson p) => (people[Who(p)].model, p.number / Twelve % Acts.Length is var act && act >= 0 ? Acts[act] : null);

    PersonAct Doing(PlacePerson p, float step)
    {
        if (!float.IsNaN(step)) return PersonActs.Of(p.pose == PlacePose.Carry ? Carries : Walks);
        int act = p.number / Twelve % Acts.Length;
        return PersonActs.Of(act >= 0 ? Acts[act] : PlacePerson.Seated(p.pose) ? Rests : p.pose == PlacePose.Floor ? Lies : Stands);
    }

    void Drawn(PlacePerson p, PersonSkins into, float step)
    {
        int who = Who(p);
        var row = people[who];
        var shape = shapes[row.model];
        var pose = new PersonPose(frames[row.model]);
        var act = Doing(p, step);
        var acting = new PersonActing(moves);
        float seconds = acting.SecondsOf(act), size = row.height / pose.frame.height;
        acting.Lay(pose, act, float.IsNaN(step) ? seconds * (act.once ? 0.5f : p.number * 0.317f % 1f) : step / (2f * Mathf.PI) * seconds, Seat / size);
        var moved = (Vector3[])shape.points.Clone();
        shape.Moved(moved, PersonShape.Seated, PersonShape.SeatedShare(pose));
        var laid = shape.Laid(pose, moved);
        var normals = shape.CornerNormals(laid);
        var by = Quaternion.Euler(0f, p.turn, 0f);
        var foot = p.at + (act.Seated ? Vector3.down * Seat : Vector3.zero);
        var known = new Dictionary<(int, int, int), int>();
        for (int f = 0; f < shape.Triangles; f++)
        {
            var skin = into.Of(Named(colours[who][shape.squares[f]]), colours[who][shape.squares[f]]);
            for (int k = f * 3; k < f * 3 + 3; k++)
            {
                var key = (shape.corners[k], shape.planes[f], shape.squares[f]);
                if (!known.TryGetValue(key, out int at))
                {
                    known[key] = at = skin.vertices.Count;
                    skin.vertices.Add(foot + by * laid[shape.corners[k]] * size);
                    skin.normals.Add(by * normals[k]);
                }
                skin.triangles.Add(at);
            }
        }
        foreach (bool other in new[] { false, true }) Held(into, pose, act, other, foot, by, size);
    }

    static void Held(PersonSkins into, PersonPose pose, PersonAct act, bool other, Vector3 foot, Quaternion by, float size)
    {
        var thing = other ? act.other : act.thing;
        if (thing == PersonThing.None) return;
        var net = thing == PersonThing.Net;
        var (at, turn) = net ? (Vector3.zero, Quaternion.identity) : PersonThings.At(thing, pose, act, other);
        var held = net ? PersonThings.NetOver(pose) : PersonThings.Of(thing);
        float share = net ? 1f : pose.frame.share;
        for (int i = 0; i < held.points.Count; i++)
        {
            var skin = into.Of(Named(held.colours[i]), held.colours[i]);
            skin.triangles.Add(skin.vertices.Count);
            skin.vertices.Add(foot + by * (at + turn * held.points[i] * share) * size);
            skin.normals.Add(by * (turn * held.normals[i]));
        }
    }

    static string Named(Color32 c) => $"hollow {c.r:x2}{c.g:x2}{c.b:x2}";
}
