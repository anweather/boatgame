// Every doorway's leaf is reached from in front of its doorway without passing through its own building's walls (#1424: a rib house's wall stood between its doorstep and its leaf).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DoorReachedTests
{
    const float Eye = 1.6f;

    static bool Crosses(Vector3 a, Vector3 b, Vector3 lo, Vector3 hi)
    {
        float t0 = 0f, t1 = 1f;
        var d = b - a;
        for (int k = 0; k < 3; k++)
        {
            if (Mathf.Abs(d[k]) < 1e-6f)
            {
                if (a[k] <= lo[k] || a[k] >= hi[k]) return false;
                continue;
            }
            float u = (lo[k] - a[k]) / d[k], v = (hi[k] - a[k]) / d[k];
            if (u > v) (u, v) = (v, u);
            t0 = Mathf.Max(t0, u);
            t1 = Mathf.Min(t1, v);
            if (t0 >= t1) return false;
        }
        return true;
    }

    static IEnumerable<string> Blocked(KitCity city, KitType t, float frontage, float depth, int seed, int variant)
    {
        var r = KitBuildings.Make(city.id, t.name, frontage, depth, seed, variant);
        if (r == null || r.Doorways == 0) yield break;
        var c = new CityIndoors(new List<CityIndoors.Kit> { new(r, Vector3.zero, Quaternion.identity, false, null) }, null, false);
        var walls = KitShell.Of(r).Where(b => !b.floor).ToList();
        foreach (var d in c.doorways)
        {
            foreach (var l in d.leaves)
            {
                var leaf = l.hinge + new Vector3(l.side * l.wide * 0.5f, l.high * 0.5f, 0f);
                foreach (float back in new[] { 0.6f, 1f })
                {
                    var eye = new Vector3(leaf.x, l.hinge.y + Eye, Mathf.Min(d.face, l.hinge.z) - back);
                    foreach (var w in walls)
                        if (Crosses(eye, leaf, w.lo, w.hi)) { yield return $"{t.name} {frontage:0.0}x{depth:0.0} seed {seed} variant {variant}: doorway {d.of}, its leaf at {leaf}, seen from {back} m before it, behind a wall {w.lo}..{w.hi}"; goto next; }
                }
            }
            next:;
        }
    }

    [Test]
    public void EveryBoneDoorwaysLeafIsReachedFromBeforeIt()
    {
        var found = new List<string>();
        foreach (var t in BoneKit.City.types)
            foreach (float grow in new[] { 0.8f, 1f, 1.25f, 1.5f })
                for (int seed = 1; seed <= 24; seed++)
                    foreach (int v in KitBuildings.Variants(seed, 4))
                        found.AddRange(Blocked(BoneKit.City, t, t.frontage * grow, t.depth * grow, seed, v));
        Assert.That(found, Is.Empty, string.Join("\n", found.Take(12)) + $"\n({found.Count} in all)");
    }
}
