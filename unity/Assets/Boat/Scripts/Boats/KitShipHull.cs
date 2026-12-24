using System.Collections.Generic;
using UnityEngine;
using static BuiltParts;
using static ShipParts;

// The ship's hull in kit parts (ShipParts lays them in order): her planks in strakes that follow her lines, cut round the portholes and at the wet line, the two wales and the castles' sides, the ceiling and the frames inside, the keel, the curved stem and the sternpost, and the flat stern's planks round its windows.
public static class KitShipHull
{
    const string Hull = "the hull", FlatStern = "the flat stern";
    const int WaleLow = 10, WaleHigh = 13, StemPieces = 10;
    const float WaleThick = 0.2f, WaleProud = 0.1f, PlankStep = 1f, TransomInto = 0.008f, SashIn = 0.01f, SternPlankHigh = 0.25f, SternZ = ShipPlan.Stern - 0.04f;
    const float RibWide = 0.15f, RibProud = 0.07f, RibStep = 0.6f;
    static readonly ShipPlan.Room[] Lined = { ShipPlan.LowerDeckRoom, ShipPlan.SternRoom, ShipPlan.Cabin };

    public static void Lay(KitShipLaid laid)
    {
        Sides(laid);
        KeelStemAndSternpost(laid);
        Ribs(laid);
        SternPlanks(laid);
        SternWindows(laid);
    }

    static IEnumerable<(float z0, float z1, bool castle)> Spans(float from, float to, float step)
    {
        foreach (var (z0, z1) in KitShipLaid.Steps(from, ShipPlan.Break, step)) yield return (z0, z1, true);
        foreach (var (z0, z1) in KitShipLaid.Steps(ShipPlan.Break, ShipPlan.Forecastle, step)) yield return (z0, z1, false);
        foreach (var (z0, z1) in KitShipLaid.Steps(ShipPlan.Forecastle, to, step)) yield return (z0, z1, true);
    }

    static void Plank(KitShipLaid laid, Kind kind, float side, Vector2 lo0, Vector2 hi0, float z0, Vector2 lo1, Vector2 hi1, float z1, float thick, float proud, string owner)
    {
        float line = ShipPlan.Waterline + ShipMesh.WetAbove;
        float wa = Mathf.Clamp01((line - lo0.y) / Mathf.Max(hi0.y - lo0.y, 1e-6f)), wb = Mathf.Clamp01((line - lo1.y) / Mathf.Max(hi1.y - lo1.y, 1e-6f));
        if ((wa > 0.02f && wa < 0.98f) || (wb > 0.02f && wb < 0.98f))
        {
            Vector2 ma = Vector2.Lerp(lo0, hi0, wa), mb = Vector2.Lerp(lo1, hi1, wb);
            if (wa > 0.02f || wb > 0.02f) Plank(laid, kind, side, lo0, ma, z0, lo1, mb, z1, thick, proud, owner);
            if (wa < 0.98f || wb < 0.98f) Plank(laid, kind, side, ma, hi0, z0, mb, hi1, z1, thick, proud, owner);
            return;
        }
        foreach (var o in ShipPlan.Portholes)
        {
            if (Mathf.Sign(o.middle.x) != side) continue;
            float half = o.wide * 0.5f * PortholeCut;
            float za = Mathf.Max(z0, o.middle.z - half), zb = Mathf.Min(z1, o.middle.z + half);
            if (zb <= za) continue;
            float ta = (za - z0) / (z1 - z0), tb = (zb - z0) / (z1 - z0);
            Vector2 loA = Vector2.Lerp(lo0, lo1, ta), hiA = Vector2.Lerp(hi0, hi1, ta), loB = Vector2.Lerp(lo0, lo1, tb), hiB = Vector2.Lerp(hi0, hi1, tb);
            float yLo = o.middle.y - half, yHi = o.middle.y + half;
            if (Mathf.Max(hiA.y, hiB.y) <= yLo || Mathf.Min(loA.y, loB.y) >= yHi) continue;
            if (za > z0 + 1e-3f) Plank(laid, kind, side, lo0, hi0, z0, loA, hiA, za, thick, proud, owner);
            float SAt(Vector2 lo, Vector2 hi, float y) => Mathf.Clamp01((y - lo.y) / Mathf.Max(hi.y - lo.y, 1e-4f));
            float aLo = SAt(loA, hiA, yLo), bLo = SAt(loB, hiB, yLo), aHi = SAt(loA, hiA, yHi), bHi = SAt(loB, hiB, yHi);
            if (aLo > 0.02f || bLo > 0.02f) PlankPiece(laid, kind, side, loA, Vector2.Lerp(loA, hiA, aLo), za, loB, Vector2.Lerp(loB, hiB, bLo), zb, thick, proud, owner);
            if (aHi < 0.98f || bHi < 0.98f) PlankPiece(laid, kind, side, Vector2.Lerp(loA, hiA, aHi), hiA, za, Vector2.Lerp(loB, hiB, bHi), hiB, zb, thick, proud, owner);
            if (zb < z1 - 1e-3f) Plank(laid, kind, side, loB, hiB, zb, lo1, hi1, z1, thick, proud, owner);
            return;
        }
        PlankPiece(laid, kind, side, lo0, hi0, z0, lo1, hi1, z1, thick, proud, owner);
    }

