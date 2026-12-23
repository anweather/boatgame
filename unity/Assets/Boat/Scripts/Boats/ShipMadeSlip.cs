using System.Collections.Generic;
using UnityEngine;

// The slip the ship made as a home is built on (ShipMade, #1655's five pieces), in her own frame: the ways and keel blocks under her, the shores that hold her sides by how far she is built, staging along her while her planks close, sheer legs for her ribs and masts, and the timber, shavings and tools that lie round her and change from piece to piece.
public static class ShipMadeSlip
{
    public const float Ground = -5.75f;
    const string Board = CityLooks.ShipBoard, Oak = CityLooks.ShipOak, Pale = CityLooks.ShipOakPale, Beam = CityLooks.ShipBeam, Log = CityLooks.OldLog, Iron = CityLooks.Soot;

    public static (Vector3 at, Quaternion turn) Place(Vector3 landward, Vector3 seaward)
    {
        var turn = Quaternion.LookRotation((landward - seaward).normalized, Vector3.up);
        return ((landward + seaward) * 0.5f - turn * Vector3.up * Ground, turn);
    }

    public static KitRecipe Laid(ShipDress d)
    {
        var w = new ShipWright("the slip");
        foreach (float s in new[] { -1f, 1f }) w.Timber(Board, new Vector3(s * 1.5f, Ground + 0.12f, -21f), new Vector3(s * 1.5f, Ground + 0.12f, 15f), 0.5f, 0.24f, Vector3.up);
        for (float z = -20f; z < 15f; z += 1.6f) w.Timber(Log, new Vector3(-2.6f, Ground + 0.03f, z), new Vector3(2.6f, Ground + 0.03f, z), 0.26f, 0.12f, Vector3.up);
        for (float z = -10.8f; z <= 11f; z += 1.8f)
        {
            float under = HullPlan.BottomAt(ShipPlan.Lines, z) - Mathf.Lerp(ShipPlan.KeelDepth, ShipParts.KeelEnds, Mathf.Pow(Mathf.Abs(z) / 11.2f, 2f));
            for (float y = Ground + 0.1f; y < under - 0.06f; y += 0.26f) w.Box(Log, new Vector3(0f, Mathf.Min(y + 0.13f, under - 0.13f), z), new Vector3(0.95f, 0.25f, 0.34f));
        }
        if (d.stage >= ShipStage.Ribs) Shores(w, d);
        if (d.stage is ShipStage.Ribs or ShipStage.Planks) Staging(w, d.stage == ShipStage.Planks ? 2 : 1);
        if (d.stage is ShipStage.Keel or ShipStage.Ribs) SheerLegs(w, d.stage == ShipStage.Keel ? 11.2f : 5f);
        Yard(w, d);
        return w.r;
    }

    static void Shores(ShipWright w, ShipDress d)
    {
        foreach (float s in new[] { -1f, 1f })
            for (float z = -11f; z < 11f; z += 2.75f)
            {
                var head = ShipMadeHull.SideAt(z, -1.75f, s, 0.06f);
                w.Spar(Log, new Vector3(s * (Mathf.Abs(head.x) + 2.4f), Ground, z + 0.3f), head, 0.2f, 0.15f, 6);
                w.Box(Oak, new Vector3(s * (Mathf.Abs(head.x) + 2.45f), Ground + 0.08f, z + 0.3f), new Vector3(0.6f, 0.16f, 0.4f));
            }
    }

    static void Staging(ShipWright w, int levels)
    {
        foreach (float s in new[] { -1f, 1f })
        {
            for (float z = -12f; z <= 10f; z += 4.4f)
                foreach (float x in new[] { 4.35f, 5.5f }) w.Spar(Log, new Vector3(s * x, Ground, z), new Vector3(s * x, Ground + 2.1f * levels + 1.2f, z), 0.15f, 0.11f, 6);
            for (int k = 1; k <= levels; k++)
            {
                float y = Ground + 2.05f * k - 0.1f;
                for (float z = -12f; z <= 10f; z += 4.4f) w.Spar(Log, new Vector3(s * 4.2f, y - 0.08f, z), new Vector3(s * 5.7f, y - 0.08f, z), 0.11f, 0.11f, 6);
                for (int b = 0; b < 4; b++) w.Timber(b % 2 == 0 ? Board : Pale, new Vector3(s * (4.52f + 0.27f * b), y, -12.5f + 0.3f * b), new Vector3(s * (4.52f + 0.27f * b), y, 10.4f - 0.2f * b), 0.25f, 0.05f, Vector3.up);
            }
        }
        for (int r = 0; r < 9; r++) w.Spar(Log, new Vector3(-5.75f, Ground + 0.25f + 0.32f * r, 6.3f + 0.12f * r), new Vector3(-5.75f, Ground + 0.25f + 0.32f * r, 6.8f + 0.12f * r), 0.05f, 0.05f, 5);
        foreach (float o in new[] { 6.2f, 6.75f }) w.Spar(Log, new Vector3(-5.75f, Ground, o - 0.05f), new Vector3(-5.75f, Ground + 3.2f, o + 1.1f), 0.08f, 0.07f, 6);
    }

