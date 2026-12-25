// The asks' pace (K17): ten of home's asks of different kinds and distances on seed 1's squares, and one sent past the canoe's reach, with each one's deadline in minutes of play and its pay, for `islands pace`.
using System;
using System.Collections.Generic;
using System.Linq;

public static class AskPaceTable
{
    public const int DaysLooked = 400, Rows = 10;
    public const float FarFrom = 30f;

    sealed class FarSea : IAskWorld
    {
        readonly MadeSea sea;
        readonly int home;

        public FarSea(MadeSea sea, int home)
        {
            this.sea = sea;
            this.home = home;
        }

        public IReadOnlyList<int> Near(int place, int most) => sea.Near(place, 200).Where(p => sea.KmBetween(place, p) >= FarFrom).Take(most).ToList();
        public bool Charted(int place) => sea.Charted(place);
        public bool Sighted(int place) => true;
        public bool Peopled(int place) => sea.Peopled(place);
        public string[] GoodsOf(int place) => sea.GoodsOf(place);
        public string[] FishOf(int place) => sea.FishOf(place);
        public string[] BeastsOf(int place) => sea.BeastsOf(place);
        public string[] WrecksOf(int place) => sea.WrecksOf(place);
        public float KmBetween(int a, int b) => sea.KmBetween(a, b);
    }

    static float Km(Ask a, IAskWorld w)
    {
        float most = 0f;
        foreach (var s in a.steps)
            if (s.where >= 0 && s.where != a.giver) most = Math.Max(most, w.KmBetween(a.giver, s.where));
        return most;
    }

    static string Row(Ask a, IAskWorld w, string note = "") =>
        $"{a.archetype} | {Km(a, w):0.0} | \"{a.words}\" | {(double.IsInfinity(a.DueBy(a.offered)) ? "none" : ((a.DueBy(a.offered) - a.offered) / 60.0).ToString("0"))} | {a.reward.coins}{note}";

    public static void Print(int seed)
    {
        var sea = new MadeSea(seed);
        int home = IslandRecipe.Key(0, 0);
        foreach (var p in sea.Near(home, 3)) sea.sighted.Add(p);
        sea.charted.Add(sea.Near(home, 1)[0]);
        var all = new List<Ask>();
        for (int day = 0; day < DaysLooked; day++) all.AddRange(AskBoard.For(seed, home, day, sea));
        var picked = new List<Ask>();
        foreach (var kind in all.Select(a => a.archetype).Distinct())
            picked.Add(all.First(a => a.archetype == kind));
        foreach (var a in all)
        {
            if (picked.Count >= Rows) break;
            if (picked.Any(p => p.archetype == a.archetype && Math.Abs(Km(p, sea) - Km(a, sea)) < 1f)) continue;
            picked.Add(a);
        }
        Console.WriteLine($"seed {seed}, home's board over {DaysLooked} days ({all.Count} asks); the three nearest islands sighted, the nearest charted");
        Console.WriteLine("kind | km | words | deadline, min of play | pays, bronze");
        foreach (var a in picked.Take(Rows).OrderBy(a => a.archetype).ThenBy(a => Km(a, sea))) Console.WriteLine(Row(a, sea));
        var far = new FarSea(sea, home);
        for (int day = 0; day < DaysLooked; day++)
        {
            var carry = AskBoard.For(seed, home, day, far).FirstOrDefault(a => a.archetype == "carry");
            if (carry == null) continue;
            Console.WriteLine(Row(carry, far, $" (islands {FarFrom:0} km and more off only)"));
            break;
        }
    }
}
