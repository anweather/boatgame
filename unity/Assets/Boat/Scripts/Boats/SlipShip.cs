using System;
using System.Collections.Generic;
using UnityEngine;

// The crew's ship as she stands on the slip (-ship-on-the-slip, #1655), made of the finished ship's own parts (ShipMadeHull, ShipMadeDecks, ShipMadeRooms, ShipMadeRig) and of nothing else but what a ship wears only while she is built: floor timbers across her keel, ribbands, the loose boards her builders walk on inside, the coamings her masts will go down through, a tackle's sling on the goose. What is on her is asked of SlipGrowth, a day's work at a time; what is not painted yet is bare oak, and what has stood too long goes silver (Repainted). Her last work is the goose at her bow, which hangs in the crane until the morning her name is cut.
public static class SlipShip
{
    const string Oak = CityLooks.ShipOak, Pale = CityLooks.ShipOakPale, Dark = CityLooks.ShipOakDark, Board = CityLooks.ShipBoard, Beam = CityLooks.ShipBeam;
    public const float FrameIn = 0.17f, WalkHigh = -4.05f, WalkHalf = 0.62f, LandingHigh = SlipYard.Upper;
    public static readonly Vector3 GooseHangs = new(0f, -1.15f, 2.1f);

    public static List<ShipMadePiece> Pieces(ShipDress d)
    {
        var all = new List<ShipMadePiece>();
        if (d.unlaid) return all;
        var hull = new ShipWright("the ship's hull");
        if (d.only >= 0) ShipMadeHull.Planks(hull, d);
        else Hull(hull, d);
        bool decked = d.Built(ShipStage.DeckAndMasts);
        if (decked) ShipMadeRooms.Doorways(hull.r);
        all.Add(new ShipMadePiece(ShipMade.HullPiece, Looked(hull.r, d)));
        if (d.only >= 0 || d.stage < ShipStage.Planks) return all;
        var rooms = new ShipWright("the ship's rooms") { Within = true };
        if (decked)
        {
            ShipMadeRooms.Lay(rooms, d);
            ShipMadeRooms.Doorways(rooms.r);
        }
        else if (d.done >= 2)
        {
            ShipMadeRooms.Beams(rooms, "main deck", ShipPlan.LowerAft, ShipPlan.LowerFore, true);
            ShipMadeDecks.Boards(rooms, d, "lower deck", ShipPlan.LowerAft, ShipPlan.LowerFore, false, ShipMadeRooms.HoldGrating);
        }
        all.Add(new ShipMadePiece(ShipMade.RoomsPiece, Looked(rooms.r, d)));
        if (!decked) return all;
        bool rigged = d.stage == ShipStage.SailsAndName;
        void Piece(string name, Action<ShipWright> lay, int mast = -1, bool turns = false, bool sail = false, int[] heldBy = null, bool flies = false)
        {
            var w = new ShipWright(name);
            lay(w);
            all.Add(new ShipMadePiece(name, w.r, mast, turns, sail) { heldBy = heldBy ?? Array.Empty<int>(), flies = flies });
        }
        if (rigged || d.done >= SlipGrowth.Furnished) Piece(ShipMade.WheelPiece, ShipMadeDecks.Wheel);
        bool yards = rigged || d.done >= 5, sails = rigged || d.done >= 7;
        foreach (var m in ShipPlan.Masts)
            if (SlipGrowth.Up(d, m.index))
            {
                Piece($"mast {m.index}", w => ShipMadeRig.Standing(w, d, m), m.index);
                if (yards) Piece($"yards {m.index}", w => ShipMadeRig.Yards(w, d, m), m.index, true);
                if (sails) Piece($"sails {m.index}", w => ShipMadeRig.Furled(w, d, m), m.index, true, true);
                if (rigged) Piece($"pennant {m.index}", w => ShipMadeRig.Pennant(w, m), m.index, false, false, null, true);
            }
        if (rigged || d.done >= 4)
            foreach (var (name, heldBy, lay) in ShipMadeRig.Stays()) Piece(name, lay, -1, false, false, heldBy);
        if (d.stage == ShipStage.DeckAndMasts && d.done >= 7) Piece("goose in the crane", w => ShipMadeHull.Greylag(w, d, GooseHangs, false));
        return all;
    }

