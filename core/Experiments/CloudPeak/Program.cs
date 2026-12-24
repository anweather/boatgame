// The mountain above the clouds in numbers (brief 312): `cloud-peak numbers` its ground, its way and its lift; `cloud-peak place [seed]` where it stands and what is seen from its top; `cloud-peak weather [seed]` the cloud, the wind, the lift's water and how far ahead a watcher sees; `cloud-peak breaks` what the game's own sums do with such a height; `cloud-peak land <folder> <view>` writes what the sea bench draws for one eye; `cloud-peak clouds ...` what the clouds' shaders are told of it (PeakClouds.cs); `cloud-peak real <folder> <kit bench's scene> <x> <z>` and `real-clouds` the same of the mountain the game holds, its rock and its town (RealPeak.cs); `worn` what it wears by day, a belt, a cap, a banner, nothing, a sea of cloud, on six worlds; `form <file>` its heights every 10 m, to be looked at from above and against the sky (PeakForm.cs); `ghost <file> ...` one's shadow on the cloud for a picture (PeakGhost.cs).
using System;
using System.Globalization;
using UnityEngine;

public static class CloudPeakProgram
{
    public static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string what = args.Length > 0 ? args[0] : "";
        int seed = args.Length > 1 && int.TryParse(args[1], out int s) ? s : WorldSites.GameSeed;
        switch (what)
        {
            case "numbers": PeakNumbers.Ground(); PeakNumbers.Way(); PeakNumbers.Lift(); return 0;
            case "place": PeakSights.Place(seed); PeakSights.FirstEvening(); PeakSights.From(seed); return 0;
            case "weather": PeakWeather.Days(seed); PeakWeather.Ahead(seed); return 0;
            case "land": PeakViews.Of(args[2], PeakSights.Of(WorldSites.GameSeed).at).Write(args[1]); return 0;
            case "spires": return SpiresDrawn.Numbers(Enum.Parse<SpireSize>(args[1], true), int.Parse(args[2]));
            case "spires-land": return SpiresDrawn.Write(args[1], Enum.Parse<SpireSize>(args[2], true), int.Parse(args[3]), float.Parse(args[4]), float.Parse(args[5]), new Vector3(float.Parse(args[6]), float.Parse(args[7]), float.Parse(args[8])), args.Length > 9);
            case "spires-outline": return SpiresDrawn.Outline(args[1], Enum.Parse<SpireSize>(args[2], true), int.Parse(args[3]), float.Parse(args[4]));
            case "spires-clouds": return PeakClouds.WriteOf(SpiresDrawn.InClouds(Enum.Parse<SpireSize>(args[2], true), int.Parse(args[3]), new Vector2(float.Parse(args[4]), float.Parse(args[5]))), args[1], Array.ConvertAll(args[6..], float.Parse));
            case "cut": return CutDrawn.Numbers(int.Parse(args[1]), float.Parse(args[2]));
            case "cut-land": return CutDrawn.Write(args[1], int.Parse(args[2]), float.Parse(args[3]), args[4], float.Parse(args[5]), float.Parse(args[6]));
            case "cut-page": return CutPaged.Write(args[1], int.Parse(args[2]), float.Parse(args[3]));
            case "cut-plan": return CutDrawn.Plan(args[1], int.Parse(args[2]), float.Parse(args[3]));
            case "pools": return PoolsDrawn.Numbers(int.Parse(args[1]));
            case "pools-way": foreach (string which in args[1..]) { var isle = PoolIsle.Climbed(int.Parse(which)); Console.WriteLine($"pools {isle.seed}: laid again {isle.laidAgain}, way {isle.climb?.Count}"); } return 0;
            case "pools-map": return PoolsDrawn.Map(args[1], int.Parse(args[2]));
            case "pools-land": return PoolsDrawn.Write(args[1], int.Parse(args[2]), args[3], float.Parse(args[4]), float.Parse(args[5]));
            case "known": return KnownIslesDrawn.Write(args[1], args[2], int.Parse(args[3]), args[4], float.Parse(args[5]), float.Parse(args[6]));
            case "stem-numbers": return StemDrawn.Numbers(int.Parse(args[1]));
            case "stem-page": return StemDrawn.Page(args[1], int.Parse(args[2]));
            case "stem-outline": return StemDrawn.Outline(args[1], int.Parse(args[2]), float.Parse(args[3]));
            case "stem-land": return StemDrawn.Write(args[1], int.Parse(args[2]), args[3], float.Parse(args[4]), float.Parse(args[5]), float.Parse(args[6]));
            case "known-numbers": return KnownIslesDrawn.Numbers(int.Parse(args[1]));
            case "real": RealPeak.Write(args[1], args[2], float.Parse(args[3], CultureInfo.InvariantCulture), float.Parse(args[4], CultureInfo.InvariantCulture), args.Length > 5 ? float.Parse(args[5], CultureInfo.InvariantCulture) : 0f); return 0;
            case "real-clouds": return PeakClouds.WriteOf(RealPeak.InClouds(new Vector2(float.Parse(args[2], CultureInfo.InvariantCulture), float.Parse(args[3], CultureInfo.InvariantCulture))), args[1], Array.ConvertAll(args[4..], v => float.Parse(v, CultureInfo.InvariantCulture)));
            case "clouds": return PeakClouds.Write(args[1], Array.ConvertAll(args[2..], v => float.Parse(v, CultureInfo.InvariantCulture)));
            case "worn": PeakWeather.Worn(); return 0;
            case "form": PeakForm.Write(args[1]); return 0;
            case "breaks": PeakBreaks.All(); return 0;
            case "ghost": return Ghost(args[1], Array.ConvertAll(args[2..], v => float.Parse(v, CultureInfo.InvariantCulture)));
        }
        Console.Error.WriteLine("cloud-peak numbers|place|weather|breaks|land");
        return 2;
    }

    static int Ghost(string file, float[] v) => PeakGhost.Write(file, (int)v[0], (int)v[1], v[2], v[3], v[4], v[5], v[6], v[7]);
}
