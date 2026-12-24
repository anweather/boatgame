using UnityEngine;

// The keepsakes the great cities give the ship made as a home (ShipMade.Keepsakes), each hung at its place: the flock's bells, the fire-glass lamp, the salt lamp, the whale's ribs, the giant's scale, the net of floats, the grown lamps, the white bird and the great knot.
public static class ShipMadeKeepsakes
{
    const string Beam = CityLooks.ShipBeam, Iron = CityLooks.Soot, Copper = CityLooks.Copper, Rope = CityLooks.Rope;

    public static void Hang(ShipWright w, string gift)
    {
        ShipKeepsake k = default;
        foreach (var o in ShipMade.Keepsakes) if (o.gift == gift) k = o;
        switch (gift)
        {
            case "bells": Bells(w, k.at); break;
            case "fireglass": FireGlass(w, k.at); break;
            case "saltlamp": SaltLamp(w, k.at); break;
            case "ribs": WhaleRibs(w, k.at); break;
            case "scale": Scale(w, k.at); break;
            case "floats": NetOfFloats(w, k.at); break;
            case "grownlamp": GrownLamps(w, k.at); break;
            case "bird": FeatherBird(w, k.at); break;
            case "knot": GreatKnot(w, k.at); break;
        }
    }

    static void Bells(ShipWright w, Vector3 at)
    {
        w.Rope(at + Vector3.left * 0.62f, at + Vector3.right * 0.62f, 0.13f, 0.03f, 6, CityLooks.Russet);
        for (int i = 0; i < 5; i++)
        {
            float t = (i + 0.5f) / 5f;
            ShipMadeThings.Bell(w, at + new Vector3(-0.62f + 1.24f * t, -0.52f * t * (1f - t) - 0.01f, 0f), 0.045f + 0.012f * (i % 2), Copper, 7);
        }
    }

    static void FireGlass(ShipWright w, Vector3 at)
    {
        w.Rope(new Vector3(at.x, ShipPlan.LowerDeckRoom.ceiling, at.z), at + Vector3.up * 0.14f, 0f, 0.016f, 1, Iron);
        w.g.Tube(new[] { at - Vector3.up * 0.12f, at - Vector3.up * 0.06f, at + Vector3.up * 0.05f, at + Vector3.up * 0.13f }, t => 0.115f * (t < 0.1f ? 0.4f : t < 0.8f ? 1f : 0.45f), 9, (_, _) => CityLooks.FireGlass);
        w.Net(at + new Vector3(-0.1f, 0.12f, -0.08f), at + new Vector3(0.1f, 0.12f, -0.08f), at + new Vector3(0.1f, -0.1f, -0.11f), at + new Vector3(-0.1f, -0.1f, -0.11f), 0f, 0.07f, Iron);
        w.r.Glow(SolidShape.Dome, CityLooks.FireGlass, at, Vector3.one * 0.45f, Quaternion.identity);
    }

    static void SaltLamp(ShipWright w, Vector3 at)
    {
        w.Box(Beam, at + Vector3.up * 0.02f, new Vector3(0.3f, 0.04f, 0.24f));
        w.g.Tube(new[] { at + Vector3.up * 0.04f, at + Vector3.up * 0.13f, at + new Vector3(0.02f, 0.26f, 0f), at + new Vector3(0.03f, 0.35f, 0.01f) }, t => 0.12f * (1f - 0.55f * t * t), 6, (_, _) => CityLooks.SaltLamp);
        w.r.Glow(SolidShape.Dome, CityLooks.SaltLamp, at + Vector3.up * 0.25f, Vector3.one * 0.5f, Quaternion.identity);
    }