    static void SheerLegs(ShipWright w, float z)
    {
        var top = new Vector3(0f, Ground + 9.6f, z);
        foreach (float s in new[] { -1f, 1f }) w.Spar(Log, new Vector3(s * 5.2f, Ground, z + 0.6f), top + new Vector3(-s * 0.35f, 0.4f, 0f), 0.3f, 0.17f, 8);
        for (int k = 0; k < 3; k++) w.Band(top + Vector3.up * (0.12f * k - 0.12f), Vector3.up, 0.24f, 0.05f, k);
        w.Rope(top, new Vector3(0f, Ground, z + 13f), 0.3f, 0.05f, 5);
        w.Rope(top, new Vector3(0f, Ground, z - 14f), 0.3f, 0.05f, 5);
        var hook = top - Vector3.up * 3.1f;
        for (int k = 0; k < 3; k++) w.Rope(top + Vector3.right * 0.07f * (k - 1), hook + Vector3.right * 0.07f * (k - 1), 0f, 0.028f);
        w.Box(Beam, hook, new Vector3(0.3f, 0.45f, 0.2f));
        w.Box(Beam, top - Vector3.up * 0.4f, new Vector3(0.32f, 0.45f, 0.2f));
        w.Rope(hook, hook - Vector3.up * 0.8f, 0f, 0.04f);
        w.Bent(Pale, new[] { hook + new Vector3(-1.4f, -0.5f, 0f), hook + new Vector3(-0.8f, -0.95f, 0f), hook + new Vector3(0f, -1.1f, 0f), hook + new Vector3(0.8f, -0.95f, 0f), hook + new Vector3(1.4f, -0.5f, 0f) }, _ => 0.18f, _ => 0.25f, Vector3.forward);
    }

    static void Pile(ShipWright w, Vector3 at, int across, int rows, float long_, float thick, string look, float turn)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        for (int r = 0; r < rows; r++)
            for (int k = 0; k < across - r; k++)
            {
                float off = 0.5f * ShipWright.U(k + r * 9 + across, 33);
                Vector3 P(float along) => at + q * new Vector3((k + r * 0.5f - across * 0.5f) * thick * 1.04f, thick * 0.5f + r * thick * 0.88f, along + off);
                if (look == Log) w.Spar(Log, P(-long_ * 0.5f), P(long_ * 0.5f), thick, thick * 0.9f, 7);
                else w.Timber(k % 3 == 1 ? Pale : look, P(-long_ * 0.5f), P(long_ * 0.5f), thick * 0.97f, thick * 0.6f, Vector3.up);
            }
    }

    static void Yard(ShipWright w, ShipDress d)
    {
        int left = 4 - (int)d.stage;
        if (left > 1) Pile(w, new Vector3(9.2f, Ground, 3f), 5, Mathf.Min(4, left), 7f, 0.5f, Log, 6f);
        if (left > 0) Pile(w, new Vector3(-9.5f, Ground, 5f), 6, 1 + left, 6f, 0.32f, Oak, -5f);
        Pile(w, new Vector3(8.6f, Ground, -7.5f), 4, 2, 5f, 0.3f, Board, -12f);
        for (int k = 0; k < 3; k++)
        {
            var foot = new Vector3(-7.4f, Ground, -4f + 2.2f * k);
            w.Box(Oak, foot + Vector3.up * 0.72f, new Vector3(1.3f, 0.14f, 0.16f));
            foreach (float x in new[] { -0.5f, 0.5f }) foreach (float z in new[] { -0.3f, 0.3f }) w.Spar(Beam, foot + new Vector3(x * 1.15f, 0f, z), foot + new Vector3(x, 0.7f, 0f), 0.08f, 0.07f, 5);
        }
        if (d.stage < ShipStage.SailsAndName) w.Timber(Pale, new Vector3(-7.6f, Ground + 0.84f, -5.2f), new Vector3(-7.2f, Ground + 0.84f, 1.4f), 0.34f, 0.09f, Vector3.up);
        ShipMadeThings.Kettle(w, new Vector3(-6.6f, Ground + 0.35f, 9.4f), 0.45f, CityLooks.Soot);
        for (int k = 0; k < 7; k++) ShipMadeThings.Lump(w, new Vector3(-6.6f + 0.5f * Mathf.Cos(k * 0.9f), Ground + 0.08f, 9.4f + 0.5f * Mathf.Sin(k * 0.9f)), 0.15f, CityLooks.Slate, 6);
        for (int k = 0; k < 4; k++) ShipMadeThings.Lump(w, new Vector3(-6.6f + 0.2f * Mathf.Cos(k * 1.6f), Ground + 0.12f, 9.4f + 0.2f * Mathf.Sin(k * 1.6f)), 0.1f, CityLooks.Ember, 5);
        w.Cask(new Vector3(-5.9f, Ground, 10.6f), 0.85f, 0.3f, false, 0f, Oak, Iron);
        w.Cask(new Vector3(6.6f, Ground, -11f), 0.85f, 0.3f, false, 0f, Pale);
        if (d.stage != ShipStage.DeckAndMasts) return;
        w.Spar(CityLooks.Pole, new Vector3(7.3f, Ground + 0.35f, -4f), new Vector3(7.9f, Ground + 0.35f, 7f), 0.28f, 0.18f, 8);
        for (int k = 0; k < 3; k++) w.g.Tube(new[] { new Vector3(-7.6f, Ground + 1f + 0.12f * (k % 2), -4.6f + 2.1f * k), new Vector3(-7.4f, Ground + 1f + 0.12f * (k % 2), -2.8f + 2.1f * k) }, _ => 0.2f, 9, (_, _) => CityLooks.ShipCanvas);
    }
}
