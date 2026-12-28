using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Which ship lies where in a row of a city of hulks (#1794): from the main street or the flagship outward, sterns side by side with their doors on the row, and every so many metres two broadside ships with a lane between them and a door each on it; gutted hulls close together with no lane, half hulls slantwise along their lane; each ship's length, mast, tar and people by the place alone.
public sealed class HulkBerths
{
    const float ShipLeast = 20f, Awash = 0.5f;
    readonly HulkPack pack;
    int next, lanes;

    public HulkBerths(HulkPack pack) => this.pack = pack;

    static readonly string[] Lanes = { "the Squeeze", "Needle Lane", "Marlinspike Lane", "Bilge Lane", "Tallow Lane", "Bell Lane", "Oakum Lane", "Thimble Lane", "Grommet Lane", "Deadeye Lane", "Hatch Lane", "Candle Lane", "Swab Lane", "Tackle Lane", "Pintle Lane", "Cleat Lane", "Kedge Lane", "Halyard Lane", "Scupper Lane", "Lantern Lane" };

    public void Fill(HulkPack.Tier t)
    {
        if (t.of.ships == HulkRank.Halves)
        {
            Halves(t);
            return;
        }
        float begins = t.of == pack.tiers[0].of ? HulkPack.FlagSide : t.of.street > 150f || t.of.street < -150f ? 0f : float.NaN;
        foreach (float side in new[] { -1f, 1f })
        {
            float from = t.of == pack.tiers[0].of ? side * HulkPack.FlagSide : float.IsNaN(begins) ? t.of.street + side * (t.of.through ? HulkThrough.Breadth * 0.5f + pack.recipe.pack.gap : pack.recipe.pack.street + 0.12f) : 0f;
            Side(t, from, side, !float.IsNaN(begins) && begins == 0f);
        }
    }

    void Side(HulkPack.Tier t, float from, float side, bool plainStart)
    {
        var gutted = t.of.ships == HulkRank.Gutted;
        float reach = pack.Round(t), end = Walked(t, side, reach) - pack.recipe.pack.walk - 0.35f, u = from, since = 0f;
        bool faced = !plainStart && !gutted && !t.of.through;
        string last = null;
        int n = pack.tiers.IndexOf(t) * 100 + (side > 0f ? 50 : 0), ships = 0;
        if (plainStart && gutted) u += side * pack.recipe.pack.gap * 0.5f;
        while (true)
        {
            n++;
            float room = end - side * u;
            if (!faced && Yard(t, side, end, u, reach) is { } yard)
            {
                float wide_ = HulkYard.Wide(yard.kind);
                pack.yards.Add(HulkYard.Laid(pack, t, yard, (u + side * wide_ * 0.5f) / reach));
                u += side * (wide_ + 0.2f);
                last = null;
                continue;
            }
            if (faced)
            {
                float beam = 6.6f + 0.5f * pack.U(n, 1);
                if (room < beam) break;
                if (Skips(t, ref u, side, beam, reach)) { last = null; faced = false; continue; }
                last = Ship(t, HulkLandingKit.Broadside, u + side * beam * 0.5f, beam, n, -side, last);
                u += side * (beam + pack.recipe.pack.gap);
                since += beam;
                faced = false;
                ships++;
                continue;
            }
            if (!gutted && since >= pack.recipe.pack.lanes * (0.55f + 0.4f * pack.U(n, 2)) && room > 2f * 7.2f + 2f)
            {
                float beam = 6.6f + 0.5f * pack.U(n, 3), lane = pack.recipe.pack.lane + 0.12f, whole = 2f * (beam + lane);
                float a = u + side * (beam + lane);
                if (!Blocked(t, u, u + side * whole, reach))
                {
                    last = Ship(t, HulkLandingKit.Broadside, u + side * beam * 0.5f, beam, n, side, last);
                    pack.Cross(Lanes[lanes % Lanes.Length] + (lanes >= Lanes.Length ? ", the lesser" : ""), HulkWayKind.Squeeze, pack.recipe.pack.lane, 0.55f, t, a / reach, SouthOf(t));
                    lanes++;
                    last = null;
                    u += side * (beam + 2f * lane);
                    since = 0f;
                    faced = true;
                    continue;
                }
            }
            float wide = gutted ? 7.2f + 1f * pack.U(n, 4) : 7f + 1f * pack.U(n, 5);
            if (room < wide) break;
            if (Skips(t, ref u, side, wide, reach)) { last = null; continue; }
            last = Ship(t, HulkLandingKit.HighStern, u + side * wide * 0.5f, wide, n, 0f, last);
            u += side * (wide + pack.recipe.pack.gap);
            since += wide;
            ships++;
        }
    }

    float Walked(HulkPack.Tier t, float side, float reach)
    {
        var walk = pack.plan.Way(side == pack.smoke ? HulkPack.Leeward : HulkPack.Windward).line;
        float least = t.End(side), length = HulkLanding.LengthOf(walk);
        for (float s = 0f; s <= length; s += 1f)
            if (pack.fan.Of(HulkLanding.Along(walk, s, out _)) is var on && on.z > t.z0 - 1f && on.z < t.z1 + 1f) least = Mathf.Min(least, side * on.angle * reach);
        return least;
    }

    HulkYardRecipe Yard(HulkPack.Tier t, float side, float end, float u, float reach)
    {
        var y = System.Array.Find(t.of.yards, y => y.at * side > 0f && side * u >= Mathf.Abs(y.at) * end && pack.yards.All(o => o.name != y.name));
        if (y == null || end - side * u < HulkYard.Wide(y.kind)) return null;
        return Blocked(t, u, u + side * HulkYard.Wide(y.kind), reach) ? null : y;
    }

    float SouthOf(HulkPack.Tier t) => t.of == pack.tiers[0].of && t == pack.tiers[0] ? HulkPack.FlagFore + 2f * pack.recipe.pack.row : t.of == pack.tiers[0].of ? HulkPack.FlagRowAt + 1.5f : t.z0;

    bool Blocked(HulkPack.Tier t, float u0, float u1, float reach)
    {
        float lo = Mathf.Min(u0, u1) / reach, hi = Mathf.Max(u0, u1) / reach;
        return t.open.Any(o => o.from < hi && o.to > lo);
    }

    bool Skips(HulkPack.Tier t, ref float u, float side, float wide, float reach)
    {
        float lo = Mathf.Min(u, u + side * wide) / reach, hi = Mathf.Max(u, u + side * wide) / reach;
        foreach (var o in t.open)
        {
            if (o.from >= hi - 1e-4f || o.to <= lo + 1e-4f) continue;
            float past = side > 0f ? o.to * reach : o.from * reach;
            u = past + side * 0.12f;
            return true;
        }
        return false;
    }

    static readonly string[] Tones = { RigShapes.Tar, RigShapes.Brown, RigShapes.Tar, RigShapes.Bleached, RigShapes.Tar, RigShapes.Brown };

    string Ship(HulkPack.Tier t, string kit, float u, float beam, int n, float door, string last)
    {
        float reach = pack.Round(t), angle = u / reach;
        bool ringed = t.of.lee && t.z0 < HulkPack.RingEnd && Mathf.Abs(u) - beam * 0.5f < 17.5f, gutted = t.of.ships == HulkRank.Gutted, fine = t.of.ships == HulkRank.Fine;
        float z0 = ringed ? HulkPack.RingEnd + 1f : t.z0 + (t.of.lee || t.of == pack.tiers[0].of ? HulkPack.Bow : 0.6f), room = t.z1 - HulkPack.Brow * 0.92f - z0, most = Mathf.Min(HulkPack.ShipMost, room), length = Mathf.Lerp(Mathf.Max(Mathf.Min(ShipLeast, most), most - 5.5f), most, pack.U(n, 11));
        bool stern = kit == HulkLandingKit.HighStern;
        float at = stern ? t.z1 - HulkPack.Brow * 0.92f - length * 0.5f : Mathf.Lerp(z0 + length * 0.5f, t.z1 - 0.7f - length * 0.5f, 0.3f + 0.6f * pack.U(n, 12));
        var centre = pack.fan.At(angle, at);
        var standing = gutted ? Standing.Low : fine && stern ? Standing.High : Standing.Middle;
        string name = Named(stern, t, u);
        float mast = gutted ? 0f : pack.U(n, 13) is var m && m < t.of.masts ? 13f + 9f * pack.U(n, 14) : m < t.of.masts + 0.3f ? 4f + 2f * pack.U(n, 15) : 0f;
        string tone = gutted ? pack.U(n, 16) < 0.6f ? RigShapes.OldTar : RigShapes.Brown : Tones[(int)(5.99f * pack.U(n, 16))];
        bool house = !gutted && pack.U(n, 17) < 0.8f, pipe = pack.U(n, 18) < 0.8f;
        var front = stern ? pack.fan.Aft(angle) : pack.fan.Side(angle) * door;
        string use = pack.recipe.trades.Contains(name) ? name == "the inn" ? "inn" : "shop" : "home";
        HulkLanding.Add(pack.plan, kit, centre, front, stern ? beam : length, stern ? length : beam, HulkLandingKit.Freeboard(kit) - (gutted ? Awash : 0f), mast, tone, house, pipe, !stern && door > 0f, new SettlementHousehold(use, name, use == "home", CottageTrade.Labourer, standing));
        pack.moored.Add(new HulkPack.Moored(name, t.of.name, t.of.ships, t.of.homes));
        if (last != null) pack.beside.Add((last, name));
        return name;
    }

    readonly HashSet<string> taken = new() { HulkLanding.Flag };

    string Named(bool stern, HulkPack.Tier t, float u)
    {
        bool quay = t.of.lee && (!stern || t == pack.tiers.Where(x => x.of.lee).OrderBy(x => x.z0).Last());
        if (quay)
            foreach (string trade in pack.recipe.trades)
                if (!taken.Contains(trade) && HulkLanding.Plan.Hull(trade).kit == (stern ? HulkLandingKit.HighStern : HulkLandingKit.Broadside) && taken.Add(trade)) return trade;
        var known = HulkLanding.Plan.buildings.Where(b => b.kit == (stern ? HulkLandingKit.HighStern : HulkLandingKit.Broadside)).Select(b => b.household.name).Where(b => !pack.recipe.trades.Contains(b) && b != "the inn").ToList();
        return Again(known);
    }

    string Again(List<string> known)
    {
        for (int k = 0; ; k++)
        {
            string name = known[(next + k) % known.Count];
            if (k >= known.Count) name += $"{HulkHousehold.Another}{1 + k / known.Count}";
            if (!taken.Add(name)) continue;
            next++;
            return name;
        }
    }

    void Halves(HulkPack.Tier t)
    {
        const float beam = 4.4f, slant = 32f, every = 7.6f;
        var known = HulkLanding.Plan.buildings.Where(b => b.kit == HulkLandingKit.HalfSunk).Select(b => b.household.name).ToList();
        int n = 4000;
        float reach = pack.Round(t);
        for (float u = -t.west + 9f; u < t.east - 4f; u += every, n++)
        {
            float length = 13f + 1.4f * pack.U(n, 1), a = u / reach, way = a - (slant + 5f * (pack.U(n, 2) - 0.5f)) * Mathf.Deg2Rad;
            var front = -pack.fan.Aft(way);
            var foot = pack.fan.At(a, t.z0 + 1.15f);
            var at = foot - front * (length * 0.5f);
            bool stands = pack.plan.ways.Where(w => w.Afloat).All(w => Clears(at, front, beam, length, w)) && Within(at, t);
            if (!stands) continue;
            string name = Again(known);
            HulkLanding.Add(pack.plan, HulkLandingKit.HalfSunk, at, front, beam, length, HulkLandingKit.Freeboard(HulkLandingKit.HalfSunk), 2f + 5f * pack.U(n, 3), pack.U(n, 4) < 0.5f ? RigShapes.OldTar : RigShapes.Brown, pack.U(n, 5) < 0.5f, pack.U(n, 6) < 0.5f, false, new SettlementHousehold("home", name, true, CottageTrade.Fisher, Standing.Low));
            pack.moored.Add(new HulkPack.Moored(name, t.of.name, t.of.ships, t.of.homes));
        }
    }

    bool Within(Vector2 at, HulkPack.Tier t) => Mathf.Abs(at.x - HulkLanding.FlagAt.x) < Mathf.Min(t.west, t.east) - 6f;

    static bool Clears(Vector2 at, Vector2 front, float wide, float deep, HulkWay w)
    {
        var side = new Vector2(front.y, -front.x);
        for (float v = -0.5f; v <= 0.51f; v += 0.1f)
            foreach (float s in new[] { -0.5f, 0f, 0.5f })
                if (SettlementSums.Nearest(w.line, at + side * (s * wide) + front * (v * deep), out _) < w.half + 0.1f) return false;
        return true;
    }
}
