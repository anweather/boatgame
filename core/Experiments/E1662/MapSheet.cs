using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The map of one parting (#1662): the one nearest the middle by raft at night, as it is on the left and with a fire and the hurry on the right: the land, where they went under, the beach they woke on, the boat's track, and how far the fire is seen.
public static class MapSheet
{
    const int Side = 900, Gap = 20, Foot = 70;

    public static void Draw(string path, List<Parting> all, Way plain, Way mended, Action<string> say)
    {
        var was = Program.Run(all, AskBoat.Raft, Light.Night, plain);
        float middle = Program.Of(was.Select(o => o.minutes).ToArray(), 0.5f);
        int pick = Enumerable.Range(0, all.Count).Where(i => was[i].met && all[i].on.plan.kind == IslandKind.High && was[i].sailed > 1.15f * (all[i].on.Away(all[i].lostAt) + 300f)).OrderBy(i => Mathf.Abs(was[i].minutes - middle)).First();
        var p = all[pick];
        var png = new Png(Side * 2 + Gap, Side + Foot);
        for (int y = 0; y < png.height; y++) for (int x = 0; x < png.width; x++) png.Set(x, y, 245, 240, 226);
        Panel(png, 0, p, plain, say);
        Panel(png, Side + Gap, p, mended, say);
        png.Save(path);
    }

    static void Panel(Png png, int left, Parting p, Way way, Action<string> say)
    {
        var track = new List<Vector2>();
        var o = Searching.Play(p, AskBoat.Raft, Light.Night, way, track);
        var woke = p.on.shore[p.at];
        var middle = 0.5f * (woke + p.lostAt);
        float across = Mathf.Max(5200f, 2.4f * (woke - p.lostAt).magnitude), metre = Side / across;
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                var at = middle + new Vector2((x + 0.5f - Side / 2) / metre, (Side / 2 - y - 0.5f) / metre);
                float h = -10f;
                foreach (var c in p.coasts) if ((c.plan.Anchor - at).magnitude < c.widest + 400f) h = Mathf.Max(h, c.plan.Height(at));
                bool glow = way.fire && (at - woke).magnitude < BeachFire.GlowSeen(1f, true);
                var sea = glow ? new Vector3(238, 205, 140) : new Vector3(178, 204, 214);
                var col = h > 1f ? new Vector3(150 - Mathf.Min(h, 60f), 160 - Mathf.Min(h, 60f) * 0.6f, 110 - Mathf.Min(h, 60f)) : h > 0f ? new Vector3(226, 208, 160) : h > -2f ? sea * 0.92f + new Vector3(10, 20, 15) : sea;
                png.Set(left + x, y, (byte)Mathf.Clamp(col.x, 0f, 255f), (byte)Mathf.Clamp(col.y, 0f, 255f), (byte)Mathf.Clamp(col.z, 0f, 255f));
            }
        void Dot(Vector2 at, int r, byte cr, byte cg, byte cb)
        {
            int cx = left + Side / 2 + Mathf.RoundToInt((at.x - middle.x) * metre), cy = Side / 2 - Mathf.RoundToInt((at.y - middle.y) * metre);
            for (int y = -r; y <= r; y++) for (int x = -r; x <= r; x++)
                if (x * x + y * y <= r * r && cx + x >= left && cx + x < left + Side && cy + y < Side) png.Set(cx + x, cy + y, cr, cg, cb);
        }
        for (int i = 1; i < track.Count; i++) for (int k = 0; k < 6; k++) Dot(Vector2.Lerp(track[i - 1], track[i], k / 6f), 2, 120, 50, 30);
        Dot(p.lostAt, 9, 30, 60, 140);
        Dot(woke, 9, 210, 40, 30);
        Font.Write(png, left + 20, Side + 12, $"{way.name}: {o.minutes:0} minutes apart", 4, 40, 35, 30);
        Font.Write(png, left + 20, Side + 42, $"blue: went under. red: woke. line: the raft. {across / 1000f:0.0} km across", 3, 90, 80, 70);
        say($"The map's parting (world {p.seed}, place {p.n}), {way.name}: {o.minutes:0.0} minutes, the raft sailed {o.sailed:0} m, the beach {p.on.Away(p.lostAt):0} m off");
    }
}
