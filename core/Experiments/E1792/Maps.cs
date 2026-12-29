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

    public static void Field(string file, LandField f)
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
        o.Append(",\"creeks\":[" + (read.land.flats == null ? "" : string.Join(",", read.land.flats.creeks.Select(s => $"{{\"half\":[{string.Join(",", s.half.Select(N))}],\"line\":[{string.Join(",", s.line.Select(P))}]}}"))) + "]");
        o.Append(",\"districts\":[" + string.Join(",", d.all.Select(x => $"{{\"kind\":\"{x.kind}\",\"why\":\"{x.why}\",\"at\":{P(x.at)},\"paint\":[{N(x.paint.r)},{N(x.paint.g)},{N(x.paint.b)}],\"cells\":{x.cells}}}")) + "]");
        o.Append(",\"ways\":[" + string.Join(",", ways.all.Select(w => $"{{\"name\":\"{w.name}\",\"why\":\"{w.why}\",\"main\":{(w.main ? 1 : 0)},\"half\":{N(w.half)},\"line\":[{string.Join(",", w.line.Points.Select(p => P(new Vector2(p.x, p.z))))}]}}")) + "]");
        o.Append(",\"bridges\":[" + string.Join(",", ways.bridges.Select(b => $"[{P(b.from)},{P(b.to)}]")) + "]}");
        File.WriteAllText(folder + "/city.json", o.ToString());
    }

    static string Ways(IEnumerable<FreshWay> ways) => "[" + string.Join(",", ways.Select(w => $"{{\"name\":\"{w.name}\",\"main\":{(w.main ? 1 : 0)},\"kind\":\"{w.kind}\",\"half\":{N(w.half)},\"y\":[{string.Join(",", w.line.Points.Select(p => N(p.y)))}],\"line\":[{string.Join(",", w.line.Points.Select(p => P(new Vector2(p.x, p.z))))}]}}")) + "]";

    public static void Level(string folder, string step, Levelled l, SideStreets side = null, FreshPlots plots = null)
    {
        Field(folder + $"/ground{step}.f32", l.OnBoards ? LandField.Of(l.ground.wide, l.ground.cell, l.ground.from, p => l.read.land.bed[p]) : l.ground);
        Field(folder + "/before.f32", l.before);
        var o = new StringBuilder($"{{\"wide\":{l.ground.wide},\"from\":{P(l.ground.from)},\"ways\":{Ways(l.ways)}");
        o.Append(",\"runs\":[" + string.Join(",", l.runs.Select(r => $"{{\"face\":{(r.face ? 1 : 0)},\"line\":[{string.Join(",", r.line.Select(p => P(new Vector2(p.x, p.z))))}]}}")) + "]");
        o.Append(",\"courts\":[" + string.Join(",", l.courts.Select(c => $"{{\"kind\":\"{c.kind}\",\"at\":{P(c.at)},\"radius\":{N(c.radius)},\"rim\":[{(c.form == null ? "" : string.Join(",", c.form.rim.Select(P)))}],\"pool\":[{(c.form == null || c.form.poolLong <= 0f ? "" : string.Join(",", new[] { (1f, 1f), (1f, -1f), (-1f, -1f), (-1f, 1f) }.Select(q => P(c.form.at + c.form.axis * (c.form.poolLong * 0.5f * q.Item1) + c.form.Across * (c.form.poolWide * 0.5f * q.Item2)))))}],\"treads\":[{(c.form == null || c.form.tread <= 0f ? "" : string.Join(",", Enumerable.Range(-4, 8).Select(k => (k + 0.5f) * c.form.tread).Where(t => t > -c.form.Reach(-c.form.axis) && t < c.form.Reach(c.form.axis)).Select(t => $"[{P(c.form.at + c.form.axis * t + c.form.Across * c.form.Within * 0.9f)},{P(c.form.at + c.form.axis * t - c.form.Across * c.form.Within * 0.9f)}]")))}]}}")) + "]");
        o.Append(",\"stems\":[" + string.Join(",", l.read.caps.Select(c => string.Format(System.Globalization.CultureInfo.InvariantCulture, "[{0:0.0},{1:0.0},{2:0.0},{3:0.0}]", c.At.x, c.At.y, c.Round, c.tree.reach))) + "]");
        o.Append(",\"feet\":[" + string.Join(",", l.read.land.whales.SelectMany(w => w.ribs).SelectMany(r => new[] { P(r.Foot(1)), P(r.Foot(-1)) })) + "]");
        o.Append(",\"corners\":[" + (side == null ? "" : string.Join(",", side.corners.Select(c => $"{{\"at\":{P(c.at)},\"reason\":\"{c.reason}\"}}"))) + "]");
        o.Append(",\"ends\":[" + (side == null ? "" : string.Join(",", side.ends.Select(c => $"{{\"at\":{P(c.at)},\"reason\":\"{c.reason}\"}}"))) + "]");
        o.Append(",\"plots\":[" + (plots == null ? "" : string.Join(",", plots.all.Concat(plots.greens).Select(p => $"{{\"type\":\"{p.type}\",\"at\":{P(p.at)},\"front\":{P(p.front * 100f)},\"wide\":{N(p.wide)},\"deep\":{N(p.deep)},\"y\":{N(p.y)}}}"))) + "]}");
        File.WriteAllText(folder + $"/step{step}.json", o.ToString());
    }
}
