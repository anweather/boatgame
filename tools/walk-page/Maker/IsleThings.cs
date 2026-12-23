using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What somebody left on the strange islands of the walk page, one thing each worth finding that nothing points at, and the raft one came ashore on: a pair of scorched sandals set side by side where the hot ground ends, with their toes to the sea.
public static partial class Program
{
    static Part Stood(ITestGround ground, KitRecipe r, float x, float z, float turn, string name, float over = 0f, bool lies = true)
    {
        var m = new KitMesh();
        m.Add(r, Vector3.zero, Quaternion.identity, false);
        var up = lies ? new Vector3(ground.Height(x - 0.7f, z) - ground.Height(x + 0.7f, z), 1.4f, ground.Height(x, z - 0.7f) - ground.Height(x, z + 0.7f)).normalized : Vector3.up;
        return new Part { corner = new Vector3(x, ground.Height(x, z) + over, z), turn = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, turn, 0f), name = name, levels = Levels(SoupOf(m)) };
    }

    static KitRecipe Made(string type, Action<KitRecipe> fills)
    {
        var r = new KitRecipe("plain", type, BuildingRole.Street, true, 1f, 1f, 1);
        fills(r);
        return r;
    }

    static void Box(KitRecipe r, string look, Vector3 at, Vector3 size, Quaternion? turn = null, SolidShape shape = SolidShape.Box) => r.near.Add(new KitSolid(shape, look, -1, at, size, turn ?? Quaternion.identity, 0));

    static KitRecipe Sandals() => Made("a pair of sandals", r =>
    {
        foreach (float s in new[] { -1f, 1f })
        {
            var lean = Quaternion.Euler(0f, s * 5f, 0f);
            Box(r, CityLooks.OldLog, new Vector3(s * 0.075f, 0.012f, 0f), new Vector3(0.095f, 0.022f, 0.15f), lean);
            Box(r, CityLooks.OldLog, new Vector3(s * 0.07f, 0.012f, 0.1f), new Vector3(0.105f, 0.022f, 0.12f), lean);
            Box(r, CityLooks.Tarred, new Vector3(s * 0.075f, 0.002f, -0.09f), new Vector3(0.085f, 0.014f, 0.08f), lean);
            for (int k = 0; k < 2; k++) Box(r, CityLooks.TanSail, new Vector3(s * 0.073f, 0.045f, 0.03f + 0.08f * k), new Vector3(0.11f, 0.008f, 0.022f), lean * Quaternion.Euler(k == 0 ? -18f : 14f, 0f, 0f));
            foreach (float e in new[] { -1f, 1f }) for (int k = 0; k < 2; k++) Box(r, CityLooks.TanSail, new Vector3(s * 0.073f + e * 0.05f, 0.028f, 0.03f + 0.08f * k), new Vector3(0.008f, 0.036f, 0.022f), lean);
        }
    });

    static IEnumerable<Part> IsleThings(string key, ITestGround ground)
    {
        foreach (var t in things)
        {
            var recipe = t.what switch { "raft" => Raft(), "sandals" => Sandals(), _ => throw new ArgumentException(t.what) };
            yield return Stood(ground, recipe, t.x, t.z, t.turn, t.what, t.over);
        }
    }

    static (string what, float x, float z, float turn, float over)[] things = Array.Empty<(string, float, float, float, float)>();
}
