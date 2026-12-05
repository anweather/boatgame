// The valley isle's ground read from its file (I21, IsleFileGround): the cells read back as written, on a made file and on the game's copy against its raw bytes; its peak is the file's highest cell; and the island maker's landing check (IslandCheck.Landings) over its ground finds the valley's south-east beach, as the 5e game's own copy of the check does (its ValleyIsleWorldTests, 135 degrees).
using System;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class IsleFileGroundTests
{
    static string folder;
    static IsleFileGround isle;
    static byte[] raw;

    public static string Folder()
    {
        if (folder != null) return folder;
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        string rel = Path.Combine("unity", "Assets", "StreamingAssets", "ValleyIsle");
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, rel, IsleFileGround.RowsName))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, "the valley isle's file, " + rel);
        folder = Path.Combine(dir.FullName, rel);
        return folder;
    }

    public static IsleFileGround Isle() => isle ??= IsleFileGround.Read(Folder());

    static byte[] Raw() => raw ??= File.ReadAllBytes(Path.Combine(Folder(), IsleFileGround.RowsName));

    static string Header(int w, int h, int highest, int lowest) =>
        "{\n  \"format\": 1,\n  \"cells\": [\n    " + w + ",\n    " + h + "\n  ],\n  \"cellMetres\": 1.5,\n  \"heightUnit\": 0.125,\n  \"waterBelow\": 0.1,\n" +
        $"  \"highest\": {highest},\n  \"lowest\": {lowest},\n  \"rows\": \"island.bin\",\n  \"looks\": [\n" +
        string.Join(",\n", Enum.GetNames(typeof(MadeLook)).Select(n => $"    \"{n}\"")) + "\n  ],\n  \"things\": []\n}\n";

    static byte[] Rows(short[] heights, MadeLook[] looks)
    {
        var bytes = new byte[heights.Length * 3];
        for (int k = 0; k < heights.Length; k++)
        {
            bytes[2 * k] = (byte)heights[k];
            bytes[2 * k + 1] = (byte)(heights[k] >> 8);
            bytes[2 * heights.Length + k] = (byte)looks[k];
        }
        return bytes;
    }

    [Test]
    public void TheCellsOfAMadeFileReadBackAsWritten()
    {
        const int w = 4, h = 3;
        var heights = new short[] { -800, -16, 0, 7, -1, 1, 300, 2000, -32768, 32767, 64, -3 };
        var looks = new[] { MadeLook.Sea, MadeLook.Sea, MadeLook.Beach, MadeLook.Low, MadeLook.Sea, MadeLook.Beach, MadeLook.Mid, MadeLook.High, MadeLook.Lake, MadeLook.Cliff, MadeLook.River, MadeLook.Field };
        var ground = IsleFileGround.Of(Header(w, h, 32767, -32768), Rows(heights, looks));
        Assert.That(ground.w, Is.EqualTo(w));
        Assert.That(ground.h, Is.EqualTo(h));
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var at = ground.Middle(x, y);
                Assert.That(ground.HeightAt(at), Is.EqualTo(heights[y * w + x] * 0.125f), $"cell {x},{y}'s height");
                Assert.That(ground.GroundAt(at), Is.EqualTo(looks[y * w + x]), $"cell {x},{y}'s look");
            }
        Assert.That(ground.Middle(0, 0), Is.EqualTo(new Vector2(-2.25f, 1.5f)), "the first cell is the north-west one");
        Assert.That(ground.Middle(w - 1, h - 1), Is.EqualTo(new Vector2(2.25f, -1.5f)), "the last cell is the south-east one");
        Assert.That(ground.HeightAt(new Vector2(-1.5f, 1.5f)), Is.EqualTo((-800 + -16) * 0.5f * 0.125f), "between two cells' middles, halfway");
        Assert.That(ground.GroundAt(new Vector2(100f, 0f)), Is.EqualTo(MadeLook.Sea), "past the file's edge, the sea");
        Assert.That(ground.Peak, Is.EqualTo(32767 * 0.125f));
    }

    [Test]
    public void AFileWhoseHeaderIsNotItsRowsIsRefused()
    {
        var rows = Rows(new short[] { 0, 8 }, new[] { MadeLook.Sea, MadeLook.Low });
        Assert.Throws<FormatException>(() => IsleFileGround.Of(Header(2, 2, 8, 0), rows), "rows for 2 cells, a header of 4");
        Assert.Throws<FormatException>(() => IsleFileGround.Of(Header(2, 1, 9, 0), rows), "a highest that is not the rows'");
        Assert.Throws<FormatException>(() => IsleFileGround.Of(Header(2, 1, 8, 0).Replace("\"Field\"", "\"Meadow\""), rows), "a look the game does not have");
        Assert.DoesNotThrow(() => IsleFileGround.Of(Header(2, 1, 8, 0), rows));
    }

    [Test]
    public void TheValleyIslesCellsReadBackAsItsRawBytes()
    {
        var ground = Isle();
        var bytes = Raw();
        int w = ground.w, h = ground.h, n = w * h, checkedCells = 0;
        Assert.That(w, Is.EqualTo(1728));
        Assert.That(h, Is.EqualTo(1728));
        Assert.That(bytes.Length, Is.EqualTo(n * 3));
        for (int y = 0; y < h; y += 37)
            for (int x = 0; x < w; x += 41)
            {
                int k = y * w + x;
                float written = BitConverter.ToInt16(bytes, 2 * k) * 0.125f;
                var look = (MadeLook)bytes[2 * n + k];
                var at = ground.Middle(x, y);
                Assert.That(ground.HeightAt(at), Is.EqualTo(written), $"cell {x},{y}'s height");
                Assert.That(ground.Shape(at, out float coral, out float rock, out float ashore), Is.EqualTo(written), $"cell {x},{y}'s shape");
                Assert.That(rock, Is.EqualTo(look == MadeLook.Cliff ? 1f : 0f), $"cell {x},{y}'s rock");
                Assert.That(coral, Is.EqualTo(0f), $"cell {x},{y}'s coral");
                Assert.That(ashore, look == MadeLook.Sea ? Is.LessThan(0f) : Is.GreaterThan(0f), $"cell {x},{y} ashore or at sea");
                Assert.That(ground.GroundAt(at), Is.EqualTo(look), $"cell {x},{y}'s look");
                checkedCells++;
            }
        var counts = Enumerable.Range(0, 10).Select(l => bytes.Skip(2 * n).Count(b => b == l)).ToArray();
        TestContext.Out?.WriteLine($"ISLE {checkedCells} cells read back; looks {string.Join(", ", Enum.GetNames(typeof(MadeLook)).Select((name, l) => $"{name} {counts[l]}"))}");
        Assert.That(counts[(int)MadeLook.Sea], Is.GreaterThan(0));
        Assert.That(counts[(int)MadeLook.Beach], Is.GreaterThan(0));
    }

    [Test]
    public void ThePeakIsTheFilesHighestCell()
    {
        var ground = Isle();
        var bytes = Raw();
        int n = ground.w * ground.h, most = int.MinValue, at = 0;
        for (int k = 0; k < n; k++)
        {
            int v = BitConverter.ToInt16(bytes, 2 * k);
            if (v > most) { most = v; at = k; }
        }
        string header = File.ReadAllText(Path.Combine(Folder(), IsleFileGround.HeaderName));
        StringAssert.Contains($"\"highest\": {most},", header);
        var top = ground.Middle(at % ground.w, at / ground.w);
        TestContext.Out?.WriteLine($"PEAK {ground.Peak:0.000} m at ({top.x:0}, {top.y:0}) m from the middle, cell {at % ground.w},{at / ground.w}");
        Assert.That(ground.Peak, Is.EqualTo(most * 0.125f));
        Assert.That(ground.HeightAt(top), Is.EqualTo(ground.Peak));
        Assert.That(ground.Peak, Is.GreaterThan(20f), "an island with hills, not a flat cay");
    }

    [Test]
    public void TheLandingCheckFindsTheValleysSouthEastBeach()
    {
        var ground = Isle();
        float from = ground.Reach - 6f;
        Func<Vector2, float> height = p => ground.HeightAt(p);
        Func<Vector2, IslandGround> under = p => MadeGround.GroundOf(ground.GroundAt(p));
        var landings = IslandCheck.Landings(height, under, from);
        TestContext.Out?.WriteLine("LANDINGS " + string.Join("; ", landings.Select(l => $"{l.bearing:0}° over {l.arc:0}° at ({l.shore.x:0}, {l.shore.y:0})")));
        Assert.That(landings, Is.Not.Empty, "no landing: no beach a boat can reach from the open sea");
        var southEast = landings.Where(l => Math.Abs(Mathf.DeltaAngle(l.bearing, 135f)) <= l.arc * 0.5f).ToList();
        Assert.That(southEast, Has.Count.EqualTo(1), "one landing whose arc takes in the south-east, where the open water is");
        float best = float.NaN;
        var shore = Vector2.zero;
        for (float b = 120f; b <= 150f; b += IslandCheck.BearingStep)
            if (IslandCheck.Landable(height, under, IslandShape.Compass(b), from, out var at) && (float.IsNaN(best) || Math.Abs(b - 135f) < Math.Abs(best - 135f)))
            {
                best = b;
                shore = at;
            }
        TestContext.Out?.WriteLine($"SOUTH-EAST lands at {best:0}° on ({shore.x:0}, {shore.y:0}) m from the middle");
        Assert.That(best, Is.EqualTo(135f), "a boat comes in at 135 degrees");
        Assert.That(Math.Max(Math.Abs(shore.x), Math.Abs(shore.y)), Is.LessThan(ground.w * ground.cell / 6f), "on the valley's own beach");
        Assert.That(ground.GroundAt(shore - shore.normalized * 2f), Is.EqualTo(MadeLook.Beach), "beach 2 m in from the shore");
    }
}
