using System;
using System.Collections.Generic;
using UnityEngine;

// The made cay's own shores (CayPlan, -cay-made): on the weather side a bank of broken coral, stones and staghorn, whitest on the crest and dark at the water; at its left end the slabs of beach rock that split and tilt to the sea; in the open sand toward the spit the terns' nests, each a scrape with an egg or two; under the palms at the camp a few coconuts, the only drink there is. And what the sea took out of the ship (Strewn), sorted as the sea sorts it: iron and stone low by the wreck, casks and chests where the wash leaves off, cloth, rope, cork and shoes high on the line of weed, thinning out along the beach.
public static class CayShore
{
    public const int Rubble = 540, Nests = 26;

    public static List<Vector2> NestPlaces(CayPlan cay, int seed)
    {
        var at = new List<Vector2>();
        for (int k = 0; at.Count < Nests && k < 400; k++)
        {
            float a = 2f * Mathf.PI * Seeded.Short(seed * 31 + 7, k * 3), r = Mathf.Sqrt(Seeded.Short(seed * 31 + 7, k * 3 + 1));
            var p = CayPlan.Terns.At + new Vector2(Mathf.Sin(a) * 9.5f, Mathf.Cos(a) * 7f) * r;
            if (cay.Shape(cay.centre + cay.Local(p), out _, out _, out _) < 1.05f || at.Exists(q => (q - p).magnitude < 1.05f)) continue;
            at.Add(p);
        }
        return at;
    }

    public static CayLaid Lay(CayPlan cay, Func<Vector2, float> high, int seed)
    {
        var c = new CayLaid(cay, high, seed * 31 + 4);
        int laid = 0;
        for (int k = 0; k < Rubble * 4 && laid < Rubble; k++)
        {
            float s = c.Vary(-38f, 58f), a = c.Vary(-37f, 8f), pick = c.U(), size = c.U(), turn = c.U() * 360f;
            bool bar = s > 33f;
            if (!bar && a > -8f || bar && a < -14f) continue;
            float h = c.High(s, a);
            if (h < -0.75f || h > 2.7f) continue;
            float band = bar ? 0.75f : Mathf.Exp(-(h - 1.25f) * (h - 1.25f) / 0.9f);
            if (pick > band * (0.55f + 0.9f * (IslandPlan.Noise(new Vector2(s, a) * 0.22f) + 0.5f))) continue;
            laid++;
            string look = h < 0.35f ? k % 3 == 0 ? CityLooks.Barnacle : CityLooks.OldCoral : k % 5 == 0 ? CityLooks.OldCoral : k % 7 == 0 ? CityLooks.Dulled : CityLooks.Coral;
            float across = Mathf.Lerp(0.09f, bar ? 0.75f : 0.5f, size * size * size);
            if (k % 4 == 0 && across < 0.24f) c.Staghorn(look, c.On(s, a, 0.02f), 0.2f + across, turn);
            else
            {
                c.Lump(look, c.On(s, a, across * 0.16f), new Vector3(across * 1.25f, across * 0.72f, across), turn, across > 0.2f ? 6 : 5, across > 0.3f ? 4 : across > 0.2f ? 3 : 2);
                if (across > 0.45f) c.Solid("a coral stone", c.On(s, a, across * 0.16f), new Vector3(across, across * 0.7f, across), Quaternion.Euler(0f, turn, 0f));
            }
        }
        Slabs(c);
        foreach (var p in NestPlaces(cay, seed))
        {
            int eggs = c.U() < 0.3f ? 2 : 1;
            for (int e = 0; e < eggs; e++) c.Lump(CityLooks.EggShell, c.On(p.x + 0.05f * e, p.y + 0.03f * e, 0.02f), new Vector3(0.045f, 0.045f, 0.062f), 70f * e, 6, 4);
            for (int e = 0; e < 5; e++) c.Lump(CityLooks.Coral, c.On(p.x + 0.17f * Mathf.Sin(e * 1.26f), p.y + 0.17f * Mathf.Cos(e * 1.26f), 0.01f), Vector3.one * 0.045f, 40f * e, 5, 2);
        }
        for (int k = 0; k < Coconuts.OnTheCay && !Coconuts.Gathered; k++)
        {
            var (at, turn) = Coconuts.CaysOwn(k, seed);
            c.Lump(k % 3 == 0 ? CityLooks.LeafLight : CityLooks.GourdSkin, c.On(at.x, at.y, 0.08f), new Vector3(0.21f, 0.2f, 0.25f), turn, 8, 5);
        }
        return c;
    }