    static void PlankPiece(KitShipLaid laid, Kind kind, float side, Vector2 lo0, Vector2 hi0, float z0, Vector2 lo1, Vector2 hi1, float z1, float thick, float proud, string owner)
    {
        PlankEnds(laid, kind, side, new Vector3(side * lo0.x, lo0.y, z0), new Vector3(side * hi0.x, hi0.y, z0), new Vector3(side * lo1.x, lo1.y, z1), new Vector3(side * hi1.x, hi1.y, z1), thick, proud, owner);
    }

    static void PlankEnds(KitShipLaid laid, Kind kind, float side, Vector3 a0, Vector3 b0, Vector3 a1, Vector3 b1, float thick, float proud, string owner)
    {
        var m0 = (a0 + b0) * 0.5f;
        var m1 = (a1 + b1) * 0.5f;
        var forward = (m1 - m0).normalized;
        var across = ((b0 - a0) + (b1 - a1)) * 0.5f;
        var outward = Vector3.Cross(across, forward).normalized;
        if (outward.x * side < 0f) outward = -outward;
        var up = Vector3.Cross(forward, outward).normalized;
        if (Vector3.Dot(up, across) < 0f) up = -up;
        var at = (m0 + m1) * 0.5f + outward * (proud - thick * 0.5f);
        var turn = Quaternion.LookRotation(forward, up);
        float outer = Vector3.Dot(turn * Vector3.right, outward) > 0f ? 1f : -1f;
        var n0 = SkinOut(a0, b0, side);
        var n1 = SkinOut(a1, b1, side);
        var cut = new Vector3[8];
        for (int i = 0; i < 8; i++)
        {
            bool fore = (i & 4) != 0, high = (i & 2) != 0, isOuter = ((i & 1) != 0 ? 1f : -1f) == outer;
            var p = fore ? (high ? b1 : a1) : (high ? b0 : a0);
            cut[i] = p + (fore ? n1 : n0) * (isOuter ? proud : proud - thick);
        }
        laid.parts.Add(new Part(kind, kind == Kind.Ceiling ? KitLook.FreshPlank : KitLook.Tarred, Shape.Box, at, new Vector3(thick, across.magnitude, (m1 - m0).magnitude), turn, owner, cut));
        if (kind != Kind.Ceiling && LinedTo(a0, b0, a1, b1) is float top)
        {
            if (Mathf.Max(b0.y, b1.y) > top + 0.005f) (b0, b1) = (Clipped(a0, b0, top), Clipped(a1, b1, top));
            PlankEnds(laid, Kind.Ceiling, side, a0, b0, a1, b1, CeilingThick, proud - thick, "the hull's ceiling");
        }
    }

    static Vector3 Clipped(Vector3 low, Vector3 high, float top) => high.y <= top || high.y - low.y < 1e-4f ? high : Vector3.Lerp(low, high, Mathf.Clamp01((top - low.y) / (high.y - low.y)));

    static float? LinedTo(Vector3 a0, Vector3 b0, Vector3 a1, Vector3 b1)
    {
        float z = (a0.z + a1.z) * 0.5f, low = Mathf.Min(Mathf.Min(a0.y, b0.y), Mathf.Min(a1.y, b1.y)), high = Mathf.Max(Mathf.Max(a0.y, b0.y), Mathf.Max(a1.y, b1.y));
        foreach (var r in Lined)
        {
            float top = r.ceiling + ShipPlan.DeckThick;
            if (z > r.aft && z < r.fore && high > r.floor && Mathf.Max(a0.y, a1.y) < top - 0.02f) return top;
        }
        return null;
    }

