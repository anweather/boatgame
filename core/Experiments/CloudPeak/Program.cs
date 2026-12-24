// The mountain above the clouds in numbers (brief 312): `cloud-peak numbers` its ground, its way and its lift; `cloud-peak place [seed]` where it stands and what is seen from its top; `cloud-peak weather [seed]` the cloud, the wind, the lift's water and how far ahead a watcher sees; `cloud-peak breaks` what the game's own sums do with such a height; `cloud-peak land <folder> <view>` writes what the sea bench draws for one eye.
using System;
using System.Globalization;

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
            case "breaks": PeakBreaks.All(); return 0;
        }
        Console.Error.WriteLine("cloud-peak numbers|place|weather|breaks|land");
        return 2;
    }
}
