using System;
using System.Collections.Generic;
using UnityEngine;

// The hull of the ship made as a home (ShipMade): her planks laid strake by strake on the plan's own lines (ShipParts.SectionAt), each lapped over the one below and its joints broken, cut round every oar port, porthole and window; tar below and at her wales, oak between, a cream band where her oars come out, goose grey on her castles; the greylag at her bow with its neck stretched out under the pole and its wings folded back along her sides, its tail fanned over her stern; her stern's carved arch with her windows in it, her name, her lanterns and her rudder; and on the slip the keel, the ribs and the planks as they close.
public static class ShipMadeHull
{
    public const int Strakes = 24, PortBand = 2;
    public const float Lap = 0.022f, Thick = 0.08f, EndZ = 13.65f, FeatherProud = 0.05f;
    const string Tar = CityLooks.ShipTar, Oak = CityLooks.ShipOak, Dark = CityLooks.ShipOakDark, Pale = CityLooks.ShipOakPale, Grey = CityLooks.ShipGrey, GreyDark = CityLooks.ShipGreyDark, Cream = CityLooks.ShipCream, Orange = CityLooks.BillOrange;

    static readonly Dictionary<int, Vector2[]> kept = new();

    static Vector2[] SectionOf(float z)
    {
        int key = Mathf.RoundToInt(z * 1000f);
        lock (kept)
        {
            if (kept.TryGetValue(key, out var s)) return s;
            s = new Vector2[Strakes + 1];
            float top = ShipParts.Sheer(z);
            for (int k = 0; k <= Strakes; k++) s[k] = ShipParts.SectionAt(z, k / (float)Strakes, top);
            return kept[key] = s;
        }
    }

    public static Vector3 Skin(float z, float g, float side, float proud = 0f)
    {
        Vector3 At(float zz, float gg)
        {
            if (gg >= 1f)
            {
                float y = ShipParts.Sheer(zz) + (gg - 1f) * 4f;
                return new Vector3(side * ShipParts.Half(zz), y, zz);
            }
            var s = SectionOf(zz);
            float f = Mathf.Clamp(gg, 0f, 0.99999f) * Strakes;
            int k = (int)f;
            var p = Vector2.Lerp(s[k], s[k + 1], f - k);
            return new Vector3(side * p.x, p.y, zz);
        }
        var at = At(z, g);
        if (proud == 0f) return at;
        return at + Out(z, g, side) * proud;
    }

    public static Vector3 Out(float z, float g, float side)
    {
        float z0 = Mathf.Max(ShipPlan.Stern, z - 0.25f), z1 = Mathf.Min(EndZ, z + 0.25f), g0 = Mathf.Max(0.01f, g - 0.03f), g1 = g + 0.03f;
        var n = Vector3.Cross(Skin(z1, g, side) - Skin(z0, g, side), Skin(z, g1, side) - Skin(z, g0, side)).normalized;
        return n.x * side < 0f || (Mathf.Abs(n.x) < 0.05f && n.y > 0f) ? -n : n;
    }

    public static Vector3 SideAt(float z, float y, float side, float proud = 0f)
    {
        float sheer = ShipParts.Sheer(z);
        if (y >= sheer) return Skin(z, 1f + (y - sheer) / 4f, side, proud);
        float lo = 0f, hi = 1f;
        for (int i = 0; i < 18; i++)
        {
            float m = (lo + hi) * 0.5f;
            if (Skin(z, m, side).y < y) lo = m;
            else hi = m;
        }
        return Skin(z, lo, side, proud);
    }

    public readonly struct Hole
    {
        public readonly float z, y, wide, high;

        public Hole(float z, float y, float wide, float high)
        {
            this.z = z;
            this.y = y;
            this.wide = wide;
            this.high = high;
        }
    }

    public static readonly List<Hole> Holes = AllHoles();

    static List<Hole> AllHoles()
    {
        var all = new List<Hole>();
        foreach (var p in ShipPlan.OarPorts())
            if (p.x > 0f) all.Add(new Hole(p.z, p.y, ShipPlan.PortWide, ShipPlan.PortHigh));
        foreach (var p in ShipPlan.Portholes)
            if (p.middle.x > 0f) all.Add(new Hole(p.middle.z, p.middle.y, p.wide * ShipParts.PortholeCut, p.high * ShipParts.PortholeCut));
        return all;
    }

    static List<float> Stations(float from, float to, float step, Func<Hole, bool> met)
    {
        var at = new List<float>();
        int n = Mathf.Max(1, Mathf.CeilToInt((to - from) / step));
        for (int i = 0; i <= n; i++) at.Add(Mathf.Lerp(from, to, i / (float)n));
        foreach (var h in Holes)
            if (met(h))
                foreach (float e in new[] { h.z - h.wide * 0.5f, h.z + h.wide * 0.5f })
                    if (e > from && e < to)
                    {
                        at.RemoveAll(v => Mathf.Abs(v - e) < 0.12f && v != from && v != to && !Edge(v));
                        at.Add(e);
                    }
        at.Sort();
        return at;
    }

    static bool Edge(float z)
    {
        foreach (var h in Holes) if (Mathf.Abs(Mathf.Abs(z - h.z) - h.wide * 0.5f) < 1e-4f) return true;
        return false;
    }