    static void Slabs(CayLaid c)
    {
        var o = CayPlan.Slabs;
        for (int row = 0; row < 3; row++)
            for (int k = 0; k < 7; k++)
            {
                float s = o.side + 1.9f * k + 0.7f * row + c.Vary(-0.3f, 0.3f), a = o.ahead + 1.5f * row - 0.75f * k + c.Vary(-0.2f, 0.2f);
                float h = c.High(s, a);
                if (h > 1.3f || h < -0.9f || c.U() < 0.12f) continue;
                var turn = Quaternion.AngleAxis(-c.Vary(7f, 15f), c.Way(90f)) * Quaternion.Euler(0f, c.cay.Bearing(c.Vary(-12f, 12f)), 0f);
                var at = c.On(s, a, 0.16f);
                c.Slab(h < 0.25f ? CityLooks.Mossed : k % 3 == 0 ? CityLooks.Damp : CityLooks.Stone, at, 2f, 1.6f, 0.3f, turn, 6);
                c.Solid("beach rock", at, new Vector3(1.6f, 0.26f, 1.3f), turn);
            }
    }

    public static CayLaid Strewn(CayPlan cay, Func<Vector2, float> high, int seed)
    {
        var c = new CayLaid(cay, high, seed * 31 + 5);
        var g = c.g;
        const string Old = CityLooks.OldPlank, Tar = CityLooks.HullOldTar, Grey = CityLooks.HullBleached;
        void Plank(float s, float a, float turn, float length, string look, float lift = 0.03f, float tip = 0f)
        {
            var at = c.On(s, a, lift);
            var q = c.Lies(at, turn) * Quaternion.Euler(tip, 0f, c.Vary(-9f, 9f));
            RigShapes.Slab(g, look, at, new Vector3(0.27f, 0.045f, length), q);
            for (int k = 0; k < 3; k++)
            {
                Vector3 foot = at + q * new Vector3(-0.09f + 0.09f * k, 0f, length * 0.5f), half = q * new Vector3(0.042f, 0f, 0f), thick = q * new Vector3(0f, 0.02f, 0f), end = foot + q * new Vector3(0f, 0f, c.Vary(0.08f, 0.36f));
                g.Facet(foot - half + thick, end, foot + half + thick, look);
                g.Facet(foot + half - thick, end, foot - half - thick, look);
                g.Facet(foot + half + thick, end, foot + half - thick, look);
                g.Facet(foot - half - thick, end, foot - half + thick, look);
            }
        }
        (float s, float a, float turn, float length, string look)[] planks =
        {
            (1.5f, 23.9f, 82f, 1.5f, Old), (3.6f, 25.3f, 40f, 2.2f, Tar), (13f, 25f, 95f, 1.8f, Old), (15.4f, 23.4f, 60f, 2.6f, Grey), (18.8f, 24f, 110f, 1.3f, Tar), (21f, 21.6f, 74f, 2.9f, Old),
            (27.4f, 19.6f, 48f, 2.1f, Tar), (28.6f, 20.4f, 100f, 1.6f, Grey), (33.4f, 15.4f, 30f, 3f, Tar), (36.8f, 14.6f, 62f, 1.9f, Old), (38.6f, 11f, 5f, 2.4f, Tar), (-8.4f, 26.4f, 100f, 1.7f, Grey), (-22.6f, 25f, 70f, 1.2f, Old), (39.8f, 6.8f, 140f, 1.8f, Old),
        };
        foreach (var p in planks) Plank(p.s, p.a, p.turn, p.length, p.look);
        Plank(35.2f, 11f, 200f, 2.6f, Tar, 0.55f, -26f);
        var (stuck, tip) = CrabsPlank(c);
        var up = Quaternion.LookRotation((tip - stuck).normalized, Vector3.up);
        RigShapes.Slab(g, Old, (stuck + tip) * 0.5f, new Vector3(0.24f, 0.045f, (tip - stuck).magnitude), up);
        for (int k = 0; k < 4; k++)
        {
            float x = -0.09f + 0.06f * k;
            Vector3 l = tip + up * new Vector3(x - 0.03f, 0f, 0f), r = tip + up * new Vector3(x + 0.03f, 0f, 0f), high_ = up * new Vector3(0f, 0.022f, 0f), end = tip + up * new Vector3(x, 0f, 0.09f + 0.11f * (k * 3 % 4) / 3f);
            g.Facet(l + high_, end, r + high_, Old);
            g.Facet(r - high_, end, l - high_, Old);
            g.Facet(r + high_, end, r - high_, Old);
            g.Facet(l - high_, end, l + high_, Old);
        }
        c.Lump(CityLooks.Coral, tip + (stuck - tip) * 0.16f - Vector3.up * 0.24f, new Vector3(0.36f, 0.44f, 0.34f), 10f, 8, 5);
        c.Lump(CityLooks.OldCoral, stuck + (tip - stuck) * 0.1f - Vector3.up * 0.13f, new Vector3(0.3f, 0.22f, 0.3f), 70f, 7, 4);
        void Cask(float s, float a, float turn, bool lying, string look)
        {
            var at = c.On(s, a, -0.1f);
            RigShapes.Cask(g, at, 0.82f, 0.31f, lying, c.cay.Bearing(turn), look);
            c.Solid("a cask", at + Vector3.up * (lying ? 0.31f : 0.41f), lying ? new Vector3(0.8f, 0.55f, 0.55f) : new Vector3(0.55f, 0.8f, 0.55f), Quaternion.Euler(0f, c.cay.Bearing(turn), 0f));
        }
        Cask(30.2f, 21.2f, 30f, true, Old);
        Cask(38.4f, 13.8f, -40f, true, Tar);
        Cask(33.6f, 13.2f, 0f, false, Old);
        var chest = c.On(12.2f, 21.2f, 0.17f);
        var cq = c.Lies(chest, 24f) * Quaternion.Euler(0f, 0f, 7f);
        Vector3 C(float x, float y, float z) => chest + cq * new Vector3(x, y, z);
        RigShapes.Slab(g, CityLooks.ShipOak, chest, new Vector3(0.84f, 0.42f, 0.46f), cq);
        g.Tube(new[] { C(-0.43f, 0.21f, 0f), C(0.43f, 0.21f, 0f) }, _ => 0.232f, 12, (_, _) => CityLooks.ShipOakDark);
        foreach (float x in new[] { -0.27f, 0.27f }) g.Tube(new[] { C(x - 0.03f, 0.21f, 0f), C(x + 0.03f, 0.21f, 0f) }, _ => 0.242f, 12, (_, _) => CityLooks.OldRed);
        c.Solid("the ship's chest", chest + Vector3.up * 0.08f, new Vector3(0.86f, 0.6f, 0.48f), cq);
        var hatch = c.On(25.6f, 23.4f, 0.06f);
        var hq = c.Lies(hatch, 18f) * Quaternion.Euler(-5f, 0f, 3f);
        for (int k = 0; k < 6; k++)
        {
            RigShapes.Slab(g, Old, hatch + hq * new Vector3(-0.6f + 0.24f * k, 0f, 0f), new Vector3(0.06f, 0.05f, 1.3f), hq);
            RigShapes.Slab(g, Old, hatch + hq * new Vector3(0f, 0.03f, -0.6f + 0.24f * k), new Vector3(1.3f, 0.05f, 0.06f), hq);
        }
        void Coil(float s, float a, float round, int turns, string tail)
        {
            RigShapes.Coil(g, c.On(s, a, 0.01f), round, turns, 0.045f);
            var from = c.On(s + round, a, 0.03f);
            var path = new Vector3[9];
            for (int i = 0; i < 9; i++) path[i] = c.On(s + round + 0.22f * i, a + 0.22f * Mathf.Sin(i * 1.1f), 0.025f);
            g.Tube(path, _ => 0.018f, 4, (_, _) => tail);
        }
        Coil(6.2f, 23.2f, 0.3f, 4, CityLooks.Rope);
        Coil(20.4f, 19.2f, 0.36f, 5, CityLooks.OldRope);
        RigShapes.NetHeap(g, c.On(16.8f, 21f, -0.02f), 0.75f, 0.5f, 0.3f, 3, CityLooks.Net);
        for (int k = 0; k < 7; k++) c.Lump(CityLooks.HullBrown, c.On(14.4f + 0.9f * k + c.Vary(-0.4f, 0.4f), 22.6f + c.Vary(-0.8f, 0.8f), 0.04f), new Vector3(0.11f, 0.08f, 0.11f), 50f * k, 8, 3);
        foreach (var (s, a, turn) in new[] { (4.9f, 22.4f, 30f), (5.5f, 22.75f, 74f) })
        {
            var at = c.On(s, a, 0.02f);
            var q = c.Lies(at, turn);
            c.Slab(CityLooks.HideDark, at, 0.1f, 0.27f, 0.022f, q, 9);
            g.Tube(new[] { at + q * new Vector3(-0.045f, 0.01f, 0.03f), at + q * new Vector3(0f, 0.06f, 0.06f), at + q * new Vector3(0.045f, 0.01f, 0.03f) }, _ => 0.009f, 4, (_, _) => CityLooks.Rope);
        }
        var brokenOar = c.On(-5f, 25.2f, 0.1f);
        var oq = c.Lies(brokenOar, 96f) * Quaternion.Euler(13f, 0f, 6f);
        var snapped = brokenOar + oq * Vector3.forward * 0.1f;
        RigShapes.Spar(g, snapped, brokenOar + oq * Vector3.forward * 0.9f, 0.055f, 0.05f, Grey, 6);
        for (int k = -1; k <= 1; k += 2) RigShapes.Spar(g, snapped, snapped + oq * new Vector3(k * 0.02f, 0.012f * k, -0.13f - 0.05f * k), 0.026f, 0.004f, Grey, 4);
        RigShapes.Slab(g, Grey, brokenOar + oq * Vector3.forward * 1.3f, new Vector3(0.17f, 0.025f, 0.85f), oq);
        const int folds = 12;
        var cloth = c.On(10.4f, 23.4f, 0.02f);
        foreach (bool under in new[] { false, true })
            g.Sheet(folds, 7, (i, j) =>
            {
                float s = 9.2f + 2.5f * i / folds + 0.25f * Mathf.Sin(j * 1.3f), a = 22.4f + 1.5f * j / 7f + 0.2f * Mathf.Sin(i * 0.9f);
                return c.On(s, a, 0.035f + 0.075f * Mathf.Abs(Mathf.Sin(i * 1.7f + j * 0.8f)) - (under ? 0.02f : 0f));
            }, (i, _) => i is 4 or 5 ? CityLooks.TanSail : CityLooks.OldSail, false, under);
        for (int k = 0; k < 16; k++)
        {
            float s = 43f + c.Vary(-4.5f, 5f), a = 15.6f + c.Vary(-2.4f, 2f), size = c.Vary(0.16f, 0.34f);
            c.Lump(CityLooks.Stone, c.On(s, a, size * 0.2f), new Vector3(size, size * 0.7f, size * 0.9f), c.U() * 360f, 7, 4);
        }
        var anchor = c.On(40.6f, 17.4f, 0.14f);
        var aq = c.Lies(anchor, 130f);
        RigShapes.Spar(g, anchor - aq * Vector3.forward * 0.9f, anchor + aq * Vector3.forward * 0.9f, 0.13f, 0.11f, CityLooks.HullTar, 7);
        RigShapes.Spar(g, anchor + aq * new Vector3(-0.75f, 0.1f, -0.7f), anchor + aq * new Vector3(0.75f, 0.1f, -0.7f), 0.1f, 0.1f, Old, 6);
        foreach (float x in new[] { -1f, 1f }) RigShapes.Spar(g, anchor + aq * new Vector3(0f, 0f, 0.86f), anchor + aq * new Vector3(0f, x * 0.42f, 0.42f), 0.1f, 0.05f, CityLooks.HullTar, 6);
        c.Lump(CityLooks.Stone, anchor - aq * Vector3.forward * 0.2f, new Vector3(0.42f, 0.36f, 0.6f), 10f, 8, 4);
        return c;
    }

