// A hand-shaped island judged by walking it in numbers (#1625): its size and height; the ways, their length, minutes and steepest eight metres; the ground for the camp, the village and as much again; the fall and how loud it is at the camp; where a raft can land; and the ship's way in, her depth, her room to turn and the row ashore.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

public static class Walked
{
    const float Deep = 4.5f, Swing = 58f, Beside = 14f, Mast = 30f;

    public static string Numbers(SongIsland land)
    {
        var s = new StringBuilder();
        void Say(FormattableString line) => s.Append(line.ToString(CultureInfo.InvariantCulture)).Append('\n');
        var (ha, top, at) = land.Size();
        Say($"## {land.Name}");
        Say($"land {ha:0} ha, highest {top:0} m at ({at.x:0}, {at.y:0})");
        foreach (var w in land.ways) Say($"way: {w.name}: {w.metres:0} m, {w.minutes:0.0} min, climbs {w.climb:0} m, steepest {w.steepest:0.00} over 8 m");
        Say($"ground: camp {land.Height(land.Camp):0.0} m up, gentle {land.Gentle(land.Camp, 25f):0.00} within 25 m; village {land.Height(land.Village):0.0} m up, gentle {land.Gentle(land.Village):0.00}; as much again {land.Height(land.Growing):0.0} m up, gentle {land.Gentle(land.Growing):0.00}; high place {land.Height(land.High):0} m ({land.Surface(land.High):0} m on the stone)");
        foreach (var f in land.falls)
        {
            float off = (f.foot - land.Camp).magnitude, village = (f.foot - land.Village).magnitude;
            Say($"fall: {f.top - f.bottom:0} m in one drop, foot {off:0} m from the camp, {village:0} m from the village, {(f.foot - land.Landing).magnitude:0} m from the landing");
        }
        var landings = IslandCheck.Landings(land.Height, p => Ground(land, p), SongIsland.HalfSide - 20f);
        foreach (var l in landings) Say($"a raft lands from the open sea at {l.bearing:0} degrees over {l.arc:0}, at ({l.shore.x:0}, {l.shore.y:0})");
        bool room = Room(land, land.Anchorage, Swing);
        Say($"ship: {-land.Height(land.Anchorage):0.0} m of water at her anchor, room to swing {(room ? "yes" : "NO")}, the row in {(land.Anchorage - land.Landing).magnitude:0} m, a way in from the sea {(WayIn(land, out float wide) ? "yes" : "NO")}, at its narrowest {wide:0} m wide");
        return s.ToString();
    }

    static IslandGround Ground(SongIsland land, Vector2 p) => land.Height(p) <= 0f ? IslandGround.Shallows : Looks.At(land, p).sand > 0.5f ? IslandGround.Beach : Looks.At(land, p).stone > 0.5f ? IslandGround.Cliff : IslandGround.Low;

    static bool Room(SongIsland land, Vector2 p, float round)
    {
        if (land.Height(p) > -Deep) return false;
        for (int k = 0; k < 16; k++)
        {
            float a = k * Mathf.PI / 8f;
            var q = p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * round;
            if (land.Height(q) > -Deep) return false;
            if (land.Vaulted(q, out float under, out _) && under < Mast) return false;
        }
        return true;
    }

    public static bool WayIn(SongIsland land, out float wide)
    {
        wide = 0f;
        for (float half = 60f; half >= Beside; half -= 2f)
        {
            if (!Reached(land, half)) continue;
            wide = 2f * half;
            return true;
        }
        return false;
    }

    static bool Reached(SongIsland land, float half)
    {
        const float Step = 10f;
        int n = Mathf.RoundToInt(2f * SongIsland.HalfSide / Step);
        var seen = new bool[n * n];
        var open = new Queue<int>();
        int Of(Vector2 p) => (int)((p.y + SongIsland.HalfSide) / Step) * n + (int)((p.x + SongIsland.HalfSide) / Step);
        int start = Of(land.Anchorage);
        seen[start] = true;
        open.Enqueue(start);
        while (open.Count > 0)
        {
            int k = open.Dequeue(), i = k % n, j = k / n;
            if (i < 8 || j < 8 || i > n - 9 || j > n - 9) return true;
            foreach (int q in new[] { k - 1, k + 1, k - n, k + n })
            {
                if (seen[q]) continue;
                seen[q] = true;
                if (Room(land, new Vector2((q % n + 0.5f) * Step - SongIsland.HalfSide, (q / n + 0.5f) * Step - SongIsland.HalfSide), half)) open.Enqueue(q);
            }
        }
        return false;
    }
}