    static void Ribs(KitShipLaid laid)
    {
        foreach (var r in Lined)
        {
            float first = ShipPlan.PortsFrom + (r == ShipPlan.LowerDeckRoom ? 0.5f : 0f) * ShipPlan.PortSpacing;
            for (float z = first + Mathf.Ceil((r.aft + 0.3f - first) / ShipPlan.PortSpacing) * ShipPlan.PortSpacing; z < r.fore - 0.3f; z += ShipPlan.PortSpacing)
                foreach (float side in new[] { -1f, 1f })
                {
                    int n = Mathf.Max(1, Mathf.CeilToInt((r.ceiling - r.floor) / RibStep));
                    for (int i = 0; i < n; i++)
                    {
                        float y0 = r.floor + (r.ceiling - r.floor) * i / n, y1 = r.floor + (r.ceiling - r.floor) * (i + 1) / n;
                        var a = new Vector3(side * (InsideFace(z, y0) - RibProud * 0.5f), y0, z);
                        var b = new Vector3(side * (InsideFace(z, y1) - RibProud * 0.5f), y1, z);
                        laid.Between(Kind.Frame, KitLook.Tarred, Shape.Box, a - (b - a).normalized * 0.02f, b + (b - a).normalized * 0.02f, RibWide, RibProud, "the hull's frames", Vector3.right * side, i % 2 == 1);
                    }
                }
        }
    }

    static Vector3 SkinOut(Vector3 lo, Vector3 hi, float side)
    {
        var n = new Vector3(hi.y - lo.y, lo.x - hi.x, 0f);
        if (n.sqrMagnitude < 1e-10f) return new Vector3(side, 0f, 0f);
        n.Normalize();
        return n.x * side - n.y < 0f ? -n : n;
    }

    static void Sides(KitShipLaid laid)
    {
        float end = ShipPlan.Bow - 0.35f;
        foreach (float side in new[] { -1f, 1f })
            foreach (var (z0, z1, castle) in Spans(ShipPlan.Stern, end, PlankStep))
            {
                float t0 = Sheer(z0), t1 = Sheer(z1);
                for (int k = 0; k < Strakes; k++)
                {
                    var lo0 = SectionAt(z0, k / (float)Strakes, t0);
                    var hi0 = SectionAt(z0, (k + 1) / (float)Strakes, t0);
                    var lo1 = SectionAt(z1, k / (float)Strakes, t1);
                    var hi1 = SectionAt(z1, (k + 1) / (float)Strakes, t1);
                    bool wale = k == WaleLow || k == WaleHigh;
                    if (z1 >= end - 0.01f)
                    {
                        PlankEnds(laid, wale ? Kind.Wale : Kind.Strake, side, new Vector3(side * lo0.x, lo0.y, z0), new Vector3(side * hi0.x, hi0.y, z0), AtStem(lo1.y, side), AtStem(hi1.y, side), wale ? WaleThick : StrakeThick, wale ? WaleProud : 0f, Hull);
                        continue;
                    }
                    Plank(laid, wale ? Kind.Wale : Kind.Strake, side, lo0, hi0, z0, lo1, hi1, z1, wale ? WaleThick : StrakeThick, wale ? WaleProud : 0f, Hull);
                }
                for (int j = 0; castle; j++)
                {
                    float l0 = t0 + j * CastlePlank, l1 = t1 + j * CastlePlank;
                    float u0 = Mathf.Min(l0 + CastlePlank, CastleTop(z0)), u1 = Mathf.Min(l1 + CastlePlank, CastleTop(z1));
                    if (u0 - l0 < 0.02f && u1 - l1 < 0.02f) break;
                    u0 = Mathf.Max(u0, l0 + 0.02f);
                    u1 = Mathf.Max(u1, l1 + 0.02f);
                    Plank(laid, Kind.CastleSide, side, new Vector2(Half(z0), l0), new Vector2(Half(z0), u0), z0, new Vector2(Half(z1), l1), new Vector2(Half(z1), u1), z1, StrakeThick, 0f, Hull);
                }
            }
    }

    static void KeelStemAndSternpost(KitShipLaid laid)
    {
        float keelAft = -ShipPlan.Length * 0.5f * ShipPlan.KeelLength, keelFore = -keelAft;
        int keelPiece = 0;
        foreach (var (z0, z1) in KitShipLaid.Steps(keelAft, keelFore, PlankStep))
        {
            float d0 = KeelDepthAt(z0, keelFore), d1 = KeelDepthAt(z1, keelFore);
            var a = new Vector3(0f, HullPlan.BottomAt(ShipPlan.Lines, z0) - d0 * 0.5f, z0);
            var b = new Vector3(0f, HullPlan.BottomAt(ShipPlan.Lines, z1) - d1 * 0.5f, z1);
            laid.Between(Kind.Keel, KitLook.Tarred, Shape.Box, a, b + (b - a).normalized * 0.02f, Keel, (d0 + d1) * 0.5f, Hull, Vector3.up, keelPiece++ % 2 == 1);
        }

        for (int i = 0; i < StemPieces; i++)
        {
            Vector3 low = StemLine(i / (float)StemPieces), high = StemLine((i + 1) / (float)StemPieces);
            laid.Between(Kind.Stem, KitLook.Tarred, Shape.Box, low, high + (high - low).normalized * 0.03f, StemThick, StemDeep, Hull, Vector3.right, i % 2 == 1);
        }

        var sternFoot = new Vector3(0f, HullPlan.BottomAt(ShipPlan.Lines, keelAft) - KeelEnds * 0.5f, keelAft);
        var sternBottom = new Vector3(0f, HullPlan.BottomAt(ShipPlan.Lines, ShipPlan.Stern), ShipPlan.Stern - 0.05f);
        laid.Between(Kind.Sternpost, KitLook.Tarred, Shape.Box, sternFoot, sternBottom, StemThick, StemDeep, Hull, Vector3.right);
    }

