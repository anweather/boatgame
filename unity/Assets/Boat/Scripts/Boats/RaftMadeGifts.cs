using UnityEngine;
using static RaftMade;

// The raft's carved post and the small things people gave her crew (RaftMade), each hung at its place on the shelter, the rack or the lamp's pole.
public static class RaftMadeGifts
{
    public static void CarvedPost(RaftSkins s, RaftDressed d)
    {
        var at = new Vector3(0f, 0f, RaftSteps.PostZ);
        foreach (var (low, high, foot, head) in new[] { (-0.1f, 0.075f, 0.09f, 0.092f), (0.075f, 0.19f, 0.1f, 0.1f), (0.19f, 0.255f, 0.078f, 0.078f), (0.255f, 0.31f, 0.098f, 0.09f) })
            s.Round(CityLooks.OldLog, at, Quaternion.Euler(0f, 22.5f, 0f), new[] { (low, foot), (high, head) }, 8);
        for (int k = 0; k < 8; k++)
        {
            float a = 2f * Mathf.PI * (k + 0.5f) / 8f, b = a + Mathf.PI / 8f, c = a - Mathf.PI / 8f;
            Vector3 On(float w, float y, float r) => at + new Vector3(Mathf.Cos(w) * r, y, Mathf.Sin(w) * r);
            var n = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            s.Triangle(CityLooks.OldRed, On(b, 0.085f, 0.1025f), On(c, 0.085f, 0.1025f), On(a, 0.178f, 0.1025f), n);
        }
        var neck = new[] { at + new Vector3(0f, 0.25f, -0.07f), at + new Vector3(0f, 0.305f, 0.01f), at + new Vector3(0f, 0.325f, 0.1f), at + new Vector3(0f, 0.345f, 0.2f), at + new Vector3(0f, 0.36f, 0.28f), at + new Vector3(0f, 0.352f, 0.36f) };
        float[] round = { 0.05f, 0.075f, 0.058f, 0.046f, 0.06f, 0.036f };
        s.Along(CityLooks.OldLog, neck, i => round[i], 9);
        s.Along(CityLooks.OldRed, new[] { at + new Vector3(0f, 0.355f, 0.34f), at + new Vector3(0f, 0.345f, 0.42f), at + new Vector3(0f, 0.31f, 0.49f) }, i => 0.03f - 0.0125f * i, 6);
        s.Leaf(CityLooks.OldRed, at + new Vector3(0f, 0.31f, -0.05f), at + new Vector3(0f, 0.3f, -0.22f), Vector3.right, 0.13f, Vector3.up, 0.6f);
        foreach (float along in new[] { 0.1f, 0.15f, 0.2f }) s.Turn(CityLooks.MarkRed, at + new Vector3(0f, 0.325f + (along - 0.1f) * 0.2f, along), Vector3.right, new Vector3(0f, 0.98f, -0.2f), 0.108f - 0.14f * (along - 0.1f), 0.108f - 0.14f * (along - 0.1f), 0.01f, 9, 3);
        foreach (int side in new[] { -1, 1 })
        {
            var eye = at + new Vector3(side * 0.053f, 0.372f, 0.29f);
            s.Round(d.Has(RaftGift.PearlEye) ? CityLooks.SaltWhite : CityLooks.MarkBlack, eye, Quaternion.Euler(0f, 0f, side * -80f), new[] { (0f, 0.02f), (0.009f, 0.015f), (0.013f, 0.004f) }, 8);
            for (int k = 0; k < 3; k++) s.Leaf(k == 1 ? CityLooks.OldRed : CityLooks.OldPlank, at + new Vector3(side * 0.08f, 0.31f - 0.03f * k, 0.05f - 0.02f * k), at + new Vector3(side * (0.13f - 0.012f * k), 0.27f - 0.045f * k, -0.17f + 0.03f * k), Vector3.up, 0.07f, new Vector3(side, 0.3f, 0f), 0.6f);
        }
    }

    public static void Gifts(RaftSkins s, RaftDressed d)
    {
        bool shelter = d.Has(RaftStep.Shelter), rack = d.Has(RaftStep.CargoRack);
        if (shelter && d.Has(RaftGift.ShellString)) ShellString(s);
        if (rack && d.Has(RaftGift.SheepBell)) Bell(s, new Vector3(RaftSteps.SideIn - 0.005f, 0.57f, -0.86f), 0.05f, 0.08f, CityLooks.Smoked);
        if (shelter && d.Has(RaftGift.BlackMirror)) BlackMirror(s);
        if (shelter && d.Has(RaftGift.SaltLump)) SaltLump(s);
        if (rack && d.Has(RaftGift.CrabFloat)) CrabFloat(s);
        if (!d.Has(RaftStep.Lamp)) return;
        if (d.Has(RaftGift.GlowCap)) s.Round(CityLooks.CapRim, LampAt + Vector3.up * 0.055f, Quaternion.identity, new[] { (0f, 0.15f), (0.02f, 0.155f), (0.06f, 0.12f), (0.095f, 0.06f), (0.105f, 0.012f) }, 10, false);
        if (d.Has(RaftGift.ShipBell)) Bell(s, new Vector3(RaftSteps.LampX + 0.045f, RaftSteps.LampPole - 0.13f, RaftSteps.LampZ), 0.055f, 0.1f, CityLooks.Bronze);
        if (d.Has(RaftGift.FeatherVane)) FeatherVane(s);
    }

