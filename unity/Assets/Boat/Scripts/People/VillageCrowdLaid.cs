using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The crowd of a village, of the castle or of a ship put into as few draws as it needs (#607), all sums of VillageCrowd: every build and each of its lighter figures in one mesh (CrowdTogether people) and one picture of colours, a build's rows after another's (first), and what they hold and sit on in one more (HeldTogether things). A build is drawn once it has been handed over (Ready); whose near body is drawn whole lends it a shade here.
public sealed class VillageCrowdLaid
{
    const int Whole = 0, Light = 1;

    public const string WholeFlag = "-people-shade-whole";
    static readonly bool AllWhole = CommandLine.Has(WholeFlag);

    sealed class Build
    {
        public CrowdBake bake;
        public CrowdShape[] shapes;
        public int[] figures;
        public int page;
    }

    readonly Dictionary<string, Build> builds = new();
    readonly List<LivePerson> people;
    readonly float[] rowOf, wetOf;
    readonly System.Func<bool> mayShape;
    readonly HashSet<int> lessens = new();
    readonly Dictionary<PersonThing, int> held = new();
    CrowdSight sight;
    int stool = -1;

    public readonly CrowdTogether crowd = new();
    public readonly HeldTogether things = new();
    public readonly int wide, high, moments;
    public readonly Color32[] colours;
    public readonly string[] names;

    public VillageCrowdLaid(IReadOnlyDictionary<string, CrowdPacked> packed, IReadOnlyDictionary<string, CrowdBake> bakes, List<LivePerson> people, bool wet, System.Func<bool> mayShape = null)
    {
        (this.people, this.mayShape) = (people, mayShape ?? (() => true));
        names = packed.Keys.ToArray();
        wide = packed.Values.Max(p => p.wide);
        high = packed.Values.Sum(p => p.high);
        moments = names.Max(n => bakes[n].rows);
        colours = new Color32[wide * high];
        (rowOf, wetOf) = (new float[people.Count], new float[people.Count]);
        int first = 0;
        for (int k = 0; k < names.Length; k++)
        {
            var p = packed[names[k]];
            builds[names[k]] = new Build { bake = bakes[names[k]], shapes = p.Shapes(wide), page = k };
            for (int row = 0; row < p.high; row++) System.Array.Copy(p.colours, row * p.wide, colours, (first + row) * wide, p.wide);
            for (int w = 0; w < p.wearers.Length; w++) (rowOf[p.wearers[w]], wetOf[p.wearers[w]]) = (first + w + 0.5f, wet ? p.wearers.Length : 0f);
            first += p.high;
        }
    }

    public CrowdBake BakeOf(string build) => builds[build].bake;

    public void Ready(string build)
    {
        var b = builds[build];
        b.figures = b.shapes.Select(crowd.Add).ToArray();
        b.shapes = null;
    }

    public void Begin(Vector3 eye, CrowdSight sight)
    {
        this.sight = sight;
        crowd.Begin();
        things.Begin(eye);
    }

    public void End()
    {
        crowd.End(sight);
        things.End();
    }

    bool Less(int i, Build b, float metres)
    {
        if (b.figures.Length == 1 || metres < CityFolk.MiddleTo * (lessens.Contains(i) ? 1f - CityFolk.Slack : 1f + CityFolk.Slack))
        {
            lessens.Remove(i);
            return false;
        }
        lessens.Add(i);
        return true;
    }

    public void Person(int i, in LiveNow n, bool hat, bool shades, float metres)
    {
        var b = builds[people[i].row.model];
        if (b.figures == null) return;
        if (metres > CrowdCost.Baked && b.figures.Length > 2) Put(b, i, n, hat, 2, true, false);
        else
        {
            bool less = Less(i, b, metres);
            Put(b, i, n, hat, less ? 1 : 0, true, shades, !less && !AllWhole && metres >= CrowdCost.Near ? Light : Whole);
        }
    }

    public void Shadow(int i, in LiveNow n, bool hat)
    {
        var b = builds[people[i].row.model];
        if (b.figures != null) Put(b, i, n, hat, 0, false, true);
    }

    public bool Afar(int i, in LiveNow n)
    {
        var b = builds[people[i].row.model];
        if (b.figures is not { Length: > 2 }) return false;
        Put(b, i, n, true, 2, true, false);
        return true;
    }

    void Put(Build b, int i, in LiveNow n, bool hat, int figure, bool seen, bool shades, int thrown = Whole)
    {
        bool pictured = seen && sight.Pictures(n.at, 1f);
        int shade = shades ? sight.Shades(n.at, 1f) : 0;
        if (!pictured && shade == 0) return;
        var one = CrowdDrawn.Of(b.bake, n, Vector3.up * people[i].frame.EyeHeight, hat);
        var row = CrowdRow.Of(one, n, 1f, (rowOf[i] + (n.wet ? wetOf[i] : 0f)) / high, 0, b.page, b.bake.frame.joints[PersonBones.Neck]);
        int slot = crowd.Stand(b.figures[figure], row);
        if (pictured) crowd.Show(slot, CrowdSet.Picture, row);
        if (shade != 0) crowd.Shade(slot, shade, row, thrown);
    }

    int? ShapeOf(PersonThing t, PersonPose pose)
    {
        if (held.TryGetValue(t, out int shape)) return shape;
        if (!mayShape()) return null;
        return held[t] = things.Add(t == PersonThing.Net && pose != null ? PersonThings.NetOver(pose) : PersonThings.Of(t));
    }

    public void Things(in LiveNow n, PersonPose pose)
    {
        if (n.share < 0.5f && !n.KeepsHold || !sight.Pictures(n.at, 1f)) return;
        for (int k = 0; k < 2; k++)
        {
            var t = k == 1 ? n.act.other : n.act.thing;
            if (t == PersonThing.None || ShapeOf(t, pose) is not { } shape) continue;
            if (t == PersonThing.Net)
            {
                things.Put(shape, n.at, n.Turned, 1f, true, false);
                continue;
            }
            var (at, turn) = PersonThings.At(t, pose, n.act, k == 1);
            things.Put(shape, n.at + n.Turned * at, n.Turned * turn, pose.frame.share, true, false);
        }
    }

    public void Lies(PersonThing t, Vector3 at, Quaternion turn, float size)
    {
        if (ShapeOf(t, null) is { } shape && sight.Pictures(at, Mathf.Max(1f, things.Round(shape) * size))) things.Put(shape, at, turn, size, true, false);
    }

    public void Stool(LivePost post)
    {
        if (stool < 0 && !mayShape()) return;
        if (stool < 0) stool = things.Add(PersonThings.StoolOf(post.seat));
        if (sight.Pictures(post.at, 1f)) things.Put(stool, post.at, Quaternion.identity, 1f, true, false);
    }
}