    static float KeelDepthAt(float z, float keelFore)
    {
        float t = Mathf.Clamp01(Mathf.Abs(z) / keelFore);
        return Mathf.Lerp(ShipPlan.KeelDepth, KeelEnds, t * t);
    }

    static void SternPlanks(KitShipLaid laid)
    {
        float z = SternZ, bottom = HullPlan.BottomAt(ShipPlan.Lines, ShipPlan.Stern), top = CastleTop(ShipPlan.Stern);
        int row = 0;
        for (float y = bottom; y < top - 0.01f; y += SternPlankHigh, row++)
        {
            float into = (row % 2) * TransomInto;
            float y1 = Mathf.Min(y + SternPlankHigh, top), mid = (y + y1) * 0.5f;
            float half = SternHalfAt(Mathf.Min(mid, y1));
            float at = -half + into;
            foreach (var (from, to) in WindowsAcross(mid, into))
            {
                if (from > at) laid.Add(Kind.Transom, KitLook.Tarred, Shape.Box, new Vector3((at + from) * 0.5f, mid, z), new Vector3(from - at, y1 - y, StrakeThick), Quaternion.identity, FlatStern);
                at = Mathf.Max(at, to);
            }
            if (half - into > at) laid.Add(Kind.Transom, KitLook.Tarred, Shape.Box, new Vector3((at + half - into) * 0.5f, mid, z), new Vector3(half - into - at, y1 - y, StrakeThick), Quaternion.identity, FlatStern);
        }
        laid.Between(Kind.Sternpost, KitLook.Tarred, Shape.Box, new Vector3(0f, bottom, ShipPlan.Stern - 0.1f), new Vector3(0f, top + 0.2f, ShipPlan.Stern - 0.1f), StemThick, 0.12f, FlatStern, Vector3.forward);
    }

    static List<(float from, float to)> WindowsAcross(float mid, float into)
    {
        var cuts = new List<(float from, float to)>();
        foreach (var w in ShipPlan.SternWindows)
            if (mid > w.middle.y - w.high * 0.5f - FrameThick && mid < w.middle.y + w.high * 0.5f + FrameThick)
                cuts.Add((w.middle.x - w.wide * 0.5f - (FrameThick - SashIn) + into, w.middle.x + w.wide * 0.5f + (FrameThick - SashIn) - into));
        cuts.Sort((p, q) => p.from.CompareTo(q.from));
        return cuts;
    }

    static void SternWindows(KitShipLaid laid)
    {
        foreach (var w in ShipPlan.SternWindows)
        {
            var m = new Vector3(w.middle.x, w.middle.y, SternZ);
            laid.Add(Kind.Window, KitLook.Opening, Shape.Box, m, new Vector3(w.wide + SashIn, w.high + SashIn, 0.02f), Quaternion.identity, FlatStern);
            float side = FrameThick - SashIn, hw = w.wide * 0.5f + side * 0.5f, hh = w.high * 0.5f + FrameThick * 0.5f;
            laid.Add(Kind.WindowFrame, KitLook.FreshPlank, Shape.Box, m + new Vector3(0f, hh, -0.03f), new Vector3(w.wide + side * 2f, FrameThick, 0.1f), Quaternion.identity, FlatStern);
            laid.Add(Kind.WindowFrame, KitLook.FreshPlank, Shape.Box, m + new Vector3(0f, -hh, -0.03f), new Vector3(w.wide + side * 2f, FrameThick, 0.1f), Quaternion.identity, FlatStern);
            laid.Add(Kind.WindowFrame, KitLook.FreshPlank, Shape.Box, m + new Vector3(-hw, 0f, -0.03f), new Vector3(side, w.high, 0.1f), Quaternion.identity, FlatStern);
            laid.Add(Kind.WindowFrame, KitLook.FreshPlank, Shape.Box, m + new Vector3(hw, 0f, -0.03f), new Vector3(side, w.high, 0.1f), Quaternion.identity, FlatStern);
            laid.Add(Kind.WindowFrame, KitLook.FreshPlank, Shape.Box, m + new Vector3(0f, 0f, -0.03f), new Vector3(0.04f, w.high, 0.06f), Quaternion.identity, FlatStern);
            laid.openings.Add(new Opening(w.name, OpeningKind.Window, w.middle, w.wide, w.high));
        }
    }
}
