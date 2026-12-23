using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What somebody left on the strange islands of the walk page, one thing each worth finding that nothing points at, and the raft one came ashore on: a pair of scorched sandals set side by side where the hot ground ends, with their toes to the sea; a door no taller than a hand in the foot of a stalk, its lamp lit after dusk; a boat of bark with a leaf for a sail, come down the stream from somebody's hands.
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

    static KitRecipe Door() => Made("a very small door", r =>
    {
        Box(r, CityLooks.OldLog, new Vector3(0f, 0.11f, 0f), new Vector3(0.15f, 0.22f, 0.09f));
        for (int k = 0; k < 4; k++) Box(r, k % 2 == 0 ? CityLooks.Madder : CityLooks.TanSail, new Vector3(-0.0435f + 0.029f * k, 0.1f, 0.05f), new Vector3(0.027f, 0.17f - 0.012f * Mathf.Abs(k - 1.5f), 0.012f));
        for (int k = 0; k <= 6; k++)
        {
            float a = Mathf.PI * k / 6f;
            Box(r, CityLooks.Log, new Vector3(Mathf.Cos(a) * 0.072f, 0.175f + Mathf.Sin(a) * 0.05f, 0.052f), new Vector3(0.034f, 0.022f, 0.02f), Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg + 90f));
        }
        foreach (float s in new[] { -1f, 1f }) Box(r, CityLooks.Log, new Vector3(s * 0.073f, 0.09f, 0.052f), new Vector3(0.018f, 0.18f, 0.02f));
        Box(r, CityLooks.Rubble, new Vector3(0f, 0.004f, 0.1f), new Vector3(0.15f, 0.022f, 0.09f));
        Box(r, CityLooks.Rubble, new Vector3(0.02f, -0.014f, 0.18f), new Vector3(0.12f, 0.02f, 0.07f));
        Box(r, CityLooks.OiledLamp, new Vector3(0.032f, 0.1f, 0.062f), new Vector3(0.01f, 0.01f, 0.012f));
        Box(r, CityLooks.OiledLamp, new Vector3(0.12f, 0.15f, 0.075f), new Vector3(0.024f, 0.036f, 0.024f));
        Box(r, CityLooks.Tarred, new Vector3(0.12f, 0.174f, 0.075f), new Vector3(0.036f, 0.01f, 0.036f));
        Box(r, CityLooks.Tarred, new Vector3(0.1f, 0.182f, 0.06f), new Vector3(0.05f, 0.008f, 0.01f));
        foreach (float s in new[] { -1f, 1f }) Box(r, CityLooks.Tarred, new Vector3(-0.09f + s * 0.011f, 0.026f, 0.105f), new Vector3(0.016f, 0.026f, 0.034f));
    });

    static KitRecipe SmallBoat() => Made("a boat of bark", r =>
    {
        for (int k = -3; k <= 3; k++)
        {
            float wide = 0.085f * Mathf.Sqrt(1f - k * k / 12.5f);
            Box(r, CityLooks.OldLog, new Vector3(0f, 0.012f, k * 0.045f), new Vector3(wide * 1.5f, 0.016f, 0.05f));
            foreach (float s in new[] { -1f, 1f }) Box(r, CityLooks.OldLog, new Vector3(s * wide, 0.04f, k * 0.045f), new Vector3(0.014f, 0.055f, 0.052f), Quaternion.Euler(0f, 0f, -s * 24f));
        }
        Box(r, CityLooks.Pole, new Vector3(0f, 0.13f, 0.03f), new Vector3(0.009f, 0.24f, 0.009f));
        for (int k = 0; k < 6; k++) Box(r, CityLooks.Leafage, new Vector3(0f, 0.075f + 0.032f * k, 0.03f - 0.012f * Mathf.Sin(k * 0.6f)), new Vector3(0.15f * Mathf.Sin((k + 0.8f) / 6.4f * Mathf.PI), 0.034f, 0.006f), Quaternion.Euler(10f - 5f * k, 8f, 0f));
        Box(r, CityLooks.Madder, new Vector3(0f, 0.035f, -0.07f), new Vector3(0.03f, 0.022f, 0.03f), null, SolidShape.Dome);
    });

    static IEnumerable<Part> IsleThings(string key, ITestGround ground)
    {
        foreach (var t in things)
        {
            var recipe = t.what switch { "raft" => Raft(), "sandals" => Sandals(), "door" => Door(), "small boat" => SmallBoat(), _ => throw new ArgumentException(t.what) };
            yield return Stood(ground, recipe, t.x, t.z, t.turn, t.what, t.over, t.what is not ("door" or "small boat"));
        }
    }

    static (string what, float x, float z, float turn, float over)[] things = Array.Empty<(string, float, float, float, float)>();
}