    static void Hull(ShipWright w, ShipDress d)
    {
        ShipMadeHull.Keel(w, d);
        if (d.stage < ShipStage.DeckAndMasts) Frames(w, d);
        if (d.stage >= ShipStage.Ribs) ShipMadeHull.Planks(w, d);
        if (d.stage < ShipStage.Planks)
        {
            Ribbands(w, d);
            if (d.stage == ShipStage.Ribs) WayIn(w, d);
            return;
        }
        bool decked = d.Built(ShipStage.DeckAndMasts), whole = d.stage == ShipStage.SailsAndName;
        if (d.stage == ShipStage.Planks)
        {
            ShipMadeHull.SternBoards(w, d, -0.6f);
            if (d.done < 3) WayIn(w, d);
            if (d.done < 5) return;
        }
        ShipMadeHull.Castles(w, d);
        ShipMadeHull.Wales(w, d);
        float to = decked ? ShipPlan.Forecastle : Mathf.Lerp(ShipPlan.Break, ShipPlan.Forecastle, (d.done - 4) / 4f);
        ShipMadeDecks.Boards(w, d, "main deck", ShipPlan.Break, to, false);
        if (!decked) return;
        ShipMadeDecks.Boards(w, d, "wheel deck", ShipPlan.Stern + ShipPlan.Wall, ShipPlan.Break, false);
        ShipMadeDecks.Boards(w, d, "fore deck", ShipPlan.Forecastle, ShipPlan.ForeDeckEnd, false);
        ShipMadeDecks.Bulwarks(w, d);
        ShipMadeDecks.Rails(w, d);
        ShipMadeDecks.Stairs(w, d);
        ShipMadeDecks.Breaks(w, d);
        ShipMadeHull.PortsAndLids(w, d);
        ShipMadeHull.Stern(w, d);
        for (int m = 0; m < ShipPlan.Masts.Length; m++) if (!SlipGrowth.Up(d, m)) Partners(w, ShipPlan.Masts[m]);
        if (whole || d.done >= 4) ShipMadeRig.Pole(w);
        if (whole || d.done >= SlipGrowth.Furnished)
        {
            ShipMadeDecks.PinRails(w, d);
            ShipMadeDecks.Helm(w, d);
            ShipMadeDecks.Lamps(w, d);
            ShipMadeDecks.ForeDeck(w, d);
            ShipMadeThings.OnDeck(w, d);
        }
        if (whole || d.done >= 4) ShipMadeHull.Channels(w);
        if (whole || d.done >= 6) ShipMadeHull.Rudder(w);
        if (whole) ShipMadeHull.Greylag(w, d);
        else if (d.done >= 6) ShipMadeHull.Greylag(w, d, Vector3.zero, true, false);
    }

    public static Vector3[] FramePath(float z, float side, float top)
    {
        var path = new Vector3[10];
        for (int i = 0; i < path.Length; i++) path[i] = ShipMadeHull.Skin(z, Mathf.Lerp(0.02f, top, i / 9f), side, -FrameIn - 0.14f * Mathf.InverseLerp(6f, 12f, Mathf.Abs(z)));
        return path;
    }

    static float TopOf(ShipDress d, int n) => d.stage < ShipStage.Planks ? 1f + 0.05f * ShipWright.U(n, 31) : 1.02f;

    static void Frames(ShipWright w, ShipDress d)
    {
        int up = SlipGrowth.FramesUp(d);
        float least = 99f, most = -99f;
        for (int n = 0; n < up; n++)
        {
            float z = SlipGrowth.Frames[n];
            least = Mathf.Min(least, z);
            most = Mathf.Max(most, z);
            Frame(w, z, n, TopOf(d, n));
        }
        if (d.stage == ShipStage.Keel) return;
        float zt = ShipPlan.Stern - 0.02f;
        for (int k = 0; k < 5; k++)
        {
            float y = Mathf.Lerp(-2.6f, 2.2f, k / 4f), half = ShipParts.SternHalfAt(y) - 0.02f;
            w.Timber(Oak, new Vector3(-half, y, zt), new Vector3(half, y, zt), 0.16f, 0.2f, Vector3.up);
        }
        foreach (float side in new[] { -1f, 1f })
        {
            var path = new List<Vector3>();
            for (int i = 0; i <= 8; i++)
            {
                float y = Mathf.Lerp(HullPlan.BottomAt(ShipPlan.Lines, ShipPlan.Stern) + 0.05f, 2.9f, i / 8f);
                path.Add(new Vector3(side * (ShipParts.SternHalfAt(y) - 0.08f), y, zt));
            }
            w.Bent(Oak, path, _ => 0.18f, _ => 0.18f, Vector3.back);
        }
        if (d.stage == ShipStage.Planks && d.done >= 1) return;
        for (int k = 0; k < 11; k += d.stage == ShipStage.Ribs ? 3 : 2)
        {
            float z = Mathf.Lerp(-12.4f, 11f, k / 10f), y = ShipPlan.MainDeck + 0.12f, half = ShipPlan.Inside(z, y) - 0.06f;
            w.Timber(Pale, new Vector3(-half, y, z), new Vector3(half, y, z), 0.14f, 0.12f, Vector3.up);
        }
    }

