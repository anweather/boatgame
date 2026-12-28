// The sleeping hill without Unity (brief 407): `sleeping-hill map <file.ppm> <great|middle|small> [seed] [pixels] [east north half]` a map from above; `numbers [seed]` its sizes, slopes and what lies over the caves; `outlines <file.ppm> <great|middle|small> [seed]` its outline from eight bearings, black on white; `land <folder> <view> [seed]` writes what the sea bench draws for one eye (tools/hill-bench); `cloth <folder> <size> [seed] [toward] [strength]` lays the table's cloth on it for a wind that will blow toward that bearing.
using System;
using System.Globalization;
using UnityEngine;

public static class SleepingHillProgram
{
    public static HillSize SizeOf(string word) => word switch { "great" => HillSize.Great, "middle" => HillSize.Middle, "small" => HillSize.Small, _ => throw new ArgumentException($"no size {word}") };

    public static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string what = args.Length > 0 ? args[0] : "";
        float F(int k, float otherwise) => args.Length > k ? float.Parse(args[k]) : otherwise;
        switch (what)
        {
            case "map":
                var hill = new SleepingHill((int)F(3, 1), SizeOf(args[2]));
                HillMap.Write(args[1], hill, (int)F(4, 900), new Vector2(F(5, 0f), F(6, 0f)), F(7, hill.reach + 80f));
                return 0;
            case "outlines": HillOutlines.Write(args[1], new SleepingHill((int)F(3, 1), SizeOf(args[2]))); return 0;
            case "numbers": HillNumbers.Say((int)F(1, 1)); return 0;
            case "land": HillViews.Of(args[2], (int)F(3, 1)).Write(args[1]); return 0;
            case "cloth": HillCloth.Write(args[1], new SleepingHill((int)F(3, 1), SizeOf(args[2])), F(4, 0f), F(5, 4f)); return 0;
        }
        Console.Error.WriteLine("sleeping-hill map|numbers|land");
        return 2;
    }
}
