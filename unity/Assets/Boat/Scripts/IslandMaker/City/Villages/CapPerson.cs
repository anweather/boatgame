// A person of the town in the caps, a stand-in until the town has the game's own people (the kit bench's figure, tools/kit-bench/Meshes/Person.cs): a tunic, legs, arms, a head and hair or a cap for a hat, grown as the kit's soft skins are, standing, walking, carrying a jar on the head, sitting, bent to work or at play, a grown one or a child, each coloured by a number.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class CapPerson
{
    public static readonly Dictionary<string, Color> Colours = new()
    {
        ["skin 0"] = new(0.86f, 0.66f, 0.53f), ["skin 1"] = new(0.7f, 0.48f, 0.34f), ["skin 2"] = new(0.5f, 0.32f, 0.22f), ["skin 3"] = new(0.34f, 0.21f, 0.15f),
        ["cloth 0"] = new(0.47f, 0.25f, 0.53f), ["cloth 1"] = new(0.8f, 0.73f, 0.6f), ["cloth 2"] = new(0.62f, 0.27f, 0.2f), ["cloth 3"] = new(0.32f, 0.42f, 0.5f), ["cloth 4"] = new(0.78f, 0.56f, 0.24f), ["cloth 5"] = new(0.4f, 0.46f, 0.32f), ["cloth 6"] = new(0.6f, 0.45f, 0.62f),
        ["legs 0"] = new(0.3f, 0.23f, 0.2f), ["legs 1"] = new(0.42f, 0.36f, 0.3f), ["hair 0"] = new(0.13f, 0.09f, 0.08f), ["hair 1"] = new(0.36f, 0.2f, 0.11f), ["hair 2"] = new(0.62f, 0.58f, 0.54f),
        ["hat 0"] = new(0.62f, 0.25f, 0.19f), ["hat 1"] = new(0.72f, 0.6f, 0.44f), ["kit.capgill"] = new(0.5f, 0.44f, 0.4f), ["jar"] = new(0.62f, 0.56f, 0.5f), ["sash"] = new(0.86f, 0.78f, 0.6f),
    };

    static float U(int n, int salt) => CapGrowth.U(n, 5, salt);

    public static float Stride(CapFolk f)
    {
        float s = Tall(f);
        return (Robed(f) ? 0.6f : 1f) * f.pose switch { CapPose.Walk => 0.26f * s, CapPose.Carry => 0.2f * s, _ => 0f };
    }

    static float Tall(CapFolk f) => f.child ? 0.58f + 0.16f * U(f.number, 1) : 0.95f + 0.1f * U(f.number, 1);

    static bool Robed(CapFolk f) => U(f.number, 7) < 0.45f && f.pose != CapPose.Sit && f.pose != CapPose.Play;

    public static KitRecipe Of(CapFolk f, float step = float.NaN)
    {
        bool stepping = !float.IsNaN(step);
        var r = new KitRecipe("bench", "a person", BuildingRole.Street, true, 1f, 1f, f.number);
        var g = new Grown(r);
        int n = f.number;
        float s = Tall(f), wide = s * (f.child ? 1.12f : 0.95f + 0.2f * U(n, 2)), head = f.child ? 0.135f : 0.115f;
        string skin = $"skin {(int)(U(n, 3) * 3.99f)}", cloth = $"cloth {(int)(U(n, 4) * 6.99f)}", legs = $"legs {(int)(U(n, 5) * 1.99f)}", hair = $"hair {(int)(U(n, 6) * 2.99f)}";
        bool sits = f.pose == CapPose.Sit, bent = f.pose == CapPose.Work, robed = Robed(f);
        float hip = sits ? 0.1f * s : 0.86f * s, lean = bent ? 0.34f * s : f.pose == CapPose.Walk ? 0.05f * s : 0.01f, tall = hip + (bent ? 0.5f : 0.56f) * s;
        var hips = new Vector3(0f, hip, 0f);
        var chest = new Vector3(0f, tall, lean);
        float stride = (robed ? 0.42f : 1f) * f.pose switch { CapPose.Walk => 0.26f * s, CapPose.Carry => 0.16f * s, CapPose.Play => 0.2f * s, _ => 0.03f };
        if (stepping) stride = Stride(f);
        float Swung(float side) => stepping ? Mathf.Cos(step + (side > 0f ? 0f : Mathf.PI)) : side;
        float Raised(float side, float ahead)
        {
            if (!stepping) return ahead < 0f ? 0.06f * s : 0f;
            float turned = step + (side > 0f ? 0f : Mathf.PI);
            return (0.1f * Mathf.Max(0f, -Mathf.Sin(turned)) + 0.05f * Mathf.Max(0f, -Mathf.Cos(turned))) * s;
        }
        foreach (float side in new[] { -1f, 1f })
        {
            float x = side * 0.09f * wide, ahead = Swung(side) * stride;
            var knee = sits ? new Vector3(x * 1.2f, hip + 0.02f, 0.4f * s) : new Vector3(x, hip * 0.52f, ahead * 0.65f + (robed ? 0f : 0.05f) * s);
            var foot = sits ? new Vector3(x * 1.2f, hip - 0.4f * s, 0.42f * s) : new Vector3(x, 0.05f * s + Raised(side, ahead), ahead);
            if (!robed) g.Tube(new[] { hips + new Vector3(x, 0f, 0f), knee, foot }, t => (0.085f - 0.035f * t) * wide, 7, (_, _) => legs);
            g.Tube(new[] { foot - new Vector3(0f, 0.01f, 0.06f * s), foot + new Vector3(0f, -0.015f, 0.14f * s) }, _ => 0.05f * s, 6, (_, _) => legs);
        }
        float hem = sits ? hip - 0.03f * s : robed ? 0.2f * s : hip - 0.24f * s, flare = robed ? 0.24f : 0.2f;
        g.Tube(new[] { new Vector3(0f, hem, sits ? 0.12f * s : 0f), hips + Vector3.up * 0.06f * s, Vector3.Lerp(hips, chest, 0.7f), chest, chest + new Vector3(0f, 0.07f * s, 0.01f) }, t => (t < 0.3f ? Mathf.Lerp(flare, 0.15f, t / 0.3f)  : t > 0.9f ? 0.075f : 0.16f + 0.02f * Mathf.Sin(3f * t)) * wide, 12, (_, _) => cloth, (a, t) => (1f - (robed ? 0.06f : 0.24f) * Mathf.Abs(Mathf.Sin(a))) * (1f + (t < 0.2f ? 0.05f * CapGrowth.Wave(a, n, 3, 6) : 0f)));
        g.Tube(new[] { hips + Vector3.up * 0.09f * s, hips + Vector3.up * 0.14f * s }, _ => 0.176f * wide, 12, (_, _) => "sash", (a, _) => 1f - 0.22f * Mathf.Abs(Mathf.Sin(a)));
        var skull = chest + new Vector3(0f, 0.24f * s, 0.03f * s + (bent ? 0.06f * s : 0f));
        g.Tube(new[] { chest, skull }, _ => 0.05f * s, 7, (_, _) => skin);
        CapGrowth.Puffball(g, skull - Vector3.up * 0.02f, head, n, skin);
        g.Tube(new[] { skull + new Vector3(0f, -0.06f, 0f), skull + new Vector3(0f, -0.115f, 0.03f) }, t => head * (0.82f - 0.4f * t), 9, (_, _) => skin);
        bool hatted = f.pose != CapPose.Carry && U(n, 8) < (f.child ? 0.2f : 0.45f);
        if (hatted) CapGrowth.Cap(g, new CapForm { at = skull + new Vector3(0f, 0.035f, -0.01f), reach = 0.21f + 0.06f * U(n, 9), high = 0.12f + 0.05f * U(n, 10), inner = 0.05f, droop = 0.04f, number = n, sides = 14, rings = 4, skin = $"hat {n % 2}", crown = $"hat {n % 2}", rim = $"hat {n % 2}" });
        g.Sheet(12, 5, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 12f, up = Mathf.Lerp(Mathf.Sin(a) > 0.35f ? 0.55f : -0.5f, 1.5708f, j / 5f);
            return skull + new Vector3(Mathf.Cos(a) * Mathf.Cos(up), Mathf.Sin(up) * 0.95f, Mathf.Sin(a) * Mathf.Cos(up)) * (head * 1.1f) - Vector3.up * 0.01f;
        }, (_, _) => hair, true);
        if (!hatted && U(n, 11) < 0.4f) CapGrowth.Puffball(g, skull + new Vector3(0f, 0.07f, -head), 0.055f, n, hair);
        foreach (float side in new[] { -1f, 1f })
        {
            var shoulder = chest + new Vector3(side * 0.155f * wide, -0.01f, 0f);
            var hand = f.pose switch
            {
                CapPose.Carry when side > 0f => skull + new Vector3(0.12f, 0.2f, 0.02f),
                CapPose.Work => chest + new Vector3(side * 0.12f * s, -0.42f * s, 0.34f * s),
                CapPose.Sit => new Vector3(side * 0.12f * s, hip + 0.14f * s, 0.28f * s),
                CapPose.Play => shoulder + new Vector3(side * 0.34f * s, 0.24f * s, 0.05f),
                CapPose.Walk => shoulder + new Vector3(side * 0.05f, -0.46f * s, -Swung(side) * 0.18f * s),
                _ => U(n, 12) < 0.4f && side > 0f ? chest + new Vector3(0.2f * s, -0.12f * s, 0.32f * s) : shoulder + new Vector3(side * 0.06f, -0.48f * s, 0.04f),
            };
            var elbow = Vector3.Lerp(shoulder, hand, 0.5f) + new Vector3(side * 0.07f * s, f.pose == CapPose.Carry ? -0.05f : -0.02f, -0.06f * s);
            g.Tube(new[] { shoulder, elbow, Vector3.Lerp(elbow, hand, 0.55f) }, t => (0.062f - 0.014f * t) * wide, 7, (_, _) => cloth);
            g.Tube(new[] { Vector3.Lerp(elbow, hand, 0.45f), hand }, _ => 0.032f * wide, 6, (_, _) => skin);
            CapGrowth.Puffball(g, hand, 0.045f * s, n, skin);
        }
        if (f.pose == CapPose.Carry)
        {
            var on = skull + Vector3.up * head * 0.86f;
            float size = f.child ? 0.14f : 0.2f;
            g.Tube(new[] { on, on + Vector3.up * size * 0.9f, on + Vector3.up * size * 1.6f, on + Vector3.up * size * 1.9f }, t => size * (t > 0.92f ? 0.62f : 0.42f + 0.62f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.02f)), 0.8f)), 11, (_, _) => "jar");
        }
        return r;
    }
}