    static float GAt(float z, int k) => k / (float)Strakes;

    public static int StrakeAt(float y)
    {
        for (int k = 0; k < Strakes; k++) if (SectionOf(0f)[k + 1].y >= y) return k;
        return Strakes - 1;
    }

    public static readonly int WaterStrake = StrakeAt(ShipPlan.Waterline + 0.12f), PortStrake = StrakeAt(ShipPlan.LowerDeck + ShipPlan.PortRise);

    static string Tone(ShipDress d, int k, int piece)
    {
        if (d.onSlip) return SlipGrowth.Tone(d, k, piece);
        float u = ShipWright.U(k * 97 + piece, 5);
        if (k <= WaterStrake) return Tar;
        if (k == PortStrake || k == PortStrake + 1) return d.Worn && u < 0.16f ? Pale : Cream;
        if (k == PortStrake - 1 || k == PortStrake + 2) return Tar;
        if (k >= Strakes - 1) return GreyDark;
        if (!d.Worn) return u < 0.3f ? Pale : Oak;
        return u < 0.12f ? Pale : u < 0.34f ? Dark : Oak;
    }

    public static bool Laid(ShipDress d, int k, float z)
    {
        if (d.stage >= ShipStage.DeckAndMasts) return true;
        if (d.stage < ShipStage.Planks) return false;
        float gap = Mathf.Abs(ShipWright.U(k, 9) * 9f - 4f);
        return k < 13 || (k < 17 && Mathf.Abs(z - gap + 1.5f) > 3.2f - (17 - k) * 0.5f) || k == Strakes - 1;
    }

    public static void Lay(ShipWright w, ShipDress d)
    {
        Keel(w, d);
        if (d.stage == ShipStage.Keel) return;
        if (d.stage < ShipStage.DeckAndMasts) Ribs(w, d);
        if (d.stage < ShipStage.Planks) return;
        Planks(w, d);
        if (d.stage < ShipStage.DeckAndMasts) return;
        Castles(w, d);
        Wales(w, d);
        PortsAndLids(w, d);
        Stern(w, d);
        Greylag(w, d);
        Rudder(w);
        Channels(w);
    }

    internal static void Keel(ShipWright w, ShipDress d)
    {
        string look = d.stage < ShipStage.DeckAndMasts ? Pale : Tar;
        float half = ShipPlan.Length * 0.5f * ShipPlan.KeelLength;
        var path = new List<Vector3>();
        for (int i = 0; i <= 12; i++)
        {
            float z = Mathf.Lerp(-half, half, i / 12f);
            float deep = Mathf.Lerp(ShipPlan.KeelDepth, ShipParts.KeelEnds, Mathf.Pow(Mathf.Abs(z) / half, 2f));
            path.Add(new Vector3(0f, HullPlan.BottomAt(ShipPlan.Lines, z) - deep * 0.5f, z));
        }
        w.Bent(look, path, _ => ShipParts.Keel, t => Mathf.Lerp(ShipPlan.KeelDepth, ShipParts.KeelEnds, Mathf.Pow(Mathf.Abs(2f * t - 1f), 2f)), Vector3.up);
        var stem = new List<Vector3>();
        for (int i = 0; i <= 12; i++) stem.Add(ShipParts.StemLine(i / 12f));
        w.Bent(d.stage < ShipStage.DeckAndMasts ? Pale : Dark, stem, t => ShipParts.StemThick * Mathf.Lerp(0.9f, 0.75f, t), t => ShipParts.StemDeep * (1f + 0.25f * Mathf.Sin(Mathf.PI * t)), Vector3.back);
        var foot = path[0];
        float z0 = ShipPlan.Stern - 0.12f;
        w.Timber(look, foot, new Vector3(0f, HullPlan.BottomAt(ShipPlan.Lines, ShipPlan.Stern), z0), ShipParts.StemThick, 0.3f, Vector3.right);
        w.Timber(look, new Vector3(0f, HullPlan.BottomAt(ShipPlan.Lines, ShipPlan.Stern) - 0.05f, z0), new Vector3(0f, d.stage < ShipStage.DeckAndMasts ? 0.4f : -1.05f, z0), ShipParts.StemThick * 0.9f, 0.26f, Vector3.right);
        if (d.stage >= ShipStage.DeckAndMasts) return;
        w.Bent(Oak, path.ConvertAll(p => p + Vector3.up * (ShipPlan.KeelDepth * 0.5f + 0.12f)), _ => 0.24f, _ => 0.2f, Vector3.up);
        w.Timber(Oak, new Vector3(0f, -3.2f, -10.6f), new Vector3(0f, HullPlan.BottomAt(ShipPlan.Lines, ShipPlan.Stern) + 0.35f, ShipPlan.Stern + 0.1f), 0.2f, 0.5f, Vector3.up);
        w.Timber(Oak, new Vector3(0f, -4.2f, 10.2f), ShipParts.StemLine(0.45f) + Vector3.back * 0.35f, 0.2f, 0.45f, Vector3.up);
    }

