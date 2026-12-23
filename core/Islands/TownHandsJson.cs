// A town's hands (TownHands) said as plain JSON for the browser page (the walk page, on feature/walk-in-a-browser): places as [x, y, z] in the town's own metres, turns in degrees, only what a hand can use.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public static class TownHandsJson
{
    public static string Of(TownHands h)
    {
        string N(float v) => (v == 0f ? 0f : v).ToString("0.00", CultureInfo.InvariantCulture) is var s && s.Trim('-', '0', '.') == "" ? "0" : s;
        string V(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";
        static string S(string s) => JsonSerializer.Serialize(s ?? "");
        static string B(bool b) => b ? "true" : "false";
        static string List(string name, IEnumerable<string> all) => $"\"{name}\":[{string.Join(",\n", all)}]";
        return "{" + string.Join(",\n", new[]
        {
            List("ladders", h.ladders.Where(l => l.Climbed).Select(l => $"{{\"who\":{S(l.who)},\"foot\":{V(l.foot)},\"head\":{V(l.head)},\"faces\":{V(l.faces)},\"wide\":{N(l.wide)},\"before\":{V(l.before)},\"past\":{V(l.past)},\"water\":{B(l.water)}}}")),
            List("doors", h.doors.Where(d => d.Opens).Select(d => $"{{\"who\":{S(d.who)},\"kind\":\"{d.kind.ToString().ToLowerInvariant()}\",\"hinge\":{V(d.hinge)},\"wide\":{N(d.wide)},\"high\":{N(d.high)},\"near\":{N(d.near)},\"far\":{N(d.far)},\"shut\":{N(d.shut)},\"turns\":{N(d.turns)},\"openByDay\":{B(d.OpenByDay)},\"barredBy\":{S(d.BarredAtNight ? d.by : "")},\"fallsTo\":{B(d.FallsTo)}}}")),
            List("seats", h.seats.Where(s => s.Free).Select(s => $"{{\"who\":{S(s.who)},\"piece\":{S(s.piece)},\"at\":{V(s.at)},\"facing\":{N(s.facing)},\"pose\":\"{s.pose.ToString().ToLowerInvariant()}\",\"takes\":{s.takes}}}")),
            List("sounds", h.sounds.Where(s => s.Reached).Select(s => $"{{\"who\":{S(s.who)},\"what\":{S(s.what)},\"means\":\"{s.means.ToString().ToLowerInvariant()}\",\"at\":{V(s.at)},\"size\":{V(s.size)}}}")),
            List("goods", h.goods.Where(g => g.Taken).Select(g => $"{{\"whose\":{S(g.who)},\"good\":{S(g.good)},\"at\":{V(g.at)},\"size\":{V(g.size)},\"turn\":{N(g.turn)},\"sold\":{B(g.sold)}}}")),
        }) + "}";
    }
}
