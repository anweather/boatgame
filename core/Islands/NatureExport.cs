// The island tool's field guide data (D37): every biome's grounds and colours, its plants by layer, its stone and sand, and its animals with what each eats and the sign that warns of it, into nature.json for tools/nature.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class NatureExport
{
    static string F(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);
    static string Q(string s) => s == null ? "null" : "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
    static string Hex(Color c) => "#" + ((int)(Mathf.Clamp01(c.r) * 255)).ToString("x2") + ((int)(Mathf.Clamp01(c.g) * 255)).ToString("x2") + ((int)(Mathf.Clamp01(c.b) * 255)).ToString("x2");

    public static void Write(string folder)
    {
        Directory.CreateDirectory(folder);
        var sb = new StringBuilder("[\n");
        var rows = Biomes.All.Select(b =>
        {
            var n = Natures.Of(b.id);
            string Look(IslandGround g) => Q(Hex(b.Look(g).colour));
            var plants = string.Join(",", n.plants.Select(p => $"{{\"n\":{Q(p.name)},\"layer\":{Q(p.layer.ToString())},\"habit\":{Q(p.habit.ToString())},\"h\":[{F(p.height.x)},{F(p.height.y)}],\"at\":[{string.Join(",", p.grounds.Select(g => Q(g.ToString())))}],\"with\":[{string.Join(",", p.with.Select(Q))}],\"gives\":{Q(p.gives)}}}"));
            var stones = string.Join(",", n.stones.Select(s => $"{{\"n\":{Q(s.name)},\"kind\":{Q(s.kind.ToString())},\"shape\":{Q(s.shape.ToString())},\"place\":{Q(s.place.ToString())},\"col\":{Q(Hex(s.colour))},\"sharp\":{(s.sharp ? "true" : "false")},\"note\":{Q(s.note)}}}"));
            var animals = string.Join(",", n.animals.Select(a => $"{{\"n\":{Q(a.name)},\"role\":{Q(a.role.ToString())},\"body\":{Q(a.body.ToString())},\"active\":{Q(a.active.ToString())},\"ways\":{Q(a.ways)},\"tell\":{Q(a.tell)},\"gives\":{Q(a.gives)},\"eats\":[{string.Join(",", a.eats.Select(Q))}],\"strange\":{F(a.strangeFrom)},\"met\":{(a.met ? "true" : "false")},\"room\":{Q((a.role == LifeRole.Bird || a.role == LifeRole.Fish ? SiteSize.Tiny : Nature.RoomFor(a.body)).ToString())}}}"));
            return $"{{\"id\":{Q(b.id)},\"name\":{Q(b.name)},\"oddity\":{Q(b.oddity)},\"warm\":{F(b.warmth)},\"wet\":{F(b.wetness)},\"strange\":{F(b.strangeness)},\"canopy\":{F(b.canopy)},\"peak\":[{F(b.peak.x)},{F(b.peak.y)}],\"cliffs\":{F(b.cliffShare)},\"reef\":{F(b.reefShare)},"
                + $"\"looks\":{{\"beach\":{Look(IslandGround.Beach)},\"low\":{Look(IslandGround.Low)},\"mid\":{Look(IslandGround.Mid)},\"high\":{Look(IslandGround.High)},\"cliff\":{Look(IslandGround.Cliff)},\"lake\":{Look(IslandGround.Lake)}}},"
                + $"\"names\":{{\"beach\":{Q(b.beach.name)},\"low\":{Q(b.low.name)},\"mid\":{Q((b.mid ?? b.low).name)},\"high\":{Q((b.high ?? b.mid ?? b.low).name)},\"cliff\":{Q((b.cliff ?? b.high ?? b.low).name)}}},"
                + $"\"plants\":[{plants}],\"stones\":[{stones}],\"animals\":[{animals}]}}";
        });
        sb.Append(string.Join(",\n", rows)).Append("\n]\n");
        string path = Path.Combine(folder, "nature.json");
        File.WriteAllText(path, sb.ToString());
        Console.WriteLine($"wrote {Biomes.All.Length} biomes to {path}");
    }
}
