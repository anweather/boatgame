using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// The first minutes as streams of steps asking the one budget (FrameShare), told how long each picture has taken (PictureRoom): everybody with a budget of his own beside one for all, a picture that is long already, and a machine whose pictures all are.
public class PictureRoomTests
{
    static readonly (string who, double stepMs, int steps)[] AfterTheDark =
    {
        ("islands raised", 1.0, 260), ("islands later", 1.0, 180), ("islands made solid", 0.7, 90), ("rock", 1.2, 220), ("river", 1.2, 160),
        ("plants near", 1.0, 80), ("the village's shade", 1.5, 120), ("people", 1.0, 90), ("castle", 1.8, 300), ("far islands", 0.8, 40),
    };

    static (List<double> pictures, int till) Played(double othersMs, System.Func<int, double> stallMs, bool told, bool each)
    {
        var share = new FrameShare();
        share.Join("rock");
        var room = new PictureRoom();
        if (told) share.Room = room.Left;
        var left = AfterTheDark.Select(a => a.steps).ToArray();
        var pictures = new List<double>();
        double clock = 0.0, last = 0.0;
        for (int f = 0; f < 20000 && left.Any(n => n > 0); f++)
        {
            double from = clock;
            if (told) room.Starts(clock, last, share.SpentMs);
            clock += (othersMs * 0.4 + stallMs(f)) / 1000.0;
            for (int k = 0; k < left.Length; k++)
            {
                if (left[k] == 0 || !each && !share.Begin(AfterTheDark[k].who, f, clock)) continue;
                do
                {
                    clock += AfterTheDark[k].stepMs / 1000.0;
                    left[k]--;
                }
                while (!each && left[k] > 0 && share.More(clock));
                if (!each) share.End(clock);
            }
            clock += othersMs * 0.6 / 1000.0;
            pictures.Add(last = (clock - from) * 1000.0);
        }
        return (pictures, pictures.Count);
    }

    [Test]
    public void EverybodyWithABudgetOfHisOwnMadeAPictureLongAndTheOneBudgetDoesNot()
    {
        var before = Played(5.0, _ => 0.0, false, true).pictures;
        var after = Played(5.0, _ => 0.0, true, false).pictures;
        TestContext.Out?.WriteLine($"each his own: {before.Count} pictures, the longest {before.Max():0.0} ms, {before.Sum() / 1000.0:0.0} s; one budget: {after.Count}, {after.Max():0.0} ms, {after.Sum() / 1000.0:0.0} s");
        Assert.That(before.Max(), Is.GreaterThan(15.0));
        Assert.That(after.Max(), Is.LessThan(5.0 + FrameShare.BudgetMs + 1.8 + 0.01), "the budget and the one step begun before it was spent");
        Assert.That(after.Average(), Is.LessThan(5.0 + FrameShare.BudgetMs + 1.0));
    }

    [Test]
    public void APictureThatIsLongAlreadyIsNotMadeLonger()
    {
        double Stall(int f) => f % 10 == 0 ? 9.0 : 0.0;
        double Added(List<double> pictures) => pictures.Where((_, f) => f % 10 == 0).Average() - 14.0;
        var told = Played(5.0, Stall, true, false).pictures;
        var untold = Played(5.0, Stall, false, false).pictures;
        TestContext.Out?.WriteLine($"added to a long picture: {Added(untold):0.00} ms where the budget does not know, {Added(told):0.00} where it does; till all is there {untold.Sum() / 1000.0:0.0} and {told.Sum() / 1000.0:0.0} s");
        Assert.That(Added(told), Is.LessThan(0.6 * Added(untold)));
        Assert.That(told.Sum(), Is.LessThan(1.35 * untold.Sum()), "and all still comes");
    }

    [Test]
    public void AMachineWhosePicturesAreAllLongStillBringsEverything()
    {
        var (slow, _) = Played(28.0, _ => 0.0, true, false);
        var (untold, _) = Played(28.0, _ => 0.0, false, false);
        Assert.That(slow.Count, Is.LessThan(1.2 * untold.Count));
    }

    [Test]
    public void WhereNobodyTellsOfPicturesAnyMoreTheWholeBudgetIsThere()
    {
        var room = new PictureRoom();
        Assert.That(room.Left(5.0, 0.0), Is.EqualTo(FrameShare.BudgetMs), "never told");
        room.Starts(5.0, 5.0, 0.0);
        Assert.That(room.Left(5.012, 0.0), Is.LessThan(0.0), "a picture that is long");
        Assert.That(room.Left(7.0, 0.0), Is.EqualTo(FrameShare.BudgetMs), "forgotten");
    }
}