    static void WhaleRibs(ShipWright w, Vector3 at)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            var path = new[] { at + new Vector3(s * 0.72f, 0f, 0.1f), at + new Vector3(s * 0.85f, 0.75f, 0.12f), at + new Vector3(s * 0.77f, 1.6f, 0.1f), at + new Vector3(s * 0.42f, 2.25f, 0.08f), at + new Vector3(s * -0.03f, 2.5f, 0.08f + 0.05f * s) };
            w.g.Tube(ShipMadeHull.Smooth(path, 12), t => 0.085f * (1f - 0.55f * t), 8, (_, _) => CityLooks.OldBone, (a, t) => 1f + 0.25f * Mathf.Cos(2f * a));
        }
        w.Band(at + new Vector3(0f, 2.48f, 0.08f), Vector3.right, 0.07f, 0.03f, 2);
    }

    static void Scale(ShipWright w, Vector3 at)
    {
        for (int i = 0; i < 3; i++)
        {
            float r = 0.62f - 0.17f * i;
            int band = i;
            w.g.Tube(new[] { at + Vector3.forward * (0.03f + 0.035f * i), at + Vector3.forward * (0.06f + 0.035f * i) }, _ => r, 18, (_, _) => band == 1 ? CityLooks.ScalePearl : CityLooks.ScaleGrey, (a, _) => (1f + 0.05f * Mathf.Cos(5f * a)) * (Mathf.Sin(a) < 0f ? 1f : 0.93f));
        }
    }

    static void NetOfFloats(ShipWright w, Vector3 at)
    {
        float z0 = at.z - 1.6f, z1 = at.z + 1.6f;
        Vector3 On(float z, float up) => new(ShipParts.Half(z) - 0.2f, ShipParts.SideTop(z) + up, z);
        w.Net(On(z0, 0.5f), On(z1, 0.5f), On(z1, -0.3f), On(z0, -0.3f), 0.18f, 0.25f, CityLooks.BarkCord);
        for (int i = 0; i < 9; i++) ShipMadeThings.Lump(w, On(Mathf.Lerp(z0, z1, i / 8f), 0.44f - 0.6f * (i / 8f) * (1f - i / 8f) * (i % 2 == 0 ? 1f : 1.6f)) + Vector3.left * 0.05f, 0.08f + 0.025f * (i % 3), i % 3 == 0 ? CityLooks.HoneyWax : i % 3 == 1 ? CityLooks.BarkCord : CityLooks.Mat);
    }

    static void GrownLamps(ShipWright w, Vector3 at)
    {
        foreach (var hook in new[] { new Vector3(at.x, ShipPlan.LowerDeckRoom.ceiling, at.z), new Vector3(-0.42f, ShipPlan.Cabin.ceiling, 11.45f) })
        {
            var pot = hook - Vector3.up * 0.22f;
            w.Rope(hook, pot + Vector3.up * 0.2f, 0f, 0.014f);
            w.g.Tube(new[] { pot - Vector3.up * 0.09f, pot, pot + Vector3.up * 0.04f }, t => 0.06f + 0.06f * t, 8, (_, _) => CityLooks.HullBrown);
            foreach (var (off, s) in new[] { (Vector3.zero, 0.115f), (new Vector3(0.09f, -0.03f, 0.03f), 0.065f), (new Vector3(-0.07f, -0.01f, 0.06f), 0.075f) })
            {
                var c = pot + off + Vector3.up * 0.13f;
                w.Rope(pot + off * 0.5f, c, 0f, 0.03f, 1, CityLooks.Linen);
                w.g.Tube(new[] { c - Vector3.up * 0.015f, c + Vector3.up * 0.02f, c + Vector3.up * s * 0.6f, c + Vector3.up * s * 0.85f }, t => s * (t < 0.5f ? 1f : t < 0.8f ? 0.7f : 0.15f), 9, (_, _) => CityLooks.GrownLamp);
            }
            w.r.Glow(SolidShape.Dome, CityLooks.GrownLamp, pot + Vector3.up * 0.1f, Vector3.one * 0.5f, Quaternion.identity);
        }
    }

    static void FeatherBird(ShipWright w, Vector3 at)
    {
        w.Timber(Beam, at + Vector3.forward * 0.1f, at + Vector3.back * 0.55f, 0.05f, 0.05f, Vector3.up);
        var bird = at + new Vector3(0f, -0.55f, -0.5f);
        w.Rope(at + Vector3.back * 0.5f, bird, 0f, 0.012f);
        w.g.Tube(new[] { bird + new Vector3(0f, 0f, -0.28f), bird + new Vector3(0f, 0f, -0.08f), bird + new Vector3(0f, 0.02f, 0.14f), bird + new Vector3(0f, 0.03f, 0.3f) }, t => t < 0.1f ? 0.02f : t < 0.5f ? 0.075f : t < 0.8f ? 0.055f : 0.01f, 7, (_, _) => CityLooks.EggShell);
        foreach (float s in new[] { -1f, 1f })
            for (int i = 0; i < 4; i++)
            {
                Vector3 root = bird + new Vector3(s * 0.05f, 0.03f, 0.08f - 0.07f * i), tip = bird + new Vector3(s * (0.75f - 0.08f * i), 0.24f - 0.05f * i, -0.05f - 0.15f * i), side = Vector3.forward * 0.06f;
                foreach (var up in new[] { Vector3.up, Vector3.down }) w.Flat(CityLooks.WhiteFeather, root - side, root + side, tip + side * 0.3f, tip - side * 0.3f, up);
            }
        for (int i = 0; i < 4; i++) ShipMadeThings.Lump(w, bird + new Vector3(0f, -0.18f - 0.14f * i, 0f), 0.05f, i % 2 == 0 ? CityLooks.EggShell : CityLooks.Woad, 6);
    }

    static void GreatKnot(ShipWright w, Vector3 at)
    {
        for (int strand = 0; strand < 2; strand++)
        {
            float off = strand == 0 ? -0.028f : 0.028f;
            var path = new Vector3[25];
            for (int i = 0; i <= 24; i++)
            {
                float a = 2f * Mathf.PI * i / 24f;
                path[i] = at + new Vector3(0.26f * Mathf.Sin(a) + off, 0.17f * Mathf.Sin(2f * a), -0.06f - 0.045f * Mathf.Cos(a) - Mathf.Abs(off));
            }
            w.g.Tube(path, _ => 0.042f, 5, (_, j) => j % 5 == 0 ? CityLooks.OldRope : Rope, null, false);
        }
        foreach (float y in new[] { -0.2f, 0.2f }) w.Band(new Vector3(0f, at.y + y, ShipPlan.MastForward), Vector3.up, ShipPlan.MainMast.diameter * 0.52f, 0.045f, 3);
    }
}