    public static (Vector3 stuck, Vector3 tip) CrabsPlank(CayLaid c) => (c.On(CayPlan.Crab.side - 0.72f, CayPlan.Crab.ahead + 0.2f, 0.22f), c.On(CayPlan.Crab.side + 0.62f, CayPlan.Crab.ahead - 0.06f, 0.5f));

    public static Vector3 CrabAt(CayLaid c)
    {
        var (stuck, tip) = CrabsPlank(c);
        return Vector3.Lerp(stuck, tip, 0.6f) + Vector3.up * 0.026f;
    }

    public static CayLaid Crab(CayPlan cay, Func<Vector2, float> high, int seed, Vector3 at, Quaternion turn)
    {
        var c = new CayLaid(cay, high, seed * 31 + 6);
        const string Shell = CityLooks.FlameGold, Pale = CityLooks.EggShell;
        var body = at + Vector3.up * 0.042f;
        c.g.at = body;
        c.g.turn = turn;
        c.g.Sheet(12, 6, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 12f, b = Mathf.PI * j / 6f, square = 1f + 0.12f * Mathf.Cos(4f * a);
            return new Vector3(Mathf.Cos(a) * Mathf.Sin(b) * 0.036f * square, Mathf.Cos(b) * 0.016f, Mathf.Sin(a) * Mathf.Sin(b) * 0.028f * square);
        }, (_, j) => j > 3 ? Pale : Shell, true, true);
        foreach (float s in new[] { -1f, 1f })
        {
            for (int k = 0; k < 4; k++)
            {
                float z = -0.02f + 0.013f * k, reach = 0.066f - 0.004f * Mathf.Abs(k - 1.5f);
                c.g.Tube(new[] { new Vector3(s * 0.03f, 0f, z * 0.9f), new Vector3(s * reach * 0.8f, 0.018f, z * 1.8f), new Vector3(s * reach * 1.25f, -0.042f, z * 2.3f) }, t => 0.0048f * (1.15f - t * 0.8f), 4, (_, _) => Shell);
            }
            c.g.Tube(new[] { new Vector3(s * 0.024f, 0f, 0.022f), new Vector3(s * 0.044f, 0.002f, 0.044f), new Vector3(s * 0.024f, -0.006f, 0.062f) }, t => (s > 0f ? 0.0125f : 0.0085f) * (0.55f + 0.75f * t), 6, (_, _) => Pale);
            c.g.Tube(new[] { new Vector3(s * 0.013f, 0.008f, 0.024f), new Vector3(s * 0.015f, 0.032f, 0.027f) }, t => 0.0032f + 0.0028f * t, 5, (_, j) => j < 2 ? Shell : CityLooks.Soot);
        }
        c.g.at = Vector3.zero;
        c.g.turn = Quaternion.identity;
        return c;
    }
}