    public static void Frame(ShipWright w, float z, int n, float top)
    {
        string look = n % 5 == 2 ? Pale : n % 7 == 3 ? Dark : Oak;
        foreach (float side in new[] { -1f, 1f })
            if (!SlipGrowth.InTheWay(z, side)) w.Bent(look, FramePath(z, side, top), _ => 0.17f, t => Mathf.Lerp(0.26f, 0.15f, t), Vector3.back);
        var floor = new List<Vector3>();
        for (int i = -4; i <= 4; i++) floor.Add(i == 0 ? new Vector3(0f, ShipMadeHull.Skin(z, 0.01f, 1f).y + 0.2f, z + 0.18f) : ShipMadeHull.Skin(z, 0.085f * Mathf.Abs(i), Mathf.Sign(i), -FrameIn) + Vector3.forward * 0.18f);
        w.Bent(n % 3 == 0 ? Pale : Oak, floor, _ => 0.17f, _ => 0.25f, Vector3.back);
    }

    static void Ribbands(ShipWright w, ShipDress d)
    {
        int up = SlipGrowth.FramesUp(d);
        if (up < 2) return;
        float from = 99f, to = -99f;
        for (int n = 0; n < up; n++)
        {
            from = Mathf.Min(from, SlipGrowth.Frames[n]);
            to = Mathf.Max(to, SlipGrowth.Frames[n]);
        }
        foreach (float g in new[] { 0.42f, 0.7f, 0.97f })
            foreach (float side in new[] { -1f, 1f })
            {
                if ((g + 0.03f) * ShipMadeHull.Strakes * 2f * 6f < SlipGrowth.PlanksOn(d)) continue;
                void Run(float a, float b)
                {
                    if (b - a < 0.3f) return;
                    var path = new List<Vector3>();
                    int parts = Mathf.Max(2, Mathf.CeilToInt((b - a) / 1.9f));
                    for (int i = 0; i <= parts; i++) path.Add(ShipMadeHull.Skin(Mathf.Lerp(a, b, i / (float)parts), g, side, -0.01f));
                    w.Bent(Pale, path, _ => 0.05f, _ => 0.15f, Vector3.up);
                }
                float edge = SlipGrowth.WayInHalf + 0.25f;
                if (side < 0f && g > 0.6f && from < SlipGrowth.WayInAt && to > SlipGrowth.WayInAt)
                {
                    Run(from - 0.2f, SlipGrowth.WayInAt - edge);
                    Run(SlipGrowth.WayInAt + edge, to + 0.2f);
                }
                else Run(from - 0.2f, to + 0.2f);
            }
    }

    public static readonly Vector3 LandingFrom = new(-3.35f, LandingHigh, SlipGrowth.WayInAt), RampTop = new(-1.75f, LandingHigh, 1.9f), RampFoot = new(-0.72f, WalkHigh, -3.3f);

    static void WayIn(ShipWright w, ShipDress d)
    {
        for (float z = -9.6f; z < 8.6f; z += 3.05f)
            for (int k = -1; k <= 1; k++) w.Timber(k == 0 ? Board : Pale, new Vector3(0.4f * k, WalkHigh - 0.03f, z + 0.1f * k), new Vector3(0.4f * k, WalkHigh - 0.03f, z + 3f + 0.1f * k), 0.38f, 0.06f, Vector3.up);
        for (float z = -9.4f; z < 8.6f; z += 1.52f) w.Box(Oak, new Vector3(0f, WalkHigh - 0.13f, z), new Vector3(1.9f, 0.14f, 0.16f));
        float x0 = -3.6f, x1 = -1.2f;
        for (int k = 0; k < 3; k++) w.Timber(k == 1 ? Board : Pale, new Vector3(x0, LandingHigh - 0.03f, SlipGrowth.WayInAt + 0.38f * (k - 1)), new Vector3(x1, LandingHigh - 0.03f, SlipGrowth.WayInAt + 0.38f * (k - 1)), 0.36f, 0.06f, Vector3.up);
        foreach (float x in new[] { x1 + 0.15f, x0 + 1.05f })
        {
            w.Timber(Oak, new Vector3(x, LandingHigh - 0.12f, SlipGrowth.WayInAt - 0.7f), new Vector3(x, LandingHigh - 0.12f, SlipGrowth.WayInAt + 0.7f), 0.12f, 0.12f, Vector3.up);
            foreach (float z in new[] { -0.6f, 0.6f }) w.Spar(CityLooks.OldLog, new Vector3(x, ShipMadeHull.Skin(SlipGrowth.WayInAt, 0.3f, -1f).y - 0.1f, SlipGrowth.WayInAt + z), new Vector3(x, LandingHigh - 0.06f, SlipGrowth.WayInAt + z), 0.13f, 0.11f, 6);
        }
        Ramp(w, RampTop, RampFoot, 0.8f, 9);
    }

