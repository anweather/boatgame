using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The raft of the first crossing as the game makes her (RaftParts, RaftMade), told as faces with a colour each for the page to draw: what stands still on her, the steering oar with its tiller about its own pivot, and the yard about the mast. Her cloth is not here: the rules shape it as she sails.
public static class RaftTold
{
    static RaftParts.Raft Hull => RaftKeeps.Hull;

    static void Lighter(RaftSkins s, BuiltParts.Part p)
    {
        if (p.shape == BuiltParts.Shape.Torus) s.Turn(CityLooks.Rope, p.at, p.Right, p.Up, p.size.x - 2f * p.size.z, p.size.y - 2f * p.size.z, p.size.z, 9, 3);
        else if (p.shape == BuiltParts.Shape.Band) s.Turn(CityLooks.Rope, p.at, p.Right, p.Up, p.size.x * 1.12f, p.size.y * 1.12f, p.size.z, 8, 3);
        else s.Add(p);
    }

    static RaftSkins Still(RaftDressed d)
    {
        var s = RaftMade.Logs(d);
        var r = Hull;
        float half = r.beam * 0.5f, z = RaftKeeps.Design.mastForward;
        foreach (int side in new[] { -1, 1 })
        {
            foreach (var p in RaftParts.OarRest(r, side, half)) Lighter(s, p);
            var cleat = RaftKeeps.Cleat(side);
            s.Box(CityLooks.WornPlank, cleat, new Vector3(0.12f, 0.05f, 0.05f));
            var oar = new RaftSkins();
            foreach (var p in RaftParts.Oar(side, Mathf.Clamp(r.beam * 1.4f, 2f, 4.2f) * 0.8f)) oar.Add(p);
            s.Take(oar.Turned(Quaternion.Euler(0f, side * 78f, 0f) * Quaternion.Euler(0f, 0f, side * RaftParts.OarDrop), new Vector3(side * (half - 0.3f), 0.1f, -0.5f)));
        }
        foreach (var p in RaftParts.SteerRest(r)) Lighter(s, p);
        foreach (var p in RaftParts.Seat(new Vector3(0f, 0f, -0.45f))) Lighter(s, p);
        foreach (var p in RaftParts.MastPartner(r, z, RaftKeeps.MastWidth)) Lighter(s, p);
        float post = RaftSteps.PostZ;
        s.Rod(CityLooks.Pole, new Vector3(0f, -0.08f, post), new Vector3(0f, 0.43f, post), 0.09f, 8);
        for (int k = 0; k < 4; k++) s.Turn(CityLooks.Rope, new Vector3(0f, 0.03f + (k % 2) * 0.03f, post), Vector3.right, Vector3.forward, 0.2f + 0.06f * (k / 2), 0.2f + 0.06f * (k / 2), 0.032f, 10, 4);
        s.Add(CityLooks.Damp, BuiltParts.Shape.Cask, new Vector3(0.35f, 0.1f, 1.65f), new Vector3(0.3f, 0.24f, 0.3f), Quaternion.Euler(0f, 90f, 0f));
        return s;
    }

    static RaftSkins Helm(RaftDressed d)
    {
        var helm = new RaftSkins();
        foreach (var p in RaftParts.Tiller(0.9f * 0.7f)) Lighter(helm, p);
        const float loom = 1.5f, blade = RaftParts.SteerBladeLong;
        foreach (var p in RaftParts.SteeringOar(loom, Mathf.Asin(0.27f / (loom - blade * 0.5f)) * Mathf.Rad2Deg)) helm.Add(p);
        return helm;
    }

    static RaftSkins Mast()
    {
        var s = new RaftSkins();
        float high = RaftKeeps.SailFoot + RaftKeeps.Tall;
        s.Rod(CityLooks.Pole, new Vector3(0f, -0.2f, 0f), new Vector3(0f, high + 0.4f, 0f), RaftKeeps.MastWidth, 8);
        s.Rope(CityLooks.Rope, 0.016f, 3, new Vector3(0.1f, 0.05f, 0f), new Vector3(0.07f, high, 0f));
        return s;
    }

