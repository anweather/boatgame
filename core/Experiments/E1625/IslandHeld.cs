// A hand-shaped island held as the game holds one (#1625): the island file the valley isle comes in as (IsleFileGround: island.json, and island.bin's int16 height and MadeLook a 2 m cell, rows from the north-west), written, read back through the game's own reader and compared.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class IslandHeld
{
    public const float Unit = 0.0625f;

    public static (string header, byte[] rows) Of(SongIsland land, int cells = SongIsland.Cells)
    {
        int n = cells, edge = (SongIsland.Cells - cells) / 2;
        var rows = new byte[n * n * 3];
        var heights = new short[n * n];
        Parallel.For(0, n, y =>
        {
            for (int x = 0; x < n; x++)
            {
                int k = y * n + x;
                var p = SongIsland.Middle(edge + x, edge + n - 1 - y);
                heights[k] = (short)Mathf.RoundToInt(land.heights[(edge + n - 1 - y) * SongIsland.Cells + edge + x] / Unit);
                rows[2 * k] = (byte)(heights[k] & 0xff);
                rows[2 * k + 1] = (byte)((heights[k] >> 8) & 0xff);
                rows[2 * n * n + k] = (byte)Looks.Made(land, p);
            }
        });
        string looks = string.Join(", ", Enum.GetNames(typeof(MadeLook)).Select(l => $"\"{l}\""));
        string header = $"{{\n  \"name\": \"{land.Name}\",\n  \"cells\": [{n}, {n}],\n  \"cellMetres\": {SongIsland.Cell.ToString(CultureInfo.InvariantCulture)},\n  \"heightUnit\": {Unit.ToString(CultureInfo.InvariantCulture)},\n  \"highest\": {heights.Max()},\n  \"lowest\": {heights.Min()},\n  \"looks\": [{looks}]\n}}\n";
        return (header, rows);
    }

    public static float FarthestOff(SongIsland land, IsleFileGround read)
    {
        float most = 0f;
        for (int y = 0; y < read.h; y++)
            for (int x = 0; x < read.w; x++) most = Mathf.Max(most, Mathf.Abs(read.HeightAt(read.Middle(x, y)) - land.Height(read.Middle(x, y))));
        return most;
    }

    public static void Write(SongIsland land, string folder, int cells = SongIsland.Cells)
    {
        Directory.CreateDirectory(folder);
        var (header, rows) = Of(land, cells);
        File.WriteAllText(Path.Combine(folder, IsleFileGround.HeaderName), header);
        File.WriteAllBytes(Path.Combine(folder, IsleFileGround.RowsName), rows);
        var read = IsleFileGround.Read(folder);
        Console.WriteLine($"{land.Name}: read back by the game's reader, peak {read.Peak.ToString("0.0", CultureInfo.InvariantCulture)} m, no cell more than {FarthestOff(land, read).ToString("0.000", CultureInfo.InvariantCulture)} m off");
    }
}
