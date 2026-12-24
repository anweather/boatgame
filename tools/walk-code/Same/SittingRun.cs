using System.Collections.Generic;

// Two friends who sit down, get up, look about and answer through four minutes, by the game's own rules (SittingAsks, SitTogether, SitAsked), every number of it told: held against .NET's on the page (Rules.All).
public static class SittingRun
{
    public static void Go(List<float> all)
    {
        var own = new SittingAsks();
        var asked = new SitAsked();
        var crew = new SitTogether();
        double world = 0.0;
        for (int i = 0; i < 2400; i++)
        {
            bool sits = i % 700 > 60 && i % 700 < 600, friend = i % 900 > 200 && i % 900 < 800;
            own.Step(sits, i % 1400 > 1200, i % 160 < 40 ? i * 3f : 0f, 10f, 0.1f);
            if (i == 1500) own.Rouses();
            if (asked.Answered(i % 50 == 0)) own.Answers();
            var mates = new List<SitAsked.Mate> { new SitAsked.Mate { id = 1, asks = friend, told = i % 300 > 150 } };
            asked.Step(own.Asks, i % 500 < 30, mates, 0.1f);
            int asking = (own.Asks ? 1 : 0) + (friend ? 1 : 0);
            crew.Seats(2, asking, 0, 0.1f);
            world = crew.StepAshore(2, asking, 0, 0, PassingTime.Why.None, 0.1f, PassingTime.FastestByDefault, world, 900.0);
            all.Add((float)world);
            all.Add(crew.passing.Pace);
            all.Add(own.Asks ? 1f : 0f);
            all.Add((int)asked.Now + asked.Much);
            all.Add(asked.WalkWaits(i % 9 < 5, 0.1f) ? 1f : 0f);
        }
    }
}