    static void Ribs(ShipWright w, ShipDress d)
    {
        float step = 0.72f;
        int n = 0;
        for (float z = ShipPlan.Stern + 0.1f; z < 12.9f; z += step, n++)
            foreach (float side in new[] { -1f, 1f })
            {
                var path = new List<Vector3>();
                float top = d.stage == ShipStage.Ribs ? 1f + 0.05f * ShipWright.U(n, 31) : 1.03f;
                for (int i = 0; i <= 9; i++) path.Add(Skin(z, Mathf.Lerp(0.02f, top, i / 9f), side, -0.17f));
                w.Bent(n % 5 == 2 ? Pale : Oak, path, t => 0.17f, t => Mathf.Lerp(0.26f, 0.15f, t), Vector3.back, true);
            }
        foreach (float g in new[] { 0.42f, 0.98f })
            foreach (float side in new[] { -1f, 1f })
            {
                var path = new List<Vector3>();
                for (int i = 0; i <= 14; i++) path.Add(Skin(Mathf.Lerp(ShipPlan.Stern, 13.2f, i / 14f), g, side, g > 0.9f || d.stage == ShipStage.Planks ? -0.28f : 0.03f));
                w.Bent(Pale, path, _ => 0.05f, _ => 0.16f, Vector3.up);
            }
        for (int k = 0; k < 11; k++)
        {
            float z = Mathf.Lerp(-12.4f, 11f, k / 10f), y = ShipPlan.MainDeck - ShipPlan.DeckThick - 0.05f, half = ShipPlan.Inside(z, y) - 0.06f;
            if (d.stage == ShipStage.Ribs && k % 3 != 0) continue;
            w.Timber(Oak, new Vector3(-half, y, z), new Vector3(half, y, z), 0.2f, 0.18f, Vector3.up);
        }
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
    }

    static bool Meets(int k, Hole h)
    {
        float zz = h.z;
        var s = SectionOf(zz);
        return s[k].y < h.y + h.high * 0.5f - 0.005f && s[k + 1].y > h.y - h.high * 0.5f + 0.005f;
    }

    public static int PieceAt(int k, float z)
    {
        float joint = 5f + 1.4f * ShipWright.U(k, 1), shift = joint * ShipWright.U(k, 2);
        return Mathf.FloorToInt((z + 20f + shift) / joint);
    }