    public static void Ramp(ShipWright w, Vector3 top, Vector3 foot, float wide, int cleats)
    {
        var way = (foot - top).normalized;
        var side = Vector3.Cross(Vector3.up, way).normalized;
        var up = Vector3.Cross(way, side).normalized;
        if (up.y < 0f) up = -up;
        for (int k = 0; k < 2; k++) w.Timber(k == 0 ? Board : Pale, top + side * (wide * (k - 0.5f) * 0.5f) - up * 0.03f, foot + side * (wide * (k - 0.5f) * 0.5f) - up * 0.03f, wide * 0.49f, 0.06f, up);
        foreach (float s in new[] { -1f, 1f }) w.Timber(Beam, top + side * s * wide * 0.36f - up * 0.13f, foot + side * s * wide * 0.36f - up * 0.13f, 0.1f, 0.14f, up);
        for (int k = 1; k < cleats; k++)
        {
            var at = Vector3.Lerp(top, foot, k / (float)cleats) + up * 0.02f;
            w.Timber(Oak, at - side * wide * 0.44f, at + side * wide * 0.44f, 0.05f, 0.04f, up, true, false);
        }
    }

    static void Partners(ShipWright w, ShipPlan.Mast m)
    {
        float half = m.diameter * 0.5f + 0.12f, y = ShipPlan.MainDeck + 0.05f;
        foreach (float s in new[] { -1f, 1f })
        {
            w.Box(Beam, new Vector3(s * half, y, m.z), new Vector3(0.16f, 0.14f, half * 2f + 0.16f));
            w.Box(Beam, new Vector3(0f, y, m.z + s * half), new Vector3(half * 2f, 0.14f, 0.16f));
        }
        w.Flat(CityLooks.Soot, new Vector3(-half, y - 0.03f, m.z - half), new Vector3(half, y - 0.03f, m.z - half), new Vector3(half, y - 0.03f, m.z + half), new Vector3(-half, y - 0.03f, m.z + half), Vector3.up);
    }

    static readonly Dictionary<string, string> bare = new()
    {
        [CityLooks.ShipGrey] = Oak, [CityLooks.ShipGreyDark] = Dark, [CityLooks.ShipCream] = Pale, [CityLooks.BillOrange] = Pale, [CityLooks.WarmPane] = CityLooks.Soot,
    };

    static readonly Dictionary<string, string>[] silver =
    {
        new() { [Pale] = Oak },
        new() { [Pale] = CityLooks.OldPlank, [Oak] = CityLooks.OldPlank },
        new() { [Pale] = CityLooks.HullBleached, [Oak] = CityLooks.OldPlank, [Dark] = CityLooks.OldPlank, [Board] = CityLooks.OldPlank },
    };

    static KitRecipe Looked(KitRecipe r, ShipDress d)
    {
        if (d.stage == ShipStage.Planks || d.stage == ShipStage.DeckAndMasts && d.done < 6) Repainted(r, bare);
        if (d.greyed > 0) Repainted(r, silver[Mathf.Min(d.greyed, silver.Length) - 1]);
        return r;
    }

    public static void Repainted(KitRecipe r, Dictionary<string, string> to)
    {
        for (int k = r.grown.Count - 1; k >= 0; k--)
        {
            var g = r.grown[k];
            if (!to.TryGetValue(g.look, out string look)) continue;
            r.grown.RemoveAt(k);
            var into = r.grown.Find(o => o.look == look && o.within == g.within && o.shown == g.shown);
            if (into == null)
            {
                r.grown.Add(g.Looked(look));
                continue;
            }
            int first = into.vertices.Count;
            for (int v = 0; v < g.vertices.Count; v++) GrownSkin.Lay(into.uvs, first + v, g.UvOf(v));
            into.vertices.AddRange(g.vertices);
            into.normals.AddRange(g.normals);
            foreach (int t in g.triangles) into.triangles.Add(first + t);
        }
    }
}
