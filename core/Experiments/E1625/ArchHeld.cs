// The Evening Door's arch written as the game reads it (#1625, D64; unity's IslandMaker/EveningDoor/DoorArch): arch.json (how many places round it and through it, and the unit) and arch.bin (int16 east, up and north of every place on the underside, then on the top, in units), beside the island file, which can hold one height a place and so has only the cut the ship sails through.
using System;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class ArchHeld
{
    public const float Unit = 0.03125f;

    public static (string header, byte[] rows) Of(SongIsland land)
    {
        land.Vault(out var under, out var over);
        int m = under.GetLength(0), n = under.GetLength(1), at = 0;
        var rows = new byte[2 * m * n * 6];
        void Put(float v)
        {
            short s = (short)Mathf.RoundToInt(v / Unit);
            rows[at++] = (byte)(s & 0xff);
            rows[at++] = (byte)((s >> 8) & 0xff);
        }
        foreach (var sheet in new[] { under, over })
            for (int k = 0; k < m; k++)
                for (int i = 0; i < n; i++)
                {
                    Put(sheet[k, i].x);
                    Put(sheet[k, i].y);
                    Put(sheet[k, i].z);
                }
        return ($"{{\n  \"name\": \"{land.Name}: its arch\",\n  \"round\": {m},\n  \"through\": {n},\n  \"unit\": {Unit.ToString(CultureInfo.InvariantCulture)}\n}}\n", rows);
    }

    public static void Write(SongIsland land, string folder)
    {
        var (header, rows) = Of(land);
        File.WriteAllText(Path.Combine(folder, DoorArch.HeaderName), header);
        File.WriteAllBytes(Path.Combine(folder, DoorArch.RowsName), rows);
        var read = DoorArch.Read(folder);
        Console.WriteLine($"{land.Name}: its arch read back, {read.round} places round it by {read.through} through it, {rows.Length / 1024} KB");
    }
}