    internal static void Planks(ShipWright w, ShipDress d)
    {
        foreach (float side in new[] { -1f, 1f })
            for (int k = 0; k < Strakes; k++)
            {
                float step = k < 5 ? 2.8f : 1.15f;
                var at = Stations(ShipPlan.Stern, EndZ, step, h => Meets(k, h));
                foreach (float z in new[] { 12.9f, 13.3f }) at.Add(z);
                if (d.onSlip && side < 0f && !d.Built(ShipStage.DeckAndMasts)) at.AddRange(SlipGrowth.WayInEdges);
                at.Sort();
                for (int i = 1; i <= at.Count; i++)
                {
                    bool last = i == at.Count;
                    float z0 = at[i - 1], z1 = last ? EndZ + 0.4f : at[i], mid = (z0 + z1) * 0.5f;
                    if (!last && z1 - z0 < 0.003f) continue;
                    int piece = PieceAt(k, mid) + (side > 0f ? 50 : 0), key = k * 131 + piece * 7;
                    if (d.onSlip ? !SlipGrowth.Planked(d, k, side, piece, mid) : !Laid(d, k, mid)) continue;
                    string look = !d.onSlip && d.stage < ShipStage.DeckAndMasts ? ShipWright.U(key, 4) < 0.4f ? Pale : Oak : Tone(d, k, piece);
                    float g0 = k / (float)Strakes, g1 = (k + 1) / (float)Strakes;
                    Vector3 P(bool far, float f, float proud)
                    {
                        if (far && last)
                        {
                            var e = Skin(EndZ, Mathf.Lerp(g0, g1, f), 1f);
                            var q = ShipParts.AtStem(e.y, side);
                            return q + new Vector3(side * proud, 0f, 0f);
                        }
                        return Skin(far ? z1 : z0, Mathf.Lerp(g0, g1, f), side, proud);
                    }
                    float cut0 = 0f, cut1 = 0f;
                    foreach (var h in Holes)
                    {
                        if (last || Mathf.Abs(mid - h.z) > h.wide * 0.5f || !Meets(k, h)) continue;
                        float lo = P(false, 0f, 0f).y, hi = P(false, 1f, 0f).y;
                        cut0 = Mathf.Clamp01((h.y - h.high * 0.5f - lo) / (hi - lo));
                        cut1 = Mathf.Clamp01((h.y + h.high * 0.5f - lo) / (hi - lo));
                    }
                    void Part(float f0, float f1)
                    {
                        if (f1 - f0 < 0.02f) return;
                        float p0 = Lap * (1f - f0), p1 = Lap * (1f - f1);
                        Vector3 a = P(false, f0, p0), b = P(true, f0, p0), c = P(true, f1, p1), e = P(false, f1, p1);
                        Vector3 na = Out(z0, Mathf.Lerp(g0, g1, f0), side), nb = Out(Mathf.Min(EndZ, z1), Mathf.Lerp(g0, g1, f0), side), nc = Out(Mathf.Min(EndZ, z1), Mathf.Lerp(g0, g1, f1), side), ne = Out(z0, Mathf.Lerp(g0, g1, f1), side);
                        var tilt = Vector3.up * 0.06f;
                        w.Quad(look, a, b, c, e, ShipWright.Uv(look, key, z0, f0), ShipWright.Uv(look, key, z1, f0), ShipWright.Uv(look, key, z1, f1), ShipWright.Uv(look, key, z0, f1), (na + nc) * 0.5f, (na + tilt).normalized, (nb + tilt).normalized, (nc + tilt).normalized, (ne + tilt).normalized);
                        if (f0 <= 0f && (k > WaterStrake || d.onSlip)) w.Quad(look, a, b, P(true, f0, -0.07f), P(false, f0, -0.07f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, Vector3.down);
                        if ((d.onSlip ? d.InsideSeen : d.stage < ShipStage.DeckAndMasts) && k > (d.onSlip ? 0 : 6)) w.Quad(look, P(false, f0, -0.06f), P(true, f0, -0.06f), P(true, f1, -0.06f), P(false, f1, -0.06f), ShipWright.Uv(look, key, z0, f0), ShipWright.Uv(look, key, z1, f0), ShipWright.Uv(look, key, z1, f1), ShipWright.Uv(look, key, z0, f1), -na);
                    }
                    if (cut1 > cut0)
                    {
                        Part(0f, cut0);
                        Part(cut1, 1f);
                    }
                    else Part(0f, 1f);
                }
            }
        if (!d.onSlip && d.stage < ShipStage.DeckAndMasts) SternBoards(w, d, d.stage == ShipStage.Planks ? -0.6f : 9f);
    }

    internal static void SternBoards(ShipWright w, ShipDress d, float to)
    {
        float z = ShipPlan.Stern - 0.05f, bottom = HullPlan.BottomAt(ShipPlan.Lines, ShipPlan.Stern), top = Mathf.Min(to, ShipParts.CastleTop(ShipPlan.Stern));
        int rows = Mathf.CeilToInt((top - bottom) / 0.3f);
        for (int j = 0; j < rows; j++)
        {
            float y0 = Mathf.Lerp(bottom, top, j / (float)rows), y1 = Mathf.Lerp(bottom, top, (j + 1) / (float)rows), mid = (y0 + y1) * 0.5f;
            var cuts = new List<(float, float)>();
            foreach (var o in ShipPlan.SternWindows)
                if (mid > o.middle.y - o.high * 0.5f && mid < o.middle.y + o.high * 0.5f) cuts.Add((o.middle.x - o.wide * 0.5f, o.middle.x + o.wide * 0.5f));
            float at = -9f;
            void Board(float x0, float x1)
            {
                float a0 = Mathf.Max(x0, -ShipParts.SternHalfAt(y0)), a1 = Mathf.Min(x1, ShipParts.SternHalfAt(y0)), b0 = Mathf.Max(x0, -ShipParts.SternHalfAt(y1)), b1 = Mathf.Min(x1, ShipParts.SternHalfAt(y1));
                if (a1 - a0 < 0.01f && b1 - b0 < 0.01f) return;
                int key = j * 17 + (int)(x0 * 3f) + 900;
                string look = d.stage < ShipStage.DeckAndMasts ? Oak : y1 < ShipPlan.Waterline + 0.35f ? Tar : y1 < -1f ? (j % 3 == 1 ? Dark : Oak) : y1 < 0.05f ? GreyDark : Grey;
                w.Quad(look, new Vector3(a0, y0, z - Lap), new Vector3(a1, y0, z - Lap), new Vector3(b1, y1, z), new Vector3(b0, y1, z), ShipWright.Uv(look, key, a0, 0f), ShipWright.Uv(look, key, a1, 0f), ShipWright.Uv(look, key, b1, 1f), ShipWright.Uv(look, key, b0, 1f), Vector3.back);
                w.Quad(look, new Vector3(a0, y0, z - Lap), new Vector3(a1, y0, z - Lap), new Vector3(a1, y0, z + 0.02f), new Vector3(a0, y0, z + 0.02f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, Vector3.down);
            }
            foreach (var (from, till) in cuts)
            {
                Board(at, from);
                at = till;
            }
            Board(at, 9f);
        }
    }

    internal static void Castles(ShipWright w, ShipDress d)
    {
        foreach (float side in new[] { -1f, 1f })
            foreach (var (from, to) in new[] { (ShipPlan.Stern, ShipPlan.Break), (ShipPlan.Forecastle, EndZ) })
            {
                const int rows = 9;
                var at = Stations(from, to, 0.95f, h => h.y > ShipPlan.MainDeck);
                for (int i = 1; i < at.Count; i++)
                    for (int j = 0; j < rows; j++)
                    {
                        float a = at[i - 1], b = at[i], mid = (a + b) * 0.5f;
                        float Y(float z, float f) => Mathf.Lerp(ShipParts.Sheer(z), Mathf.Max(ShipParts.Sheer(z) + 0.01f, ShipParts.CastleTop(z)), f);
                        float High(float z) => ShipParts.CastleTop(z) - ShipParts.Sheer(z);
                        if (High(mid) < 0.05f) continue;
                        int count = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(High(a), High(b)) / 0.3f));
                        if (j >= count) continue;
                        float f0 = j / (float)count, f1 = (j + 1) / (float)count;
                        int key = 3000 + j * 41 + Mathf.FloorToInt((mid + 30f + j * 1.3f) / 3.1f);
                        string look = ShipWright.U(key, 3) < (d.Worn ? 0.22f : 0f) ? GreyDark : Grey;
                        void Part(float q0, float q1)
                        {
                            if (q1 - q0 < 0.02f) return;
                            Vector3 P(float z, float q, float proud) => new Vector3(side * (ShipParts.Half(z) + proud), Y(z, q), z);
                            float l0 = Lap * (1f - (q0 - f0) / (f1 - f0)), l1 = Lap * (1f - (q1 - f0) / (f1 - f0));
                            var out_ = Vector3.right * side;
                            Vector3 na = new Vector3(side, 0.05f, -(ShipParts.Half(a + 0.2f) - ShipParts.Half(a - 0.2f)) / 0.4f).normalized, nb = new Vector3(side, 0.05f, -(ShipParts.Half(b + 0.2f) - ShipParts.Half(b - 0.2f)) / 0.4f).normalized;
                            w.Quad(look, P(a, q0, l0), P(b, q0, l0), P(b, q1, l1), P(a, q1, l1), ShipWright.Uv(look, key, a, 0f), ShipWright.Uv(look, key, b, 0f), ShipWright.Uv(look, key, b, 1f), ShipWright.Uv(look, key, a, 1f), out_, na, nb, nb, na);
                            w.Flat(Tar, P(a, q0, -0.03f), P(b, q0, -0.03f), P(b, q1, -0.03f), P(a, q1, -0.03f), -out_);
                            if (q0 <= f0) w.Quad(look, P(a, q0, l0), P(b, q0, l0), P(b, q0, -0.06f), P(a, q0, -0.06f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, Vector3.down);
                        }
                        float lo = 2f, hi = -1f;
                        foreach (var h in Holes)
                            if (h.y > ShipPlan.MainDeck && Mathf.Abs(mid - h.z) < h.wide * 0.5f)
                            {
                                float y0 = Y(mid, f0), y1 = Y(mid, f1);
                                lo = f0 + (f1 - f0) * Mathf.Clamp01((h.y - h.high * 0.5f - y0) / (y1 - y0));
                                hi = f0 + (f1 - f0) * Mathf.Clamp01((h.y + h.high * 0.5f - y0) / (y1 - y0));
                            }
                        if (hi > lo)
                        {
                            Part(f0, lo);
                            Part(hi, f1);
                        }
                        else Part(f0, f1);
                    }
            }
    }

    static void Rail(ShipWright w, string look, float side, Func<float, float> y, float from, float to, float wide, float high, float step = 1.2f, float proud = 0f)
    {
        var path = new List<Vector3>();
        int n = Mathf.Max(1, Mathf.CeilToInt((to - from) / step));
        for (int i = 0; i <= n; i++)
        {
            float z = Mathf.Lerp(from, to, i / (float)n);
            path.Add(SideAt(z, y(z), side, proud));
        }
        w.Bent(look, path, _ => wide, _ => high, Vector3.up);
    }

    internal static void Wales(ShipWright w, ShipDress d)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            foreach (int k in new[] { PortStrake - 1, PortStrake + 2 })
            {
                var path = new List<Vector3>();
                for (int i = 0; i <= 26; i++) path.Add(Skin(Mathf.Lerp(ShipPlan.Stern, EndZ, i / 26f), (k + 0.5f) / Strakes, side, 0.035f));
                path.Add(ShipParts.AtStem(Skin(EndZ, (k + 0.5f) / Strakes, side).y, side) + Vector3.right * side * 0.03f);
                w.Bent(Tar, path, _ => 0.15f, _ => 0.17f, Vector3.up);
            }
            Rail(w, Cream, side, z => ShipParts.Sheer(z) - 0.02f, ShipPlan.Stern, EndZ, 0.08f, 0.07f, 1f, 0.03f);
        }
    }

    internal static void PortsAndLids(ShipWright w, ShipDress d)
    {
        foreach (float side in new[] { -1f, 1f })
            foreach (var h in Holes)
            {
                bool oar = h.y < ShipPlan.MainDeck;
                float hz = h.wide * 0.5f, hy = h.high * 0.5f, deep = oar ? 0.2f : 0.16f;
                Vector3 P(float dz, float dy, float proud) => SideAt(h.z + dz, h.y + dy, side, 0f) + Vector3.right * (side * proud);
                foreach (var (a, b, toward) in new[] { (new Vector2(-hz, -hy), new Vector2(hz, -hy), Vector3.up), (new Vector2(-hz, hy), new Vector2(hz, hy), Vector3.down), (new Vector2(-hz, -hy), new Vector2(-hz, hy), Vector3.forward), (new Vector2(hz, -hy), new Vector2(hz, hy), Vector3.back) })
                    w.Flat(oar ? Tar : Orange, P(a.x, a.y, 0.03f), P(b.x, b.y, 0.03f), P(b.x, b.y, -deep), P(a.x, a.y, -deep), toward);
                if (!oar)
                {
                    var ring = new List<Vector3>();
                    for (int i = 0; i <= 14; i++)
                    {
                        float a = 2f * Mathf.PI * i / 14f;
                        ring.Add(P(Mathf.Cos(a) * h.wide * 0.72f, Mathf.Sin(a) * h.high * 0.72f, 0.03f));
                    }
                    w.Spar(CityLooks.Copper, ring, _ => 0.05f, 5, false);
                    continue;
                }
                foreach (float dz in new[] { -hz - 0.035f, hz + 0.035f }) w.Timber(Tar, P(dz, -hy - 0.05f, 0.03f), P(dz, hy + 0.05f, 0.03f), 0.07f, 0.06f, Vector3.right, false);
                w.Timber(Tar, P(-hz - 0.07f, -hy - 0.04f, 0.04f), P(hz + 0.07f, -hy - 0.04f, 0.04f), 0.09f, 0.06f, Vector3.up, false);
                Vector3 hinge = P(0f, hy + 0.05f, 0.05f), way = new Vector3(side * 0.93f, 0.37f, 0f).normalized, along = (P(hz, 0f, 0f) - P(-hz, 0f, 0f)).normalized;
                w.Box(ShipWright.U(Mathf.RoundToInt(h.z * 10f), 8) < 0.2f && d.Worn ? Pale : Cream, hinge + way * 0.17f, new Vector3(0.33f, 0.035f, 0.32f), Quaternion.LookRotation(along, Vector3.Cross(along, way)));
Vector3 below = Vector3.Cross(along, way).normalized * -Mathf.Sign(Vector3.Cross(along, way).y) * 0.02f, across = along * 0.13f;
                w.Flat(Orange, hinge + way * 0.03f - across + below, hinge + way * 0.03f + across + below, hinge + way * 0.31f + across + below, hinge + way * 0.31f - across + below, Vector3.down);
                if (Mathf.RoundToInt((h.z - ShipPlan.PortsFrom) / ShipPlan.PortSpacing) % 2 == 0) w.Rope(hinge + way * 0.3f, P(0f, hy + 0.42f, 0.03f), 0f, 0.018f);
            }
    }

    internal static void Channels(ShipWright w)
    {
        foreach (var l in ShipPlan.Ladders)
        {
            float z = l.foot.z, y = ShipParts.SideTop(z) - 0.1f, half = ShipParts.Half(z);
            w.Box(GreyDark, new Vector3(l.side * (half + 0.11f), y, z), new Vector3(0.24f, 0.07f, 1.3f));
            foreach (float dz in new[] { -0.45f, 0f, 0.45f })
                w.Rope(new Vector3(l.side * (half + 0.17f), y, z + dz), SideAt(z + dz, y - 0.75f, l.side, 0.05f), 0f, 0.035f, 1, CityLooks.Soot);
        }
    }

    internal static void Rudder(ShipWright w)
    {
        float z = ShipPlan.Stern - 0.36f, bottom = HullPlan.BottomAt(ShipPlan.Lines, ShipPlan.Stern) - 0.3f;
        for (int k = 0; k < 3; k++)
        {
            float off = 0.27f * k;
            w.Timber(k == 1 ? CityLooks.ShipOakDark : Tar, new Vector3(0f, bottom - 0.05f * k, z - off), new Vector3(0f, (k == 0 ? -1.02f : -1.35f) - 0.5f * k, z - off * 0.75f), 0.27f, 0.13f, Vector3.right);
        }
        foreach (float y in new[] { -2.6f, -1.6f }) w.Box(CityLooks.Soot, new Vector3(0f, y, z - 0.12f), new Vector3(0.2f, 0.09f, 0.7f));
    }

    internal static void Stern(ShipWright w, ShipDress d)
    {
        SternBoards(w, d, 9f);
        float z = ShipPlan.Stern - 0.05f, top = ShipParts.CastleTop(ShipPlan.Stern), half = ShipParts.Half(ShipPlan.Stern);
        foreach (float side in new[] { -1f, 1f })
        {
            var path = new List<Vector3>();
            for (int i = 0; i <= 9; i++)
            {
                float y = Mathf.Lerp(-3.3f, top + 0.1f, i / 9f);
                path.Add(new Vector3(side * (ShipParts.SternHalfAt(y) + 0.02f), y, z - 0.03f));
            }
            w.Bent(Tar, path, _ => 0.2f, _ => 0.2f, Vector3.back);
        }
        foreach (var (y, tall, deep, look) in new[] { (0.2f, 0.12f, 0.24f, Cream), (1.47f, 0.1f, 0.22f, Cream), (-1f, 0.14f, 0.14f, Tar) })
        {
            float h = ShipParts.SternHalfAt(y) + 0.06f;
            w.Box(look, new Vector3(0f, y, z - deep * 0.5f), new Vector3(h * 2f, tall, deep));
        }
        for (int k = 0; k < 9; k++)
        {
            float x = Mathf.Lerp(-1.95f, 1.95f, k / 8f);
            w.Bent(Orange, new[] { new Vector3(x, 0.13f, z - 0.2f), new Vector3(x, 0.02f, z - 0.15f), new Vector3(x, -0.12f, z - 0.03f) }, t => 0.1f * (1f - 0.4f * t), _ => 0.08f, Vector3.back);
        }
        foreach (var o in ShipPlan.SternWindows) Window(w, o, z);
        for (int k = 0; k < 5; k++)
        {
            float x = Mathf.Lerp(-1.8f, 1.8f, k / 4f);
            w.Turned(Orange, new Vector3(x, 0.27f, z - 0.12f), 1.15f, 0.12f);
        }
        Skein(w, z);
        ShipMadeThings.Letters(w, d.Built(ShipStage.SailsAndName) ? d.name : "", new Vector3(0f, -0.62f, z - 0.045f), Vector3.right, Vector3.up, 0.42f, 0.07f, Cream);
        Tail(w, top, z);
    }

    static void Window(ShipWright w, ShipPlan.Opening o, float z)
    {
        float hx = o.wide * 0.5f, hy = o.high * 0.5f, y = o.middle.y, x = o.middle.x;
        w.g.Of(CityLooks.WarmPane);
        w.Flat(CityLooks.WarmPane, new Vector3(x - hx, y - hy, z + 0.03f), new Vector3(x + hx, y - hy, z + 0.03f), new Vector3(x + hx, y + hy, z + 0.03f), new Vector3(x - hx, y + hy, z + 0.03f), Vector3.back);
        foreach (float s in new[] { -1f, 1f })
        {
            w.Box(Cream, new Vector3(x + s * hx, y, z - 0.03f), new Vector3(0.07f, o.high + 0.12f, 0.1f));
            w.Box(Cream, new Vector3(x, y + s * hy, z - 0.03f), new Vector3(o.wide + 0.1f, 0.07f, 0.1f));
        }
        w.Box(Cream, new Vector3(x, y, z - 0.01f), new Vector3(0.03f, o.high, 0.04f));
        foreach (float t in new[] { -0.17f, 0.17f }) w.Box(Cream, new Vector3(x, y + o.high * t, z - 0.01f), new Vector3(o.wide, 0.03f, 0.04f));
    }

    static void Skein(ShipWright w, float z)
    {
        for (int k = -3; k <= 3; k++)
        {
            float x = k * 0.52f, y = 2.42f - 0.13f * Mathf.Abs(k), s = 0.23f - 0.02f * Mathf.Abs(k);
            foreach (float side in new[] { -1f, 1f })
                w.Bent(Cream, new[] { new Vector3(x, y, z - 0.05f), new Vector3(x + side * s * 0.5f, y + s * 0.42f, z - 0.06f), new Vector3(x + side * s * 1.05f, y + s * 0.28f, z - 0.05f) }, t => 0.05f, t => Mathf.Lerp(0.075f, 0.02f, t), Vector3.up);
        }
    }

    static void Tail(ShipWright w, float top, float z)
    {
        for (int layer = 0; layer < 2; layer++)
        {
            int n = layer == 0 ? 11 : 8;
            for (int k = 0; k < n; k++)
            {
                float t = n == 1 ? 0f : 2f * k / (n - 1f) - 1f, a = t * (layer == 0 ? 58f : 46f) * Mathf.Deg2Rad, long_ = layer == 0 ? 2.05f - 0.55f * t * t : 1.15f - 0.25f * t * t;
                var foot = new Vector3(t * 1.35f, top - 0.32f, z - 0.03f - 0.07f * layer);
                var way = new Vector3(Mathf.Sin(a), Mathf.Cos(a), -0.24f).normalized;
                Feather(w, foot, way, Vector3.back, long_, 0.2f, layer == 0 ? k % 2 == 0 ? Grey : GreyDark : Cream, layer == 0 ? Cream : Grey);
            }
        }
        w.Box(Orange, new Vector3(0f, top - 0.28f, z - 0.14f), new Vector3(3.2f, 0.16f, 0.16f));
    }

    static void Feather(ShipWright w, Vector3 foot, Vector3 way, Vector3 facing, float long_, float half, string look, string tip)
    {
        var side = Vector3.Cross(way, facing).normalized;
        facing = Vector3.Cross(side, way).normalized;
        float[] at = { 0f, 0.3f, 0.62f, 0.82f, 0.94f, 1f }, wide = { 0.35f, 0.85f, 1f, 0.92f, 0.6f, 0.12f };
        int key = w.Next();
        foreach (float s in new[] { 1f, -1f })
            for (int i = 1; i < at.Length; i++)
                foreach (float h in new[] { -1f, 1f })
                {
                    Vector3 P(int j, float x) => foot + way * (long_ * at[j]) + side * (x * half * wide[j]) + facing * (s * (0.035f - 0.02f * Mathf.Abs(x)));
                    string l = i >= 4 ? tip : look;
                    w.Quad(l, P(i - 1, 0f), P(i, 0f), P(i, h), P(i - 1, h), ShipWright.Uv(l, key, at[i - 1] * long_, 0.5f), ShipWright.Uv(l, key, at[i] * long_, 0.5f), ShipWright.Uv(l, key, at[i] * long_, 0.5f + 0.5f * h), ShipWright.Uv(l, key, at[i - 1] * long_, 0.5f + 0.5f * h), facing * s);
                }
    }

    internal static void Greylag(ShipWright w, ShipDress d) => Greylag(w, d, Vector3.zero, true);

    internal static void Greylag(ShipWright w, ShipDress d, Vector3 by, bool wings, bool neck = true)
    {
        if (wings) foreach (float side in new[] { -1f, 1f }) Wing(w, side);
        if (!neck) return;
        Vector3 At(float x, float y, float z) => new Vector3(x, y, z) + by;
        var g = w.g;
        var path = new[] { At(0f, -0.35f, 13.35f), At(0f, 0.3f, 13.75f), At(0f, 0.92f, 14.3f), At(0f, 1.42f, 15.0f), At(0f, 1.78f, 15.75f), At(0f, 2.02f, 16.5f), At(0f, 2.12f, 17.0f), At(0f, 2.1f, 17.3f) };
        float[] fat = { 0.3f, 0.62f, 0.5f, 0.34f, 0.24f, 0.2f, 0.235f, 0.15f };
        w.Spar(Grey, Smooth(path, 21), t => Curve(fat, t), 12, true, (i, j) => j > 17 ? GreyDark : j < 8 ? CityLooks.HullBleached : j % 3 == 0 ? GreyDark : Grey);
        var bill = new[] { At(0f, 2.1f, 17.2f), At(0f, 2.06f, 17.45f), At(0f, 1.98f, 17.72f) };
        w.Spar(Orange, bill, t => Mathf.Lerp(0.135f, 0.045f, t), 8);
        foreach (float side in new[] { -1f, 1f })
        {
            g.Tube(new[] { At(side * 0.17f, 2.19f, 17.03f), At(side * 0.225f, 2.2f, 17.04f) }, _ => 0.05f, 8, (_, _) => CityLooks.BillOrange);
            g.Tube(new[] { At(side * 0.2f, 2.19f, 17.03f), At(side * 0.237f, 2.2f, 17.04f) }, _ => 0.028f, 7, (_, _) => CityLooks.BlackGlass);
        }
    }

    static void Wing(ShipWright w, float side)
    {
        var shoulder = new Vector2(13.35f, 1.72f);
        var tips = new[] { new Vector2(8.5f, 1.93f), new Vector2(8.55f, 1.72f), new Vector2(8.75f, 1.52f), new Vector2(9.1f, 1.34f), new Vector2(9.7f, 1.2f), new Vector2(11.25f, 1.02f), new Vector2(11.3f, 0.72f), new Vector2(11.5f, 0.45f), new Vector2(11.9f, 0.28f), new Vector2(12.4f, 0.24f) };
        for (int layer = 0; layer < 3; layer++)
            for (int k = tips.Length - 1; k >= 0; k--)
            {
                float reach = layer == 0 ? 1f : layer == 1 ? (k < 5 ? 0.52f : 0.74f) : k < 5 ? 0.27f : 0.46f, half = layer == 0 ? 0.135f : layer == 1 ? 0.125f : 0.1f;
                var root = shoulder + new Vector2(0f, 0.16f - 0.075f * k * (k < 5 ? 1f : 0.9f));
                Vector2 tip = Vector2.Lerp(root, tips[k], reach), way = (tip - root).normalized, across = new(-way.y, way.x);
                float long_ = (tip - root).magnitude, lift = FeatherProud + 0.04f * layer + 0.014f * (k % 2);
                string look = layer == 0 ? k % 2 == 0 ? Tar : GreyDark : layer == 1 ? k % 2 == 0 ? Grey : GreyDark : Cream, end = layer == 2 ? Grey : Cream;
                float[] at = { 0f, 0.5f, 0.86f, 1f }, wide = { 0.5f, 1f, 0.85f, 0.2f };
                int key = w.Next();
                for (int i = 1; i < at.Length; i++)
                {
                    Vector3 P(int j, float x)
                    {
                        var p = root + way * (long_ * at[j]) + across * (x * half * wide[j]);
                        float z = Mathf.Max(ShipPlan.Forecastle + 0.02f, p.x), y = Mathf.Min(p.y, ShipParts.CastleTop(z) - 0.02f);
                        return SideAt(z, y, side) + Vector3.right * side * (lift + 0.028f * (1f - Mathf.Abs(x)));
                    }
                    string l = i == 3 ? end : look;
                    foreach (float h in new[] { -1f, 1f })
                        w.Quad(l, P(i - 1, 0f), P(i, 0f), P(i, h), P(i - 1, h), ShipWright.Uv(l, key, at[i - 1] * long_, 0.5f), ShipWright.Uv(l, key, at[i] * long_, 0.5f), ShipWright.Uv(l, key, at[i] * long_, 0.5f + 0.5f * h), ShipWright.Uv(l, key, at[i - 1] * long_, 0.5f + 0.5f * h), Vector3.right * side + Vector3.up * 0.1f * h);
                }
            }
    }

    public static float Curve(float[] v, float t)
    {
        float f = Mathf.Clamp01(t) * (v.Length - 1);
        int i = Mathf.Min(v.Length - 2, (int)f);
        return ShipMade.Lerp3(v[i], v[i + 1], f - i);
    }

    public static Vector3[] Smooth(Vector3[] p, int parts)
    {
        var all = new Vector3[parts + 1];
        for (int k = 0; k <= parts; k++)
        {
            float f = k / (float)parts * (p.Length - 1);
            int i = Mathf.Min(p.Length - 2, (int)f);
            float t = f - i;
            Vector3 a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], e = p[Mathf.Min(p.Length - 1, i + 2)];
            all[k] = 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - e) * (t * t) + (3f * b - a - 3f * c + e) * (t * t * t));
        }
        return all;
    }
}
