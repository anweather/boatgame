// Experiment #1705: a raft pulled up stays, one left half in the water knocks, slips, goes and is found again on the same island. dotnet run --project core/Experiments/E1705 -c Release -- run <folder> [landings of 40] [minutes] [bare: also what the sand alone would have held | heaved: only those] | sums <landings.csv> | told <landing> <any|night|blow> <file of lines>
using System;
using System.Globalization;

public static class Program
{
    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args[0] == "sums") Sums.Say(args[1]);
        else if (args[0] == "told") Told.Play(int.Parse(args[1]), args[2], args[3]);
        else Landings.Run(args[1], args.Length > 2 ? int.Parse(args[2]) : 40, args.Length > 3 ? float.Parse(args[3]) : 30f, args.Length > 4 && args[4] == "bare", args.Length > 4 && args[4] == "heaved");
    }
}
