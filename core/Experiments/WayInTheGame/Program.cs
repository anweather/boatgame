using System;

// Brief 536: finding the way in the game's own air, islands and birds, and how plainly a raft's deck tells the swell's side. Usage: dotnet run -c Release --project core/Experiments/WayInTheGame -- [swell] [passages] [lagoons]
public static class Program
{
    public static void Main(string[] args)
    {
        PlanFacesFilled.Fill();
        foreach (string what in args)
        {
            if (what == "swell") Console.WriteLine(SwellFeltTrial.Table());
            if (what == "lagoons") Console.WriteLine(TruePassages.Lagoons());
            if (what == "passages") Console.WriteLine(TruePassages.Table());
        }
    }
}
