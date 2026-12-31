// The sounds workers have made are taken one a picture (brief 638), the first asked for first, one that fails passed over; and what the thread that draws still does itself for a sound, a piece of a bank put into sixteen bits, is under two thousandths of a second by .NET.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;

public class MadeInTurnTests
{
    [Test]
    public void ADozenSoundsReadyAtOnceAreADozenPictures()
    {
        var making = new MadeInTurn();
        var given = new List<int>();
        var failed = new List<Exception>();
        for (int k = 0; k < 12; k++)
        {
            int which = k;
            making.Add(k == 5 ? Task.FromException<int>(new InvalidOperationException()) : Task.FromResult(which), given.Add);
        }
        for (int picture = 1; picture <= 12; picture++)
        {
            Assert.That(making.Step(failed.Add), Is.True);
            Assert.That(given.Count + failed.Count, Is.EqualTo(picture));
        }
        Assert.That(making.Step(failed.Add), Is.False);
        Assert.That(given, Is.EqualTo(new[] { 0, 1, 2, 3, 4, 6, 7, 8, 9, 10, 11 }));
        Assert.That(failed.Count, Is.EqualTo(1));
    }

    [Test]
    public void OneNotReadyHoldsNobodyUpAndOneAskedForWhileAnotherIsTakenComesAPictureLater()
    {
        var making = new MadeInTurn();
        var slow = new TaskCompletionSource<int>();
        var given = new List<int>();
        making.Add(slow.Task, given.Add);
        making.Add(Task.FromResult(1), one => { given.Add(one); making.Add(() => given.Add(2)); });
        making.Step(_ => { });
        Assert.That(given, Is.EqualTo(new[] { 1 }));
        making.Step(_ => { });
        Assert.That(given, Is.EqualTo(new[] { 1, 2 }));
        Assert.That(making.Step(_ => { }), Is.False);
        slow.SetResult(3);
        making.Step(_ => { });
        Assert.That(given, Is.EqualTo(new[] { 1, 2, 3 }));
        Assert.That(making.Waiting, Is.Zero);
    }

    [Test]
    public void APieceOfABankIsPutIntoSixteenBitsInUnderTwoThousandths()
    {
        const int Piece = 1 << 15;
        const string Part = "a piece of a bank";
        var piece = new float[Piece];
        var into = new short[Piece];
        for (int i = 0; i < Piece; i++) piece[i] = (i % 200 - 100) / 100f;
        Cost.CountThisThread();
        double least = double.MaxValue;
        for (int k = 0; k < 9; k++)
        {
            double before = Cost.SpentSince(Array.Empty<long>(), name => name == Part);
            using (Cost.Of(Part))
                for (int i = 0; i < Piece; i++) into[i] = HeldSamples.Of(piece[i]);
            least = Math.Min(least, Cost.SpentSince(Array.Empty<long>(), name => name == Part) - before);
        }
        TestContext.Out.WriteLine($"a piece of {Piece} samples: {least:0.00} ms");
        Assert.That(least, Is.LessThan(2.0));
    }
}
