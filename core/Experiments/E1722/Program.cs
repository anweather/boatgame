using System;
using System.Globalization;
using System.Linq;

// #1722's measure: does it matter on which side one passes a shower that breathes (ShowerWind, -clouds-breathe)? Fifty of the seeds' own showers, the raft and the ship sailed by the core's kept speeds in the game's own weather, turned to either side when the shower is first seen, set beside it, and straight on. Run: dotnet run -c Release --project core/Experiments/E1722 -- pass [weather] | harm (the masts in its hardest gust) | moments (showers to picture) | along <seed> <x> <z> <begins> <metres...> (the wind before one, minute by minute) | above <file.json> <seed> <world> <x> <z> (the wind round one, for the drawing).
public static class Program
{
    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        switch (args.FirstOrDefault())
        {
            case "pass":
                Passing.InTheWeather = args.Contains("weather");
                Passing.Print(1f);
                return 0;
            case "harm":
                Harm.Print();
                return 0;
            case "moments":
                Moments.Print(args.Length > 1 ? int.Parse(args[1]) : 1, args.Length > 2 ? int.Parse(args[2]) : 24);
                return 0;
            case "along":
                Moments.Along(int.Parse(args[1]), float.Parse(args[2]), float.Parse(args[3]), double.Parse(args[4]), args.Skip(5).Select(float.Parse).ToArray());
                return 0;
            case "above":
                Moments.Above(args[1], int.Parse(args[2]), double.Parse(args[3]), float.Parse(args[4]), float.Parse(args[5]));
                return 0;
        }
        Console.WriteLine("pass [weather] | harm | moments [from seed] [to seed] | above <file.json> <seed> <world> <x> <z>");
        return 2;
    }
}