    static RaftSkins Yard()
    {
        var s = new RaftSkins();
        float yard = RaftKeeps.Wide * 0.54f, high = RaftKeeps.SailFoot + RaftKeeps.Tall, ahead = RaftKeeps.MastWidth * 0.5f + RaftKeeps.YardRound * 0.5f;
        s.Rod(CityLooks.Pole, new Vector3(ahead, high, -yard), new Vector3(ahead, high, yard), RaftKeeps.YardRound, 7);
        s.Lashed(CityLooks.Rope, new Vector3(ahead * 0.5f, high, 0f), Vector3.up, 0.12f, 3, 0.02f);
        return s;
    }

    public static object Faces(RaftSkins s, List<float[]> looks, Dictionary<string, int> by)
    {
        using var at = new MemoryStream();
        using var w = new BinaryWriter(at);
        int corners = 0;
        foreach (var (look, p) in s.skins)
        {
            if (!by.TryGetValue(look, out int k))
            {
                by[look] = k = looks.Count;
                var c = KitMesh.ColourOf(look).linear;
                looks.Add(new[] { c.r, c.g, c.b });
            }
            bool both = RaftSkins.SeenFromBothSides.Contains(look) && look != CityLooks.OldLog;
            for (int turn = 0; turn < (both ? 2 : 1); turn++)
                for (int t = 0; t + 2 < p.triangles.Count; t += 3)
                    for (int c = 0; c < 3; c++)
                    {
                        int i = p.triangles[t + (turn == 0 ? c : 2 - c)];
                        var v = p.vertices[i];
                        var n = turn == 0 ? p.normals[i] : -p.normals[i];
                        w.Write((short)Mathf.RoundToInt(v.x * 4000f));
                        w.Write((short)Mathf.RoundToInt(v.y * 4000f));
                        w.Write((short)Mathf.RoundToInt(v.z * 4000f));
                        w.Write((short)k);
                        w.Write((sbyte)Mathf.RoundToInt(n.x * 127f));
                        w.Write((sbyte)Mathf.RoundToInt(n.y * 127f));
                        w.Write((sbyte)Mathf.RoundToInt(n.z * 127f));
                        w.Write((sbyte)0);
                        corners++;
                    }
        }
        return new { corners, faces = Convert.ToBase64String(at.ToArray()) };
    }

    public static int Tell(string to)
    {
        PlanFacesFilled.Fill();
        var d = new RaftDressed();
        var looks = new List<float[]>();
        var by = new Dictionary<string, int>(StringComparer.Ordinal);
        object still = Faces(Still(d), looks, by), helm = Faces(Helm(d), looks, by), yard = Faces(Yard(), looks, by), pole = Faces(Mast(), looks, by);
        float[] Look(string look)
        {
            var c = KitMesh.ColourOf(look).linear;
            return new[] { c.r, c.g, c.b };
        }
        var r = Hull;
        var pivot = RaftParts.SteerPivot(r);
        File.WriteAllText(to, JsonSerializer.Serialize(new
        {
            scale = 4000, looks, still, helm, yard, pole,
            sail = Look(CityLooks.SailLook), rope = Look(CityLooks.Rope), pennant = Look(CityLooks.Cloth),
            pivot = new[] { pivot.x, pivot.y, pivot.z }, mast = new[] { 0f, 0f, RaftKeeps.Design.mastForward }, top = RaftKeeps.SailFoot + RaftKeeps.Tall + 0.4f,
            cleats = new[] { new[] { -0.6f, 0.02f, -1f }, new[] { 0.6f, 0.02f, -1f } }, half = new[] { r.beam * 0.5f, r.length * 0.5f },
            deck = Enumerable.Range(0, 25).Select(i => r.Top(Mathf.Lerp(-r.beam * 0.5f, r.beam * 0.5f, i / 24f), 0.05f)).ToArray(), across = SailShape.Across, up = SailShape.Up,
        }));
        Console.WriteLine($"{to}: {new FileInfo(to).Length} bytes, {looks.Count} looks");
        return 0;
    }
}
