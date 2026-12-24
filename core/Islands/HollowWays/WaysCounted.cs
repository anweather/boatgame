using System;
using System.Linq;
using UnityEngine;

// What the kept ways cost as the game draws them (WaysLaid's distances): in all, their memory, and from an eye.
public static class WaysCounted
{
    public const int RockCorner = 40, WaterBytes = 44;

    public static string Whole(WaysKept k)
    {
        long near = k.rock.Sum(p => p.near.tris.Length / 3L), far = k.rock.Sum(p => p.far.tris.Length / 3L), bed = k.rock.Sum(p => p.bed.tris.Length / 3L), water = k.water.Sum(w => w.tris.Length / 3L), things = k.cells.Sum(c => c.town.near.Concat(c.town.rooms).Sum(l => (long)l.shape.Triangles));
        long card = k.rock.Sum(p => (p.near.at.Length + p.far.at.Length) * (long)RockCorner + (p.near.tris.Length + p.far.tris.Length) * 2L) + k.water.Sum(w => w.corners.Length * (long)WaterBytes + w.tris.Length * 2L) + 3L * CavePatterns.Size * CavePatterns.Size * 4 * 4 / 3 + k.box.Count * 12L, solid = k.rock.Sum(p => (p.near.at.Length + p.bed.at.Length) * 12L + (p.near.tris.Length + p.bed.tris.Length) * 2L);
        return FormattableString.Invariant($"thousands of triangles: rock {near / 1000}, from far {far / 1000}, under black water {bed / 1000}, water {water / 1000}, things {things / 1000}; {card / 1e6:0} MB on the graphics card, {solid / 1e6:0} MB of what is stood on");
    }

    public static (long triangles, int draws, bool city) From(WaysKept k, Vector3 eye, Vector3 look, float high)
    {
        var shown = new bool[k.rock.Count];
        bool city = k.seen.From(eye, shown);
        var turn = Quaternion.LookRotation(look);
        long triangles = 0;
        int draws = 0;
        void Draw(int many)
        {
            if (many == 0) return;
            triangles += many / 3;
            draws++;
        }
        for (int i = 0; i < shown.Length; i++)
        {
            var p = k.rock[i];
            if (shown[i] && WaysPlace.Mirror(p.foot, p.size) is { } about && HollowCounted.InSight(new Vector3(p.foot.x, 2f * about - p.foot.y, p.foot.z), p.size * 0.87f, eye, turn, high, 16f / 9f)) Draw((p.far.Empty ? p.near : p.far).tris.Length);
            if (shown[i] && HollowCounted.InSight(p.foot, p.size * 0.87f, eye, turn, high, 16f / 9f)) Draw(((p.foot - eye).magnitude < WaysPlace.NearTo + p.size ? p.near : p.far).tris.Length);
        }
        foreach (var w in k.water) if ((w.foot - eye).magnitude < WaysPlace.WaterTo && HollowCounted.InSight(w.foot, 12f, eye, turn, high, 16f / 9f)) Draw(w.tris.Length);
        foreach (var c in k.cells) if ((c.town.foot - eye).magnitude < WaysPlace.ThingsTo && HollowCounted.InSight(c.town.foot, 26f, eye, turn, high, 16f / 9f)) foreach (var l in c.town.near.Concat(c.town.rooms)) Draw(l.shape.triangles.Count);
        return (triangles, draws, city);
    }
}
