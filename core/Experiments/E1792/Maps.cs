// The fresh city's steps drawn from above (#1792), written as shapes for map.py to paint: the land as heights, then every step's things.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Maps
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string N(float v) => v.ToString("0.##", Inv);

    public static string P(Vector2 p) => $"[{N(p.x)},{N(p.y)}]";

    public static void Field(string file, Field f)
    {
        using var to = new BinaryWriter(File.Create(file));
        foreach (float v in f.v) to.Write(v);
    }

    public static void Write(string folder, int seed, MainWays ways)
    {
        var d = ways.districts;
        var read = d.read;
        var h = read.land.worn;
        Field(folder + "/hills.f32", read.land.hills);
        Field(folder + "/worn.f32", h);
        Field(folder + "/slope.f32", read.slope);
        Field(folder + "/flood.f32", read.flood);
        Field(folder + "/ridge.f32", read.ridge);
        Field(folder + "/shelter.f32", read.shelter);
        var owner = h.Like();
        for (int c = 0; c < owner.v.Length; c++) owner.v[c] = d.of[c];
        Field(folder + "/owner.f32", owner);
        var o = new StringBuilder();
        o.Append($"{{\"seed\":{seed},\"wide\":{h.wide},\"cell\":{N(h.cell)},\"from\":{P(h.from)},\"wind\":{P(read.land.weatherFrom)},\"quay\":{P(d.quay)},\"seaward\":{P(d.seaward)},\"market\":{P(d.market)},\"great\":{P(d.great)},\"ford\":{P(d.ford)},\"works\":{P(d.works)},\"fields\":{P(d.fields)}");
        o.Append(",\"springs\":[" + string.Join(",", read.springs.Select(P)) + "]");
        o.Append(",\"streams\":[" + string.Join(",", read.land.streams.all.Select(s => $"{{\"half\":{N(FreshLand.Half(s, s.many - 1))},\"line\":[{string.Join(",", Enumerable.Range(0, s.many).Where(k => k % 3 == 0 || k == s.many - 1).Select(k => P(read.land.Station(s, k))))}]}}")) + "]");
        o.Append(",\"districts\":[" + string.Join(",", d.all.Select(x => $"{{\"kind\":\"{x.kind}\",\"why\":\"{x.why}\",\"at\":{P(x.at)},\"paint\":[{N(x.paint.r)},{N(x.paint.g)},{N(x.paint.b)}],\"cells\":{x.cells}}}")) + "]");
        o.Append(",\"ways\":[" + string.Join(",", ways.all.Select(w => $"{{\"name\":\"{w.name}\",\"why\":\"{w.why}\",\"main\":{(w.main ? 1 : 0)},\"half\":{N(w.half)},\"line\":[{string.Join(",", w.line.Select(p => P(new Vector2(p.x, p.z))))}]}}")) + "]");
        o.Append(",\"bridges\":[" + string.Join(",", ways.bridges.Select(b => $"[{P(b.from)},{P(b.to)}]")) + "]}");
        File.WriteAllText(folder + "/city.json", o.ToString());
    }
}
