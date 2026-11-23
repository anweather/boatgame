using System;
using System.Linq;

namespace Sea.Runner
{
    /// <summary>
    /// Prints the scenarios for every boat (or the ones named):
    /// dotnet run --project core/Sea.Runner -- [settle|roll|paddle|windward|weather|grounding|all] [boat ...]
    /// </summary>
    public static class Program
    {
        public static int Main(string[] args)
        {
            string which = args.Length > 0 ? args[0] : "all";
            var boats = args.Length > 1 ? args.Skip(1).ToArray() : Scenarios.BoatIds.ToArray();
            foreach (var id in boats)
            {
                if (which == "all" || which == "settle") Console.WriteLine(Scenarios.Settle(id));
                if (which == "all" || which == "roll") Console.WriteLine(Scenarios.Roll(id));
                if (which == "all" || which == "paddle") Console.WriteLine(Scenarios.Paddle(id));
                if (which == "sail")
                    foreach (double a in new double[] { 45, 60, 75, 90, 120, 150, 180 }) Console.WriteLine(Scenarios.Sail(id, a));
                if (which == "all" || which == "windward") Console.WriteLine(Scenarios.Windward(id));
                if (which == "all" || which == "weather")
                    for (int s = 2; s <= 4; s++)
                    {
                        Console.WriteLine(Scenarios.Weather(id, s));
                        Console.WriteLine(Scenarios.Weather(id, s, true));
                    }
                if (which == "all" || which == "grounding") Console.WriteLine(Scenarios.Grounding(id, -0.3));
            }
            return 0;
        }
    }
}