    static void ShellString(RaftSkins s)
    {
        Vector3 a = new(-RaftSteps.HutIn - 0.03f, 1.3f, RaftSteps.HutAft + 0.1f), b = new(-RaftSteps.HutIn - 0.03f, 1.3f, RaftSteps.HutFore - 0.08f);
        s.Hung(CityLooks.Rope, a, b, 0.05f, 0.008f, 5);
        for (int i = 0; i < 11; i++)
        {
            var at = RaftSkins.HungAt(a, b, 0.05f, (i + 0.8f) / 12f);
            s.Leaf(i % 3 == 0 ? CityLooks.Clay : CityLooks.OldBone, at, at + new Vector3(0.004f, -0.05f - 0.012f * U(i, 70), 0.006f), Vector3.forward, 0.035f, Vector3.right, 0.6f);
        }
    }

    static void BlackMirror(RaftSkins s)
    {
        var at = new Vector3(-0.98f, 0.98f, RaftSteps.SideAft + 0.03f);
        s.Round(CityLooks.BlackGlass, at, Quaternion.Euler(90f, 0f, 0f), new[] { (0f, 0.085f), (0.012f, 0.08f) }, 10);
        s.Turn(CityLooks.WornMat, at, Vector3.right, Vector3.up, 0.165f, 0.165f, 0.022f, 10, 3);
        s.Rope(CityLooks.Rope, 0.008f, 3, at + new Vector3(-0.05f, 0.075f, 0.01f), at + new Vector3(0f, 0.2f, 0.005f), at + new Vector3(0.05f, 0.075f, 0.01f));
    }

    static void SaltLump(RaftSkins s)
    {
        var at = new Vector3(-1.3f, 1.12f, -0.44f);
        s.Rope(CityLooks.Rope, 0.01f, 3, at + Vector3.up * 0.14f, at + Vector3.up * 0.05f);
        s.Round(CityLooks.SaltWhite, at + Vector3.down * 0.05f, Quaternion.Euler(0f, 20f, 6f), new[] { (0f, 0.02f), (0.02f, 0.045f), (0.07f, 0.042f), (0.1f, 0.014f) }, 5);
        for (int k = 0; k < 3; k++) s.Turn(CityLooks.OldRope, at, Quaternion.Euler(0f, 60f * k, 0f) * Vector3.right, Vector3.up, 0.09f, 0.105f, 0.006f, 8, 3);
    }

    static void CrabFloat(RaftSkins s)
    {
        var at = new Vector3(1.24f, 0.5f, RaftSteps.SideAft + 0.02f);
        string[] looks = { CityLooks.OldRed, CityLooks.WhiteBoard, CityLooks.OchreBoard };
        for (int k = 0; k < 3; k++) s.Round(looks[k], at + new Vector3(0.015f * k, -0.085f * k, -0.01f), Quaternion.Euler(0f, 0f, 10f * k), new[] { (-0.036f, 0.02f), (-0.02f, 0.04f), (0.02f, 0.04f), (0.036f, 0.02f) }, 8);
        s.Rope(CityLooks.Rope, 0.012f, 3, new Vector3(1.17f, 0.6f, RaftSteps.SideAft + 0.04f), at + Vector3.up * 0.04f, at + new Vector3(0.03f, -0.24f, 0f));
    }

    static void FeatherVane(RaftSkins s)
    {
        var at = new Vector3(RaftSteps.LampX, RaftSteps.LampPole + 0.02f, RaftSteps.LampZ);
        s.Rod(CityLooks.Pole, at + Vector3.down * 0.04f, at + Vector3.up * 0.12f, 0.012f, 4);
        var wind = new Vector3(0.45f, 0f, 0.9f).normalized;
        var side = Vector3.Cross(Vector3.up, wind);
        for (int k = 0; k < 4; k++)
        {
            var root = at + Vector3.up * (0.05f + 0.022f * k);
            s.Leaf(k % 2 == 0 ? CityLooks.WhiteBoard : CityLooks.Smoked, root, root + wind * (0.27f - 0.03f * k) + Vector3.up * (0.05f * (k - 1.5f)), Vector3.up, 0.045f, side, 0.6f);
        }
    }

    static void Bell(RaftSkins s, Vector3 hung, float wide, float high, string look)
    {
        s.Rope(CityLooks.Rope, 0.01f, 3, hung + Vector3.up * 0.03f, hung);
        s.Round(look, hung + Vector3.down * high, Quaternion.identity, new[] { (0f, wide * 0.62f), (high * 0.2f, wide * 0.5f), (high * 0.7f, wide * 0.4f), (high * 0.94f, wide * 0.2f), (high, 0.004f) }, 9, false);
        s.Rod(CityLooks.Tarred, hung + Vector3.down * (high * 0.5f), hung + Vector3.down * (high * 1.12f), 0.01f, 4);
    }
}
